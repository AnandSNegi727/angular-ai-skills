using ATI.Loyalty.Common.Shared;
using HALo.SideCar.Client.Manager;
using HALo.SideCar.Client.Utilities;
using HALo.SideCar.Client.ViewModel;
using HALo.SideCar.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace HALo.SideCar.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlViewExclusionPopUp.xaml
    /// </summary>
    public partial class uctlViewExclusionPopUp : UserControl
    {
        private enum ErrorCodes
        {
            Others = -2,
            Error = -1,
            Warning = 0,
            Success = 1
        }
        private enum DBAction
        {
            INSERT = 'I',
            UPDATE = 'U',
            DELETE = 'D'
        }
        private ClientManager clientManager;
        public uctlViewExclusionPopUp()
        {
            InitializeComponent();
            clientManager = new ClientManager();
            this.DataContext = new ViewExclusionPopUpVM();
        }
        private void AuthorizationBox_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            var vm = (ViewExclusionPopUpVM)this.DataContext;

            try
            {
                if (AuthorizationBox.Visibility == Visibility.Visible)
                {
                    DialogPanel.IsEnabled = false;
                }
                else
                {
                    vm.IsAuthorisationBoxVisible = Visibility.Hidden;
                    DialogPanel.IsEnabled = true;
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlViewExclusionPopUp AuthorizationBox_IsVisibleChanged -->" + ex.ToString());
            }
        }

        private void ConfirmBox_UserConfirmed()
        {
            var vm = (ViewExclusionPopUpVM)this.DataContext;
            vm.ConfirmationPopupVisibility = Visibility.Collapsed;
            ClientManager.OverrideType = ClientManager.OverRideType.RemoveConfigExclusion;
            vm.IsAuthorisationBoxVisible = Visibility.Visible;
        }

        private void ConfirmBox_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            try
            {
                var vm = (ViewExclusionPopUpVM)this.DataContext;
                if (vm.ConfirmationPopupVisibility == Visibility.Visible)
                {
                    DialogPanel.IsEnabled = false;
                }
                else
                {
                    DialogPanel.IsEnabled = true;
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in ViewExclusionPopUpVM OnConfirmBoxVisibilityChanged-->" + ex.ToString());
            }
        }

        private void AuthorizationBox_AuthorizationConfirmed()
        {
            try
            {
                var vm = (ViewExclusionPopUpVM)this.DataContext;
                string cookie = Application.GetCookie(new Uri(Assembly.GetExecutingAssembly().Location + @"\user"));
                string[] split = cookie.Split(new Char[] { ',' });
                ExclusionPlan plan = new ExclusionPlan()
                {
                    ExclusionPlanId = Convert.ToInt64(vm.ExclusionPlanID),
                    CreatedBy = ClientManager.LogedInUser,
                    UpdatedBy = ClientManager.LogedInUser,
                    Active = false,
                    CreatedPropertyID = ClientManager.PropertyID,
                    Source = GlobalConstants.OasisLoyaltyLiteApp,
                    Operation = ((char)DBAction.DELETE).ToString(),
                    Authorizer = string.IsNullOrEmpty(ClientManager.SecondaryAuthUser) ? ClientManager.LogedInUser : ClientManager.SecondaryAuthUser
                };

                plan.ValidateComments = ClientManager.ValidateComments;
                plan.PasswordEntered = ClientManager.ValidatePasswordEntered;
                if (AuthorizationBox.AuthReasonCodeComboBox.SelectedIndex != -1)
                    plan.ReasonCodeId = Convert.ToInt64(AuthorizationBox.AuthReasonCodeComboBox.SelectedValue);

                long output = clientManager.AssignExclusionToPatron(plan, Convert.ToInt64(ClientManager.objPlayerSearch.PlayerId), DateTime.Now, null);
                AuthorizationBox.Visibility = Visibility.Hidden;
                UIHelper.RemoveAndLoadComponent(App.InnerGrid, UIHelper.ManagePlayerExclusions);
                if (output > Convert.ToInt64(ErrorCodes.Warning))
                {
                    UIHelper.ClearRestrictionCache();
                    App.getMessage("RmvExc");
                    UIHelper.LoadComponent(App.InnerGrid, UIHelper.MESSAGEBOX);
                }
                else
                {
                    App.getMessage("RmvError");
                    UIHelper.LoadComponent(App.InnerGrid,UIHelper.MESSAGEBOX);
                }
            }
            catch (Exception)
            {
                if (ClientManager.objPlayerSearch.HasDAPPlan)
                    clientManager.insertPlayerAccessLog(DateTime.Now, ClientManager.objPlayerSearch.UniversalPlayerId, ClientManager.LogedInUser, ClientManager.PropertyID, "Inactive", true, "LoyaltyLite_AdjustBucketValue");
                ClientManager.logEvent(LogLevel.ERROR, "Error in ConfirmBox_UserConfirmed function in uctlViewExclusionPopUp.xaml");
            }
        }
    }
}

using System;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Client.ViewModel;
using ATI.Loyalty.Lite.Entity;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlAddExclusionPopUp.xaml
    /// </summary>
    public partial class uctlAddExclusionPopUp : UserControl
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
        private long? ExclusionId;
        private long _exclusionPlanNameId;
        public uctlAddExclusionPopUp()
        {
            InitializeComponent();
            CultureInfo ci = CultureInfo.CreateSpecificCulture(CultureInfo.CurrentCulture.Name);
            ci.DateTimeFormat.ShortDatePattern = GlobalConstants.MM_DD_YYYY_DateFormat;
            Thread.CurrentThread.CurrentCulture = ci;
            clientManager = new ClientManager();
            ExclusionId = ClientManager.ExclusionID;
            _exclusionPlanNameId = ClientManager.ExclusionPlanNameID;
            this.DataContext = new AddExclusionPopupVM(ExclusionId, _exclusionPlanNameId);
        }

        private void AuthorizationBox_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            var vm = (AddExclusionPopupVM)this.DataContext;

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
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlAddExclusionPopUp AuthorizationBox_IsVisibleChanged -->" + ex.ToString());
            }
        }

        private void AuthorizationBox_AuthorizationConfirmed()
        {
            try
            {
                var vm = (AddExclusionPopupVM)this.DataContext;
                string cookie = Application.GetCookie(new Uri(Assembly.GetExecutingAssembly().Location + @"\user"));
                string[] split = cookie.Split(new Char[] { ',' });
                ExclusionPlan plan = new ExclusionPlan()
                {
                    ExclusionPlanId = Convert.ToInt64(vm.SelectedExclusionPlan),
                    CreatedBy = ClientManager.LogedInUser,
                    UpdatedBy = ClientManager.LogedInUser,
                    Active = true,
                    CreatedPropertyID = ClientManager.PropertyID,
                    Source = GlobalConstants.OasisLoyaltyLiteApp,
                    Operation = ((char)DBAction.INSERT).ToString(),
                    Authorizer = ClientManager.LogedInUser,
                    Comment = vm.Comment
                };
                DateTime? endDate = null;
                DateTime startDate;
                DateTime parsedDate;
                DateTime.TryParseExact(vm.SelectedStartDate, CultureInfo.CurrentCulture.DateTimeFormat.ShortDatePattern, CultureInfo.CurrentCulture, System.Globalization.DateTimeStyles.None, out startDate);
                if (!string.IsNullOrEmpty(vm.SelectedEndDate))
                {
                    DateTime.TryParseExact(vm.SelectedEndDate, CultureInfo.CurrentCulture.DateTimeFormat.ShortDatePattern, CultureInfo.CurrentCulture, System.Globalization.DateTimeStyles.None, out parsedDate);
                    endDate = parsedDate;
                }
                plan.IsEdit = ClientManager.IsEditExclusion;
                plan.ValidateComments = ClientManager.ValidateComments;
                plan.PasswordEntered = ClientManager.ValidatePasswordEntered;
                if (AuthorizationBox.AuthReasonCodeComboBox.SelectedIndex != -1)
                    plan.ReasonCodeId = Convert.ToInt64(AuthorizationBox.AuthReasonCodeComboBox.SelectedValue);

                var planNameIds = string.Join(",", vm.ExclusionPlanNameViewModel.DropDownItems.Where(x => x.IsSelected && x.ItemId > 0).Select(y => y.ItemId));
                plan.ExclusionPlanNameIds = string.IsNullOrWhiteSpace(planNameIds) ? "0" : planNameIds;
                long output = clientManager.AssignExclusionToPatron(plan, Convert.ToInt64(ClientManager.objPlayerSearch.PlayerId), startDate, endDate);
                AuthorizationBox.Visibility = Visibility.Hidden;
                vm.ErrorText = string.Empty;
                if ((ErrorCodes)output == ErrorCodes.Error)
                {
                    vm.ErrorText = "Error Occurred while assigning the Configurable Exclusion Plan to Patron.";
                }
                else if ((ErrorCodes)output == ErrorCodes.Warning)
                {
                    vm.ErrorText = "Configurable Plan already assigned to Patron.";
                }

                if (string.IsNullOrEmpty(vm.ErrorText))
                {
                    UIHelper.ClearRestrictionCache();
                    App.getMessage(ClientManager.IsEditExclusion ? "UpdExc" : "AsgnExc");
                    UIHelper.RemoveAndLoadComponent(App.InnerGrid, UIHelper.ManagePlayerExclusions);
                    UIHelper.LoadComponent(App.InnerGrid, UIHelper.MESSAGEBOX);
                }
            }
            catch
            {
                if (ClientManager.objPlayerSearch.HasDAPPlan)
                    clientManager.insertPlayerAccessLog(DateTime.Now, ClientManager.objPlayerSearch.UniversalPlayerId, ClientManager.LogedInUser, ClientManager.PropertyID, "Inactive", true, "LoyaltyLite_AdjustBucketValue");
                ClientManager.logEvent(LogLevel.ERROR, "Error in ConfirmBox_UserConfirmed function in uctlAddExclusionPopUp.xaml");
            }
        }

        private void ConfirmBox_UserConfirmed()
        {
            var vm = (AddExclusionPopupVM)this.DataContext;
            vm.ConfirmationPopupVisibility = Visibility.Collapsed;
            ClientManager.OverrideType = ClientManager.OverRideType.AddConfigExclusion;
            vm.IsAuthorisationBoxVisible = Visibility.Visible;
        }

        private void ConfirmBox_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            try
            {
                var vm = (AddExclusionPopupVM)this.DataContext;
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
                ClientManager.logEvent(LogLevel.ERROR, "Error in AddExclusionPopupVM OnConfirmBoxVisibilityChanged-->" + ex.ToString());
            }
        }
    }
}

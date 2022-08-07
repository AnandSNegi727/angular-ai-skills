using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.BusinessObjects.Exclusion;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Enum;
using ATI.Loyalty.Lite.Client.Resources;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using ATI.Loyalty.Common.Shared.Utilities;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlFlagPlayerCR.xaml
    /// </summary>
    public partial class uctlFlagPlayerCR : UserControl
    {

        #region Variable Declaration
        /// <summary>
        /// Stores the value indicating whether the player is deceased or not
        /// </summary>
        bool isDeceased = false;

        /// <summary>
        /// Stores the value indicating whether the player is merged victim or not
        /// </summary>
        bool isVictim = false;

        /// <summary>
        /// Stores the value indicating whether the player is archived or not
        /// </summary>
        bool isArchived = false;

        /// <summary>
        /// Stores the value indicating whether the player is dap or not
        /// </summary>
        bool isDap = false;

        /// <summary>
        /// The clientmanger
        /// </summary>
        ClientManager clientmanger = new ClientManager();

        #endregion

        public uctlFlagPlayerCR()
        {
            InitializeComponent();
        }
        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {

            try
            {
                long playerID = ClientManager.AccountDetails.PlayerId;
                txtBlockOpenContactInfo.Visibility = Visibility.Visible;
                PropertiesxamGrid.Visibility = Visibility.Visible;
                Editbutton.IsEnabled = true;
                lblMessage.Visibility = Visibility.Collapsed;
                var isPlayerDapDeceasedMergedArchived = IsPlayerDapDeceasedMergedArchived();
                if (isPlayerDapDeceasedMergedArchived)
                {
                    PropertiesxamGrid.Visibility = Visibility.Collapsed;
                    Editbutton.IsEnabled = false;
                    string message = GetRestrictionMessage();
                    lblMessage.Text = isDap ? message :ATI.Loyalty.Lite.Client.Resources.Resource.FUNCTION_NOT_ALLOWED;
                    lblMessage.Visibility = Visibility.Visible;
                    lblMessage.Foreground = new SolidColorBrush(Colors.Red);
                }
                else
                {
                    var lstPropertyPlayerFlagInfo = ClientManager.GetAllPlayerRelatedProperties(playerID,
                                                                               PlayerFlagType.Credit.GetDescription());
                    PropertiesxamGrid.ItemsSource = lstPropertyPlayerFlagInfo;
                    PropertiesxamGrid.Height = UIHelper.PopUpGridHeaderHeight + lstPropertyPlayerFlagInfo.Count * UIHelper.PopUpGridRowHeight;
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in UserControl_Loaded -->" + ex.Message);
            }
        }
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                UIHelper.RemoveComponent(this.Parent);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlFlagDeceasedPlayerPopUp btnCancel_Click -->" + ex.Message);
            }
        }
        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                UIHelper.RemoveComponent(this.Parent);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlFlafIncompleteProfilePopUp CloseButton_Click -->" + ex.Message);
            }
        }

        private void Editbutton_Click(object sender, RoutedEventArgs e)
        {
            ClientManager.EnrollmentMode = "edit";
            UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.EnrollPlayer);
        }

        private bool IsPlayerDapDeceasedMergedArchived()
        {
            isDap = ClientManager.objPlayerSearch.HasDAPPlan && !ClientManager.HasDapOverridePermissionGranted;
            isVictim = ClientManager.objPlayerSearch.IsPlayerMerged;
            isDeceased = ClientManager.CheckDeceasedFlag(ClientManager.AccountDetails.PlayerId);
            isArchived = ClientManager.IsArchivedPlayer(ClientManager.AccountDetails.PlayerId);

            return isDap || isDeceased || isVictim || isArchived;
        }

        private string GetRestrictionMessage()
        {
            PlayerRestriction playerRestricted = clientmanger.GetPlayerRestriction(ClientManager.PropertyID, ClientManager.objPlayerSearch.UniversalPlayerId, Restrictions.EditPatronData, ClientManager.HasDapOverridePermissionGranted);
            string message = string.Format(GlobalConstants.CONFIGURABLE_EXCLUSION_MESSAGE, playerRestricted.ExclusionPlan != null ? playerRestricted.ExclusionPlan.ExclusionPlanName : string.Empty);
            return message;
        }
    }
}

using ATI.Loyalty.Common.Shared.BusinessObjects.Exclusion;
using ATI.Loyalty.Lite.Client.Resources;
using HALo.SideCar.Client.Manager;
using HALo.SideCar.Client.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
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

namespace HALo.SideCar.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlFlagPlayerLT.xaml
    /// </summary>
    public partial class uctlFlagPlayerLT : UserControl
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

        public uctlFlagPlayerLT()
        {
            InitializeComponent();
        }
        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {

            try
            {
                long PlayerID = ClientManager.AccountDetails.PlayerId;
                lblLT3.Visibility = Visibility.Visible;
                txtBlockOpenContactInfo.Visibility = Visibility.Visible;
                Editbutton.IsEnabled = true;
                lblMessage.Visibility = Visibility.Collapsed;
                var isPlayerDapDeceasedMergedArchived = IsPlayerDapDeceasedMergedArchived();
                if (isPlayerDapDeceasedMergedArchived)
                {
                    Editbutton.IsEnabled = false;
                    lblMessage.Content = isDap ? Resource.DapPlayer_ErrorMessage : Resource.DeceasedArchivedMergeVictimPlayer_ErrorMessage;
                    lblMessage.Visibility = Visibility.Visible;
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
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlFlagPlayerLT btnCancel_Click -->" + ex.Message);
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
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlFlagPlayerLT CloseButton_Click -->" + ex.Message);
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
    }
}

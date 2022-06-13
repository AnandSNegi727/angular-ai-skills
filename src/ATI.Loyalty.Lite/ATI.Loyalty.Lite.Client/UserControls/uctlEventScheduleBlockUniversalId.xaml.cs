using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Entity;
using ATI.Loyalty.Common.Shared.Enum;
using System;
using System.Windows;
using System.Windows.Controls;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlEventScheduleBlockUniversalId.xaml
    /// </summary>
    public partial class uctlEventScheduleBlockUniversalId : UserControl
    {
        ClientManager clientManager = new ClientManager();
        public uctlEventScheduleBlockUniversalId()
        {
            InitializeComponent();
            ResetControl();
        }

        public void BindGuest(GuestList objlist) 
        {
            UniversalIDTextBox.Text = objlist.UniversalPlayerID;
            PlayerNameTextBox.Text = objlist.PlayerName;

        }
        public void ResetControl(bool enable = true)
        {
            UniversalIDTextBox.IsEnabled = enable;
        }
        private void UniversalIDTextBox_OnLostFocus(object sender, RoutedEventArgs e)
        {
            try
            {
                if (UniversalIDTextBox.Text != "")
                {
                    if (UniversalIDTextBox.Text.ToUpper().Trim() == ClientManager.AccountDetails.UniversalId.Trim())
                    {
                        UniversalIDTextBox.Text = "";
                        PlayerNameTextBox.Text = "";
                        messageLabel.Visibility = Visibility.Visible;
                        messageLabel.Text = "Guest cannot be the same account number.";
                        return;
                    }
                    var info = new PlayerInfo();
                    info.UniversalPlayerId = UniversalIDTextBox.Text.Trim();
                    var searchPlayer = clientManager.searchPlayer(info);
                    string exclusionPlanName;
                    if (searchPlayer != null && searchPlayer.Count > 0 && UIHelper.IsRestrictedAction(Restrictions.IssueEventBlockManagementReservations, out exclusionPlanName, universalPlayerId: searchPlayer[0].UniversalPlayerId))
                    {
                        UniversalIDTextBox.Text = string.Empty;
                        PlayerNameTextBox.Text = string.Empty;
                        messageLabel.Visibility = Visibility.Visible;
                        messageLabel.Text = string.Format(GlobalConstants.CONFIGURABLE_EXCLUSION_MESSAGE, exclusionPlanName);
                    }
                    else if (searchPlayer != null && searchPlayer.Count > 0 && searchPlayer[0].IsPlayerMerged)
                    {
                        UniversalIDTextBox.Text = "";
                        PlayerNameTextBox.Text = "";
                        messageLabel.Visibility = Visibility.Visible;
                        messageLabel.Text = "Merged Player. Please enter valid Player.";
                    }
                    else if (searchPlayer != null && searchPlayer.Count > 0 && ClientManager.CheckDeceasedFlag(Convert.ToInt64(searchPlayer[0].PlayerId)))
                    {
                        UniversalIDTextBox.Text = "";
                        PlayerNameTextBox.Text = "";
                        messageLabel.Visibility = Visibility.Visible;
                        messageLabel.Text = "Deceased Player. Please enter valid Player.";
                    }
                    else if (searchPlayer != null && searchPlayer.Count > 0 && ClientManager.IsTempPlayer(Convert.ToInt64(searchPlayer[0].PlayerId)))
                    {
                        UniversalIDTextBox.Text = "";
                        PlayerNameTextBox.Text = "";
                        messageLabel.Visibility = Visibility.Visible;
                        messageLabel.Text = "Temp Player. Please enter valid Player.";
                    }
                    else if (searchPlayer != null && searchPlayer.Count > 0 && ClientManager.IsArchivedPlayer(Convert.ToInt64(searchPlayer[0].PlayerId)))
                    {
                        UniversalIDTextBox.Text = "";
                        PlayerNameTextBox.Text = "";
                        messageLabel.Visibility = Visibility.Visible;
                        messageLabel.Text = "Archived Player. Please enter valid Player.";
                    }
                    else if (searchPlayer != null && searchPlayer.Count > 0)
                    {
                        PlayerNameTextBox.Text = searchPlayer[0].FirstName + " " + searchPlayer[0].LastName;
                        messageLabel.Visibility = Visibility.Collapsed;
                        string playerID = searchPlayer[0].PlayerId;
                        ClientManager.EventGuestPlayerIDs = ClientManager.EventGuestPlayerIDs + "," + playerID;
                    }
                    else
                    {
                        UniversalIDTextBox.Text = "";
                        PlayerNameTextBox.Text = "";
                        messageLabel.Visibility = Visibility.Visible;
                        messageLabel.Text = "Invalid Player. Please enter valid Player.";
                    }
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlEventScheduleBlockUniversalId UniversalIDTextBox_OnLostFocus -->" + ex.Message);
            }
        }
    }
}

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
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Client.Manager;
using Infragistics.Controls.Grids;
using ATI.Loyalty.Lite.Entity;
using ATI.Loyalty.Lite.Entity;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlPromotionEventPickX.xaml
    /// </summary>
    public partial class uctlPromotionEventPickX : UserControl
    {
        ClientManager clientManager = new ClientManager();
        string statusMessage = string.Empty;
        bool printEntries = false;

        public uctlPromotionEventPickX()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                ManagePanels();

                PlayerTitleLabel.Text = ClientManager.AccountDetails.PlayerName;
                PlayerIDTitleLabel.Text = "PLAYERID: " + ClientManager.AccountDetails.UniversalId;

                PromotionName.Text = ClientManager.CurrentSelectedPromotionName;
                Arrow.Text = "  >  ";
                PromotionEventName.Text = ClientManager.CurrentSelectedPromotionEventName;

                ADGroupFunctions function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_ADJUSTENTRIES");
                buttonAdjustAwardedEntries.Visibility = function != null ? Visibility.Visible : Visibility.Collapsed;
                buttonAdjustActivatedEntries.Visibility = function != null ? Visibility.Visible : Visibility.Collapsed;

                function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_ACTIVATEENTRIES");
                buttonActivateRemainingEntries.Visibility = function != null ? Visibility.Visible : Visibility.Collapsed;

                printEntries = ClientManager.CurrentSelectedPlayerPromotion.PrintOrVirtual == "P";

                BindDetails();
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerPromotion UserControl_Loaded -->" + ex.Message);
            }

        }

        private void BindDetails()
        {
            PromotionEventEntriesDetail entriesDetail = clientManager.GetPromotionEventEntriesDetail(ClientManager.CurrentSelectedPromoPickXEventId, ClientManager.AccountDetails.PlayerId);

            EntriesEarned.Text = entriesDetail.Earned.ToString();
            EntriesAwarded.Text = entriesDetail.Awarded.ToString();
            TotalEntries.Text = entriesDetail.TotalEntries.ToString();
            EntriesActivated.Text = entriesDetail.Activated.ToString();
            EntriesRemaining.Text = entriesDetail.Remaining.ToString(); //(Convert.ToDecimal(TotalEntries.Text) - Convert.ToDecimal(EntriesActivated.Text)).ToString();

            ClientManager.logEvent(LogLevel.INFO, "uctlPlayerPromotion.xaml loaded.");
        }

        private void ManagePanels()
        {
            PromotionHeaderStackPanel.Visibility = Visibility.Visible;

        }

        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {
            try
            {
                ClientManager.logEvent(LogLevel.INFO, "uctlPlayerPromotion.xaml unloaded.");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerPromotion UserControl_Unloaded -->" + ex.Message);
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
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerPromotion CloseButton_Click -->" + ex.Message);
            }
        }

        private void playerOffersXamlGrid_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {


        }

        private void LblAddActivePromotion_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {

        }

        private void lbViewPromotionDetails_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            try
            {
                ClientManager.AdjustEntries = null;
                if (sender is Label)
                {
                    if (((Label)sender).Name.Equals("buttonAdjustAwardedEntries"))
                    {
                        if ((txtAdjustAwardedEntriesValue.Text == "") || (txtAdjustAwardedEntriesValue.Text == "0")) 
                        {
                            ClientManager.Message = "Adjust awarded entries cannot be blank.";
                            UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                            return;
                        }
                        else 
                        { 
                        ClientManager.ConfirmUpdateMessage = string.Format("Adjust Awarded Entries for {0}", ClientManager.AccountDetails.PlayerName);
                        ClientManager.AdjustEntries = 1;
                        }
                    }
                    else if (((Label)sender).Name.Equals("buttonAdjustActivatedEntries"))
                    {
                        if ((txtAdjustACtivatedEntriesValue.Text == "") || (txtAdjustACtivatedEntriesValue.Text == "0"))
                        {
                            ClientManager.Message = "Adjust activated entries cannot be blank.";
                            UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                            return;
                        }
                        else
                        {
                            ClientManager.ConfirmUpdateMessage = string.Format("Adjust Activated Entries for {0}", ClientManager.AccountDetails.PlayerName);
                            ClientManager.AdjustEntries = 2;
                        }
                    }
                    else if (((Label)sender).Name.Equals("buttonActivateRemainingEntries"))
                    {
                        if ((EntriesRemaining.Text == "") || (EntriesRemaining.Text == "0"))
                        {
                            ClientManager.Message = "Activate remaining entries cannot be blank.";
                            UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                            return;
                        }
                        else
                        {
                            ClientManager.ConfirmUpdateMessage = string.Format("Activate Remaining Entries for {0}", ClientManager.AccountDetails.PlayerName);
                            ClientManager.AdjustEntries = 3;
                        }
                    }
                }

                if (ClientManager.AdjustEntries.HasValue)
                {
                    this.ConfirmBox.Visibility = System.Windows.Visibility.Visible;
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerPromotion UserControl_Loaded -->" + ex.Message);
            }
        }

        private void playerOffersXamlGrid_CellClicked(object sender, CellClickedEventArgs e)
        {
            if (e.Cell.Column.HeaderText.Equals("Restricted"))
            {

            }
        }

        private void PromotionName_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.PLAYERPROMOTION);
        }

        private void PromotionEventName_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.PROMOTION);
        }

        private void ConfirmBox_UserConfirmed()
        {
            decimal entriesActivatedB = 0;
            decimal entriesActivated = 0;
            Decimal.TryParse(EntriesActivated.Text, out entriesActivated);

            ConfirmBox.Visibility = Visibility.Hidden;

            if (ClientManager.AdjustEntries != null && (ClientManager.AdjustEntries == 1 || ClientManager.AdjustEntries == 2))
            {
                switch (ClientManager.AdjustEntries.Value)
                {
                    case 2:
                        ClientManager.OverrideType = ClientManager.OverRideType.AdjustActivated;
                        break;
                    case 1:
                        ClientManager.OverrideType = ClientManager.OverRideType.AdjustAwarded;
                        break;
                }
                AuthorizationBox.Visibility = Visibility.Visible;
            }
            else if (ClientManager.AdjustEntries == 3)
            {
                clientManager.ActivateRemainingEntries(ClientManager.AccountDetails.PlayerId, ClientManager.CurrentSelectedPromoPickXEventId, "SideCar");

                BindDetails();

                Decimal.TryParse(EntriesActivated.Text, out entriesActivatedB);

                if (entriesActivated != entriesActivatedB)
                {
                    statusMessage = "Remaining entries activated";

                    if (printEntries)
                    {
                        InitiatePrintEntries((long)(entriesActivated + 1), (long)entriesActivatedB);
                    }
                }
                else
                {
                    statusMessage = "Remaining entries NOT activated";
                }
            }

        }

        private void AuthorizationBox_UserConfirmed()
        {
            try
            {
                bool returnValue = false;

                bool showMessageBox = true;

                decimal totalEntries = 0;
                decimal entriesAwarded = 0;
                decimal entriesRemaining = 0;

                Decimal.TryParse(EntriesAwarded.Text, out entriesAwarded);
                Decimal.TryParse(TotalEntries.Text, out totalEntries);
                Decimal.TryParse(EntriesRemaining.Text, out entriesRemaining);
                if (ClientManager.AdjustEntries.HasValue)
                {
                    if (ClientManager.ValidatePasswordEntered == null || ClientManager.ValidatePasswordEntered == true)
                    {
                        string cookie =
                            Application.GetCookie(new Uri(Assembly.GetExecutingAssembly().Location + @"\user"));
                        string[] split = cookie.Split(new Char[] { ';' });
                        long reasonCodeID = 0;
                        if (AuthorizationBox.AuthReasonCodeComboBox.SelectedValue != null)
                            reasonCodeID = long.Parse(AuthorizationBox.AuthReasonCodeComboBox.SelectedValue.ToString());

                        if (ClientManager.AdjustEntries.Value == 2)
                        {
                            decimal adjustedValue = 0;
                            Decimal.TryParse(txtAdjustACtivatedEntriesValue.Text, out adjustedValue);
                            if (adjustedValue >= 0) //(adjustedValue + entriesActivated >= 0)
                            {
                                decimal maxAllowed =
                                    clientManager.GetADGroupEntryAdjustmentLimits(ClientManager.adGroupIDs);
                                if (adjustedValue <= maxAllowed)
                                {
                                    returnValue =
                                        clientManager.AdjustActivatedEntries(ClientManager.AccountDetails.PlayerId,
                                                                             ClientManager.
                                                                                 CurrentSelectedPromoPickXEventId,
                                                                             adjustedValue, ClientManager.PropertyID
                                                                             , AuthorizationBox.CommentTextBox.Text
                                                                             , reasonCodeID
                                                                             , split[0].ToString()
                                                                             , true);
                                    if (returnValue)
                                    {
                                        statusMessage = "Adjust Activated Entries Success";

                                        if (printEntries)
                                        {
                                            showMessageBox = false; //Prevent message box from showing in lieu of print box.

                                            decimal activatedEntryCount = 0;
                                            Decimal.TryParse(EntriesActivated.Text, out activatedEntryCount);

                                            InitiatePrintEntries((long)(activatedEntryCount + 1), (long)(activatedEntryCount) + (long)(adjustedValue));
                                        }
                                    }
                                    else
                                    {
                                        statusMessage = clientManager.pr_GetEntryActivationFailMessage(ClientManager.AccountDetails.UniversalId, ClientManager.CurrentSelectedPromotionId, (int)adjustedValue);   
                                    }

                                }
                                else
                                {
                                    if (App.AppMessagesList.Exists(x => x.MsgCode == "ADGpAdjLmt"))
                                        statusMessage =
                                            App.AppMessagesList.Where(x => x.MsgCode == "ADGpAdjLmt").FirstOrDefault().
                                                MsgDesc;
                                    else
                                        statusMessage = "This adjustment amount exceeds your allowed limit";
                                }
                            }
                            else
                                statusMessage = "This adjustment amount is less than zero";
                            txtAdjustACtivatedEntriesValue.Text = "0";
                        }
                        else if (ClientManager.AdjustEntries.Value == 1)
                        {
                            decimal adjustedValue = 0;
                            Decimal.TryParse(txtAdjustAwardedEntriesValue.Text, out adjustedValue);
                            if (adjustedValue + entriesRemaining >= 0)
                            {
                                decimal maxAllowed =
                                    clientManager.GetADGroupEntryAdjustmentLimits(ClientManager.adGroupIDs);
                                if (adjustedValue <= maxAllowed)
                                {
                                    returnValue =
                                        clientManager.AdjustAwardedEntries(ClientManager.AccountDetails.PlayerId,
                                                                           ClientManager.
                                                                               CurrentSelectedPromoPickXEventId,
                                                                           adjustedValue, ClientManager.PropertyID
                                                                             , AuthorizationBox.CommentTextBox.Text
                                                                             , reasonCodeID
                                                                             , split[0].ToString()
                                                                             , true);
                                    if (returnValue)
                                        statusMessage = "Awarded Entries adjusted";
                                    else
                                        statusMessage = "Awarded Entries NOT adjusted";
                                }
                                else
                                {
                                    if (App.AppMessagesList.Exists(x => x.MsgCode == "ADGpAdjLmt"))
                                        statusMessage =
                                            App.AppMessagesList.Where(x => x.MsgCode == "ADGpAdjLmt").FirstOrDefault().
                                                MsgDesc;
                                    else
                                        statusMessage = "This adjustment amount exceeds your allowed limit";
                                }
                            }
                            else
                                statusMessage = "Invalid value.";
                            txtAdjustAwardedEntriesValue.Text = "0";
                        }
                    }
                    ClientManager.Message = statusMessage;
                    if (returnValue)
                    {
                        BindDetails();
                    }

                    if (showMessageBox)
                    {
                        UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                    }
                }

                ClientManager.AdjustEntries = null;
                AuthorizationBox.CommentTextBox.Text = string.Empty;
                AuthorizationBox.PasswordTextBox.Password = string.Empty;
                AuthorizationBox.AuthReasonCodeComboBox.SelectedIndex = -1;
            }
            catch
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in ConfirmBox_UserConfirmed function in uctlLinkPlayer.xaml");
            }
        }


        private void ConfirmBox_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            try
            {
                if (ConfirmBox.Visibility == Visibility.Visible)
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
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPromotionEventPickX ConfirmBox_IsVisibleChanged -->" + ex.Message);
            }
        }

        private void AuthorizationBox_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            try
            {
                if (AuthorizationBox.Visibility == Visibility.Visible)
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
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPromotionEventPickX AuthorizationBox_IsVisibleChanged -->" + ex.Message);
            }
        }

        private void InitiatePrintEntries(long entryStartIndex, long entryEndIndex)
        {
            TicketPrintBox.Visibility = Visibility.Visible;
            TicketPrintBox.StartPrint(entryStartIndex, entryEndIndex);
        }
    }
}

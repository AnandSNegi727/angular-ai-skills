using ATI.Loyalty.Common.Shared.Utilities;
using HALo.SideCar.Client.Manager;
using HALo.SideCar.Client.Utilities;
using HALo.SideCar.Client.ViewModel;
using HALo.SideCar.Entity;
using Infragistics.Controls.Grids;
using ATI.Loyalty.Common.Shared.Enum;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace HALo.SideCar.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlBucketAwards.xaml
    /// </summary>
    public partial class uctlBucketAwards : UserControl
    {
        /// <summary>
        /// The dap player deny
        /// </summary>
        private const string DAP_PLAYER_DENY = "DAPPlDeny";

        ClientManager clientmanger = new ClientManager();
        static bool _Deceased = false;
        static bool _IsTempPlayer = false;
        static bool _Archived = false;

        public uctlBucketAwards()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                ManagePanels();
                DialogTitleLabel.Text = string.Format("{0}                    {1}", ClientManager.AccountDetails.PlayerName, ClientManager.AccountDetails.UniversalId);
                FilterBucketAwards(null, null);               
                _Deceased = ClientManager.CheckDeceasedFlag(ClientManager.AccountDetails.PlayerId);
                _IsTempPlayer = ClientManager.IsTempPlayer(ClientManager.AccountDetails.PlayerId);
                _Archived = ClientManager.IsArchivedPlayer(ClientManager.AccountDetails.PlayerId);
                ClientManager.logEvent(LogLevel.INFO, "uctlBucketAwards.xaml loaded.");

                this.DataContext = new BucketAwardViewModel();
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlBucketAwards UserControl_Loaded -->" + ex.Message);
            }

        }

        private void ManagePanels()
        {
            if (ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_VOIDAWARD") == null) { btnVoidAward.Visibility = Visibility.Collapsed; }
        }

        /// <summary>
        /// Filters the BucketAwards.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void FilterBucketAwards(object sender, RoutedEventArgs e)
        {
            try
            {
                string statusList = string.Empty;
                List<int> propertyIds = null;
                List<short> bucketLists = null;

                statusList = (bool)ShowActive.IsChecked ? "A" : "";
                statusList = (bool)ShowRedeemed.IsChecked ? statusList + ",R" : statusList;
                statusList = (bool)ShowVoided.IsChecked ? statusList + ",V" : statusList;
                statusList = (bool)ShowExpired.IsChecked ? statusList + ",E" : statusList;
                if (statusList.Length > 0 && statusList.Substring(0, 1) == ",")
                    statusList = statusList.Substring(1, statusList.Length - 1);

                var awardVM = (BucketAwardViewModel)this.DataContext;

                if (awardVM != null && awardVM.PropertyName.DropDownItems.Count > 0)
                {
                    var propertyList = awardVM.PropertyName.DropDownItems.Where(x => x.IsSelected && x.ItemId > 0).Select(y => y.ItemId).ToList();
                    propertyIds = propertyList.ConvertAll(i => (int)i);
                }

                if (awardVM != null && awardVM.BucketViewName.DropDownItems.Count > 0)
                {
                    var bucketList = awardVM.BucketViewName.DropDownItems.Where(x => x.IsSelected && x.ItemId > 0).Select(y => y.ItemId).ToList();
                    bucketLists = bucketList.ConvertAll(i => (short)i);
                }

                List<BucketAward> playerAssignedBucketAward = clientmanger.GetPlayerBucketAwards(ClientManager.AccountDetails.PlayerId, statusList, false,
                    bucketLists, propertyIds, PlayerBucketAwardTextBox.Text);

                BindBucketAwards(playerAssignedBucketAward.OrderBy(x=>x.EndDate).ToList());
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, $"Error in  uctlBucketAwards FilterBucketAwards --> {ex}");
            }
        }

        private void BindBucketAwards(List<BucketAward> playerAssignedBucketAward)
        {
            if (playerAssignedBucketAward.IsNullOrEmpty())
            {
                App.getMessage("NoPlOffr");//This message has to be changed
                ClientManager.Message = string.Format(ClientManager.Message, App.DisplayComp.BucketName);
                if (string.IsNullOrEmpty(ClientManager.Message))
                    ClientManager.Message = "No Bucket award found.";

                NoPlayerBucketAwards.Content = ClientManager.Message;
                playerAwardsXamlGrid.Visibility = Visibility.Collapsed;
            }
            else
            {
                playerAwardsXamlGrid.ItemsSource = playerAssignedBucketAward.Select(u => new BucketAward()
                {
                    BucketAwardTypeID = u.BucketAwardTypeID,
                    BucketType = u.BucketType,
                    BucketView = u.BucketView,
                    EndDate = u.EndDate,
                    ID = u.ID,
                    IsKiosk = u.IsKiosk,
                    NAME = u.NAME,
                    PropertyName = u.PropertyName,
                    Restricted = u.Restricted,
                    SourceTransactionId = u.SourceTransactionId,
                    StartDate = u.StartDate,
                    STATUS = u.STATUS,
                    AmountDisplay = clientmanger.GetFormatedBalance(u.Amount, u.BucketView),
                    RemainingDisplay = clientmanger.GetFormatedBalance(u.Remaining, u.BucketView),
                    BucketAwardTransactions = u.BucketAwardTransactions,
                    PrivateAward = u.PrivateAward
                });
                playerAwardsXamlGrid.Visibility = Visibility.Visible;
                NoPlayerBucketAwards.Content = "";               
            }
        }     
              
        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {
            try
            {
                ClientManager.logEvent(LogLevel.INFO, "uctlBucketAwards.xaml unloaded.");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlBucketAwards UserControl_Unloaded -->" + ex.Message);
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
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlBucketAwards CloseButton_Click -->" + ex.Message);
            }
        }

        private void playerAwardsXamlGrid_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (((XamGrid)sender).ActiveItem != null && ((XamGrid)sender).ActiveItem is BucketAward)
            {
                btnAwardDetail.IsEnabled = true;

                if ((((BucketAward)((XamGrid)sender).ActiveItem).STATUS.ToUpper() == "ACTIVE" || ((BucketAward)((XamGrid)sender).ActiveItem).STATUS.ToUpper() == "REDEEMED") && ((BucketAward)((XamGrid)sender).ActiveItem).IsKiosk.ToUpper() != "Y")
                {
                    ADGroupFunctions function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_VOIDAWARD");
                    if (function != null && ((BucketAward)((XamGrid)sender).ActiveItem).BucketAwardTransactions.Count == 0)
                        btnVoidAward.IsEnabled = true;
                }
                else
                    btnVoidAward.IsEnabled = false;


            }
            else
            {
                btnAwardDetail.IsEnabled = false;
                btnVoidAward.IsEnabled = false;
            }
        }

        /// <summary>
        /// Handles the CellClicked event of the playerAwardsXamlGrid control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="CellClickedEventArgs"/> instance containing the event data.</param>
        private void playerAwardsXamlGrid_CellClicked(object sender, CellClickedEventArgs e)
        {
            try
            {
                BucketAward selectedBucketAward = (BucketAward)e.Cell.Row.Data;
                if (e.Cell.Column.Key.Equals("Restricted"))
                {
                    if (selectedBucketAward.Restricted == "R")
                    {
                        try
                        {
                            ClientManager.CurrentlySelectedBlackoutId = selectedBucketAward.BucketAwardTypeID;
                            UIHelper.LoadComponent(this.Parent, UIHelper.BucketAwardBlackout);
                        }
                        catch (Exception ex)
                        {
                            ClientManager.logEvent(LogLevel.ERROR, $"Error in  uctlBucketAwards playerAwardsXamlGrid_CellClicked --> {ex}");
                        }
                    }
                }
                else
                {
                    BucketAward selectedAward = (BucketAward)this.playerAwardsXamlGrid.ActiveItem;
                    if (selectedAward != null && selectedAward is BucketAward)
                    {
                        ClientManager.CurrentSelectedAwardId = selectedAward.ID;
                        ClientManager.CurrentSelectedAwardName = selectedAward.NAME;
                        ClientManager.CurrentSelectedBucketViewName = selectedAward.BucketView;
                        btnAwardDetail.IsEnabled = true;

                        ADGroupFunctions function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_VOIDAWARD");
                        if (function != null)
                        {
                            if (selectedAward.STATUS.ToUpper() != "ACTIVE" && selectedAward.STATUS.ToUpper() != "EXPIRED" && selectedAward.STATUS.ToUpper() != "REDEEMED")
                            {
                                redemptiontransactions.Visibility = Visibility.Collapsed;
                                btnVoidAward.IsEnabled = false;
                                btnVoidAward.Background = Brushes.Silver;
                            }
                            else if (selectedAward.IsKiosk.ToUpper() == "Y")
                            {
                                redemptiontransactions.Visibility = Visibility.Collapsed;
                                btnVoidAward.IsEnabled = false;
                                btnVoidAward.Background = Brushes.Silver;
                            }
                            else
                            {
                                if (selectedAward.STATUS.ToUpper() == "ACTIVE" || selectedAward.STATUS.ToUpper() == "REDEEMED" || selectedAward.STATUS.ToUpper() == "EXPIRED")
                                {
                                    if (selectedAward.BucketAwardTransactions != null && selectedAward.BucketAwardTransactions.Any())
                                    {
                                        btnVoidAward.IsEnabled = false;
                                        redemptiontransactions.Visibility = Visibility.Visible;
                                    }
                                    else
                                    {
                                        redemptiontransactions.Visibility = Visibility.Collapsed;
                                        btnVoidAward.IsEnabled = true;
                                        btnVoidAward.Background = Application.Current.Resources["TitleBackGroundColor"] as SolidColorBrush;
                                    }
                                }

                            }
                        }
                        else
                        {
                            redemptiontransactions.Visibility = Visibility.Collapsed;
                            btnVoidAward.IsEnabled = false;
                            btnVoidAward.Background = Brushes.Silver;
                        }

                    }
                    else
                    {
                        redemptiontransactions.Visibility = Visibility.Collapsed;
                        btnAwardDetail.IsEnabled = false;
                        btnVoidAward.IsEnabled = false;
                        btnAwardDetail.Background = Brushes.Silver;
                        btnVoidAward.Background = Brushes.Silver;
                    }
                }
            }
            catch (Exception)
            {
            }

        }



        private void ConfirmBox_UserConfirmed()
        {
            ConfirmBox.Visibility = Visibility.Hidden;

            BucketAward selectedAward = (BucketAward)this.playerAwardsXamlGrid.ActiveItem;

            if (selectedAward != null)
            {
                if (selectedAward.EndDate.Value.Date < DateTime.Now.Date)
                {
                    MessageBox.Show("Award enddate is already passed.", "ERROR!");
                    return;
                }
                else if ((selectedAward.STATUS == "Redeemed" || (selectedAward.STATUS == "Active" && Convert.ToDecimal(selectedAward.Remaining) > 0 && Convert.ToDecimal(selectedAward.Remaining) < Convert.ToDecimal(selectedAward.Amount))))
                {
                    MessageBox.Show("Award cannot be voided due to invalid award status.", "ERROR!");
                    return;
                }
                string response = clientmanger.VoidByBucketAwardId(Convert.ToInt64(ClientManager.objPlayerSearch.PlayerId), selectedAward.ID ?? 0, ClientManager.LoggedInUserId, ClientManager.PropertyID);
                ConfirmBoxRemove.Visibility = Visibility.Visible;
                if (!string.IsNullOrEmpty(response))
                {
                    MessageBox.Show(response, "ERROR!");
                }
                else
                {
                    ClientManager.Insertcompleted();
                }
            }
        }

        private void btnBucketAwardDetails_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                BucketAward selectedAward = (BucketAward)this.playerAwardsXamlGrid.ActiveItem;
                ClientManager.CurrentSelectedAwardId = selectedAward.ID;
                UIHelper.LoadComponent(this.Parent, UIHelper.BucketAwardDetail);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, $"Error in  uctlBucketAwards btnBucketAwardDetails_Click --> {ex}");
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
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlBucketAwards ConfirmBox_IsVisibleChanged -->" + ex.Message);
            }
        }

        /// <summary>
        /// Handles the OnClick event of the btnAwardTypes control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void btnAwardTypes_OnClick(object sender, RoutedEventArgs e)
        {
            try
            {
                if (ClientManager.objPlayerSearch.IsPlayerMerged || _Deceased || _Archived)
                {
                    App.getMessage(DAP_PLAYER_DENY);
                    ClientManager.Message = ATI.Loyalty.Lite.Client.Resources.Resource.FUNCTION_NOT_ALLOWED;
                    UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                    return;
                }
                else
                {
                    UIHelper.LoadComponent(this.Parent, UIHelper.BucketNotAssignedAward);
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlBucketAwards btnAwardTypes_OnClick -->" + ex.Message);
            }
        }

        private void btnVoidAward_Click(object sender, RoutedEventArgs e)
        {
            if (_Archived)
            {
                App.getMessage(DAP_PLAYER_DENY);
                ClientManager.Message = ATI.Loyalty.Lite.Client.Resources.Resource.FUNCTION_NOT_ALLOWED;
                UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                return;
            }
            else if (UIHelper.ValidatePlayerRestriction(Restrictions.VoidBucketAward, this.Parent))
            {
                return;
            }

            try
            {
                BucketAward selectedAward = (BucketAward)this.playerAwardsXamlGrid.ActiveItem;

                ClientManager.ConfirmUpdateMessage = string.Format("{3} Void award {0} from player {1} - {2}?"
                    , selectedAward.NAME
                    , ClientManager.AccountDetails.PlayerName
                    , ClientManager.AccountDetails.UniversalId
                    , string.Empty
                    );
                ConfirmBox.Visibility = Visibility.Visible;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlBucketAwards UserControl_Loaded -->" + ex.Message);
            }
        }

        private void ConfirmBoxRemove_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {

            if (ConfirmBoxRemove.Visibility == Visibility.Hidden)
            {
                UIHelper.LoadComponent(this.Parent, UIHelper.BucketAwards);
            }
            else
            {
                ConfirmBoxRemove.DialogTitleLabel.Text = "Information";
                ConfirmBoxRemove.MessageTextBlock.Text = string.Format("Bucket Award {0} voided ", ClientManager.CurrentSelectedAwardName);

            }
        }      
        private void playerAwardsXamlGrid_RowExpansionChanged(object sender, RowExpansionChangedEventArgs e)
        {
            btnVoidAward.IsEnabled = false;
        }

        private void SearchAward_Click(object sender, RoutedEventArgs e)
        {
            FilterBucketAwards(null, null);
        }
    }
}

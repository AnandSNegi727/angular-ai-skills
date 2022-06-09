using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Client.ViewModel;
using ATI.Loyalty.Lite.Entity;
using Infragistics.Controls.Grids;
using ATI.Loyalty.Common.Shared.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using static ATI.Loyalty.Lite.Client.Resources.Resource;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Lite.Entity;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlNotAssignedBucketAwards.xaml
    /// </summary>
    public partial class uctlNotAssignedBucketAwards : UserControl
    {
        #region Private Variables
        ClientManager clientmanger = new ClientManager();
        static bool _Deceased = false;
        static bool _IsTempPlayer = false;
        #endregion

        #region Private Constants
        private const string SC_DAPOVERRIDE = "SC_DAPOVERRIDE";
        private const string ACTIVE = "A";
        private const string SC_ASSIGNAWARD = "SC_ASSIGNAWARD";
        private const string SC_VIEWASSIGNPRIVATEAWARD = "SC_VIEWASSIGNPRIVATEAWARD";
        private const string ISPRIVATECOLUMNHEADERTEXT = "Private";
        private const string PRIVATEAWARDCMBOXALL = "Select All";
        private const string PRIVATEAWARDCMBOXYES = "Yes";
        private const string PRIVATEAWARDCMBOXNO = "No";
        #endregion

        public uctlNotAssignedBucketAwards()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Handles the Loaded event of the UserControl control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {                
                BindPrivateComboBox();
                DialogTitleLabel.Text = $"{ClientManager.AccountDetails.PlayerName}                    {ClientManager.AccountDetails.UniversalId}";           
                FilterOffers(null, null);
                _Deceased = ClientManager.CheckDeceasedFlag(ClientManager.AccountDetails.PlayerId);
                _IsTempPlayer = ClientManager.IsTempPlayer(ClientManager.AccountDetails.PlayerId);
                
                ClientManager.logEvent(LogLevel.INFO, "uctlBucketAwards.xaml loaded.");
                this.DataContext = new BucketAwardViewModel();
                TogglePrivateAwardByPermission();
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlBucketAwards UserControl_Loaded -->" + ex.Message);
            }

        }
        
        private void FilterOffers(object sender, RoutedEventArgs e)
        {
            try
            {
                btnAddAward.IsEnabled = false;
                btnAddAward.Background = Brushes.Silver;

                List<int> propertyIds = null;
                List<short> bucketLists = null;

                string statusList = string.Empty;

                statusList = (bool)ShowActive.IsChecked ? "A" : "";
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

                List<BucketAward> playerAssignedBucketAward = clientmanger.GetNotAssignedBucketAward(ClientManager.AccountDetails.PlayerId, statusList, bucketLists, propertyIds, PlayerAwardTextBox.Text, !IsViewAssignPrivateAwardPermissionExist() ? false : IsPrivateAward());

                BindBucketAwards(playerAssignedBucketAward.OrderBy(x => x.EndDate).ToList());
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerAssignedOffers FilterOffers -->" + ex.Message);
            }
        }

        private void BindBucketAwards(List<BucketAward> playerAssignedBucketAward)
        {
            if (playerAssignedBucketAward.Count == 0)
            {
                App.getMessage("NoPlOffr");//This message has to be changed
                ClientManager.Message = string.Format(ClientManager.Message, App.DisplayComp.BucketName);
                if (string.IsNullOrEmpty(ClientManager.Message))
                    ClientManager.Message = "No award found.";

                NoPlayerOffers.Content = ClientManager.Message;
                playerNotAssignedAwardsXamlGrid.Visibility = Visibility.Collapsed;
            }
            else
            {
                playerNotAssignedAwardsXamlGrid.ItemsSource = playerAssignedBucketAward;
                playerNotAssignedAwardsXamlGrid.Visibility = Visibility.Visible;
                NoPlayerOffers.Content = "";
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

        /// <summary>
        /// Handles the PreviewMouseLeftButtonUp event of the playerAwardsXamlGrid control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="MouseButtonEventArgs"/> instance containing the event data.</param>
        private void playerAwardsXamlGrid_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (((XamGrid)sender).ActiveItem != null && ((XamGrid)sender).ActiveItem is BucketAward)
            {
                if (((BucketAward)((XamGrid)sender).ActiveItem).STATUS.Equals(ACTIVE, StringComparison.InvariantCultureIgnoreCase))
                {
                    if (((BucketAward)((XamGrid)sender).ActiveItem).IsKiosk.Equals("Y"))
                    {
                        btnAddAward.IsEnabled = false;
                        btnAddAward.Background = Brushes.Silver;
                    }
                    else
                    {
                        ADGroupFunctions function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.Equals(SC_ASSIGNAWARD, StringComparison.InvariantCultureIgnoreCase));
                        btnAddAward.IsEnabled = function != null;
                        if (btnAddAward.IsEnabled)
                        {
                            btnAddAward.Background = (System.Windows.Media.Brush)(new System.Windows.Media.BrushConverter().ConvertFrom(App.ColorTheme));
                        }
                    }

                }
                else
                {
                    btnAddAward.IsEnabled = false;
                    btnAddAward.Background = Brushes.Silver;
                }
            }
            else
            {
                btnAddAward.IsEnabled = false;
                btnAddAward.Background = Brushes.Silver;
            }
        }

        private void OfferDetails_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            try
            {
                if (OfferDetails.Visibility == Visibility.Visible)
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
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerAssignedOffers AuthorizationBox_IsVisibleChanged -->" + ex.Message);
            }
        }

        /// <summary>
        /// Handles the CellClicked event of the playerAwardsXamlGrid control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="Infragistics.Controls.Grids.CellClickedEventArgs" /> instance containing the event data.</param>
        private void playerAwardsXamlGrid_CellClicked(object sender, CellClickedEventArgs e)
        {
            BucketAward selectedAward = (BucketAward)this.playerNotAssignedAwardsXamlGrid.ActiveItem;
            lblOfferReserve.Content = string.Empty;
            if (selectedAward != null && selectedAward is BucketAward)
            {
                ClientManager.CurrentSelectedUnAssignedAwardId = selectedAward.ID;
                ClientManager.CurrentSelectedAwardName = selectedAward.NAME;

                if (((BucketAward)((XamGrid)sender).ActiveItem).STATUS.Equals(ACTIVE, StringComparison.InvariantCultureIgnoreCase) && string.IsNullOrEmpty(selectedAward.IsKiosk))
                {
                    ADGroupFunctions function = null;
                    if (((BucketAward)((XamGrid)sender).ActiveItem).PrivateAward.Equals(GlobalConstants.Yes))
					{
                         function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.Equals(SC_VIEWASSIGNPRIVATEAWARD, StringComparison.InvariantCultureIgnoreCase));
                    }
					else
					{
                         function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.Equals(SC_ASSIGNAWARD, StringComparison.InvariantCultureIgnoreCase));
                    }
                    
                    btnAddAward.IsEnabled = function != null;
                    if (btnAddAward.IsEnabled)
                    {
                        btnAddAward.Background = (System.Windows.Media.Brush)(new System.Windows.Media.BrushConverter().ConvertFrom(App.ColorTheme));
                    }
                }
                else
                {
                    btnAddAward.IsEnabled = false;
                    btnAddAward.Background = Brushes.Silver;
                }
            }
            else
            {
                btnAddAward.IsEnabled = false;
                btnAddAward.Background = Brushes.Silver;
            }
        }

        private void OfferRestrictions_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (OfferRestrictions.Visibility == Visibility.Visible)
            {
                List<OfferRestrictions> restrictions = ClientManager.GetOfferRestrictions(ClientManager.CurrentSelectedOfferMasterId.Value);
                this.OfferRestrictions.offrRestrictions.ItemsSource = restrictions;
            }
        }

        private void ConfirmBox_UserConfirmed()
        {
            int bucketViewId = 0;
            ConfirmBox.Visibility = Visibility.Hidden;

            BucketAward selectedAward = (BucketAward)this.playerNotAssignedAwardsXamlGrid.ActiveItem;

            if (selectedAward != null)
            {
                bucketViewId = selectedAward.BucketViewID;           	

                long bucketAwardId = clientmanger.usp_UC_PL_BucketAward_Insert(selectedAward.ID ?? 0, ClientManager.AccountDetails.PlayerId, ClientManager.LoggedInUserId, ClientManager.PropertyID, selectedAward.StartDate, selectedAward.EndDate);
                ConfirmBoxRemove.Visibility = Visibility.Visible;
                if (bucketAwardId > 0)
                {
                    string response = clientmanger.AddPlayerAward(ClientManager.AccountDetails.PlayerId, bucketAwardId, bucketViewId);
                    if (!string.IsNullOrEmpty(response) && (response.Contains(GlobalConstants.TAMPERED) || response.Contains(GlobalConstants.FROZEN)))
                    {
                        MessageBox.Show(response, "ERROR!");                       
                    }
                    else if (!string.IsNullOrEmpty(response))
                    {
                        //For adverse Testing scenario
                        if (response.Equals(GlobalConstants.SERVICE_ERROR_RESPONSE_MESSAGE, StringComparison.OrdinalIgnoreCase))
                            response = GlobalConstants.SERVICE_ERROR_MESSAGE;

                        MessageBox.Show(response, "ERROR!");
                    }
                    else
                    {
                        MessageBox.Show($"You have added {selectedAward.NAME} to player {ClientManager.AccountDetails.PlayerName}", "SUCCESS!");
                    }
                }
                else
                {
                    MessageBox.Show(ERROR_MESSAGE, "ERROR!");
                }
                ClientManager.Insertcompleted();
            }
        }

        private void btnOfferDetails_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                BucketAward selectedAward = (BucketAward)this.playerNotAssignedAwardsXamlGrid.ActiveItem;
                ClientManager.CurrentSelectedAwardId = selectedAward.ID;
                UIHelper.LoadComponent(this.Parent, UIHelper.BucketAwardDetail);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerAssignedOffers UserControl_Loaded -->" + ex.Message);
            }
        }

        private void btnReturn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.BucketAwards);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerAssignedOffers UserControl_Loaded -->" + ex.Message);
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
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlAllOffers ConfirmBox_IsVisibleChanged -->" + ex.Message);
            }
        }

        private void btnAddAward_OnClick(object sender, RoutedEventArgs e)
        {
            try
            {
                if (UIHelper.ValidatePlayerRestriction(Restrictions.IssueBucketAwards, this.Parent))
                {
                    return;
                }

                BucketAward selectedAward = (BucketAward)this.playerNotAssignedAwardsXamlGrid.ActiveItem;

                ClientManager.ConfirmUpdateMessage = string.Format("{3} Add award {0} to player {1} - {2}?"
                    , selectedAward.NAME
                    , ClientManager.AccountDetails.PlayerName
                    , ClientManager.AccountDetails.UniversalId
                    , lblOfferReserve.Content
                    );
                ConfirmBox.Visibility = Visibility.Visible;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlAllOffers UserControl_Loaded -->" + ex.Message);
            }
        }

        private void ConfirmBoxRemove_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (ConfirmBoxRemove.Visibility == Visibility.Hidden)
            {
                UIHelper.LoadComponent(this.Parent, UIHelper.BucketNotAssignedAward);
            }
            else
            {
                ConfirmBoxRemove.DialogTitleLabel.Text = "Information";
                ConfirmBoxRemove.MessageTextBlock.Text = string.Format("You've added {0} to player {1}", ClientManager.CurrentSelectedAwardName, ClientManager.AccountDetails.PlayerName);
                UIHelper.LoadComponent(this.Parent, UIHelper.BucketNotAssignedAward);

            }
        }            

        private void SearchAward_Click(object sender, RoutedEventArgs e)
        {
            FilterOffers(null, null);
        }
        private bool IsViewAssignPrivateAwardPermissionExist()
        {
            return ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == SC_VIEWASSIGNPRIVATEAWARD) != null;
        }
        private void BindPrivateComboBox()
        {
            PrivateCmbBox.Items.Add(PRIVATEAWARDCMBOXALL);
            PrivateCmbBox.Items.Add(PRIVATEAWARDCMBOXYES);
            PrivateCmbBox.Items.Add(PRIVATEAWARDCMBOXNO);
        }
        private bool? IsPrivateAward()
        {
            bool? isPrivate = null;
            if (!IsViewAssignPrivateAwardPermissionExist())
                return isPrivate;
            string privateCombobox = PrivateCmbBox.SelectedValue.ToString();
            isPrivate = privateCombobox == PRIVATEAWARDCMBOXALL ? isPrivate : privateCombobox == PRIVATEAWARDCMBOXYES ? true : false;
            return isPrivate;
        }

        private void TogglePrivateAwardByPermission()
        {
            PrivateCmbBox.Visibility = DialogLabelMessagePrivate.Visibility = Visibility.Visible; SearchNotAssignedAward.Margin = new Thickness(900, 0, 0, 0);
            if (!IsViewAssignPrivateAwardPermissionExist())
            {
                PrivateCmbBox.Visibility = DialogLabelMessagePrivate.Visibility = Visibility.Collapsed;
                SearchNotAssignedAward.Margin = new Thickness(630, 0, 0, 0);
                if (playerNotAssignedAwardsXamlGrid.Rows.Count > 0)
                    playerNotAssignedAwardsXamlGrid.Columns.Where(x => x.HeaderText == ISPRIVATECOLUMNHEADERTEXT).FirstOrDefault().Visibility = Visibility.Collapsed;
            }
        }
    }
}

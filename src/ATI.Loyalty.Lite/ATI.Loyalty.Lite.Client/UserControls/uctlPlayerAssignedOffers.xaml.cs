using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Enum;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Client.ViewModel;
using ATI.Loyalty.Lite.Entity;
using Infragistics.Controls.Grids;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlPlayerAssignedOffers.xaml
    /// </summary>
    public partial class uctlPlayerAssignedOffers : UserControl
    {
        private const string TEMP_PLAYER_MSG = "Temp player can not redeem offer";
        private const string OFR_REDEEM_MSG = "Offer cannot be redeemed before {0}";
        private const string BTN_OFFER_REDEEM_ERROR = "Error in uctlPlayerAssignedOffers btnOfferRedeem_Click -->";
        private const string Deceased_PLAYER_MSG = "Deceased player can not be redeem offer";

        /// <summary>
        /// The dap player deny
        /// </summary>
        private const string DAP_PLAYER_DENY = "DAPPlDeny";

        ClientManager clientmanger = new ClientManager();
        static bool _Deceased = false;
        static bool _Archived = false;
        static bool _TempPlayer = false;
        public uctlPlayerAssignedOffers()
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
                ManagePanels();
                lblOfferReserve.Content = string.Empty;
                DialogTitleLabel.Text = string.Format("{0}{1}", ClientManager.AccountDetails.PlayerName, ClientManager.AccountDetails.UniversalId);
                if (ClientManager.PlayerOffersFilterState != null)
                {
                    ShowActive.IsChecked = ClientManager.PlayerOffersFilterState.Active;
                    ShowRedeemed.IsChecked = ClientManager.PlayerOffersFilterState.Redeemed;
                    ShowReserved.IsChecked = ClientManager.PlayerOffersFilterState.Reserved;
                    ShowVoided.IsChecked = ClientManager.PlayerOffersFilterState.Voided;
                    ShowExpired.IsChecked = ClientManager.PlayerOffersFilterState.Expired;
                }
                else
                {
                    ClientManager.SetPlayerOffersFilterState(ShowActive.IsChecked.GetValueOrDefault()
                        , ShowRedeemed.IsChecked.GetValueOrDefault(),
                        ShowReserved.IsChecked.GetValueOrDefault(),
                        ShowVoided.IsChecked.GetValueOrDefault(),
                        ShowExpired.IsChecked.GetValueOrDefault());
                }
                FilterOffers(null, null);

                ADGroupFunctions function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_OFFERPLAYERSCANBARCODE");
                if (function != null)
                    btnScanBarcode.IsEnabled = true;
                _Deceased = ClientManager.CheckDeceasedFlag(ClientManager.AccountDetails.PlayerId);
                _Archived = ClientManager.IsArchivedPlayer(ClientManager.AccountDetails.PlayerId);
                _TempPlayer =  ClientManager.IsTempPlayer(ClientManager.AccountDetails.PlayerId);
                ClientManager.logEvent(LogLevel.INFO, "uctlPlayerAssignedOffers.xaml loaded.");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerAssignedOffers UserControl_Loaded -->" + ex.ToString());
            }

        }

        private void ManagePanels()
        {
            AddActiveOfferStackPanel.Visibility = Visibility.Visible;
            if (ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_VIEWALLOFFERS") == null)
                AddActiveOfferStackPanel.Visibility = Visibility.Collapsed;
        }

        /// <summary>
        /// Filters the offers.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void FilterOffers(object sender, RoutedEventArgs e)
        {
            try
            {
                var vm = (MultiSelectSearchFiltersVM)this.DataContext;

                List<long> selectedPropIds = vm.PropertyViewModel.DropDownItems.Where(x => x.IsSelected && x.ItemId > 0).Select(y => y.ItemId).ToList();
                List<long> allProperty = vm.PropertyViewModel.DropDownItems.Where(x => !x.IsSelected && x.ItemId > 0).Select(y => y.ItemId).ToList();

                string propId = selectedPropIds.Count > 0 ? string.Join(",", selectedPropIds) : string.Join(",", allProperty);

                if (!string.IsNullOrEmpty(txtFromDate.Text) && !string.IsNullOrEmpty(txtToDate.Text))
                {
                    DateTime startDate = Convert.ToDateTime(txtFromDate.Text);
                    DateTime endDate = Convert.ToDateTime(txtToDate.Text);
                    if (startDate > endDate)
                    {
                        playerOffersXamlGrid.ItemsSource = null;
                        playerOffersXamlGrid.Visibility = Visibility.Collapsed;
                        NoPlayerOffers.Content = "No player Offer found";
                        ClientManager.Message = GlobalConstants.INVALID_DATE_RANGE;
                        ClientManager.Title = "Validation";
                        btnOfferDelete.IsEnabled = false;
                        btnOfferDelete.Background = Brushes.Silver;
                        btnOfferRedeem.IsEnabled = false;
                        btnOfferRedeem.Background = Brushes.Silver;
                        btnOfferReserve.IsEnabled = false;
                        btnOfferReserve.Background = Brushes.Silver;
                        btnOfferDetails.IsEnabled = false;
                        btnOfferDetails.Background = Brushes.Silver;
                        UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                        Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;
                        return;
                    }
                }
                string statusList = string.Empty;

                statusList = (bool)ShowActive.IsChecked ? "1" : "";
                statusList = (bool)ShowRedeemed.IsChecked ? statusList + ",2" : statusList;
                statusList = (bool)ShowVoided.IsChecked ? statusList + ",3" : statusList;
                statusList = (bool)ShowExpired.IsChecked ? statusList + ",5" : statusList;
                statusList = (bool)ShowReserved.IsChecked ? statusList + ",6" : statusList;
                if (statusList.Length > 0 && statusList.Substring(0, 1) == ",")
                    statusList = statusList.Substring(1, statusList.Length - 1);

                List<Offer> playerAssignedOffers = clientmanger.GetPlayerOffers(ClientManager.AccountDetails.PlayerId, ClientManager.PropertyID, propId, statusList, txtOfferName.Text,
                                                                                        txtFromDate.SelectedDate, txtToDate.SelectedDate);

                BindOffers(playerAssignedOffers);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerAssignedOffers FilterOffers -->" + ex.ToString());
            }
        }

        private void BindOffers(List<Offer> playerAssignedOffers)
        {
            if (playerAssignedOffers.Count == 0)
            {
                App.getMessage("NoPlOffr");//This message has to be changed
                ClientManager.Message = string.Format(ClientManager.Message, App.DisplayComp.BucketName);
                if (string.IsNullOrEmpty(ClientManager.Message))
                    ClientManager.Message = "No player offer found.";

                NoPlayerOffers.Content = ClientManager.Message;
                playerOffersXamlGrid.Visibility = Visibility.Collapsed;
            }
            else
            {
                playerOffersXamlGrid.ItemsSource = playerAssignedOffers;
                playerOffersXamlGrid.Visibility = Visibility.Visible;
                NoPlayerOffers.Content = "";
            }
        }

        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {
            try
            {
                ClientManager.PlayerOffersFilterState = null;
                ClientManager.logEvent(LogLevel.INFO, "uctlPlayerAssignedOffers.xaml unloaded.");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerAssignedOffers UserControl_Unloaded -->" + ex.ToString());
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
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlChoiceCompEarnings CloseButton_Click -->" + ex.ToString());
            }
        }

        private void playerOffersXamlGrid_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (((XamGrid)sender).ActiveItem != null && ((XamGrid)sender).ActiveItem is Offer)
            {
                btnOfferDetails.IsEnabled = true;

                if (((Offer)((XamGrid)sender).ActiveItem).Status.ToUpper() == "ACTIVE")
                {
                    ADGroupFunctions function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_DELETEPLAYEROFFER");
                    if (function != null)
                        btnOfferDelete.IsEnabled = true;
                }
                else
                    btnOfferDelete.IsEnabled = false;


            }
            else
            {
                btnOfferDetails.IsEnabled = false;
                btnOfferDelete.IsEnabled = false;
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
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerAssignedOffers AuthorizationBox_IsVisibleChanged -->" + ex.ToString());
            }
        }

        private void LblAddActiveOffer_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (_Deceased || _Archived || ClientManager.objPlayerSearch.IsPlayerMerged)
            {
                ClientManager.Message = string.Format("Function not allowed due to account status");
                UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                return;
            }
            else if (UIHelper.ValidatePlayerRestriction(Restrictions.IssueOffer, this.Parent))
            {
                return;
            }

            ClientManager.SetPlayerOffersFilterState(ShowActive.IsChecked.GetValueOrDefault()
                        , ShowRedeemed.IsChecked.GetValueOrDefault(),
                        ShowReserved.IsChecked.GetValueOrDefault(),
                        ShowVoided.IsChecked.GetValueOrDefault(),
                        ShowExpired.IsChecked.GetValueOrDefault());
            UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.ALLOFFERS);
        }

        /// <summary>
        /// Checks the permission.
        /// </summary>
        /// <param name="selectedOffer">The selected offer.</param>
        private void CheckPermission(Offer selectedOffer)
        {
            bool isPrivateOffer = selectedOffer.PrivateOffer.Equals(GlobalConstants.Yes, StringComparison.InvariantCultureIgnoreCase);

            ADGroupFunctions function = null;

            if (isPrivateOffer)
            {
                function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_REDEEMPLAYERPRIVATEOFFER");
                EnableDisableRedeemButtonForOffer(selectedOffer, function);
            }
            else
            {
                function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_REDEEMPLAYEROFFER");
                EnableDisableRedeemButtonForOffer(selectedOffer, function);
            }
        }        

        /// <summary>
        /// Handles the CellClicked event of the playerOffersXamlGrid control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="CellClickedEventArgs"/> instance containing the event data.</param>
        private void playerOffersXamlGrid_CellClicked(object sender, CellClickedEventArgs e)
        {
            Offer selectedOffer = (Offer)this.playerOffersXamlGrid.ActiveItem;
            lblOfferReserve.Content = string.Empty;
            if (selectedOffer != null && selectedOffer is Offer)
            {
                ClientManager.CurrentSelectedOfferName = selectedOffer.OfferName;
                btnOfferDetails.IsEnabled = true;
                var info = new PlayerInfo();
                info.UniversalPlayerId = ClientManager.AccountDetails.UniversalId;
                ClientManager clientManager = new ClientManager();
                ADGroupFunctions function = null;
                bool _enableDeleteBtn = false;

                bool isPrivateOffer = selectedOffer.PrivateOffer.Equals(GlobalConstants.Yes, StringComparison.InvariantCultureIgnoreCase);

                if (selectedOffer.PrivateOffer.Equals(GlobalConstants.Yes, StringComparison.InvariantCultureIgnoreCase))
                {
                    function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_DELETEPLAYERPRIVATEOFFER");
                }
                else
                {
                    function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_DELETEPLAYEROFFER");
                }
                _enableDeleteBtn = function != null;
                if (selectedOffer.Status.ToUpper() == "REDEEMED")
                {
                    _enableDeleteBtn = false;
                }

                if (_enableDeleteBtn)
                {
                    btnOfferDelete.IsEnabled = true;
                    btnOfferDelete.Background = Application.Current.Resources["TitleBackGroundColor"] as SolidColorBrush;
                }
                else
                {
                    btnOfferDelete.IsEnabled = false;
                    btnOfferDelete.Background = Brushes.Silver;
                }               

                if (isPrivateOffer)
                {
                    function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_RESERVEPLAYERPRIVATEOFFER");

                    EnableDisableReserveButtonForOffer(selectedOffer, function);
                }
                else
                {
                    function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_RESERVEPLAYEROFFER");

                    EnableDisableReserveButtonForOffer(selectedOffer, function);
                }

                if (e.Cell.Column.Key.Equals("Restricted"))
                {
                    if (selectedOffer.Restricted.Equals("R"))
                    {
                        ClientManager.CurrentSelectedOfferMasterId = selectedOffer.OfferMasterId;
                        ClientManager.CurrentSelectedPlayerOfferId = selectedOffer.PlayerOfferID;
                        this.OfferRestrictions.Visibility = Visibility.Visible;
                        btnOfferRedeem.IsEnabled = false;
                        btnOfferRedeem.Background = Brushes.Silver;
                        btnOfferReserve.IsEnabled = false;
                        btnOfferRedeem.Background = Brushes.Silver;
                    }
                }

                //BEGIN
                CheckPermission(selectedOffer);
            }
            else
            {
                btnOfferDetails.IsEnabled = false;
                btnOfferDelete.IsEnabled = false;
                btnOfferRedeem.IsEnabled = false;
                btnOfferReserve.IsEnabled = false;
                btnOfferRedeem.Background = Brushes.Silver;
                btnOfferReserve.Background = Brushes.Silver;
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

        private void btnOfferDelete_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_Archived)
                {
                    App.getMessage(DAP_PLAYER_DENY);
                    UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                }
                else if (UIHelper.ValidatePlayerRestriction(Restrictions.DeleteOffer, this.Parent))
                {
                    return;
                }
                else
                {
                    Offer selectedOffer = (Offer)this.playerOffersXamlGrid.ActiveItem;
                    lblOfferReserve.Content = string.Empty;
                    ClientManager.ConfirmUpdateMessage = string.Format("delete offer {0} for player {1} - {2}?"
                        , selectedOffer.OfferName
                        , ClientManager.AccountDetails.PlayerName
                        , ClientManager.AccountDetails.UniversalId);
                    ConfirmBox.Visibility = Visibility.Visible;
                }

            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlAllOffers UserControl_Loaded -->" + ex.ToString());
            }
        }

        private void ConfirmBox_UserConfirmed()
        {
            ConfirmBox.Visibility = Visibility.Hidden;
            if (Convert.ToString(lblOfferReserve.Content) == "Reserve" || Convert.ToString(lblOfferReserve.Content) == "Unreserve")
            {
                ClientManager.OverrideType = ClientManager.OverRideType.ReserveOffer;
            }
            else
            {
                ClientManager.OverrideType = ClientManager.OverRideType.DeleteOffer;
            }
            AuthorizationBox.Visibility = Visibility.Visible;
        }

        private void btnOfferDetails_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Offer selectedOffer = (Offer)this.playerOffersXamlGrid.ActiveItem;
                ClientManager.CurrentSelectedOfferMasterId = selectedOffer.OfferMasterId;
                ClientManager.CurrentSelectedPlayerOfferId = selectedOffer.PlayerOfferID;
                ClientManager.SetPlayerOffersFilterState(ShowActive.IsChecked.GetValueOrDefault()
                        , ShowRedeemed.IsChecked.GetValueOrDefault(),
                        ShowReserved.IsChecked.GetValueOrDefault(),
                        ShowVoided.IsChecked.GetValueOrDefault(),
                        ShowExpired.IsChecked.GetValueOrDefault());
                UIHelper.LoadComponent(this.Parent, UIHelper.PLAYEROFFERDETAILS);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerAssignedOffers UserControl_Loaded -->" + ex.ToString());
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
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlAllOffers ConfirmBox_IsVisibleChanged -->" + ex.ToString());
            }
        }

        private void AuthorizationBox_AuthorizationConfirmed()
        {
            string cookie = Application.GetCookie(new Uri(Assembly.GetExecutingAssembly().Location + @"\user"));
            string[] split = cookie.Split(new Char[] { ';' });

            Offer selectedOffer = (Offer)this.playerOffersXamlGrid.ActiveItem;

            if (selectedOffer != null)
            {
                if (Convert.ToString(lblOfferReserve.Content) == "Reserve")
                {
                    clientmanger.ReserverPlayerOffer(selectedOffer.PlayerOfferID ?? 0, true, ClientManager.LogedInUser, ClientManager.ValidateComments, ClientManager.AccountDetails.PlayerId, ClientManager.PropertyID, ClientManager.ConfirmReasonCodeId, ClientManager.ValidatePasswordEntered
                        , ClientManager.Source, ClientManager.PropertyID, ClientManager.LogedInUser, ClientManager.LogedInUser, DateTime.Now);
                    ConfirmBoxRemove.Visibility = Visibility.Visible;
                }
                else if (Convert.ToString(lblOfferReserve.Content) == "Unreserve")
                {
                    clientmanger.ReserverPlayerOffer(selectedOffer.PlayerOfferID ?? 0, false, ClientManager.LogedInUser, ClientManager.ValidateComments, ClientManager.AccountDetails.PlayerId, ClientManager.PropertyID, ClientManager.ConfirmReasonCodeId, ClientManager.ValidatePasswordEntered
                        , ClientManager.Source, ClientManager.PropertyID, ClientManager.LogedInUser, ClientManager.LogedInUser, DateTime.Now);
                    ConfirmBoxRemove.Visibility = Visibility.Visible;
                }
                else
                {

                    clientmanger.RemovePlayerOffer(selectedOffer.PlayerOfferID ?? 0, ClientManager.LogedInUser, ClientManager.Source, ClientManager.PropertyID, ClientManager.LogedInUser, ClientManager.LogedInUser, DateTime.Now, selectedOffer.OfferType, ClientManager.AccountDetails.PlayerId,
                        ClientManager.ValidateComments, ClientManager.ConfirmReasonCodeId, ClientManager.ValidatePasswordEntered);
                    ConfirmBoxRemove.Visibility = Visibility.Visible;
                }
            }
        }

        private void AuthorizationBox_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {

            try
            {
                if (AuthorizationBox.Visibility == Visibility.Visible)
                {
                    DialogPanel.IsEnabled = true;
                }
                else
                {
                    DialogPanel.IsEnabled = true;
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlAllOffers AuthorizationBox_IsVisibleChanged -->" + ex.ToString());
            }
        }

        /// <summary>
        /// Handles the OnClick event of the BtnOfferRedeem control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void BtnOfferRedeem_OnClick(object sender, RoutedEventArgs e)
        {
            try
            {
                lblOfferReserve.Content = string.Empty;
                ClientManager.Message = string.Empty;
                Offer selectedOffer = (Offer)this.playerOffersXamlGrid.ActiveItem;
                DateTime propertyNow = ClientManager.usp_UC_X_Property_CurrentDatetime(ClientManager.PropertyID);
                if (selectedOffer.FromDate > propertyNow)
                {
                    ClientManager.Message = string.Format(OFR_REDEEM_MSG, selectedOffer.FromDate);
                    UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                }
                else if (_TempPlayer)
                {
                    ClientManager.Message = TEMP_PLAYER_MSG;
                    UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                }
                else if (_Deceased)
                {
                    ClientManager.Message = Deceased_PLAYER_MSG;
                    UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                }
                else if (_Archived)
                {
                    App.getMessage(DAP_PLAYER_DENY);
                    UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                }
                else if (UIHelper.ValidatePlayerRestriction(Restrictions.RedeemOffer, this.Parent))
                {
                    return;
                }
                else
                {
                    ClientManager.CurrentSelectedOfferMasterId = selectedOffer.OfferMasterId;
                    ClientManager.CurrentSelectedPlayerOfferId = selectedOffer.PlayerOfferID;
                    ClientManager.SetPlayerOffersFilterState(ShowActive.IsChecked.GetValueOrDefault()
                        , ShowRedeemed.IsChecked.GetValueOrDefault(),
                        ShowReserved.IsChecked.GetValueOrDefault(),
                        ShowVoided.IsChecked.GetValueOrDefault(),
                        ShowExpired.IsChecked.GetValueOrDefault());
                    UIHelper.LoadComponent(this.Parent, UIHelper.REDEEMOFFER);
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, BTN_OFFER_REDEEM_ERROR + ex.ToString());
            }
        }
        private void BtnOfferReserve_OnClick(object sender, RoutedEventArgs e)
        {
            if (Convert.ToString(btnOfferReserve.Content) == "Reserve Offer")
            {
                if (UIHelper.ValidatePlayerRestriction(Restrictions.ReserveOffer, this.Parent))
                {
                    return;
                }
                else if (_Deceased || _Archived || ClientManager.objPlayerSearch.IsPlayerMerged)
                {
                    ClientManager.Message = ATI.Loyalty.Lite.Client.Resources.Resource.FUNCTION_NOT_ALLOWED;
                    UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                    return;
                }
                else
                {
                    lblOfferReserve.Content = "Reserve";
                }
            }
            else
                lblOfferReserve.Content = "Unreserve";

            try
            {
                Offer selectedOffer = (Offer)this.playerOffersXamlGrid.ActiveItem;

                ClientManager.ConfirmUpdateMessage = string.Format("{3} offer {0} for player {1} - {2}?"
                    , selectedOffer.OfferName
                    , ClientManager.AccountDetails.PlayerName
                    , ClientManager.AccountDetails.UniversalId
                    , lblOfferReserve.Content
                    );
                ConfirmBox.Visibility = Visibility.Visible;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlAllOffers UserControl_Loaded -->" + ex.ToString());
            }
        }

        private void ConfirmBoxRemove_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {

            if (ConfirmBoxRemove.Visibility == Visibility.Hidden)
            {
                ClientManager.SetPlayerOffersFilterState(ShowActive.IsChecked.GetValueOrDefault()
                    , ShowRedeemed.IsChecked.GetValueOrDefault(),
                    ShowReserved.IsChecked.GetValueOrDefault(),
                    ShowVoided.IsChecked.GetValueOrDefault(),
                    ShowExpired.IsChecked.GetValueOrDefault());
                UIHelper.LoadComponent(this.Parent, UIHelper.PLAYEROFFERS);
            }
            else
            {
                if (Convert.ToString(lblOfferReserve.Content) == "Reserve")
                {
                    ConfirmBoxRemove.DialogTitleLabel.Text = "Information";
                    ConfirmBoxRemove.MessageTextBlock.Text = string.Format("Reserved {0} for player {1}", ClientManager.CurrentSelectedOfferName, ClientManager.AccountDetails.PlayerName);
                }
                else if (Convert.ToString(lblOfferReserve.Content) == "Unreserve")
                {
                    ConfirmBoxRemove.DialogTitleLabel.Text = "Information";
                    ConfirmBoxRemove.MessageTextBlock.Text = string.Format("Unreserved {0} for player {1}", ClientManager.CurrentSelectedOfferName, ClientManager.AccountDetails.PlayerName);
                }
                else
                {
                    ConfirmBoxRemove.DialogTitleLabel.Text = "Information";
                    ConfirmBoxRemove.MessageTextBlock.Text = string.Format("Removed {0} from player {1}", ClientManager.CurrentSelectedOfferName, ClientManager.AccountDetails.PlayerName);
                }
            }
        }

        /// <summary>
        /// Handles the Click event of the btnScanBarcode control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void btnScanBarcode_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (ClientManager.objPlayerSearch.IsPlayerMerged || _Deceased || _Archived)
                {
                    App.getMessage(DAP_PLAYER_DENY);
                    ClientManager.Message = ATI.Loyalty.Lite.Client.Resources.Resource.FUNCTION_NOT_ALLOWED;
                    UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                }

                else if (UIHelper.ValidatePlayerRestriction(Restrictions.IssueOffer, this.Parent))
                {
                    return;
                }
                else
                {
                    ClientManager.SetPlayerOffersFilterState(ShowActive.IsChecked.GetValueOrDefault()
                        , ShowRedeemed.IsChecked.GetValueOrDefault(),
                        ShowReserved.IsChecked.GetValueOrDefault(),
                        ShowVoided.IsChecked.GetValueOrDefault(),
                        ShowExpired.IsChecked.GetValueOrDefault());
                    UIHelper.LoadComponent(this.Parent, UIHelper.OFFERREDEEMBYBARCODE);
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlPlayerAssignedOffers btnScanBarcode_Click -->" + ex.ToString());
            }
        }

        private void Search_Click(object sender, RoutedEventArgs e)
        {
            Mouse.OverrideCursor = System.Windows.Input.Cursors.Wait;
            var vm = (MultiSelectSearchFiltersVM)this.DataContext;

            List<long> selectedPropIds = vm.PropertyViewModel.DropDownItems.Where(x => x.IsSelected && x.ItemId > 0).Select(y => y.ItemId).ToList();
            List<long> allProperty = vm.PropertyViewModel.DropDownItems.Where(x => !x.IsSelected && x.ItemId > 0).Select(y => y.ItemId).ToList();

            string propId = selectedPropIds.Count > 0 ? string.Join(",", selectedPropIds) : string.Join(",", allProperty);

            if (!string.IsNullOrEmpty(txtFromDate.Text) && !string.IsNullOrEmpty(txtToDate.Text))
            {
                DateTime startDate = Convert.ToDateTime(txtFromDate.Text);
                DateTime endDate = Convert.ToDateTime(txtToDate.Text);
                if (startDate > endDate)
                {
                    playerOffersXamlGrid.ItemsSource = null;
                    playerOffersXamlGrid.Visibility = Visibility.Collapsed;
                    NoPlayerOffers.Content = "No player Offer found";
                    ClientManager.Message = GlobalConstants.INVALID_DATE_RANGE;
                    ClientManager.Title = "Validation";
                    btnOfferDelete.IsEnabled = false;
                    btnOfferDelete.Background = Brushes.Silver;
                    btnOfferRedeem.IsEnabled = false;
                    btnOfferRedeem.Background = Brushes.Silver;
                    btnOfferReserve.IsEnabled = false;
                    btnOfferReserve.Background = Brushes.Silver;
                    btnOfferDetails.IsEnabled = false;
                    btnOfferDetails.Background = Brushes.Silver;
                    UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                    Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;
                    return;
                }
            }
            string statusList = string.Empty;

            statusList = (bool)ShowActive.IsChecked ? "1" : "";
            statusList = (bool)ShowRedeemed.IsChecked ? statusList + ",2" : statusList;
            statusList = (bool)ShowVoided.IsChecked ? statusList + ",3" : statusList;
            statusList = (bool)ShowExpired.IsChecked ? statusList + ",5" : statusList;
            statusList = (bool)ShowReserved.IsChecked ? statusList + ",6" : statusList;
            if (statusList.Length > 0 && statusList.Substring(0, 1) == ",")
                statusList = statusList.Substring(1, statusList.Length - 1);

            List<Offer> playerAssignedOffers = clientmanger.GetPlayerOffers(ClientManager.AccountDetails.PlayerId, ClientManager.PropertyID, propId, statusList, txtOfferName.Text,
                                                                                        txtFromDate.SelectedDate, txtToDate.SelectedDate);
            if (playerAssignedOffers == null || (playerAssignedOffers != null && playerAssignedOffers.Count == 0))
            {
                btnOfferDelete.IsEnabled = false;
                btnOfferDelete.Background = Brushes.Silver;
                btnOfferRedeem.IsEnabled = false;
                btnOfferRedeem.Background = Brushes.Silver;
                btnOfferReserve.IsEnabled = false;
                btnOfferReserve.Background = Brushes.Silver;
                btnOfferDetails.IsEnabled = false;
                btnOfferDetails.Background = Brushes.Silver;
            }
            BindOffers(playerAssignedOffers);
            Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;
        }

        private void EnableDisableReserveButtonForOffer(Offer selectedOffer, ADGroupFunctions function)
        {
            if (function != null)
            {
                if (selectedOffer.Reservable && selectedOffer.Status.ToUpper() == "ACTIVE" && !selectedOffer.IsCurrentlyRestricted)
                {
                    btnOfferReserve.IsEnabled = true;
                    btnOfferReserve.Background = Application.Current.Resources["TitleBackGroundColor"] as SolidColorBrush;
                    btnOfferReserve.Content = "Reserve Offer";
                }
                else if (selectedOffer.Reservable && selectedOffer.Status.ToUpper() == "RESERVED" && !selectedOffer.IsCurrentlyRestricted)
                {
                    btnOfferReserve.IsEnabled = true;
                    btnOfferReserve.Background = Application.Current.Resources["TitleBackGroundColor"] as SolidColorBrush;
                    btnOfferReserve.Content = "Unreserve Offer";
                }
                else
                {
                    btnOfferReserve.IsEnabled = false;
                    btnOfferReserve.Background = Brushes.Silver;
                }
            }
            else
            {
                btnOfferReserve.IsEnabled = false;
                btnOfferReserve.Background = Brushes.Silver;
            }
        }

        private void EnableDisableRedeemButtonForOffer(Offer selectedOffer, ADGroupFunctions function)
        {
            if (function != null)
            {
                if (selectedOffer.WebAppRedeemable == false || !(selectedOffer.Status.ToUpper() == "ACTIVE" || selectedOffer.Status.ToUpper() == "RESERVED") || selectedOffer.IsCurrentlyRestricted == true)
                {
                    btnOfferRedeem.IsEnabled = false;
                    btnOfferRedeem.Background = Brushes.Silver;
                }
                else
                {
                    btnOfferRedeem.IsEnabled = true;
                    btnOfferRedeem.Background = Application.Current.Resources["TitleBackGroundColor"] as SolidColorBrush;
                }
            }
            else
            {
                btnOfferRedeem.IsEnabled = false;
                btnOfferRedeem.Background = Brushes.Silver;
            }
        }
    }
}

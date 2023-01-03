using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Client.ViewModel;
using ATI.Loyalty.Lite.Entity;
using Infragistics.Controls.Grids;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using static ATI.Loyalty.Lite.Client.Resources.Resource;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlPlayerAddActiveOffer.xaml
    /// </summary>
    public partial class uctAllOffers : UserControl
    {
        ClientManager clientmanger = new ClientManager();
        decimal? offerAmount = 0;
        List<Offer> playerAssignedOffers = null;
        private const string VIEWASSIGNPLAYERPRIVATEOFFERPERMISSION = "SC_VIEWASSIGNPLAYERPRIVATEOFFER";
        private const string ISPRIVATECOLUMNHEADERTEXT = "Private";
        private const string PRIVATEOFFERCMBOXALL = "Select All";
        private const string PRIVATEOFFERCMBOXYES = "Yes";
        private const string PRIVATEOFFERCMBOXNO = "No";
        public uctAllOffers()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {                
                if (IsViewAssignPrivateOfferPermissionExist())
                    BindPrivateComboBox();
                DialogTitleLabel.Text = string.Format("{0}                     {1}", ClientManager.AccountDetails.PlayerName, ClientManager.AccountDetails.UniversalId);
                BindUnAssignedOffers();
                ClientManager.logEvent(LogLevel.INFO, "uctAllOffers.xaml loaded.");
                //Try changing the button themes
                AuthorizationBox.YesButton.Style = null;
                AuthorizationBox.CancelButton.Style = null;

                AuthorizationBox.YesButton.Foreground = Brushes.White;
                AuthorizationBox.YesButton.Width = 50;
                AuthorizationBox.YesButton.Background = Brushes.Black;
                AuthorizationBox.CancelButton.Foreground = Brushes.White;
                AuthorizationBox.CancelButton.Width = 50;
                AuthorizationBox.CancelButton.Background = Brushes.Black;
                ConfirmBox.YesButton.Style = null;
                ConfirmBox.CancelButton.Style = null;
                ConfirmBox.YesButton.Foreground = Brushes.White;
                ConfirmBox.YesButton.Width = 50;
                ConfirmBox.YesButton.Background = Brushes.Black;
                ConfirmBox.CancelButton.Foreground = Brushes.White;
                ConfirmBox.CancelButton.Width = 50;
                ConfirmBox.CancelButton.Background = Brushes.Black;
                TogglePrivateOfferByPermission();
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctAllOffers UserControl_Loaded -->" + ex.Message);
            }
        }

        private void BindPrivateComboBox()
        {
            PrivateCmbBox.Items.Add(PRIVATEOFFERCMBOXALL);
            PrivateCmbBox.Items.Add(PRIVATEOFFERCMBOXYES);
            PrivateCmbBox.Items.Add(PRIVATEOFFERCMBOXNO);
        }        

        private void BindUnAssignedOffers(int skip = 0, int top = 1000, bool isPageChanged = false)
        {
            bool? isPrivate = IsPrivateOffer();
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
                    allOffersXamGrid.ItemsSource = null;
                    NoOffers.Content = "No active Offer exist";
                    ClientManager.Message = GlobalConstants.INVALID_DATE_RANGE;
                    ClientManager.Title = "Validation";
                    UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                    Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;
                    return;
                }
            }

            if (isPageChanged && ClientManager.allOffer.Count > 0 && top <= ClientManager.allOffer.Count)
            {
                playerAssignedOffers = ClientManager.allOffer;
            }
            else
            {
                skip = isPageChanged ? ClientManager.allOffer.Count : skip;
                top = isPageChanged && top > ClientManager.allOffer.Count ? top - ClientManager.allOffer.Count : top;

                playerAssignedOffers = clientmanger.GetAllActiveOffersNotAssociatedToPlayer(ClientManager.AccountDetails.PlayerId, ClientManager.PropertyID, skip: skip, top: top, propertyIds: propId, offerName: txtOfferName.Text, fromDate: txtFromDate.SelectedDate, 
                    toDate: txtToDate.SelectedDate, isPrivate: !IsViewAssignPrivateOfferPermissionExist() ? false : isPrivate);

                if (isPageChanged && playerAssignedOffers != null && playerAssignedOffers.Any())
                {
                    ClientManager.allOffer.AddRange(playerAssignedOffers.Where(x => ClientManager.allOffer.FirstOrDefault(y => y.OfferMasterId == x.OfferMasterId) == null).ToList());
                }
                else if (playerAssignedOffers != null && playerAssignedOffers.Any())
                {
                    ClientManager.allOffer = new List<Offer>(playerAssignedOffers);
                }
                else if (!isPageChanged && (playerAssignedOffers == null || !playerAssignedOffers.Any()))
                {
                    ClientManager.allOffer = new List<Offer>();
                }
                playerAssignedOffers = ClientManager.allOffer;
            }
            if (playerAssignedOffers.IsNullOrEmpty())
            {
                lbViewOfferDetails.IsEnabled = false;
                lbAddPlayerToOffer.IsEnabled = false;
                allOffersXamGrid.ItemsSource = playerAssignedOffers;
                App.getMessage("NoActOffr");//This message has to be changed
                ClientManager.Message = string.Format(ClientManager.Message, App.DisplayComp.BucketName);
                NoOffers.Content = ClientManager.Message;
            }
            else
            {
                allOffersXamGrid.ItemsSource = null;
                allOffersXamGrid.ItemsSource = playerAssignedOffers;
                allOffersXamGrid.Visibility = Visibility.Visible;
                NoOffers.Content = "";
            }
        }

        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {
            try
            {
                ClientManager.logEvent(LogLevel.INFO, "uctAllOffers.xaml unloaded.");
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctAllOffers UserControl_Unloaded -->" + ex.Message);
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
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlChoiceCompEarnings CloseButton_Click -->" + ex.Message);
            }
        }

        private void ConfirmBox_UserConfirmed()
        {
            ConfirmBox.Visibility = Visibility.Hidden;
            ClientManager.OverrideType = ClientManager.OverRideType.AssignOffer;
            AuthorizationBox.Visibility = Visibility.Visible;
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

        private void AuthorizationBox_AuthorizationConfirmed()
        {
            try
            {
                long reasonCodeID = 0;
                if (AuthorizationBox.AuthReasonCodeComboBox.SelectedValue != null)
                    reasonCodeID = long.Parse(AuthorizationBox.AuthReasonCodeComboBox.SelectedValue.ToString());

                var selectedOffer = playerAssignedOffers.FirstOrDefault(x => x.OfferMasterId.Equals(ClientManager.CurrentSelectedOfferMasterId.Value));
                string Source = ClientManager.Source;
                long PropertyId = ClientManager.PropertyID;
                string AuthorizerId = ClientManager.LogedInUser;

                long playerOfferId = clientmanger.AssignOfferToPlayer(selectedOffer
                   , ClientManager.AccountDetails.PlayerId
                   , ClientManager.PropertyID
                   , AuthorizationBox.CommentTextBox.Text
                   , reasonCodeID
                   , ClientManager.LogedInUser
                   , true, Source, PropertyId, AuthorizerId);
                if (playerOfferId > 0)
                {
                    BindUnAssignedOffers();
                    if (playerOfferId != long.MaxValue)
                        ClientManager.Message = string.Format("You've added {0} to player {1}", ClientManager.CurrentSelectedOfferName, ClientManager.AccountDetails.PlayerName);
                    else
                        ClientManager.Message = GlobalConstants.SERVICE_ERROR_MESSAGE;

                    ClientManager.OfferStatusTitle = "Information";
                }
                else
                    ClientManager.Message = string.Format("Failed adding player {0} - {1} to {2}", ClientManager.AccountDetails.PlayerName, ClientManager.AccountDetails.PlayerId, ClientManager.CurrentSelectedOfferName);
            }
            catch (Exception ex)
            {
                ClientManager.Message = string.Format("Failed adding player {0} - {1} to {2} and Error :{3}", ClientManager.AccountDetails.PlayerName, ClientManager.AccountDetails.PlayerId, ClientManager.CurrentSelectedOfferName, ex.Message);
            }

            //Rebind the grid with latest data

            UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOXOFFERS);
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
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlAllOffers AuthorizationBox_IsVisibleChanged -->" + ex.Message);
            }
        }

        private void allOffersXamGrid_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (((XamGrid)sender).ActiveItem != null && ((XamGrid)sender).ActiveItem is Offer)
            {
                lbViewOfferDetails.IsEnabled = true;
                lbAddPlayerToOffer.IsEnabled = true;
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
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlAllOffers AuthorizationBox_IsVisibleChanged -->" + ex.Message);
            }
        }

        private void lbViewOfferDetails_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            try
            {
                Offer selectedOffer = (Offer)this.allOffersXamGrid.ActiveItem;
                ClientManager.CurrentSelectedOfferMasterId = selectedOffer.OfferMasterId;
                ClientManager.CurrentSelectedPlayerOfferId = selectedOffer.PlayerOfferID;
                ClientManager.CurrentLoadControl = UIHelper.ALLOFFERS;
                OfferDetails.Visibility = Visibility.Visible;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctAllOffers UserControl_Loaded -->" + ex.Message);
            }
        }

        private void lbAddPlayerToOffer_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            try
            {
                string offerName = ((Offer)(this.allOffersXamGrid.ActiveItem)).OfferName;
                ClientManager.CurrentSelectedOfferMasterId = ((Offer)(this.allOffersXamGrid.ActiveItem)).OfferMasterId.Value;
                ClientManager.CurrentSelectedOfferName = ((Offer)(this.allOffersXamGrid.ActiveItem)).OfferName;
                offerAmount = ((Offer)(this.allOffersXamGrid.ActiveItem)).Amount;

                ClientManager.ConfirmUpdateMessage = string.Format("add {0} - {1} to {2}"
                    , ClientManager.AccountDetails.PlayerName
                    , ClientManager.AccountDetails.UniversalId, offerName);
                ConfirmBox.Visibility = Visibility.Visible;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlAllOffers UserControl_Loaded -->" + ex.Message);
            }
        }

        private void lbCancelAddToPlayer_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            try
            {
                UIHelper.RemoveAndLoadComponent(this.Parent, UIHelper.PLAYEROFFERS);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlAllOffers UserControl_Loaded -->" + ex.Message);
            }
        }

        private void allOffersXamGrid_CellClicked(object sender, CellClickedEventArgs e)
        {
            Offer selectedOffer = (Offer)this.allOffersXamGrid.ActiveItem;
            ADGroupFunctions function = null;
            if (e.Cell.Column.HeaderText.Equals("Restricted"))
            {                
                if (selectedOffer.Restricted.Equals("R"))
                {
                    ClientManager.CurrentSelectedOfferMasterId = selectedOffer.OfferMasterId;
                    ClientManager.CurrentSelectedPlayerOfferId = selectedOffer.PlayerOfferID;
                    this.OfferRestrictions.Visibility = Visibility.Visible;
                }  
            }

            if (selectedOffer.PrivateOffer.Equals(GlobalConstants.No))            
                 function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == "SC_ADDPLAYERTOOFFER");
            else if (selectedOffer.PrivateOffer.Equals(GlobalConstants.Yes))            
                 function = ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == VIEWASSIGNPLAYERPRIVATEOFFERPERMISSION);                
            
            if (function != null)
                lbAddPlayerToOffer.Visibility = Visibility.Visible;
            else
                lbAddPlayerToOffer.Visibility = Visibility.Collapsed;
        }

        private void OfferRestrictions_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (OfferRestrictions.Visibility == Visibility.Visible)
            {
                List<OfferRestrictions> restrictions = ClientManager.GetOfferRestrictions(ClientManager.CurrentSelectedOfferMasterId.Value);
                this.OfferRestrictions.offrRestrictions.ItemsSource = restrictions;
            }

        }
        private void Search_Click(object sender, RoutedEventArgs e)
        {
            BindUnAssignedOffers();
        }
        private void allOffersXamGrid_PageIndexChanged(object sender, PageChangedEventArgs e)
        {
            int pageCount = 10;
            int pageSize = allOffersXamGrid.PagerSettings.PageSize;
            int pageIndex = allOffersXamGrid.PagerSettings.CurrentPageIndex;
            int topRecords;

            if (pageIndex % pageCount == 0)
            {
                topRecords = pageIndex * pageSize + 1;
            }
            else if ((pageIndex - pageIndex % pageCount) <= 0)
            {
                topRecords = pageCount * pageSize + 1;
            }
            else
            {
                topRecords = ((pageIndex - pageIndex % pageCount) + pageCount) * pageSize + 1;
            }

            BindUnAssignedOffers(0, topRecords, true);
        }

        private bool? IsPrivateOffer()
        {
            bool? isPrivate = null;
            if (!IsViewAssignPrivateOfferPermissionExist())
                return isPrivate;
            string privateCombobox = PrivateCmbBox.SelectedValue.ToString();
            isPrivate = privateCombobox == PRIVATEOFFERCMBOXALL ? isPrivate : privateCombobox == PRIVATEOFFERCMBOXYES ? true : false;
            return isPrivate;
        }

        private void TogglePrivateOfferByPermission()
        {
            string message = SECONDARY_AUTHORIZATION_MESSAGE;
            PrivateCmbBox.Visibility = DialogLabelPrivateOffer.Visibility = Visibility.Visible; Search.Margin = new Thickness(790, 0, 0, 0);
            if (!IsViewAssignPrivateOfferPermissionExist())
            {
                PrivateCmbBox.Visibility = DialogLabelPrivateOffer.Visibility = Visibility.Collapsed;
                Search.Margin = new Thickness(675, 0, 0, 0);
                if (allOffersXamGrid.Rows.Count > 0)
                    allOffersXamGrid.Columns.Where(x => x.HeaderText == ISPRIVATECOLUMNHEADERTEXT).FirstOrDefault().Visibility = Visibility.Collapsed;
            }
        }

        private bool IsViewAssignPrivateOfferPermissionExist()
        {
            return ClientManager.allowedPermissions.Find(a => a.ADGroupFunctionDesc.ToUpper() == VIEWASSIGNPLAYERPRIVATEOFFERPERMISSION) != null;
        }


    }
}

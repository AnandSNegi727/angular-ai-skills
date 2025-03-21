using System;
using System.Collections.ObjectModel;
using System.Data;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Ati.Buckets.Models.Enums;
using GiftPointsRedemptionClient.Common;
using GiftPointsRedemptionClient.DAL;
using GiftPointsRedemptionClient.Entities;
using GiftPointsRedemptionClient.Logging;
using ATI.Loyalty.Common.Business.System.Configuration;
using ATI.Loyalty.Common.Shared.Helpers;

namespace GiftPointsRedemptionClient.Controls
{
    /// <summary>
    /// Interaction logic for uctlChekout.xaml
    /// </summary>
    /// <seealso cref="System.Windows.Controls.UserControl" />
    /// <seealso cref="System.Windows.Markup.IComponentConnector" />
    public partial class UctlCartAction
    {
        /// <summary>
        /// Initialize Control's Component
        /// </summary>
        public UctlCartAction()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Set Up Control's behaviour for CheckOut OR Inventory Failure OR
        /// Insufficient Balance OR Success
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void UctlCartAction_OnLoaded(object sender, RoutedEventArgs e)
        {
            DataContext = App.ObjAwardPurchasesDetail.ActiveAppMessages;
            btn1.Background = Application.Current.Resources["ButtonDefaultBackground"] as SolidColorBrush;
            btn2.Background = Application.Current.Resources["ButtonDefaultBackground"] as SolidColorBrush;
            btn3.Background = Application.Current.Resources["ButtonDefaultBackground"] as SolidColorBrush;
            switch (App.ObjAwardPurchasesDetail.ActiveAppMessages.MessageType)
            {
                case AppMessageType.RemoveManualItemFromShoppingCart:
                    btn1TextBlock.Text = MessageConstants.BtnYes;
                    btn2TextBlock.Text = MessageConstants.BtnNo;
                    btn1.Visibility = Visibility.Visible;
                    btn2.Visibility = Visibility.Visible;
                    btn1.Click += YesRemoveItemFromShoppingCart;
                    btn2.Click += NoRemoveItemFromShoppingCart;
                    break;
                case AppMessageType.DiscardCurrentManualItem:
                    btn1TextBlock.Text = MessageConstants.BtnYes;
                    btn2TextBlock.Text = MessageConstants.BtnNo;
                    btn1.Visibility = Visibility.Visible;
                    btn2.Visibility = Visibility.Visible;
                    btn1.Click += YesDiscardCurrentManualItem;
                    btn2.Click += NoDiscardCurrentManualItem;
                    break;
                case AppMessageType.ReadyToCheckOut:
                    btn1TextBlock.Text = MessageConstants.BtnScanMoreItem;
                    btn2TextBlock.Text = MessageConstants.BtnReturntoShoppingCart;
                    btn3TextBlock.Text = MessageConstants.BtnCheckOut;
                    btn3.Background = Application.Current.Resources["ButtonProminentBackground"] as SolidColorBrush;
                    btn1.Visibility = Visibility.Visible;
                    btn2.Visibility = Visibility.Visible;
                    btn3.Visibility = Visibility.Visible;
                    btn1.Click += ScanMoreReadyToCheckOut;
                    btn2.Click += GoToShoppingCartReadyToCheckOut;
                    btn3.Click += DoCheckOut;
                    break;
                case AppMessageType.RemoveTheDropShipAddress:
                    btn1TextBlock.Text = MessageConstants.BtnYes;
                    btn2TextBlock.Text = MessageConstants.BtnNo;
                    btn1.Visibility = Visibility.Visible;
                    btn2.Visibility = Visibility.Visible;
                    btn1.Click += YesRemoveTheDropShipAddress;
                    btn2.Click += NoRemoveTheDropShipAddress;
                    break;
                case AppMessageType.SaveDropShipAddress:
                    btn1TextBlock.Text = MessageConstants.BtnYes;
                    btn2TextBlock.Text = MessageConstants.BtnNo;
                    btn1.Visibility = Visibility.Visible;
                    btn2.Visibility = Visibility.Visible;
                    btn1.Click += YesSaveDropShipAddress;
                    btn2.Click += NoSaveDropShipAddress;
                    break;
                case AppMessageType.DiscardAddressChanges:
                    btn1TextBlock.Text = MessageConstants.BtnYes;
                    btn2TextBlock.Text = MessageConstants.BtnNo;
                    btn1.Visibility = Visibility.Visible;
                    btn2.Visibility = Visibility.Visible;
                    btn1.Click += YesDiscardAddressChanges;
                    btn2.Click += NoDiscardAddressChanges;
                    break;
                case AppMessageType.LogOut:
                    btn1TextBlock.Text = MessageConstants.BtnLogOut;
                    btn2TextBlock.Text = MessageConstants.BtnClearCart;
                    btn3TextBlock.Text = MessageConstants.BtnCheckOut;
                    btn3.Background = Application.Current.Resources["ButtonProminentBackground"] as SolidColorBrush;
                    btn1.Visibility = Visibility.Visible;
                    btn2.Visibility = Visibility.Visible;
                    btn3.Visibility = Visibility.Visible;
                    btn1.Click += DoLogOut;
                    btn2.Click += ClearShoppingCart;
                    btn3.Click += DoCheckOut;
                    break;
                case AppMessageType.InsufficientBalance:
                    btn1TextBlock.Text = MessageConstants.BtnReturntoShoppingCart;
                    btn1.Visibility = Visibility.Visible;
                    btn1.Click += GoToShoppingCartReadyToCheckOut;
                    break;
                case AppMessageType.InventoryFailed:
                    btn1TextBlock.Text = MessageConstants.BtnReturntoShoppingCart;
                    btn1.Visibility = Visibility.Visible;
                    btn1.Click += GoToShoppingCartReadyToCheckOut;
                    break;
                case AppMessageType.TransactionSuccess:
                    btn1TextBlock.Text = MessageConstants.BtnScanMoreItem;
                    btn1.Visibility = Visibility.Visible;
                    btn1.Click += ScanMoreAfterCheckout;
                    btn2TextBlock.Text = MessageConstants.BtnPrintReceipt; 
                    btn2.Visibility = Visibility.Visible;
                    btn2.Click += PrintReceipt;               
                    break;
                case AppMessageType.AddresssMustBeAvailable:
                    btn1TextBlock.Text = MessageConstants.BtnOk;
                    btn1.Visibility = Visibility.Visible;
                    btn1.Click += OKAddresssMustBeAvailable;
                    break;
                case AppMessageType.RemoveSelectedItemFromShoppingCart:
                    btn1TextBlock.Text = MessageConstants.BtnYes;
                    btn2TextBlock.Text = MessageConstants.BtnNo;
                    btn1.Visibility = Visibility.Visible;
                    btn2.Visibility = Visibility.Visible;
                    btn1.Click += YesRemoveSelectedItemFromShoppingCart;
                    btn2.Click += NoRemoveSelectedItemFromShoppingCart;
                    break;
                case AppMessageType.TransactionFailed:
                    btn1TextBlock.Text = MessageConstants.BtnReturntoShoppingCart;
                    btn1.Visibility = Visibility.Visible;
                    btn1.Click += GoToShoppingCartReadyToCheckOut;
                    break;
                case AppMessageType.InvalidQtyInShoppingCart:
                    btn1TextBlock.Text = MessageConstants.BtnReturntoShoppingCart;
                    btn1.Visibility = Visibility.Visible;
                    btn1.Click += GoToShoppingCartReadyToCheckOut;
                    break;
                case AppMessageType.Exceptions:
                    btn1TextBlock.Text = MessageConstants.BtnOk;
                    btn1.Visibility = Visibility.Visible;
                    btn1.Click += ShutDownApplication;
                    break;
            }
        }

        #region Remove Manual Item From Shopping Cart Alert Action
        /// <summary>
        /// Event for removing Item from Shopping Cart
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void YesRemoveItemFromShoppingCart(object sender, RoutedEventArgs e)
        {
            App.ObjAwardPurchasesDetail.ActivePrizeInfo = new PrizeInfo();
            ControlUtility.Redirect(ControlConstants.UcShoppingCart);
        }

        /// <summary>
        /// Event for not removing Item from Shopping Cart
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void NoRemoveItemFromShoppingCart(object sender, RoutedEventArgs e)
        {
            ControlUtility.Redirect(ControlConstants.UcSelectItemManually);
        }
        #endregion

        #region Discard Current Manual Item Alert Action
        /// <summary>
        /// Event for Discarding item
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void YesDiscardCurrentManualItem(object sender, RoutedEventArgs e)
        {
            App.ObjAwardPurchasesDetail.ActivePrizeInfo = new PrizeInfo();
            ControlUtility.Redirect(ControlConstants.UcShoppingCart);
        }

        /// <summary>
        /// Event for not Discarding item
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void NoDiscardCurrentManualItem(object sender, RoutedEventArgs e)
        {
            ControlUtility.Redirect(ControlConstants.UcSelectItemManually);
        }
        #endregion

        #region Ready To Check Out Alert Action
        /// <summary>
        /// Scan more item
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void ScanMoreReadyToCheckOut(object sender, RoutedEventArgs e)
        {
            App.ObjAwardPurchasesDetail.ActivePrizeInfo = new PrizeInfo();            
            ControlUtility.Redirect(ControlConstants.UcScanItem);
        }

        /// <summary>
        /// Scan more item after CheckOut
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void ScanMoreAfterCheckout(object sender, RoutedEventArgs e)
        {
            App.ObjAwardPurchasesDetail.PlayerInformation = PlayerDal.FindPlayer(App.ObjAwardPurchasesDetail.PlayerInformation.UniversalPlayerId);
            App.ObjAwardPurchasesDetail.ActivePrizeInfo = new PrizeInfo();
            App.ObjAwardPurchasesDetail.ActiveShippingAddress = new ShippingAddress();
            App.ObjAwardPurchasesDetail.ShoppingCart = new ObservableCollection<PrizeInfo>();
            App.ObjAwardPurchasesDetail.IsShoppingCartRedeemed = false;
            ControlUtility.Redirect(ControlConstants.UcScanItem);
        }

        /// <summary>
        /// Go to shopping cart to CheckOut
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void GoToShoppingCartReadyToCheckOut(object sender, RoutedEventArgs e)
        {
            ControlUtility.Redirect(ControlConstants.UcShoppingCart);
        }

        /// <summary>
        /// Logic to CheckOut the items
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void DoCheckOut(object sender, RoutedEventArgs e)
        {
            //Lets Validate and CheckOut
           
            bool inventoryAdjustmentDone = false;
            bool inventoryAdjustmentRequired = false;
            string csv = String.Join(",", App.ObjAwardPurchasesDetail.ShoppingCart.Select(x => x.PrizeId.ToString()));
            var pInventory = PrizeDal.GetPrizeInventory(csv);
            string error = string.Empty;


            #region  Inventory Defined

            //Validating balance limit irrespective of OnHandLimit or DropShipLimit defined for prize inventory.
            error = ValidatePrizes(App.ObjAwardPurchasesDetail);

            if (pInventory.Any(x => !x.OnHandNoLimit && !x.DropShipNoLimit))
            {
                inventoryAdjustmentRequired = true;
                int cartItemCount = App.ObjAwardPurchasesDetail.ShoppingCart.Count;

                #region max adjustment for balance
                if (string.IsNullOrEmpty(error))
                {
                    error = ValidatePrizesByDropShip(App.ObjAwardPurchasesDetail);
                }
                #endregion               
            }
            #endregion
            
            
            
            if (inventoryAdjustmentRequired && inventoryAdjustmentDone)
            {
                LoggingManager.LogEvent(LogLevel.Info, string.Format(MessageConstants.MsgErrPlayerInsufficientInventory, App.ObjAwardPurchasesDetail.PlayerInformation.UniversalPlayerId));
                App.ObjAwardPurchasesDetail.ActiveAppMessages.Message = MessageConstants.MsgRunOutOfItems;
                App.ObjAwardPurchasesDetail.ActiveAppMessages.MessageType = AppMessageType.InventoryFailed;
                App.ObjAwardPurchasesDetail.HeaderMessage = MessageConstants.HeaderMsgInventoryProblem;
                ControlUtility.Redirect(ControlConstants.UcCartMessage);
            }
            else
            {        
            
                if (!string.IsNullOrEmpty(error))
                {                    
                    LoggingManager.LogEvent(LogLevel.Info, string.Format(MessageConstants.MsgErrPlayerInsufficientBalance, App.ObjAwardPurchasesDetail.PlayerInformation.UniversalPlayerId));
                    App.ObjAwardPurchasesDetail.ActiveAppMessages.Message = error;
                    App.ObjAwardPurchasesDetail.ActiveAppMessages.MessageType = AppMessageType.InvalidQtyInShoppingCart;
                    App.ObjAwardPurchasesDetail.HeaderMessage = MessageConstants.HeaderMsgBalanceHasChanged;
                    ControlUtility.Redirect(ControlConstants.UcCartMessage);
                }
                else
                {
                    long errorCode = 0;                    
                    long redemptionId = 0;
                    long playerId = App.ObjAwardPurchasesDetail.PlayerInformation.PlayerId;
                    long propertyID = App.ObjAwardPurchasesDetail.PlayerInformation.PropertyID;

                    var eventIds = App.ObjAwardPurchasesDetail.ShoppingCart.Select(x => x.EventDefinitionId).Distinct().ToList();
                    foreach ( var eventId in eventIds)
                    {
                        var prizes = App.ObjAwardPurchasesDetail.ShoppingCart.Where(X => X.EventDefinitionId == eventId).ToList();
                        var groupMasterId = prizes?.FirstOrDefault()?.GroupMasterId;
                        redemptionId = PrizeDal.InsertPrizeRedemptions(App.ObjAwardPurchasesDetail.PlayerInformation,  prizes, eventId, ref errorCode, ref error, groupMasterId);
                        if (redemptionId > 0 && string.IsNullOrEmpty(error))
                        {
                            try
                            {
                                int userId = 0;
                                ConfigurationBLL _bll = new ConfigurationBLL();
                                bool userAdded = _bll.MergeUser(string.Empty, App.InventoryCashCheckout);
                                if (userAdded)
                                {
                                    var user = _bll.LoadUser(App.InventoryCashCheckout);
                                    userId = user == null ? 0 : (int)user.UserID;
                                }

                                string response = BucketApiHandler.ApiAccess.PrizeRedemptionAdjustment(playerId, propertyID, redemptionId, userId, DateTime.Now, EnumHelper.GetEnumDescription(InterfacesEnum.InventoryCashCheckout), groupMasterId: groupMasterId);
                                if (!string.IsNullOrEmpty(response))
                                {
                                    errorCode = 1;
                                    error = response;                                                                      
                                }                                
                            }
                            catch (Exception ex)
                            {
                                LoggingManager.LogEvent(LogLevel.Error, string.Format(MessageConstants.MsgErrItemCheckOut, App.ObjAwardPurchasesDetail.PlayerInformation.UniversalPlayerId, string.Join(",", App.ObjAwardPurchasesDetail.ShoppingCart.Select(x => x.LogPrize.ToString())))+ $"Exception: {ex}");
                            } 
                        }
                        else
                        {
                            errorCode = 1;
                            if (error.ToLower().Contains(MessageConstants.MAX_TRANS_REDEMPTION_LIMIT_REACHED.ToLower()))
                            {
                                error = MessageConstants.MAX_TRANS_REDEMPTION_LIMIT_REACHED;
                            }
                            else if (error.ToLower().Contains(MessageConstants.MIN_TRANS_REDEMPTION_LIMIT_NOT_MET.ToLower()))
                            {
                                error = MessageConstants.MIN_TRANS_REDEMPTION_LIMIT_NOT_MET;
                            }
                            else if (error.ToLower().Contains(MessageConstants.MAX_DAILY_REDEMPTION_LIMIT_REACHED.ToLower()))
                            {
                                error = MessageConstants.MAX_DAILY_REDEMPTION_LIMIT_REACHED;
                            }
                        }
                    }
                    

                    if (errorCode == 0)
                    {
                        App.ObjAwardPurchasesDetail.IsShoppingCartRedeemed = true;
                        LoggingManager.LogEvent(LogLevel.Info, string.Format(MessageConstants.MsgErrItemCheckOut, App.ObjAwardPurchasesDetail.PlayerInformation.UniversalPlayerId, string.Join(",", App.ObjAwardPurchasesDetail.ShoppingCart.Select(x => x.LogPrize.ToString()))));
                        App.ObjAwardPurchasesDetail.ActiveAppMessages.Message = MessageConstants.MsgSuccessFullPurchase;
                        App.ObjAwardPurchasesDetail.ActiveAppMessages.MessageType = AppMessageType.TransactionSuccess;
                        App.ObjAwardPurchasesDetail.HeaderMessage = MessageConstants.HeaderMsgPrint;                       
                        ControlUtility.Redirect(ControlConstants.UcCartMessage);
                    }
                    else
                    {
                        LoggingManager.LogEvent(LogLevel.Info, string.Format(MessageConstants.MsgErrItemCheckOutFailed, App.ObjAwardPurchasesDetail.PlayerInformation.UniversalPlayerId, string.Join(",", App.ObjAwardPurchasesDetail.ShoppingCart.Select(x => x.LogPrize.ToString()))));              
                        App.ObjAwardPurchasesDetail.ActiveAppMessages.Message = $"{error}\r";
                        App.ObjAwardPurchasesDetail.ActiveAppMessages.MessageType = AppMessageType.TransactionFailed;
                        App.ObjAwardPurchasesDetail.HeaderMessage = MessageConstants.HeaderMsgPrint;
                        ControlUtility.Redirect(ControlConstants.UcCartMessage);
                    }
                    BindBucketViewBalances();
                }
            }
        }

        private string ValidatePrizes(AwardPurchasesDetail objAwardPurchasesDetail)
        {
            string errorMessage = string.Empty;
            var prizeLists = objAwardPurchasesDetail.ShoppingCart.GroupBy(x => x.BucketViewId)
                                                                 .Select(t => new { BucketViewId = t.Key , TotalCost = t.Sum(ta => ta.CostOfPurchase)}).ToList();

            foreach(var item in prizeLists)
            {
                string prizeName = string.Empty;
                string bucketViewName = objAwardPurchasesDetail.ShoppingCart.Where(x => x.BucketViewId == item.BucketViewId).Select(y => y.BucketViewName).FirstOrDefault();
                decimal totalCost = item.TotalCost;
                decimal maxAdjustment = App.objBucketBalances.Where(x => x.BucketViewId == item.BucketViewId)
                    .Select(y => y.PropertiesBucketBalanceInfoList.Sum(z => z.TotalBalance)).FirstOrDefault();
                
                if(totalCost > maxAdjustment)
                {                   
                    errorMessage = string.Format(MessageConstants.MsgMaxAdjustment, prizeName, (totalCost - maxAdjustment).ToString("F2"), bucketViewName);
                    break;
                }
            }           

            return errorMessage;
        }

        private string ValidatePrizesByDropShip(AwardPurchasesDetail objAwardPurchasesDetail)
        {
            string error = string.Empty;
            foreach ( var item in objAwardPurchasesDetail.ShoppingCart)
            {
                DataSet ds = PrizeDal.ValidatePrizeRedemptions(App.ObjAwardPurchasesDetail.PlayerInformation.PlayerId, item.PrizeId,
                                                       Convert.ToInt32(item.Quantity),
                                                       item.DropShipNoLimit,
                                                       item.EventDefinitionPrizeId,
                                                       App.PropertyId);

                if (ds != null && ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
                {
                    error = ds.Tables[0].Rows[0]["Reason"].ToString();
                    break;
                }
            }
            return error;
        }

        /// <summary>
        /// Show Print Preview
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void PrintReceipt(object sender, RoutedEventArgs e)
        {
            ControlUtility.Redirect(ControlConstants.UcPrint);
        }
        #endregion

        #region Remove The Drop Ship Address
        /// <summary>
        /// Remove the ship address
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void YesRemoveTheDropShipAddress(object sender, RoutedEventArgs e)
        {
            foreach (var item in App.ObjAwardPurchasesDetail.ShoppingCart.Where(w => w.PrizeId == App.ObjAwardPurchasesDetail.ActivePrizeInfo.PrizeId))
            {
                item.IgnoreAddress = true;
            }
            App.ObjAwardPurchasesDetail.ActiveShippingAddress = new ShippingAddress();
            ControlUtility.Redirect(ControlConstants.UcShoppingCart);
        }

        /// <summary>
        /// Don't remove ship address
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void NoRemoveTheDropShipAddress(object sender, RoutedEventArgs e)
        {

            ControlUtility.Redirect(App.ObjAwardPurchasesDetail.ActiveShippingAddress.UseAddress
                ? ControlConstants.UcShippingAddress
                : ControlConstants.UcDropShipAddress);
        }

        #endregion

        #region Save Drop Ship Address
        /// <summary>
        /// Save drop ship address
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void YesSaveDropShipAddress(object sender, RoutedEventArgs e)
        {
            if (App.ObjAwardPurchasesDetail.ActiveShippingAddress != null)
            {
                App.ObjAwardPurchasesDetail.ActiveShippingAddress.PlayerId = App.ObjAwardPurchasesDetail.PlayerInformation.PlayerId;
                App.ObjAwardPurchasesDetail.ActiveShippingAddress.CreatedBy = App.InventoryCashCheckout;
                App.ObjAwardPurchasesDetail.ActiveShippingAddress.CreatedDate = DateTime.Now;
                App.ObjAwardPurchasesDetail.ActiveShippingAddress.Active = true;
                long addressId = AddressDal.SaveOrUpdate(App.ObjAwardPurchasesDetail.ActiveShippingAddress);
                LoggingManager.LogEvent(LogLevel.Info, string.Format(MessageConstants.MsgErrAddedAddress, App.ObjAwardPurchasesDetail.PlayerInformation.UniversalPlayerId, App.ObjAwardPurchasesDetail.ActiveShippingAddress.CompleteAddress, addressId, App.ObjAwardPurchasesDetail.ActivePrizeInfo.PrizeName, App.ObjAwardPurchasesDetail.ActivePrizeInfo.PrizeId));
                foreach (var item in App.ObjAwardPurchasesDetail.ShoppingCart.Where(w => w.PrizeId == App.ObjAwardPurchasesDetail.ActivePrizeInfo.PrizeId))
                {
                    item.PrizeShippingAddress = App.ObjAwardPurchasesDetail.ActiveShippingAddress;
                }
                App.ObjAwardPurchasesDetail.ShippingAddressList = AddressDal.Get(App.ObjAwardPurchasesDetail.PlayerInformation.PlayerId);
            }
            App.ObjAwardPurchasesDetail.ActiveShippingAddress = new ShippingAddress();
            ControlUtility.Redirect(ControlConstants.UcShoppingCart);
        }

        /// <summary>
        /// Don't save drop ship address.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void NoSaveDropShipAddress(object sender, RoutedEventArgs e)
        {
            ControlUtility.Redirect(ControlConstants.UcShippingAddress);
        }
        #endregion

        #region Discard Drop Ship Address
        /// <summary>
        /// Discard address changes to save and return to shopping screen
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void YesDiscardAddressChanges(object sender, RoutedEventArgs e)
        {
            App.ObjAwardPurchasesDetail.ActiveShippingAddress = new ShippingAddress();
            ControlUtility.Redirect(ControlConstants.UcShoppingCart);
        }

        /// <summary>
        /// Don't discard address changes to save and return to address screen
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void NoDiscardAddressChanges(object sender, RoutedEventArgs e)
        {
            ControlUtility.Redirect(ControlConstants.UcShippingAddress);
        }
        #endregion

        #region LogOut
        /// <summary>
        /// Logout the player
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void DoLogOut(object sender, RoutedEventArgs e)
        {
            LoggingManager.LogEvent(LogLevel.Info, string.Format(MessageConstants.MsgErrPlayerLogout, App.ObjAwardPurchasesDetail.PlayerInformation.UniversalPlayerId));
            App.ObjAwardPurchasesDetail.PlayerInformation.IsPlayerLoaded = false;
            App.ObjAwardPurchasesDetail.ActivePrizeInfo = new PrizeInfo();
            App.ObjAwardPurchasesDetail.ActiveShippingAddress = new ShippingAddress();
            App.ObjAwardPurchasesDetail.ShoppingCart = new ObservableCollection<PrizeInfo>();
            App.ObjAwardPurchasesDetail.HeaderMessage = MessageConstants.MsgPlayerLogOn;
            App.ObjAwardPurchasesDetail.ErrorMessage = string.Empty;
            App.ObjAwardPurchasesDetail.IsShoppingCartRedeemed = false;
            Window parentWindow = Application.Current.MainWindow;
            var btnLogOut = parentWindow.FindName("btnLogOut") as Button;
            if (btnLogOut != null)
                btnLogOut.Visibility = Visibility.Collapsed;
            ControlUtility.Redirect(ControlConstants.UcHome);
        }

        /// <summary>
        /// Clear the shopping cart and move to scan item screen.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void ClearShoppingCart(object sender, RoutedEventArgs e)
        {
            App.ObjAwardPurchasesDetail.ShoppingCart = new ObservableCollection<PrizeInfo>();
            App.ObjAwardPurchasesDetail.IsShoppingCartRedeemed = false;
            ControlUtility.Redirect(ControlConstants.UcScanItem);
        }
        #endregion

        #region Addresss Must Be Available
        /// <summary>
        /// Address must use before CheckOut to do this return to shopping cart screen
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void OKAddresssMustBeAvailable(object sender, RoutedEventArgs e)
        {
            ControlUtility.Redirect(ControlConstants.UcShoppingCart);
        }
        #endregion

        #region Remove Selected Item From Shopping Cart Alert Action
        /// <summary>
        /// Remove item from shopping cart and return to shopping screen.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void YesRemoveSelectedItemFromShoppingCart(object sender, RoutedEventArgs e)
        {
            App.ObjAwardPurchasesDetail.ShoppingCart.Remove(App.ObjAwardPurchasesDetail.ActivePrizeInfo);
            LoggingManager.LogEvent(LogLevel.Info, string.Format(MessageConstants.MsgErrDeleteItem, App.ObjAwardPurchasesDetail.PlayerInformation.UniversalPlayerId, App.ObjAwardPurchasesDetail.ActivePrizeInfo.PrizeName, App.ObjAwardPurchasesDetail.ActivePrizeInfo.PrizeId));
            ControlUtility.Redirect(ControlConstants.UcShoppingCart);
        }

        /// <summary>
        /// Don't remove item from shopping cart and return to shopping screen.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void NoRemoveSelectedItemFromShoppingCart(object sender, RoutedEventArgs e)
        {
            ControlUtility.Redirect(ControlConstants.UcShoppingCart);
        }
        #endregion

        #region ShutDownApplication
        /// <summary>
        /// Shut Down the application
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void ShutDownApplication(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
        #endregion

        #region Bind Player Bucket Balanes

        private void BindBucketViewBalances()
        {
            long playerId = App.ObjAwardPurchasesDetail.PlayerInformation.PlayerId;
            APIHelper aPIHelper = new APIHelper();
            App.objBucketBalances = aPIHelper.BindBucketBalance(playerId);
        }

        #endregion
    }
}

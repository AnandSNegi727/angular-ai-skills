using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using GiftPointsRedemptionClient.Common;
using GiftPointsRedemptionClient.DAL;
using GiftPointsRedemptionClient.Entities;
using GiftPointsRedemptionClient.Logging;

namespace GiftPointsRedemptionClient.Controls
{
    /// <summary>
    /// Interaction logic for uctlScanItem.xaml
    /// </summary>
    public partial class UctlScanItem
    {
        #region Control Event

        /// <summary>
        /// Initialize Component
        /// </summary>
        public UctlScanItem()
        {
            InitializeComponent();
        }

        #endregion

        /// <summary>
        /// Reset all controls and set datacontext to be used
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void UctlScanItem_OnLoaded(object sender, RoutedEventArgs e)
        {
            ResetControls();
            DataContext = App.ObjAwardPurchasesDetail;
            App.ObjAwardPurchasesDetail.ErrorMessage = string.Empty;
            App.ObjAwardPurchasesDetail.HeaderMessage = MessageConstants.HeaderMsgScanBarCode;
            txtItemName.IsReadOnly = false;
            txtItemName.Focus();
        }

        #region Custom Methods

        /// <summary>
        /// Clear all Controls
        /// </summary>
        private void ResetControls()
        {
            txtMaxQuantity.Text = string.Empty;
            txtCostPerItem.Text = string.Empty;
            txtItemName.Text = string.Empty;
            txtPurchaseCost.Text = "0";
            App.ObjAwardPurchasesDetail.ActivePrizeInfo = new PrizeInfo();
            App.ObjAwardPurchasesDetail.ErrorMessage = string.Empty;
        }

        #endregion

        #region Button Events
        /// <summary>
        /// Clear the existing quantity for selected item
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnClearQuantity_OnClick(object sender, RoutedEventArgs e)
        {
            txtItemQty.Text = string.Empty;
        }

        /// <summary>
        /// Reset the selected item
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnClearItem_OnClick(object sender, RoutedEventArgs e)
        {
            ResetControls();
            App.ObjAwardPurchasesDetail.ActivePrizeInfo = new PrizeInfo();
            txtItemName.IsReadOnly = false;
            txtItemName.Focus();
        }

        /// <summary>
        /// Add selected item to shopping cart
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnAddtoShoppingCart_OnClick(object sender, RoutedEventArgs e)
        {
            if ((App.ObjAwardPurchasesDetail.ActivePrizeInfo.IsPrizeLoaded))
            {
                if (!string.IsNullOrEmpty(txtItemQty.Text) && Convert.ToInt64(txtItemQty.Text) > 0)
                {
                    if (App.ObjAwardPurchasesDetail.ActivePrizeInfo.CalculatingBucketBalance <
                        App.ObjAwardPurchasesDetail.ActivePrizeInfo.CostOfPurchase)
                    {
                        App.ObjAwardPurchasesDetail.ErrorMessage = MessageConstants.MsgDontHaveEnoughBalance;
                    }
                    else
                    {
                        var lastOrDefault = App.ObjAwardPurchasesDetail.ShoppingCart.LastOrDefault();
                        if (lastOrDefault != null)
                            App.ObjAwardPurchasesDetail.ActivePrizeInfo.CartIndex =
                                lastOrDefault.CartIndex + 1;
                        else
                            App.ObjAwardPurchasesDetail.ActivePrizeInfo.CartIndex = 1;

                        App.ObjAwardPurchasesDetail.ActivePrizeInfo.PrizeShippingAddress = new ShippingAddress();
                        var items = App.ObjAwardPurchasesDetail.ShoppingCart;
                        items.Add(App.ObjAwardPurchasesDetail.ActivePrizeInfo);
                        LoggingManager.LogEvent(LogLevel.Info, string.Format(MessageConstants.MsgErrItemAdded, App.ObjAwardPurchasesDetail.PlayerInformation.UniversalPlayerId, App.ObjAwardPurchasesDetail.ActivePrizeInfo.PrizeName, App.ObjAwardPurchasesDetail.ActivePrizeInfo.PrizeId));
                        App.ObjAwardPurchasesDetail.ShoppingCart = items;
                        ResetControls();
                        App.ObjAwardPurchasesDetail.ActivePrizeInfo = new PrizeInfo();
                        App.ObjAwardPurchasesDetail.ErrorMessage = MessageConstants.MsgItemAdded;
                        txtItemName.IsReadOnly = false;
                        txtItemName.Focus();
                    }
                }
                else
                {
                    App.ObjAwardPurchasesDetail.ErrorMessage = MessageConstants.MsGInputQuantity;
                }
            }
            else
            {
                App.ObjAwardPurchasesDetail.ErrorMessage = MessageConstants.MsgScanItem;
            }
        }

        /// <summary>
        /// Navigate to other window, to enter items manually
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnEnterManually_OnClick(object sender, RoutedEventArgs e)
        {
            App.ObjAwardPurchasesDetail.ActivePrizeInfo = new PrizeInfo();
            App.ObjAwardPurchasesDetail.ErrorMessage = string.Empty;
            ControlUtility.Redirect(ControlConstants.UcSelectItemManually);
        }

        /// <summary>
        /// Naviagte to Shopping Cart Window
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnViewShoppingCart_OnClick(object sender, RoutedEventArgs e)
        {
            if (App.ObjAwardPurchasesDetail.ActivePrizeInfo.IsPrizeLoaded &&
                (string.IsNullOrEmpty(App.ObjAwardPurchasesDetail.ActivePrizeInfo.Quantity)))
            {
                App.ObjAwardPurchasesDetail.ActiveAppMessages.Message = MessageConstants.MsgRemoveItemFromCart;
                App.ObjAwardPurchasesDetail.ActiveAppMessages.MessageType =
                    AppMessageType.RemoveManualItemFromShoppingCart;
                ControlUtility.Redirect(ControlConstants.UcCartMessage);
            }
            else if (App.ObjAwardPurchasesDetail.ActivePrizeInfo.IsPrizeLoaded &&
                     (!string.IsNullOrEmpty(App.ObjAwardPurchasesDetail.ActivePrizeInfo.Quantity)))
            {
                App.ObjAwardPurchasesDetail.ActiveAppMessages.Message = MessageConstants.MsgDiscardScannedItem;
                App.ObjAwardPurchasesDetail.ActiveAppMessages.MessageType = AppMessageType.DiscardCurrentManualItem;
                ControlUtility.Redirect(ControlConstants.UcCartMessage);
            }
            else
            {
                ControlUtility.Redirect(ControlConstants.UcShoppingCart);
            }
        }

        #region Number Pad
        /// <summary>
        /// Select Quantity to Purchase
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnNumber_Click(object sender, RoutedEventArgs e)
        {
            App.ObjAwardPurchasesDetail.ErrorMessage = string.Empty;
            var clickedButton = sender as Button;
            if (clickedButton != null)
            {
                if (App.ObjAwardPurchasesDetail.ActivePrizeInfo != null &&
                    App.ObjAwardPurchasesDetail.ActivePrizeInfo.IsPrizeLoaded)
                {
                    string qty = "";
                    if (!string.IsNullOrEmpty(txtItemQty.Text))
                        qty = Convert.ToString(txtItemQty.Text);

                    if (Convert.ToInt64(qty + clickedButton.Tag) <=
                        App.ObjAwardPurchasesDetail.ActivePrizeInfo.MaxRedeemPerEvent)
                    {

                        if (string.IsNullOrEmpty(txtItemQty.Text) && clickedButton.Tag.ToString() != "0")
                        {
                            txtItemQty.Text += clickedButton.Tag.ToString();
                        }
                        else if (!string.IsNullOrEmpty(txtItemQty.Text))
                        {
                            if (txtItemQty.Text.StartsWith("0"))
                            {
                                txtItemQty.Text = clickedButton.Tag.ToString();
                            }
                            else
                            {
                                txtItemQty.Text += clickedButton.Tag.ToString();
                            }
                        }
                    }
                }
            }
        }
        #endregion
        #endregion

        /// <summary>
        /// Preview Key Down Event To Handle Enter Key
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void TxtItemName_OnPreviewKeyDown(object sender, KeyEventArgs e)
        {
            App.ObjAwardPurchasesDetail.ErrorMessage = string.Empty;
            if (e.Key == Key.Enter)
            {

                if (!string.IsNullOrEmpty(txtItemName.Text))
                {
                    string itemName = txtItemName.Text;
                    App.ObjAwardPurchasesDetail.ActivePrizeInfo = PrizeDal.FindPrize(txtItemName.Text,
                        App.ObjAwardPurchasesDetail.PlayerInformation.UniversalPlayerId, App.PropertyId);

                    if (App.ObjAwardPurchasesDetail.ActivePrizeInfo.IsBarCodeExists &&
                        App.ObjAwardPurchasesDetail.ActivePrizeInfo.IsPrizeLoaded)
                    {
                        GetBucketViewName(App.ObjAwardPurchasesDetail);
                        if (App.ObjAwardPurchasesDetail.ActivePrizeInfo.MaxRedeemPerEvent == 0)
                        {
                            LoggingManager.LogEvent(LogLevel.Info, string.Format(MessageConstants.MsgErrSearchItemMaxRedeemed, App.ObjAwardPurchasesDetail.PlayerInformation.UniversalPlayerId, itemName));
                            App.ObjAwardPurchasesDetail.ErrorMessage = MessageConstants.MsgMaximumLimtExceed;
                        }
                        else
                        {
                            LoggingManager.LogEvent(LogLevel.Info, string.Format(MessageConstants.MsgErrSearchItem, App.ObjAwardPurchasesDetail.PlayerInformation.UniversalPlayerId, App.ObjAwardPurchasesDetail.ActivePrizeInfo.PrizeName, App.ObjAwardPurchasesDetail.ActivePrizeInfo.PrizeId));
                            txtItemName.IsReadOnly = true;
                            txtItemQty.Focus();
                            txtItemQty.CaretIndex = txtItemQty.Text.Length;
                        }
                    }
                    else if (App.ObjAwardPurchasesDetail.ActivePrizeInfo.IsBarCodeExists &&
                             !App.ObjAwardPurchasesDetail.ActivePrizeInfo.IsPrizeLoaded)
                    {
                        LoggingManager.LogEvent(LogLevel.Info, string.Format(MessageConstants.MsgErrSearchItemNotAssociated, App.ObjAwardPurchasesDetail.PlayerInformation.UniversalPlayerId, itemName));
                        App.ObjAwardPurchasesDetail.ErrorMessage = MessageConstants.MsgPrizeNotAssociatedWithEvent;
                    }
                    else if (!App.ObjAwardPurchasesDetail.ActivePrizeInfo.IsBarCodeExists &&
                             !App.ObjAwardPurchasesDetail.ActivePrizeInfo.IsPrizeLoaded)
                    {
                        LoggingManager.LogEvent(LogLevel.Info, string.Format(MessageConstants.MsgErrSearchItemNotFound, App.ObjAwardPurchasesDetail.PlayerInformation.UniversalPlayerId, itemName));
                        txtItemName.Text = MessageConstants.PrizeNotFound;
                        txtItemName.IsReadOnly = true;
                    }

                }
                else
                {
                    App.ObjAwardPurchasesDetail.ErrorMessage = MessageConstants.MsgScanItem;
                }
            }
        }

        /// <summary>
        /// Quantity Manual input
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void TxtItemQty_OnPreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                BtnAddtoShoppingCart_OnClick(null, null);
            }
            else if (e.Key != Key.Delete && e.Key != Key.Back && e.Key != Key.Left && e.Key != Key.Right )
            {
                e.Handled = true;
                if (((e.Key >= Key.NumPad0 && e.Key <= Key.NumPad9) || (e.Key >= Key.D0 && e.Key <= Key.D9)) && Keyboard.Modifiers != ModifierKeys.Shift && Keyboard.Modifiers != ModifierKeys.Alt && Keyboard.Modifiers != ModifierKeys.Shift && Keyboard.Modifiers != ModifierKeys.Windows && (App.ObjAwardPurchasesDetail.ActivePrizeInfo != null &&
                    App.ObjAwardPurchasesDetail.ActivePrizeInfo.IsPrizeLoaded))
                {
                    string key = e.Key >= Key.NumPad0 && e.Key <= Key.NumPad9
                        ? e.Key.ToString()[6].ToString()
                        : e.Key >= Key.D0 && e.Key <= Key.D9 ? e.Key.ToString()[1].ToString() : string.Empty;
                    if (!string.IsNullOrEmpty(key))
                    {
                        string qty = string.Empty;
                        if (!string.IsNullOrEmpty(txtItemQty.Text))
                            qty = Convert.ToString(txtItemQty.Text);

                        if (Convert.ToInt64(qty + key) <=
                            App.ObjAwardPurchasesDetail.ActivePrizeInfo.MaxRedeemPerEvent)
                        {

                            if (string.IsNullOrEmpty(txtItemQty.Text) && key != "0")
                            {
                                txtItemQty.Text += key;
                            }
                            else if (!string.IsNullOrEmpty(txtItemQty.Text))
                            {
                                if (txtItemQty.Text.StartsWith("0"))
                                {
                                    txtItemQty.Text = key;
                                }
                                else
                                {
                                    txtItemQty.Text += key;
                                }
                            }
                        }
                    }
                }
            }
            txtItemQty.CaretIndex = txtItemQty.Text.Length;
        }

        #region Set Bucket View Name
        private void GetBucketViewName(AwardPurchasesDetail awardPurchasesDetail)
        {
            short bucketViewID = awardPurchasesDetail.ActivePrizeInfo.BucketViewId;
            awardPurchasesDetail.ActivePrizeInfo.BucketViewName = App.objBucketViews.Where(x => x.Id == bucketViewID).Select(y => y.Name).FirstOrDefault();
        }

        #endregion




    }
}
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
    public partial class UctlSelectItemManually
    {
        #region Control Event
        /// <summary>
        /// Initialize Component
        /// 
        /// </summary>
        public UctlSelectItemManually()
        {
            InitializeComponent();            
        }

        /// <summary>
        /// Reset all controls and set datacontext to be used
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void uctlSelectItemManually_OnLoaded(object sender, RoutedEventArgs e)
        {
            App.ObjAwardPurchasesDetail.ErrorMessage = string.Empty;
            if (App.ObjAwardPurchasesDetail.ActivePrizeInfo != null)
            {
                DataContext = App.ObjAwardPurchasesDetail;
                App.ObjAwardPurchasesDetail.ShoppingCart.Remove(App.ObjAwardPurchasesDetail.ActivePrizeInfo);
                if (App.ObjAwardPurchasesDetail.ActivePrizeInfo.IsBarCodeExists &&
                    App.ObjAwardPurchasesDetail.ActivePrizeInfo.IsPrizeLoaded)
                {
                    lblItemNumber.Visibility = Visibility.Collapsed;
                    lblQty.Visibility = Visibility.Visible;
                    btnClearNumber.Visibility = Visibility.Collapsed;
                    btnClearQty.Visibility = Visibility.Visible;
                    txtItemNumber.Visibility = Visibility.Collapsed;
                    txtItemQty.Visibility = Visibility.Visible;
                    btnLookUpNumber.Visibility = Visibility.Collapsed;
                    lblMaximum.Visibility = Visibility.Visible;
                    txtMaxQuantity.Visibility = Visibility.Visible;
                    txtItemQty.Focus();
                }
                else
                {
                    txtItemNumber.IsReadOnly = false;
                    txtItemNumber.Focus();
                }

                if (App.ObjAwardPurchasesDetail.ActivePrizeInfo.MaxRedeemPerEvent <= 0 &&
                    App.ObjAwardPurchasesDetail.ActivePrizeInfo.IsBarCodeExists &&
                    App.ObjAwardPurchasesDetail.ActivePrizeInfo.IsPrizeLoaded)
                {
                    App.ObjAwardPurchasesDetail.ErrorMessage = MessageConstants.MsgMaximumLimtExceed;
                }
            }
            else
            {
                DataContext = App.ObjAwardPurchasesDetail;
                App.ObjAwardPurchasesDetail.HeaderMessage = MessageConstants.HeaderMsgScanBarCode;
            }
        }
        #endregion

        #region Custom Methods
        /// <summary>
        /// Clear all Controls
        /// </summary>
        private void ResetControls()
        {
            txtItemNumber.Text = string.Empty;
            txtCostPerItem.Text = string.Empty;
            txtItemName.Text = string.Empty;
            txtPurchaseCost.Text = "0";
            App.ObjAwardPurchasesDetail.ErrorMessage = string.Empty;
            App.ObjAwardPurchasesDetail.ActivePrizeInfo = new PrizeInfo();
        }
        #endregion

        #region Button Events
        /// <summary>
        /// Reset the selected item
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnClearNumber_OnClick(object sender, RoutedEventArgs e)
        {
            ResetControls();
            txtItemNumber.Focus();
        }

        /// <summary>
        /// Search Item by Item Number
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnLookUpNumber_OnClick(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(txtItemNumber.Text))
            {
                App.ObjAwardPurchasesDetail.ActivePrizeInfo = PrizeDal.FindPrize(txtItemNumber.Text,
                    App.ObjAwardPurchasesDetail.PlayerInformation.UniversalPlayerId, App.PropertyId);

                if (App.ObjAwardPurchasesDetail.ActivePrizeInfo.IsBarCodeExists &&
                    App.ObjAwardPurchasesDetail.ActivePrizeInfo.IsPrizeLoaded)
                {
                    if (App.ObjAwardPurchasesDetail.ActivePrizeInfo.MaxRedeemPerEvent == 0)
                    {
                        LoggingManager.LogEvent(LogLevel.Info, string.Format(MessageConstants.MsgErrSearchItemMaxRedeemed, App.ObjAwardPurchasesDetail.PlayerInformation.UniversalPlayerId, txtItemName.Text));
                        App.ObjAwardPurchasesDetail.ErrorMessage = MessageConstants.MsgMaximumLimtExceed;
                    }
                    else
                    {
                        
                        GetBucketViewName(App.ObjAwardPurchasesDetail);
                        LoggingManager.LogEvent(LogLevel.Info, string.Format(MessageConstants.MsgErrSearchItem, App.ObjAwardPurchasesDetail.PlayerInformation.UniversalPlayerId, App.ObjAwardPurchasesDetail.ActivePrizeInfo.PrizeName, App.ObjAwardPurchasesDetail.ActivePrizeInfo.PrizeId));
                        lblItemNumber.Visibility = Visibility.Collapsed;
                        lblQty.Visibility = Visibility.Visible;
                        btnClearNumber.Visibility = Visibility.Collapsed;
                        btnClearQty.Visibility = Visibility.Visible;
                        txtItemNumber.Visibility = Visibility.Collapsed;
                        txtItemQty.Visibility = Visibility.Visible;
                        btnLookUpNumber.Visibility = Visibility.Collapsed;
                        lblMaximum.Visibility = Visibility.Visible;
                        txtMaxQuantity.Visibility = Visibility.Visible;
                        txtItemQty.Focus();
                        txtItemQty.CaretIndex = txtItemQty.Text.Length;
                    }

                }
                else if (App.ObjAwardPurchasesDetail.ActivePrizeInfo.IsBarCodeExists &&
                         !App.ObjAwardPurchasesDetail.ActivePrizeInfo.IsPrizeLoaded)
                {
                    LoggingManager.LogEvent(LogLevel.Info, string.Format(MessageConstants.MsgErrSearchItemNotAssociated, App.ObjAwardPurchasesDetail.PlayerInformation.UniversalPlayerId, txtItemName.Text));
                    App.ObjAwardPurchasesDetail.ErrorMessage = MessageConstants.MsgPrizeNotAssociatedWithEvent;
                    txtItemNumber.Text = string.Empty;
                }
                else if (!App.ObjAwardPurchasesDetail.ActivePrizeInfo.IsBarCodeExists &&
                         !App.ObjAwardPurchasesDetail.ActivePrizeInfo.IsPrizeLoaded)
                {
                    LoggingManager.LogEvent(LogLevel.Info, string.Format(MessageConstants.MsgErrSearchItemNotFound, App.ObjAwardPurchasesDetail.PlayerInformation.UniversalPlayerId, txtItemName.Text));
                    txtItemName.Text = MessageConstants.PrizeNotFound;
                    txtItemNumber.Text = string.Empty;
                }
            }
            else
            {
                App.ObjAwardPurchasesDetail.ErrorMessage = MessageConstants.MsgInputItemNumber;
            }
        }

        /// <summary>
        /// Redirect back to Item Scan Window
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnCancel_OnClick(object sender, RoutedEventArgs e)
        {
            ControlUtility.Redirect(ControlConstants.UcScanItem);
        }

        /// <summary>
        /// Add selected item to shopping cart
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnAddtoShoppingCart_OnClick(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(txtItemName.Text) && App.ObjAwardPurchasesDetail.ActivePrizeInfo.IsPrizeLoaded)
            {
                if (Convert.ToInt64(txtItemQty.Text) > 0)
                {
                    if (App.ObjAwardPurchasesDetail.ActivePrizeInfo.CalculatingBucketBalance < App.ObjAwardPurchasesDetail.ActivePrizeInfo.CostOfPurchase)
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
                        App.ObjAwardPurchasesDetail.ShoppingCart = items;
                        ResetControls();
                        App.ObjAwardPurchasesDetail.ActivePrizeInfo = new PrizeInfo();
                        App.ObjAwardPurchasesDetail.ErrorMessage = MessageConstants.MsgItemAdded;
                        lblItemNumber.Visibility = Visibility.Visible;
                        lblQty.Visibility = Visibility.Collapsed;
                        btnClearNumber.Visibility = Visibility.Visible;
                        btnClearQty.Visibility = Visibility.Collapsed;
                        txtItemNumber.Visibility = Visibility.Visible;
                        txtItemQty.Visibility = Visibility.Collapsed;
                        btnLookUpNumber.Visibility = Visibility.Visible;
                        lblMaximum.Visibility = Visibility.Collapsed;
                        txtMaxQuantity.Visibility = Visibility.Collapsed;


                        txtItemNumber.Focus();
                    }

                }
                else
                {
                    App.ObjAwardPurchasesDetail.ErrorMessage = MessageConstants.MsGInputQuantity;
                }
            }
            else
            {
                App.ObjAwardPurchasesDetail.ErrorMessage = MessageConstants.MsgInputItemNumber;
            }

        }

        /// <summary>
        /// Clear Quantity
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnClearQty_OnClick(object sender, RoutedEventArgs e)
        {
            txtItemQty.Text = string.Empty;
            txtItemQty.Focus();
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
                App.ObjAwardPurchasesDetail.ActiveAppMessages.MessageType = AppMessageType.RemoveManualItemFromShoppingCart;
                ControlUtility.Redirect(ControlConstants.UcCartMessage);
            }
            else if (App.ObjAwardPurchasesDetail.ActivePrizeInfo.IsPrizeLoaded &&
           (!string.IsNullOrEmpty(App.ObjAwardPurchasesDetail.ActivePrizeInfo.Quantity)))
            {
                App.ObjAwardPurchasesDetail.ActiveAppMessages.Message = MessageConstants.MsgDiscardCurrentManualItem;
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
                    string qty = string.Empty;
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
                else
                    txtItemNumber.Text += clickedButton.Tag;
            }
        }
        #endregion
        #endregion

        /// <summary>
        /// Item Number Manual Input
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void TxtItemNumber_OnPreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                BtnLookUpNumber_OnClick(null, null);
            }
        }

        /// <summary>
        /// Quantity Number Manual Input
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void TxtItemQty_OnPreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                BtnAddtoShoppingCart_OnClick(null, null);
            }
            else if (e.Key != Key.Delete && e.Key != Key.Back && e.Key != Key.Left && e.Key != Key.Right)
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

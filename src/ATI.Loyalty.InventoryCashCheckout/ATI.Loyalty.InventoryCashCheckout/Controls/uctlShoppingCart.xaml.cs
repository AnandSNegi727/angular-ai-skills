using GiftPointsRedemptionClient.Common;
using GiftPointsRedemptionClient.Entities;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace GiftPointsRedemptionClient.Controls
{
    /// <summary>
    /// Interaction logic for uctlShopingCart.xaml
    /// </summary>
    public partial class UctlShoppingCart
    {
        #region Variable Declaration
        private int _pageNo;
        private int _nextpageNo;
        #endregion

        /// <summary>
        /// constructor 
        /// </summary>
        public UctlShoppingCart()
        {
            InitializeComponent();
            foreach (var item in App.ObjAwardPurchasesDetail.ShoppingCart)
            {
                if (item.FullFillmentType == 3)
                {
                    item.BtnVisible = Visibility.Visible.ToString();
                    item.BtnColor = Application.Current.Resources["ButtonProminentBackground"].ToString();                    
                }

                else if (item.FullFillmentType == 1)
                {
                    item.BtnVisible = Visibility.Visible.ToString();
                    item.BtnColor = Application.Current.Resources["ButtonDefaultBackground"].ToString();
                }
                else
                {
                    item.BtnVisible = Visibility.Collapsed.ToString();
                }
            }
            if (App.ObjAwardPurchasesDetail.ShoppingCart.Count > 5)
            {
                ShoppingList.ItemsSource = App.ObjAwardPurchasesDetail.ShoppingCart.ToList().Skip(5 * _pageNo).Take(5);
                btnRight.IsEnabled = true;
                btnLeft.IsEnabled = false;
            }
            else
            {
                ShoppingList.ItemsSource = App.ObjAwardPurchasesDetail.ShoppingCart;
                btnLeft.IsEnabled = false;
                btnRight.IsEnabled = false;
            }

            var totalcost = App.ObjAwardPurchasesDetail.ShoppingCart.Aggregate<PrizeInfo, decimal>(0, (current, t) => current + t.CostOfPurchase);
            TxtTotalcost.Text = totalcost.ToString();          
            App.ObjAwardPurchasesDetail.HeaderMessage = MessageConstants.HeaderMsgShopingCart;
        }

        /// <summary>
        /// Redirect to Select Drop address
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnHome_OnClick(object sender, RoutedEventArgs e)
        {
            var clickedButton = sender as Button;
            if (clickedButton != null)
            {
                var id = clickedButton.Tag;
                var query = (from m in App.ObjAwardPurchasesDetail.ShoppingCart where m.PrizeId == Convert.ToInt64(id) select m).FirstOrDefault();
                App.ObjAwardPurchasesDetail.ActivePrizeInfo = query;
                ControlUtility.Redirect(ControlConstants.UcDropShipAddress);
            }
        }

        /// <summary>
        /// Delete Item from Cart
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnDelete_OnClick(object sender, RoutedEventArgs e)
        {
            var clickedButton = sender as Button;
            if (clickedButton != null)
            {
                var cartIndex = clickedButton.Tag;
                var query = (from m in App.ObjAwardPurchasesDetail.ShoppingCart where m.CartIndex == Convert.ToInt64(cartIndex) select m).FirstOrDefault();
                App.ObjAwardPurchasesDetail.ActivePrizeInfo = query;
                App.ObjAwardPurchasesDetail.ActiveAppMessages.Message = MessageConstants.MsgRemoveItemFromCart;
                App.ObjAwardPurchasesDetail.ActiveAppMessages.MessageType = AppMessageType.RemoveSelectedItemFromShoppingCart;
                App.ObjAwardPurchasesDetail.HeaderMessage = MessageConstants.HeaderMsgConfirmDelete;
                ControlUtility.Redirect(ControlConstants.UcCartMessage);
            }
        }

        /// <summary>
        /// Use for Paging in Cart
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnLeft_OnClick(object sender, RoutedEventArgs e)
        {
            _pageNo -= 1;
            if (App.ObjAwardPurchasesDetail.ShoppingCart.Count > 5)
            {
                ShoppingList.ItemsSource = App.ObjAwardPurchasesDetail.ShoppingCart.ToList().Skip(5 * _pageNo).Take(5);
                btnRight.IsEnabled = true;
                if (_pageNo != 0)
                {
                    if (App.ObjAwardPurchasesDetail.ShoppingCart.ToList().Skip(5 * _pageNo).Take(5).Any())
                    {
                        btnLeft.IsEnabled = true;
                        btnRight.IsEnabled = true;
                    }
                }
                else
                {
                    if (App.ObjAwardPurchasesDetail.ShoppingCart.ToList().Skip(5 * _pageNo).Take(5).Any())
                    {
                        btnLeft.IsEnabled = false;
                        btnRight.IsEnabled = true;
                    }
                }
            }
            else
            {
                ShoppingList.ItemsSource = App.ObjAwardPurchasesDetail.ShoppingCart;
                btnLeft.IsEnabled = false;
                btnRight.IsEnabled = false;
            }
        }

        /// <summary>
        /// Redirect to Scan Item page for scan more Items
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnScanItem_OnClick(object sender, RoutedEventArgs e)
        {
            App.ObjAwardPurchasesDetail.ActivePrizeInfo=new PrizeInfo();
            ControlUtility.Redirect(ControlConstants.UcScanItem);
        }

        /// <summary>
        /// Check out the Shopping Cart
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnCheckOut_OnClick(object sender, RoutedEventArgs e)
        {
            bool addressRequired = false;
            bool invalidQty = false;
            if (App.ObjAwardPurchasesDetail.ShoppingCart.Any(item => Convert.ToInt32(item.Quantity) == 0) || App.ObjAwardPurchasesDetail.ShoppingCart.Count==0)
            {
                App.ObjAwardPurchasesDetail.ActiveAppMessages.Message = MessageConstants.MsgInValidCheckInQty;
                App.ObjAwardPurchasesDetail.ActiveAppMessages.MessageType = AppMessageType.InvalidQtyInShoppingCart;
                App.ObjAwardPurchasesDetail.HeaderMessage = MessageConstants.HeaderMsgReadyToCheckOut;
                invalidQty = true;
            }
            else if (App.ObjAwardPurchasesDetail.ShoppingCart.Any(item => item.FullFillmentType == 3 && string.IsNullOrEmpty(item.PrizeShippingAddress.Address1) && !item.IgnoreAddress))
            {
                App.ObjAwardPurchasesDetail.ActiveAppMessages.Message = MessageConstants.MsgPleaseSelectaDropshipAddress;
                App.ObjAwardPurchasesDetail.ActiveAppMessages.MessageType = AppMessageType.AddresssMustBeAvailable;
                App.ObjAwardPurchasesDetail.HeaderMessage = MessageConstants.HeaderMsgReadyToCheckOut;
                addressRequired = true;
            }
            if (!addressRequired && !invalidQty)
            {
                App.ObjAwardPurchasesDetail.ActiveAppMessages.Message =
                    string.Format(MessageConstants.MsgReadyToCheckOut,
                        App.ObjAwardPurchasesDetail.ShoppingCart.Count.ToString(),
                        App.ObjAwardPurchasesDetail.ShoppingCart.Aggregate<PrizeInfo, decimal>(0,
                            (current, t) => current + t.CostOfPurchase).ToString());
                App.ObjAwardPurchasesDetail.ActiveAppMessages.MessageType = AppMessageType.ReadyToCheckOut;
                App.ObjAwardPurchasesDetail.HeaderMessage = MessageConstants.HeaderMsgReadyToCheckOut;
            }
            ControlUtility.Redirect(ControlConstants.UcCartMessage);
        }

        /// <summary>
        ///  Use for Paging in Cart
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnRight_OnClick(object sender, RoutedEventArgs e)
        {
            _pageNo += 1;
            if (App.ObjAwardPurchasesDetail.ShoppingCart.Count > 5)
            {
                ShoppingList.ItemsSource = App.ObjAwardPurchasesDetail.ShoppingCart.ToList().Skip(5 * _pageNo).Take(5);
                btnLeft.IsEnabled = true;
                _nextpageNo = _pageNo + 1;
                btnRight.IsEnabled = App.ObjAwardPurchasesDetail.ShoppingCart.ToList().Skip(5*_nextpageNo).Any();
            }
            else
            {
                ShoppingList.ItemsSource = App.ObjAwardPurchasesDetail.ShoppingCart;
                btnLeft.IsEnabled = false;
                btnRight.IsEnabled = false;
            }
        }

        /// <summary>
        /// Fiil Selected Item from Shpping Cart
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void TxtItemName_OnPreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            var clickedButton = sender as TextBox;
            if (clickedButton != null)
            {
                var cartIndex = clickedButton.Tag;
                var query = (from m in App.ObjAwardPurchasesDetail.ShoppingCart where m.CartIndex == Convert.ToInt64(cartIndex) select m).FirstOrDefault();
                App.ObjAwardPurchasesDetail.ShoppingCart.Remove(query);
                App.ObjAwardPurchasesDetail.ActivePrizeInfo = query;               
                ControlUtility.Redirect(ControlConstants.UcSelectItemManually);
            }
        }
    }
}

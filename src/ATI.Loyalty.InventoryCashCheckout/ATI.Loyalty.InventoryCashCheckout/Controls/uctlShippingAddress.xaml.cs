using GiftPointsRedemptionClient.Common;
using GiftPointsRedemptionClient.DAL;
using GiftPointsRedemptionClient.Entities;
using GiftPointsRedemptionClient.Logging;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace GiftPointsRedemptionClient.Controls
{
    /// <summary>
    /// Interaction logic for ShippingAddress.xaml
    /// </summary>
    public partial class UctlShippingAddress
    {
        /// <summary>
        /// Constructor
        /// </summary>
        public UctlShippingAddress()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Bind control On Load
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void UctlShippingAddress_OnLoaded(object sender, RoutedEventArgs e)
        {
            if (App.ObjAwardPurchasesDetail.ShippingAddressList != null && App.ObjAwardPurchasesDetail.ShippingAddressList.Count > 0)
                App.ObjAwardPurchasesDetail.ActiveShippingAddress = App.ObjAwardPurchasesDetail.ShippingAddressList.FirstOrDefault(x => x.UseAddress);

            if (App.ObjAwardPurchasesDetail.ActiveShippingAddress != null && App.ObjAwardPurchasesDetail.ActiveShippingAddress.UseAddress)
            {
                DataContext = App.ObjAwardPurchasesDetail.ActiveShippingAddress;
                App.ObjAwardPurchasesDetail.HeaderMessage = MessageConstants.HeaderMsgVerifyDropShipAddress;
                LblShippingAddress.Content = MessageConstants.MsgDropShipAddress;
                btnSave.Visibility = Visibility.Collapsed;
                btnCancel.Visibility = Visibility.Collapsed;
            }
            else
            {
                ResetControl();
                DataContext = App.ObjAwardPurchasesDetail.ActiveShippingAddress;
                LblShippingAddress.Content = MessageConstants.MsgEnterAddress;
                App.ObjAwardPurchasesDetail.HeaderMessage = MessageConstants.HeaderMsgEnterDropShipAddress;
                btnBack.Visibility = Visibility.Collapsed;
                btnOk.Visibility = Visibility.Collapsed;
            }
        }

        /// <summary>
        /// Reset Control
        /// </summary>
        private void ResetControl()
        {
            TxtAddress.Text = string.Empty;
            TxtCity.Text = string.Empty;
            TxtCountry.Text = string.Empty;
            TxtEmail.Text = string.Empty;
            TxtPhoneNumber.Text = string.Empty;
            TxtState.Text = string.Empty;
            TxtZipCode.Text = string.Empty;
        }

        /// <summary>
        /// User Change the mood in select address if require 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnChange_OnClick(object sender, RoutedEventArgs e)
        {
            App.ObjAwardPurchasesDetail.ActiveAppMessages.Message = MessageConstants.MsgRemoveTheDropShipAddress;
            App.ObjAwardPurchasesDetail.ActiveAppMessages.MessageType = AppMessageType.RemoveTheDropShipAddress;
            ControlUtility.Redirect(ControlConstants.UcCartMessage);
        }

        /// <summary>
        /// Cancel deleting address and return to Shopping Cart screen.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnCancel_OnClick(object sender, RoutedEventArgs e)
        {
            App.ObjAwardPurchasesDetail.ActiveAppMessages.Message = MessageConstants.MsgDiscardChanges;
            App.ObjAwardPurchasesDetail.ActiveAppMessages.MessageType = AppMessageType.DiscardAddressChanges;
            ControlUtility.Redirect(ControlConstants.UcCartMessage);
        }

        /// <summary>
        /// Save the Shipping Address
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnSave_OnClick(object sender, RoutedEventArgs e)
        {
            App.ObjAwardPurchasesDetail.ActiveAppMessages.Message = MessageConstants.MsgDropShipThisItem;
            App.ObjAwardPurchasesDetail.ActiveAppMessages.MessageType = AppMessageType.SaveDropShipAddress;
            ControlUtility.Redirect(ControlConstants.UcCartMessage);
        }

        /// <summary>
        /// validate text value to Numeric only
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        private static bool IsTextNumeric(string str)
        {
            var reg = new System.Text.RegularExpressions.Regex("[^0-9]");
            return reg.IsMatch(str);
        }

        /// <summary>
        /// Call method to validate text
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void NumericOnly(object sender, TextCompositionEventArgs e)
        {
            e.Handled = IsTextNumeric(e.Text);
        }

        /// <summary>
        /// Redirect to Drop Ship Address
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnBack_OnClick(object sender, RoutedEventArgs e)
        {
            ControlUtility.Redirect(ControlConstants.UcDropShipAddress);
        }

        /// <summary>
        /// Save or Update address and select the address for the Item in cart
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnOk_OnClick(object sender, RoutedEventArgs e)
        {
            if (App.ObjAwardPurchasesDetail.ActiveShippingAddress != null)
            {
                App.ObjAwardPurchasesDetail.ActiveShippingAddress.PlayerId = App.ObjAwardPurchasesDetail.PlayerInformation.PlayerId;
                App.ObjAwardPurchasesDetail.ActiveShippingAddress.Updatedby = App.InventoryCashCheckout;
                App.ObjAwardPurchasesDetail.ActiveShippingAddress.UpdatedDate = DateTime.Now;
                App.ObjAwardPurchasesDetail.ActiveShippingAddress.CreatedDate = DateTime.Now;
                App.ObjAwardPurchasesDetail.ActiveShippingAddress.Active = true;
                AddressDal.SaveOrUpdate(App.ObjAwardPurchasesDetail.ActiveShippingAddress);
                LoggingManager.LogEvent(LogLevel.Info, string.Format(MessageConstants.MsgErrUpdateAddress, App.ObjAwardPurchasesDetail.PlayerInformation.UniversalPlayerId, App.ObjAwardPurchasesDetail.ActiveShippingAddress.CompleteAddress, App.ObjAwardPurchasesDetail.ActiveShippingAddress.Id, App.ObjAwardPurchasesDetail.ActivePrizeInfo.PrizeName, App.ObjAwardPurchasesDetail.ActivePrizeInfo.PrizeId));
                foreach (var item in App.ObjAwardPurchasesDetail.ShoppingCart.Where(w => w.PrizeId == App.ObjAwardPurchasesDetail.ActivePrizeInfo.PrizeId))
                {
                    item.PrizeShippingAddress = App.ObjAwardPurchasesDetail.ActiveShippingAddress;
                }
                App.ObjAwardPurchasesDetail.ActiveShippingAddress = new ShippingAddress();
                App.ObjAwardPurchasesDetail.ShippingAddressList = AddressDal.Get(App.ObjAwardPurchasesDetail.PlayerInformation.PlayerId);
            }
            ControlUtility.Redirect(ControlConstants.UcShoppingCart);
        }
    }
}

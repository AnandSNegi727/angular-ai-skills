using GiftPointsRedemptionClient.Common;
using GiftPointsRedemptionClient.DAL;
using GiftPointsRedemptionClient.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace GiftPointsRedemptionClient.Controls
{
    /// <summary>
    /// Interaction logic for uctlScanItem.xaml
    /// </summary>
    public partial class UctlSelectDropAddress
    {
        #region Variable Declaration
        private readonly int _pageSize;
        private int _pageIndex;
        #endregion

        /// <summary>
        /// Initialize Component
        /// </summary>
        public UctlSelectDropAddress()
        {
            InitializeComponent();
            _pageSize = 4;
            _pageIndex = 0;            
        }

        /// <summary>
        /// Reset all controls and set datacontext to be used
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void UctlSelectDropAddress_OnLoaded(object sender, RoutedEventArgs e)
        {
            App.ObjAwardPurchasesDetail.ShippingAddressList = AddressDal.Get(App.ObjAwardPurchasesDetail.PlayerInformation.PlayerId);
            App.ObjAwardPurchasesDetail.HeaderMessage = MessageConstants.HeaderMsgSelectAddresss;
            if (App.ObjAwardPurchasesDetail.ShippingAddressList.Count > 0)
            {
                itemsAddress.ItemsSource =
                    App.ObjAwardPurchasesDetail.ShippingAddressList.Skip(_pageSize * _pageIndex).Take(_pageSize).ToList();
                if (App.ObjAwardPurchasesDetail.ShippingAddressList.Count <= _pageSize)
                    btnNext.IsEnabled = false;
                btnBack.IsEnabled = false;
            }
            else
                ControlUtility.Redirect(ControlConstants.UcShippingAddress);
        }

        /// <summary>
        /// Use Button Click Event.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnUse_OnClick(object sender, RoutedEventArgs e)
        {
            var clickedButton = sender as Button;
            if (clickedButton != null && App.ObjAwardPurchasesDetail.ShippingAddressList != null)
            {
                foreach (var result in App.ObjAwardPurchasesDetail.ShippingAddressList.Where(x => x.Id == Convert.ToInt64(clickedButton.Tag)))
                {
                    result.UseAddress = true;
                }
                ControlUtility.Redirect(ControlConstants.UcShippingAddress);
            }
        }

        /// <summary>
        /// Delete Button Click Event.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnDelete_OnClick(object sender, RoutedEventArgs e)
        {
            var clickedButton = sender as Button;
            if (clickedButton != null && App.ObjAwardPurchasesDetail.ShippingAddressList != null)
            {
                foreach (var result in App.ObjAwardPurchasesDetail.ShippingAddressList.Where(x => x.Id == Convert.ToInt64(clickedButton.Tag)))
                {
                    result.DeleteAddress = true;
                }
                ControlUtility.Redirect(ControlConstants.UcDeleteAddress);
            }
        }

        /// <summary>
        /// Next Button Click Event.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnNext_OnClick(object sender, RoutedEventArgs e)
        {
            _pageIndex++;
            itemsAddress.ItemsSource =
               App.ObjAwardPurchasesDetail.ShippingAddressList.Skip(_pageSize * _pageIndex).Take(_pageSize).ToList();
            if (App.ObjAwardPurchasesDetail.ShippingAddressList.Count - _pageSize * _pageIndex <= _pageSize * _pageIndex)
                btnNext.IsEnabled = false;
            btnBack.IsEnabled = true;
        }

        /// <summary>
        /// Back Button Click Event.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnBack_OnClick(object sender, RoutedEventArgs e)
        {
            _pageIndex--;
            itemsAddress.ItemsSource =
              App.ObjAwardPurchasesDetail.ShippingAddressList.Skip(_pageSize * _pageIndex).Take(_pageSize).ToList();
            if (_pageIndex == 0)
                btnBack.IsEnabled = false;
            btnNext.IsEnabled = true;
        }

        /// <summary>
        /// Any Of These Button Click Event.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnAnyThese_OnClick(object sender, RoutedEventArgs e)
        {
            App.ObjAwardPurchasesDetail.ShippingAddressList = new List<ShippingAddress>();
            App.ObjAwardPurchasesDetail.ActiveShippingAddress = new ShippingAddress
            {
                UseAddress = false
            };            
            ControlUtility.Redirect(ControlConstants.UcShippingAddress);
        }

        /// <summary>
        /// Return To Shopping Cart Button Click Event.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnReturnToShoppingCart_OnClick(object sender, RoutedEventArgs e)
        {            
            ControlUtility.Redirect(ControlConstants.UcShoppingCart);
        }

        /// <summary>
        /// Do Not Change Button Click Event.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnDoNotChagne_OnClick(object sender, RoutedEventArgs e)
        {
            App.ObjAwardPurchasesDetail.ActiveAppMessages.Message = MessageConstants.MsgRemoveTheDropShipAddress;
            App.ObjAwardPurchasesDetail.ActiveAppMessages.MessageType = AppMessageType.RemoveTheDropShipAddress;
            ControlUtility.Redirect(ControlConstants.UcCartMessage); 
        }
    }
}

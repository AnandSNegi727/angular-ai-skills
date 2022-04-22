using GiftPointsRedemptionClient.Common;
using GiftPointsRedemptionClient.DAL;
using GiftPointsRedemptionClient.Entities;
using GiftPointsRedemptionClient.Logging;
using GiftPointsRedemptionClient.PrintSlip;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace GiftPointsRedemptionClient.Controls
{
    /// <summary>
    /// Interaction logic for uctlPrintPreview.xaml
    /// </summary>
    public partial class UctlPrintPreview
    {
        /// <summary>
        ///  Initialize Component
        /// </summary>
        public UctlPrintPreview()
        {
            InitializeComponent();
            TxtPlayerId.Text = App.ObjAwardPurchasesDetail.PlayerInformation.UniversalPlayerId;
            TxtPlayerName.Text = App.ObjAwardPurchasesDetail.PlayerInformation.PlayerName;
            foreach (var item in App.ObjAwardPurchasesDetail.ShoppingCart)
            {
                item.PrizeCost = Convert.ToInt32(item.PrizeCost);
            }
            ShoppingList.ItemsSource = App.ObjAwardPurchasesDetail.ShoppingCart;
            var totalcost = App.ObjAwardPurchasesDetail.ShoppingCart.Aggregate<PrizeInfo, decimal>(0, (current, t) => current + t.CostOfPurchase);            
          
        }

        /// <summary>
        /// Print Slip
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnPrint_OnClick(object sender, RoutedEventArgs e)
        {
            string retxml = PrizeDal.GetForms();
            PrintFinalSlip.PrintSlip(retxml);
            LoggingManager.LogEvent(LogLevel.Info, string.Format(MessageConstants.MsgErrItemPrint, App.ObjAwardPurchasesDetail.PlayerInformation.UniversalPlayerId, string.Join(",", App.ObjAwardPurchasesDetail.ShoppingCart.Select(x => x.LogPrize.ToString()))));
            App.ObjAwardPurchasesDetail.HeaderMessage = MessageConstants.HeaderMsgSuccess;
        }

        /// <summary>
        /// Discard to Print Slip
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnCancel_OnClick(object sender, RoutedEventArgs e)
        {
            App.ObjAwardPurchasesDetail.PlayerInformation = PlayerDal.FindPlayer(App.ObjAwardPurchasesDetail.PlayerInformation.UniversalPlayerId);
            App.ObjAwardPurchasesDetail.ActivePrizeInfo = new PrizeInfo();
            App.ObjAwardPurchasesDetail.ActiveShippingAddress = new ShippingAddress();
            App.ObjAwardPurchasesDetail.ShoppingCart = new ObservableCollection<PrizeInfo>();
            App.ObjAwardPurchasesDetail.IsShoppingCartRedeemed = false;
            ControlUtility.Redirect(ControlConstants.UcScanItem);       
        }
    }
}

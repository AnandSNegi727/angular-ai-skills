using GiftPointsRedemptionClient.Common;
using GiftPointsRedemptionClient.DAL;
using GiftPointsRedemptionClient.Entities;
using GiftPointsRedemptionClient.Logging;
using System.Linq;
using System.Windows;

namespace GiftPointsRedemptionClient.Controls
{
    /// <summary>
    /// Interaction logic for uctlDeleteAddress.xaml
    /// </summary>
    public partial class UctlDeleteAddress
    {
        #region Variable Declaration
        private ShippingAddress deleteAddress;
        #endregion

        /// <summary>
        /// Initialize Control's Component
        /// </summary>
        public UctlDeleteAddress()
        {
            InitializeComponent();
            App.ObjAwardPurchasesDetail.HeaderMessage = MessageConstants.HeaderMsgConfirmDelete;
            if (App.ObjAwardPurchasesDetail.ShippingAddressList != null && App.ObjAwardPurchasesDetail.ShippingAddressList.Count > 0)
                deleteAddress = App.ObjAwardPurchasesDetail.ShippingAddressList.FirstOrDefault(x => x.DeleteAddress);
        }

        /// <summary>
        /// Reset all controls and set datacontext to be used
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void UctlDeleteAddress_OnLoaded(object sender, RoutedEventArgs e)
        {
            if (deleteAddress != null)
            {
                DataContext = deleteAddress;
            }
        }

        /// <summary>
        /// Cancel deleting address and return to ship address screen.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnCancel_OnClick(object sender, RoutedEventArgs e)
        {
            ControlUtility.Redirect(ControlConstants.UcDropShipAddress);
        }

        /// <summary>
        /// Delete address and return to ship address screen.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnDelete_OnClick(object sender, RoutedEventArgs e)
        {
            if (deleteAddress != null)
            {
                deleteAddress.Active = false;
                AddressDal.SaveOrUpdate(deleteAddress);
                LoggingManager.LogEvent(LogLevel.Info, string.Format(MessageConstants.MsgErrDeleteAddress, App.ObjAwardPurchasesDetail.PlayerInformation.UniversalPlayerId, deleteAddress.CompleteAddress, deleteAddress.Id));
                App.ObjAwardPurchasesDetail.ShippingAddressList = AddressDal.Get(App.ObjAwardPurchasesDetail.PlayerInformation.PlayerId);
            }
            ControlUtility.Redirect(ControlConstants.UcDropShipAddress);
        }
    }
}

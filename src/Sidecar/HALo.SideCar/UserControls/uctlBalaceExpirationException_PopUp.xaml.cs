using Ati.Buckets.Models.Enums;
using ATI.OasisLoyalty.BatchingService.ContractsSvc;
using HALo.SideCar.Client.Manager;
using HALo.SideCar.Client.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace HALo.SideCar.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlBalaceExpirationException_PopUp.xaml
    /// </summary>
    public partial class uctlBalaceExpirationException_PopUp : UserControl
    {
        #region Private Variables
        private ClientManager clientManager = null;
        #endregion
        public uctlBalaceExpirationException_PopUp()
        {
            InitializeComponent();
            clientManager = new ClientManager();
        }
        
        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                BucketsToExpire.DisplayMemberPath = "DisplayName";
                BucketsToExpire.SelectedValuePath = "DisplayName";
                BucketsToExpire.ItemsSource = App.PlayerBalanceExpirationCollection.Count > 0 ? App.PlayerBalanceExpirationCollection : new List<Ati.Buckets.Models.BO.BalanceExpiration>();
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlBalanceExpirationException_Popup UserControl_Loaded :: " + ex.Message);
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                UIHelper.RemoveComponent(this.Parent);
                ClientManager.ConfirmStatus = true;
                ClientManager.confirm();
                var home = (UctlHome)GetDescendantFromName(App.Current.MainWindow, "homeCtrl");
                home.DashBoardLoading(ClientManager.objPlayerSearch);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlBalanceExpirationException_Popup CloseButton_Click :: " + ex.Message);
            }
        }

        public static FrameworkElement GetDescendantFromName(DependencyObject parent, string name)
        {
            int count = VisualTreeHelper.GetChildrenCount(parent);

            if (count < 1)
                return null;

            FrameworkElement fe;

            for (int i = 0; i < count; i++)
            {
                fe = VisualTreeHelper.GetChild(parent, i) as FrameworkElement;
                if (fe != null)
                {
                    if (fe.Name == name)
                        return fe;

                    fe = GetDescendantFromName(fe, name);
                    if (fe != null)
                        return fe;
                }
            }

            return null;
        }

        private void lblRemoveException_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (ClientManager.CheckDeceasedFlag(ClientManager.AccountDetails.PlayerId))
            {
                App.getMessage("DAPPlDeny");
                ClientManager.Message = HALo.SideCar.Client.Resources.Resource.FUNCTION_NOT_ALLOWED;
                UIHelper.LoadComponent(this.Parent, UIHelper.MESSAGEBOX);
                return;
            }
            ConfirmBox.Visibility = Visibility.Visible;
            ConfirmBox.UpdateMessageTextBlock.Text = "Are you sure you want to remove all exceptions on bucket for this player?";
        }

        private void ConfirmBox_UserConfirmed()
        {
            try
            {
                ConfirmBox.Visibility = Visibility.Hidden;
                RemoveAllException();
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlBalanceExpirationException_Popup ConfirmBox_UserConfirmed -->" + ex.Message);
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
                ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlBalanceExpirationException_Popup ConfirmBox_IsVisibleChanged -->" + ex.Message);
            }
        }



        private void RemoveAllException()
        {
            try
            {
                List<short> bucketViewIds = new List<short>();
                short interfaceId = (short)ClientManager.InterfaceId;
                Ati.Buckets.Models.BO.BalanceExpiration balanceExpiration = new Ati.Buckets.Models.BO.BalanceExpiration()
                {
                    PlayerId = Convert.ToInt64(ClientManager.objPlayerSearch.PlayerId),
                    BucketViewIds = bucketViewIds,
                    PropertyId = ClientManager.PropertyID,
                    InterFaceId = Convert.ToInt16(interfaceId),
                    UserId = ClientManager.LoggedInUserId
                };

                int result = ClientManager.ApplyException(balanceExpiration);
                if (result == 1)
                {
                    App.PlayerBalanceExpirationCollection = new List<Ati.Buckets.Models.BO.BalanceExpiration>();
                    MessageBox.Show("Exception Removed successfully !","SUCCESS");
                }
                else
                {
                    MessageBox.Show("Error in removing the exception.","ERROR");
                }
                UserControl_Loaded(null, null);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlBalanceExpirationException lblRemoveException_MouseLeftButtonUp :: " + ex.Message);
            }
        }
    }
}

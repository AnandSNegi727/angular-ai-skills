using Ati.Buckets.Models.Enums;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
using ATI.Loyalty.Lite.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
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
using ATI.Loyalty.Lite.Entity;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlBalanceExpirationException.xaml
    /// </summary>
    public partial class uctlBalanceExpirationException : UserControl
    {
        List<balanceExceptionDet> AvailableProperties = new List<balanceExceptionDet>();
        List<balanceExceptionDet> SelectedProperties = new List<balanceExceptionDet>();
        public ClientManager clientManager;
        public uctlBalanceExpirationException()
        {
            clientManager = new ClientManager();
            InitializeComponent();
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
                ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlBalanceExpirationException CloseButton_Click :: " + ex.Message);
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

        private void AddBucketButton_Click(object sender, RoutedEventArgs e)
        {
            foreach (var item in BucketsToExpire.SelectedItems)
            {
                var selItem = item as balanceExceptionDet;

                SelectedProperties.Add(selItem);
                AvailableProperties.Remove(selItem);
            }

            SelectedProperties.Sort(new Comparison<balanceExceptionDet>((x, y) => { return String.Compare(x.BucketViewName, y.BucketViewName); }));

            BucketsToExpire.ItemsSource = null;
            BucketsToExpire.ItemsSource = AvailableProperties;
            BucketsToApplyException.ItemsSource = null;
            BucketsToApplyException.ItemsSource = SelectedProperties;
        }

        private void AddAllBucketButton_Click(object sender, RoutedEventArgs e)
        {
            foreach (var selItem in AvailableProperties)
            {
                SelectedProperties.Add(selItem);
            }
            SelectedProperties.Sort(new Comparison<balanceExceptionDet>((x, y) => { return String.Compare(x.BucketViewName, y.BucketViewName); }));
            AvailableProperties = new List<balanceExceptionDet>();
            BucketsToExpire.ItemsSource = null;
            BucketsToExpire.ItemsSource = AvailableProperties;
            BucketsToApplyException.ItemsSource = null;
            BucketsToApplyException.ItemsSource = SelectedProperties;
        }

        private void RemoveAllBucketButton_Click(object sender, RoutedEventArgs e)
        {
            foreach (var selItem in SelectedProperties)
            {
                AvailableProperties.Add(selItem);
            }

            AvailableProperties.Sort(new Comparison<balanceExceptionDet>((x, y) => { return String.Compare(x.BucketViewName, y.BucketViewName); }));
            SelectedProperties = new List<balanceExceptionDet>();

            BucketsToExpire.ItemsSource = null;
            BucketsToExpire.ItemsSource = AvailableProperties;
            BucketsToApplyException.ItemsSource = null;
            BucketsToApplyException.ItemsSource = SelectedProperties;
        }

        private void RemoveBucketButton_Click(object sender, RoutedEventArgs e)
        {
            foreach (var item in BucketsToApplyException.SelectedItems)
            {
                var selItem = item as balanceExceptionDet;

                AvailableProperties.Add(selItem);
                SelectedProperties.Remove(selItem);
            }

            AvailableProperties.Sort(new Comparison<balanceExceptionDet>((x, y) => { return String.Compare(x.BucketViewName, y.BucketViewName); }));

            BucketsToExpire.ItemsSource = null;
            BucketsToExpire.ItemsSource = AvailableProperties;
            BucketsToApplyException.ItemsSource = null;
            BucketsToApplyException.ItemsSource = SelectedProperties;
        }

        private void lblApplyException_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            try
            {
                if (BucketsToApplyException.Items.Count <= 0)
                {
                    lblError.Content = "There are no buckets to Apply Exception";
                    return;
                }
                var selectedIds = BucketsToApplyException.Items.OfType<balanceExceptionDet>().Select(x => Convert.ToInt16(x.BucketViewId)).ToList();
                List<int> bucketViewIds = new List<int>();
                short interfaceId = (short)ClientManager.InterfaceId;      

                Ati.Buckets.Models.BO.BalanceExpiration balanceExpiration = new Ati.Buckets.Models.BO.BalanceExpiration()
                {
                    PlayerId = Convert.ToInt64(ClientManager.objPlayerSearch.PlayerId),
                    BucketViewIds = selectedIds,
                    PropertyId = ClientManager.PropertyID,
                    InterFaceId = Convert.ToInt16(interfaceId),
                    UserId = ClientManager.LoggedInUserId
                };

                int result = ClientManager.ApplyException(balanceExpiration);
                if (result == 1)
                {
                    lblError.Content = "Exception Applied successfully.";
                    lblError.Foreground = new SolidColorBrush(Colors.Green);
                }
                else
                {
                    lblError.Content = "Error occured in applying Exception.";
                    lblError.Foreground = new SolidColorBrush(Colors.Red);
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlBalanceExpirationException lblApplyException_MouseLeftButtonUp :: " + ex.Message);
            }

        }

        private void lblRemoveException_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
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
                    lblError.Content = "Exception Removed successfully.";
                    lblError.Foreground = new SolidColorBrush(Colors.Green);
                }
                else
                {
                    lblError.Content = "Error occured in applying Exception.";
                    lblError.Foreground = new SolidColorBrush(Colors.Red);
                }
                UserControl_Loaded(null, null);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlBalanceExpirationException lblRemoveException_MouseLeftButtonUp :: " + ex.Message);
            }
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                SelectedProperties = new List<balanceExceptionDet>();
                AvailableProperties = new List<balanceExceptionDet>();
                List<long> ExceptionBucketViewIds = new List<long>();
                var bucketViewsList = ClientManager.AllBucketViews?.Where(x => x.IsActive && (!x.PrimaryBucketViewId.HasValue || x.PrimaryBucketViewId == 0)).ToList();
                var validBucketViews = clientManager.ValidateBucketViews(bucketViewsList, false, isBalanceExirationException:true, filterPointInTime:false);
                foreach (var validBucketView in validBucketViews)
                {
                    AvailableProperties.Add(new balanceExceptionDet { BucketViewId = validBucketView.Id, BucketViewName = validBucketView.DisplayName });
                }
                var balanceExceptionExpirations = clientManager.GetPlayerBucketExceptions(Convert.ToInt64(ClientManager.objPlayerSearch.PlayerId));
                if (balanceExceptionExpirations != null && balanceExceptionExpirations.Any())
                {
                    SelectedProperties = AvailableProperties.Where(x => balanceExceptionExpirations.Any(y => y.DisplayName.Trim() == x.BucketViewName.Trim())).ToList();
                    AvailableProperties = AvailableProperties.Except<balanceExceptionDet>(SelectedProperties).ToList();
                }
                AvailableProperties.Sort(new Comparison<balanceExceptionDet>((x, y) => { return String.Compare(x.BucketViewName, y.BucketViewName); }));
                SelectedProperties.Sort(new Comparison<balanceExceptionDet>((x, y) => { return String.Compare(x.BucketViewName, y.BucketViewName); }));

                BucketsToExpire.DisplayMemberPath = "BucketViewName";
                BucketsToExpire.SelectedValuePath = "BucketViewId";
                BucketsToExpire.ItemsSource = AvailableProperties;

                BucketsToApplyException.DisplayMemberPath = "BucketViewName";
                BucketsToApplyException.SelectedValuePath = "BucketViewId";
                BucketsToApplyException.ItemsSource = SelectedProperties;
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlBalanceExpirationException BindAllBuckes :: " + ex.Message);
            }
        }

        private void lblCancel_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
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
                ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlBalanceExpirationException CloseButton_Click :: " + ex.Message);
            }
        }

        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {
            try
            {
                ClientManager.logEvent(LogLevel.INFO, "UctlBalanceExpirationException.xaml Unloaded.");
            }
            catch (Exception)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlBalanceExpirationException UserControl_Unloaded");
            }
        }
    }
}

using Ati.Buckets.Models.BO.BucketStore;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.Utilities;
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

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for UctlFlagBucketBalanceExpiration.xaml
    /// </summary>
    public partial class UctlFlagBucketBalanceExpiration : UserControl
    {
        public UctlFlagBucketBalanceExpiration()
        {
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                UIHelper.RemoveComponent(this.Parent);
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  UctlFlagBucketBalanceExpiration CloseButton_Click -->" + ex.Message);
            }
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            var bucketViewInfo = ClientManager.BucketViewInfoCollection;
            var bucketInfoCollection = ClientManager.BucketInfoCollection;

            BucketInfo bucketInfoDetail = null;

            try
            {
                foreach (var bucketbalExpiration in ClientManager.BucketBalanceExpirationList)
                {
                    var bvInfo = bucketViewInfo.Where(x => x.DisplayName.Equals(bucketbalExpiration.BucketViewDisplayName, StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault();

                    var primaryBucketId = bvInfo.BucketInfo.FirstOrDefault(x => x.IsPrimaryBucket).Id;

                    bucketInfoDetail = bucketInfoCollection.FirstOrDefault(b => b.ID == primaryBucketId);

                    bucketbalExpiration.ExpiredAmount = FormatUtility.GetFormattedAmount(bucketInfoDetail.CurrencySymbol,
                                                        string.IsNullOrWhiteSpace(bucketInfoDetail.CurrencySymbol)? Convert.ToDecimal(bucketbalExpiration.ExpiredAmount):
                                                        Convert.ToDecimal(bucketbalExpiration.ExpiredAmount.Replace(bucketInfoDetail.CurrencySymbol, string.Empty)),
                                                        bucketInfoDetail.DataPrecision);
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, $"Error in  UctlFlagBucketBalanceExpiration UserControl_Loaded -->{ex}");
            }

            BucketBalanceExpiration.ItemsSource = ClientManager.BucketBalanceExpirationList.OrderByDescending(x => x.ExpirationDateTime).ToList();
        }
    }
}

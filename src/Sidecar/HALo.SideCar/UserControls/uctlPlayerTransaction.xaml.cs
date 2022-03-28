using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using HALo.SideCar.Client.Manager;
using Infragistics.Controls.Grids;
using HALo.SideCar.Client.Utilities;
using HALo.SideCar.Entity;
using System.Reflection;
using System.Linq;
using HALo.SideCar.Entity.Enums;
using EbBucketView = Ati.Buckets.Models.BO.BucketView;
using HALo.SideCar.Client.Common;
using Ati.Buckets.Models.SearchOptions;
using System.Data.SqlTypes;

namespace HALo.SideCar.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlPlayerTransaction.xaml
    /// </summary>
    public partial class uctlPlayerTransaction : UserControl
    {
        public uctlPlayerTransaction()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            BindBuckets();
        }

        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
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
                ClientManager.logEvent(LogLevel.ERROR, $"Error in  {MethodBase.GetCurrentMethod().Name} {MethodBase.GetCurrentMethod().ReflectedType.Name} --> {ex.ToString()}");
            }
        }
        private void BindBuckets()
        {

            if (ClientManager.BucketViewInfoCollection != null)
            {
                var extendedBucketViewList = ClientManager.DefaultAndConsolidatedBucketViewInfoCollection;

                extendedBucketViewList = extendedBucketViewList
                                       ?.Where(x => (!x.PrimaryBucketViewId.HasValue || x.PrimaryBucketViewId == 0) &&
                                       !x.Name.Equals(Constants.SeededBucket_TierPoints, StringComparison.InvariantCulture) &&
                                       !x.Name.Equals(Constants.SeededBucket_UniversalPoints, StringComparison.InvariantCulture)
                                       )?.ToList();

                //extendedBucketViewList = BucketViewHelper.FilterOutPointInTimeBucketViews(extendedBucketViewList);

                var bucketInfos = ClientManager.BucketInfoCollection;
                bucketInfos = bucketInfos?.Where(x => x.IsPointInTime)?.ToList();
                extendedBucketViewList= extendedBucketViewList?.Where(x => !x.BucketInfo.Any(y => bucketInfos?.Any(z => z.ID == y.Id) == true))?.ToList();
                
                //exclude Freeplay bucket
                List<int> FreePlaybucketViewList = new List<int>();
                extendedBucketViewList.ForEach(x =>
                {
                    if (x.BucketInfo != null)
                    {
                        int id = x.BucketInfo.ToList().FirstOrDefault().Id;
                        var info = bucketInfos?.FirstOrDefault(y => y.ID == id);
                        if (info != null && info.IsFreeplay)
                        {
                            FreePlaybucketViewList.Add(x.Id);
                        }
                    }
                });

                foreach (int ID in FreePlaybucketViewList)
                {
                    extendedBucketViewList = extendedBucketViewList.Where(x => x.Id != ID).ToList();
                }

                // bucketViewInfo = extendedBucketViewList;
                extendedBucketViewList = extendedBucketViewList.OrderBy(m => m.DisplayName).ToList();
                //extendedBucketViewList.Insert(0, new EbBucketView.BucketViewInfo { DisplayName = "--Select Bucket--", Id = 0 });
                ddlBucketType.ItemsSource = extendedBucketViewList;
                ddlBucketType.DisplayMemberPath = "DisplayName";
                ddlBucketType.SelectedValuePath = "Id";
                ddlBucketType.SelectedIndex =0;

                DateTimeOffset startDate = SqlDateTime.MinValue.Value;
                DateTimeOffset endDate = new DateTime(2079, 6, 6);
               
                PlayerTransactionSearchOption playerTransactionSearch = new PlayerTransactionSearchOption()
                {
                    BucketViewIds = new List<int>() { (int)ddlBucketType.SelectedValue },
                   Status = new List<string>() {"Adjustment", "Redeem", "Reward", "Issue", "Void", "Expired", "CEPIn" },               
                    PropertyIds = new List<long>() {1,7},
                    FromDTO = startDate,
                    ToDTO = endDate,
                    Skip = 0,
                    Top = 50
                };               

                 var playerid = ClientManager.AccountDetails.PlayerId;
                 object playerTransactions = ClientManager.PlayerTransaction(playerid, playerTransactionSearch);
                
            }
        }
    }
}

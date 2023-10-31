using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.UniMergeService.Shared.Entities;
using ATI.Loyalty.UniMergeService.Shared.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace UniMerge.Controls.UnMerge
{
    /// <summary>
    /// Interaction logic for uctlUniverseUnMerge.xaml
    /// </summary>
    public partial class uctlUniverseUnMerge : Window
    {
        private const int TOTALPROGRESSCOUNT = 4;
        private const char UNIVERSAL_UNMERGE = '!';
        private const string SUCCESS = "Success";
        private const string UNMERGESUCCESS = "Unmerge Success";
        private const string UNMERGE_COMPLETE = "UnMerge Complete";
        private const int ZERO = 0;

        private const char UNIVERSAL_MERGE = 'U';
        private const string TI_PROMOTIONS = "tiPromotions";
        private const string MERGE_COMPLETE = "Merge Complete";
        private const string RETRY = "Retry";
        private const string REBUILD_TRIPS = "RebuildTrips";

        #region Private Variables
        private int countSuccessProgress = 0;
        private int countProgress = 0;
        private int countTotal = 0;
        private long _mergeInquirySessionId;
        private long _survivorPlayerId;
        private long _victimPlayerId;
        private long _universalPropertyId;
        private long _transactionId;
        private IUniMergeWebService _serviceClient = null;
        private List<MergeTransactionDetail> lstMergeTransactionDetail = null;
        private const string MERGE_TIER_POINTS = "MergeTierPoints";
        private const string FAILED = "Failed";
        private const string UNMERGE_PERSONALINFO = "UnMergePersonalInfo";
        private const string UNMERGE_PLAYERBUCKETS = "UnMergePlayerBuckets";
        private const string UNMERGE_SUCCESS = "Unmerge Success";
        private const string UNMERGE_FAILED = "Unmerge Failed";
        private const string UNMERGE_REPROCESSRUNNINGBALANCES = "ReprocessPlayerRunningBalances";
        private const string UNMERGE_REPROCESSAWARDOFFERS = "ReprocessPlayerRunningBalancesAwardOffers";


        #endregion

        public uctlUniverseUnMerge()
        {
            InitializeComponent();
            ChannelFactory<IUniMergeWebService> factory = new ChannelFactory<IUniMergeWebService>(Common.Constants.IUniMergeService);
            _serviceClient = factory.CreateChannel();
            lstMergeTransactionDetail = new List<MergeTransactionDetail>();
        }

        public uctlUniverseUnMerge(long mergeInquirySessionId, long survivorPlayerId, long victimPlayerId, long universalPropertyId, long transactionId)
        {
            InitializeComponent();
            Reset();
            _mergeInquirySessionId = mergeInquirySessionId;
            _survivorPlayerId = survivorPlayerId;
            _victimPlayerId = victimPlayerId;
            _universalPropertyId = universalPropertyId;
            _transactionId = transactionId;
            App.SingleMerge.CurrentStep = 3;
            ChannelFactory<IUniMergeWebService> factory = new ChannelFactory<IUniMergeWebService>(Common.Constants.IUniMergeService);
            _serviceClient = factory.CreateChannel();
            lstMergeTransactionDetail = new List<MergeTransactionDetail>();
        }

        private void Reset()
        {
            PersonalInfoSuccessPanel.Visibility = Visibility.Collapsed;
            PersonalInfoFailPanel.Visibility = Visibility.Collapsed;
            PlayerDataSuccessPanel.Visibility = Visibility.Collapsed;
            PlayerDataFailPanel.Visibility = Visibility.Collapsed;
            TPSuccessPanel.Visibility = Visibility.Collapsed;
            TPFailPanel.Visibility = Visibility.Collapsed;
            BucketsSuccessPanel.Visibility = Visibility.Collapsed;
            BucketsFailPanel.Visibility = Visibility.Collapsed;
            RebuildTripsSuccessPanel.Visibility = Visibility.Collapsed;
            RebuildTripsFailPanel.Visibility = Visibility.Collapsed;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoggingManager.WriteInfo($"MergeInquirySessionId: {_mergeInquirySessionId} Victim: {_victimPlayerId} Survivor: {_survivorPlayerId} - Starting Universal" +
                $" Merge UniversalPropertyId: {_universalPropertyId}.", "Window_Loaded - Universal UnMerge");

            this.ShowInTaskbar = false;
            UniMerge.Entities.DisplayNames BucketDisplayName = new UniMerge.Entities.DisplayNames();

            Dispatcher.Invoke(DispatcherPriority.Normal, (Action)(
                () =>
                {
                    try
                    {
                        BucketDisplayName = UniMerge.Entities.DisplayNames.CastDisplayNamesToClientInstance(_serviceClient.GetBucketDisplayName());
                    }
                    catch (Exception ex)
                    {
                        LoggingManager.WriteError(ex.ToString(), "Bucket Display Name - Universal UnMerge");
                    }
                }
            ));

            this.DataContext = BucketDisplayName;
            tiTierPoint.Header = $"{BucketDisplayName.Tier}";

            countTotal = tabUniverse.Items.Count;
            TotalCategoriesCount.Text = $"   of {countTotal} categories unmerged.";

            List<MergeTransactionDetail> statusList = new List<MergeTransactionDetail>();
            while (!statusList.Any())
            {
                try
                {
                    statusList = _serviceClient.GetAllActiveTransactions(50, null, UNIVERSAL_UNMERGE, App.SingleMerge.MergeEnquirySessionId, null, null);
                }
                catch (Exception ex)
                {
                    LoggingManager.WriteInfo(ex.ToString(), "Window_Loaded - UniversalUnMerge");
                }
            }

            while (!statusList[ZERO].Status.Equals(SUCCESS, StringComparison.InvariantCultureIgnoreCase)
                && !statusList[ZERO].Status.Equals(FAILED, StringComparison.InvariantCultureIgnoreCase))
            {
                statusList = new List<MergeTransactionDetail>();
                try
                {
                    statusList = _serviceClient.GetAllActiveTransactions(50, null, UNIVERSAL_UNMERGE, App.SingleMerge.MergeEnquirySessionId, null);
                }
                catch (Exception ex)
                {
                    LoggingManager.WriteInfo(ex.ToString(), "Status List - Universal UnMerge");
                }
            }
            try
            {
                lstMergeTransactionDetail = _serviceClient.GetMergeDetail(App.SingleMerge.MergeEnquirySessionId, null);
            }
            catch (Exception ex)
            {
                LoggingManager.WriteInfo(ex.ToString(), "UnMerge Transaction Detail - Universal UnMerge");
            }
            Thread calcthread = new Thread(() =>
            {
                UnMergePersonalInfo();
                UnMergePlayerBuckets();
                UnMergeTierPoints();
                UnMergePlayerData();
                RebuildTrips();
            });

            calcthread.Start();
            CheckForRetry();
        }

        private void UnMergePlayerBuckets()
        {
            LoggingManager.WriteInfo($"MergeInquirySessionId: {_mergeInquirySessionId} Victim: {_victimPlayerId} Survivor: {_survivorPlayerId} - " +
                $"UnMergePlayerBuckets: START", "UnMerge Player Buckets - Universal UnMerge");

            Dispatcher.Invoke(DispatcherPriority.Normal, (Action)(
                () =>
                {
                    List<MergeTransactionDetail> transactionDetail = new List<MergeTransactionDetail>();

                    transactionDetail.Add(lstMergeTransactionDetail.FirstOrDefault(x => x.ReferenceEntity.Equals(UNMERGE_PLAYERBUCKETS, StringComparison.InvariantCultureIgnoreCase)));
                    transactionDetail.Add(lstMergeTransactionDetail.FirstOrDefault(x => x.ReferenceEntity.Equals(UNMERGE_REPROCESSAWARDOFFERS, StringComparison.InvariantCultureIgnoreCase)));
                    transactionDetail.Add(lstMergeTransactionDetail.FirstOrDefault(x => x.ReferenceEntity.Equals(UNMERGE_REPROCESSRUNNINGBALANCES, StringComparison.InvariantCultureIgnoreCase)));
                    if (transactionDetail != null)
                    {
                        if (transactionDetail.Where(x=> x.ReferenceEntity.Equals(UNMERGE_PLAYERBUCKETS, StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault().Status.Equals(SUCCESS, StringComparison.InvariantCultureIgnoreCase)
                        && transactionDetail.Where(x => x.ReferenceEntity.Equals(UNMERGE_REPROCESSAWARDOFFERS, StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault().Status.Equals(UNMERGE_SUCCESS, StringComparison.InvariantCultureIgnoreCase)
                        && transactionDetail.Where(x => x.ReferenceEntity.Equals(UNMERGE_REPROCESSRUNNINGBALANCES, StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault().Status.Equals(UNMERGE_SUCCESS, StringComparison.InvariantCultureIgnoreCase))
                        {
                            LoggingManager.WriteInfo($"MergeInquirySessionId: {_mergeInquirySessionId} Victim: {_victimPlayerId} Survivor: {2} - " +
                                $"UnMergePlayerBuckets: SUCCESS", "UnMerge Player Buckets - Universal UnMerge");
                            SetStatus(true, tiBuckets, BucketsSuccessPanel);
                        }
                        else
                        {
                            LoggingManager.WriteInfo($"MergeInquirySessionId: {_mergeInquirySessionId} Victim: {_victimPlayerId} Survivor: {_survivorPlayerId} - " +
                                $"UnMergePlayerBuckets: Failed", "UnMerge Player Buckets - Universal UnMerge");
                            SetStatus(false, tiBuckets, BucketsFailPanel);
                        }
                    }
                }
            ));
        }

        private void UnMergePlayerData()
        {
            LoggingManager.WriteInfo($"MergeInquirySessionId: {_mergeInquirySessionId} Victim: {_victimPlayerId} Survivor: {_survivorPlayerId} - " +
                $"UnMergePlayerData: START", "UnMerge Player Data - Universal UnMerge");

            Dispatcher.Invoke(DispatcherPriority.Normal, (Action)(
                () =>
                {
                    MergeTransactionDetail transactionDetail = null;
                    //Unmerge play data is done via same proc as that of transactions.
                    transactionDetail = lstMergeTransactionDetail.FirstOrDefault(x => x.ReferenceEntity.Equals(UNMERGE_PLAYERBUCKETS, StringComparison.InvariantCultureIgnoreCase));


                    if (transactionDetail != null)
                    {
                        if (transactionDetail.Status.Equals(SUCCESS, StringComparison.InvariantCultureIgnoreCase))
                        {
                            LoggingManager.WriteInfo($"MergeInquirySessionId: {_mergeInquirySessionId} Victim: {_victimPlayerId} Survivor: {_survivorPlayerId} - " +
                                $"UnMergePlayerData: SUCCESS ", "UnMerge Player Data - Universal UnMerge");
                            SetStatus(true, tiPlayerData, PlayerDataSuccessPanel);
                        }
                        else
                        {
                            LoggingManager.WriteInfo($"MergeInquirySessionId: {_mergeInquirySessionId} Victim: {_victimPlayerId} Survivor: {_survivorPlayerId} - " +
                                $"UnMergePlayerData: FAILED", "UnMerge Player Data - Universal UnMerge");
                            SetStatus(false, tiPlayerData, PlayerDataFailPanel);
                        }
                    }
                }
            ));
        }

        private void UnMergePersonalInfo()
        {
            LoggingManager.WriteInfo($"MergeInquirySessionId: {_mergeInquirySessionId} Victim: {_victimPlayerId} Survivor: {_survivorPlayerId} - " +
                $"UnMergePersonalInfo: START", "UnMerge Personal Info - Universal UnMerge");

            Dispatcher.Invoke(DispatcherPriority.Normal, (Action)(
                () =>
                {
                    MergeTransactionDetail transactionDetail = null;
                    transactionDetail = lstMergeTransactionDetail.FirstOrDefault(x => x.ReferenceEntity.Equals(UNMERGE_PERSONALINFO, StringComparison.InvariantCultureIgnoreCase));

                    if (transactionDetail != null)
                    {
                        if (transactionDetail.Status.Equals(SUCCESS, StringComparison.InvariantCultureIgnoreCase))
                        {
                            LoggingManager.WriteInfo($"MergeInquirySessionId: {_mergeInquirySessionId} Victim: {_victimPlayerId} Survivor: {2} - " +
                                $"UnMergePersonalInfo: SUCCESS", "UnMerge Personal Info - Universal UnMerge");
                            SetStatus(true, tiPersonalInfo, PersonalInfoSuccessPanel);
                        }
                        else
                        {
                            LoggingManager.WriteInfo($"MergeInquirySessionId: {_mergeInquirySessionId} Victim: {_victimPlayerId} Survivor: {_survivorPlayerId} - " +
                                $"UnMergePersonalInfo: Failed", "UnMerge Personal Info - Universal UnMerge");
                            SetStatus(false, tiPersonalInfo, PersonalInfoFailPanel);
                        }
                    }
                }
            ));
        }

        private void UnMergeTierPoints()
        {
            LoggingManager.WriteInfo($"MergeInquirySessionId: {_mergeInquirySessionId} Victim: {_victimPlayerId} Survivor: {_survivorPlayerId} - UnMergeTierPoints:" +
                $" START", "UnMerge Tier Points - Universal UnMerge");

            Dispatcher.Invoke(DispatcherPriority.Normal, (Action)(
                () =>
                {
                    MergeTransactionDetail transactionDetail = null;
                    transactionDetail = lstMergeTransactionDetail.FirstOrDefault(x => x.ReferenceEntity.Equals(MERGE_TIER_POINTS, StringComparison.InvariantCultureIgnoreCase));

                    if (transactionDetail != null)
                    {
                        if (transactionDetail.Status.Equals(UNMERGESUCCESS, StringComparison.InvariantCultureIgnoreCase))
                        {
                            LoggingManager.WriteInfo($"MergeInquirySessionId: {_mergeInquirySessionId} Victim: {_victimPlayerId} Survivor: {2} - UnMergeTierPoints:" +
                                $" SUCCESS", "UnMerge Tier Points - Universal UnMerge");
                            SetStatus(true, tiTierPoint, TPSuccessPanel);
                        }
                        else
                        {
                            LoggingManager.WriteInfo($"MergeInquirySessionId: {_mergeInquirySessionId} Victim: {_victimPlayerId} Survivor: {_survivorPlayerId} - " +
                                $"UnMergeTierPoints: Failed", "UnMerge Tier Points - Universal UnMerge");
                            SetStatus(false, tiTierPoint, TPFailPanel);
                        }
                    }
                }
            ));
        }

        private void RebuildTrips()
        {
            LoggingManager.WriteInfo($"MergeInquirySessionId: {_mergeInquirySessionId} Victim: {_victimPlayerId} Survivor: {_survivorPlayerId} - RebuildTrips: " +
                $"START", "UnMerge Rebuild Trips - Universal UnMerge");

            Dispatcher.Invoke(DispatcherPriority.Normal, (Action)(
                () =>
                {
                    MergeTransactionDetail transactionDetail = null;
                    transactionDetail = lstMergeTransactionDetail.FirstOrDefault(x => x.ReferenceEntity.Equals("RebuildTrips", StringComparison.InvariantCultureIgnoreCase));

                    if (transactionDetail != null)
                    {
                        if (transactionDetail.Status.Equals(UNMERGESUCCESS, StringComparison.InvariantCultureIgnoreCase))
                        {
                            LoggingManager.WriteInfo($"MergeInquirySessionId: {_mergeInquirySessionId} Victim: {_victimPlayerId} Survivor: {2} - RebuildTrips: " +
                                $"SUCCESS", "UnMerge Rebuild Trips - Universal UnMerge");
                            SetStatus(true, tiRebuildTrips, RebuildTripsSuccessPanel);
                        }
                        else
                        {
                            LoggingManager.WriteInfo($"MergeInquirySessionId: {_mergeInquirySessionId} Victim: {_victimPlayerId} Survivor: {_survivorPlayerId} - " +
                                $"RebuildTrips: Failed", "UnMerge Rebuild Trips - Universal UnMerge");
                            SetStatus(false, tiRebuildTrips, RebuildTripsFailPanel);
                        }
                    }
                }
            ));
        }

        private void SetStatus(bool result, TabItem tabItem, StackPanel statusPanel, StackPanel defaultPanel = null)
        {
            tabItem.IsSelected = true;
            statusPanel.Visibility = Visibility.Visible;

            if (defaultPanel != null)
            {
                defaultPanel.Visibility = Visibility.Collapsed;
            }

            if (result && countSuccessProgress < countTotal)
                countSuccessProgress++;

            if (countProgress < TOTALPROGRESSCOUNT)
            {
                countProgress++;
            }
            else
            {
                btnOk.IsEnabled = true;
                LoggingManager.WriteInfo($"MergeInquirySessionId: {_mergeInquirySessionId} Victim: {_victimPlayerId} Survivor: {_survivorPlayerId} - Universal " +
                    $"Merge Completed", "UnMerge Rebuild Trips - Universal UnMerge");
            }

            LabelCountProgress.Text = countSuccessProgress.ToString();
        }
        /// <summary>
        /// Handles the OnClick event of the btnOk control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void btnOk_OnClick(object sender, RoutedEventArgs e)
        {
            App.SingleMerge.CurrentStep = 4;
            this.Close();
        }

        ///// <summary>
        ///// Checks for retry.
        ///// </summary>
        private void CheckForRetry()
        {
            LoggingManager.WriteInfo($"call {nameof(CheckForRetry)}", $"CheckForRetry - Universal Merge");
            List<MergeTransactionDetail> _failedTransaction = new List<MergeTransactionDetail>();

            lstMergeTransactionDetail = _serviceClient.GetMergeDetail(App.SingleMerge.MergeEnquirySessionId, null);
            _failedTransaction = lstMergeTransactionDetail.Where(x => x.Status.Equals(FAILED, StringComparison.InvariantCultureIgnoreCase)).ToList();

            if (_failedTransaction.Any())
            {
                //To check for maximum retry count
                MergeTransactionDetail _mrgTransaction = null;
                _mrgTransaction = _failedTransaction.FirstOrDefault(x => x.ManualRetryCount >= App.ConfigValues.MaximumManualRetryCount);
                if (_mrgTransaction != null)
                {
                    btnRetry.Visibility = Visibility.Collapsed;
                }
                else
                {
                    btnRetry.IsEnabled = true;
                    btnRetry.Content = RETRY;
                    btnRetry.Visibility = Visibility.Visible;
                }
            }
            else
            {
                btnRetry.IsEnabled = false;
                btnRetry.Visibility = Visibility.Collapsed;
            }

            btnOk.IsEnabled = true;
            btnOk.Visibility = Visibility.Visible;
        }

        /// <summary>
        /// Handles the Click event of the btnRetry control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void btnRetry_Click(object sender, RoutedEventArgs e)
        {
            bool success, resultMergePlayerInfo = true, resultMergePlayerEBBuckets = true,
                resultMergeTierPoints = true, resultMergeTierPointsVictim = true, resultRebuildTrips = true, resultRebuildTrips2 = true;

            btnRetry.Visibility = Visibility.Collapsed;
            var mergeDetail = App.SingleMerge;
            List<MergeTransactionDetail> _failedTransaction = new List<MergeTransactionDetail>();
            _failedTransaction = lstMergeTransactionDetail.Where(x => x.Status.Equals(FAILED, StringComparison.InvariantCultureIgnoreCase)).ToList();

            //Get MergeAction for universalMerge because for unmerge transactions we send merge action id for universe merge
            List<MergeTransactionDetail> _successMergeTransaction = new List<MergeTransactionDetail>();
            try
            {
                _successMergeTransaction = _serviceClient.GetAllActiveTransactions(1, null, 'U', _mergeInquirySessionId, null, "Success");
            }
            catch (Exception ex)
            {
                LoggingManager.WriteInfo(ex.ToString(), "Window_Loaded - UniversalUnMerge");
            }

            if (_failedTransaction.Any())
            {
                //Updating the retry count
                MergeTransactionDetail mrgTransactionDetail = new MergeTransactionDetail();

                mrgTransactionDetail = _failedTransaction.FirstOrDefault(x => x.Status.Equals(FAILED, StringComparison.InvariantCultureIgnoreCase));
                mrgTransactionDetail.ManualRetryCount = mrgTransactionDetail.ManualRetryCount + 1;

                _serviceClient.InsertUpdateMergeAction(mrgTransactionDetail, mrgTransactionDetail.PropertyId);

                if (_failedTransaction.FirstOrDefault(x => x.ReferenceEntity.Equals(MERGE_TIER_POINTS, StringComparison.InvariantCultureIgnoreCase)) != null)
                {
                    resultMergeTierPointsVictim = _serviceClient.MergeTierPoints(_failedTransaction.FirstOrDefault(x => x.ReferenceEntity.Equals(MERGE_TIER_POINTS, StringComparison.InvariantCultureIgnoreCase))
                        .MergeActionId,
                            _mergeInquirySessionId,
                            _victimPlayerId,
                            App.UserDefaultPropId,
                            _failedTransaction.FirstOrDefault(x => x.ReferenceEntity.Equals(MERGE_TIER_POINTS, StringComparison.InvariantCultureIgnoreCase)).MergeDetailID);

                    resultMergeTierPoints = _serviceClient.MergeTierPoints(_failedTransaction.FirstOrDefault(x => x.ReferenceEntity.Equals(MERGE_TIER_POINTS, StringComparison.InvariantCultureIgnoreCase))
                        .MergeActionId,
                            _mergeInquirySessionId,
                            _survivorPlayerId,
                            App.UserDefaultPropId,
                            0, true);

                    TPSuccessPanel.Visibility = TPFailPanel.Visibility = Visibility.Collapsed;

                    if (resultMergeTierPoints && resultMergeTierPointsVictim)
                    {
                        SetStatus(true, tiTierPoint, TPSuccessPanel);
                    }
                    else
                    {
                        SetStatus(false, tiTierPoint, TPFailPanel);
                    }
                }
                if (_failedTransaction.FirstOrDefault(x => x.ReferenceEntity.Equals(UNMERGE_PERSONALINFO, StringComparison.InvariantCultureIgnoreCase)) != null && _successMergeTransaction.Any())
                {
                    resultMergePlayerInfo = _serviceClient.UnMergePersonalInfo(_successMergeTransaction.FirstOrDefault().MergeActionId,
                        _failedTransaction.FirstOrDefault(x => x.ReferenceEntity.Equals(UNMERGE_PERSONALINFO, StringComparison.InvariantCultureIgnoreCase)).MergeActionId,
                            _survivorPlayerId,
                            _victimPlayerId,
                            App.UserDefaultPropId,
                            ZERO, _failedTransaction.FirstOrDefault(x => x.ReferenceEntity.Equals(UNMERGE_PERSONALINFO, StringComparison.InvariantCultureIgnoreCase)).MergeDetailID);

                    PersonalInfoSuccessPanel.Visibility = PersonalInfoFailPanel.Visibility = Visibility.Collapsed;

                    if (resultMergePlayerInfo)
                    {
                        SetStatus(true, tiPersonalInfo, PersonalInfoSuccessPanel);
                    }
                    else
                    {
                        SetStatus(false, tiPersonalInfo, PersonalInfoFailPanel);
                    }
                }
                if (_failedTransaction.FirstOrDefault(x => x.ReferenceEntity.Equals(UNMERGE_PLAYERBUCKETS, StringComparison.InvariantCultureIgnoreCase)) != null && _successMergeTransaction.Any())
                {
                    resultMergePlayerEBBuckets = _serviceClient.UnMergeBuckets(_successMergeTransaction.FirstOrDefault().MergeActionId,
                            _failedTransaction.FirstOrDefault(x => x.ReferenceEntity.Equals(UNMERGE_PLAYERBUCKETS, StringComparison.InvariantCultureIgnoreCase)).MergeActionId,
                            _survivorPlayerId,
                            _victimPlayerId,
                            App.UserDefaultPropId,
                            ZERO,
                            _failedTransaction.FirstOrDefault(x => x.ReferenceEntity.Equals(UNMERGE_PLAYERBUCKETS, StringComparison.InvariantCultureIgnoreCase)).MergeDetailID);

                    BucketsSuccessPanel.Visibility = BucketsFailPanel.Visibility = Visibility.Collapsed;
                    PlayerDataSuccessPanel.Visibility = PlayerDataFailPanel.Visibility = Visibility.Collapsed;

                    if (resultMergePlayerEBBuckets)
                    {
                        SetStatus(true, tiBuckets, BucketsSuccessPanel);
                        SetStatus(true, tiPlayerData, PlayerDataSuccessPanel);
                    }
                    else
                    {
                        SetStatus(false, tiBuckets, BucketsFailPanel);
                        SetStatus(false, tiPlayerData, PlayerDataFailPanel);
                    }
                }
                if (_failedTransaction.FirstOrDefault(x => x.ReferenceEntity.Equals(REBUILD_TRIPS, StringComparison.InvariantCultureIgnoreCase)) != null)
                {
                    resultRebuildTrips = _serviceClient.RebuildTrips(_failedTransaction.FirstOrDefault(x => x.ReferenceEntity.Equals(REBUILD_TRIPS, StringComparison.InvariantCultureIgnoreCase)).MergeActionId, _failedTransaction.FirstOrDefault(x => x.ReferenceEntity.Equals(REBUILD_TRIPS, StringComparison.InvariantCultureIgnoreCase)).MergeDetailID, _survivorPlayerId, "Unimerge");
                    resultRebuildTrips2 = _serviceClient.RebuildTrips(_failedTransaction.FirstOrDefault(x => x.ReferenceEntity.Equals(REBUILD_TRIPS, StringComparison.InvariantCultureIgnoreCase)).MergeActionId, _failedTransaction.FirstOrDefault(x => x.ReferenceEntity.Equals(REBUILD_TRIPS, StringComparison.InvariantCultureIgnoreCase)).MergeDetailID, _victimPlayerId, "Unimerge");

                    RebuildTripsSuccessPanel.Visibility = RebuildTripsFailPanel.Visibility = Visibility.Collapsed;

                    if (resultRebuildTrips && resultRebuildTrips2)
                    {
                        SetStatus(true, tiRebuildTrips, RebuildTripsSuccessPanel);
                    }
                    else
                    {
                        SetStatus(true, tiRebuildTrips, RebuildTripsFailPanel);
                    }
                }

                success = resultMergeTierPointsVictim && resultMergePlayerInfo && resultMergePlayerEBBuckets && resultMergeTierPoints &&
                    resultRebuildTrips && resultMergePlayerEBBuckets;

                mrgTransactionDetail.Status = (success) ? SUCCESS : FAILED;
                mrgTransactionDetail.ReasonComment = (success) ? SUCCESS : FAILED;
                _serviceClient.InsertUpdateMergeAction(mrgTransactionDetail, mrgTransactionDetail.PropertyId);
                _serviceClient.InsertMergeSessionValues((success) ? UNMERGE_SUCCESS : UNMERGE_FAILED,
                                                                _victimPlayerId,
                                                                _survivorPlayerId,
                                                                App.CurrentUserId,
                                                                mrgTransactionDetail.PropertyId,
                                                                DateTimeOffset.Now,
                                                                mrgTransactionDetail.MassMergeId,
                                                                (int)CoreCommonEnums.ApplicationType.UniMerge,
                                                                _mergeInquirySessionId);
                CheckForRetry();
            }
            else
            {
                btnOk.IsEnabled = true;
                btnOk.Visibility = Visibility.Visible;
            }
        }
    }
}

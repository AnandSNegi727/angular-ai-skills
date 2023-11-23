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
using LoggingManager = ATI.Loyalty.Common.Shared.LoggingManager;

namespace UniMerge.Controls.SingleMerge
{
    /// <summary>
    /// Interaction logic for UniverseMergeProgress.xaml
    /// </summary>
    public partial class uctlUniverseMerge : Window
    {
        private const int TOTALPROGRESSCOUNT = 5;
        private const char UNIVERSAL_MERGE = 'U';
        private const string SUCCESS = "Success";
        private const string MERGE_STOP_CODE = "MergeStopCode";
        private const string MERGE_PLAY = "MergePlay";
        private const string MERGE_TIER_POINTS = "MergeTierPoints";
        private const string MERGE_COMP_POINTS = "MergeCompPoints";
        private const string MERGE_PLAYER_INFO = "MergePlayerInfo";
        private const string MERGE_PROMOTIONS = "MergePromotions";
        private const string MERGE_PLAYER_HOST = "MergePlayerHost";
        private const string MERGE_PLAYER_BUCKETS = "MergePlayerBuckets";
        private const string TI_PROMOTIONS = "tiPromotions";
        private const string MERGE_COMPLETE = "Merge Complete";
        private const string FAILED = "Failed";
        private const string RETRY = "Retry";
        private const string MERGE_PLAYER_PROMO_BALANCES = "MergePlayerPromoBalances";
        private const int ZERO = 0;
        private const string MERGE_ACHIEVERS = "MergeAchievers";
        private const string MERGE_STATUS = "MergeStatus";
        private const string REBUILD_TRIPS = "RebuildTrips";
        private const string MERGE_REPROCESSRUNNINGBALANCES = "ReprocessPlayerRunningBalances";
        private const string MERGE_REPROCESSAWARDOFFERS = "ReprocessPlayerRunningBalancesAwardOffers";

        #region Private Variables
        private int countSuccessProgress = ZERO;
        private int countProgress = ZERO;
        private int countTotal = ZERO;
        private long _mergeInquirySessionId;
        private long _survivorPlayerId;
        private long _victimPlayerId;
        private long _universalPropertyId;
        private long _transactionId;
        private IUniMergeWebService _serviceClient = null;
        private List<MergeTransactionDetail> lstMergeTransactionDetail = null;
        #endregion

        #region Constructors
        /// <summary>
        /// Initializes a new instance of the <see cref="uctlUniverseMerge"/> class.
        /// </summary>
        public uctlUniverseMerge()
        {
            InitializeComponent();
            ChannelFactory<IUniMergeWebService> factory = new ChannelFactory<IUniMergeWebService>(Common.Constants.IUniMergeService);
            _serviceClient = factory.CreateChannel();
            lstMergeTransactionDetail = new List<MergeTransactionDetail>();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="uctlUniverseMerge"/> class.
        /// </summary>
        /// <param name="mergeInquirySessionId">The merge inquiry session identifier.</param>
        /// <param name="survivorPlayerId">The survivor player identifier.</param>
        /// <param name="victimPlayerId">The victim player identifier.</param>
        /// <param name="universalPropertyId">The universal property identifier.</param>
        /// <param name="transactionId">The transaction identifier.</param>
        public uctlUniverseMerge(long mergeInquirySessionId, long survivorPlayerId, long victimPlayerId, long universalPropertyId, long transactionId)
        {
            InitializeComponent();
            Reset();
            _mergeInquirySessionId = mergeInquirySessionId;
            _survivorPlayerId = survivorPlayerId;
            _victimPlayerId = victimPlayerId;
            _universalPropertyId = universalPropertyId;
            _transactionId = transactionId;
            ChannelFactory<IUniMergeWebService> factory = new ChannelFactory<IUniMergeWebService>(Common.Constants.IUniMergeService);
            _serviceClient = factory.CreateChannel();
            lstMergeTransactionDetail = new List<MergeTransactionDetail>();
        }
        #endregion

        #region Private Methods
        /// <summary>
        /// Resets this instance.
        /// </summary>
        private void Reset()
        {
            PlayerSuccessPanel.Visibility = Visibility.Collapsed;
            PlayerFailPanel.Visibility = Visibility.Collapsed;
            PlayerInfoSuccessPanel.Visibility = Visibility.Collapsed;
            PlayerInfoFailPanel.Visibility = Visibility.Collapsed;
            TPSuccessPanel.Visibility = Visibility.Collapsed;
            TPFailPanel.Visibility = Visibility.Collapsed;
            PlayerDataSuccessPanel.Visibility = Visibility.Collapsed;
            PlayerDataFailPanel.Visibility = Visibility.Collapsed;
            HostsSuccessPanel.Visibility = Visibility.Collapsed;
            HostsFailPanel.Visibility = Visibility.Collapsed;
            BucketsSuccessPanel.Visibility = Visibility.Collapsed;
            BucketsFailPanel.Visibility = Visibility.Collapsed;
            txtHostMergeAlert.Visibility = Visibility.Collapsed;
        }

        /// <summary>
        /// Handles the Loaded event of the Window control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs" /> instance containing the event data.</param>
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoggingManager.WriteInfo($"MergeInquirySessionId: {_mergeInquirySessionId} Victim: {_victimPlayerId} Survivor: {_survivorPlayerId} - Starting Universal Merge " +
                $"UniversalPropertyId: {_universalPropertyId}.", $"Universal Merge - Window_Loaded");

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
                        LoggingManager.WriteError(ex.ToString(), "Bucket Display Name - Universal Merge");
                    }
                }
            ));

            this.DataContext = BucketDisplayName;
            tiTierPoint.Header = $"{BucketDisplayName.Tier}";
            countTotal = tabUniverse.Items.Count;
            if (BucketDisplayName.CashbackPointsVisible == Visibility.Collapsed)
                countTotal--;
            TotalCategoriesCount.Text = $" of {countTotal} categories merged.";

            List<MergeTransactionDetail> statusList = new List<MergeTransactionDetail>();
            while (!statusList.Any())
            {
                try
                {
                    statusList = _serviceClient.GetAllActiveTransactions(50, null, UNIVERSAL_MERGE, App.SingleMerge.MergeEnquirySessionId, null, null);
                }
                catch (Exception ex)
                {
                    LoggingManager.WriteInfo(ex.ToString(), $"Universal Merge - Window_Loaded");
                }
            }

            while (!statusList[ZERO].Status.Equals(SUCCESS, StringComparison.InvariantCultureIgnoreCase)
                && !statusList[ZERO].Status.Equals(FAILED, StringComparison.InvariantCultureIgnoreCase))
            {
                statusList = new List<MergeTransactionDetail>();
                try
                {
                    statusList = _serviceClient.GetAllActiveTransactions(50, null, UNIVERSAL_MERGE, App.SingleMerge.MergeEnquirySessionId, null);
                }
                catch (Exception ex)
                {
                    LoggingManager.WriteInfo(ex.ToString(), "Status List - Universal Merge");
                }
            }
            try
            {
                lstMergeTransactionDetail = _serviceClient.GetMergeDetail(App.SingleMerge.MergeEnquirySessionId, null);
            }
            catch (Exception ex)
            {
                LoggingManager.WriteInfo(ex.ToString(), "Merge Transaction Detail - Universal Merge");
            }
            Thread calcthread = new Thread(() =>
            {
                MergePlayer();
                MergePlayerInfo();
                MergePlayerBuckets();
                MergeTierPoints();
                MergePlayerData();
                MergePlayerHosts();
            });

            calcthread.Start();
            CheckForRetry();
        }

        /// <summary>
        /// Handles the OnClick event of the btnOk control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs" /> instance containing the event data.</param>
        private void btnOk_OnClick(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        /// <summary>
        /// Merges the player.
        /// </summary>
        private void MergePlayer()
        {
            LoggingManager.WriteInfo($"MergeInquirySessionId: {_mergeInquirySessionId} Victim: {_victimPlayerId} Survivor: {_survivorPlayerId} - MergeStopCode: " +
                $"START", $"MergePlayer - Universal Merge");

            Dispatcher.Invoke(DispatcherPriority.Normal, (Action)(
                () =>
                {
                    MergeTransactionDetail transactionDetail = null;
                    transactionDetail = lstMergeTransactionDetail.FirstOrDefault(x => x.ReferenceEntity.Equals(MERGE_STOP_CODE, StringComparison.InvariantCultureIgnoreCase));

                    if (transactionDetail != null)
                    {
                        if (transactionDetail.Status.Equals(SUCCESS, StringComparison.InvariantCultureIgnoreCase))
                        {
                            LoggingManager.WriteInfo($"MergeInquirySessionId: {_mergeInquirySessionId} Victim: {_victimPlayerId} Survivor: {2} - MergeStopCode: " +
                                $"SUCCESS", $"MergePlayer - Universal Merge");
                            SetStatus(true, tiPlayer, PlayerSuccessPanel);
                        }
                        else
                        {
                            LoggingManager.WriteInfo($"MergeInquirySessionId: {_mergeInquirySessionId} Victim: {_victimPlayerId} Survivor: {_survivorPlayerId} - " +
                                $"MergeStopCode: Failed", $"MergePlayer - Universal Merge");
                            SetStatus(false, tiPlayer, PlayerFailPanel);
                        }
                    }
                }
            ));
        }

        /// <summary>
        /// Merges the player data.
        /// </summary>
        private void MergePlayerData()
        {
            LoggingManager.WriteInfo($"MergeInquirySessionId: {_mergeInquirySessionId} Victim: {_victimPlayerId} Survivor: {_survivorPlayerId} - MergePlayerData: " +
                $"START", $"MergePlayerData - Universal Merge");

            Dispatcher.Invoke(DispatcherPriority.Normal, (Action)(
                () =>
                {
                    MergeTransactionDetail transactionDetail = null;
                    MergeTransactionDetail rebuildTransactionDetail = null;
                    transactionDetail = lstMergeTransactionDetail.FirstOrDefault(x => x.ReferenceEntity.Equals(MERGE_PLAY, StringComparison.InvariantCultureIgnoreCase));
                    rebuildTransactionDetail = lstMergeTransactionDetail.FirstOrDefault(x => x.ReferenceEntity.Equals(REBUILD_TRIPS, StringComparison.InvariantCultureIgnoreCase));

                    if (transactionDetail != null)
                    {
                        if (transactionDetail.Status.Equals(SUCCESS, StringComparison.InvariantCultureIgnoreCase) && (rebuildTransactionDetail != null && rebuildTransactionDetail.Status.Equals(SUCCESS, StringComparison.InvariantCultureIgnoreCase)))
                        {
                            LoggingManager.WriteInfo($"MergeInquirySessionId: {_mergeInquirySessionId} Victim: {_victimPlayerId} Survivor: {_survivorPlayerId} - " +
                                $"MergePlayerData: SUCCESS ", $"MergePlayerData - Universal Merge");
                            SetStatus(true, tiPlayerData, PlayerDataSuccessPanel);
                        }
                        else
                        {
                            LoggingManager.WriteInfo($"MergeInquirySessionId: {_mergeInquirySessionId} Victim: {_victimPlayerId} Survivor: {_survivorPlayerId} - " +
                                $"MergePlayerData: FAILED", $"MergePlayerData - Universal Merge");
                            SetStatus(false, tiPlayerData, PlayerDataFailPanel);
                        }
                    }
                }
            ));
        }

        /// <summary>
        /// Merges the tier points.
        /// </summary>
        private void MergeTierPoints()
        {
            LoggingManager.WriteInfo($"MergeInquirySessionId: {_mergeInquirySessionId} Victim: {_victimPlayerId} Survivor: {_survivorPlayerId} - MergeTierPoints: " +
                $"START", $"MergeTierPoints - Universal Merge");

            Dispatcher.Invoke(DispatcherPriority.Normal, (Action)(
                () =>
                {
                    MergeTransactionDetail transactionDetail = null;
                    transactionDetail = lstMergeTransactionDetail.FirstOrDefault(x => x.ReferenceEntity.Equals(MERGE_TIER_POINTS, StringComparison.InvariantCultureIgnoreCase));

                    if (transactionDetail != null)
                    {
                        if (transactionDetail.Status.Equals(SUCCESS, StringComparison.InvariantCultureIgnoreCase))
                        {
                            LoggingManager.WriteInfo($"MergeInquirySessionId: {_mergeInquirySessionId} Victim: {_victimPlayerId} Survivor: {_survivorPlayerId} - " +
                                $"MergeTierPoints: SUCCESS", $"MergeTierPoints - Universal Merge");
                            SetStatus(true, tiTierPoint, TPSuccessPanel);
                        }
                        else
                        {
                            LoggingManager.WriteInfo($"MergeInquirySessionId: {_mergeInquirySessionId} Victim: {_victimPlayerId} Survivor: {_survivorPlayerId} - " +
                                $"MergeTierPoints: FAILED", $"MergeTierPoints - Universal Merge");
                            SetStatus(false, tiTierPoint, TPFailPanel);
                        }
                    }
                }
            ));
        }


        /// <summary>
        /// Merges the player information.
        /// </summary>
        private void MergePlayerInfo()
        {
            LoggingManager.WriteInfo($"MergeInquirySessionId: {_mergeInquirySessionId} Victim: {_victimPlayerId} Survivor: {_survivorPlayerId} - MergePlayerInfo: " +
                $"START", $"MergePlayerInfo - Universal Merge");

            Dispatcher.Invoke(DispatcherPriority.Normal, (Action)(
                () =>
                {
                    MergeTransactionDetail transactionDetail = null;
                    transactionDetail = lstMergeTransactionDetail.FirstOrDefault(x => x.ReferenceEntity.Equals(MERGE_PLAYER_INFO, StringComparison.InvariantCultureIgnoreCase));

                    if (transactionDetail != null)
                    {
                        if (transactionDetail.Status.Equals(SUCCESS, StringComparison.InvariantCultureIgnoreCase))
                        {
                            LoggingManager.WriteInfo($"MergeInquirySessionId: {_mergeInquirySessionId} Victim: {_victimPlayerId} Survivor: {_survivorPlayerId} - " +
                                $"MergePlayerInfo: SUCCESS", $"MergePlayerInfo - Universal Merge");
                            SetStatus(true, tiPlayerInfo, PlayerInfoSuccessPanel);
                        }
                        else
                        {
                            LoggingManager.WriteInfo($"MergeInquirySessionId: {_mergeInquirySessionId} Victim: {_victimPlayerId} Survivor: {_survivorPlayerId} - " +
                                $"MergePlayerInfo: FAILED", $"MergePlayerInfo - Universal Merge");
                            SetStatus(false, tiPlayerInfo, PlayerInfoFailPanel);
                        }
                    }
                }
            ));
        }

        /// <summary>
        /// Merges the player hosts.
        /// </summary>
        private void MergePlayerHosts()
        {
            LoggingManager.WriteInfo($"MergeInquirySessionId: {_mergeInquirySessionId} Victim: {_victimPlayerId} Survivor: {_survivorPlayerId} - MergePlayerHosts: " +
                $"START", $"MergePlayerHosts - Universal Merge");

            Dispatcher.Invoke(DispatcherPriority.Normal, (Action)(
                () =>
                {
                    MergeTransactionDetail transactionDetail = null;
                    transactionDetail = lstMergeTransactionDetail.FirstOrDefault(x => x.ReferenceEntity.Equals(MERGE_PLAYER_HOST, StringComparison.InvariantCultureIgnoreCase));

                    if (transactionDetail != null)
                    {
                        if (transactionDetail.Status.Equals(SUCCESS, StringComparison.InvariantCultureIgnoreCase))
                        {
                            LoggingManager.WriteInfo($"MergeInquirySessionId: {_mergeInquirySessionId} Victim: {_victimPlayerId} Survivor: {_survivorPlayerId} - " +
                                $"MergePlayerHosts: SUCCESS", $"MergePlayerHosts - Universal Merge");

                            //Get Number of Hosts for the Survivor. 
                            int numberOfHostsAfterMerge = _serviceClient.GetPlayerHostCount(_survivorPlayerId);

                            if (numberOfHostsAfterMerge > 1)
                            {
                                //Show the alert message.
                                txtHostMergeAlert.Visibility = Visibility.Visible;
                            }

                            SetStatus(true, tiHosts, HostsSuccessPanel);
                        }
                        else
                        {
                            LoggingManager.WriteInfo($"MergeInquirySessionId: {_mergeInquirySessionId} Victim: {_victimPlayerId} Survivor: {_survivorPlayerId} - " +
                                $"MergePlayerHosts: FAILED", $"MergePlayerHosts - Universal Merge");
                            SetStatus(false, tiHosts, HostsFailPanel);
                        }
                    }
                }
            ));
        }

        /// <summary>
        /// Merges the player hosts.
        /// </summary>
        private void MergePlayerBuckets()
        {
            LoggingManager.WriteInfo($"MergeInquirySessionId: {_mergeInquirySessionId} Victim: {_victimPlayerId} Survivor: {_survivorPlayerId} - MergePlayerBuckets" +
                $": START", $"MergePlayerBuckets - Universal Merge");

            Dispatcher.Invoke(DispatcherPriority.Normal, (Action)(
                () =>
                {
                    List<MergeTransactionDetail> transactionDetail = new List<MergeTransactionDetail>();
                    transactionDetail.Add(lstMergeTransactionDetail.FirstOrDefault(x => x.ReferenceEntity.Equals(MERGE_PLAYER_BUCKETS, StringComparison.InvariantCultureIgnoreCase)));
                    transactionDetail.Add(lstMergeTransactionDetail.FirstOrDefault(x => x.ReferenceEntity.Equals(MERGE_REPROCESSAWARDOFFERS, StringComparison.InvariantCultureIgnoreCase)));
                    transactionDetail.Add(lstMergeTransactionDetail.FirstOrDefault(x => x.ReferenceEntity.Equals(MERGE_REPROCESSRUNNINGBALANCES, StringComparison.InvariantCultureIgnoreCase)));


                    if (transactionDetail != null)
                    {
                        if (transactionDetail.Where(x => x.ReferenceEntity.Equals(MERGE_PLAYER_BUCKETS, StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault().Status.Equals(SUCCESS, StringComparison.InvariantCultureIgnoreCase)
                        && transactionDetail.Where(x => x.ReferenceEntity.Equals(MERGE_REPROCESSAWARDOFFERS, StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault().Status.Equals(SUCCESS, StringComparison.InvariantCultureIgnoreCase)
                        && transactionDetail.Where(x => x.ReferenceEntity.Equals(MERGE_REPROCESSRUNNINGBALANCES , StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault().Status.Equals(SUCCESS, StringComparison.InvariantCultureIgnoreCase))
                        {
                            LoggingManager.WriteInfo($"MergeInquirySessionId: {_mergeInquirySessionId} Victim: {_victimPlayerId} Survivor: {_survivorPlayerId} - " +
                                $"MergePlayerBuckets: SUCCESS", $"MergePlayerBuckets - Universal Merge");
                            SetStatus(true, tiBuckets, BucketsSuccessPanel, BucketsDefaultPanel);
                        }
                        else
                        {
                            LoggingManager.WriteInfo($"MergeInquirySessionId: {_mergeInquirySessionId} Victim: {_victimPlayerId} Survivor: {_survivorPlayerId} - " +
                                $"MergePlayerBuckets: FAILED", $"MergePlayerBuckets - Universal Merge");
                            SetStatus(false, tiBuckets, BucketsFailPanel, BucketsDefaultPanel);
                        }
                    }
                }
            ));
        }

        /// <summary>
        /// Sets the status.
        /// </summary>
        /// <param name="result">if set to <c>true</c> [result].</param>
        /// <param name="tabItem">The tab item.</param>
        /// <param name="statusPanel">The status panel.</param>
        /// <param name="defaultPanel">The default panel.</param>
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
                if (tabItem.Name == TI_PROMOTIONS)
                {
                    TxtTitle.Text = MERGE_COMPLETE;
                }

                LoggingManager.WriteInfo($"MergeInquirySessionId: {_mergeInquirySessionId} Victim: {_victimPlayerId} Survivor: {_survivorPlayerId} - Universal Merge" +
                    $" Completed", $"MergePlayerBuckets - Universal Merge");
            }

            LabelCountProgress.Text = countSuccessProgress.ToString();
        }

        /// <summary>
        /// Checks for retry.
        /// </summary>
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
            bool success, resultMergeStopCode = true, resultMergePlayerInfo = true, resultMergePlayerEBBuckets = true,
                resultMergeTierPoints = true, resultMergePlayerHosts = true, resultMergePlay = true, resultMergeStatus = true,
                resultRebuildTrips = true, resultRebuildTrips2 = true;

            btnRetry.Visibility = Visibility.Collapsed;
            var mergeDetail = App.SingleMerge;
            List<MergeTransactionDetail> _failedTransaction = new List<MergeTransactionDetail>();
            _failedTransaction = lstMergeTransactionDetail.Where(x => x.Status.Equals(FAILED, StringComparison.InvariantCultureIgnoreCase)).ToList();


            if (_failedTransaction.Any())
            {
                //Updating the retry count
                MergeTransactionDetail mrgTransactionDetail = new MergeTransactionDetail();

                mrgTransactionDetail = _failedTransaction.FirstOrDefault(x => x.Status.Equals(FAILED, StringComparison.InvariantCultureIgnoreCase));
                mrgTransactionDetail.ManualRetryCount = mrgTransactionDetail.ManualRetryCount + 1;

                _serviceClient.InsertUpdateMergeAction(mrgTransactionDetail, mrgTransactionDetail.PropertyId);

                if (_failedTransaction.FirstOrDefault(x => x.ReferenceEntity == MERGE_STOP_CODE) != null)
                {
                    resultMergeStopCode = _serviceClient.MergeStopCode(_failedTransaction.FirstOrDefault(x => x.ReferenceEntity.Equals(MERGE_STOP_CODE, StringComparison.InvariantCultureIgnoreCase)).MergeActionId,
                            mergeDetail.MergeEnquirySessionId,
                            mergeDetail.SurvivorPlayer.PlayerId,
                            mergeDetail.VictimPlayer.PlayerId,
                            App.UserDefaultPropId,
                            ZERO,
                            _failedTransaction.FirstOrDefault(x => x.ReferenceEntity.Equals(MERGE_STOP_CODE, StringComparison.InvariantCultureIgnoreCase)).MergeDetailID);

                    PlayerSuccessPanel.Visibility = PlayerFailPanel.Visibility = Visibility.Collapsed;

                    if (resultMergeStopCode)
                    {
                        SetStatus(true, tiPlayer, PlayerSuccessPanel);
                    }
                    else
                    {
                        SetStatus(false, tiPlayer, PlayerFailPanel);
                    }
                }
                if (_failedTransaction.FirstOrDefault(x => x.ReferenceEntity.Equals(MERGE_TIER_POINTS, StringComparison.InvariantCultureIgnoreCase)) != null)
                {
                    resultMergeTierPoints = _serviceClient.MergeTierPoints(
                        _failedTransaction.FirstOrDefault(x => x.ReferenceEntity.Equals(MERGE_TIER_POINTS, StringComparison.InvariantCultureIgnoreCase)).MergeActionId,
                            mergeDetail.MergeEnquirySessionId,
                            mergeDetail.SurvivorPlayer.PlayerId,
                            App.UserDefaultPropId,
                            _failedTransaction.FirstOrDefault(x => x.ReferenceEntity.Equals(MERGE_TIER_POINTS, StringComparison.InvariantCultureIgnoreCase)).MergeDetailID);

                    TPSuccessPanel.Visibility = TPFailPanel.Visibility = Visibility.Collapsed;

                    if (resultMergeTierPoints)
                    {
                        SetStatus(true, tiTierPoint, TPSuccessPanel);
                    }
                    else
                    {
                        SetStatus(false, tiTierPoint, TPFailPanel);
                    }
                }
                if (_failedTransaction.FirstOrDefault(x => x.ReferenceEntity.Equals(MERGE_PLAYER_INFO, StringComparison.InvariantCultureIgnoreCase)) != null)
                {
                    resultMergePlayerInfo = _serviceClient.MergePlayerInfo(_failedTransaction.FirstOrDefault(x => x.ReferenceEntity.Equals(MERGE_PLAYER_INFO, StringComparison.InvariantCultureIgnoreCase)).MergeActionId,
                            mergeDetail.MergeEnquirySessionId,
                            mergeDetail.SurvivorPlayer.PlayerId,
                            mergeDetail.VictimPlayer.PlayerId,
                            App.UserDefaultPropId,
                            ZERO,
                            _failedTransaction.FirstOrDefault(x => x.ReferenceEntity.Equals(MERGE_PLAYER_INFO, StringComparison.InvariantCultureIgnoreCase)).MergeDetailID);

                    PlayerInfoSuccessPanel.Visibility = PlayerInfoFailPanel.Visibility = Visibility.Collapsed;

                    if (resultMergePlayerInfo)
                    {
                        SetStatus(true, tiPlayerInfo, PlayerInfoSuccessPanel);
                    }
                    else
                    {
                        SetStatus(false, tiPlayerInfo, PlayerInfoFailPanel);
                    }
                }
                if (_failedTransaction.FirstOrDefault(x => x.ReferenceEntity.Equals(MERGE_STATUS, StringComparison.InvariantCultureIgnoreCase)) != null)
                {
                    MergeTransactionDetail _mrgTransactionDetail = new MergeTransactionDetail();
                    _mrgTransactionDetail.MergeActionId = _failedTransaction.FirstOrDefault(x => x.ReferenceEntity.Equals(MERGE_STATUS, StringComparison.InvariantCultureIgnoreCase)).MergeActionId;
                    resultMergeStatus = _serviceClient.MergeStatus(_mrgTransactionDetail.MergeActionId, mergeDetail.MergeEnquirySessionId, mergeDetail.SurvivorPlayer.PlayerId, mergeDetail.VictimPlayer.PlayerId, Convert.ToInt32(App.UserDefaultPropId), 0, _failedTransaction.FirstOrDefault(x => x.ReferenceEntity.Equals(MERGE_STATUS, StringComparison.InvariantCultureIgnoreCase)).MergeDetailID);

                }
                if (_failedTransaction.FirstOrDefault(x => x.ReferenceEntity.Equals(MERGE_PLAYER_HOST, StringComparison.InvariantCultureIgnoreCase)) != null)
                {
                    resultMergePlayerHosts = _serviceClient.MergePlayerHosts(_failedTransaction.FirstOrDefault(x => x.ReferenceEntity.Equals(MERGE_PLAYER_HOST, StringComparison.InvariantCultureIgnoreCase)).MergeActionId,
                            mergeDetail.MergeEnquirySessionId,
                            mergeDetail.SurvivorPlayer.PlayerId,
                            mergeDetail.VictimPlayer.PlayerId,
                            App.UserDefaultPropId,
                            ZERO,
                            _failedTransaction.FirstOrDefault(x => x.ReferenceEntity.Equals(MERGE_PLAYER_HOST, StringComparison.InvariantCultureIgnoreCase)).MergeDetailID);

                    HostsSuccessPanel.Visibility = HostsFailPanel.Visibility = Visibility.Collapsed;

                    if (resultMergePlayerHosts)
                    {
                        int numberOfHostsAfterMerge = _serviceClient.GetPlayerHostCount(_survivorPlayerId);

                        if (numberOfHostsAfterMerge > 1)
                        {
                            //Show the alert message.
                            txtHostMergeAlert.Visibility = Visibility.Visible;
                        }

                        SetStatus(true, tiHosts, HostsSuccessPanel);
                    }
                    else
                    {
                        SetStatus(false, tiHosts, HostsFailPanel);
                    }
                }
                if (_failedTransaction.FirstOrDefault(x => x.ReferenceEntity.Equals(MERGE_PLAYER_BUCKETS, StringComparison.InvariantCultureIgnoreCase)) != null)
                {
                    resultMergePlayerEBBuckets = _serviceClient.MergePlayerBuckets(_failedTransaction.FirstOrDefault(x => x.ReferenceEntity.Equals(MERGE_PLAYER_BUCKETS, StringComparison.InvariantCultureIgnoreCase)).MergeActionId,
                            mergeDetail.MergeEnquirySessionId,
                            mergeDetail.SurvivorPlayer.PlayerId,
                            mergeDetail.VictimPlayer.PlayerId,
                            App.UserDefaultPropId,
                            ZERO,
                            App.CurrentUserId,
                            _failedTransaction.FirstOrDefault(x => x.ReferenceEntity.Equals(MERGE_PLAYER_BUCKETS, StringComparison.InvariantCultureIgnoreCase)).MergeDetailID);

                    BucketsSuccessPanel.Visibility = BucketsFailPanel.Visibility = Visibility.Collapsed;

                    if (resultMergePlayerEBBuckets)
                    {
                        SetStatus(true, tiBuckets, BucketsSuccessPanel, BucketsDefaultPanel);
                    }
                    else
                    {
                        SetStatus(false, tiBuckets, BucketsFailPanel, BucketsDefaultPanel);
                    }
                }
                if (_failedTransaction.FirstOrDefault(x => x.ReferenceEntity.Equals(MERGE_PLAY, StringComparison.InvariantCultureIgnoreCase)) != null)
                {
                    resultMergePlay = _serviceClient.MergePlay(_failedTransaction.FirstOrDefault(x => x.ReferenceEntity.Equals(MERGE_PLAY, StringComparison.InvariantCultureIgnoreCase)).MergeActionId,
                            mergeDetail.MergeEnquirySessionId,
                            mergeDetail.SurvivorPlayer.PlayerId,
                            mergeDetail.VictimPlayer.PlayerId,
                            App.UserDefaultPropId,
                            ZERO,
                            _failedTransaction.FirstOrDefault(x => x.ReferenceEntity.Equals(MERGE_PLAY, StringComparison.InvariantCultureIgnoreCase)).MergeDetailID);

                    resultRebuildTrips = _serviceClient.RebuildTrips(_failedTransaction.FirstOrDefault(x => x.ReferenceEntity.Equals(MERGE_PLAY, StringComparison.InvariantCultureIgnoreCase)).MergeActionId, 0, mergeDetail.SurvivorPlayer.PlayerId, "Unimerge");

                    PlayerDataSuccessPanel.Visibility = PlayerDataFailPanel.Visibility = Visibility.Collapsed;

                    if (resultMergePlay && resultRebuildTrips)
                    {
                        SetStatus(true, tiPlayerData, PlayerDataSuccessPanel);
                    }
                    else
                    {
                        SetStatus(false, tiPlayerData, PlayerDataFailPanel);
                    }
                }
                if (_failedTransaction.FirstOrDefault(x => x.ReferenceEntity.Equals(REBUILD_TRIPS, StringComparison.InvariantCultureIgnoreCase)) != null)
                {
                    resultRebuildTrips2 = _serviceClient.RebuildTrips(_failedTransaction.FirstOrDefault(x => x.ReferenceEntity.Equals(REBUILD_TRIPS, StringComparison.InvariantCultureIgnoreCase)).MergeActionId, _failedTransaction.FirstOrDefault(x => x.ReferenceEntity.Equals(REBUILD_TRIPS, StringComparison.InvariantCultureIgnoreCase)).MergeDetailID, mergeDetail.SurvivorPlayer.PlayerId, "Unimerge");

                    PlayerDataSuccessPanel.Visibility = PlayerDataFailPanel.Visibility = Visibility.Collapsed;

                    if (resultRebuildTrips2)
                    {
                        SetStatus(true, tiPlayerData, PlayerDataSuccessPanel);
                    }
                    else
                    {
                        SetStatus(false, tiPlayerData, PlayerDataFailPanel);
                    }
                }

                success = resultMergeStopCode && resultMergePlayerInfo && resultMergePlayerEBBuckets && resultMergeTierPoints && resultMergePlayerHosts &&
                          resultMergeStatus && resultRebuildTrips && resultMergePlay;

                mrgTransactionDetail.Status = (success) ? SUCCESS : FAILED;
                _serviceClient.InsertUpdateMergeAction(mrgTransactionDetail, mrgTransactionDetail.PropertyId);
                _serviceClient.InsertMergeSessionValues((success) ? SUCCESS : FAILED,
                                                                mergeDetail.VictimPlayer.PlayerId,
                                                                mergeDetail.SurvivorPlayer.PlayerId,
                                                                App.CurrentUserId,
                                                                mrgTransactionDetail.PropertyId,
                                                                DateTimeOffset.Now,
                                                                mrgTransactionDetail.MassMergeId,
                                                                (int)CoreCommonEnums.ApplicationType.UniMerge,
                                                                mrgTransactionDetail.MergeEnquirySessionId);
                CheckForRetry();
            }
            else
            {
                btnOk.IsEnabled = true;
                btnOk.Visibility = Visibility.Visible;
            }
        }
        #endregion
    }
}

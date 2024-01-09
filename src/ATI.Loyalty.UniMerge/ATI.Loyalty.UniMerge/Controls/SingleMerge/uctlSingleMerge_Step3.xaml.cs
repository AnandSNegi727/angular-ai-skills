using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using UniMerge.Common;
using ATI.Loyalty.UniMergeService.Shared.Interfaces;
using System.ServiceModel;
using ATI.Loyalty.UniMergeService.Shared.Entities;
using System.Data;
using System.Windows.Media.Imaging;
using ATI.Loyalty.Common.Shared;

namespace UniMerge.Controls.SingleMerge
{
    /// <summary>
    /// Interaction logic for uctlSingleMerge_Step3.xaml
    /// </summary>
    public partial class uctlSingleMerge_Step3 : UserControl
    {
        #region Private Constants
        private const string RETRY_MESSAGE = "Retrying Property Merge Inquiry";
        private const string PENDING = "Pending";
        private const string PROPERTY_ID = "PropertyId";
        private const string PROPERTY_NAME = "PropertyName";
        private const string LAST_PLAYED_DATE = "LastPlayedDate";
        private const string PROPERTY_IMAGE = "PropertyImage";
        private const string PROPERTY_MERGE_RUNNING = "• Property Merge: Running...";
        private const string PROPERTY_MERGE = "M";
        private const string SUCCESS = "Success";
        private const string PROPERTY_MERGE_SUCCESS = "• Property Merge: Success";
        private const string FAILED = "Failed";
        private const string PROPERTY_MERGE_FAILED = "Property Merge: Failed";
        private const string IN_PROGRESS = "In Progress";
        #endregion

        #region Private Variables
        private static DispatcherTimer _mergeInquiryTimerStep3 = new DispatcherTimer();
        private IUniMergeWebService _serviceClient = null;
        private List<MergeTransactionDetail> _failedMergeTransaction;
        private ImageUtility _imageUtility = null;
        #endregion

        #region Constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="uctlSingleMerge_Step3"/> class.
        /// </summary>
        public uctlSingleMerge_Step3()
        {
            InitializeComponent();
            ChannelFactory<IUniMergeWebService> factory = new ChannelFactory<IUniMergeWebService>(Common.Constants.IUniMergeService);
            _serviceClient = factory.CreateChannel();
            _imageUtility = new ImageUtility(_serviceClient);
            Loaded += uctlSingleMerge_Step3_Loaded;
        }
        #endregion

        #region Private Methods
        /// <summary>
        /// Handles the Loaded event of the uctlSingleMerge_Step3 control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void uctlSingleMerge_Step3_Loaded(object sender, RoutedEventArgs e)
        {
            App.SingleMerge.CurrentStep = 3;
            DataContext = App.SingleMerge;
            var mergeDetail = this.DataContext as UniMerge.Entities.SingleMergeDetail;
            mergeDetail.ProgressBar.PlayerNotFoundMsg = string.Empty;

            if (!App.ConfigValues.UniversalMergeOnly)
            {
                mergeDetail.CurrentStep = 3;
                BindPropertiesForPropertyMerge();

                lblSurvivorMessage.Visibility = Visibility.Hidden;
                lblVictimMessage.Visibility = Visibility.Hidden;
                LbVictimLastPlayedInfo.Visibility = Visibility.Visible;
                LbSurvivorLastPlayedInfo.Visibility = Visibility.Visible;
            }
            else
            {
                MergeUtlity.Redirect(this, Constants.UcSingleMergeStep4);
            }
        }

        /// <summary>
        /// Handles the OnClick event of the BtnAction control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs" /> instance containing the event data.</param>
        private void BtnAction_OnClick(object sender, RoutedEventArgs e)
        {
            //If Action is "Merge" or "Universe Merge" move to Next Step
            if (BtnAction.Content.ToString().Equals(Constants.BtnTextMerge, StringComparison.InvariantCultureIgnoreCase)
                || BtnAction.Content.ToString().Equals(Constants.BtnTextUniverseMerge, StringComparison.InvariantCultureIgnoreCase))
            {
                MergeUtlity.Redirect(this, Constants.UcSingleMergeStep4);
            }
            //Else if Action is Retry
            else if (BtnAction.Content.ToString().Equals(Constants.BtnTextRetry, StringComparison.InvariantCultureIgnoreCase))
            {
                if (!App.ConfigValues.UniversalMergeOnly)
                {
                    LoggingManager.WriteInfo(RETRY_MESSAGE);

                    foreach (MergeTransactionDetail mrgTransactionDetail in _failedMergeTransaction)
                    {
                        mrgTransactionDetail.Status = PENDING;
                        mrgTransactionDetail.ManualRetryCount = mrgTransactionDetail.ManualRetryCount + 1;
                        _serviceClient.InsertUpdateMergeAction(mrgTransactionDetail, mrgTransactionDetail.PropertyId);
                    }

                    BtnAction.IsEnabled = false;
                    BtnAction.Visibility = Visibility.Collapsed;
                    DoPropertyMergeStatusCheckStep3();
                }
            }
        }

        /// <summary>
        /// Handles the Click event of the BtnCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs" /> instance containing the event data.</param>
        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            StopPropertyMergeTimerStep3();
            MergeUtlity.Redirect(this, Constants.UcHome);
        }

        /// <summary>
        /// Handles the OnClick event of the BtnBack control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs" /> instance containing the event data.</param>
        private void BtnBack_OnClick(object sender, RoutedEventArgs e)
        {
            StopPropertyMergeTimerStep3();
            App.IsBack = true;
            MergeUtlity.Redirect(this, Constants.UcSingleMergeStep2);
        }

        /// <summary>
        /// Binds the properties for property merge.
        /// </summary>
        private void BindPropertiesForPropertyMerge()
        {
            var mergeDetail = DataContext as UniMerge.Entities.SingleMergeDetail;
            List<UniMerge.Entities.PropertyInfo> lstProperties = new List<UniMerge.Entities.PropertyInfo>();
            DataSet ds = _serviceClient.GetPropertyToMerge(mergeDetail.VictimPlayer.PlayerId, mergeDetail.SurvivorPlayer.PlayerId);
            if (ds != null && ds.Tables.Count > 0)
            {
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    UniMerge.Entities.PropertyInfo pp = new UniMerge.Entities.PropertyInfo();
                    pp.PropertyId = Convert.ToInt64(row[PROPERTY_ID]);
                    pp.PropertyName = Convert.ToString(row[PROPERTY_NAME]);
                    pp.LastPlayedDate = row[LAST_PLAYED_DATE] != DBNull.Value ? Convert.ToDateTime(row[LAST_PLAYED_DATE]) : DateTime.MinValue;
                    pp.PropertyStatus = $"last played {String.Format("{0:M/d/yy}", pp.LastPlayedDate)}";
                    pp.PropertyImage = (row[PROPERTY_IMAGE] != DBNull.Value ? this._imageUtility.GetBitmapImage((byte[])row[PROPERTY_IMAGE]) :
                                           new BitmapImage(new Uri("pack://application:,,,/Images/propertyicon-default.png")));
                    lstProperties.Add(pp);
                }
            }

            if (!lstProperties.Any())
            {
                MergeUtlity.Redirect(this, Constants.UcSingleMergeStep4);
            }

            mergeDetail.SurvivorPlayer.PlayerProperties = mergeDetail.VictimPlayer.PlayerProperties = lstProperties.GroupBy(x => x.PropertyId).Select(grp => grp.First()).ToList();

            mergeDetail.VictimPlayer.PlayerProperties.ForEach(x => x.PropertyStatus = PROPERTY_MERGE_RUNNING);
            mergeDetail.VictimPlayer.PlayerProperties.ForEach(x => x.PropertyStatusType = UniMerge.Entities.StatusType.InProgress);
            mergeDetail.SurvivorPlayer.PlayerProperties.ForEach(x => x.PropertyStatus = PROPERTY_MERGE_RUNNING);
            mergeDetail.SurvivorPlayer.PlayerProperties.ForEach(x => x.PropertyStatusType = UniMerge.Entities.StatusType.InProgress);

            DoPropertyMergeStatusCheckStep3();
        }

        /// <summary>
        /// Does the merge inquiry property status check step3.
        /// </summary>
        private void DoPropertyMergeStatusCheckStep3()
        {
            _mergeInquiryTimerStep3 = new DispatcherTimer();
            _mergeInquiryTimerStep3.Tick += MergeInquiryPropertyStatusCheckStep3;
            _mergeInquiryTimerStep3.Interval = new TimeSpan(0, 0, 5);
            _mergeInquiryTimerStep3.Start();
        }

        /// <summary>
        /// Stops the merge inquiry timer step3.
        /// </summary>
        private void StopPropertyMergeTimerStep3()
        {
            if (_mergeInquiryTimerStep3 == null)
                return;

            _mergeInquiryTimerStep3.Stop();
            _mergeInquiryTimerStep3.Tick -= MergeInquiryPropertyStatusCheckStep3;
            _mergeInquiryTimerStep3 = null;
        }

        /// <summary>
        /// Merges the inquiry property status check step3.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        private void MergeInquiryPropertyStatusCheckStep3(object sender, EventArgs e)
        {
            using (new MergeUtlity.OverrideMergeCursor(Cursors.Wait))
            {
                var mergeDetail = DataContext as UniMerge.Entities.SingleMergeDetail;

                if (mergeDetail != null && mergeDetail.SurvivorPlayer.PlayerProperties.Any())
                {
                    List<MergeTransactionDetail> statusList = _serviceClient.GetAllActiveTransactions(50, null, null, mergeDetail.MergeEnquirySessionId,null, null);
                    statusList = statusList.Where(x => x.Action.Equals(PROPERTY_MERGE, StringComparison.InvariantCultureIgnoreCase)).ToList();

                    if (statusList.Any())
                    {
                        foreach (var propertyMergeStatus in statusList)
                        {
                            foreach (var property in mergeDetail.SurvivorPlayer.PlayerProperties)
                            {
                                if (property.PropertyId == propertyMergeStatus.PropertyId)
                                {
                                    if (propertyMergeStatus.Status.Equals(SUCCESS, StringComparison.InvariantCultureIgnoreCase))
                                    {
                                        property.PropertyStatus = PROPERTY_MERGE_SUCCESS;
                                        property.PropertyStatusType = UniMerge.Entities.StatusType.Success;
                                    }
                                    if (propertyMergeStatus.Status.Equals(FAILED, StringComparison.InvariantCultureIgnoreCase))
                                    {
                                        if (string.IsNullOrEmpty(propertyMergeStatus.LongStatus))
                                        {
                                            propertyMergeStatus.LongStatus = PROPERTY_MERGE_FAILED;
                                        }
                                        property.PropertyStatus = $"• {propertyMergeStatus.LongStatus}";
                                        property.PropertyStatusType = UniMerge.Entities.StatusType.Error;
                                    }
                                    if (propertyMergeStatus.Status.Equals(IN_PROGRESS, StringComparison.InvariantCultureIgnoreCase))
                                    {
                                        property.PropertyStatus = PROPERTY_MERGE_RUNNING;
                                        property.PropertyStatusType = UniMerge.Entities.StatusType.InProgress;
                                    }
                                }
                            }

                            foreach (var property in mergeDetail.VictimPlayer.PlayerProperties)
                            {
                                if (property.PropertyId == propertyMergeStatus.PropertyId)
                                {
                                    if (propertyMergeStatus.Status.Equals(SUCCESS, StringComparison.InvariantCultureIgnoreCase))
                                    {
                                        property.PropertyStatus = PROPERTY_MERGE_SUCCESS;
                                        property.PropertyStatusType = UniMerge.Entities.StatusType.Success;
                                    }
                                    if (propertyMergeStatus.Status.Equals(FAILED, StringComparison.InvariantCultureIgnoreCase))
                                    {
                                        if (string.IsNullOrEmpty(propertyMergeStatus.LongStatus))
                                        {
                                            propertyMergeStatus.LongStatus = PROPERTY_MERGE_FAILED;
                                        }

                                        property.PropertyStatus = $"• {propertyMergeStatus.LongStatus}";
                                        property.PropertyStatusType = UniMerge.Entities.StatusType.Error;
                                    }
                                    if (propertyMergeStatus.Status.Equals(IN_PROGRESS, StringComparison.InvariantCultureIgnoreCase))
                                    {
                                        property.PropertyStatus = PROPERTY_MERGE_RUNNING;
                                        property.PropertyStatusType = UniMerge.Entities.StatusType.InProgress;
                                    }
                                }
                            }
                        }

                        if (!statusList.Any(x => x.Status.Equals(IN_PROGRESS, StringComparison.InvariantCultureIgnoreCase)))
                        {
                            LoggingManager.WriteInfo($"MergeInquirySessionId: {mergeDetail.MergeEnquirySessionId} Victim: {mergeDetail.VictimPlayer.PlayerId} Survivor: {mergeDetail.SurvivorPlayer.PlayerId} - Finished Property Merge Inquiry");

                            if (statusList.All(x => x.Status.Equals(SUCCESS, StringComparison.InvariantCultureIgnoreCase)))
                            {
                                LoggingManager.WriteInfo($"MergeInquirySessionId: {mergeDetail.MergeEnquirySessionId} Victim: {mergeDetail.VictimPlayer.PlayerId} Survivor: {mergeDetail.SurvivorPlayer.PlayerId} - All Merge Succeed");

                                StopPropertyMergeTimerStep3();
                                MergeUtlity.Redirect(this, Constants.UcSingleMergeStep4);
                            }
                            else if (statusList.Any(x => x.Status.Equals(FAILED, StringComparison.InvariantCultureIgnoreCase)))
                            {
                                LoggingManager.WriteInfo("MergeInquirySessionId: {mergeDetail.MergeEnquirySessionId} Victim: {mergeDetail.VictimPlayer.PlayerId} Survivor: {mergeDetail.SurvivorPlayer.PlayerId} - Property Merge Failed");

                                _failedMergeTransaction = statusList.Where(x => x.Status.Equals(FAILED, StringComparison.InvariantCultureIgnoreCase)).ToList();

                                MergeTransactionDetail _transactionDetail = null;
                                _transactionDetail = _failedMergeTransaction.FirstOrDefault(x => x.ManualRetryCount >= App.ConfigValues.MaximumManualRetryCount);

                                if (_transactionDetail != null)
                                {
                                    BtnCancel.Visibility = Visibility.Visible;
                                }
                                else
                                {
                                    StopPropertyMergeTimerStep3();
                                    BtnAction.Content = Constants.BtnTextRetry;
                                    BtnAction.Visibility = Visibility.Visible;
                                    BtnAction.IsEnabled = true;
                                }
                            }
                        }
                    }
                }
            }
        }
        #endregion
    }
}
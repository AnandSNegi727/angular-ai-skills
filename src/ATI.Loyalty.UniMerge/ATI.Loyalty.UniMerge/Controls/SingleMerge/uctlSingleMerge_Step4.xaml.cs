using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using UniMerge.Common;
using UniMerge.DAL;
using ATI.Loyalty.UniMergeService.Shared.Entities;
using ATI.Loyalty.UniMergeService.Shared.Interfaces;
using System.ServiceModel;
using ATI.Loyalty.Common.Shared;

namespace UniMerge.Controls.SingleMerge
{
    /// <summary>
    /// Interaction logic for uctlSingleMerge_Step4.xaml
    /// </summary>
    public partial class uctlSingleMerge_Step4 : UserControl
    {
        #region Private Constants
        private const string SUCCESS = "Success";
        private const string COMMA = ",";
        private const string PROPERY_MERGE = "M";
        private const string PROCESSED = "P";
        private const string ERROR = "E";
        private const string WAITING = "O";
        private const string MERGE_SUCCESS = "• Merge: Success";
        private const string MERGE_FAILED = "• Merge: Failed";
        private const string MERGE_RUNNING = "• Merge: Running...";
        #endregion

        #region Private Variables
        private static DispatcherTimer _mergeInquiryTimerPropertyStep4 = new DispatcherTimer();
        private IUniMergeWebService _serviceClient = null;
        #endregion

        #region Constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="uctlSingleMerge_Step4"/> class.
        /// </summary>
        public uctlSingleMerge_Step4()
        {
            InitializeComponent();
            ChannelFactory<IUniMergeWebService> factory = new ChannelFactory<IUniMergeWebService>(Common.Constants.IUniMergeService);
            _serviceClient = factory.CreateChannel();
        }
        #endregion

        #region Private Methods
        /// <summary>
        /// Handles the OnLoaded event of the UctlSingleMerge_Step4 control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void UctlSingleMerge_Step4_OnLoaded(object sender, RoutedEventArgs e)
        {
            App.SingleMerge.CurrentStep = 4;
            this.DataContext = App.SingleMerge;
            lblSurvivorMessage.Visibility = Visibility.Visible;
            lblVictimMessage.Visibility = Visibility.Visible;
            lblVictimMessage.Content = lblSurvivorMessage.Content = Constants.UniversalMergeRunning;
            LbVictimLastPlayedInfo.Visibility = Visibility.Hidden;
            LbSurvivorLastPlayedInfo.Visibility = Visibility.Hidden;
            PerformUniversalMerge();
            lblVictimMessage.Content = lblSurvivorMessage.Content = Constants.MsgUniversalMergeOnly;          
        }

        /// <summary>
        /// Handles the OnClick event of the BtnAction control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void BtnAction_OnClick(object sender, RoutedEventArgs e)
        {

        }

        /// <summary>
        /// Handles the Click event of the BtnCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            MergeUtlity.Redirect(this, Constants.UcHome);
        }

        /// <summary>
        /// Does the merge inquiry property status check step4.
        /// </summary>
        private void DoMergeInquiryPropertyStatusCheckStep4()
        {
            _mergeInquiryTimerPropertyStep4 = new DispatcherTimer();
            _mergeInquiryTimerPropertyStep4.Tick += new EventHandler(MergeInquiryPropertyStatusCheckStep4);
            _mergeInquiryTimerPropertyStep4.Interval = new TimeSpan(0, 0, 5);
            _mergeInquiryTimerPropertyStep4.Start();
        }

        /// <summary>
        /// Merges the inquiry property status check step4.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void MergeInquiryPropertyStatusCheckStep4(object sender, EventArgs e)
        {
            using (new MergeUtlity.OverrideMergeCursor(Cursors.Wait))
            {
                var mergeDetail = DataContext as UniMerge.Entities.SingleMergeDetail;
                string propertyids = string.Empty;
                if (mergeDetail != null)
                {
                    propertyids = mergeDetail.PropertyListForMerge.Aggregate(propertyids, (current, item) => current + Convert.ToString(item.PropertyId) + COMMA);

                    SingleMergeDAL singleMergeDAL = new SingleMergeDAL();
                    List<InquiryStatus> statusList = singleMergeDAL.GetInquiryStatus(propertyids, mergeDetail.MergeEnquirySessionId, PROPERY_MERGE);
                    if (statusList.Count > mergeDetail.PropertyListForMerge.Count)
                    {
                        statusList = statusList.GetRange(0, mergeDetail.PropertyListForMerge.Count);
                    }

                    LoggingManager.WriteInfo($"MergeInquirySessionId: {mergeDetail.MergeEnquirySessionId} Victim: {mergeDetail.VictimPlayer.PlayerId} Survivor: {mergeDetail.SurvivorPlayer.PlayerId} - Verify Property Merge Stutus");

                    foreach (var status in statusList)
                    {
                        foreach (var property in mergeDetail.SurvivorPlayer.PlayerProperties)
                        {
                            if (property.PropertyId == status.PropertyID)
                            {
                                if (status.Status.Equals(PROCESSED, StringComparison.InvariantCultureIgnoreCase))
                                {
                                    property.PropertyStatus = MERGE_SUCCESS;
                                    property.PropertyStatusType = UniMerge.Entities.StatusType.Success;
                                }
                                if (status.Status.Equals(ERROR, StringComparison.InvariantCultureIgnoreCase))
                                {
                                    if (string.IsNullOrEmpty(status.LongStatus))
                                    {
                                        status.LongStatus = MERGE_FAILED;
                                    }
                                    property.PropertyStatus = $"• {status.LongStatus}";
                                    property.PropertyStatusType = UniMerge.Entities.StatusType.Error;
                                }
                                if (status.Status.Equals(WAITING, StringComparison.InvariantCultureIgnoreCase))
                                {
                                    property.PropertyStatus = MERGE_RUNNING;
                                    property.PropertyStatusType = UniMerge.Entities.StatusType.InProgress;
                                }
                            }
                        }

                        foreach (var property in mergeDetail.VictimPlayer.PlayerProperties)
                        {
                            if (property.PropertyId == status.PropertyID)
                            {
                                if (status.Status.Equals(PROCESSED, StringComparison.InvariantCultureIgnoreCase))
                                {
                                    property.PropertyStatus = MERGE_SUCCESS;
                                    property.PropertyStatusType = UniMerge.Entities.StatusType.Success;
                                }
                                if (status.Status.Equals(ERROR, StringComparison.InvariantCultureIgnoreCase))
                                {
                                    if (string.IsNullOrEmpty(status.LongStatus))
                                    {
                                        status.LongStatus = MERGE_FAILED;
                                    }
                                    property.PropertyStatus = $"• {status.LongStatus}";
                                    property.PropertyStatusType = UniMerge.Entities.StatusType.Error;
                                }
                                if (status.Status.Equals(WAITING, StringComparison.InvariantCultureIgnoreCase))
                                {
                                    property.PropertyStatus = MERGE_RUNNING;
                                    property.PropertyStatusType = UniMerge.Entities.StatusType.InProgress;
                                }
                            }
                        }
                    }

                    if (!statusList.Any(x => x.Status.Equals(WAITING, StringComparison.InvariantCultureIgnoreCase)))
                    {
                        StopMergeInquiryTimerPropertyStep4();

                        LoggingManager.WriteInfo($"MergeInquirySessionId: {mergeDetail.MergeEnquirySessionId} Victim: {mergeDetail.VictimPlayer.PlayerId} Survivor: {mergeDetail.SurvivorPlayer.PlayerId} - Finished Property Merge Action");

                        if (statusList.All(x => x.Status.Equals(PROCESSED, StringComparison.InvariantCultureIgnoreCase)))
                        {
                            LoggingManager.WriteInfo($"MergeInquirySessionId: {mergeDetail.MergeEnquirySessionId} Victim: {mergeDetail.VictimPlayer.PlayerId} Survivor: {mergeDetail.SurvivorPlayer.PlayerId} - Property Merge Action: Success");

                            mergeDetail.CurrentStep = 4;
                            BtnAction.Content = Constants.BtnTextUniverseMerge;
                        }
                        else if (statusList.Any(x => x.Status.Equals(ERROR, StringComparison.InvariantCultureIgnoreCase)))
                        {
                            LoggingManager.WriteInfo($"MergeInquirySessionId: {mergeDetail.MergeEnquirySessionId} Victim: {mergeDetail.VictimPlayer.PlayerId} Survivor: {mergeDetail.SurvivorPlayer.PlayerId} - Property Merge Action: FAILED");

                            BtnAction.Content = Constants.BtnTextRetryPropertyMerge;
                        }

                        BtnAction.IsEnabled = true;
                        BtnAction.Visibility = Visibility.Visible;
                    }
                }
            }
        }

        /// <summary>
        /// Stops the merge inquiry timer property step4.
        /// </summary>
        private void StopMergeInquiryTimerPropertyStep4()
        {
            if (_mergeInquiryTimerPropertyStep4 != null)
            {
                _mergeInquiryTimerPropertyStep4.Stop();
                _mergeInquiryTimerPropertyStep4.Tick -= new EventHandler(MergeInquiryPropertyStatusCheckStep4);
                _mergeInquiryTimerPropertyStep4 = null;
            }
        }

        /// <summary>
        /// Performs the universal merge.
        /// </summary>
        private void PerformUniversalMerge()
        {
            var mergeDetail = this.DataContext as UniMerge.Entities.SingleMergeDetail;
            LoggingManager.WriteInfo($"MergeInquirySessionId: {mergeDetail.MergeEnquirySessionId} Victim: {mergeDetail.VictimPlayer.PlayerId} Survivor: {mergeDetail.SurvivorPlayer.PlayerId} - Loading Universe Merge Control");

            var progress = new uctlUniverseMerge(mergeDetail.MergeEnquirySessionId, mergeDetail.SurvivorPlayer.PlayerId, mergeDetail.VictimPlayer.PlayerId, _serviceClient.GetUniversalPropertyId(), 0);
            Application app = Application.Current;
            progress.Owner = app.MainWindow;
            progress.ShowDialog();

            BtnAction.Content = Constants.BtnTextSendReport;
            BtnAction.Visibility = Visibility.Collapsed;

            BtnCancel.Content = Constants.BtnTextDone;
        }
        #endregion
    }
}


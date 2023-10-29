using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using UniMerge.Common;
using ATI.Loyalty.UniMergeService.Shared.Entities;
using ATI.Loyalty.UniMergeService.Shared.Interfaces;
using System.ServiceModel;
using System.Windows.Threading;
using UniMerge.Business;
using System.Windows.Media.Imaging;
using ATI.Loyalty.Common.Shared;

namespace UniMerge.Controls.SingleMerge
{
    /// <summary>
    /// Interaction logic for uctlSingleMerge_Step2.xaml
    /// </summary>
    public partial class uctlSingleMerge_Step2 : UserControl
    {
        #region Private Constants
        private const string FOREIGN_ENROLLMENT_RUNNING = "• Foreign Enrollment: Running...";
        private const string SUCCESS = "Success";
        private const string FAILED = "Failed";
        private const string IN_PROGRESS = "In Progress";
        private const string PENDING = "Pending";
        private const string ADD_PLAYER_ENROLLMENT = "A";
        private const string FOREIGN_ENROLLMENT_SUCCESS = "• Foreign Enrollment: Success";
        private const string FOREIGN_ENROLLMENT_FAILED = "Foreign Enrollment: Failed";
        private const string FOREIGN_ENROLLMENT_PENDING = "• Foreign Enrollment: Pending...";
        #endregion

        #region Variable Declaration
        private ImageUtility _imageUtility = null;
        private IUniMergeWebService _serviceClient = null;
        private static DispatcherTimer _mergeInquiryTimerStep2 = new DispatcherTimer();
        private ValidationHelper _helper;
        private List<MergeTransactionDetail> _failedMergeTransactions;
        #endregion

        #region Constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="uctlSingleMerge_Step2"/> class.
        /// </summary>
        public uctlSingleMerge_Step2()
        {
            InitializeComponent();
            ChannelFactory<IUniMergeWebService> factory = new ChannelFactory<IUniMergeWebService>(Common.Constants.IUniMergeService);
            _serviceClient = factory.CreateChannel();
            _imageUtility = new ImageUtility(_serviceClient);
            _helper = new ValidationHelper();
            this.Loaded += uctlSingleMerge_Step2_Loaded;
        }
        #endregion

        #region Private Methods
        /// <summary>
        /// Handles the Loaded event of the uctlSingleMerge_Step2 control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void uctlSingleMerge_Step2_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                App.IsBack = false;
                App.SingleMerge.CurrentStep = 2;
                this.DataContext = App.SingleMerge;
                BtnAction.Visibility = Visibility.Hidden;
                BindPorpertiesForForeignEnroll();
            }
            catch (Exception ex)
            {
                _serviceClient.ErrorLog("uctlSingleMerge_Step2_Loaded", "UniMerge.uctlSingleMerge_Step2", ex.ToString());
            }
        }

        /// <summary>
        /// Binds the porperties for foreign enroll.
        /// </summary>
        private void BindPorpertiesForForeignEnroll()
        {
            var mergeDetail = DataContext as UniMerge.Entities.SingleMergeDetail;

            List<UniMerge.Entities.PropertyInfo> lstProperties = new List<UniMerge.Entities.PropertyInfo>();
            lstProperties = UniMerge.Entities.PropertyInfo.CastPropertyInfoListToClientInstance(_serviceClient.GetPropertyListForForeignEnrollment(mergeDetail.MergeEnquirySessionId));

            if (lstProperties.Any())
            {
                lstProperties.ForEach(x =>
                        x.PropertyImage = x.PropertyImageBytes != null ?
                                            this._imageUtility.GetBitmapImage(x.PropertyImageBytes) :
                                            new BitmapImage(new Uri("pack://application:,,,/Images/propertyicon-default.png"))
                    );

                mergeDetail.SurvivorPlayer.PlayerProperties = lstProperties.Distinct().OrderBy(x => x.PropertyId).ToList();

                mergeDetail.SurvivorPlayer.PlayerProperties.ForEach(x => x.PropertyStatus = FOREIGN_ENROLLMENT_RUNNING);
                mergeDetail.SurvivorPlayer.PlayerProperties.ForEach(x => x.PropertyStatusType = UniMerge.Entities.StatusType.InProgress);

                DoForeignEnrollmentStatusCheckStep2();
            }
            else
            {
                MergeUtlity.Redirect(this, Constants.UcSingleMergeStep3);
            }
        }

        /// <summary>
        /// Does the merge inquiry property status check step3.
        /// </summary>
        private void DoForeignEnrollmentStatusCheckStep2()
        {
            _mergeInquiryTimerStep2 = new DispatcherTimer();
            _mergeInquiryTimerStep2.Tick += MergeInquiryStatusCheckStep;
            _mergeInquiryTimerStep2.Interval = new TimeSpan(0, 0, 5);
            _mergeInquiryTimerStep2.Start();
        }

        /// <summary>
        /// Stops the merge inquiry timer step3.
        /// </summary>
        private void StopForeignEnrollmentStatusCheckStep2()
        {
            if (_mergeInquiryTimerStep2 == null)
                return;

            _mergeInquiryTimerStep2.Stop();
            _mergeInquiryTimerStep2.Tick -= MergeInquiryStatusCheckStep;
            _mergeInquiryTimerStep2 = null;
        }

        /// <summary>
        /// Handles the Click event of the BtnCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            App.SingleMerge = new UniMerge.Entities.SingleMergeDetail();
            StopForeignEnrollmentStatusCheckStep2();
            MergeUtlity.Redirect(this, Constants.UcSingleMergeStep1);
        }

        /// <summary>
        /// Handles the OnClick event of the BtnBack control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void BtnBack_OnClick(object sender, RoutedEventArgs e)
        {
            App.IsBack = true;
            MergeUtlity.Redirect(this, Constants.UcSingleMergeStep1);
        }

        /// <summary>
        /// Merges the inquiry status check step.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void MergeInquiryStatusCheckStep(object sender, EventArgs e)
        {
            using (new MergeUtlity.OverrideMergeCursor(Cursors.Wait))
            {
                var mergeDetail = DataContext as UniMerge.Entities.SingleMergeDetail;
                mergeDetail.CurrentStep = 2;

                if (mergeDetail != null && mergeDetail.SurvivorPlayer.PlayerProperties.Any())
                {
                    List<MergeTransactionDetail> statusList = _serviceClient.GetAllActiveTransactions(50, null, null, mergeDetail.MergeEnquirySessionId,null, null);
                    statusList = statusList.Where(x => x.Action.Equals(ADD_PLAYER_ENROLLMENT, StringComparison.InvariantCultureIgnoreCase)).ToList();

                    if (statusList.Any())
                    {
                        foreach (var status in statusList)
                        {
                            foreach (var property in mergeDetail.SurvivorPlayer.PlayerProperties)
                            {
                                if (property.PropertyId == status.PropertyId)
                                {
                                    if (status.Status == SUCCESS)
                                    {
                                        property.PropertyStatus = FOREIGN_ENROLLMENT_SUCCESS;
                                        property.PropertyStatusType = UniMerge.Entities.StatusType.Success;
                                    }
                                    if (status.Status == FAILED)
                                    {
                                        if (string.IsNullOrEmpty(status.ReasonComment))
                                        {
                                            status.ReasonComment = FOREIGN_ENROLLMENT_FAILED;
                                        }
                                        property.PropertyStatus = $"• {status.ReasonComment}";
                                        property.PropertyStatusType = UniMerge.Entities.StatusType.Error;
                                    }
                                    if (status.Status == IN_PROGRESS)
                                    {
                                        property.PropertyStatus = FOREIGN_ENROLLMENT_RUNNING;
                                        property.PropertyStatusType = UniMerge.Entities.StatusType.InProgress;
                                    }
                                    if (status.Status == PENDING)
                                    {
                                        property.PropertyStatus = FOREIGN_ENROLLMENT_PENDING;
                                        property.PropertyStatusType = UniMerge.Entities.StatusType.InProgress;
                                    }
                                }
                            }

                            if (!statusList.Any(x => x.Status.Equals(IN_PROGRESS, StringComparison.InvariantCultureIgnoreCase)))
                            {
                                LoggingManager.WriteInfo($"MergeInquirySessionId: {mergeDetail.MergeEnquirySessionId} Victim: {mergeDetail.VictimPlayer.PlayerId} Survivor: {mergeDetail.SurvivorPlayer.PlayerId} - Finished Property Merge Inquiry");

                                if (statusList.All(x => x.Status.Equals(SUCCESS, StringComparison.InvariantCultureIgnoreCase)))
                                {
                                    StopForeignEnrollmentStatusCheckStep2();
                                    LoggingManager.WriteInfo($"MergeInquirySessionId: { mergeDetail.MergeEnquirySessionId} Victim: {mergeDetail.VictimPlayer.PlayerId} Survivor: {mergeDetail.SurvivorPlayer.PlayerId} - All Merge Succeed");
                                    MergeUtlity.Redirect(this, Constants.UcSingleMergeStep3);
                                }
                                else if (statusList.Any(x => x.Status.Equals(FAILED, StringComparison.InvariantCultureIgnoreCase)))
                                {
                                    LoggingManager.WriteInfo($"MergeInquirySessionId: { mergeDetail.MergeEnquirySessionId} Victim: { mergeDetail.VictimPlayer.PlayerId} Survivor: {mergeDetail.SurvivorPlayer.PlayerId} - Property Merge Failed");

                                    _failedMergeTransactions = statusList.Where(x => x.Status.Equals(FAILED, StringComparison.InvariantCultureIgnoreCase)).ToList();

                                    MergeTransactionDetail _transactionDetail = null;
                                    _transactionDetail = _failedMergeTransactions.FirstOrDefault(x => x.ManualRetryCount >= App.ConfigValues.MaximumManualRetryCount);

                                    if (_transactionDetail != null)
                                    {
                                        BtnCancel.Visibility = Visibility.Visible;
                                    }
                                    else
                                    {
                                        StopForeignEnrollmentStatusCheckStep2();
                                        BtnAction.Content = Constants.BtnTextRetry;
                                        BtnAction.Visibility = Visibility.Visible;
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Handles the Click event of the BtnAction control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void BtnAction_Click(object sender, RoutedEventArgs e)
        {
            var mergeDetail = DataContext as UniMerge.Entities.SingleMergeDetail;

            if (BtnAction.Content.ToString().Equals(Constants.BtnTextRetry, StringComparison.InvariantCultureIgnoreCase))
            {
                foreach (MergeTransactionDetail mrgTransaction in _failedMergeTransactions)
                {
                    mrgTransaction.Status = PENDING;
                    mrgTransaction.ManualRetryCount = mrgTransaction.ManualRetryCount + 1;
                    _serviceClient.InsertUpdateMergeAction(mrgTransaction, mrgTransaction.PropertyId);
                }

                DoForeignEnrollmentStatusCheckStep2();
            }
            else
            {
                MergeUtlity.Redirect(this, Constants.UcSingleMergeStep3);
            }
        }
        #endregion
    }
}

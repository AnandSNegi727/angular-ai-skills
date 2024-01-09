using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.ServiceModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.UniMergeService.Shared.Entities;
using ATI.Loyalty.UniMergeService.Shared.Interfaces;
using UniMerge.Common;

namespace UniMerge.Controls.UnMerge
{
    /// <summary>
    /// Interaction logic for uctlUnmergeProperty.xaml
    /// </summary>
    public partial class uctlUnmergeProperty : UserControl
    {
        #region Private Constants
        private const string PENDING = "Pending";
        private const string PROPERTY_ID = "PropertyId";
        private const string PROPERTY_NAME = "PropertyName";
        private const string LAST_PLAYED_DATE = "LastPlayedDate";
        private const string PROPERTY_IMAGE = "PropertyImage";
        private const string PROPERTY_UNMERGE_RUNNING = "• Property UnMerge: Running...";
        private const string PROPERTY_UNMERGE = "P";
        private const string SUCCESS = "Success";
        private const string PROPERTY_UNMERGE_SUCCESS = "• Property UnMerge: Success";
        private const string FAILED = "Failed";
        private const string PROPERTY_UNMERGE_FAILED = "Property UnMerge: Failed";
        private const string IN_PROGRESS = "In Progress";
        private const string ISNONCASINO = "IsNonCasino";
        #endregion

        #region Private Variables
        private static DispatcherTimer _mergeInquiryTimerStep3 = new DispatcherTimer();
        private IUniMergeWebService _serviceClient = null;
        private ImageUtility _imageUtility = null;
        #endregion

        public uctlUnmergeProperty()
        {
            InitializeComponent();
            ChannelFactory<IUniMergeWebService> factory = new ChannelFactory<IUniMergeWebService>(Common.Constants.IUniMergeService);
            _serviceClient = factory.CreateChannel();
            _imageUtility = new ImageUtility(_serviceClient);
            Loaded += uctlPropertyUnMerge_Loaded;
        }

        #region Private Methods
        /// <summary>
        /// Handles the Loaded event of the uctlSingleMerge_Step3 control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void uctlPropertyUnMerge_Loaded(object sender, RoutedEventArgs e)
        {
            App.SingleMerge.CurrentStep = 2;
            DataContext = App.SingleMerge;
            var mergeDetail = this.DataContext as UniMerge.Entities.SingleMergeDetail;
            mergeDetail.ProgressBar.PlayerNotFoundMsg = string.Empty;


            mergeDetail.CurrentStep = 2;
            BindPropertiesForPropertyMerge();

            lblSurvivorMessage.Visibility = Visibility.Hidden;
            lblVictimMessage.Visibility = Visibility.Hidden;
            LbVictimLastPlayedInfo.Visibility = Visibility.Visible;
            LbSurvivorLastPlayedInfo.Visibility = Visibility.Visible;
        }

        /// <summary>
        /// Handles the OnClick event of the BtnAction control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs" /> instance containing the event data.</param>
        private void BtnAction_OnClick(object sender, RoutedEventArgs e)
        {           
            MergeUtlity.Redirect(this, Constants.UcUnmergeStatus);         
        }

        /// <summary>
        /// Handles the Click event of the BtnCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs" /> instance containing the event data.</param>
        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            StopPropertyUnMergeTimerStep3();
            MergeUtlity.Redirect(this, Constants.UcHome);
        }

        /// <summary>
        /// Handles the OnClick event of the BtnBack control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs" /> instance containing the event data.</param>
        private void BtnBack_OnClick(object sender, RoutedEventArgs e)
        {
            StopPropertyUnMergeTimerStep3();
            App.IsBack = true;
            MergeUtlity.Redirect(this, Constants.UC_UNMERGE);
        }

        /// <summary>
        /// Binds the properties for property merge.
        /// </summary>
        private void BindPropertiesForPropertyMerge()
        {
            var mergeDetail = DataContext as UniMerge.Entities.SingleMergeDetail;
            List<UniMerge.Entities.PropertyInfo> lstProperties = new List<UniMerge.Entities.PropertyInfo>();
            DataSet ds = _serviceClient.GetAllActiveProperties();
            if (ds != null && ds.Tables.Count > 0)
            {
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    if (!(row.Field<bool?>(ISNONCASINO) ?? false))
                    {
                        UniMerge.Entities.PropertyInfo pp = new UniMerge.Entities.PropertyInfo();
                        pp.PropertyId = Convert.ToInt64(row[PROPERTY_ID]);
                        pp.PropertyName = Convert.ToString(row[PROPERTY_NAME]);
                        pp.PropertyImage = (row[PROPERTY_IMAGE] != DBNull.Value ? this._imageUtility.GetBitmapImage((byte[])row[PROPERTY_IMAGE]) :
                                               new BitmapImage(new Uri("pack://application:,,,/Images/propertyicon-default.png")));
                        if (Convert.ToInt64(row["SysSupportedID"]) == 1)
                        {
                            lstProperties.Add(pp);
                        }
                    }
                }
            }

            if (!lstProperties.Any())
            {
                MergeUtlity.Redirect(this, Constants.UcUnmergeStatus);
            }

            mergeDetail.SurvivorPlayer.PlayerProperties = mergeDetail.VictimPlayer.PlayerProperties = lstProperties.GroupBy(x => x.PropertyId).Select(grp => grp.First()).ToList();

            mergeDetail.VictimPlayer.PlayerProperties.ForEach(x => x.PropertyStatus = PROPERTY_UNMERGE_RUNNING);
            mergeDetail.VictimPlayer.PlayerProperties.ForEach(x => x.PropertyStatusType = UniMerge.Entities.StatusType.InProgress);
            mergeDetail.SurvivorPlayer.PlayerProperties.ForEach(x => x.PropertyStatus = PROPERTY_UNMERGE_RUNNING);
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
        private void StopPropertyUnMergeTimerStep3()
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
                    List<MergeTransactionDetail> statusList = _serviceClient.GetAllActiveTransactions(50, null, null, mergeDetail.MergeEnquirySessionId, null, null);
                    statusList = statusList.Where(x => x.Action.Equals(PROPERTY_UNMERGE, StringComparison.InvariantCultureIgnoreCase)).ToList();
                    if (statusList.Any())
                    {
                        foreach (var propertyUnMergeStatus in statusList)
                        {
                            foreach (var property in mergeDetail.SurvivorPlayer.PlayerProperties)
                            {
                                if (property.PropertyId == propertyUnMergeStatus.PropertyId)
                                {
                                    if (propertyUnMergeStatus.Status.Equals(SUCCESS, StringComparison.InvariantCultureIgnoreCase))
                                    {
                                        property.PropertyStatus = PROPERTY_UNMERGE_SUCCESS;
                                        property.PropertyStatusType = UniMerge.Entities.StatusType.Success;
                                    }
                                    if (propertyUnMergeStatus.Status.Equals(FAILED, StringComparison.InvariantCultureIgnoreCase))
                                    {
                                        if (string.IsNullOrEmpty(propertyUnMergeStatus.LongStatus))
                                        {
                                            propertyUnMergeStatus.LongStatus = PROPERTY_UNMERGE_FAILED;
                                        }
                                        property.PropertyStatus = $"• {propertyUnMergeStatus.LongStatus}";
                                        property.PropertyStatusType = UniMerge.Entities.StatusType.Error;
                                    }
                                    if (propertyUnMergeStatus.Status.Equals(IN_PROGRESS, StringComparison.InvariantCultureIgnoreCase))
                                    {
                                        property.PropertyStatus = PROPERTY_UNMERGE_RUNNING;
                                        property.PropertyStatusType = UniMerge.Entities.StatusType.InProgress;
                                    }
                                }
                            }

                            foreach (var property in mergeDetail.VictimPlayer.PlayerProperties)
                            {
                                if (property.PropertyId == propertyUnMergeStatus.PropertyId)
                                {
                                    if (propertyUnMergeStatus.Status.Equals(SUCCESS, StringComparison.InvariantCultureIgnoreCase))
                                    {
                                        property.PropertyStatus = PROPERTY_UNMERGE_SUCCESS;
                                        property.PropertyStatusType = UniMerge.Entities.StatusType.Success;
                                    }
                                    if (propertyUnMergeStatus.Status.Equals(FAILED, StringComparison.InvariantCultureIgnoreCase))
                                    {
                                        if (string.IsNullOrEmpty(propertyUnMergeStatus.LongStatus))
                                        {
                                            propertyUnMergeStatus.LongStatus = PROPERTY_UNMERGE_FAILED;
                                        }

                                        property.PropertyStatus = $"• {propertyUnMergeStatus.LongStatus}";
                                        property.PropertyStatusType = UniMerge.Entities.StatusType.Error;
                                    }
                                    if (propertyUnMergeStatus.Status.Equals(IN_PROGRESS, StringComparison.InvariantCultureIgnoreCase))
                                    {
                                        property.PropertyStatus = PROPERTY_UNMERGE_RUNNING;
                                        property.PropertyStatusType = UniMerge.Entities.StatusType.InProgress;
                                    }
                                }
                            }
                        }

                        if (!statusList.Any(x => x.Status.Equals(IN_PROGRESS, StringComparison.InvariantCultureIgnoreCase)))
                        {
                            LoggingManager.WriteInfo($"MergeInquirySessionId: {mergeDetail.MergeEnquirySessionId} Victim: {mergeDetail.VictimPlayer.PlayerId} Survivor: {mergeDetail.SurvivorPlayer.PlayerId} - Finished Property UnMerge Inquiry");
                            StopPropertyUnMergeTimerStep3();
                            BtnAction.Visibility = Visibility.Visible;
                            BtnAction.IsEnabled = true;
                        }
                    }
                }
            }
        }
        #endregion
    }
}

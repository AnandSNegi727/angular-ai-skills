/*=================================================================================    
* Author        : Unknown 
* Created On    : Unknown   
* Description   : Database Operation for Bulk Uploading
* Updated By    : Umesh on 29th May 2015, Updated Code to support point update
================================================================================== */
using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using Ati.Buckets.Models.Messages.Request;
using Ati.BulkUpdateUtility.ATILoyaltyProcessor;
using Ati.BulkUpdateUtility.Uploader;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.BulkUpdateUtility.API_Helper;
using ATI.Loyalty.BulkUpdateUtility.DAL;
using ATI.Loyalty.BulkUpdateUtility.Entities;
using ATI.Loyalty.BulkUpdateUtility.ATILoyaltyProcessor;
using ATI.Loyalty.BulkUpdateUtility.Interfaces;
using ATI.Loyalty.BulkUpdateUtility.Rollback;
using ATI.Loyalty.BulkUpdateUtility.Uploader;
using ATI.Loyalty.MassImporter.Resources;

namespace ATI.Loyalty.BulkUpdateUtility
{
    /// <summary>
    /// Interaction logic for BulkUpdatePanel.xaml
    /// </summary>
    public partial class BulkUpdatePanel : UserControl
    {
        const string beginBulkUpdateImageInactivePath = "/ATI.Loyalty.MassImporter;component/Images/buttonBeginBulkUpdateInactive.png";
        const string XLSXEXTENSION = ".xlsx";
        const string SampleFileName = "SampleFiles";

        string errorString = string.Empty;
        bool isRetransmit = false;
        bool isRetransmitSuceeded = false;
        bool isReprocessSuceeded = false;
        public BulkUpdatePanel()
        {
            InitializeComponent();
        }

        public void WillShow()
        {
            UploadRegion.Visibility = Visibility.Hidden;
            UpdateATILoyaltyRegion.Visibility = Visibility.Hidden;
            CMSTransmittedProgressBar.Visibility = Visibility.Hidden;
            CMSTransmittedProgressLabel.Visibility = Visibility.Hidden;
            CMSErrorProgressBar.Visibility = Visibility.Hidden;
            CMSErrorProgressLabel.Visibility = Visibility.Hidden;
            CMSTransmittedProgressBar.Value = 0;
            CMSTransmittedProgressLabel.Content = string.Empty;
            CMSErrorProgressBar.Value = 0;
            CMSErrorProgressLabel.Content = string.Empty;
            LoadPreviousBulkUpdate();
            LoadData();
        }

        public void LoadData()
        {
            var updateTypesList = BulkUpdateDAL.ListUpdateTypes().OrderBy(a => a.Name).ToList();
            UpdateTypeComboBox.SelectedValuePath = "ID";
            UpdateTypeComboBox.DisplayMemberPath = "Name";
            UpdateTypeComboBox.ItemsSource = updateTypesList;
            UpdateTypeComboBox.SelectedIndex = 0;
        }

        public void LoadPreviousBulkUpdate()
        {
            var oldBulkUpdateList = BulkUpdateDAL.ListPreviousBulkUpdates();
            cboBatchID.SelectedValuePath = "RunID";
            cboBatchID.DisplayMemberPath = "RunID";
            cboBatchID.ItemsSource = oldBulkUpdateList;
            cboBatchID.SelectedItem = 0;

        }

        private void BrowseCSVButton_Click(object sender, RoutedEventArgs e)
        {
            Microsoft.Win32.OpenFileDialog openFileDialog = new Microsoft.Win32.OpenFileDialog();
            openFileDialog.Title = Resource.OPENBULKUPDATECSVFILE;
            openFileDialog.Filter = "All Files (.csv, .xlsx)|*.csv;*.xlsx|XLSX Files (.xlsx)|*.xlsx|CSV Files (.csv)|*.csv";

            var result = openFileDialog.ShowDialog(App.MainWindow);

            if (result.HasValue && result.Value == true)
            {
                CSVFileTextBox.Text = openFileDialog.FileName;
            }
        }

        private void BeginBulkUpdateButton_Click(object sender, RoutedEventArgs e)
        {
            if (NewBulkUpdateRadioButton.IsChecked.Value == true)
            {
                //Validate Fields.
                if (UpdateTypeComboBox.SelectedItem == null)
                {
                    errorString = Resource.UPDATETYPENOTSELECTED;
                    LoggingManager.WriteError(errorString);
                    MessageBox.Show(App.MainWindow, errorString, Resource.ERROR);
                    return;
                }

                string fileName = CSVFileTextBox.Text;

                if (String.IsNullOrWhiteSpace(fileName))
                {
                    errorString = Resource.MUSTSPECIFYCSVFILEUPLOAD;
                    LoggingManager.WriteError(errorString);
                    MessageBox.Show(App.MainWindow, errorString, Resource.ERROR);
                    return;
                }

                if (!System.IO.File.Exists(fileName))
                {
                    errorString = Resource.CANNOTFINDGIVENCSVFILE;
                    LoggingManager.WriteError(errorString);
                    MessageBox.Show(App.MainWindow, errorString, Resource.ERROR);
                    return;
                }

                var oldBulkUpdateList = BulkUpdateDAL.ListPreviousBulkUpdates();
                if (oldBulkUpdateList.Exists(x => x.FileName.ToUpper() == fileName.ToUpper()))
                {
                    string errorString = string.Format(Resource.PLEASESELECTANOTHERFILEUSEDPREVIOUSLY, fileName);
                    LoggingManager.WriteError(errorString);
                    MessageBox.Show(App.MainWindow, errorString, Resource.ERROR);
                    return;
                }

                string password = UserPasswordBox.Password;
                if (String.IsNullOrEmpty(password))
                {
                    errorString = Resource.PASSWORDREQUIRED;
                    LoggingManager.WriteError(errorString);
                    MessageBox.Show(App.MainWindow, errorString, Resource.ERROR);
                    return;
                }

                //Verify Password
                bool userAuthorized = AuthenticationDAL.AuthorizeUser(App.CurrentUserID, password, App.CurrentDomain);

                if (!userAuthorized)
                {
                    errorString = Resource.INVALIDPASSWORD;
                    LoggingManager.WriteError(errorString);
                    MessageBox.Show(App.MainWindow, errorString, Resource.AUTHENTICATE);
                    return;
                }

                ResetControls();
                BeginUpload(fileName);
            }
            else
            {
                App.bulkUpdateDone = true;
                if (UpdateTypeComboBox.SelectedItem == null)
                {
                    errorString = Resource.UPDATETYPENOTFOUND;
                    LoggingManager.WriteError(errorString);
                    MessageBox.Show(App.MainWindow, errorString, Resource.ERROR);
                    return;
                }

                string password = UserPasswordBox.Password;
                if (String.IsNullOrEmpty(password))
                {
                    errorString = Resource.PASSWORDREQUIRED;
                    LoggingManager.WriteError(errorString);
                    MessageBox.Show(App.MainWindow, errorString, Resource.ERROR);
                    return;
                }

                //Verify Password
                bool userAuthorized = AuthenticationDAL.AuthorizeUser(App.CurrentUserID, password, App.CurrentDomain);
                if (!userAuthorized)
                {
                    errorString = Resource.INVALIDPASSWORD;
                    LoggingManager.WriteError(errorString);
                    MessageBox.Show(App.MainWindow, errorString, Resource.AUTHENTICATE);
                    return;
                }

                OnboardingRun selectedBatch = cboBatchID.SelectedItem as OnboardingRun;
                if (selectedBatch != null)
                {
                    ResetControls();
                    BeginUpload(selectedBatch.FileName, selectedBatch.RunID);
                }
            }
        }

        private void ResetControls()
        {
            UploadProgressBar.Value = 0;
            UploadProgressLabel.Content = string.Empty;
            ATILoyaltyUpdateProgressBar.Value = 0;
            ATILoyaltyUpdateProgressLabel.Content = string.Empty;
            ATILoyaltyOpenProgressBar.Value = 0;
            ATILoyaltyOpenProgressLabel.Content = string.Empty;
            ATILoyaltyProcessedProgressBar.Value = 0;
            ATILoyaltyProcessedProgressLabel.Content = string.Empty;
            ATILoyaltyErrorProgressBar.Value = 0;
            ATILoyaltyErrorProgressLabel.Content = string.Empty;
            BtnReprocess.Visibility = System.Windows.Visibility.Hidden;
            BtnRetransmit.Visibility = System.Windows.Visibility.Hidden;
            CMSTransmittedProgressBar.Value = 0;
            CMSTransmittedProgressLabel.Content = string.Empty;
            CMSErrorProgressBar.Value = 0;
            CMSErrorProgressLabel.Content = string.Empty;
            UploadRegion.Visibility = System.Windows.Visibility.Collapsed;
            UpdateATILoyaltyRegion.Visibility = Visibility.Collapsed;

            Mouse.OverrideCursor = null;
            BeginBulkUpdateButtonInactive.Visibility = Visibility.Collapsed;
            BeginBulkUpdateButton.Visibility = Visibility.Visible;
            App.bulkUpdateDone = true;
            StopClockTimer();
            ClockTimer.Content = "00:00:00";

            if (_uploader != null)
            {
                _uploader.RunCreated -= RunCreated;
                _uploader.ProgressUpdate -= UploadProgressUpdate;
                _uploader.UploadError -= UploadError;
                _uploader.UploadComplete -= UploadComplete;
                _uploader = null;
            }

            if (_atiLoyaltyProcessor != null)
            {
                _atiLoyaltyProcessor.ProgressUpdate -= ATILoyaltyProcessProgressUpdate;
                _atiLoyaltyProcessor.RecordUpdate -= ATILoyaltyRecordUpdate;
                _atiLoyaltyProcessor.ProcessError -= ATILoyaltyProcessError;
                _atiLoyaltyProcessor.ProcessComplete -= ATILoyaltyProcessComplete;
                _atiLoyaltyProcessor = null;
            }

        }

        private void ResetValue()
        {
            UpdateTypeComboBox.SelectedIndex = -1;
            BatchIdTextBox.Text = "";
            CSVFileTextBox.Text = "";
            UserPasswordBox.Password = "";
        }

        IUploader _uploader = null;
        IRollBack _rollback = null;
        public void BeginUpload(string fileName, long runId = 0)
        {
            long updateTypeId = (long)UpdateTypeComboBox.SelectedValue;

            switch (updateTypeId)
            {
                case (long)UpdateTypes.NCOA:
                    _uploader = new NCOAUploader();
                    break;
                case (long)UpdateTypes.Phone:
                    _uploader = new PhoneUploader();
                    break;
                case (long)UpdateTypes.Email:
                    _uploader = new EmailUploader();
                    break;
                case (long)UpdateTypes.Tier:
                    _uploader = new CardTierUploader();
                    break;
                case (long)UpdateTypes.RemarksMemos:
                    _uploader = new RemarksMemosUploader();
                    break;
                case (long)UpdateTypes.Optins:
                    _uploader = new OptinUploader();
                    break;
                case (long)UpdateTypes.OfferMaster:
                    _uploader = new OfferMasterUploader();
                    break;
                case (long)UpdateTypes.Offer:
                    _uploader = new OfferUploader();
                    break;
                case (long)UpdateTypes.OfferBlackOutDate:
                    _uploader = new OfferExclusionUploader();
                    break;
                case (long)UpdateTypes.OfferMasterDisclaimer:
                    _uploader = new OfferMasterDisclaimerUploader();
                    break;
                case (long)UpdateTypes.POSTerminalGroups:
                    _uploader = new POSTerminalGroupsUploader();
                    break;
                case (long)UpdateTypes.AwardType:
                    _uploader = new AwardTypeUploader();
                    break;
                case (long)UpdateTypes.PlayerAward:
                    _uploader = new PlayerAwardUploader();
                    break;
                case (long)UpdateTypes.PlayerComps:
                    _uploader = new PlayerCompUploader();
                    break;
                case (long)UpdateTypes.PickXEntry:
                    _uploader = new PickXEntryUploader();
                    break;
                case (long)UpdateTypes.BucketAwardBlackout:
                case (long)UpdateTypes.BucketAwardExcludedTimePeriod:
                    _uploader = new BucketAwardExclusionUploader();
                    break;
                case (long)UpdateTypes.BucketAdjustment:
                    _uploader = new BucketAdjustmentUploader();
                    break;
                default:
                    //unknown type;
                    break;
            }

            _uploader.RunCreated += RunCreated;
            _uploader.ProgressUpdate += UploadProgressUpdate;
            _uploader.UploadError += UploadError;
            _uploader.UploadComplete += UploadComplete;

            if (runId == 0)
            {
                App.bulkUpdateDone = false;
            }

            StartClockTimer();

            if (runId == 0)
            {
                _uploader.BeginUpload(fileName);
            }
            else
            {
                _uploader.ShowOldUpdate(runId, fileName);
            }
        }

        private void BeginRollOut(long runId)
        {
            long updateTypeId = (long)UpdateTypeComboBox.SelectedValue;

            switch (updateTypeId)
            {
                case (long)UpdateTypes.TierPoint:
                    _rollback = new TierPointRollback();
                    break;
                case (long)UpdateTypes.MyCash:
                    _rollback = new CompRollback();
                    break;
                case (long)UpdateTypes.OfferMaster:
                    _rollback = new OfferMasterRollback();
                    break;
                case (long)UpdateTypes.Offer:
                    _rollback = new OfferRollback();
                    break;
                case (long)UpdateTypes.Gifts:
                    _rollback = new GiftsRollback();
                    break;
                case (long)UpdateTypes.POSTerminalGroups:
                    _rollback = new POSTerminalGroupsRollback();
                    break;
                case (long)UpdateTypes.PlayerComps:
                    _rollback = new PlayerCompsRollback();
                    break;
                case (long)UpdateTypes.BucketAwardBlackout:
                case (long)UpdateTypes.BucketAwardExcludedTimePeriod:
                    _rollback = new BucketExclusionRollback();
                    break;
                case (long)UpdateTypes.BucketAdjustment:
                    _rollback = new Ati.BulkUpdateUtility.Rollback.BucketAdjustmentRollback();
                    break;
            }
            if (_rollback.RollBack(runId) > 0)
                MessageBox.Show(App.MainWindow, Resource.REQUESTEDTRANSACTIONROLLBACKSUCCESSFULLY, Resource.SUCCESS);
            else
            {
                errorString = Resource.REQUESTEDTRANSACTIONCANNOTBEROLLBACK;
                LoggingManager.WriteError(errorString);
                MessageBox.Show(App.MainWindow, errorString, Resource.FAILED);
            }
            ResetControls();
        }

        void StartClockTimer()
        {
            string[] nums = ClockTimer.Content.ToString().Split(':');
            App.startTime = !App.bulkUpdateDone ? DateTime.Now : DateTime.Now.AddHours(-Convert.ToDouble(nums[0])).AddMinutes(-Convert.ToDouble(nums[1])).AddSeconds(-Convert.ToDouble(nums[2]));
            App.clock = new DispatcherTimer();
            App.clock.Interval = new TimeSpan(0, 0, 1);
            App.clock.Tick += clockTimer_Tick;
            App.clock.Start();
        }

        void StopClockTimer()
        {
            if (App.clock != null)
            {
                App.clock.Stop();
                App.clock.Tick -= clockTimer_Tick;
                App.clock = null;
            }
        }

        void clockTimer_Tick(Object sender, EventArgs e)
        {
            DateTime now = DateTime.Now;
            TimeSpan timeDifference = now - App.startTime;
            string hours = timeDifference.Hours.ToString().PadLeft(2, '0');
            string minutes = timeDifference.Minutes.ToString().PadLeft(2, '0');
            string seconds = timeDifference.Seconds.ToString().PadLeft(2, '0');

            ClockTimer.Content = String.Format("{0}:{1}:{2}", hours, minutes, seconds);
        }

        void UploaderStopped()
        {
            _uploader.RunCreated -= RunCreated;
            _uploader.ProgressUpdate -= UploadProgressUpdate;
            _uploader.UploadError -= UploadError;
            _uploader.UploadComplete -= UploadComplete;

        }

        //Note: All event handlers called in worker threads, need to use Dispatcher!
        void RunCreated(object sender, EventArgs args)
        {
            Dispatcher.Invoke(new Action(() =>
            {
                Mouse.OverrideCursor = Cursors.Wait;
                BeginBulkUpdateButton.Visibility = Visibility.Collapsed;
                BeginBulkUpdateButtonInactive.Visibility = Visibility.Visible;

                UploadRegion.Visibility = Visibility.Visible;
                BatchIdTextBox.Text = _uploader.RunID.ToString();
            }), null);
        }

        void UploadProgressUpdate(object sender, ProgressEventArgs args)
        {
            Dispatcher.Invoke(new Action(() =>
            {
                Mouse.OverrideCursor = Cursors.Wait;
                BeginBulkUpdateButton.Visibility = Visibility.Collapsed;
                BeginBulkUpdateButtonInactive.Visibility = Visibility.Visible;

                double progress = args.TotalCount == 0 ? 0 : ((args.UploadCount * 100.0) / args.TotalCount);
                UploadProgressBar.Value = progress;

                UploadProgressLabel.Content = String.Format("{0} / {1}", args.UploadCount, args.TotalCount);

            }), null);
        }

        void UploadError(object sender, EventArgs args)
        {
            Dispatcher.Invoke(new Action(() =>
            {
                StopClockTimer();
                LoggingManager.WriteError($"Error while Uploading {(_uploader.RunID > 0 ? $"(Batch ID: {_uploader.RunID})" : string.Empty)} : {_uploader.ErrorString}");
                MessageBox.Show(App.MainWindow, _uploader.ErrorString, Resource.ERROR);

                UploaderStopped();

                Mouse.OverrideCursor = null;
                BeginBulkUpdateButtonInactive.Visibility = Visibility.Collapsed;
                BeginBulkUpdateButton.Visibility = Visibility.Visible;
            }), null);
        }

        void UploadComplete(object sender, EventArgs args)
        {
            Dispatcher.Invoke(new Action(() =>
            {
                BeginProcessATILoyalty(false, false);

                UploaderStopped();

                Mouse.OverrideCursor = null;
            }), null);
        }

        IATILoyaltyProcessor _atiLoyaltyProcessor = null;

        /// <summary>
        /// Begins the process ha lo.
        /// </summary>
        /// <param name="reprocess">if set to <c>true</c> [reprocess].</param>
        void BeginProcessATILoyalty(bool reprocess, bool retransmit)
        {
            long updateTypeId = (long)UpdateTypeComboBox.SelectedValue;

            switch (updateTypeId)
            {
                case (long)UpdateTypes.NCOA:
                    _atiLoyaltyProcessor = new NCOAATILoyaltyProcessor();
                    break;
                case (long)UpdateTypes.Phone:
                    _atiLoyaltyProcessor = new PhoneATILoyaltyProcessor();
                    break;
                case (long)UpdateTypes.Email:
                    _atiLoyaltyProcessor = new EmailATILoyaltyProcessor();
                    break;
                case (long)UpdateTypes.Tier:
                    _atiLoyaltyProcessor = new CardTierATILoyaltyProcessor();
                    break;
                case (long)UpdateTypes.RemarksMemos:
                    _atiLoyaltyProcessor = new RemarksMemosProcessor();
                    break;
                case (long)UpdateTypes.Optins:
                    _atiLoyaltyProcessor = new OptinProcessor();
                    break;
                case (long)UpdateTypes.OfferMaster:
                    _atiLoyaltyProcessor = new OfferMasterProcessor();
                    break;
                case (long)UpdateTypes.Offer:
                    _atiLoyaltyProcessor = new OfferProcessor();
                    break;
                case (long)UpdateTypes.OfferBlackOutDate:
                    _atiLoyaltyProcessor = new OfferExclusionProcessor();
                    break;
                case (long)UpdateTypes.OfferMasterDisclaimer:
                    _atiLoyaltyProcessor = new OfferMasterDisclaimerProcessor();
                    break;
                case (long)UpdateTypes.BucketAdjustment:
                    _atiLoyaltyProcessor = new BucketAdjustmentProcessor();
                    break;
                case (long)UpdateTypes.POSTerminalGroups:
                    _atiLoyaltyProcessor = new POSTerminalGroupsProcessor();
                    break;
                case (long)UpdateTypes.AwardType:
                    _atiLoyaltyProcessor = new AwardTypeProcessor();
                    break;
                case (long)UpdateTypes.PlayerAward:
                    _atiLoyaltyProcessor = new PlayerAwardProcessor();
                    break;
                case (long)UpdateTypes.PlayerComps:
                    _atiLoyaltyProcessor = new PlayerCompsATILoyaltyProcessor();
                    break;
                case (long)UpdateTypes.PickXEntry:
                    _atiLoyaltyProcessor = new PickXEntryATILoyaltyProcessor();
                    break;
                case (long)UpdateTypes.BucketAwardBlackout:
                case (long)UpdateTypes.BucketAwardExcludedTimePeriod:
                    _atiLoyaltyProcessor = new BucketAwardExclusionProcessor();
                    break;
                default:
                    //unknown type;
                    break;
            }

            _atiLoyaltyProcessor.RecordUpdate += ATILoyaltyRecordUpdate;
            _atiLoyaltyProcessor.ProgressUpdate += ATILoyaltyProcessProgressUpdate;
            _atiLoyaltyProcessor.ProcessError += ATILoyaltyProcessError;
            if (reprocess)
                _atiLoyaltyProcessor.ProcessComplete += ATILoyaltyReprocessComplete;
            else
                _atiLoyaltyProcessor.ProcessComplete += ATILoyaltyProcessComplete;

            _atiLoyaltyProcessor.BeginProcess(_uploader.RunID, _uploader.UploadIdList, (UpdateTypes)updateTypeId, NewBulkUpdateRadioButton.IsChecked.Value, reprocess, retransmit);

            UpdateATILoyaltyRegion.Visibility = Visibility.Visible;
        }

        void ATILoyaltyProcessProgressUpdate(object sender, ProgressEventArgs args)
        {
            IATILoyaltyProcessor processor = sender as IATILoyaltyProcessor;

            Dispatcher.Invoke(new Action(() =>
            {
                Mouse.OverrideCursor = Cursors.Wait;
                BeginBulkUpdateButton.Visibility = Visibility.Collapsed;
                BeginBulkUpdateButtonInactive.Visibility = Visibility.Visible;

                double progress = 0;

                progress = args.TotalCount == 0 ? 0 : ((args.OpenCount * 100.0) / args.TotalCount);
                ATILoyaltyOpenProgressBar.Value = progress;
                ATILoyaltyOpenProgressLabel.Content = String.Format("{0} / {1}", args.OpenCount, args.TotalCount);

                progress = args.TotalCount == 0 ? 0 : ((args.ProcessedCount * 100.0) / args.TotalCount);
                ATILoyaltyProcessedProgressBar.Value = progress;
                ATILoyaltyProcessedProgressLabel.Content = String.Format("{0} / {1}", args.ProcessedCount, args.TotalCount);

                progress = args.TotalCount == 0 ? 0 : ((args.ErrorCount * 100.0) / args.TotalCount);
                ATILoyaltyErrorProgressBar.Value = progress;
                ATILoyaltyErrorProgressLabel.Content = String.Format("{0} / {1}", args.ErrorCount, args.TotalCount);

                progress = args.TotalCount == 0 ? 0 : ((args.ValidatedCount * 100.0) / args.TotalCount);
                ATILoyaltyUpdateProgressBar.Value = progress;
                ATILoyaltyUpdateProgressLabel.Content = String.Format("{0} / {1}", args.ValidatedCount, args.TotalCount);


                progress = args.TotalCount == 0 ? 0 : ((args.TransmittedCount * 100.0) / args.TotalCount);
                CMSTransmittedProgressBar.Value = progress;
                CMSTransmittedProgressLabel.Content = String.Format("{0} / {1}", args.TransmittedCount, args.TotalCount);

                progress = args.TotalCount == 0 ? 0 : ((args.ErrorInPropertyCount * 100.0) / args.TotalCount);
                CMSErrorProgressBar.Value = progress;
                CMSErrorProgressLabel.Content = String.Format("{0} / {1}", args.ErrorInPropertyCount, args.TotalCount);

                bool isReprocessVisible = BulkUpdateDAL.IsReprocessRetransmitVisible("X", UpdateTypeComboBox.Text.ToString(), Convert.ToInt64(BatchIdTextBox.Text));
                bool isRetransmitVisible = BulkUpdateDAL.IsReprocessRetransmitVisible("Y", UpdateTypeComboBox.Text.ToString(), Convert.ToInt64(BatchIdTextBox.Text));
                BtnRetransmit.Visibility = isRetransmitVisible ? System.Windows.Visibility.Visible : System.Windows.Visibility.Hidden;
                switch (processor.UploadType)
                {
                    case UpdateTypes.NCOA:
                    case UpdateTypes.Phone:
                    case UpdateTypes.Email:
                    case UpdateTypes.Tier:
                        BtnReprocess.Visibility = isReprocessVisible ? System.Windows.Visibility.Visible : System.Windows.Visibility.Hidden;
                        break;
                    default:
                        BtnReprocess.Visibility = System.Windows.Visibility.Hidden;
                        break;
                }

            }), null);
        }

        void ATILoyaltyProcessError(object sender, EventArgs args)
        {
            Dispatcher.Invoke(new Action(() =>
            {
                StopClockTimer();
                LoggingManager.WriteError($"Error while processing {(_atiLoyaltyProcessor.RunID > 0 ? $"(Batch ID: {_atiLoyaltyProcessor.RunID})" : string.Empty)} : {_atiLoyaltyProcessor.ErrorString}");
                ATILoyaltyProcessorStopped();
                Mouse.OverrideCursor = null;
                BeginBulkUpdateButtonInactive.Visibility = Visibility.Collapsed;
                BeginBulkUpdateButton.Visibility = Visibility.Visible;
                MessageBox.Show(App.MainWindow, _atiLoyaltyProcessor.ErrorString, Resource.ERROR);
            }), null);
        }

        void ATILoyaltyRecordUpdate(object sender, UpdateEventArgs args)
        {
            Dispatcher.Invoke(new Action(() =>
            {
                Mouse.OverrideCursor = Cursors.Wait;
                BeginBulkUpdateButton.Visibility = Visibility.Collapsed;
                BeginBulkUpdateButtonInactive.Visibility = Visibility.Visible;

                double progress = 0;

                progress = args.TotalCount == 0 ? 0 : ((args.ProcessedCount * 100.0) / args.TotalCount);
                ATILoyaltyUpdateProgressBar.Value = progress;
                ATILoyaltyUpdateProgressLabel.Content = String.Format("{0} / {1}", args.ProcessedCount, args.TotalCount);

            }), null);
        }

        void ATILoyaltyReprocessComplete(object sender, EventArgs args)
        {
            _atiLoyaltyProcessor.SkippedCounts = 0;
            Dispatcher.Invoke(new Action(() =>
            {
                if (App.bulkUpdateDone)
                {
                    StopClockTimer();
                }

                ATILoyaltyReprocessorStopped();

                Mouse.OverrideCursor = null;
                BeginBulkUpdateButtonInactive.Visibility = Visibility.Collapsed;
                BeginBulkUpdateButton.Visibility = Visibility.Visible;
                MessageBox.Show(App.MainWindow, $"Reprocess completed.{(isReprocessSuceeded ? string.Empty : " See error logs.")}", "Done");
            }), null);
        }

        void ATILoyaltyProcessComplete(object sender, EventArgs args)
        {
            Dispatcher.Invoke(new Action(() =>
            {
                StopClockTimer();

                string messagePortion = string.Empty;
                if (!isRetransmit)
                {
                    if (_uploader.SkippedCounts > 0)
                    {
                        messagePortion += $"\nWhile uploading, {_uploader.SkippedCounts} record(s) were skipped. See error logs.";
                        _uploader.SkippedCounts = 0;
                    }

                    if (_atiLoyaltyProcessor.SkippedCounts > 0)
                    {
                        messagePortion += $"\nWhile processing, {_atiLoyaltyProcessor.SkippedCounts} record(s) were skipped.";
                        if (NewBulkUpdateRadioButton.IsChecked.Value)
                        {
                            messagePortion += $" See error logs.";
                        }

                        _atiLoyaltyProcessor.SkippedCounts = 0;
                    }

                    messagePortion = $"{Resource.BULKUPDATEFINISHED}.{messagePortion}";
                }
                else
                {
                    messagePortion = $"Retransmit completed.{(isRetransmitSuceeded ? string.Empty : " See error logs.")}";
                }

                MessageBox.Show(App.MainWindow, messagePortion, Resource.DONE);

                ATILoyaltyProcessorStopped();

                Mouse.OverrideCursor = null;
                BeginBulkUpdateButtonInactive.Visibility = Visibility.Collapsed;
                BeginBulkUpdateButton.Visibility = Visibility.Visible;
                App.bulkUpdateDone = true;
            }), null);
            isRetransmit = false;
        }

        void ATILoyaltyReprocessorStopped()
        {
            _atiLoyaltyProcessor.ProgressUpdate -= ATILoyaltyProcessProgressUpdate;
            _atiLoyaltyProcessor.RecordUpdate -= ATILoyaltyRecordUpdate;
            _atiLoyaltyProcessor.ProcessError -= ATILoyaltyProcessError;
            _atiLoyaltyProcessor.ProcessComplete -= ATILoyaltyReprocessComplete;

        }

        void ATILoyaltyProcessorStopped()
        {
            _atiLoyaltyProcessor.ProgressUpdate -= ATILoyaltyProcessProgressUpdate;
            _atiLoyaltyProcessor.RecordUpdate -= ATILoyaltyRecordUpdate;
            _atiLoyaltyProcessor.ProcessError -= ATILoyaltyProcessError;
            _atiLoyaltyProcessor.ProcessComplete -= ATILoyaltyProcessComplete;

        }
      

        void CMSProcessError(object sender, EventArgs args)
        {
            Dispatcher.Invoke(new Action(() =>
            {
                StopClockTimer();
                long runId = 0;
                string error = _atiLoyaltyProcessor.ErrorString;
                if (sender is CMSProcessor.CMSProcessor)
                {
                    var cmsProcessor = sender as CMSProcessor.CMSProcessor;
                    error = cmsProcessor.ErrorString;
                    runId = cmsProcessor.RunID;
                }

                //  CMSProcessorStopped();
                Mouse.OverrideCursor = null;
                BeginBulkUpdateButtonInactive.Visibility = Visibility.Collapsed;
                BeginBulkUpdateButton.Visibility = Visibility.Visible;
                LoggingManager.WriteError($"Error while CMS Processing {(runId > 0 ? $"(Batch ID: {runId})" : string.Empty)} : {error}");
                MessageBox.Show(App.MainWindow, error, Resource.ERROR);
            }), null);
        }

        void CMSProcessComplete(object sender, EventArgs args)
        {
            Dispatcher.Invoke(new Action(() =>
            {
                StopClockTimer();
                string messagePortion = string.Empty;
                if (!isRetransmit)
                {
                    if (_uploader.SkippedCounts > 0)
                    {
                        messagePortion += $"\nWhile uploading, {_uploader.SkippedCounts} record(s) were skipped. See error logs.";
                        _uploader.SkippedCounts = 0;
                    }

                    if (_atiLoyaltyProcessor.SkippedCounts > 0)
                    {
                        messagePortion += $"\nWhile processing, {_atiLoyaltyProcessor.SkippedCounts} record(s) were skipped.";
                        if (NewBulkUpdateRadioButton.IsChecked.Value)
                        {
                            messagePortion += $" See error logs.";
                        }

                        _atiLoyaltyProcessor.SkippedCounts = 0;
                    }

                    messagePortion = $"{Resource.BULKUPDATEFINISHED}.{messagePortion}";
                }
                else
                {
                    messagePortion = $"Retransmit completed.{(isRetransmitSuceeded ? string.Empty : " See error logs.")}";
                }

                MessageBox.Show(App.MainWindow, messagePortion, Resource.DONE);

                // CMSProcessorStopped();

                Mouse.OverrideCursor = null;
                BeginBulkUpdateButtonInactive.Visibility = Visibility.Collapsed;
                BeginBulkUpdateButton.Visibility = Visibility.Visible;
                App.bulkUpdateDone = true;
            }), null);
            isRetransmit = false;
        }

        private void UpdateTypeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.AddedItems.Count > 0)
            {
                UpdateType selectedType = e.AddedItems[0] as UpdateType;

                if (selectedType != null)
                {
                    long updateTypeId = selectedType.ID;
                    bool IsCmsProcessRequired =
                        updateTypeId != (long)UpdateTypes.RemarksMemos &&
                        updateTypeId != (long)UpdateTypes.OfferMaster &&
                        updateTypeId != (long)UpdateTypes.Offer &&
                        updateTypeId != (long)UpdateTypes.OfferMasterDisclaimer &&
                        updateTypeId != (long)UpdateTypes.POSTerminalGroups &&
                        updateTypeId != (long)UpdateTypes.AwardType &&
                        updateTypeId != (long)UpdateTypes.PlayerAward &&
                        updateTypeId != (long)UpdateTypes.PlayerComps &&
                        updateTypeId != (long)UpdateTypes.BucketAdjustment;
                    CMSTransmittedProgressBar.Visibility = lblTransmitted.Visibility = IsCmsProcessRequired ? Visibility.Visible : Visibility.Hidden;
                    CMSTransmittedProgressLabel.Visibility = IsCmsProcessRequired ? Visibility.Visible : Visibility.Hidden;
                    CMSErrorProgressBar.Visibility = lblErrorProperty.Visibility = IsCmsProcessRequired ? Visibility.Visible : Visibility.Hidden;
                    CMSErrorProgressLabel.Visibility = IsCmsProcessRequired ? Visibility.Visible : Visibility.Hidden;

                }
            }
        }

        private void NewBulkUpdateRadioButton_Click(object sender, RoutedEventArgs e)
        {
            cboBatchID.Visibility = System.Windows.Visibility.Hidden;
            UpdateTypeComboBox.IsEnabled = true;
            BrowseCSVButton.IsEnabled = true;
            CSVFileTextBox.IsEnabled = true;
            ResetControls();
            ResetValue();
            UpdateTypeComboBox.SelectedIndex = 0;
        }

        private void PreviousBulkUpdateRadioButton_Click(object sender, RoutedEventArgs e)
        {
            ResetControls();
            ResetValue();
            cboBatchID.Visibility = System.Windows.Visibility.Visible;
            UpdateTypeComboBox.IsEnabled = false;
            BrowseCSVButton.IsEnabled = false;
            CSVFileTextBox.IsEnabled = false;
            LoadPreviousBulkUpdate();
        }

        private void cboBatchID_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            OnboardingRun selectBatch = cboBatchID.SelectedItem as OnboardingRun;
            if (selectBatch != null)
            {
                ResetControls();
                UpdateTypeComboBox.SelectedValue = BulkUpdateDAL.GetUpdateType(selectBatch.RunID);
                if (UpdateTypeComboBox.SelectedValue != null)
                {
                    long updateTypeId = (long)UpdateTypeComboBox.SelectedValue;
                    BeginBulkRollOutButton.Visibility = Visibility.Hidden;
                    if (updateTypeId == (long)UpdateTypes.Offer
                        || updateTypeId == (long)UpdateTypes.BucketAdjustment
                        || updateTypeId == (long)UpdateTypes.OfferMaster
                        || updateTypeId == (long)UpdateTypes.POSTerminalGroups)
                    {
                        BeginBulkRollOutButton.Visibility = Visibility.Visible;
                    }

                    BatchIdTextBox.Text = selectBatch.RunID.ToString();
                    CSVFileTextBox.Text = selectBatch.FileName;
                }
                else
                {
                    CSVFileTextBox.Text = "";
                }
            }
        }

        private void BtnReprocess_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(BatchIdTextBox.Text) && ATILoyaltyErrorProgressBar.Value > 0)
            {
                if (App.bulkUpdateDone)
                {
                    StartClockTimer();
                }
                long updateTypeId = (long)UpdateTypeComboBox.SelectedValue;
                _uploader.UploadIdList.Clear();
                //Update the status to R
                if (BulkUpdateDAL.UpdateStatusForReprocessretransmit(Convert.ToInt64(BatchIdTextBox.Text), UpdateTypeComboBox.Text.ToString(), 'X', 'R'))
                {
                    ApiHelper objApiHelper = new ApiHelper(App.UserIdForApi);
                    ReprocessRetransmitBulkUpdates requestMessage = new ReprocessRetransmitBulkUpdates { RunId = Convert.ToInt64(BatchIdTextBox.Text), PropertyId = App.UserDefaultPropId, UserId = App.CurrentUserID, IsReprocess = true };
                    switch (UpdateTypeComboBox.Text.ToString().ToUpper())
                    {
                        case "NCOA":
                            requestMessage.SendAddress = true;
                            break;
                        case "PHONE":
                            requestMessage.SendPhone = true;
                            break;
                        case "E-MAIL":
                            requestMessage.SendEmail = true;
                            break;
                        case "TIER":
                            requestMessage.SendTier = true;
                            break;
                    }
                    requestMessage.MassUpdateType = UpdateTypeComboBox.Text.ToString();
                    isReprocessSuceeded = (objApiHelper.PostPublisherMessageForReprocessRetransmit(requestMessage)) > 0;
                    BeginProcessATILoyalty(true, false);
                }
            }
        }

        private void BtnRetransmit_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(BatchIdTextBox.Text))
            {
                if (App.bulkUpdateDone)
                {
                    StartClockTimer();
                }
                isRetransmit = true;
                if (BulkUpdateDAL.UpdateStatusForReprocessretransmit(Convert.ToInt64(BatchIdTextBox.Text), UpdateTypeComboBox.Text.ToString(), 'Y', 'Z'))
                {
                    ApiHelper objApiHelper = new ApiHelper(App.UserIdForApi);
                    ReprocessRetransmitBulkUpdates requestMessage = new ReprocessRetransmitBulkUpdates { RunId = Convert.ToInt64(BatchIdTextBox.Text), PropertyId = App.UserDefaultPropId, UserId = App.CurrentUserID, IsRetransmit = true };
                    switch (UpdateTypeComboBox.Text.ToString().ToUpper())
                    {
                        case "NCOA":
                            requestMessage.SendAddress = true;
                            break;
                        case "PHONE":
                            requestMessage.SendPhone = true;
                            break;
                        case "E-MAIL":
                            requestMessage.SendEmail = true;
                            break;
                        case "TIER":
                            requestMessage.SendTier = true;
                            break;
                    }
                    requestMessage.MassUpdateType = UpdateTypeComboBox.Text.ToString();
                    isReprocessSuceeded = (objApiHelper.PostPublisherMessageForReprocessRetransmit(requestMessage)) > 0;
                    _uploader.UploadIdList.Clear();
                    BeginProcessATILoyalty(false, true);

                }

            }
        }

        private void BeginBulkRollOutButton_OnClick(object sender, RoutedEventArgs e)
        {
            if (UpdateTypeComboBox.SelectedItem == null)
            {
                errorString = Resource.UPDATETYPENOTFOUND;
                LoggingManager.WriteError(errorString);
                MessageBox.Show(App.MainWindow, errorString, Resource.ERROR);
                return;
            }

            string password = UserPasswordBox.Password;
            if (String.IsNullOrEmpty(password))
            {
                errorString = Resource.PASSWORDREQUIRED;
                LoggingManager.WriteError(errorString);
                MessageBox.Show(App.MainWindow, errorString, Resource.ERROR);
                return;
            }

            //Verify Password
            bool userAuthorized = AuthenticationDAL.AuthorizeUser(App.CurrentUserID, password, App.CurrentDomain);
            if (!userAuthorized)
            {
                errorString = Resource.INVALIDPASSWORD;
                LoggingManager.WriteError(errorString);
                MessageBox.Show(App.MainWindow, errorString, Resource.AUTHENTICATE);
                return;
            }

            OnboardingRun selectedBatch = cboBatchID.SelectedItem as OnboardingRun;
            if (selectedBatch != null)
            {
                ResetControls();
                BeginRollOut(selectedBatch.RunID);
            }
        }

        private void DownloadSample_Click(object sender, RoutedEventArgs e)
        {
            //Need to update sample file if we add/reomve any column from any excel file.
            if (UpdateTypeComboBox.SelectedItem == null)
            {
                errorString = Resource.PLEASESELECTUPDATETYPEBEFOREDOWNLOADING;
                LoggingManager.WriteError(errorString);
                MessageBox.Show(App.MainWindow, errorString, Resource.ERROR);
                return;
            }
            string fileName = SampleFileNames.NCOA;
            long updateTypeId = (long)UpdateTypeComboBox.SelectedValue;

            switch (updateTypeId)
            {
                case (long)UpdateTypes.NCOA:
                    fileName = SampleFileNames.NCOA;
                    break;
                case (long)UpdateTypes.Phone:
                    fileName = SampleFileNames.Phone;
                    break;
                case (long)UpdateTypes.Email:
                    fileName = SampleFileNames.Email;
                    break;
                case (long)UpdateTypes.Tier:
                    fileName = SampleFileNames.Tier;
                    break;
                case (long)UpdateTypes.RemarksMemos:
                    fileName = SampleFileNames.RemarksMemos;
                    break;
                case (long)UpdateTypes.AwardType:
                    fileName = SampleFileNames.AwardType;
                    break;
                case (long)UpdateTypes.PlayerAward:
                    fileName = SampleFileNames.PlayerAward;
                    break;
                case (long)UpdateTypes.PlayerComps:
                    fileName = SampleFileNames.PlayerComps;
                    break;
                case (long)UpdateTypes.PickXEntry:
                    fileName = SampleFileNames.PickXEntry;
                    break;
                case (long)UpdateTypes.BucketAwardBlackout:
                case (long)UpdateTypes.BucketAwardExcludedTimePeriod:
                    fileName = SampleFileNames.BucketAwardExcludedTimePeriod;
                    break;
                case (long)UpdateTypes.BucketAdjustment:
                    fileName = SampleFileNames.BucketAdjustment;
                    break;
                default:
                    fileName = SampleFileNames.NCOA;
                    break;
            }

            Microsoft.Win32.SaveFileDialog dlg = new Microsoft.Win32.SaveFileDialog();
            dlg.FileName = fileName;
            dlg.DefaultExt = XLSXEXTENSION;
            dlg.Filter = "XLSX Files (.xlsx)|*.xlsx";

            Nullable<bool> result = dlg.ShowDialog();
            if (result == true)
            {
                dlg.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                string remoteFilename = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + "/" + SampleFileName + "/" + fileName + XLSXEXTENSION;

                if (File.Exists(remoteFilename))
                {
                    using (WebClient client = new WebClient())
                    {
                        client.DownloadFile(remoteFilename, dlg.FileName);
                    }
                }
                else
                {
                    errorString = Resource.FILENOTAVAILABLEFORDOWNLOAD;
                    LoggingManager.WriteError(errorString);
                    MessageBox.Show(App.MainWindow, errorString, Resource.ERROR);
                    return;
                }
            }
        }

    }
}

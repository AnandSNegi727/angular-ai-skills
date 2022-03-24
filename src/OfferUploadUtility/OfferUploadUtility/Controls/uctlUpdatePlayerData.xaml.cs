using System;
using System.Threading;
using OfferUploadUtility.Common;
using System.Windows;
using System.Windows.Controls;
using OfferUploadUtility.DAL;
using OfferUploadUtility.Entities;
using OfferUploadUtility.Logging;
using System.Collections.Generic;

namespace OfferUploadUtility.Controls
{
    /// <summary>
    /// Interaction logic for UctlUpdatePlayerData.xaml - Step No 6
    /// </summary>
    /// <seealso cref="System.Windows.Controls.UserControl" />
    /// <seealso cref="System.Windows.Markup.IComponentConnector" />
    public partial class UctlUpdatePlayerData : UserControl
    {
        /// <summary>
        /// The progress thread
        /// </summary>
        Thread progressThread;
        /// <summary>
        /// Initializes a new instance of the <see cref="UctlUpdatePlayerData"/> class.
        /// </summary>
        public UctlUpdatePlayerData()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Handles the Click event of the btnCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var element = (UctlHome)BulkUploadUtlity.GetDescendantFromName(App.Current.MainWindow, "HomeControl");
                Dispatcher.Invoke(new Action(() => BulkUploadUtlity.Redirect(this, Constants.UcBulkUploadFinished)), null);
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("btnCancel_Click", "OfferUploadUtility.UctlUpdatePlayerData", ex.Message);
            }
        }

        /// <summary>
        /// Handles the OnLoaded event of the UctlUpdatePlayerData control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void UctlUpdatePlayerData_OnLoaded(object sender, RoutedEventArgs e)
        {
            try
            {
                if (App.IsNewUpload == false && App.RunId > 0)
                {
                    var Error = BulkUpdateDal.GetAllErrors(App.RunId);
                    if (Error != null && Error.Count > 0)
                        App.TotalCount = App.ProcessedCount = Error.Count;
                    BulkUpdateDal.ReprocessUploadByRunID(App.RunId);
                }

                //Show Uploaded Progress
                LBLRecordUploaded.Content = string.Format("{0} / {1}", Convert.ToString(App.ProcessedCount), Convert.ToString(App.ProcessedCount));
                double progress = 100;
                PbBarRecordUploaded.Value = progress;


                new Thread(() =>
                {
                    List<long> _uploadIdList = new List<long>();
                    if (App.UpdateType == "Offer Upload")
                    {
                        GetBatchProgress(App.RunId);
                        BulkUpdateDal.ProcessAll(App.RunId);
                        GetBatchProgress(App.RunId);
                    }
                    else if (App.UpdateType == "Player Upload")
                    {
                        #region Process Player Upload New
                        Dispatcher.Invoke(new Action(() =>
                        {
                            PbBarRecordProcesssed.IsIndeterminate = true;
                        }), null);

                        BulkUpdateDal.ProcessPlayerUploadUpdate(App.RunId);

                        Dispatcher.Invoke(new Action(() =>
                        {
                            PbBarRecordProcesssed.IsIndeterminate = false;
                        }), null);

                        GetBatchProgress(App.RunId);
                        #endregion
                    }

                    Dispatcher.Invoke(new Action(() => BulkUploadUtlity.Redirect(this, Constants.UcBulkUploadFinished)), null);
                }).Start();

                LoggingManager.WriteInfo("Step 6: Process all player data.");
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("UctlUpdatePlayerData_OnLoaded", "OfferUploadUtility.UctlUpdatePlayerData", ex.Message);
            }
        }

        /// <summary>
        /// Gets the batch progress.
        /// </summary>
        /// <param name="runId">The run identifier.</param>
        private void GetBatchProgress(Int64 runId)
        {
            try
            {
                //recheck:
                var progress1 = BulkUpdateDal.GetBatchProgress(runId);
                if (!App.IsNewUpload)
                {
                    progress1.ProcessedCount = App.TotalCount - progress1.OpenCount + progress1.ErrorCount;
                    progress1.TotalCount = App.TotalCount;
                }
                RefreshProgress(progress1, runId);
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("GetBatchProgress", "OfferUploadUtility.UctlUpdatePlayerData", ex.Message);
            }
        }

        /// <summary>
        /// Refreshes the progress.
        /// </summary>
        /// <param name="progress1">The progress1.</param>
        /// <param name="runId">The run identifier.</param>
        private void RefreshProgress(Progress progress1, long runId)
        {
            try
            {
                Progress progress3 = progress1;
                Dispatcher.Invoke(new Action(() =>
                {
                    var progress = progress3.TotalCount == 0 ? 0 : ((progress3.ProcessedCount * 100.0) / progress3.TotalCount);
                    PbBarRecordProcesssed.Value = progress;

                    LBLRecordProcesssed.Content = String.Format("{0} / {1}", progress3.ProcessedCount, progress3.TotalCount);
                }), null);

                Progress progress4 = progress1;
                Dispatcher.Invoke(new Action(() =>
                {
                    var progress = progress4.TotalCount == 0 ? 0 : ((progress4.OpenCount * 100.0) / progress4.TotalCount);
                    PbBarRecordOpened.Value = progress;

                    LBLRecordOpened.Content = String.Format("{0} / {1}", progress4.OpenCount, progress4.TotalCount);
                }), null);

                Progress progress5 = progress1;
                Dispatcher.Invoke(new Action(() =>
                {
                    var progress = progress5.TotalCount == 0 ? 0 : ((progress5.ErrorCount * 100.0) / progress5.TotalCount);
                    PbBarRecordError.Value = progress;

                    LBLRecordError.Content = String.Format("{0} / {1}", progress5.ErrorCount, progress5.TotalCount);
                }), null);
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("RefreshProgress", "OfferUploadUtility.UctlUpdatePlayerData", ex.Message);
            }
        }
    }
}

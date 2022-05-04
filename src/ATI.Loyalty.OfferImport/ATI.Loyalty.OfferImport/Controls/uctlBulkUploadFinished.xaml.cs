using System.Threading;
using System.Windows;
using System.Windows.Controls;
using ATI.Loyalty.OfferImport.Common;
using ATI.Loyalty.OfferImport.Entities;
using System;
using ATI.Loyalty.OfferImport.DAL;
using ATI.Loyalty.OfferImport.Logging;
using System.Globalization;
using ATI.Loyalty.Common.Data.Helper;

namespace ATI.Loyalty.OfferImport.Controls
{
    /// <summary>
    /// Interaction logic for uctlBulkUploadFinished.xaml
    /// </summary>
    public partial class UctlBulkUploadFinished : UserControl
    {
        public UctlBulkUploadFinished()
        {
            InitializeComponent();
        }

        private void btnFinish_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                App.LstError.Clear();
                App.RunId = 0;
                App.TotalCount = 0;
                App.UpdateTypeId = 0;
                App.ProcessedCount = 0;
                App.ProcessedSheetCount = 0;
                App.UpdateType = "";
                App.ExcelFilePath = "";
                App.ExcelFileName = "";
                App.BatchId = "";
                App.MResetEvent = new ManualResetEvent(false);
                App.IsNewUpload = false;
                App.IsUploadCancel = false;
                var element = (UctlHome)BulkUploadUtlity.GetDescendantFromName(App.Current.MainWindow, "HomeControl");
                element.Reset();
                BulkUploadUtlity.Redirect(element, Constants.UcHome);
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("btnFinish_Click", "ATI.Loyalty.OfferImport.UctlBulkUploadFinished", ex.Message);
            }
            LoggingManager.WriteInfo("*********** Finished **************");
        }

        private void ucBulkUploadFinished_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                var progress1 = BulkUpdateDal.GetBatchProgress(App.RunId);
                if (!App.IsNewUpload)
                {
                    progress1.ProcessedCount = App.TotalCount - progress1.OpenCount + progress1.ErrorCount;
                    progress1.TotalCount = App.TotalCount;
                }
                if (progress1.ErrorCount > 0)
                {
                    grdFinish.Visibility = System.Windows.Visibility.Collapsed;
                    grdViewError.Visibility = System.Windows.Visibility.Visible;
                    RefreshErrorProgress(progress1, App.RunId);
                }
                else
                {
                    grdFinish.Visibility = System.Windows.Visibility.Visible;
                    grdViewError.Visibility = System.Windows.Visibility.Collapsed;
                    RefreshFinishProgress(progress1, App.RunId);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("ucBulkUploadFinished_Loaded", "ATI.Loyalty.OfferImport.UctlBulkUploadFinished", ex.Message);
            }
        }

        private void RefreshFinishProgress(Progress progress1, long runId)
        {
            try
            {
                //Show Uplaoded Progress
                LBLRecordUploaded.Content = string.Format("{0} / {1}", Convert.ToString(App.ProcessedCount), Convert.ToString(App.ProcessedCount));
                double progress = 100;
                PbBarRecordUploaded.Value = progress;

                Progress progress3 = progress1;
                Dispatcher.Invoke(new Action(() =>
                {
                    var progre = progress3.TotalCount == 0 ? 0 : ((progress3.ProcessedCount * 100.0) / progress3.TotalCount);
                    PbBarRecordProcesssed.Value = progre;

                    LBLRecordProcesssed.Content = String.Format("{0} / {1}", progress3.ProcessedCount, progress3.TotalCount);
                }), null);

                Progress progress5 = progress1;
                Dispatcher.Invoke(new Action(() =>
                {
                    var progress2 = progress5.TotalCount == 0 ? 0 : ((progress5.ErrorCount * 100.0) / progress5.TotalCount);
                    PbBarRecordError.Value = progress2;

                    LBLRecordError.Content = String.Format("{0} / {1}", progress5.ErrorCount, progress5.TotalCount);
                }), null);
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("RefreshFinishProgress", "ATI.Loyalty.OfferImport.UctlBulkUploadFinished", ex.Message);
            }
        }

        private void RefreshErrorProgress(Progress progress1, long runId)
        {
            try
            {
                LBLERecordUploaded.Content = string.Format("{0} / {1}", Convert.ToString(App.ProcessedCount), Convert.ToString(App.TotalCount));
                double progress = App.TotalCount == 0 ? 0 : ((App.ProcessedCount * 100.0) / App.TotalCount);
                PbBarERecordUploaded.Value = progress;

                Progress progress5 = progress1;
                Dispatcher.Invoke(new Action(() =>
                {
                    var progress2 = progress5.TotalCount == 0 ? 0 : ((progress5.ErrorCount * 100.0) / progress5.TotalCount);
                    PbBarERecordError.Value = progress2;

                    LBLERecordError.Content = String.Format("{0} / {1}", progress5.ErrorCount, progress5.TotalCount);
                }), null);
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("RefreshErrorProgress", "ATI.Loyalty.OfferImport.UctlBulkUploadFinished", ex.Message);
            }
        }

        private void btnViewError_Click(object sender, RoutedEventArgs e)
        {
            try
            {								
                string objConfig = BulkUpdateDal.GetReportServerName("ReportServer");
				//BulkUploadUtlity.Redirect(this, Constants.UcViewError);
				string timeZone = TimeZoneHelper.GetTimeZoneAbbreviationByPropertyId(App.UserDefaultPropId);
				var cul= CultureInfo.CurrentCulture.Name;
				System.Diagnostics.Process.Start(objConfig + "/Pages/ReportViewer.aspx?%2fOfferReports%2fOfferUploadErrorReport&TransactionFrom=" + App.BatchStartDate + "&TransactionTo=" + App.BatchEndDate+  "&BatchID=" + App.RunId + "&TZ=" + timeZone + "&CUL=" + cul + "&rs:Command=Render");
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("btnViewError_Click", "ATI.Loyalty.OfferImport.UctlBulkUploadFinished", ex.Message);
            }
            LoggingManager.WriteInfo("Processed record view errors.");
        }		
	}
}

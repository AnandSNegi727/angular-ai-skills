using ATI.Loyalty.OfferImport.Common;
using System;
using System.Windows;
using System.Windows.Controls;
using ATI.Loyalty.OfferImport.DAL;
using ATI.Loyalty.OfferImport.Entities;
using ATI.Loyalty.OfferImport.Interfaces;
using ATI.Loyalty.OfferImport.Uploader;
using System.Data;
using ATI.Loyalty.OfferImport.Logging;
using System.Threading;
using ATI.Loyalty.OfferImport.Resources;

namespace ATI.Loyalty.OfferImport.Controls
{
    /// <summary>
    /// Interaction logic for UcRecordUpload.xaml - Step 5
    /// </summary>
    /// <seealso cref="System.Windows.Controls.UserControl" />
    /// <seealso cref="System.Windows.Markup.IComponentConnector" />
    public partial class UcRecordUpload : UserControl
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UcRecordUpload"/> class.
        /// </summary>
        public UcRecordUpload()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Handles the Click event of the ButtonCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void ButtonCancel_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                App.IsUploadCancel = true;
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("ButtonCancel_Click", "ATI.Loyalty.OfferImport.UcRecordUpload", ex.Message);
            }
        }

        /// <summary>
        /// Handles the Loaded event of the UcRecordUpload control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void UcRecordUpload_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                App.IsUploadCancel = false;
                if (App.RunId == 0)
                    App.RunId = BulkUpdateDal.CreateRun(App.ExcelFileName, App.UpdateTypeId, App.CurrentUserId, App.UserDefaultPropId);

                if (App.RunId <= 0)
                {
                    BulkUploadUtlity.ShowMessage(Resource.ErrorWhileCreatingBatchId);
                    LoggingManager.WriteInfo("Generate RunID Failed.");
                    return;
                }
                LoggingManager.WriteInfo(string.Format("RunID Generated: {0}", App.RunId));
                Dispatcher.Invoke(new Action(() =>
                {
                    var element = (UctlHome)BulkUploadUtlity.GetDescendantFromName(Application.Current.MainWindow, "HomeControl");
                    element.UpdateRunId(true);
                }), null);

                App.ProcessedCount = 0;

                App.MResetEvent.Reset();
                DataSet excelData = null;
                try
                {
                    excelData = BulkUploadUtlity.ExcelAsDataSet(App.ExcelFilePath);
                }
                catch { }

                bool isAllValidated = false;

                if (App.UpdateType == "Offer Upload")
                {
                    if (App.ApplicationMode == "Standard")
                    {
                        if ( excelData != null && excelData.Tables.Count < 7)
                        {
                            App.UploadErrorList.Add(new UploadError { Sheet = string.Empty, Line = string.Empty, ErrorMessage = Resource.PleaseUploadValidStandardSheet });
                            BulkUploadUtlity.Redirect(this, Constants.UcViewUploadError);
                            return;
                        }
                    }
                    else if (App.ApplicationMode == "Boyd")
                    {
                        if (excelData != null && excelData.Tables.Count < 8)
                        {
                            App.UploadErrorList.Add(new UploadError { Sheet = string.Empty, Line = string.Empty, ErrorMessage = Resource.PleaseUploadValidBoydSheet });
                            BulkUploadUtlity.Redirect(this, Constants.UcViewUploadError);
                            return;
                        }
                    }
                    if (excelData != null)
                    {
                        if (!excelData.Tables.Contains("Campaigns") || !excelData.Tables.Contains("Segments") || !excelData.Tables.Contains("Offers"))
                        {
                            App.UploadErrorList.Add(new UploadError { Sheet = string.Empty, Line = string.Empty, ErrorMessage = Resource.PleaseUploadValidSheet });
                            BulkUploadUtlity.Redirect(this, Constants.UcViewUploadError);
                            return;
                        }

                        int campaignRowcount = excelData.Tables["Campaigns"] != null ? GetDataTableWithoutEmptyRow(excelData.Tables["Campaigns"]).Rows.Count : 0;
                        int segmentRowcount = excelData.Tables["Segments"] != null ? GetDataTableWithoutEmptyRow(excelData.Tables["Segments"]).Rows.Count : 0;
                        int offerRowcount = excelData.Tables["Offers"] != null ? GetDataTableWithoutEmptyRow(excelData.Tables["Offers"]).Rows.Count : 0;

                        if (campaignRowcount == 0)
                        {
                            App.UploadErrorList.Add(new UploadError { Sheet = SheetName.Campaign, Line = string.Empty, ErrorMessage = Resource.CampaignSheetCannotBeUploadedWithoutData });
                        }
                        if (segmentRowcount == 0)
                        {
                            App.UploadErrorList.Add(new UploadError { Sheet = SheetName.Segment, Line = string.Empty, ErrorMessage = Resource.SegmentSheetCannotBeUploadedWithoutData });
                        }
                        if (offerRowcount == 0)
                        {
                            App.UploadErrorList.Add(new UploadError { Sheet = SheetName.Offer, Line = string.Empty, ErrorMessage = Resource.OffersSheetCannotBeUploadedWithoutData });
                        }

                        var duplicateCampaignsWithId = BulkUploadUtlity.FindDuplicateRows(SheetName.Campaign, true);
                        if (duplicateCampaignsWithId.Count > 0)
                        {
                            foreach (var camp in duplicateCampaignsWithId)
                            {
                                var errormsg = $"{Resource.ErrorIn} {SheetName.Campaign} {Resource.DuplicateCampaignNum} [ {camp} ]";
                                App.UploadErrorList.Add(new UploadError { Sheet = SheetName.Campaign, Line = string.Empty, ErrorMessage = errormsg });
                            }
                        }

                        var duplicateCampaigns = BulkUploadUtlity.FindDuplicateRows(SheetName.Campaign);
                        if (duplicateCampaigns.Count > 0)
                        {
                            foreach (var camp in duplicateCampaigns)
                            {
                                var errormsg = $"{Resource.ErrorIn} {SheetName.Campaign} {Resource.DuplicateCampaignName} [ {camp} ]";
                                App.UploadErrorList.Add(new UploadError { Sheet = SheetName.Campaign, Line = string.Empty, ErrorMessage = errormsg });
                            }
                        }

                        var duplicateOffersWithId = BulkUploadUtlity.FindDuplicateRows(SheetName.Offer, true);
                        if (duplicateOffersWithId.Count > 0)
                        {
                            foreach (var duplicate in duplicateOffersWithId)
                            {
                                var errormsg = $"{Resource.ErrorIn} {SheetName.Offer} {Resource.DuplicateOfferNum} [ {duplicate} ]";
                                App.UploadErrorList.Add(new UploadError { Sheet = SheetName.Offer, Line = string.Empty, ErrorMessage = errormsg });
                            }
                        }

                        var duplicateOffers = BulkUploadUtlity.FindDuplicateRows(SheetName.Offer);
                        if (duplicateOffers.Count > 0)
                        {
                            foreach (var duplicate in duplicateOffers)
                            {
                                var errormsg = $"{Resource.ErrorIn} {SheetName.Offer} {Resource.DuplicateOfferName} [ {duplicate} ]";
                                App.UploadErrorList.Add(new UploadError { Sheet = SheetName.Offer, Line = string.Empty, ErrorMessage = errormsg });
                            }
                        }

                        var getAllCampaigns = BulkUpdateDal.GetAllCampaignList();
                        foreach (Campaign campaign in getAllCampaigns)
                        {
                            var campaigns = excelData.Tables["Campaigns"].Rows;
                            foreach (var camp in campaigns)
                            {
                                var campaignCode = ((DataRow)camp).ItemArray[2];
                                if (campaign.CampaignCode == campaignCode.ToString())
                                {
                                    System.Windows.Forms.DialogResult result = System.Windows.Forms.MessageBox.Show($"{Resource.PossibleDupCampCode} {campaignCode} {Resource.WouldYouLikeToProceed}", Resource.Warning, System.Windows.Forms.MessageBoxButtons.YesNo);
                                    if (result == System.Windows.Forms.DialogResult.Yes)
                                    {
                                        isAllValidated = true;
                                    }
                                    else
                                    {
                                        var element = (UctlHome)BulkUploadUtlity.GetDescendantFromName(Application.Current.MainWindow, "HomeControl");
                                        element.Reset();
                                        BulkUploadUtlity.Redirect(this, Constants.UcHome);
                                        return;
                                    }
                                }
                            }
                        }

                        if (campaignRowcount != 0 && segmentRowcount != 0 && offerRowcount != 0 && duplicateCampaigns.Count == 0 && duplicateOffers.Count == 0)
                        {
                            foreach (DataTable dt in excelData.Tables)
                            {
                                if (dt.TableName == "Campaigns")
                                    ValidateUpload(dt, new CampaignUploader(), 0);
                                if (dt.TableName == "Segments")
                                    ValidateUpload(dt, new SegmentUploader(), 0);
                                if (dt.TableName == "Offers")
                                    ValidateUpload(dt, new OfferUploader(), 0);
                                if (dt.TableName == "Offer Excluded Time Period")
                                    ValidateUpload(dt, new OfferBlackoutUploader(), 0);
                                if (dt.TableName == "BCO Package")
                                    ValidateUpload(dt, new BCOPackageUploader(), 0);
                                if (dt.TableName == "Segment to Offer")
                                    ValidateUpload(dt, new SegmentToOfferUploader(), 0);
                                if (dt.TableName == "Players")
                                    ValidateUpload(dt, new PlayerUploader(), 0);
                                if (dt.TableName == "Player Barcode")
                                    ValidateUpload(dt, new PlayerBarcodeUploader(), 0);
                            }
                        }


                        isAllValidated = true;
                    }

                    if (excelData != null && isAllValidated)
                    {
                        if (App.UploadErrorList.Count > 0)
                        {
                            BulkUploadUtlity.Redirect(this, Constants.UcViewUploadError);
                        }
                        else
                        {
                            foreach (DataTable dt in excelData.Tables)
                            {
                                if (dt.TableName == "Campaigns")
                                    BeginUpload(dt, new CampaignUploader(), 0);
                                if (dt.TableName == "Segments")
                                    BeginUpload(dt, new SegmentUploader(), 0);
                                if (dt.TableName == "Offers")
                                    BeginUpload(dt, new OfferUploader(), 0);
                                if (dt.TableName == "Offer Excluded Time Period")
                                    BeginUpload(dt, new OfferBlackoutUploader(), 0);
                                if (dt.TableName == "BCO Package")
                                    BeginUpload(dt, new BCOPackageUploader(), 0);
                                if (dt.TableName == "Segment to Offer")
                                    BeginUpload(dt, new SegmentToOfferUploader(), 0);
                                if (dt.TableName == "Players")
                                    BeginUpload(dt, new PlayerUploader(), 0);
                                if (dt.TableName == "Player Barcode")
                                    BeginUpload(dt, new PlayerBarcodeUploader(), 0);
                            }
                        }

                    }
                }
                else if (App.UpdateType == "Player Upload")
                {
                    if (excelData != null && !excelData.Tables.Contains("Player Upload"))
                    {
                        App.UploadErrorList.Add(new UploadError { Sheet = string.Empty, Line = string.Empty, ErrorMessage = Resource.PleaseUploadValidSheet });
                        BulkUploadUtlity.Redirect(this, Constants.UcViewUploadError);
                        return;
                    }
                    int PlayerUpload = 0;
                    if(excelData != null)
                    {
                        PlayerUpload= excelData.Tables["Player Upload"] != null ? GetDataTableWithoutEmptyRow(excelData.Tables["Player Upload"]).Rows.Count : 0;
                    }

                    if (PlayerUpload == 0)
                    {
                        App.UploadErrorList.Add(new UploadError { Sheet = SheetName.PlayerUpload, Line = string.Empty, ErrorMessage = Resource.PleaseUploadSheetWithData });
                    }
                    if (PlayerUpload != 0 && excelData != null)
                    {
                        foreach (DataTable dt in excelData.Tables)
                        {
                            if (dt.TableName == "Player Upload")
                                ValidateUpload(dt, new PlayerUploaderNew(), 0);
                        }
                        isAllValidated = true;
                    }

                    if (App.UploadErrorList.Count > 0)
                    {
                        BulkUploadUtlity.Redirect(this, Constants.UcViewUploadError);
                    }
                    else if (excelData != null && isAllValidated)
                    {
                        foreach (DataTable dt in excelData.Tables)
                        {
                            if (dt.TableName == "Player Upload")
                                BeginUpload(dt, new PlayerUploaderNew(), 0);
                        }
                    }
                }
                App.BatchEndDate = System.DateTime.Now.Date.AddDays(1).ToString("M/d/yyyy");
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("UcRecordUpload_Loaded", "ATI.Loyalty.OfferImport.UcRecordUpload", ex.Message);
            }
        }

        /// <summary>
        /// Validates the upload.
        /// </summary>
        /// <param name="dt">The dt.</param>
        /// <param name="uploader">The uploader.</param>
        /// <param name="runId">The run identifier.</param>
        public void ValidateUpload(DataTable dt, IUploader uploader, long runId = 0)
        {
            try
            {
                uploader.ProgressUpdate += UploadProgressUpdate;
                uploader.UploadComplete += UploadProgressComplete;
                if (runId == 0)
                {
                    uploader.ValidateUpload(dt);
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("BeginUpload", "ATI.Loyalty.OfferImport.UcRecordUpload", ex.Message);
            }
        }

        /// <summary>
        /// Begins the upload.
        /// </summary>
        /// <param name="dt">The dt.</param>
        /// <param name="uploader">The uploader.</param>
        /// <param name="runId">The run identifier.</param>
        public void BeginUpload(DataTable dt, IUploader uploader, long runId = 0)
        {
            try
            {
                uploader.ProgressUpdate += UploadProgressUpdate;
                uploader.UploadComplete += UploadProgressComplete;

                if (runId == 0)
                {
                    uploader.BeginUpload(dt);
                }
                else
                {
                    uploader.ShowOldUpdate(runId, dt);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("BeginUpload", "ATI.Loyalty.OfferImport.UcRecordUpload", ex.Message);
            }
        }

        /// <summary>
        /// Uploads the progress complete.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void UploadProgressComplete(object sender, EventArgs e)
        {
            try
            {
                App.ProcessedSheetCount++;

                if (App.UpdateType == "Offer Upload")
                {
                    if (App.TotalSheetCount == App.ProcessedSheetCount)
                    {
                        Dispatcher.Invoke(new Action(() => BulkUploadUtlity.Redirect(this, Constants.UcUpdatePlayerData)), null);
                    }
                }
                else if (App.UpdateType == "Player Upload")
                {
                    if (App.TotalSheetCount_PlayerUpload == App.ProcessedSheetCount)
                    {
                        Dispatcher.Invoke(new Action(() => BulkUploadUtlity.Redirect(this, Constants.UcUpdatePlayerData)), null);
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("UploadProgressComplete", "ATI.Loyalty.OfferImport.UcRecordUpload", ex.Message);
            }
        }

        /// <summary>
        /// Uploads the progress update.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="args">The <see cref="ProgressEventArgs"/> instance containing the event data.</param>
        void UploadProgressUpdate(object sender, ProgressEventArgs args)
        {
            try
            {
                Dispatcher.Invoke(new Action(() =>
                {
                    var progress = args.TotalCount == 0 ? 0 : ((args.UploadCount * 100.0) / args.TotalCount);
                    UploadToLoyaltyProgressBar.Value = progress;

                    UploadProgressLabel.Content = String.Format("{0} / {1}", args.UploadCount, args.TotalCount);
                }), null);
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("UploadProgressUpdate", "ATI.Loyalty.OfferImport.UcRecordUpload", ex.Message);
            }
        }

        /// <summary>
        /// Gets the data table without empty row.
        /// </summary>
        /// <param name="dt">The dt.</param>
        /// <returns></returns>
        private DataTable GetDataTableWithoutEmptyRow(DataTable dt)
        {
            for (int i = dt.Rows.Count - 1; i >= 0; i--)
            {
                if (dt.Rows[i][1] == DBNull.Value)
                    dt.Rows[i].Delete();
            }
            dt.AcceptChanges();
            return dt;
        }
    }
}

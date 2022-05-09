using ATI.Loyalty.OfferImport.Common;
using ATI.Loyalty.OfferImport.DAL;
using ATI.Loyalty.OfferImport.Logging;
using System;
using System.Data;

namespace ATI.Loyalty.OfferImport.Uploader
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="ATI.Loyalty.OfferImport.Uploader.BaseUploader" />
    public class PlayerUploaderNew : BaseUploader
    {
        /// <summary>
        /// Begins the upload.
        /// </summary>
        /// <param name="dt">The dt.</param>
        public override void BeginUpload(DataTable dt)
        {
            base.BeginUpload(dt, Constants.UpdateTypesPlayers, UploadPlayer);
        }

        /// <summary>
        /// Uploads the player.
        /// </summary>
        protected void UploadPlayer()
        {
            lock (App.LockString)
            {
                App.TotalCount += DtExcelData.Rows.Count;
                App.ProcessedSheetCount++;
            }           
            App.ProcessedSheetCount = 0;
            App.MResetEvent.Set();

            try
            {
                LoggingManager.WriteInfo("Start - uploading player new data.");

                long totalUploaded = BulkUpdateDal.InsertPlayerUpload(App.RunId, DtExcelData);
                App.ProcessedCount = Int32.Parse(totalUploaded.ToString());
                UpdateProgress(App.ProcessedCount);

                LoggingManager.WriteInfo("End - uploaded player data.");
            }
            catch (Exception ex)
            {

                ErrorLoggerDal.ErrorLog("UploadPlayer", "ATI.Loyalty.OfferImport.PlayerUploader", ex.Message);
            }
        }

        /// <summary>
        /// Shows the old update.
        /// </summary>
        /// <param name="runId">The run identifier.</param>
        /// <param name="dt">The dt.</param>
        public override void ShowOldUpdate(long runId, DataTable dt)
        {
            try
            {
                base.ShowOldUpdate(runId, dt, Constants.UpdateTypesPlayers);
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("ShowOldUpdate", "ATI.Loyalty.OfferImport.PlayerUploaderNew", ex.Message);
            }
        }

        /// <summary>
        /// Validates the upload.
        /// </summary>
        /// <param name="dt">The dt.</param>
        public override void ValidateUpload(DataTable dt)
        {
            int rowIndex = 0;
            try
            {
                dt.Columns.Add("RowNo", typeof(int));
                LoggingManager.WriteInfo("Start - validating Player Upload data.");

                foreach (DataRow line in dt.Rows)
                {
                    if (App.IsUploadCancel)
                        break;
                    rowIndex++;
                    line["RowNo"] = rowIndex;

                    if (!BulkUploadUtlity.AreAllColumnsEmpty(line))
                    {
                        if (string.IsNullOrEmpty(Convert.ToString(line["Campaign ID"])))
                            BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesPlayerBarcode, rowIndex.ToString(), String.Format("Invalid Campaign ID"));

                        if (string.IsNullOrEmpty(Convert.ToString(line["Segment Name"])))
                            BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesPlayerBarcode, rowIndex.ToString(), String.Format("Invalid Segment Name"));

                        if (string.IsNullOrEmpty(Convert.ToString(line["Player ID"])))
                            BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesPlayerBarcode, rowIndex.ToString(), String.Format("Invalid Player ID"));

                    }
                    LoggingManager.WriteInfo("End - Validating Player Upload data.");
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("UploadCampaign", "ATI.Loyalty.OfferImport.PlayerUploaderNew", ex.Message);
            }
        }

                
    }
}

using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.OfferImport.Common;
using ATI.Loyalty.OfferImport.DAL;
using ATI.Loyalty.OfferImport.Entities;
using ATI.Loyalty.OfferImport.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.OfferImport.Uploader
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="ATI.Loyalty.OfferImport.Uploader.BaseUploader" />
    public class PlayerBarcodeUploader : BaseUploader
    {
        /// <summary>
        /// Begins the upload.
        /// </summary>
        /// <param name="dt">The dt.</param>
        public override void BeginUpload(DataTable dt)
        {
            base.BeginUpload(dt, Constants.UpdateTypesPlayerBarcode, UploadPlayerBarcode);
        }
        /// <summary>
        /// Uploads the player barcode.
        /// </summary>
        protected void UploadPlayerBarcode()
        {
            List<object> listPlayerBarcode = new List<object>();
            lock (App.LockString)
            {
                App.TotalCount += DtExcelData.Rows.Count;
                App.ProcessedSheetCount++;
            }
            App.MResetEvent.WaitOne();
            int rowIndex = -1;
            int rowCount = 0;
            try
            {
                LoggingManager.WriteInfo("Start - uploading Player barcode data.");
                foreach (DataRow line in DtExcelData.Rows)
                {
                    if (App.IsUploadCancel)
                        break;
                    rowIndex++;
                    rowCount++;
                    if (!BulkUploadUtlity.AreAllColumnsEmpty(line))
                    {
                        LoggingManager.WriteInfo(String.Format("Associated offers : {0} with barcode {1}", line["Associated Offers"], line["Barcode"]));
                        var barcode = new PlayerBarcode
                        {
                            RunId = App.RunId,
                            ProcessStatus = "O",
                            ProcessStatusDate = DateTime.Now,
                            CasinoNumber = Convert.ToString(line["Player ID"]),
                            OfferId = Convert.ToInt64(line["Associated Offers"]),
                            Barcode = Convert.ToString(line["Barcode"]),
                            CreatedBy = App.CurrentUserId,
                            CreatedDate = DateTime.Now,
                            RowNo = rowCount
                        };
                        listPlayerBarcode.Add(barcode);

                    }

                }
                if (!listPlayerBarcode.IsNullOrEmpty())
                {
                    long PlaybarcodeId = BulkUpdateDal.BulkUpload(listPlayerBarcode, GetPlayerOfferBarcodeDataTable(), "OFR.UC_BU_PlayerBarcode");
                    if (PlaybarcodeId <= 0)
                    {
                        App.ProcessedCount--;
                        App.LstError.Add(new ErrorLog { ErrorString = string.Format(Constants.PlayerBarcodeUploadErrorGeneric, Convert.ToString(rowIndex)) });
                    }

                    UploadIdList.Add(PlaybarcodeId);
                    lock (App.LockString)
                        App.ProcessedCount++;
                    UpdateProgress(App.ProcessedCount);
                }
                else
                {
                    LoggingManager.WriteInfo("No Offer Barcode to upload.");
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("UploadPlayerBarcode", "ATI.Loyalty.OfferImport.PlayerBarcodeUploader", ex.Message);
            }
        }

        private DataTable GetPlayerOfferBarcodeDataTable()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("RunId", typeof(long));
            dt.Columns.Add("ProcessStatus", typeof(char));
            dt.Columns.Add("ProcessStatusDate", typeof(DateTime));
            dt.Columns.Add("CasinoNumber", typeof(string));
            dt.Columns.Add("Barcode", typeof(string));
            dt.Columns.Add("OfferId", typeof(long));
            dt.Columns.Add("CreatedBy", typeof(string));
            dt.Columns.Add("CreatedDate", typeof(DateTime));
            dt.Columns.Add("RowNo", typeof(int));
            return dt;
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
                base.ShowOldUpdate(runId, dt, Constants.UpdateTypesPlayerBarcode);
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("ShowOldUpdate", "ATI.Loyalty.OfferImport.PlayerBarcodeUploader", ex.Message);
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
                LoggingManager.WriteInfo("Start - validating Player Barcode data.");

                if (!(dt.Columns.Contains("Player ID")))
                    BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesPlayerBarcode, rowIndex.ToString(), String.Format("[Player ID] Column is Required."));

                if (!(dt.Columns.Contains("Barcode")))
                    BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesPlayerBarcode, rowIndex.ToString(), String.Format("[Barcode] Column is Required."));

                if (!(dt.Columns.Contains("Associated Offers")))
                    BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesPlayerBarcode, rowIndex.ToString(), String.Format("[Associated Offers] Column is Required."));


                foreach (DataRow line in dt.Rows)
                {
                    if (App.IsUploadCancel)
                        break;
                    rowIndex++;

                    if (!BulkUploadUtlity.AreAllColumnsEmpty(line))
                    {
                        if (string.IsNullOrEmpty(Convert.ToString(line["Player ID"])) && !string.IsNullOrEmpty(Convert.ToString(line["Barcode"])))
                            BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesPlayerBarcode, rowIndex.ToString(), String.Format("Invalid Player ID"));

                        if (string.IsNullOrEmpty(Convert.ToString(line["Associated Offers"])) && !string.IsNullOrEmpty(Convert.ToString(line["Barcode"])))
                            BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesPlayerBarcode, rowIndex.ToString(), String.Format("Invalid Associated Offers"));

                    }
                    LoggingManager.WriteInfo("End - Validating Player Barcode data.");
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("ValidateUpload", "ATI.Loyalty.OfferImport.PlayerBarcodeUploader", ex.Message);
            }
        }
    }
}

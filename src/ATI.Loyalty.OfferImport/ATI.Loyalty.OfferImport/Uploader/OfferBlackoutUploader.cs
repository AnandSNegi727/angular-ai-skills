using ATI.Loyalty.OfferImport.Common;
using ATI.Loyalty.OfferImport.DAL;
using ATI.Loyalty.OfferImport.Entities;
using System;
using System.Data;
using ATI.Loyalty.OfferImport.Logging;
using System.Collections.Generic;
using ATI.Loyalty.Common.Shared.Utilities;

namespace ATI.Loyalty.OfferImport.Uploader
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="ATI.Loyalty.OfferImport.Uploader.BaseUploader" />
    public class OfferBlackoutUploader : BaseUploader
    {
        /// <summary>
        /// Begins the upload.
        /// </summary>
        /// <param name="dt">The dt.</param>
        public override void BeginUpload(DataTable dt)
        {
            base.BeginUpload(dt, Constants.UpdateTypesOfferBlackOut, UploadOfferBlackout);
        }
        private const string IsPrivate = "Is Private";

        /// <summary>
        /// Uploads the offer blackout.
        /// </summary>
        protected void UploadOfferBlackout()
        {
            List<object> listOfferBlackout = new List<object>();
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
                LoggingManager.WriteInfo("Start - uploading Excluded Time Period data.");
                foreach (DataRow line in DtExcelData.Rows)
                {
                    if (App.IsUploadCancel)
                        break;
                    rowIndex++;
                    rowCount++;
                    if (!BulkUploadUtlity.AreAllColumnsEmpty(line))
                    {
                        LoggingManager.WriteInfo(String.Format("Upload offer Excluded Time Period name : {0}", line["Excluded Time Period Name"]));
                        var offerBlackout = new OfferBlackout
                        {
                            RunId = App.RunId,
                            ProcessStatus = 'O',
                            ProcessStatusDate = DateTime.Now,
                            BlackoutName = Convert.ToString(line["Excluded Time Period Name"]),
                            BlackoutType = Convert.ToString(line["Excluded Time Period Type"]),
                            Status = Convert.ToString(line["Status"]),
                            AssociatedOffers = Convert.ToString(line["Associated Offers"]),
                            CreatedBy = App.CurrentUserId
                        };
                        #region Date & Time
                        DateTime dt = Convert.ToDateTime(Convert.ToDateTime(line["Start Date"]).ToShortDateString());
                        DateTime tt = Convert.ToDateTime(Convert.ToDateTime(line["Start Time"]));
                        offerBlackout.StartDate = dt.Add(tt.TimeOfDay);

                        dt = Convert.ToDateTime(Convert.ToDateTime(line["End Date"]).ToShortDateString());
                        tt = Convert.ToDateTime(Convert.ToDateTime(line["End Time"]));
                        offerBlackout.EndDate = dt.Add(tt.TimeOfDay);
                        offerBlackout.CreatedDate = DateTime.Now;
                        offerBlackout.RowNo = rowCount;
                        listOfferBlackout.Add(offerBlackout);
                        #endregion
                    }
                }
                if (!listOfferBlackout.IsNullOrEmpty())
                {
                    long offerBlackoutId = BulkUpdateDal.BulkUpload(listOfferBlackout, GetOfferBlackoutDataTable(), "OFR.UC_BU_OfferBlackout");
                    if (offerBlackoutId <= 0)
                    {
                        App.ProcessedCount--;
                        App.LstError.Add(new ErrorLog { ErrorString = string.Format(Constants.SegmentUploadErrorGeneric, Convert.ToString(rowIndex)) });
                    }

                    UploadIdList.Add(offerBlackoutId);
                    lock (App.LockString)
                        App.ProcessedCount++;
                    UpdateProgress(App.ProcessedCount);
                    LoggingManager.WriteInfo("End - uploaded Excluded Time Period data.");
                }
                else
                {
                    LoggingManager.WriteInfo("No Offer Excluded Time Periods to upload.");
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("UploadOfferBlackout", "ATI.Loyalty.OfferImport.OfferBlackoutUploader", ex.Message);
            }
        }
        private DataTable GetOfferBlackoutDataTable()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("RunId", typeof(long));
            dt.Columns.Add("ProcessStatus", typeof(char));
            dt.Columns.Add("ProcessStatusDate", typeof(DateTime));
            dt.Columns.Add("BlackoutType", typeof(string));
            dt.Columns.Add("BlackoutName", typeof(string));
            dt.Columns.Add("StartDate", typeof(string));
            dt.Columns.Add("EndDate", typeof(string));
            dt.Columns.Add("Status", typeof(string));
            dt.Columns.Add("AssociatedOffers", typeof(string));
            dt.Columns.Add("CreatedBy", typeof(string));
            dt.Columns.Add("CreatedDate", typeof(DateTime));
            dt.Columns.Add("RowNo", typeof(int));
            return dt;
        }
        /// <summary>
        /// Validates the specified line.
        /// </summary>
        /// <param name="line">The line.</param>
        /// <returns></returns>
        protected bool Validate(DataRow line)
        {
            try
            {
                DateTime value;
                if (!string.IsNullOrEmpty(Convert.ToString(line["Start Date"])) && !DateTime.TryParse(Convert.ToString(line["Start Date"]), out value))
                {
                    BulkUploadUtlity.ShowMessage(Constants.OfferBlackOutUploadError);
                    return false;
                }
                if (!string.IsNullOrEmpty(Convert.ToString(line["Start Time"])) && !DateTime.TryParse(Convert.ToString(line["Start Time"]), out value))
                {
                    BulkUploadUtlity.ShowMessage(Constants.OfferBlackOutUploadError);
                    return false;
                }
                if (!string.IsNullOrEmpty(Convert.ToString(line["End Date"])) && !DateTime.TryParse(Convert.ToString(line["End Date"]), out value))
                {
                    BulkUploadUtlity.ShowMessage(Constants.OfferBlackOutUploadError);
                    return false;
                }
                if (!string.IsNullOrEmpty(Convert.ToString(line["End Time"])) && !DateTime.TryParse(Convert.ToString(line["End Time"]), out value))
                {
                    BulkUploadUtlity.ShowMessage(Constants.OfferBlackOutUploadError);
                    return false;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("Validate", "ATI.Loyalty.OfferImport.OfferBlackoutUploader", ex.Message);
            }
            return true;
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
                base.ShowOldUpdate(runId, dt, Constants.UpdateTypesOfferBlackOut);
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("ShowOldUpdate", "ATI.Loyalty.OfferImport.OfferBlackoutUploader", ex.Message);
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
                LoggingManager.WriteInfo("Start - validating Offer Excluded Time Period data.");

                if (!(dt.Columns.Contains("Excluded Time Period Type")))
                    BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOfferBlackOut, rowIndex.ToString(), String.Format("[Excluded Time Period] Type Column is Required."));

                if (!(dt.Columns.Contains("Excluded Time Period Name")))
                    BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOfferBlackOut, rowIndex.ToString(), String.Format("[Excluded Time Period Name] Column is Required."));

                if (!(dt.Columns.Contains("Start Date")))
                    BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOfferBlackOut, rowIndex.ToString(), String.Format("[Start Date] Column is Required."));

                if (!(dt.Columns.Contains("Start Time")))
                    BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOfferBlackOut, rowIndex.ToString(), String.Format("[Start Time] Column is Required."));

                if (!(dt.Columns.Contains("End Date")))
                    BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOfferBlackOut, rowIndex.ToString(), String.Format("[End Date] Column is Required."));

                if (!(dt.Columns.Contains("End Time")))
                    BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOfferBlackOut, rowIndex.ToString(), String.Format("[End Time] Column is Required."));

                if (!(dt.Columns.Contains("Status")))
                    BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOfferBlackOut, rowIndex.ToString(), String.Format("[Status] Column is Required."));

                if (!(dt.Columns.Contains("Associated Offers")))
                    BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOfferBlackOut, rowIndex.ToString(), String.Format("[Associated Offers] Column is Required."));
                List<string> objOfferList = new List<string>();
                Dictionary<string, bool> dicOfferType = new Dictionary<string, bool>();
                DataTable dtOffers = null;
                dtOffers = App.SheetDataSet.Tables["Offers"];
                if (dtOffers != null)
                {
                    foreach (DataRow row in dtOffers.Rows)
                    {
                        dicOfferType.Add(row[0].ToString(), SafeDataUtil.SafeBool((string)row[IsPrivate]));
                    }
                }
                foreach (DataRow line in dt.Rows)
                {
                    if (App.IsUploadCancel)
                        break;
                    rowIndex++;

                    if (!BulkUploadUtlity.AreAllColumnsEmpty(line))
                    {
                        if (!string.IsNullOrEmpty(Convert.ToString(line["Start Date"])) && !BulkUploadUtlity.IsValidDateTime(Convert.ToString(line["Start Date"])))                        
                            BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOfferBlackOut, rowIndex.ToString(), String.Format("Invalid Start Date"));
                        
                        if (!string.IsNullOrEmpty(Convert.ToString(line["Start Time"])) && !BulkUploadUtlity.IsValidDateTime(Convert.ToString(line["Start Time"])))                        
                            BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOfferBlackOut, rowIndex.ToString(), String.Format("Invalid Start Time"));
                        
                        if (!string.IsNullOrEmpty(Convert.ToString(line["End Date"])) && !BulkUploadUtlity.IsValidDateTime(Convert.ToString(line["End Date"])))                        
                            BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOfferBlackOut, rowIndex.ToString(), String.Format("Invalid End Date"));
                        
                        if (!string.IsNullOrEmpty(Convert.ToString(line["End Time"])) && !BulkUploadUtlity.IsValidDateTime(Convert.ToString(line["End Time"])))                        
                            BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOfferBlackOut, rowIndex.ToString(), String.Format("Invalid End Time"));
                        
                        if (string.IsNullOrEmpty(Convert.ToString(line["Associated Offers"])))                       
                            BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOfferBlackOut, rowIndex.ToString(), String.Format("Invalid Associated Offers."));

                        if (!string.IsNullOrEmpty(Convert.ToString(line["Associated Offers"])))
                        {
                            var associatedIDs = Convert.ToString(line["Associated Offers"]);
                            if (!BulkUploadUtlity.ValidateAssociatedIDs(associatedIDs, dicOfferType))
                            {
                                BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOfferBlackOut, rowIndex.ToString(), String.Format("Invalid Associated Offer IDs."));
                            }

                        }  
                    }
                    LoggingManager.WriteInfo("End - validating Offer Excluded Time Period data.");
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("ValidateUpload", "ATI.Loyalty.OfferImport.OfferBlackoutUploader", ex.Message);
            }
        }

    }
}

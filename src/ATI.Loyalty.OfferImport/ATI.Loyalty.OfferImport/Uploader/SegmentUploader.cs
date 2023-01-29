using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.OfferImport.Common;
using ATI.Loyalty.OfferImport.DAL;
using ATI.Loyalty.OfferImport.Entities;
using ATI.Loyalty.OfferImport.Logging;
using System;
using System.Collections.Generic;
using System.Data;

namespace ATI.Loyalty.OfferImport.Uploader
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="ATI.Loyalty.OfferImport.Uploader.BaseUploader" />
    public class SegmentUploader : BaseUploader
    {
        /// <summary>
        /// Begins the upload.
        /// </summary>
        /// <param name="dt">The dt.</param>
        public override void BeginUpload(DataTable dt)
        {
            base.BeginUpload(dt, Constants.UpdateTypesSegments, UploadSegment);
        }

        const string  campaignIdCol = "Campaign #";
        /// <summary>
        /// Uploads the segment.
        /// </summary>
        protected void UploadSegment()
        {
            List<object> listSegments = new List<object>();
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
                LoggingManager.WriteInfo("Start - uploading segment data.");
                foreach (DataRow line in DtExcelData.Rows)
                {
                    if (App.IsUploadCancel)
                        break;
                    rowIndex++;
                    rowCount++;
                    if (!BulkUploadUtlity.AreAllColumnsEmpty(line))
                    {

                        LoggingManager.WriteInfo(String.Format("Segment name : {0}", line["Segment Name"]));
                        var segment = new Segments
                        {
                            SegmentName = Convert.ToString(line["Segment Name"]),
                            Active = '1',
                            AssociatedCampaign = Convert.ToString(line["Associated Campaign #"]),
                            RowNo = rowCount,
                            CreatedBy = App.CurrentUserId,
                            CreatedDate = DateTime.Now,
                            RunId = App.RunId,
                            ProcessStatus = 'O',
                            ProcessStatusDate = DateTime.Now
                        };
                        listSegments.Add(segment);
                        //long patronSegmentId = BulkUpdateDal.InsertSegment(App.RunId, segmentName, status, assCampaign, App.CurrentUserId, rowCount);
                    }
                }
                if (!listSegments.IsNullOrEmpty())
                {
                    long patronSegmentId = BulkUpdateDal.BulkUpload(listSegments, GetDataTable(), "OFR.UC_BU_Segment");
                    if (patronSegmentId <= 0)
                    {
                        App.ProcessedCount--;
                        App.LstError.Add(new ErrorLog { ErrorString = string.Format(Constants.SegmentUploadErrorGeneric, Convert.ToString(rowIndex)) });
                    }

                    UploadIdList.Add(patronSegmentId);
                    lock (App.LockString)
                        App.ProcessedCount++;
                    UpdateProgress(App.ProcessedCount);
                    LoggingManager.WriteInfo("End - uploaded segment data.");
                }
                else
                {
                    LoggingManager.WriteInfo("No Segments to upload.");
                }
            }
            catch (Exception ex)
            {
                // App.LstError.Add(new ErrorLog { ErrorString = string.Format(Constants.SegmentUploadError, Convert.ToString(rowIndex), ex.Message) });
                ErrorLoggerDal.ErrorLog("UploadSegment", "ATI.Loyalty.OfferImport.SegmentUploader", ex.Message);
            }
        }

        private DataTable GetDataTable()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("RunId", typeof(long));
            dt.Columns.Add("ProcessStatus", typeof(char));
            dt.Columns.Add("ProcessStatusDate", typeof(DateTime));
            dt.Columns.Add("SegmentName", typeof(string));
            dt.Columns.Add("AssociatedCampaign", typeof(string));
            dt.Columns.Add("Active", typeof(char));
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
                base.ShowOldUpdate(runId, dt, Constants.UpdateTypesSegments);
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("ShowOldUpdate", "ATI.Loyalty.OfferImport.SegmentUploader", ex.Message);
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
                LoggingManager.WriteInfo("Start - validating Segment data.");

                if (!(dt.Columns.Contains("Segment Name")))
                    BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesSegments, rowIndex.ToString(), String.Format("[Segment Name] is Required."));

                if (!(dt.Columns.Contains("Associated Campaign #")))
                    BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesSegments, rowIndex.ToString(), String.Format("[Associated Campaign #] is Required."));
                DataTable dtSgmentToOffer = null;
                dtSgmentToOffer = App.SheetDataSet.Tables["Campaigns"];
                Dictionary<string, bool> dicCampaigns = new Dictionary<string, bool>();

                if (dtSgmentToOffer != null)
                {
                    foreach (DataRow row in dtSgmentToOffer.Rows)
                    {
                        dicCampaigns.Add(row[campaignIdCol].ToString(), true);
                    }
                }

                foreach (DataRow line in dt.Rows)
                {
                    if (App.IsUploadCancel)
                        break;
                    rowIndex++;

                    if (!BulkUploadUtlity.AreAllColumnsEmpty(line))
                    {
                        if (string.IsNullOrEmpty(Convert.ToString(line["Segment Name"])))
                            BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesSegments, rowIndex.ToString(), String.Format("Segment Name is Required."));

                        if (string.IsNullOrEmpty(Convert.ToString(line["Associated Campaign #"])))
                            BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesSegments, rowIndex.ToString(), String.Format("Associated Campaign ID is required."));

                        if (!string.IsNullOrEmpty(Convert.ToString(line["Associated Campaign #"])))
                        {
                            var associatedIDs = Convert.ToString(line["Associated Campaign #"]);
                            if (!BulkUploadUtlity.ValidateAssociatedIDs(associatedIDs, dicCampaigns))
                            {
                                BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesSegments, rowIndex.ToString(), String.Format("Invalid Associated Campaign IDs."));
                            }
                        }
                    }
                    LoggingManager.WriteInfo("End - validating Segment data.");
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("ValidateUpload", "ATI.Loyalty.OfferImport.SegmentUploader", ex.Message);
            }
        }
    }
}

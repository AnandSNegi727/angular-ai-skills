using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.OfferImport.Common;
using ATI.Loyalty.OfferImport.DAL;
using ATI.Loyalty.OfferImport.Entities;
using ATI.Loyalty.OfferImport.Logging;
using ATI.Loyalty.OfferImport.Resources;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace ATI.Loyalty.OfferImport.Uploader
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="ATI.Loyalty.OfferImport.Uploader.BaseUploader" />
    public class SegmentToOfferUploader : BaseUploader
    {
		#region Variables
		private const string SEGMENT_NAME = "Segment Name";
        private const string ASSOCIATED_OFFER = "Associated Offers";
        #endregion

        /// <summary>
        /// Begins the upload.
        /// </summary>
        /// <param name="dt">The dt.</param>
        public override void BeginUpload(DataTable dt)
        {
            base.BeginUpload(dt, Constants.UpdateTypesSegmentToOffer, UploadSegmentToOffer);
        }

        /// <summary>
        /// Uploads the segment to offer.
        /// </summary>
        protected void UploadSegmentToOffer()
        {
            List<object> listSegmentToOffer = new List<object>();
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
                LoggingManager.WriteInfo("Start - uploading segment to offer data.");
                foreach (DataRow line in DtExcelData.Rows)
                {
                    if (App.IsUploadCancel)
                        break;
                    rowIndex++;
                    rowCount++;
                    if (!BulkUploadUtlity.AreAllColumnsEmpty(line))
                    {
                        LoggingManager.WriteInfo(String.Format("Associated offers : {0}", line[ASSOCIATED_OFFER]));
                        var segmentOffer = new SegmentOffer
                        {
                            RunId = App.RunId,
                            Segment = Convert.ToString(line[SEGMENT_NAME]),
                            AssociatedOffers = Convert.ToString(line[ASSOCIATED_OFFER]),
                            CreatedBy = App.CurrentUserId,
                            ProcessStatus = "O",
                            ProcessStatusDate = DateTime.Now,
                            CreatedDate = DateTime.Now,
                            RowNo = rowCount
                        };
                        listSegmentToOffer.Add(segmentOffer);
                    }
                }
                if (!listSegmentToOffer.IsNullOrEmpty())
                {
                    long segmentOfferId = BulkUpdateDal.BulkUpload(listSegmentToOffer, GetSegmentToOfferTable(), "OFR.UC_BU_SegmentOffer");
                    if (segmentOfferId <= 0)
                    {
                        App.ProcessedCount--;
                        App.LstError.Add(new ErrorLog { ErrorString = string.Format(Constants.SegmentToOfferUploadErrorGeneric, Convert.ToString(rowIndex)) });
                    }

                    UploadIdList.Add(segmentOfferId);
                    lock (App.LockString)
                        App.ProcessedCount++;
                    UpdateProgress(App.ProcessedCount);
                    LoggingManager.WriteInfo("End - segment to offer data.");
                }
                else
                {
                    LoggingManager.WriteInfo("No Segment to Offers to upload.");
                }
            }
            catch (Exception ex)
            {
                // App.LstError.Add(new ErrorLog { ErrorString = string.Format(Constants.SegmentToOfferUploadError, Convert.ToString(rowIndex), ex.Message) });
                ErrorLoggerDal.ErrorLog("UploadSegmentToOffer", "ATI.Loyalty.OfferImport.SegmentToOfferUploader", ex.Message);
            }
        }
        private DataTable GetSegmentToOfferTable()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("RunId", typeof(long));
            dt.Columns.Add("ProcessStatus", typeof(char));
            dt.Columns.Add("ProcessStatusDate", typeof(DateTime));
            dt.Columns.Add("Segment", typeof(string));
            dt.Columns.Add("AssociatedOffers", typeof(string));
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
                base.ShowOldUpdate(runId, dt, Constants.UpdateTypesSegmentToOffer);
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("ShowOldUpdate", "ATI.Loyalty.OfferImport.SegmentToOfferUploader", ex.Message);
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
                LoggingManager.WriteInfo("Start - validating Segment To Offer data.");

                if (!(dt.Columns.Contains(SEGMENT_NAME)))
                    BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesSegmentToOffer, rowIndex.ToString(), $"[{SEGMENT_NAME} {Resource.ColumnIsRequired}]");

                if (!(dt.Columns.Contains(ASSOCIATED_OFFER)))
                    BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesSegmentToOffer, rowIndex.ToString(), $"[{ASSOCIATED_OFFER}] {Resource.ColumnIsRequired}");

               List<string> objOfferList = new List<string>();
               foreach (DataRow line in dt.Rows)
                {
                    string ofrID = Convert.ToString(line[ASSOCIATED_OFFER]);
                    string[] obj = ofrID.Split(';');
                    objOfferList.AddRange(obj);

                    if (App.IsUploadCancel)
                        break;
                    rowIndex++;

                    if (!BulkUploadUtlity.AreAllColumnsEmpty(line))
                    {
                        if (string.IsNullOrEmpty(Convert.ToString(line[ASSOCIATED_OFFER])))
                            BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesSegmentToOffer, rowIndex.ToString(), String.Format("Invalid Associated Offers."));

                        if (!string.IsNullOrEmpty(Convert.ToString(line[ASSOCIATED_OFFER])))
                        {
                            var associatedIDs = Convert.ToString(line[ASSOCIATED_OFFER]);
                            if (!BulkUploadUtlity.ValidateAssociatedIDs(associatedIDs, SheetName.Offer))
                            {
                                BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesSegmentToOffer, rowIndex.ToString(), String.Format("Invalid Associated Offer IDs " + associatedIDs + "."));
                            }

                        }
                    }                    
                    LoggingManager.WriteInfo("End - validating Segment To Offer data.");
                }

				// Raise error for private and not private should clubbed.
				var offerIDsByGroupBySegment = dt.AsEnumerable()
							   .GroupBy(x => x.Field<string>(SEGMENT_NAME))
							   .Select(y => new
							   {
								   AssociatedOffers = String.Join(";", y.Select(z =>  Convert.ToString(z.Field<double>(ASSOCIATED_OFFER)))),
								   SegmentName = y.Key
							   }).ToList();

				if (offerIDsByGroupBySegment != null)
				{
					foreach (var items in offerIDsByGroupBySegment)
					{
						if (!BulkUploadUtlity.ChkPrivateNonPrivateOffer(items.AssociatedOffers))						
							BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesSegmentToOffer, $"{items.SegmentName}: {Resource.CLUBBEDERRORMSG}");						
					}
                }

				DataTable dtOffers = App.SheetDataSet.Tables["Offers"];
                objOfferList.Remove("");
                foreach (DataRow item in dtOffers.Rows)
                {
                    string strOfferID = Convert.ToString(item["Offer #"]);
                    if (strOfferID != "" && !objOfferList.Contains(strOfferID))
                    {
                        BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), String.Format("Offer Id " + strOfferID + " does not belong to any segment"));
                    }
                }            
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("ValidateUpload", "ATI.Loyalty.OfferImport.SegmentToOFferUploader", ex.Message);
            }
        }
    }
}

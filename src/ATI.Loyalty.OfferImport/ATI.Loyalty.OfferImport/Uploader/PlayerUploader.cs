using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.OfferImport.Common;
using ATI.Loyalty.OfferImport.DAL;
using ATI.Loyalty.OfferImport.Entities;
using ATI.Loyalty.OfferImport.Logging;
using ATI.Loyalty.OfferImport.Resources;
using System;
using System.Collections.Generic;
using System.Data;

namespace ATI.Loyalty.OfferImport.Uploader
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="ATI.Loyalty.OfferImport.Uploader.BaseUploader" />
    public class PlayerUploader : BaseUploader
    {

        #region Constants Variable
        private const string SEGMENT_NAME = "Segment Name";
        private const string PLAYER_ID = "Player ID";
        #endregion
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
            List<object> listPlayerOffers = new List<object>();
            lock (App.LockString)
            {
                App.TotalCount += DtExcelData.Rows.Count;
                App.ProcessedSheetCount++;
            }
            while (true)
            {
                if (App.ProcessedSheetCount == App.TotalSheetCount)
                    break;
            }
            App.ProcessedSheetCount = 0;
            App.MResetEvent.Set();
            int rowIndex = -1;
            int rowCount = 0;
            try
            {
                LoggingManager.WriteInfo("Start - uploading player data.");
                foreach (DataRow line in DtExcelData.Rows)
                {
                    if (App.IsUploadCancel)
                        break;
                    rowIndex++;
                    rowCount++;
                    if (!BulkUploadUtlity.AreAllColumnsEmpty(line))
                    {
                        LoggingManager.WriteInfo(String.Format("Player id : {0}", line["Player ID"]));
                        var playersInfo = new PlayersInfo
                        {
                            RunId = App.RunId,
                            ProcessStatus = "O",
                            ProcessStatusDate = DateTime.Now,
                            Segment = Convert.ToString(line["Segment Name"]),
                            CasinoNumber = Convert.ToString(line["Player ID"]),
                            CreatedBy = App.CurrentUserId,
                            CreatedDate = DateTime.Now,
                            RowNo = rowCount,
                            PropertyID = App.UserDefaultPropId
                        };
                        listPlayerOffers.Add(playersInfo);
                    }
                }
                if (!listPlayerOffers.IsNullOrEmpty())
                {
                    long playerOfferId = BulkUpdateDal.BulkUpload(listPlayerOffers, GetPlayerOfferDataTable(), "OFR.UC_BU_Players");
                    if (playerOfferId <= 0)
                    {
                        App.ProcessedCount--;
                        App.LstError.Add(new ErrorLog { ErrorString = string.Format(Constants.PlayerUploadErrorGeneric, Convert.ToString(rowIndex)) });
                    }

                    UploadIdList.Add(playerOfferId);
                    lock (App.LockString)
                        App.ProcessedCount++;
                    UpdateProgress(App.ProcessedCount);
                    LoggingManager.WriteInfo("End - uploaded player data.");
                }
                else
                {
                    LoggingManager.WriteInfo("No Players to upload.");
                }
            }
            catch (Exception ex)
            {
                // App.LstError.Add(new ErrorLog { ErrorString = string.Format(Constants.PlayerUploadError, Convert.ToString(rowIndex), ex.Message) });
                ErrorLoggerDal.ErrorLog("UploadPlayer", "ATI.Loyalty.OfferImport.PlayerUploader", ex.Message);
            }
        }
        private DataTable GetPlayerOfferDataTable()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("RunId", typeof(long));
            dt.Columns.Add("ProcessStatus", typeof(char));
            dt.Columns.Add("ProcessStatusDate", typeof(DateTime));
            dt.Columns.Add("Segment", typeof(string));
            dt.Columns.Add("CasinoNumber", typeof(string));
            dt.Columns.Add("CreatedBy", typeof(string));
            dt.Columns.Add("CreatedDate", typeof(DateTime));
            dt.Columns.Add("RowNo", typeof(int));
            dt.Columns.Add("PropertyID", typeof(long));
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
                base.ShowOldUpdate(runId, dt, Constants.UpdateTypesPlayers);
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("ShowOldUpdate", "ATI.Loyalty.OfferImport.PlayerUploader", ex.Message);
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
                LoggingManager.WriteInfo("Start - validating Player data.");

                if (!(dt.Columns.Contains(SEGMENT_NAME)))
                    BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesPlayers, rowIndex.ToString(), $"{SEGMENT_NAME} {Resource.ColumnIsRequired}");

                if (!(dt.Columns.Contains(PLAYER_ID)))
                    BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesPlayers, rowIndex.ToString(), $"{PLAYER_ID} {Resource.ColumnIsRequired}");

                foreach (DataRow line in dt.Rows)
                {
                    if (App.IsUploadCancel)
                        break;
                    rowIndex++;

                    if (!BulkUploadUtlity.AreAllColumnsEmpty(line))
                    {
                        string segmentName = Convert.ToString(line[SEGMENT_NAME]);
                        string playerId = Convert.ToString(line[PLAYER_ID]);

                        if (string.IsNullOrWhiteSpace(segmentName))
                            BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesPlayers, rowIndex.ToString(), $"{SEGMENT_NAME} {Resource.IsRequired}");
                        if (string.IsNullOrWhiteSpace(playerId))
                            BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesPlayers, rowIndex.ToString(), $"{PLAYER_ID} {Resource.IsRequired}");

                    }
                    LoggingManager.WriteInfo("End - validating Player data.");
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("ValidateUpload", "ATI.Loyalty.OfferImport.PlayerUploader", ex.Message);
            }
        }
    }
}

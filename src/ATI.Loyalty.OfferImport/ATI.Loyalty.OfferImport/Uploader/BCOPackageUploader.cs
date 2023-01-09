using ATI.Loyalty.OfferImport.Common;
using ATI.Loyalty.OfferImport.DAL;
using ATI.Loyalty.OfferImport.Entities;
using System;
using System.Data;
using ATI.Loyalty.OfferImport.Logging;
using ATI.Loyalty.OfferImport.Resources;
using System.Collections.Generic;

namespace ATI.Loyalty.OfferImport.Uploader
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="ATI.Loyalty.OfferImport.Uploader.BaseUploader" />
    public class BCOPackageUploader : BaseUploader
    {
        /// <summary>
        /// Begins the upload.
        /// </summary>
        /// <param name="dt">The dt.</param>
        public override void BeginUpload(DataTable dt)
        {
            base.BeginUpload(dt, Constants.UpdateTypesBcoPackage, BcoPackage);
        }
       
        const string campaignIdCol = "Campaign #";

        /// <summary>
        /// Bcoes the package.
        /// </summary>
        protected void BcoPackage()
        {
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
                LoggingManager.WriteInfo("Start - uploading BCO package data.");
                foreach (DataRow line in DtExcelData.Rows)
                {
                    if (App.IsUploadCancel)
                        break;
                    rowIndex++;
                    rowCount++;
                    if (!BulkUploadUtlity.AreAllColumnsEmpty(line))
                    {

                        LoggingManager.WriteInfo(String.Format("BCO package name : {0}", line["Name"]));
                        BcoPackage bcoPackage = new BcoPackage();
                        bcoPackage.RunId = App.RunId;
                        bcoPackage.Name = Convert.ToString(line["Name"]);
                        bcoPackage.StartDate = line["Start Date"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(line["Start Date"]);
                        bcoPackage.EndDate = line["End Date"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(line["End Date"]);
                        bcoPackage.DisplayStartDate = line["Display Start Date"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(line["Display Start Date"]);
                        bcoPackage.DisplayEndDate = line["Display End Date"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(line["Display End Date"]);
                        bcoPackage.Description = Convert.ToString(line["Description"]);
                        bcoPackage.Disclaimer = Convert.ToString(line["Disclaimer"]);
                        bcoPackage.FriendlyDate = Convert.ToString(line["Friendly Date"]);
                        bcoPackage.AssociatedCampaigns = Convert.ToString(line["Associated Campaigns"]);
                        bcoPackage.CreatedBy = App.CurrentUserId;

                        long bcoPackageId = BulkUpdateDal.InsertBcoPackage(bcoPackage, rowCount);
                        if (bcoPackageId <= 0)
                        {
                            App.ProcessedCount--;
                            App.LstError.Add(new ErrorLog { ErrorString = string.Format(Constants.BcoPackageUploadErrorGeneric, Convert.ToString(rowIndex)) });
                        }

                        UploadIdList.Add(bcoPackageId);
                        lock (App.LockString)
                            App.ProcessedCount++;
                        UpdateProgress(App.ProcessedCount);
                    }
                }

                LoggingManager.WriteInfo("End - uploaded BCO package data.");
            }
            catch (Exception ex)
            {
                // App.LstError.Add(new ErrorLog { ErrorString = string.Format(Constants.BcoPackageUploadError, Convert.ToString(rowIndex), ex.Message) });
                ErrorLoggerDal.ErrorLog("BcoPackage", "ATI.Loyalty.OfferImport.BCOPackageUploader", ex.Message);
            }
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
                    BulkUploadUtlity.ShowMessage(Constants.BcoPackageUploadError);
                    return false;
                }
                if (!string.IsNullOrEmpty(Convert.ToString(line["End Date"])) && !DateTime.TryParse(Convert.ToString(line["End Date"]), out value))
                {
                    BulkUploadUtlity.ShowMessage(Constants.BcoPackageUploadError);
                    return false;
                }
                if (!string.IsNullOrEmpty(Convert.ToString(line["Display Start Date"])) && !DateTime.TryParse(Convert.ToString(line["Display Start Date"]), out value))
                {
                    BulkUploadUtlity.ShowMessage(Constants.BcoPackageUploadError);
                    return false;
                }
                if (!string.IsNullOrEmpty(Convert.ToString(line["Display End Date"])) && !DateTime.TryParse(Convert.ToString(line["Display End Date"]), out value))
                {
                    BulkUploadUtlity.ShowMessage(Constants.BcoPackageUploadError);
                    return false;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("Validate", "ATI.Loyalty.OfferImport.BCOPackageUploader", ex.Message);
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
                base.ShowOldUpdate(runId, dt, Constants.UpdateTypesBcoPackage);
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("ShowOldUpdate", "ATI.Loyalty.OfferImport.BCOPackageUploader", ex.Message);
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
                LoggingManager.WriteInfo("Start - validating BCO Package data.");

                if (!(dt.Columns.Contains("Associated Campaigns")))
                    BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesBcoPackage, rowIndex.ToString(), String.Format("Associated Campaigns Column Required."));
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
                        if (!string.IsNullOrEmpty(Convert.ToString(line["Start Date"])) && !BulkUploadUtlity.IsValidDateTime(Convert.ToString(line["Start Date"])))
                            BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesBcoPackage, rowIndex.ToString(), Resource.InvalidStartDate);

                        if (!string.IsNullOrEmpty(Convert.ToString(line["End Date"])) && !BulkUploadUtlity.IsValidDateTime(Convert.ToString(line["End Date"])))
                            BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesBcoPackage, rowIndex.ToString(), Resource.InvalidEndDate);

                        if (!string.IsNullOrEmpty(Convert.ToString(line["Display Start Date"])) && !BulkUploadUtlity.IsValidDateTime(Convert.ToString(line["Display Start Date"])))
                            BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesBcoPackage, rowIndex.ToString(), Resource.InvalidDisplayStartDate);

                        if (!string.IsNullOrEmpty(Convert.ToString(line["Display End Date"])) && !BulkUploadUtlity.IsValidDateTime(Convert.ToString(line["Display End Date"])))
                            BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesBcoPackage, rowIndex.ToString(), Resource.InvalidDisplayEndDate);

                        if (!string.IsNullOrEmpty(Convert.ToString(line["Friendly Date"])) && !BulkUploadUtlity.IsValidDateTime(Convert.ToString(line["Friendly Date"])))
                            BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesBcoPackage, rowIndex.ToString(), Resource.InvalidFriendlyDate);

                        if (string.IsNullOrEmpty(Convert.ToString(line["Associated Campaigns"])))
                            BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesBcoPackage, rowIndex.ToString(), Resource.InvalidAssociatedCampaign);

                        if (!string.IsNullOrEmpty(Convert.ToString(line["Associated Campaigns"])))
                        {
                            var associatedIDs = Convert.ToString(line["Associated Campaigns"]);
                            if (!BulkUploadUtlity.ValidateAssociatedIDs(associatedIDs, dicCampaigns))
                            {
                                BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesBcoPackage, rowIndex.ToString(), Resource.InvalidAssociatedCampaignIDs);
                            }

                        }
                    }
                    LoggingManager.WriteInfo("End - validating BCO Package data.");
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("ValidateUpload", "ATI.Loyalty.OfferImport.BCOPackageUploader", ex.Message);
            }
        }
    }
}

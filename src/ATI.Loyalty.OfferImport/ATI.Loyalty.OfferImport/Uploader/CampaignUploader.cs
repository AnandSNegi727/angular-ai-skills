using ATI.Loyalty.OfferImport.Common;
using ATI.Loyalty.OfferImport.DAL;
using ATI.Loyalty.OfferImport.Entities;
using System;
using System.Data;
using ATI.Loyalty.OfferImport.Logging;
using System.Collections.Generic;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.OfferImport.Resources;

namespace ATI.Loyalty.OfferImport.Uploader
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="ATI.Loyalty.OfferImport.Uploader.BaseUploader" />
    public class CampaignUploader : BaseUploader
    {
        /// <summary>
        /// Begins the upload.
        /// </summary>
        /// <param name="dt">The dt.</param>
        public override void BeginUpload(DataTable dt)
        {
            base.BeginUpload(dt, Constants.UpdateTypesCampaigns, UploadCampaign);
        }

        /// <summary>
        /// Uploads the campaign.
        /// </summary>
        protected void UploadCampaign()
        {
            List<object> listCampaigns = new List<object>();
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
                LoggingManager.WriteInfo("Start - uploading campaign data.");
                foreach (DataRow line in DtExcelData.Rows)
                {
                    if (App.IsUploadCancel)
                        break;
                    rowIndex++;
                    rowCount++;
                    if (!BulkUploadUtlity.AreAllColumnsEmpty(line))
                    {
                        LoggingManager.WriteInfo(String.Format("Campaign name : {0}", line["Campaign Name"]));

                        var campaign = new Campaign
                        {
                            RunId = App.RunId,
                            CampaignID = line["Campaign #"] == DBNull.Value
                               ? (long?)null
                               : Convert.ToInt64(line["Campaign #"]),
                            CampaignName = Convert.ToString(line["Campaign Name"]),
                            CampaignCode = Convert.ToString(line["Campaign Code"]),
                            CampaignStatus = "New",
                            ProgramType = Convert.ToString(line["Program Type"]),
                            ProgramSubType = Convert.ToString(line["Program Subtype"]),
                            VisibleBeforeDays = line["Visible Before Days"] == DBNull.Value
                            ? (long?)null
                            : Convert.ToInt64(line["Visible Before Days"]),
                            ReminderType = Convert.ToString(line["Reminder Type"]),
                            DistributionChannel = Convert.ToString(line["Distribution Channel"]),
                            BudgetAllocated = line["Budget Allocated"] == DBNull.Value
                                ? (double?)null
                                : Convert.ToDouble(line["Budget Allocated"]),
                            EstimatedRevenue = line["Estimated Revenue"] == DBNull.Value
                                ? (double?)null
                                : Convert.ToDouble(line["Estimated Revenue"]),
                            OverheadPerDay = line["Overhead Per Day"] == DBNull.Value
                                ? (double?)null
                                : Convert.ToDouble(line["Overhead Per Day"]),
                            PrintPerPiece = line["Print Per Piece"] == DBNull.Value
                                ? (double?)null
                                : Convert.ToDouble(line["Print Per Piece"]),
                            PostagePerPiece = line["Postage Per Piece"] == DBNull.Value
                                ? (double?)null
                                : Convert.ToDouble(line["Postage Per Piece"]),
                            GamingTaxRate = line["Gaming Tax Rate"] == DBNull.Value
                                ? (decimal?)null
                                : Convert.ToDecimal(line["Gaming Tax Rate"]),
                            MiscellaneousCosts = line["Miscellaneous Costs"] == DBNull.Value
                                ? (double?)null
                                : Convert.ToDouble(line["Miscellaneous Costs"]),
                            Notes = Convert.ToString(line["Notes"]),
                            CreatedBy = App.CurrentUserId,
                            CreatedDate = DateTime.Now,
                            ProcessStatus = 'O',
                            ProcessStatusDate = DateTime.Now,
                            RowNo = rowCount
                        };

                        #region Date & Time

                        DateTime dt = Convert.ToDateTime(Convert.ToDateTime(line["Start Date"]).ToShortDateString());
                        DateTime tt = Convert.ToDateTime(Convert.ToDateTime(line["Start Time"]));
                        campaign.CampaignStartDate = dt.Add(tt.TimeOfDay);

                        dt = Convert.ToDateTime(Convert.ToDateTime(line["End Date"]).ToShortDateString());
                        tt = Convert.ToDateTime(Convert.ToDateTime(line["End Time"]));
                        campaign.CampaignEndDate = dt.Add(tt.TimeOfDay);
                        #endregion
                        
                        listCampaigns.Add(campaign);
                    }   
                }
                if (!listCampaigns.IsNullOrEmpty())
                {
                    long patronCampaignId = BulkUpdateDal.BulkUpload(listCampaigns, GetCampaignDataTable(), "OFR.UC_BU_Campaign");
                    if (patronCampaignId <= 0)
                    {
                        App.ProcessedCount--;
                        App.LstError.Add(new ErrorLog { ErrorString = string.Format(Constants.CampaignUploadErrorGeneric, Convert.ToString(rowIndex)) });
                    }

                    UploadIdList.Add(patronCampaignId);
                    lock (App.LockString)
                        App.ProcessedCount++;
                    UpdateProgress(App.ProcessedCount);
                    LoggingManager.WriteInfo("End - uploaded campaign data.");
                }
                else
                {
                    LoggingManager.WriteInfo("No Campaigns to upload.");
                }
            }
            catch (Exception ex)
            {
                //  App.LstError.Add(new ErrorLog { ErrorString = string.Format(Constants.CampaignUploadError, Convert.ToString(rowIndex), ex.Message) });
                ErrorLoggerDal.ErrorLog("UploadCampaign", "ATI.Loyalty.OfferImport.CampaignUploader", ex.Message);
            }
        }

        private DataTable GetCampaignDataTable()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("RunId", typeof(long));
            dt.Columns.Add("ProcessStatus", typeof(char));
            dt.Columns.Add("ProcessStatusDate", typeof(DateTime));
            dt.Columns.Add("CampaignID", typeof(long));
            dt.Columns.Add("CampaignCode", typeof(string));
            dt.Columns.Add("CampaignName", typeof(string));
            dt.Columns.Add("CampaignStatus", typeof(string));
            dt.Columns.Add("ProgramType", typeof(string));
            dt.Columns.Add("ProgramSubType", typeof(string));
            dt.Columns.Add("CampaignStartDate", typeof(DateTime));
            dt.Columns.Add("CampaignEndDate", typeof(DateTime));
            dt.Columns.Add("VisibleBeforeDays", typeof(long));
            dt.Columns.Add("ReminderType", typeof(string));
            dt.Columns.Add("DistributionChannel", typeof(string));
            dt.Columns.Add("BudgetAllocated", typeof(double));
            dt.Columns.Add("EstimatedRevenue", typeof(double));
            dt.Columns.Add("OverheadPerDay", typeof(double));
            dt.Columns.Add("PrintPerPiece", typeof(double));
            dt.Columns.Add("PostagePerPiece", typeof(double));
            dt.Columns.Add("GamingTaxRate", typeof(double));
            dt.Columns.Add("MiscellaneousCosts", typeof(double));
            dt.Columns.Add("Notes", typeof(string));
            dt.Columns.Add("CreatedBy", typeof(string));
            dt.Columns.Add("CreatedDate", typeof(DateTime));
            dt.Columns.Add("RowNo", typeof(int));
            return dt;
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
                LoggingManager.WriteInfo("Start - validating campaign data.");

                if (!(dt.Columns.Contains("Campaign #")))
                    BulkUploadUtlity.UploadValidationLog(Resource.Campaigns, rowIndex.ToString(), $"[{Resource.CampaignNum}] {Resource.ColumnIsRequired}");

                if (!(dt.Columns.Contains("Campaign Name")))
                    BulkUploadUtlity.UploadValidationLog(Resource.Campaigns, rowIndex.ToString(), $"[{Resource.CampaignName}] {Resource.ColumnIsRequired}");

                if (!(dt.Columns.Contains("Campaign Code")))
                    BulkUploadUtlity.UploadValidationLog(Resource.Campaigns, rowIndex.ToString(), $"[{Resource.CampaignCode}] {Resource.ColumnIsRequired}");

                if (!(dt.Columns.Contains("Program Type")))
                    BulkUploadUtlity.UploadValidationLog(Resource.Campaigns, rowIndex.ToString(), $"[{Resource.ProgramType}] {Resource.ColumnIsRequired}");

                if (!(dt.Columns.Contains("Program Subtype")))
                    BulkUploadUtlity.UploadValidationLog(Resource.Campaigns, rowIndex.ToString(), $"[{Resource.ProgramSubtype}] {Resource.ColumnIsRequired}");

                if (!(dt.Columns.Contains("Start Date")))
                    BulkUploadUtlity.UploadValidationLog(Resource.Campaigns, rowIndex.ToString(), $"[{Resource.StartDate}] {Resource.ColumnIsRequired}");

                if (!(dt.Columns.Contains("Start Time")))
                    BulkUploadUtlity.UploadValidationLog(Resource.Campaigns, rowIndex.ToString(), $"[{Resource.StartTime}] {Resource.ColumnIsRequired}");

                if (!(dt.Columns.Contains("Visible Before Days")))
                    BulkUploadUtlity.UploadValidationLog(Resource.Campaigns, rowIndex.ToString(), $"[{Resource.VisibleBeforeDays}] {Resource.ColumnIsRequired}");

                if (!(dt.Columns.Contains("End Date")))
                    BulkUploadUtlity.UploadValidationLog(Resource.Campaigns, rowIndex.ToString(), $"[{Resource.EndDate}] {Resource.ColumnIsRequired}");

                if (!(dt.Columns.Contains("End Time")))
                    BulkUploadUtlity.UploadValidationLog(Resource.Campaigns, rowIndex.ToString(), $"[{Resource.EndTime}] {Resource.ColumnIsRequired}");

                if (!(dt.Columns.Contains("Reminder Type")))
                    BulkUploadUtlity.UploadValidationLog(Resource.Campaigns, rowIndex.ToString(), $"[{Resource.ReminderType}] {Resource.ColumnIsRequired}");

                if (!(dt.Columns.Contains("Distribution Channel")))
                    BulkUploadUtlity.UploadValidationLog(Resource.Campaigns, rowIndex.ToString(), $"[{Resource.Distribution}] {Resource.ColumnIsRequired}");

                if (!(dt.Columns.Contains("Budget Allocated")))
                    BulkUploadUtlity.UploadValidationLog(Resource.Campaigns, rowIndex.ToString(), $"[{Resource.BudgetAllocated}] {Resource.ColumnIsRequired}");

                if (!(dt.Columns.Contains("Estimated Revenue")))
                    BulkUploadUtlity.UploadValidationLog(Resource.Campaigns, rowIndex.ToString(), $"[{Resource.EstimatedRevenue}] {Resource.ColumnIsRequired}");

                if (!(dt.Columns.Contains("Overhead Per Day")))
                    BulkUploadUtlity.UploadValidationLog(Resource.Campaigns, rowIndex.ToString(), $"[{Resource.OverheadPerDay}] {Resource.ColumnIsRequired}");

                if (!(dt.Columns.Contains("Print Per Piece")))
                    BulkUploadUtlity.UploadValidationLog(Resource.Campaigns, rowIndex.ToString(), $"[{Resource.PrintPerPiece}] {Resource.ColumnIsRequired}");

                if (!(dt.Columns.Contains("Postage Per Piece")))
                    BulkUploadUtlity.UploadValidationLog(Resource.Campaigns, rowIndex.ToString(), $"[{Resource.PostagePerPiece}] {Resource.ColumnIsRequired}");

                if (!(dt.Columns.Contains("Gaming Tax Rate")))
                    BulkUploadUtlity.UploadValidationLog(Resource.Campaigns, rowIndex.ToString(), $"[{Resource.GamingTaxRate}] {Resource.ColumnIsRequired}");

                if (!(dt.Columns.Contains("Miscellaneous Costs")))
                    BulkUploadUtlity.UploadValidationLog(Resource.Campaigns, rowIndex.ToString(), $"[{Resource.MiscellaneousCosts}] {Resource.ColumnIsRequired}");

                if (!(dt.Columns.Contains("Notes")))
                    BulkUploadUtlity.UploadValidationLog(Resource.Campaigns, rowIndex.ToString(), $"[{Resource.Notes}] {Resource.ColumnIsRequired}");


                foreach (DataRow line in dt.Rows)
                {
                    if (App.IsUploadCancel)
                        break;
                    rowIndex++;

                    if (!BulkUploadUtlity.AreAllColumnsEmpty(line))
                    {
                        if (!BulkUploadUtlity.IsNumeric(Convert.ToString(line["Campaign #"])))
                            BulkUploadUtlity.UploadValidationLog(Resource.Campaigns, rowIndex.ToString(), SheetName.Campaign + Resource.MustBeNumeric);

                        if (string.IsNullOrEmpty(Convert.ToString(line["Campaign Name"])))
                            BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesCampaigns, rowIndex.ToString(), $"{Resource.CampaignName} {Resource.IsRequired}");

                        if (string.IsNullOrEmpty(Convert.ToString(line["Campaign Code"])))
                            BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesCampaigns, rowIndex.ToString(), String.Format("Campaign Code is Required."));

                        if (string.IsNullOrEmpty(Convert.ToString(line["Program Type"])))
                            BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesCampaigns, rowIndex.ToString(), String.Format("Program Type is Required."));

                        if (string.IsNullOrEmpty(Convert.ToString(line["Program Subtype"])))
                            BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesCampaigns, rowIndex.ToString(), String.Format("Program Subtype is Required."));

                        if (string.IsNullOrEmpty(Convert.ToString(line["Visible Before Days"])))
                            BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesCampaigns, rowIndex.ToString(), String.Format("Visible Before Days is Required."));
                        else if(!BulkUploadUtlity.IsNumeric(Convert.ToString(line["Visible Before Days"])))
                            BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesCampaigns, rowIndex.ToString(), String.Format("Visible Before Days must be numeric."));

                        if (string.IsNullOrEmpty(Convert.ToString(line["Start Date"])))
                            BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesCampaigns, rowIndex.ToString(), String.Format("Start Date is Required."));
                        else if(!BulkUploadUtlity.IsValidDateTime(Convert.ToString(line["Start Date"])))
                            BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesCampaigns, rowIndex.ToString(), String.Format("Invalid Start Date Format."));

                        if (string.IsNullOrEmpty(Convert.ToString(line["Start Time"])))
                            BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesCampaigns, rowIndex.ToString(), String.Format("Start Time is Required."));
                        else if(!BulkUploadUtlity.IsValidDateTime(Convert.ToString(line["Start Time"])))
                            BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesCampaigns, rowIndex.ToString(), String.Format("Invalid Start Time Format."));

                        if (string.IsNullOrEmpty(Convert.ToString(line["End Date"])))
                            BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesCampaigns, rowIndex.ToString(), String.Format("End Date is Required."));
                        else if(!BulkUploadUtlity.IsValidDateTime(Convert.ToString(line["End Date"])))
                            BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesCampaigns, rowIndex.ToString(), String.Format("Invalid End Date Format."));

                        if (string.IsNullOrEmpty(Convert.ToString(line["End Time"])))
                            BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesCampaigns, rowIndex.ToString(), String.Format("End Time is Required."));
                        else if(!BulkUploadUtlity.IsValidDateTime(Convert.ToString(line["End Time"])))
                            BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesCampaigns, rowIndex.ToString(), String.Format("Invalid End Time Format."));

                        if (string.IsNullOrEmpty(Convert.ToString(line["Reminder Type"])))
                            BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesCampaigns, rowIndex.ToString(), String.Format("Reminder Type is Required."));

                        if (string.IsNullOrEmpty(Convert.ToString(line["Distribution Channel"])))
                            BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesCampaigns, rowIndex.ToString(), String.Format("Distribution Channel is Required."));

                        if (!string.IsNullOrEmpty(Convert.ToString(line["Budget Allocated"])) && !BulkUploadUtlity.IsValidDecimal(Convert.ToString(line["Budget Allocated"])))
                            BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesCampaigns, rowIndex.ToString(), String.Format("Budget Allocated must be decimal."));

                        if (!string.IsNullOrEmpty(Convert.ToString(line["Estimated Revenue"])) && !BulkUploadUtlity.IsValidDecimal(Convert.ToString(line["Estimated Revenue"])))
                            BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesCampaigns, rowIndex.ToString(), String.Format("Estimated Revenue must be decimal."));

                        if (!string.IsNullOrEmpty(Convert.ToString(line["Overhead Per Day"])) && !BulkUploadUtlity.IsValidDecimal(Convert.ToString(line["Overhead Per Day"])))
                            BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesCampaigns, rowIndex.ToString(), String.Format("Overhead Per Day must be decimal."));

                        if (!string.IsNullOrEmpty(Convert.ToString(line["Print Per Piece"])) && !BulkUploadUtlity.IsValidDecimal(Convert.ToString(line["Print Per Piece"])))
                            BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesCampaigns, rowIndex.ToString(), String.Format("Print Per Piece must be decimal."));

                        if (!string.IsNullOrEmpty(Convert.ToString(line["Postage Per Piece"])) && !BulkUploadUtlity.IsValidDecimal(Convert.ToString(line["Postage Per Piece"])))
                            BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesCampaigns, rowIndex.ToString(), String.Format("Postage Per Piece must be decimal."));

                        if (!string.IsNullOrEmpty(Convert.ToString(line["Gaming Tax Rate"])) && !BulkUploadUtlity.IsValidDecimal(Convert.ToString(line["Gaming Tax Rate"])))
                            BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesCampaigns, rowIndex.ToString(), String.Format("Gaming Tax Rate must be decimal."));

                        if (!string.IsNullOrEmpty(Convert.ToString(line["Miscellaneous Costs"])) && !BulkUploadUtlity.IsValidDecimal(Convert.ToString(line["Miscellaneous Costs"])))
                            BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesCampaigns, rowIndex.ToString(), String.Format("Miscellaneous Costs must be decimal."));                        
                        
                    }
                    LoggingManager.WriteInfo("End - validating campaign data.");
                }
            }
            catch (Exception ex)
            {
                //  App.LstError.Add(new ErrorLog { ErrorString = string.Format(Constants.CampaignUploadError, Convert.ToString(rowIndex), ex.Message) });
                ErrorLoggerDal.ErrorLog("UploadCampaign", "ATI.Loyalty.OfferImport.CampaignUploader", ex.Message);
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
                base.ShowOldUpdate(runId, dt, Constants.UpdateTypesSegments);
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("ShowOldUpdate", "ATI.Loyalty.OfferImport.CampaignUploader", ex.Message);
            }
        }

        #region Validate...
        /// <summary>
        /// Validates the specified line.
        /// </summary>
        /// <param name="line">The line.</param>
        /// <returns></returns>
        protected bool Validate(DataRow line)
        {
            try
            {
                System.Reflection.FieldInfo fieldInfo = line.GetType().GetField("_rowID", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                long rowID = (long)fieldInfo.GetValue(line);

                DateTime value;
                long LongValue;
                decimal DecimalValue;
                if (!string.IsNullOrEmpty(Convert.ToString(line["Start Date"])) && !DateTime.TryParse(Convert.ToString(line["Start Date"]), out value))
                {
                    BulkUploadUtlity.ShowMessage(Constants.CampaignUploadError);
                    return false;
                }
                if (!string.IsNullOrEmpty(Convert.ToString(line["Start Time"])) && !DateTime.TryParse(Convert.ToString(line["Start Time"]), out value))
                {
                    BulkUploadUtlity.ShowMessage(Constants.CampaignUploadError);
                    return false;
                }
                if (!string.IsNullOrEmpty(Convert.ToString(line["End Date"])) && !DateTime.TryParse(Convert.ToString(line["End Date"]), out value))
                {
                    BulkUploadUtlity.ShowMessage(Constants.CampaignUploadError);
                    return false;
                }
                if (!string.IsNullOrEmpty(Convert.ToString(line["End Time"])) && !DateTime.TryParse(Convert.ToString(line["End Time"]), out value))
                {
                    BulkUploadUtlity.ShowMessage(Constants.CampaignUploadError);
                    return false;
                }
                if (!string.IsNullOrEmpty(Convert.ToString(line["Visible Before Days"])) && !Int64.TryParse(Convert.ToString(line["Visible Before Days"]), out LongValue))
                {
                    BulkUploadUtlity.ShowMessage(Constants.CampaignUploadError);
                    return false;
                }
                if (!string.IsNullOrEmpty(Convert.ToString(line["Budget Allocated"])) && !Decimal.TryParse(Convert.ToString(line["Budget Allocated"]), out DecimalValue))
                {
                    BulkUploadUtlity.ShowMessage(Constants.CampaignUploadError);
                    return false;
                }
                if (!string.IsNullOrEmpty(Convert.ToString(line["Estimated Revenue"])) && !Decimal.TryParse(Convert.ToString(line["Estimated Revenue"]), out DecimalValue))
                {
                    BulkUploadUtlity.ShowMessage(Constants.CampaignUploadError);
                    return false;
                }
                if (!string.IsNullOrEmpty(Convert.ToString(line["Overhead Per Day"])) && !Decimal.TryParse(Convert.ToString(line["Overhead Per Day"]), out DecimalValue))
                {
                    BulkUploadUtlity.ShowMessage(Constants.CampaignUploadError);
                    return false;
                }
                if (!string.IsNullOrEmpty(Convert.ToString(line["Print Per Piece"])) && !Decimal.TryParse(Convert.ToString(line["Print Per Piece"]), out DecimalValue))
                {
                    BulkUploadUtlity.ShowMessage(Constants.CampaignUploadError);
                    return false;
                }
                if (!string.IsNullOrEmpty(Convert.ToString(line["Postage Per Piece"])) && !Decimal.TryParse(Convert.ToString(line["Postage Per Piece"]), out DecimalValue))
                {
                    BulkUploadUtlity.ShowMessage(Constants.CampaignUploadError);
                    return false;
                }
                if (!string.IsNullOrEmpty(Convert.ToString(line["Gaming Tax Rate"])) && !Decimal.TryParse(Convert.ToString(line["Gaming Tax Rate"]), out DecimalValue))
                {
                    BulkUploadUtlity.ShowMessage(Constants.CampaignUploadError);
                    return false;
                }
                if (!string.IsNullOrEmpty(Convert.ToString(line["Miscellaneous Costs"])) && !Decimal.TryParse(Convert.ToString(line["Miscellaneous Costs"]), out DecimalValue))
                {
                    BulkUploadUtlity.ShowMessage(Constants.CampaignUploadError);
                    return false;
                }
                if (!BulkUploadUtlity.IsNumeric(Convert.ToString(line["Campaign #"])))
                {
                    BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesCampaigns, rowID.ToString(), String.Format("{0} must be numeric.", SheetName.Campaign));
                    return false;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("Validate", "ATI.Loyalty.OfferImport.CampaignUploader", ex.Message);
            }
            return true;
        }
        #endregion


    }
}

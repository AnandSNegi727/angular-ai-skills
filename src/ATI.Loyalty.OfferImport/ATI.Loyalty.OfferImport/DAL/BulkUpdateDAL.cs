using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Common.Utilities;
using ATI.Loyalty.Common.Shared.Utilities;
using Microsoft.Practices.EnterpriseLibrary.Data;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using ATI.Loyalty.OfferImport.Common;
using ATI.Loyalty.OfferImport.Entities;
using ATI.Loyalty.OfferImport.Logging;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Transactions;
using System.Windows.Documents;

namespace ATI.Loyalty.OfferImport.DAL
{
    public class BulkUpdateDal
    {
        #region Private Constants
        private const string OFFERMASTER_INSERT = "[OFR].[USP_UC_BU_OfferMaster_Insert]";
        private const string RUN_ID = "@runId";
        private const string OFFER_ID = "@OfferId";
        private const string OFFER_NAME = "@OfferName";
        private const string Property = "@Property";
        private const string OFFER_TYPE = "@OfferType";
        private const string OFFER_SUBTYPE = "@OfferSubType";
        private const string AMOUNT = "@Amount";
        private const string AVAILABLE_STARTDATE = "@AvailableStartDate";
        private const string VISIBLE_BEFORE_DAYS = "@VisibleBeforeDays";
        private const string AVAILABLE_END_DATE = "@AvailableEndDate";
        private const string VALID_MONDAY = "@ValidMonday";
        private const string VALID_TUESDAY = "@ValidTuesday";
        private const string VALID_WEDNESDAY = "@ValidWednesday";
        private const string VALID_THURSDAY = "@ValidThursday";
        private const string VALID_FRIDAY = "@ValidFriday";
        private const string VALID_SATURDAY = "@ValidSaturday";
        private const string VALID_SUNDAY = "@ValidSunday";
        private const string PRINTABLE = "@Printable";
        private const string RESERVABLE = "@Reservable";
        private const string ALLOW_PARTIAL_REDEMPTION = "@AllowPartialRedemption";
        private const string DESCRIPTION = "@Description";
        private const string SHORT_DESCRIPTION = "@ShortDescription";
        private const string DISCLAIMER = "@Disclaimer";
        private const string DISTRIBUTION_CHANNEL = "@DistributionChannel";
        private const string BILLING_DEPT = "@BillingDepartment";
        private const string GEN_OFFER = "@GeneralOffer";
        private const string GENERAL_OFFER_BARCODE = "@GeneralOfferBarcode";
        private const string EVENT_CODE = "@EventCode";
        private const string MAX_GUESTS = "@MaxGuests";
        private const string RESNET_CODE = "@ResnetCode";
        private const string YIELD_RANK = "@YieldRank";
        private const string ENTRIES = "@Entries";
        private const string MYSTERY_PRIZE = "@MysteryPrize";
        private const string SWEEP_TAKES = "@SweepTakes";
        private const string REQ_OFFER_RED = "@ReqOfferRedemption";
        private const string DAYS_TO_EXPIRE = "@DaysToExpire";
        private const string DAYS_TO_QUALIFY = "@DaysToQualify";
        private const string PLAY_AMOUNT = "@PlayAmount";
        private const string GET_AMOUNT = "@GetAmount";
        private const string INCREMENT = "@Increment";
        private const string ASSOCIATE_PLAYERS = "@AssociatePlayers";
        private const string ASSOCIATE_OFFERS = "@AssociatedOffers";
        private const string AssociatedCampaign = "@AssociatedCampaign";
        private const string BCO_PROGRAM = "@BCOProgram";
        private const string FRIENDLY_NAME = "@FriendlyName";
        private const string FRIENDLY_DATE = "@FriendlyDate";
        private const string FRIENDLY_DESCRIPTION = "@FriendlyDescription";
        private const string POSTING_DATE = "@PostingDate";
        private const string FINAL_DATE = "@FinalDate";
        private const string BCO_DISCLAIMER = "@BCODisclaimer";
        private const string BOOKING_TYPE = "@BookingType";
        private const string BOOKING_PHONE_NUMBER = "@BookingPhoneNumber";
        private const string BOOKING_PHONE_EXT = "@BookingPhoneExt";
        private const string BARCODE = "@BarCode";
        private const string PRINT_BCO = "@PrintBCO";
        private const string DISPLAY_BCO = "@DisplayBCO";
        private const string ONLINE_ONLY = "@OnlineOnly";
        private const string CREATED_BY = "@CreatedBy";
        private const string ROW_NO = "@RowNo";
        private const string REV_CENTER_GROUP_MAPPING = "@RevenueCenterGroupMapping";
        private const string MULTIPLIER = "@Multiplier";
        private const string GROUP_CODE = "@GroupCode";
        private const string BCO_PACKAGE = "@BCOPackage";
        private const string EXPIRATION_DATE = "@ExpirationDate";
        private const string EXPIRATION_DAYS = "@ExpiryDays";
        private const string EXPIRATION_HOURS = "@ExpiryHours";
        private const string SEGMENT = "@Segment";
        private const string SEGMENT_NAME = "@SegmentName";
        private const string UNIVERSAL_ID = "@CasinoNumber";
        private const string PROPERTY_ID = "@PropertyID";
        private const string ADD_PLAYERS_TO_SEGMENT_PROC = "[OFR].[USP_UC_BU_Players_Insert]";
        private const string RESULT = "RESULT";
        private const string INSERT_OFFER_MASTER = "InsertOfferMaster";
        private const string BULK_UPDATE_DAL = "ATI.Loyalty.OfferImport.BulkUpdateDal";
        private const string RunID = "@RunID";
        private const string UserPropertyId = "@UserPropertyId";
        private const string IsDapOverrideGranted = "@IsDapOverrideGranted";
        private const string IsPermitted = "@IsPermitted";
        private const string BlackoutType = "@BlackoutType";
        private const string BlackoutName = "@BlackoutName";
        private const string StartDate = "@StartDate";
        private const string EndDate = "@EndDate";
        private const string Status = "@Status";

        // Procedures
        private const string OFR_USP_UC_BU_BCOPackage_Insert = "OFR.USP_UC_BU_BCOPackage_Insert";
        private const string BulkConnectionTimeout = "BulkConnectionTimeout";
        private const string USP_UC_BU_UpdateType_GetAll = "dbo.usp_UC_BU_UpdateType_GetAll";
        private const string USP_UC_BU_OnboardingRun_Insert = "dbo.usp_UC_BU_OnboardingRun_Insert";
        private const string USP_UC_BU_OnboardingRun_GetAll = "dbo.usp_UC_BU_OnboardingRun_GetAll";
        private const string OFR_USP_UC_BU_Segment_Insert = "OFR.USP_UC_BU_Segment_Insert";
        private const string OFR_USP_UC_BU_OfferBlackout_Insert = "OFR.USP_UC_BU_OfferBlackout_Insert";

        private const string UpdateType = "UpdateType";
        private const string FileName = "FileName";
        private const string CreatedBy = "CreatedBy";
        private const string Active = "Active";
        private const string UploadStatus = "UploadStatus";
        private const string ProcessStatus = "ProcessStatus";
        private const string PushStatus = "PushStatus";
        private const string RunStatusDate = "RunStatusDate";
        private const string PropID = "propID";
        private const string O = "O";
        private const string runId = "runId";

        //Procs Name

        #endregion
        /// <summary>
        /// Database Object
        /// </summary>
        private static readonly Database Db;
        private static readonly SafeData SafeData = new SafeData();

        /// <summary>
        /// The stringcommand
        /// </summary>
        private const string STRINGCOMMAND = "SELECT COUNT(*) FROM OFR.UC_BU_PlayerUpload";
        private static int _bulkConnectionTimeout;
        /// <summary>
        /// Static Constructor
        /// </summary>
        static BulkUpdateDal()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Db = factory.Create(Constants.LoyaltyCoreDB);
            string timeout = ConfigurationManager.AppSettings[BulkConnectionTimeout].ToString();
            _bulkConnectionTimeout = int.TryParse(timeout, out _bulkConnectionTimeout) ? _bulkConnectionTimeout : 300;
        }

        /// <summary>
        /// Get List Of UpdateType supported by this utility
        /// </summary>
        /// <returns></returns>
        public static List<UpdateType> GetUpdateTypes()
        {
            var retList = new List<UpdateType>();
            try
            {
                var dbCommand = Db.GetStoredProcCommand(USP_UC_BU_UpdateType_GetAll);

                using (var reader = Db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var item = new UpdateType
                        {
                            Id = SafeData.SafeLong(reader["ID"], 0),
                            Name = SafeData.SafeString(reader["Name"]),
                            Description = SafeData.SafeString(reader["Description"])
                        };

                        retList.Add(item);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("ListUpdateTypes", BULK_UPDATE_DAL, ex.Message);
                retList.Clear();
            }
            return retList;
        }

        /// <summary>
        ///  Get New Batch ID / Run ID / Execution ID for New Upload 
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="uploadTypeId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public static long CreateRun(string fileName, long uploadTypeId, string userId, long propertyId)
        {
            long runId = 0;
            try
            {
                DbCommand dbCommand = Db.GetStoredProcCommand(USP_UC_BU_OnboardingRun_Insert);
                Db.AddInParameter(dbCommand, UpdateType, DbType.Int64, uploadTypeId);
                Db.AddInParameter(dbCommand, FileName, DbType.String, fileName);
                Db.AddInParameter(dbCommand, CreatedBy, DbType.String, userId);
                Db.AddInParameter(dbCommand, Active, DbType.Boolean, true);
                Db.AddInParameter(dbCommand, UploadStatus, DbType.String, O);
                Db.AddInParameter(dbCommand, ProcessStatus, DbType.String, O);
                Db.AddInParameter(dbCommand, PushStatus, DbType.String, O);
                Db.AddInParameter(dbCommand, RunStatusDate, DbType.DateTime, DateTime.Now);
                Db.AddInParameter(dbCommand, PropID, DbType.Int64, propertyId);

                using (var reader = Db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        runId = SafeData.SafeLong(reader[RESULT], 0);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("CreateRun", BULK_UPDATE_DAL, ex.Message);
                runId = -1;
            }
            return runId;
        }

        public static long BulkUpload(List<object> lstObjects, DataTable table, string destinationTableName)
        {
            using (DbConnection con = Db.CreateConnection())
            {
                try
                {
                    using (TransactionScope scope = new TransactionScope())
                    {
                        using (var bulkCopy = new SqlBulkCopy(con.ConnectionString, SqlBulkCopyOptions.FireTriggers))
                        {
                            bulkCopy.DestinationTableName = destinationTableName;
                            Type t = lstObjects[0].GetType();

                            foreach (DataColumn column in table.Columns)
                            {
                                bulkCopy.ColumnMappings.Add(column.ColumnName, column.ColumnName);
                            }

                            object[] tmpObj = new object[table.Columns.Count];

                            foreach (var record in lstObjects)
                            {
                                for (int i = 0; i <= tmpObj.Length - 1; i++)
                                {
                                    tmpObj[i] = t.InvokeMember(table.Columns[i].ColumnName,
                                                          BindingFlags.GetProperty, null,
                                                          record, new object[0]);

                                }
                                table.Rows.Add(tmpObj);
                            }
                            bulkCopy.BulkCopyTimeout = _bulkConnectionTimeout;
                            bulkCopy.WriteToServer(table);
                            scope.Complete();
                        }
                    }
                    return 1;
                }
                catch (Exception ex)
                {
                    LoggingManager.WriteError($"{ex.ToString()}", $"BulkUploadDAL | BulkUpload | {destinationTableName}");
                    return 0;
                }
            }
        }

        #region Insert
        /// <summary>
        /// To Insert Campaing data.
        /// </summary>
        /// <param name="campaign">Object of Campaign</param>
        /// <returns>long value</returns>
        public static long InsertCampaigns(Campaign campaign, int rowCount)
        {
            long patronCampaignId = 0;
            try
            {
                DbCommand dbCommand = Db.GetStoredProcCommand("OFR.USP_UC_BU_Campaign_Insert");
                Db.AddInParameter(dbCommand, RUN_ID, DbType.Int64, campaign.RunId);
                Db.AddInParameter(dbCommand, "@CampaignID", DbType.Int64, campaign.CampaignID);
                Db.AddInParameter(dbCommand, "@CampaignName", DbType.String, campaign.CampaignName);
                Db.AddInParameter(dbCommand, "@CampaignCode", DbType.String, campaign.CampaignCode);
                Db.AddInParameter(dbCommand, "@CampaignStatus", DbType.String, campaign.CampaignStatus);
                Db.AddInParameter(dbCommand, "@ProgramType", DbType.String, campaign.ProgramType);
                Db.AddInParameter(dbCommand, "@ProgramSubType", DbType.String, campaign.ProgramSubType);
                Db.AddInParameter(dbCommand, "@CampaignStartDate", DbType.DateTime, campaign.CampaignStartDate);
                Db.AddInParameter(dbCommand, "@CampaignEndDate", DbType.DateTime, campaign.CampaignEndDate);
                Db.AddInParameter(dbCommand, VISIBLE_BEFORE_DAYS, DbType.Int64, campaign.VisibleBeforeDays);
                Db.AddInParameter(dbCommand, "@ReminderType", DbType.String, campaign.ReminderType);
                Db.AddInParameter(dbCommand, DISTRIBUTION_CHANNEL, DbType.String, campaign.DistributionChannel);
                Db.AddInParameter(dbCommand, "@BudgetAllocated", DbType.Double, campaign.BudgetAllocated);
                Db.AddInParameter(dbCommand, "@EstimatedRevenue", DbType.Double, campaign.EstimatedRevenue);
                Db.AddInParameter(dbCommand, "@OverheadPerDay", DbType.Double, campaign.OverheadPerDay);
                Db.AddInParameter(dbCommand, "@PrintPerPiece", DbType.Double, campaign.PrintPerPiece);
                Db.AddInParameter(dbCommand, "@PostagePerPiece", DbType.Double, campaign.PostagePerPiece);
                Db.AddInParameter(dbCommand, "@GamingTaxRate", DbType.Decimal, campaign.GamingTaxRate);
                Db.AddInParameter(dbCommand, "@MiscellaneousCosts", DbType.Double, campaign.MiscellaneousCosts);
                Db.AddInParameter(dbCommand, "@Notes", DbType.String, campaign.Notes);
                Db.AddInParameter(dbCommand, CREATED_BY, DbType.String, campaign.CreatedBy);
                Db.AddInParameter(dbCommand, ROW_NO, DbType.Int32, rowCount);

                using (var reader = Db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        patronCampaignId = SafeData.SafeLong(reader[RESULT], 0);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("InsertSegment", BULK_UPDATE_DAL, ex.Message);
                patronCampaignId = -1;
            }
            return patronCampaignId;
        }

        /// <summary>
        /// Insert Segment
        /// </summary>
        /// <param name="runId"></param>
        /// <param name="segmentName"></param>
        /// <param name="status"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public static long InsertSegment(long runId, string segmentName, string status, string assCampaign, string userId, int rowCount)
        {
            long patronSegmentId = 0;
            try
            {
                DbCommand dbCommand = Db.GetStoredProcCommand(OFR_USP_UC_BU_Segment_Insert);
                Db.AddInParameter(dbCommand, RUN_ID, DbType.Int64, runId);
                Db.AddInParameter(dbCommand, SEGMENT_NAME, DbType.String, segmentName);
                Db.AddInParameter(dbCommand, Active, DbType.Boolean, status.ToUpper() == "ACTIVE");
                Db.AddInParameter(dbCommand, CREATED_BY, DbType.String, userId);
                Db.AddInParameter(dbCommand, AssociatedCampaign, DbType.String, assCampaign);
                Db.AddInParameter(dbCommand, ROW_NO, DbType.Int32, rowCount);

                using (var reader = Db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        patronSegmentId = SafeData.SafeLong(reader[RESULT], 0);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("InsertSegment", BULK_UPDATE_DAL, ex.Message);
                patronSegmentId = -1;
            }
            return patronSegmentId;
        }

        /// <summary>
        /// Insert Offer Master
        /// </summary>
        /// <param name="objOfrMaster"></param>
        /// <returns></returns>
        public static long InsertOfferMaster(OffersMaster objOfrMaster, int rowCount)
        {
            long patronSegmentId = 0;
            try
            {
                DbCommand dbCommand = Db.GetStoredProcCommand(OFFERMASTER_INSERT);
                Db.AddInParameter(dbCommand, RUN_ID, DbType.Int64, objOfrMaster.RunId);
                Db.AddInParameter(dbCommand, OFFER_ID, DbType.Int64, objOfrMaster.OfferID);
                Db.AddInParameter(dbCommand, OFFER_NAME, DbType.String, objOfrMaster.OfferName);
                Db.AddInParameter(dbCommand, Property, DbType.String, objOfrMaster.Property);
                Db.AddInParameter(dbCommand, OFFER_TYPE, DbType.String, objOfrMaster.OfferType);
                Db.AddInParameter(dbCommand, OFFER_SUBTYPE, DbType.String, objOfrMaster.OfferSubType);
                Db.AddInParameter(dbCommand, AMOUNT, DbType.Decimal, objOfrMaster.Amount);
                Db.AddInParameter(dbCommand, AVAILABLE_STARTDATE, DbType.DateTime, objOfrMaster.AvailableStartDate);
                Db.AddInParameter(dbCommand, VISIBLE_BEFORE_DAYS, DbType.Int64, objOfrMaster.VisibleBeforeDays);
                Db.AddInParameter(dbCommand, AVAILABLE_END_DATE, DbType.DateTime, objOfrMaster.AvailableEndDate);
                Db.AddInParameter(dbCommand, VALID_MONDAY, DbType.Boolean, objOfrMaster.ValidMonday);
                Db.AddInParameter(dbCommand, VALID_TUESDAY, DbType.Boolean, objOfrMaster.ValidTuesday);
                Db.AddInParameter(dbCommand, VALID_WEDNESDAY, DbType.Boolean, objOfrMaster.ValidWednesday);
                Db.AddInParameter(dbCommand, VALID_THURSDAY, DbType.Boolean, objOfrMaster.ValidThursday);
                Db.AddInParameter(dbCommand, VALID_FRIDAY, DbType.Boolean, objOfrMaster.ValidFriday);
                Db.AddInParameter(dbCommand, VALID_SATURDAY, DbType.Boolean, objOfrMaster.ValidSaturday);
                Db.AddInParameter(dbCommand, VALID_SUNDAY, DbType.Boolean, objOfrMaster.ValidSunday);
                Db.AddInParameter(dbCommand, PRINTABLE, DbType.Boolean, objOfrMaster.Printable);
                Db.AddInParameter(dbCommand, RESERVABLE, DbType.Boolean, objOfrMaster.Reservable);
                Db.AddInParameter(dbCommand, ALLOW_PARTIAL_REDEMPTION, DbType.Boolean, objOfrMaster.AllowPartialRedemption);
                Db.AddInParameter(dbCommand, DESCRIPTION, DbType.String, objOfrMaster.Description);
                Db.AddInParameter(dbCommand, SHORT_DESCRIPTION, DbType.String, objOfrMaster.ShortDescription);
                Db.AddInParameter(dbCommand, DISCLAIMER, DbType.String, objOfrMaster.Disclaimer);
                Db.AddInParameter(dbCommand, DISTRIBUTION_CHANNEL, DbType.String, objOfrMaster.DistributionChannel);
                Db.AddInParameter(dbCommand, BILLING_DEPT, DbType.String, objOfrMaster.BillingDepartment);
                Db.AddInParameter(dbCommand, GEN_OFFER, DbType.Boolean, objOfrMaster.GeneralOffer);
                Db.AddInParameter(dbCommand, GENERAL_OFFER_BARCODE, DbType.String, objOfrMaster.GeneralOfferBarcode);
                Db.AddInParameter(dbCommand, EVENT_CODE, DbType.String, objOfrMaster.EventCode);
                Db.AddInParameter(dbCommand, MAX_GUESTS, DbType.Int32, objOfrMaster.MaxGuests);
                Db.AddInParameter(dbCommand, RESNET_CODE, DbType.String, objOfrMaster.ResnetCode);
                Db.AddInParameter(dbCommand, YIELD_RANK, DbType.String, objOfrMaster.YieldRank);
                Db.AddInParameter(dbCommand, ENTRIES, DbType.Int32, objOfrMaster.Entries);
                Db.AddInParameter(dbCommand, MYSTERY_PRIZE, DbType.String, objOfrMaster.MysteryPrize);
                Db.AddInParameter(dbCommand, SWEEP_TAKES, DbType.String, objOfrMaster.SweepTakes);
                Db.AddInParameter(dbCommand, REQ_OFFER_RED, DbType.Boolean, objOfrMaster.ReqOfferRedemption);
                Db.AddInParameter(dbCommand, DAYS_TO_EXPIRE, DbType.Int32, objOfrMaster.DaysToExpire);
                Db.AddInParameter(dbCommand, DAYS_TO_QUALIFY, DbType.Int32, objOfrMaster.DaysToQualify);
                Db.AddInParameter(dbCommand, PLAY_AMOUNT, DbType.Decimal, objOfrMaster.PlayAmount);
                Db.AddInParameter(dbCommand, GET_AMOUNT, DbType.Decimal, objOfrMaster.GetAmount);
                Db.AddInParameter(dbCommand, INCREMENT, DbType.Decimal, objOfrMaster.Increment);
                Db.AddInParameter(dbCommand, ASSOCIATE_PLAYERS, DbType.String, objOfrMaster.AssociatePlayers);
                Db.AddInParameter(dbCommand, BCO_PROGRAM, DbType.String, objOfrMaster.BCOProgram);
                Db.AddInParameter(dbCommand, FRIENDLY_NAME, DbType.String, objOfrMaster.FriendlyName);
                Db.AddInParameter(dbCommand, FRIENDLY_DATE, DbType.String, objOfrMaster.FriendlyDate);
                Db.AddInParameter(dbCommand, FRIENDLY_DESCRIPTION, DbType.String, objOfrMaster.FriendlyDescription);
                Db.AddInParameter(dbCommand, POSTING_DATE, DbType.DateTime, objOfrMaster.PostingDate);
                Db.AddInParameter(dbCommand, FINAL_DATE, DbType.DateTime, objOfrMaster.FinalDate);
                Db.AddInParameter(dbCommand, BCO_DISCLAIMER, DbType.String, objOfrMaster.BCODisclaimer);
                Db.AddInParameter(dbCommand, BOOKING_TYPE, DbType.String, objOfrMaster.BookingType);
                Db.AddInParameter(dbCommand, BOOKING_PHONE_NUMBER, DbType.String, objOfrMaster.BookingPhoneNumber);
                Db.AddInParameter(dbCommand, BOOKING_PHONE_EXT, DbType.String, objOfrMaster.BookingPhoneExt);
                Db.AddInParameter(dbCommand, BARCODE, DbType.Boolean, objOfrMaster.BarCode);
                Db.AddInParameter(dbCommand, PRINT_BCO, DbType.Boolean, objOfrMaster.PrintBCO);
                Db.AddInParameter(dbCommand, DISPLAY_BCO, DbType.Boolean, objOfrMaster.DisplayBCO);
                Db.AddInParameter(dbCommand, ONLINE_ONLY, DbType.Boolean, objOfrMaster.OnlineOnly);
                Db.AddInParameter(dbCommand, CREATED_BY, DbType.String, objOfrMaster.CreatedBy);
                Db.AddInParameter(dbCommand, ROW_NO, DbType.Int32, rowCount);
                Db.AddInParameter(dbCommand, REV_CENTER_GROUP_MAPPING, DbType.String, objOfrMaster.RevenueCenterGroupMapping);
                Db.AddInParameter(dbCommand, MULTIPLIER, DbType.String, objOfrMaster.Multiplier);
                Db.AddInParameter(dbCommand, GROUP_CODE, DbType.String, objOfrMaster.GroupCode);
                Db.AddInParameter(dbCommand, BCO_PACKAGE, DbType.String, objOfrMaster.BCOPackage);
                Db.AddInParameter(dbCommand, EXPIRATION_DATE, DbType.DateTime, objOfrMaster.ExpirationDate);
                Db.AddInParameter(dbCommand, EXPIRATION_DAYS, DbType.Byte, objOfrMaster.ExpiryDays);
                Db.AddInParameter(dbCommand, EXPIRATION_HOURS, DbType.Byte, objOfrMaster.ExpiryHours);

                using (var reader = Db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        patronSegmentId = SafeData.SafeLong(reader[RESULT], 0);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog(INSERT_OFFER_MASTER, BULK_UPDATE_DAL, ex.Message);
                patronSegmentId = -1;
            }
            return patronSegmentId;
        }

        /// <summary>
        /// Insert Offer Blackout
        /// </summary>
        /// <param name="objOfferBlackout"></param>
        /// <returns></returns>
        public static long InsertOfferBlackout(OfferBlackout objOfferBlackout, int rowCount)
        {
            long offerBlackoutId = 0;
            try
            {
                DbCommand dbCommand = Db.GetStoredProcCommand(OFR_USP_UC_BU_OfferBlackout_Insert);
                Db.AddInParameter(dbCommand, RUN_ID, DbType.Int64, objOfferBlackout.RunId);
                Db.AddInParameter(dbCommand, BlackoutType, DbType.String, objOfferBlackout.BlackoutType);
                Db.AddInParameter(dbCommand, BlackoutName, DbType.String, objOfferBlackout.BlackoutName);
                Db.AddInParameter(dbCommand, StartDate, DbType.DateTime, objOfferBlackout.StartDate);
                Db.AddInParameter(dbCommand, EndDate, DbType.DateTime, objOfferBlackout.EndDate);
                Db.AddInParameter(dbCommand, Status, DbType.String, objOfferBlackout.Status);
                Db.AddInParameter(dbCommand, ASSOCIATE_OFFERS, DbType.String, objOfferBlackout.AssociatedOffers);
                Db.AddInParameter(dbCommand, CREATED_BY, DbType.String, objOfferBlackout.CreatedBy);
                Db.AddInParameter(dbCommand, ROW_NO, DbType.Int32, rowCount);

                using (var reader = Db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        offerBlackoutId = SafeData.SafeLong(reader[RESULT], 0);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("InsertOfferBlackout", BULK_UPDATE_DAL, ex.Message);
                offerBlackoutId = -1;
            }
            return offerBlackoutId;
        }

        /// <summary>
        /// Insert BCO Package
        /// </summary>
        /// <param name="objBcoPackage"></param>
        /// <returns></returns>
        public static long InsertBcoPackage(BcoPackage objBcoPackage, int rowCount)
        {
            long bcoPackageId = 0;
            try
            {
                DbCommand dbCommand = Db.GetStoredProcCommand(OFR_USP_UC_BU_BCOPackage_Insert);
                Db.AddInParameter(dbCommand, RUN_ID, DbType.Int64, objBcoPackage.RunId);
                Db.AddInParameter(dbCommand, "@Name", DbType.String, objBcoPackage.Name);
                Db.AddInParameter(dbCommand, StartDate, DbType.DateTime, objBcoPackage.StartDate);
                Db.AddInParameter(dbCommand, EndDate, DbType.DateTime, objBcoPackage.EndDate);
                Db.AddInParameter(dbCommand, "@DisplayStartDate", DbType.DateTime, objBcoPackage.DisplayStartDate);
                Db.AddInParameter(dbCommand, "@DisplayEndDate", DbType.DateTime, objBcoPackage.DisplayEndDate);
                Db.AddInParameter(dbCommand, DESCRIPTION, DbType.String, objBcoPackage.Description);
                Db.AddInParameter(dbCommand, DISCLAIMER, DbType.String, objBcoPackage.Disclaimer);
                Db.AddInParameter(dbCommand, AssociatedCampaign, DbType.String, objBcoPackage.AssociatedCampaigns);
                Db.AddInParameter(dbCommand, FRIENDLY_DATE, DbType.String, objBcoPackage.FriendlyDate);
                Db.AddInParameter(dbCommand, CREATED_BY, DbType.String, objBcoPackage.CreatedBy);
                Db.AddInParameter(dbCommand, ROW_NO, DbType.Int32, rowCount);

                using (var reader = Db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        bcoPackageId = SafeData.SafeLong(reader[RESULT], 0);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("InsertBcoPackage", BULK_UPDATE_DAL, ex.Message);
                bcoPackageId = -1;
            }
            return bcoPackageId;
        }


        /// <summary>
        /// Insert Players
        /// </summary>
        /// <param name="objPlayersInfo"></param>
        /// <returns></returns>
        public static long InsertPlayers(PlayersInfo objPlayersInfo, long propertyId, int rowCount)
        {
            long patronSegmentId = 0;
            try
            {
                DbCommand dbCommand = Db.GetStoredProcCommand(ADD_PLAYERS_TO_SEGMENT_PROC);
                Db.AddInParameter(dbCommand, RUN_ID, DbType.Int64, objPlayersInfo.RunId);
                Db.AddInParameter(dbCommand, SEGMENT, DbType.String, objPlayersInfo.Segment);
                Db.AddInParameter(dbCommand, UNIVERSAL_ID, DbType.String, objPlayersInfo.CasinoNumber);
                Db.AddInParameter(dbCommand, CREATED_BY, DbType.String, objPlayersInfo.CreatedBy);
                Db.AddInParameter(dbCommand, PROPERTY_ID, DbType.Int64, propertyId);
                Db.AddInParameter(dbCommand, ROW_NO, DbType.Int32, rowCount);

                using (var reader = Db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        patronSegmentId = SafeData.SafeLong(reader[RESULT], 0);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("InsertPlayers", BULK_UPDATE_DAL, ex.Message);
                patronSegmentId = -1;
            }
            return patronSegmentId;
        }

        /// <summary>
        /// Insert segment offer mapping
        /// </summary>
        /// <param name="objSegmentOffer"></param>
        /// <returns></returns>
        public static long InsertSegmentOffer(SegmentOffer objSegmentOffer, int rowCount)
        {
            long segmentOfferId = 0;
            try
            {
                DbCommand dbCommand = Db.GetStoredProcCommand("OFR.USP_UC_BU_SegmentOffer_Insert");
                Db.AddInParameter(dbCommand, RUN_ID, DbType.Int64, objSegmentOffer.RunId);
                Db.AddInParameter(dbCommand, SEGMENT, DbType.String, objSegmentOffer.Segment);
                Db.AddInParameter(dbCommand, ASSOCIATE_OFFERS, DbType.String, objSegmentOffer.AssociatedOffers);
                Db.AddInParameter(dbCommand, CREATED_BY, DbType.String, objSegmentOffer.CreatedBy);
                Db.AddInParameter(dbCommand, ROW_NO, DbType.Int32, rowCount);

                using (var reader = Db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        segmentOfferId = SafeData.SafeLong(reader[RESULT], 0);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("InsertSegmentOffer", BULK_UPDATE_DAL, ex.Message);
                segmentOfferId = -1;
            }
            return segmentOfferId;
        }

        /// <summary>
        /// Inserts the player upload.
        /// </summary>
        /// <param name="runId">The run identifier.</param>
        /// <param name="objPlayersInfo">The object players information.</param>
        /// <returns></returns>
        public static long InsertPlayerUpload(long runId, DataTable objPlayersInfo)
        {
            long patronPlayerUploadId = 0;
            try
            {
                DataColumn newColumn = new DataColumn("RunId", typeof(long));
                newColumn.DefaultValue = runId;
                objPlayersInfo.Columns.Add(newColumn);

                DataColumn ProcessStatus = new DataColumn("ProcessStatus", typeof(string));
                ProcessStatus.DefaultValue = O;
                objPlayersInfo.Columns.Add(ProcessStatus);
                objPlayersInfo.AcceptChanges();

                DataColumn CreatedBy = new DataColumn("CreatedBy", typeof(string));
                CreatedBy.DefaultValue = App.CurrentUserId;
                objPlayersInfo.Columns.Add(CreatedBy);
                objPlayersInfo.AcceptChanges();

                DataColumn CreatedDate = new DataColumn("CreatedDate", typeof(DateTime));
                CreatedDate.DefaultValue = DateTime.Now;
                objPlayersInfo.Columns.Add(CreatedDate);
                objPlayersInfo.AcceptChanges();

                DataColumn UpdatedBy = new DataColumn("UpdatedBy", typeof(string));
                UpdatedBy.DefaultValue = App.CurrentUserId;
                objPlayersInfo.Columns.Add(UpdatedBy);
                objPlayersInfo.AcceptChanges();

                DataColumn UpdatedDate = new DataColumn("UpdatedDate", typeof(DateTime));
                UpdatedDate.DefaultValue = DateTime.Now;
                objPlayersInfo.Columns.Add(UpdatedDate);
                objPlayersInfo.AcceptChanges();

                DataColumn PropertyID = new DataColumn("PropertyID", typeof(long));
                PropertyID.DefaultValue = App.UserDefaultPropId;
                objPlayersInfo.Columns.Add(PropertyID);
                objPlayersInfo.AcceptChanges();


                DbCommand dbCommand = Db.GetSqlStringCommand(STRINGCOMMAND);
                dbCommand.Connection = Db.CreateConnection();
                dbCommand.Connection.Open();
                long countStart = System.Convert.ToInt32(dbCommand.ExecuteScalar());

                // Create the SqlBulkCopy object. 
                // Note that the column positions in the source DataTable 
                // match the column positions in the destination table so 
                // there is no need to map columns. 
                using (SqlBulkCopy bulkCopy = new SqlBulkCopy(Db.ConnectionString))
                {
                    bulkCopy.DestinationTableName = "OFR.UC_BU_PlayerUpload";
                    try
                    {
                        bulkCopy.ColumnMappings.Add("RunId", "RunId");
                        bulkCopy.ColumnMappings.Add("ProcessStatus", "ProcessStatus");
                        bulkCopy.ColumnMappings.Add("Campaign ID", "CampaignID");
                        bulkCopy.ColumnMappings.Add("Segment Name", "Segment");
                        bulkCopy.ColumnMappings.Add("Player ID", "CasinoNumber");
                        bulkCopy.ColumnMappings.Add("CreatedBy", "CreatedBy");
                        bulkCopy.ColumnMappings.Add("UpdatedBy", "UpdatedBy");
                        bulkCopy.ColumnMappings.Add("CreatedDate", "CreatedDate");
                        bulkCopy.ColumnMappings.Add("UpdatedDate", "UpdatedDate");
                        bulkCopy.ColumnMappings.Add("RowNo", "RowNo");
                        bulkCopy.ColumnMappings.Add("PropertyID", "PropertyID");
                        // Write from the source to the destination.
                        bulkCopy.WriteToServer(objPlayersInfo);
                    }
                    catch (Exception ex)
                    {
                        ErrorLoggerDal.ErrorLog("InsertPlayerUpload", "ATI.Loyalty.OfferImport.InsertPlayerUpload", ex.Message);
                    }
                    // Perform a final count on the destination 
                    // table to see how many rows were added.
                    long countEnd = System.Convert.ToInt32(dbCommand.ExecuteScalar());
                    patronPlayerUploadId = countEnd - countStart;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("InsertPlayerUpload", "ATI.Loyalty.OfferImport.InsertPlayerUpload", ex.Message);
                patronPlayerUploadId = -1;
            }
            return patronPlayerUploadId;
        }

        /// <summary>
        /// Get List Of Batch ID / Run ID / Execution ID
        /// </summary>
        /// <returns></returns>
        public static List<OnboardingRun> GetPreviousBulkUpdates()
        {
            var retList = new List<OnboardingRun>();
            try
            {
                var dbCommand = Db.GetStoredProcCommand(USP_UC_BU_OnboardingRun_GetAll);

                using (var reader = Db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var item = new OnboardingRun
                        {
                            RunId = SafeData.SafeLong(reader[runId], 0),
                            StrRunId = Convert.ToString(SafeData.SafeLong(reader[runId], 0)),
                            FileName = SafeData.SafeString(reader[FileName]),
                            UpdateType = SafeData.SafeLong(reader[UpdateType], 0)
                        };
                        retList.Add(item);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("GetPreviousBulkUpdates", BULK_UPDATE_DAL, ex.Message);
                retList.Clear();
            }
            return retList;
        }

        /// <summary>
        /// Insert Player Barcode Data
        /// </summary>
        /// <param name="objSegmentOffer"></param>
        /// <returns>long value</returns>
        public static long InsertPlayerBarcode(PlayerBarcode objPlayerBarcode, int rowCount)
        {
            long PlayerBarcodeId = 0;
            try
            {
                DbCommand dbCommand = Db.GetStoredProcCommand("[OFR].[USP_UC_BU_PlayerBarcode_Insert]");
                Db.AddInParameter(dbCommand, "@RunId", DbType.Int64, objPlayerBarcode.RunId);
                Db.AddInParameter(dbCommand, "@PlayerId", DbType.String, objPlayerBarcode.CasinoNumber);
                Db.AddInParameter(dbCommand, OFFER_ID, DbType.Int64, objPlayerBarcode.OfferId);
                Db.AddInParameter(dbCommand, "@Barcode", DbType.String, objPlayerBarcode.Barcode);
                Db.AddInParameter(dbCommand, CREATED_BY, DbType.String, objPlayerBarcode.CreatedBy);
                Db.AddInParameter(dbCommand, ROW_NO, DbType.String, rowCount);

                using (var reader = Db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        PlayerBarcodeId = SafeData.SafeLong(reader[RESULT], 0);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("InsertPlayerBarcode", BULK_UPDATE_DAL, ex.Message);
                PlayerBarcodeId = -1;
            }
            return PlayerBarcodeId;
        }

        #endregion

        #region Process
        public static bool ProcessAll(long runId)
        {
            bool result = false;
            try
            {
                int _index = 0;
                List<long> _uploadIdList = new List<long>();
                SqlDatabase database = new SqlDatabase(Db.ConnectionString);
                using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, TimeSpan.MaxValue))
                {
                    #region Process Campaign
                    _uploadIdList = GetBatchProcessID(App.RunId, Constants.UpdateTypesCampaigns);
                    if (!_uploadIdList.IsNullOrEmpty())
                        ProcessCampaignUpdate(runId, database);
                    #endregion

                    #region Process Segment
                    _uploadIdList = new List<long>();
                    _uploadIdList = GetBatchProcessID(App.RunId, Constants.UpdateTypesSegments);
                    if (!_uploadIdList.IsNullOrEmpty())
                        ProcessSegmentUpdate(runId, database);
                    #endregion

                    #region Process BCO Package
                    _index = 0;
                    _uploadIdList = new List<long>();
                    _uploadIdList = GetBatchProcessID(App.RunId, Constants.UpdateTypesBcoPackage);
                    while (_index < _uploadIdList.Count)
                    {
                        ProcessBCOPackageUpdate(_uploadIdList[_index]);
                        _index++;
                    }
                    #endregion

                    #region Process Offer 
                    _uploadIdList = new List<long>();
                    _uploadIdList = GetBatchProcessID(App.RunId, Constants.UpdateTypesSegmentToOffer);
                    if (!_uploadIdList.IsNullOrEmpty())
                        ProcessOfferMasterUpdate(runId, database);
                    #endregion

                    #region Process Offer Blackout
                    _uploadIdList = new List<long>();
                    _uploadIdList = GetBatchProcessID(App.RunId, Constants.UpdateTypesOfferBlackOut);
                    if (!_uploadIdList.IsNullOrEmpty())
                        ProcessOfferBlackoutUpdate(runId, database);
                    #endregion

                    #region Process Player Offer
                    //_index = 0;
                    _uploadIdList = new List<long>();
                    _uploadIdList = GetBatchProcessID(App.RunId, Constants.UpdateTypesPlayers);
                    if (!_uploadIdList.IsNullOrEmpty())
                        ProcessPlayerOfferUpdate(runId, database);
                    #endregion

                    #region Process Player Barcode
                    //_index = 0;
                    _uploadIdList = new List<long>();
                    _uploadIdList = GetBatchProcessID(App.RunId, Constants.UpdateTypesPlayerBarcode);
                    if (!_uploadIdList.IsNullOrEmpty())
                        ProcessPlayerBarcodeUpdate(runId, database);
                    #endregion

                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Caught an exception, Rolling back complete Batch with Id {runId} having reason {ex.ToString()}", $"BulkUploadDAL | ProcessAll");
            }
            return result;
        }
        private static void ProcessCampaignUpdate(long runId, SqlDatabase database)
        {
            try
            {
                DbCommand dbCommand = Db.GetStoredProcCommand("OFR.usp_UC_BU_ProcessCampaignByRunID_mrg");
                dbCommand.CommandTimeout = _bulkConnectionTimeout;
                database.AddInParameter(dbCommand, "@RunID", DbType.Int64, runId);
                database.ExecuteScalar(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("ProcessCampaignUpdate", BULK_UPDATE_DAL, ex.ToString());
                throw ex;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runId"></param>
        /// <returns></returns>
        private static bool ProcessSegmentUpdate(long runId, SqlDatabase database)
        {
            bool result = false;
            try
            {
                DbCommand dbCommand = Db.GetStoredProcCommand("ofr.usp_UC_BU_ProcessSegmentByRunID_mrg");
                dbCommand.CommandTimeout = _bulkConnectionTimeout;
                database.AddInParameter(dbCommand, "@RunID", DbType.Int64, runId);
                database.ExecuteScalar(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("ProcessSegmentUpdate", BULK_UPDATE_DAL, ex.ToString());
                result = false;
            }
            return result;
        }

        /// <summary>
        /// Get Process Status of Offer Master
        /// </summary>
        /// <param name="runId"></param>
        /// <returns></returns>
        private static void ProcessOfferMasterUpdate(long runId, SqlDatabase database)
        {
            try
            {
                DbCommand dbCommand = Db.GetStoredProcCommand("ofr.usp_UC_BU_ProcessMasterOfferByRunID_mrg");
                dbCommand.CommandTimeout = _bulkConnectionTimeout;
                database.AddInParameter(dbCommand, "@RunID", DbType.Int64, runId);
                database.ExecuteScalar(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("ProcessOfferMasterUpdate", BULK_UPDATE_DAL, ex.ToString());
                throw ex;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runId"></param>
        /// <returns></returns>
        private static void ProcessOfferBlackoutUpdate(long RunId, SqlDatabase database)
        {
            try
            {
                DbCommand dbCommand = Db.GetStoredProcCommand("ofr.usp_UC_BU_ProcessOfferBlackoutByRunId_mrg");
                dbCommand.CommandTimeout = _bulkConnectionTimeout;
                database.AddInParameter(dbCommand, "@RunID", DbType.Int64, RunId);
                database.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("ProcessOfferBlackoutUpdate", BULK_UPDATE_DAL, ex.ToString());
                throw ex;
            }
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="runId"></param>
        /// <returns></returns>
        private static bool ProcessBCOPackageUpdate(long ID)
        {
            bool result;
            try
            {
                DbCommand dbCommand = Db.GetStoredProcCommand("ofr.USP_UC_BU_ProcessBCOPackageByID");
                dbCommand.CommandTimeout = _bulkConnectionTimeout;
                Db.AddInParameter(dbCommand, "@ID", DbType.Int64, ID);
                result = Convert.ToBoolean(Db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("ProcessBCOPackageUpdate", BULK_UPDATE_DAL, ex.Message);
                result = false;
            }
            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runId"></param>
        /// <returns></returns>
        private static void ProcessPlayerOfferUpdate(long RunId, SqlDatabase database)
        {
            try
            {
                DbCommand dbCommand = Db.GetStoredProcCommand("ofr.usp_UC_BU_ProcessPlayerOfferByRunId_mrg");
                dbCommand.CommandTimeout = _bulkConnectionTimeout;
                database.AddInParameter(dbCommand, RunID, DbType.Int64, RunId);
                database.AddInParameter(dbCommand, UserPropertyId, DbType.Int64, App.UserDefaultPropId);
                database.AddInParameter(dbCommand, IsDapOverrideGranted, DbType.Boolean, App.IsDAPOVERRIDEGranted);
                database.AddInParameter(dbCommand, IsPermitted, DbType.Boolean, App.IsAssignBulkPrivateOfferGranted);
                database.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("ProcessPlayerOfferUpdate", BULK_UPDATE_DAL, ex.ToString());
                throw ex;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runId"></param>
        /// <returns></returns>
        private static void ProcessPlayerBarcodeUpdate(long RunId, SqlDatabase database)
        {
            try
            {
                DbCommand dbCommand = Db.GetStoredProcCommand("ofr.usp_UC_BU_ProcessPlayerBarcodeByRunID_mrg");
                dbCommand.CommandTimeout = _bulkConnectionTimeout;
                database.AddInParameter(dbCommand, RunID, DbType.Int64, RunId);
                database.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("ProcessPlayerBarcodeUpdate", BULK_UPDATE_DAL, ex.ToString());
                throw ex;
            }
        }
        /// <summary>
        /// Processes the player upload update.
        /// </summary>
        /// <param name="RunID">The run identifier.</param>
        /// <returns></returns>
        public static bool ProcessPlayerUploadUpdate(long RunId)
        {
            bool result = false;
            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, TimeSpan.MaxValue))
            {
                using (DbCommand dbCommand = Db.GetStoredProcCommand("ofr.USP_UC_BU_ProcessPlayerUploadByID"))
                {
                    dbCommand.CommandTimeout = 0; ;
                    Db.AddInParameter(dbCommand, RunID, DbType.Int64, RunId);
                    Db.AddInParameter(dbCommand, UserPropertyId, DbType.Int64, App.UserDefaultPropId);
                    Db.AddInParameter(dbCommand, IsDapOverrideGranted, DbType.Boolean, App.IsDAPOVERRIDEGranted);
                    Db.AddInParameter(dbCommand, IsPermitted, DbType.Boolean, App.IsAssignBulkPrivateOfferGranted);
                    try
                    {
                        result = Convert.ToBoolean(Db.ExecuteScalar(dbCommand));
                    }
                    catch (Exception ex)
                    {
                        ErrorLoggerDal.ErrorLog("ProcessPlayerUploadUpdate", "ATI.Loyalty.OfferImport.BulkUpdateDal", ex.Message);
                        result = false;
                    }
                }
                scope.Complete();
            }
            return result;
        }
        #endregion


        /// <summary>
        /// 
        /// </summary>
        /// <param name="runId"></param>
        /// <returns></returns>
        public static Progress GetBatchProgress(long runId)
        {
            var result = new Progress();
            try
            {
                DbCommand dbCommand = Db.GetStoredProcCommand("OFR.USP_UC_BU_GetProgress");
                Db.AddInParameter(dbCommand, RUN_ID, DbType.Int64, runId);
                dbCommand.CommandTimeout = _bulkConnectionTimeout;
                using (var reader = Db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var item = new Progress
                        {
                            TotalCount = SafeData.SafeInt(reader["BatchSize"], 0),
                            OpenCount = SafeData.SafeInt(reader["Open"], 0),
                            ErrorCount = SafeData.SafeInt(reader["Error"], 0),
                            ProcessedCount = SafeData.SafeInt(reader["Processed"], 0),
                        };

                        result = item;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("GetBatchProgress", BULK_UPDATE_DAL, ex.Message);
                return result;
            }
            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runId"></param>
        /// <returns></returns>
        public static List<long> GetBatchProcessID(long runId, string SheetType)
        {
            var result = new List<long>();
            try
            {
                DbCommand dbCommand = Db.GetStoredProcCommand("OFR.USP_UC_BU_GetProcessID");
                Db.AddInParameter(dbCommand, RUN_ID, DbType.Int64, runId);
                Db.AddInParameter(dbCommand, "@SheetType", DbType.AnsiString, SheetType);
                dbCommand.CommandTimeout = _bulkConnectionTimeout;
                using (var reader = Db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        result.Add(SafeData.SafeInt(reader["ID"], 0));
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog($"GetBatchProcessID : {SheetType}", BULK_UPDATE_DAL, ex.Message);
                return result;
            }
            return result;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runId"></param>
        /// <returns></returns>
        public static bool ReprocessUploadByRunID(long runId)
        {
            bool result = false;
            try
            {
                DbCommand dbCommand = Db.GetStoredProcCommand("ofr.USP_UC_BU_ReprocessUploadByRunID");
                Db.AddInParameter(dbCommand, RunID, DbType.Int64, runId);
                result = Convert.ToBoolean(Db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("ReprocessUploadByRunID", BULK_UPDATE_DAL, ex.Message);
                result = false;
            }
            return result;
        }

        /// <summary>
        /// To Get All Errors.
        /// </summary>
        /// <param name="runId"></param>
        /// <returns></returns>
        public static List<Errors> GetAllErrors(long runId)
        {
            var result = new List<Errors>();
            try
            {
                DbCommand dbCommand = Db.GetStoredProcCommand("OFR.USP_UC_BU_GetAllErrors");
                Db.AddInParameter(dbCommand, RunID, DbType.Int64, runId);
                using (var reader = Db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var item = new Errors
                        {
                            Origin = SafeData.SafeString(reader["Origin"]),
                            Comments = SafeData.SafeString(reader["Comments"])
                        };
                        result.Add(item);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("GetAllErrors", BULK_UPDATE_DAL, ex.Message);
                return result;
            }
            return result;
        }

        /// <summary>
        /// Gets the name of the report server.
        /// </summary>
        /// <param name="strConfigCode">The string configuration code.</param>
        /// <returns></returns>
        public static string GetReportServerName(string strConfigCode)
        {
            string objInfo = null;

            DbCommand dbCommand = Db.GetStoredProcCommand("USP_UC_X_Config_Get");

            if (string.IsNullOrEmpty(strConfigCode) == false)
            {
                Db.AddInParameter(dbCommand, "@ConfigCode", DbType.String, strConfigCode);
            }
            try
            {
                using (IDataReader dataReader = Db.ExecuteReader(dbCommand))
                {
                    objInfo = ReaderToList(dataReader);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("GetReportServerName", BULK_UPDATE_DAL, ex.Message);
                return objInfo;
            }
            return objInfo;
        }

        /// <summary>
        /// Readers to list.
        /// </summary>
        /// <param name="dataReader">The data reader.</param>
        /// <returns></returns>
        internal static string ReaderToList(IDataReader dataReader)
        {
            string objInfo = null;

            try
            {
                if (dataReader != null)
                {
                    while (dataReader.Read())
                    {
                        string strConfigCode = DataParser.GetSafeString(dataReader, "ConfigCode", string.Empty);

                        if (string.IsNullOrEmpty(strConfigCode) == false)
                        {
                            if (strConfigCode.ToUpper() == "REPORTSERVER")
                            {
                                objInfo = DataParser.GetSafeString(dataReader, "ConfigValue1", string.Empty);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("ReaderToList", BULK_UPDATE_DAL, ex.Message);
                return objInfo;
            }
            return objInfo;
        }

        /// <summary>
        /// Gets all campaign list.
        /// </summary>
        /// <returns></returns>
        public static List<Campaign> GetAllCampaignList()
        {
            var result = new List<Campaign>();
            DbCommand dbCommand = Db.GetStoredProcCommand("OFR.USP_UC_X_Campaign_GetListAll");
            try
            {
                using (var reader = Db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new Campaign
                        {
                            CampaignID = DataParser.GetSafeLong(reader, "CampaignID", 0),
                            CampaignName = DataParser.GetSafeString(reader, "CampaignName", string.Empty),
                            CampaignCode = DataParser.GetSafeString(reader, "CampaignCode", string.Empty),

                        };
                        result.Add(data);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("GetAllCampaignList", BULK_UPDATE_DAL, ex.Message);
            }
            return result;
        }
    }
}
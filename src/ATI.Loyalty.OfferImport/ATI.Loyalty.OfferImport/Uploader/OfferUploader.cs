using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.OfferImport.Common;
using ATI.Loyalty.OfferImport.DAL;
using ATI.Loyalty.OfferImport.Entities;
using ATI.Loyalty.OfferImport.Logging;
using ATI.Loyalty.OfferImport.Properties;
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
    public class OfferUploader : BaseUploader
    {
        #region Private Constant
        private const string UPLOADING_MASTER_DATA = "Start - uploading offers master data.";
        private const string OFFER_NAME_STR = "Offer name : {0}";
        private const string OFFER_NAME_STRNG = "Offer Name";
        private const string PROP_PROPGROUP = "Property/Property Group";
        private const string OFFER_TYPE = "Offer Type";
        private const string SUB_TYPE = "Sub Type";
        private const string VALUE = "Value";
        private const string PRINTABLE = "Printable";
        private const string Y = "Y";
        private const string RESERVABLE = "Reservable";
        private const string PARTIALLY_REDEEMABLE = "Paritally Redeemable";
        private const string IS_KIOSK = "Is Kiosk";
        private const string KIOSK_DISTRIBUTION_CHANNEL = "Kiosk";
        private const string DESCRIPTION = "Description";
        private const string ALTERNATE_DESCRIPTION = "Alternate Description";
        private const string DISCLAIMER = "Disclaimer";
        private const string DISTRIBUTION_CHANNEL = "Distribution Channel";
        private const string BILLING_DEPT = "Billing Department";
        private const string EVENT_CODE = "Event Code";
        private const string OFFER_NUM = "Offer #";
        private const string REV_CEN_GRP_MAPPING = "Revenue Center Group Mapping";
        private const string GEN_OFFER = "General Offer";
        private const string GEN_OFFER_BARCODE = "General Offer Barcode";
        private const string BOYD = "Boyd";
        private const string RESNET_CODE = "ResNet Code";
        private const string YIELD_RANK = "Yield Rank";
        private const string ENTRIES = "Entries";
        private const string MYSTERY_PRIZE = "Mystery Prize";
        private const string SWEEP_STAKES = "Sweepstakes";
        private const string REQUIRE_OFFER_RED = "Require Offer Redemption";
        private const string DAYS_TO_EXPIRE = "Days to Expire";
        private const string DAYS_TO_QUALIFY = "Days to Qualify";
        private const string PLAY_AMOUNT = "Play Amount";
        private const string INCREMENT = "Increment";
        private const string ASSOCIATE_PLAYERS = "Associate Players";
        private const string BCO_PROGRAM = "BCO Program";
        private const string BCO_PACKAGE = "BCO Package";
        private const string FRIENDLY_NAME = "Friendly Name";
        private const string FRIENDLY_DATE = "Friendly Date";
        private const string FRIENDLY_DESCRIPTION = "Friendly Description";
        private const string POSTING_DATE = "Posting Date";
        private const string FINAL_DATE = "Final Date";
        private const string BCO_DISCLAIMER = "BCO Disclaimer";
        private const string BOOKING_TYPE = "Booking Type";
        private const string BOOKING_PHONE_NUM = "Booking Phone #";
        private const string BOOKING_PHONE_EXT = "Booking Phone Ext";
        private const string BAR_CODE = "Bar Code";
        private const string PRINT_BCO = "Print from BCO";
        private const string DISPLAY_BCO = "Display at BCO";
        private const string ONLINE_ONLY = "Online Only";
        private const string MULTIPLIER = "Multiplier";
        private const string GROUP_CODE = "Group Code";
        private const string VALID_DAYS = "Valid Days";
        private const char SEMI_COLON = ';';
        private const string MONDAY = "monday";
        private const string TUESDAY = "tuesday";
        private const string WEDNESDAY = "wednesday";
        private const string THURSDAY = "thursday";
        private const string FRIDAY = "friday";
        private const string SATURDAY = "saturday";
        private const string SUNDAY = "sunday";
        private const string VALID_FROM_DATE = "Valid From Date";
        private const string VALID_FROM_TIME = "Valid From Time";
        private const string VALID_TO_DATE = "Valid To Date";
        private const string VALID_TO_TIME = "Valid To Time";
        private const string PROMO = "Promo";
        private const string EXPIRATION_DATE = "Expiration Date";
        private const string EXPIRATION_TIME = "Expiration Time";
        private const string OFFER_UPLOAD_END = "End - uploaded offer data.";
        private const string UPLOAD_OFFER = "UploadOffer";
        private const string OFFER_UPLOADER = "ATI.Loyalty.OfferImport.OfferUploader";
        private const string EXPIRATION_DAYS = "Expiry Days/Hours";
        private const string EXPIRATION_TYPE = "Expiry Type (D/H)";
        private const string VISIBLE_BEFORE_DAYS = "Visible Before Days";
        private const char DAY = 'D';
        private const char HOUR = 'H';
        private const string IsPrivate = "Is Private";
        private const string INVALID = "Invalid";
        #endregion
        /// <summary>
        /// Begins the upload.
        /// </summary>
        /// <param name="dt">The dt.</param>
        public override void BeginUpload(DataTable dt)
        {
            base.BeginUpload(dt, Constants.UpdateTypesOffers, UploadOffer);
        }

        /// <summary>
        /// Uploads the offer.
        /// </summary>
        protected void UploadOffer()
        {
            List<object> listOfferMaster = new List<object>();
            lock (App.LockString)
            {
                App.TotalCount += DtExcelData.Rows.Count;
                App.ProcessedSheetCount++;
            }
            App.MResetEvent.WaitOne();
            int rowIndex = -1;
            int rowCount = 1;
            try
            {
                LoggingManager.WriteInfo(UPLOADING_MASTER_DATA);
                foreach (DataRow line in DtExcelData.Rows)
                {

                    if (App.IsUploadCancel)
                        break;
                    rowIndex++;
                    rowCount++;
                    if (!BulkUploadUtlity.AreAllColumnsEmpty(line))
                    {
                        LoggingManager.WriteInfo(String.Format(OFFER_NAME_STR, line[OFFER_NAME_STRNG]));

                        var offersMaster = new OffersMaster();
                        offersMaster.RunId = App.RunId;
                        offersMaster.OfferName = Convert.ToString(line[OFFER_NAME_STRNG]);
                        offersMaster.Property = Convert.ToString(line[PROP_PROPGROUP]);
                        offersMaster.OfferType = Convert.ToString(line[OFFER_TYPE]);
                        offersMaster.OfferSubType = Convert.ToString(line[SUB_TYPE]);
                        offersMaster.VisibleBeforeDays = line[VISIBLE_BEFORE_DAYS] == DBNull.Value
                            ? (long?)null
                            : Convert.ToInt64(line[VISIBLE_BEFORE_DAYS]);
                        offersMaster.Amount = line[VALUE] == DBNull.Value
                            ? (decimal?)null
                            : Convert.ToDecimal(line[VALUE]);
                        offersMaster.Printable = Convert.ToString(line[PRINTABLE]) == Y;
                        offersMaster.Reservable = Convert.ToString(line[RESERVABLE]) == Y;
                        offersMaster.AllowPartialRedemption = Convert.ToString(line[PARTIALLY_REDEEMABLE]) == Y;
                        offersMaster.Description = Convert.ToString(line[DESCRIPTION]);
                        offersMaster.ShortDescription = Convert.ToString(line[ALTERNATE_DESCRIPTION]);
                        offersMaster.Disclaimer = Convert.ToString(line[DISCLAIMER]);

                        offersMaster.DistributionChannel = Convert.ToString(line[DISTRIBUTION_CHANNEL]);
                        List<string> _distributionChannel = !string.IsNullOrEmpty(offersMaster.DistributionChannel) ? offersMaster.DistributionChannel.Split(SEMI_COLON).ToList() : new List<string>();
                        _distributionChannel.Remove(KIOSK_DISTRIBUTION_CHANNEL);
                        if (Convert.ToString(line[IS_KIOSK]) == Y)
                        {
                            _distributionChannel.Add(KIOSK_DISTRIBUTION_CHANNEL);
                        }
                        else if (Convert.ToString(line[IS_KIOSK]) != Y && _distributionChannel.Contains(KIOSK_DISTRIBUTION_CHANNEL))
                        {
                            _distributionChannel.Remove(KIOSK_DISTRIBUTION_CHANNEL);
                        }

                        offersMaster.IsPrivate = Convert.ToString(line[IsPrivate]).Equals(Y, StringComparison.InvariantCultureIgnoreCase) ? true : false;                       
                        offersMaster.DistributionChannel = string.Join(SEMI_COLON.ToString(), _distributionChannel);

                        offersMaster.BillingDepartment = Convert.ToString(line[BILLING_DEPT]);
                        offersMaster.EventCode = Convert.ToString(line[EVENT_CODE]);
                        offersMaster.OfferID = line[OFFER_NUM] == DBNull.Value
                            ? (long?)null
                            : Convert.ToInt64(line[OFFER_NUM]);
                        offersMaster.RevenueCenterGroupMapping = Convert.ToString(line[REV_CEN_GRP_MAPPING]);
                        offersMaster.GeneralOffer = Convert.ToString(line[GEN_OFFER]) == Y;
                        if (Convert.ToString(line[GEN_OFFER]) == Y)
                        {
                            offersMaster.GeneralOfferBarcode = Convert.ToString(line[GEN_OFFER_BARCODE]);
                        }
                        else
                        {
                            offersMaster.GeneralOfferBarcode = null;
                        }

                        if (App.ApplicationMode == BOYD)
                        {

                            offersMaster.ResnetCode = Convert.ToString(line[RESNET_CODE]);
                            offersMaster.YieldRank = Convert.ToString(line[YIELD_RANK]);
                            offersMaster.Entries = line[ENTRIES] == DBNull.Value
                                ? (int?)null
                                : Convert.ToInt32(line[ENTRIES]);
                            offersMaster.MysteryPrize = Convert.ToString(line[MYSTERY_PRIZE]);
                            offersMaster.SweepTakes = Convert.ToString(line[SWEEP_STAKES]);
                            offersMaster.ReqOfferRedemption = Convert.ToString(line[REQUIRE_OFFER_RED]) == Y;
                            offersMaster.DaysToExpire = line[DAYS_TO_EXPIRE] == DBNull.Value
                                ? (int?)null
                                : Convert.ToInt32(line[DAYS_TO_EXPIRE]);
                            offersMaster.DaysToQualify = line[DAYS_TO_QUALIFY] == DBNull.Value
                                ? (int?)null
                                : Convert.ToInt32(line[DAYS_TO_QUALIFY]);
                            offersMaster.PlayAmount = line[PLAY_AMOUNT] == DBNull.Value
                                ? (decimal?)null
                                : Convert.ToDecimal(line[PLAY_AMOUNT]);
                            offersMaster.Increment = line[INCREMENT] == DBNull.Value
                                ? (decimal?)null
                                : Convert.ToDecimal(line[INCREMENT]);
                            offersMaster.AssociatePlayers = Convert.ToString(line[ASSOCIATE_PLAYERS]);
                            offersMaster.BCOProgram = Convert.ToString(line[BCO_PROGRAM]);
                            offersMaster.BCOPackage = Convert.ToString(line[BCO_PACKAGE]);
                            offersMaster.FriendlyName = Convert.ToString(line[FRIENDLY_NAME]);
                            offersMaster.FriendlyDate = Convert.ToString(line[FRIENDLY_DATE]);
                            offersMaster.FriendlyDescription = Convert.ToString(line[FRIENDLY_DESCRIPTION]);
                            offersMaster.PostingDate = line[POSTING_DATE] == DBNull.Value
                                ? (DateTime?)null
                                : Convert.ToDateTime(line[POSTING_DATE]);
                            offersMaster.FinalDate = line[FINAL_DATE] == DBNull.Value
                                ? (DateTime?)null
                                : Convert.ToDateTime(line[FINAL_DATE]);
                            offersMaster.BCODisclaimer = Convert.ToString(line[BCO_DISCLAIMER]);
                            offersMaster.BookingType = Convert.ToString(line[BOOKING_TYPE]);

                            offersMaster.BookingPhoneNumber = Convert.ToString(line[BOOKING_PHONE_NUM]);
                            offersMaster.BookingPhoneExt = Convert.ToString(line[BOOKING_PHONE_EXT]);
                            offersMaster.BarCode = Convert.ToString(line[BAR_CODE]) == Y;
                            offersMaster.PrintBCO = Convert.ToString(line[PRINT_BCO]) == Y;
                            offersMaster.DisplayBCO = Convert.ToString(line[DISPLAY_BCO]) == Y;
                            offersMaster.OnlineOnly = Convert.ToString(line[ONLINE_ONLY]) == Y;
                            offersMaster.Multiplier = Convert.ToString(line[MULTIPLIER]);
                            offersMaster.GroupCode = Convert.ToString(line[GROUP_CODE]);

                        }

                        offersMaster.CreatedBy = App.CurrentUserId;
                        offersMaster.CreatedDate = DateTime.Now;
                        offersMaster.ValidDays = Convert.ToString(line[VALID_DAYS]);

                        #region Days

                        string[] days = offersMaster.ValidDays.ToLower().Split(SEMI_COLON);
                        offersMaster.ValidMonday = days.Contains(MONDAY);
                        offersMaster.ValidTuesday = days.Contains(TUESDAY);
                        offersMaster.ValidWednesday = days.Contains(WEDNESDAY);
                        offersMaster.ValidThursday = days.Contains(THURSDAY);
                        offersMaster.ValidFriday = days.Contains(FRIDAY);
                        offersMaster.ValidSaturday = days.Contains(SATURDAY);
                        offersMaster.ValidSunday = days.Contains(SUNDAY);

                        #endregion

                        #region Date & Time
                        DateTime dt = Convert.ToDateTime(line[VALID_FROM_DATE] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(line[VALID_FROM_DATE]));
                        DateTime tt = Convert.ToDateTime(line[VALID_FROM_TIME] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(line[VALID_FROM_TIME]));
                        offersMaster.AvailableStartDate = dt.Add(tt.TimeOfDay);

                        dt = Convert.ToDateTime(line[VALID_TO_DATE] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(line[VALID_TO_DATE]));
                        tt = Convert.ToDateTime(line[VALID_TO_TIME] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(line[VALID_TO_TIME]));
                        offersMaster.AvailableEndDate = dt.Add(tt.TimeOfDay);

                        if (offersMaster.OfferType == PROMO)
                        {
                            if (!(string.IsNullOrEmpty(Convert.ToString(line[EXPIRATION_DATE])) || string.IsNullOrEmpty(Convert.ToString(line[EXPIRATION_TIME])) || !BulkUploadUtlity.IsValidDateTime(Convert.ToString(line[EXPIRATION_TIME])) || !BulkUploadUtlity.IsValidDateTime(Convert.ToString(line[EXPIRATION_DATE]))))
                            {
                                dt = Convert.ToDateTime(line[EXPIRATION_DATE] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(line[EXPIRATION_DATE]));
                                tt = Convert.ToDateTime(line[EXPIRATION_TIME] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(line[EXPIRATION_TIME]));
                                offersMaster.ExpirationDate = dt.Add(tt.TimeOfDay);
                                if (offersMaster.ExpirationDate < offersMaster.AvailableEndDate)
                                {
                                    offersMaster.ExpirationDate = null;
                                }
                            }

                            if (line[EXPIRATION_TYPE] != DBNull.Value && line[EXPIRATION_TYPE].ToString().Length == 1)
                            {
                                offersMaster.ExpirationType = Convert.ToChar(line[EXPIRATION_TYPE]);
                            }

                            if (offersMaster.ExpirationType != null && char.ToUpperInvariant(offersMaster.ExpirationType.Value) == DAY)
                            {
                                offersMaster.ExpiryDays = line[EXPIRATION_DAYS] == DBNull.Value ? (byte?)null : Convert.ToByte(line[EXPIRATION_DAYS]);
                            }
                            else if (offersMaster.ExpirationType != null && char.ToUpperInvariant(offersMaster.ExpirationType.Value) == HOUR)
                            {
                                offersMaster.ExpiryHours = line[EXPIRATION_DAYS] == DBNull.Value ? (byte?)null : Convert.ToByte(line[EXPIRATION_DAYS]);
                            }

                            if (offersMaster.ExpirationDate != null)
                            {
                                offersMaster.ExpiryHours = null;
                                offersMaster.ExpiryDays = null;
                            }
                            else if (offersMaster.ExpiryHours != null || offersMaster.ExpiryDays != null)
                            {
                                offersMaster.ExpirationDate = null;
                            }

                            
                        }
                        offersMaster.ProcessStatus = "O";
                        offersMaster.ProcessStatusDate = DateTime.Now;
                        offersMaster.Printable = false;
                        offersMaster.Reservable = false;
                        offersMaster.AllowPartialRedemption = true;
                        offersMaster.RowNo = rowCount;
                        listOfferMaster.Add(offersMaster);
                        #endregion
                    }
                }
                if (!listOfferMaster.IsNullOrEmpty())
                {
                    long offerMasterId = BulkUpdateDal.BulkUpload(listOfferMaster, GetOfferMasterDataTable(), "OFR.UC_BU_OfferMaster"); //BulkUpdateDal.InsertOfferMaster(offersMaster, rowCount);
                    if (offerMasterId <= 0)
                    {
                        App.ProcessedCount--;
                        App.LstError.Add(new ErrorLog { ErrorString = string.Format(Constants.OfferUploadErrorGeneric, Convert.ToString(rowIndex)) });
                    }

                    UploadIdList.Add(offerMasterId);
                    lock (App.LockString)
                        App.ProcessedCount++;
                    UpdateProgress(App.ProcessedCount);
                    LoggingManager.WriteInfo(OFFER_UPLOAD_END);
                }
                else
                {
                    LoggingManager.WriteInfo("No Offer Masters to upload.");
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog(UPLOAD_OFFER, OFFER_UPLOADER, ex.Message);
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
                base.ShowOldUpdate(runId, dt, Constants.UpdateTypesOffers);
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("ShowOldUpdate", OFFER_UPLOADER, ex.Message);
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
                LoggingManager.WriteInfo("Start - validating Offer data.");

                if (!(dt.Columns.Contains(OFFER_NUM)))
                    BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"[{OFFER_NUM}] {Resource.ColumnIsRequired}");

                if (!(dt.Columns.Contains(OFFER_NAME_STRNG)))
                    BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"[{OFFER_NAME_STRNG}] {Resource.ColumnIsRequired}");

                if (!(dt.Columns.Contains(PROP_PROPGROUP)))
                    BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"[{PROP_PROPGROUP}] {Resource.ColumnIsRequired}");

                if (!(dt.Columns.Contains(OFFER_TYPE)))
                    BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"[{OFFER_TYPE}] {Resource.ColumnIsRequired}");

                if (!(dt.Columns.Contains(SUB_TYPE)))
                    BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"[{SUB_TYPE}] {Resource.ColumnIsRequired}");

                if (!(dt.Columns.Contains(VALUE)))
                    BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"[{VALUE}] {Resource.ColumnIsRequired}");

                if (!(dt.Columns.Contains(VALID_FROM_DATE)))
                    BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"[{VALID_FROM_DATE}] {Resource.ColumnIsRequired}");

                if (!(dt.Columns.Contains(VALID_FROM_TIME)))
                    BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"[{VALID_FROM_TIME}] {Resource.ColumnIsRequired}");

                if (!(dt.Columns.Contains(VALID_TO_DATE)))
                    BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"[{VALID_TO_DATE}] {Resource.ColumnIsRequired}");

                if (!(dt.Columns.Contains(VALID_TO_TIME)))
                    BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"[{VALID_TO_TIME}] {Resource.ColumnIsRequired}");

                if (!(dt.Columns.Contains(VALID_DAYS)))
                    BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"[{VALID_DAYS}] {Resource.ColumnIsRequired}");

                if (!(dt.Columns.Contains(REV_CEN_GRP_MAPPING)))
                    BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"[{REV_CEN_GRP_MAPPING}] {Resource.ColumnIsRequired}");

                if (!(dt.Columns.Contains(PRINTABLE)))
                    BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"[{PRINTABLE}] {Resource.ColumnIsRequired}");

                if (!(dt.Columns.Contains(RESERVABLE)))
                    BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"[{RESERVABLE}] {Resource.ColumnIsRequired}");

                if (!(dt.Columns.Contains(PARTIALLY_REDEEMABLE)))
                    BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"[{PARTIALLY_REDEEMABLE}] {Resource.ColumnIsRequired}");

                if (!(dt.Columns.Contains(IS_KIOSK)))
                    BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"[{IS_KIOSK}] {Resource.ColumnIsRequired}");

                if (!(dt.Columns.Contains(DESCRIPTION)))
                    BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"[{DESCRIPTION}] {Resource.ColumnIsRequired}");

                if (!(dt.Columns.Contains(ALTERNATE_DESCRIPTION)))
                    BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"[{ALTERNATE_DESCRIPTION}] {Resource.ColumnIsRequired}");

                if (!(dt.Columns.Contains(DISCLAIMER)))
                    BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"[{DISCLAIMER}] {Resource.ColumnIsRequired}");

                if (!(dt.Columns.Contains(DISTRIBUTION_CHANNEL)))
                    BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"[{DISTRIBUTION_CHANNEL}] {Resource.ColumnIsRequired}");

                if (!(dt.Columns.Contains(BILLING_DEPT)))
                    BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"[{BILLING_DEPT}] {Resource.ColumnIsRequired}");

                if (!(dt.Columns.Contains(EVENT_CODE)))
                    BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"[{EVENT_CODE}] {Resource.ColumnIsRequired}");

                if (!(dt.Columns.Contains(GEN_OFFER)))
                    BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"[{GEN_OFFER}] {Resource.ColumnIsRequired}");

                if (!(dt.Columns.Contains(GEN_OFFER_BARCODE)))
                    BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"[{GEN_OFFER_BARCODE}] {Resource.ColumnIsRequired}");

                if (!(dt.Columns.Contains(IsPrivate)))
                    BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"{IsPrivate} {Resource.ColumnIsRequired}");

                if (App.ApplicationMode == BOYD)
                {
                    if (!(dt.Columns.Contains(MULTIPLIER)))
                        BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"{MULTIPLIER} {Resource.ColumnIsRequired}");

                    if (!(dt.Columns.Contains(GROUP_CODE)))
                        BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"{GROUP_CODE} {Resource.ColumnIsRequired}");

                    if (!(dt.Columns.Contains(RESNET_CODE)))
                        BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"{RESNET_CODE} {Resource.ColumnIsRequired}");

                    if (!(dt.Columns.Contains(YIELD_RANK)))
                        BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"{YIELD_RANK} {Resource.ColumnIsRequired}");

                    if (!(dt.Columns.Contains(ENTRIES)))
                        BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"{ENTRIES} {Resource.ColumnIsRequired}");

                    if (!(dt.Columns.Contains(MYSTERY_PRIZE)))
                        BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"{MYSTERY_PRIZE} {Resource.ColumnIsRequired}");

                    if (!(dt.Columns.Contains(SWEEP_STAKES)))
                        BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"{SWEEP_STAKES} {Resource.ColumnIsRequired}");

                    if (!(dt.Columns.Contains(REQUIRE_OFFER_RED)))
                        BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"{REQUIRE_OFFER_RED} {Resource.ColumnIsRequired}");

                    if (!(dt.Columns.Contains(DAYS_TO_EXPIRE)))
                        BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"{DAYS_TO_EXPIRE} {Resource.ColumnIsRequired}");

                    if (!(dt.Columns.Contains(DAYS_TO_QUALIFY)))
                        BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"{DAYS_TO_QUALIFY} {Resource.ColumnIsRequired}");

                    if (!(dt.Columns.Contains(PLAY_AMOUNT)))
                        BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"{PLAY_AMOUNT} {Resource.ColumnIsRequired}");

                    if (!(dt.Columns.Contains(PLAY_AMOUNT)))
                        BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"{PLAY_AMOUNT} {Resource.ColumnIsRequired}");

                    if (!(dt.Columns.Contains(INCREMENT)))
                        BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"{INCREMENT} {Resource.ColumnIsRequired}");

                    if (!(dt.Columns.Contains(ASSOCIATE_PLAYERS)))
                        BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"{ASSOCIATE_PLAYERS} {Resource.ColumnIsRequired}");

                    if (!(dt.Columns.Contains(BCO_PROGRAM)))
                        BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"{BCO_PROGRAM} {Resource.ColumnIsRequired}");

                    if (!(dt.Columns.Contains(BCO_PACKAGE)))
                        BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"{BCO_PACKAGE} {Resource.ColumnIsRequired}");

                    if (!(dt.Columns.Contains(FRIENDLY_NAME)))
                        BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"{FRIENDLY_NAME} {Resource.ColumnIsRequired}");

                    if (!(dt.Columns.Contains(FRIENDLY_DATE)))
                        BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"{FRIENDLY_DATE} {Resource.ColumnIsRequired}");

                    if (!(dt.Columns.Contains(FRIENDLY_DESCRIPTION)))
                        BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"{FRIENDLY_DATE} {Resource.ColumnIsRequired}");

                    if (!(dt.Columns.Contains(POSTING_DATE)))
                        BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"{POSTING_DATE} {Resource.ColumnIsRequired}");

                    if (!(dt.Columns.Contains(FINAL_DATE)))
                        BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"{FINAL_DATE} {Resource.ColumnIsRequired}");

                    if (!(dt.Columns.Contains(BCO_DISCLAIMER)))
                        BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"{BCO_DISCLAIMER} {Resource.ColumnIsRequired}");

                    if (!(dt.Columns.Contains(BOOKING_TYPE)))
                        BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"{BOOKING_TYPE} {Resource.ColumnIsRequired}");

                    if (!(dt.Columns.Contains(BOOKING_PHONE_NUM)))
                        BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"{BOOKING_PHONE_NUM} {Resource.ColumnIsRequired}");

                    if (!(dt.Columns.Contains(BOOKING_PHONE_EXT)))
                        BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"{BOOKING_PHONE_EXT} {Resource.ColumnIsRequired}");

                    if (!(dt.Columns.Contains(BAR_CODE)))
                        BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"{BAR_CODE} {Resource.ColumnIsRequired}");

                    if (!(dt.Columns.Contains(PRINT_BCO)))
                        BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"{PRINT_BCO} {Resource.ColumnIsRequired}");

                    if (!(dt.Columns.Contains(DISPLAY_BCO)))
                        BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"{DISPLAY_BCO} {Resource.ColumnIsRequired}");

                    if (!(dt.Columns.Contains(ONLINE_ONLY)))
                        BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"{ONLINE_ONLY} {Resource.ColumnIsRequired}");

                }

                foreach (DataRow line in dt.Rows)
                {
                    if (App.IsUploadCancel)
                        break;
                    rowIndex++;

                    DateTime expirationDate;
                    DateTime expirationTime;
                    DateTime promoExpiration;

                    if (!BulkUploadUtlity.AreAllColumnsEmpty(line))
                    {
                        string offerType = Convert.ToString(line[OFFER_TYPE]);

                        if (string.IsNullOrEmpty(Convert.ToString(line[OFFER_NUM])))
                        {
                            BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), String.Format("Offer ID is Required."));
                        }
                        else
                        {
                            if (!BulkUploadUtlity.IsNumeric(Convert.ToString(line[OFFER_NUM])))
                                BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), String.Format("Offer ID must be numeric."));
                        }

                        if (string.IsNullOrEmpty(Convert.ToString(line[OFFER_NAME_STRNG])))
                            BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"{OFFER_NAME_STRNG} {Resource.IsRequired}");

                        if (string.IsNullOrEmpty(Convert.ToString(line[PROP_PROPGROUP])))
                            BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"{PROP_PROPGROUP} {Resource.IsRequired}");

                        if (string.IsNullOrEmpty(Convert.ToString(line[OFFER_TYPE])))
                            BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"{OFFER_TYPE} {Resource.IsRequired}" );

                        if (string.IsNullOrEmpty(Convert.ToString(line[SUB_TYPE])))
                            BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"{SUB_TYPE} {Resource.IsRequired}");

                        if (!BulkUploadUtlity.IsValidDecimal(Convert.ToString(line[VALUE])))
                            BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"{VALUE} {Resource.IsRequired}");

                        if (string.IsNullOrEmpty(Convert.ToString(line[VALID_FROM_DATE])))
                        {
                            BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"{VALID_FROM_DATE} {Resource.IsRequired}");
                        }
                        else
                        {
                            if (!BulkUploadUtlity.IsValidDateTime(Convert.ToString(line[VALID_FROM_DATE])))
                                BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"{INVALID} {VALID_FROM_DATE}");
                        }

                        if (string.IsNullOrEmpty(Convert.ToString(line[VALID_FROM_TIME])))
                        {
                            BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"{VALID_FROM_TIME} {Resource.IsRequired}");
                        }
                        else
                        {
                            if (!BulkUploadUtlity.IsValidDateTime(Convert.ToString(line[VALID_FROM_TIME])))
                                BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"{INVALID} {VALID_FROM_TIME}");
                        }

                        if (string.IsNullOrEmpty(Convert.ToString(line[VISIBLE_BEFORE_DAYS])))
                        {
                            BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), String.Format("STR_VISIBLE_BEFORE_DAYS_ERROR")); //Needs to be corrected in new localization
                        }
                        else
                        {
                            if (!BulkUploadUtlity.IsNumeric(Convert.ToString(line[VISIBLE_BEFORE_DAYS])))
                                BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), String.Format("Resources.STR_VISIBLE_BEFORE_DAYS_FORMAT"));//Needs to be corrected in new localization
                        }

                        if (string.IsNullOrEmpty(Convert.ToString(line[VALID_TO_DATE])))
                        {
                            BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"{VALID_TO_DATE} {Resource.IsRequired}");
                        }
                        else
                        {
                            if (!BulkUploadUtlity.IsValidDateTime(Convert.ToString(line[VALID_TO_DATE])))
                                BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"{INVALID} {VALID_TO_DATE}");
                        }

                        if (string.IsNullOrEmpty(Convert.ToString(line[VALID_TO_TIME])))
                        {
                            BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"{VALID_TO_TIME} {Resource.IsRequired}");
                        }
                        else
                        {
                            if (!BulkUploadUtlity.IsValidDateTime(Convert.ToString(line[VALID_TO_TIME])))
                                BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"{INVALID} {VALID_TO_TIME}");
                        }

                        if (offerType == PROMO)
                        {
                            bool emptyExpirationDate = false;
                            bool emptyExpirationDaysOrHours = false;

                            if (string.IsNullOrEmpty(Convert.ToString(line[EXPIRATION_DATE])) || string.IsNullOrEmpty(Convert.ToString(line[EXPIRATION_TIME])) || !BulkUploadUtlity.IsValidDateTime(Convert.ToString(line[EXPIRATION_TIME])) || !BulkUploadUtlity.IsValidDateTime(Convert.ToString(line[EXPIRATION_DATE])))
                            {
                                emptyExpirationDate = true;
                            }

                            if (string.IsNullOrEmpty(Convert.ToString(line[EXPIRATION_DAYS])) || !BulkUploadUtlity.IsByte(line[EXPIRATION_DAYS]) || Convert.ToByte(line[EXPIRATION_DAYS]) == 0 || string.IsNullOrEmpty(Convert.ToString(line[EXPIRATION_TYPE])) || !(Convert.ToString(line[EXPIRATION_TYPE]).ToUpper() == DAY.ToString() || Convert.ToString(line[EXPIRATION_TYPE]).ToUpper() == HOUR.ToString()))
                            {
                                emptyExpirationDaysOrHours = true;
                            }

                            DateTime toDate = Convert.ToDateTime(line[VALID_TO_DATE] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(line[VALID_TO_DATE]));
                            DateTime toTime = Convert.ToDateTime(line[VALID_TO_TIME] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(line[VALID_TO_TIME]));
                            DateTime endDateTime = toDate.Add(toTime.TimeOfDay);

                            if (emptyExpirationDaysOrHours && emptyExpirationDate)
                            {
                                BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), "Resources.STR_EXPIRATION_DATE_ERROR");//Needs to be corrected in new localization
                            }
                            else if (!emptyExpirationDate && emptyExpirationDaysOrHours)
                            {
                                expirationDate = Convert.ToDateTime(line[EXPIRATION_DATE] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(line[EXPIRATION_DATE]));
                                expirationTime = Convert.ToDateTime(line[EXPIRATION_TIME] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(line[EXPIRATION_TIME]));
                                promoExpiration = expirationDate.Add(expirationTime.TimeOfDay);

                                if (promoExpiration <= endDateTime)
                                {
                                    BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), "Resources.STR_INVALID_OFFER_EXPIRATION_DATE");//Needs to be corrected in new localization
                                }
                            }
                            else if (!emptyExpirationDaysOrHours && !emptyExpirationDate)
                            {
                                bool validExpirationDate = true;
                                bool validExpirationDays = true;

                                expirationDate = Convert.ToDateTime(line[EXPIRATION_DATE] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(line[EXPIRATION_DATE]));
                                expirationTime = Convert.ToDateTime(line[EXPIRATION_TIME] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(line[EXPIRATION_TIME]));
                                promoExpiration = expirationDate.Add(expirationTime.TimeOfDay);

                                if (promoExpiration <= endDateTime)
                                {
                                    validExpirationDate = false;
                                }

                                if (!validExpirationDate && !validExpirationDays)
                                {
                                    BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), "Resources.STR_INVALID_OFFER_EXPIRATION_DAYS");//Needs to be corrected in new localization
                                    BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), "Resources.STR_INVALID_OFFER_EXPIRATION_DATE");//Needs to be corrected in new localization
                                }
                            }
                        }

                        if (string.IsNullOrEmpty(Convert.ToString(line[DISCLAIMER])))
                            BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"{DISCLAIMER} {Resource.IsRequired}");

                        if (string.IsNullOrEmpty(Convert.ToString(line[DISTRIBUTION_CHANNEL])))
                            BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"{DISTRIBUTION_CHANNEL} {Resource.IsRequired}");

                        if (!string.IsNullOrEmpty(Convert.ToString(line[GEN_OFFER])))
                        {
                            if ((Convert.ToString(line[GEN_OFFER])).ToUpper() != Y && (Convert.ToString(line[GEN_OFFER])).ToUpper() != "N")
                                BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"{INVALID} {GEN_OFFER}");
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(line[GEN_OFFER_BARCODE])) && !BulkUploadUtlity.IsAlphaNumeric(Convert.ToString(line[GEN_OFFER_BARCODE])))
                            BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"{INVALID} {GEN_OFFER_BARCODE}  must be AlphaNumeric.");


                        if (!string.IsNullOrEmpty(Convert.ToString(line[IsPrivate])) && Convert.ToString(line[IsPrivate]).Equals(Y, StringComparison.InvariantCultureIgnoreCase) && !App.IsPrivateOfferGranted)
                            BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"{Resource.UserDoesNotHavePermissionsPrivateOffer}");

                        if (!string.IsNullOrEmpty(Convert.ToString(line[IsPrivate])) && Convert.ToString(line[IsPrivate]).Equals(Y, StringComparison.InvariantCultureIgnoreCase) && offerType.Equals("Bonusing", StringComparison.InvariantCultureIgnoreCase))
                            BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), $"{Resource.BonusCanNotPrivate}");


                        if (App.ApplicationMode == BOYD)
                        {
                            if (!string.IsNullOrEmpty(Convert.ToString(line[ENTRIES])) && !BulkUploadUtlity.IsNumeric(Convert.ToString(line[ENTRIES].ToString())))
                                BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), String.Format("Entries must be numeric."));

                            if (!string.IsNullOrEmpty(Convert.ToString(line[INCREMENT])) && !BulkUploadUtlity.IsValidDecimal(Convert.ToString(line[INCREMENT].ToString())))
                                BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), String.Format("Increment must be decimal."));

                            if (!string.IsNullOrEmpty(Convert.ToString(line[DAYS_TO_EXPIRE])) && !BulkUploadUtlity.IsNumeric(Convert.ToString(line[DAYS_TO_EXPIRE])))
                                BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), String.Format("Invalid Days to Expire"));

                            if (!string.IsNullOrEmpty(Convert.ToString(line[DAYS_TO_QUALIFY])) && !BulkUploadUtlity.IsNumeric(Convert.ToString(line[DAYS_TO_QUALIFY].ToString())))
                                BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), String.Format("Days to Qualify must be numeric."));

                            if (!string.IsNullOrEmpty(Convert.ToString(line[PLAY_AMOUNT])) && !BulkUploadUtlity.IsValidDecimal(Convert.ToString(line[PLAY_AMOUNT].ToString())))
                                BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), String.Format("Play Amount must be decimal."));

                            if (!string.IsNullOrEmpty(Convert.ToString(line[BOOKING_PHONE_EXT])) && !BulkUploadUtlity.IsNumeric(Convert.ToString(line[BOOKING_PHONE_EXT].ToString())))
                                BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), String.Format("Booking Phone Ext must be numeric."));

                            if (!string.IsNullOrEmpty(Convert.ToString(line[BOOKING_PHONE_NUM])) && !BulkUploadUtlity.IsNumeric(Convert.ToString(line[BOOKING_PHONE_NUM].ToString())))
                                BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), String.Format("Booking Phone # must be numeric."));

                            if (!string.IsNullOrEmpty(Convert.ToString(line[FRIENDLY_DATE])) && !BulkUploadUtlity.IsValidDateTime(Convert.ToString(line[FRIENDLY_DATE])))
                                BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), String.Format("Invalid Friendly Date"));

                            if (!string.IsNullOrEmpty(Convert.ToString(line[POSTING_DATE])) && !BulkUploadUtlity.IsValidDateTime(Convert.ToString(line[POSTING_DATE].ToString())))
                                BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), String.Format("Invalid Posting Date"));

                            if (!string.IsNullOrEmpty(Convert.ToString(line[FINAL_DATE])) && !BulkUploadUtlity.IsValidDateTime(Convert.ToString(line[FINAL_DATE].ToString())))
                                BulkUploadUtlity.UploadValidationLog(Constants.UpdateTypesOffers, rowIndex.ToString(), String.Format("Invalid Final Date"));                            
                            
                        }
                    }
                    LoggingManager.WriteInfo("End - validating Offer data.");
                } 
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("ValidateUpload", OFFER_UPLOADER, ex.Message);
            }
        }

        private DataTable GetOfferMasterDataTable()
        {
            DataTable dt = new DataTable();

            dt.Columns.Add("RunId", typeof(long));
            dt.Columns.Add("ProcessStatus", typeof(char));
            dt.Columns.Add("ProcessStatusDate", typeof(DateTime));
            dt.Columns.Add("OfferID", typeof(long));
            dt.Columns.Add("OfferName", typeof(string));
            dt.Columns.Add("Property", typeof(string));
            dt.Columns.Add("OfferType", typeof(string));
            dt.Columns.Add("OfferSubType", typeof(string));
            dt.Columns.Add("Amount", typeof(decimal));
            dt.Columns.Add("AvailableStartDate", typeof(DateTime));
            dt.Columns.Add("VisibleBeforeDays", typeof(long));
            dt.Columns.Add("AvailableEndDate", typeof(DateTime));
            dt.Columns.Add("ValidMonday", typeof(bool));
            dt.Columns.Add("ValidTuesday", typeof(bool));
            dt.Columns.Add("ValidWednesday", typeof(bool));
            dt.Columns.Add("ValidThursday", typeof(bool));
            dt.Columns.Add("ValidFriday", typeof(bool));
            dt.Columns.Add("ValidSaturday", typeof(bool));
            dt.Columns.Add("ValidSunday", typeof(bool));
            dt.Columns.Add("Printable", typeof(bool));
            dt.Columns.Add("Reservable", typeof(bool));
            dt.Columns.Add("AllowPartialRedemption", typeof(bool));
            dt.Columns.Add("Description", typeof(string));
            dt.Columns.Add("ShortDescription", typeof(string));
            dt.Columns.Add("Disclaimer", typeof(string));
            dt.Columns.Add("DistributionChannel", typeof(string));
            dt.Columns.Add("BillingDepartment", typeof(string));
            dt.Columns.Add("GeneralOffer", typeof(bool));
            dt.Columns.Add("EventCode", typeof(string));
            dt.Columns.Add("MaxGuests", typeof(int));
            dt.Columns.Add("ResnetCode", typeof(string));
            dt.Columns.Add("YieldRank", typeof(string));
            dt.Columns.Add("Entries", typeof(int));
            dt.Columns.Add("MysteryPrize", typeof(string));
            dt.Columns.Add("SweepTakes", typeof(string));
            dt.Columns.Add("ReqOfferRedemption", typeof(bool));
            dt.Columns.Add("DaysToExpire", typeof(int)); 
            dt.Columns.Add("DaysToQualify", typeof(int));
            dt.Columns.Add("PlayAmount", typeof(decimal));
            dt.Columns.Add("GetAmount", typeof(decimal));
            dt.Columns.Add("Increment", typeof(decimal));
            dt.Columns.Add("AssociatePlayers", typeof(string));
            dt.Columns.Add("BCOProgram", typeof(string));
            dt.Columns.Add("FriendlyName", typeof(string));
            dt.Columns.Add("FriendlyDate", typeof(string));
            dt.Columns.Add("FriendlyDescription", typeof(string));
            dt.Columns.Add("PostingDate", typeof(DateTime));
            dt.Columns.Add("FinalDate", typeof(DateTime));
            dt.Columns.Add("BCODisclaimer", typeof(string));
            dt.Columns.Add("BookingType", typeof(string));
            dt.Columns.Add("BookingPhoneNumber", typeof(string));
            dt.Columns.Add("BookingPhoneExt", typeof(string));
            dt.Columns.Add("BarCode", typeof(bool));
            dt.Columns.Add("PrintBCO", typeof(bool));
            dt.Columns.Add("DisplayBCO", typeof(bool));
            dt.Columns.Add("OnlineOnly", typeof(bool));
            dt.Columns.Add("CreatedBy", typeof(string));
            dt.Columns.Add("CreatedDate", typeof(DateTime));
            dt.Columns.Add("RevenueCenterGroupMapping", typeof(string));
            dt.Columns.Add("Multiplier", typeof(int));
            dt.Columns.Add("GroupCode", typeof(string));
            dt.Columns.Add("RowNo", typeof(int));
            dt.Columns.Add("BCOPackage", typeof(string));
            dt.Columns.Add("ExpirationDate", typeof(DateTime));
            dt.Columns.Add("ExpiryDays", typeof(byte));
            dt.Columns.Add("ExpiryHours", typeof(byte));
            dt.Columns.Add("IsPrivate", typeof(bool));
            return dt;
        }
    }
}

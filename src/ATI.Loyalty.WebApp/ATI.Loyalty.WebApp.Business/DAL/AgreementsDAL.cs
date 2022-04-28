using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlTypes;
using Microsoft.Practices.EnterpriseLibrary.Data;
using HA.HALo.WebApp.Business;
using Entity;
using HA.HALo.WebApp.Utitlity;
using HA.HALo.WebApp.Entity;
using ATI.Loyalty.Common.Shared;
using BUSINESS.Interfaces;

namespace BUSINESS.DAL
{
    /// <summary>
    /// AgreementsDal
    /// </summary>
    public class AgreementsDAL: IAgreementsDAL
    {
        #region Private Members
        /// <summary>
        /// The xc CNN string
        /// </summary>
        private const string Offer_Type_Comp = "OfferTypeComp";
        private const string Offer_Type_Comp_Id = "OfferTypeCompId";
        private const string Offer_Type_Bucket = "OfferTypeBucket";
        private const string Offer_Type_Bucket_Id = "OfferTypeBucketId";
        private const string Offer_Type_Offer = "OfferTypeOffer";
        private const string Offer_Type_Promo = "OfferTypePromo";
        private const string Offer_Type_Promo_Amount = "OfferTypePromoAmount";
        private const string Offer_Type_Promo_Expiry_Hours = "OfferTypePromoExpiryHours";
        private const string Offer_Type_Promo_Expiry_Days = "OfferTypePromoExpiryDays";
        private const string Offer_Identifier = "OfferIdentifier";
        #endregion

        #region Methods for Agreement Table

        /// <summary>
        /// Gets the Agreement List
        /// </summary>
        /// <returns></returns>
        public DataTable GetAgreementList()
        {
            DataSet dsAgreementsList = null;
            DataTable dt = null;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            var dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_GetAgreementList]");

            try
            {
                dsAgreementsList = db.ExecuteDataSet(dbCommand);
                if (dsAgreementsList != null && dsAgreementsList.Tables != null && dsAgreementsList.Tables.Count > 0)
                {
                    dt = dsAgreementsList.Tables[0];
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetAgreementsList", "AgreementsDAL", ex.Message);
            }
            return dt;
        }

        /// <summary>
        /// Gets the Agreement Details
        /// </summary>
        /// <returns></returns>
        public Agreement GetAgreementDetails(long agreementId)
        {
            Agreement agreementDetails = null;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            var dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_GetAgreementDetails]");
            db.AddInParameter(dbCommand, "@AgreementId", DbType.Int64, agreementId);
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null)
                    {
                        dataReader.Read();
                        agreementDetails = new Agreement();
                        agreementDetails.ID = DataParser.GetSafeLong(dataReader, "ID", 0);
                        agreementDetails.Name = DataParser.GetSafeString(dataReader, "Name", string.Empty);
                        agreementDetails.Description = DataParser.GetSafeString(dataReader, "Description", string.Empty);
                        agreementDetails.OperatorID = DataParser.GetSafeLong(dataReader, "OperatorID", 0);
                        agreementDetails.CarrierID = DataParser.GetSafeLong(dataReader, "CarrierID", 0);
                        agreementDetails.InvoiceTo = DataParser.GetSafeChar(dataReader, "InvoiceTo", 'C'); //TODO : get the logic clarified for invoiceTo
                        agreementDetails.TourCost = DataParser.GetSafeDecimal(dataReader, "TourCost", 0);
                        agreementDetails.CityOfOrigin = DataParser.GetSafeString(dataReader, "CityOfOrigin", string.Empty);
                        agreementDetails.BenefitsDescription = DataParser.GetSafeString(dataReader, "BenefitsDescription", string.Empty); ;
                        agreementDetails.MaxPassengers = DataParser.GetSafeInt(dataReader, "MaxPassengers", 0);
                        agreementDetails.CreatedBy = DataParser.GetSafeString(dataReader, "CreatedBy", string.Empty); ;
                        agreementDetails.CreatedDate = DataParser.GetSafeDateTime(dataReader, "CreatedDate", DateTime.MinValue);
                        agreementDetails.UpdatedBy = DataParser.GetSafeString(dataReader, "UpdatedBy", string.Empty);
                        agreementDetails.UpdatedDate = DataParser.GetSafeDateTime(dataReader, "UpdatedDate", DateTime.MinValue);
                        agreementDetails.NumberOfCharters = DataParser.GetSafeInt(dataReader, "NumberOfCharters", 0);
                        agreementDetails.Destination = DataParser.GetSafeLong(dataReader, "Destination", 0);
                        agreementDetails.Active = DataParser.GetSafeBool(dataReader, "Active", false);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetAgreementDetails", "AgreementsDAL", ex.Message);
            }
            return agreementDetails;
        }

        /// <summary>
        /// Inserts/Updates an Agreement
        /// </summary>
        /// <returns></returns>
        public long InsertUpdateAgreementDetails(Agreement agreementObj)
        {
            long agreementId = -1;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            var dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_AgreementDetails_Update]");
            PopulateAgreementCommandParams(agreementObj, db, dbCommand);
            try
            {
                agreementId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertUpdateAgreementDetails", "AgreementsDAL", ex.Message);
            }
            return agreementId;
        }

        /// <summary>
        /// Populates the command parameters.
        /// </summary>
        /// <param name="agreementObj">The Agreement object.</param>
        /// <param name="db">The database.</param>
        /// <param name="dbCommand">The database command.</param>
        private void PopulateAgreementCommandParams(Agreement agreementObj, Database db, System.Data.Common.DbCommand dbCommand)
        {
            db.AddInParameter(dbCommand, "@Id", DbType.String, agreementObj.ID);
            db.AddInParameter(dbCommand, "@Name", DbType.String, agreementObj.Name);
            db.AddInParameter(dbCommand, "@Description", DbType.String, agreementObj.Description);
            db.AddInParameter(dbCommand, "@OperatorID", DbType.Int64, agreementObj.OperatorID);
            db.AddInParameter(dbCommand, "@CarrierID", DbType.Int64, agreementObj.CarrierID);
            db.AddInParameter(dbCommand, "@InvoiceTo", DbType.StringFixedLength, agreementObj.InvoiceTo);
            db.AddInParameter(dbCommand, "@TourCost", DbType.Decimal, agreementObj.TourCost);
            db.AddInParameter(dbCommand, "@CityOfOrigin", DbType.String, agreementObj.CityOfOrigin);
            db.AddInParameter(dbCommand, "@BenefitsDescription", DbType.String, agreementObj.BenefitsDescription);
            db.AddInParameter(dbCommand, "@MaxPassengers", DbType.Int32, agreementObj.MaxPassengers);
            db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, agreementObj.CreatedBy);
            db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, agreementObj.CreatedDate == DateTime.MinValue ? (object)null : agreementObj.CreatedDate);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, agreementObj.UpdatedBy);
            db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, agreementObj.UpdatedDate == DateTime.MinValue ? (object)null : agreementObj.UpdatedDate);
            db.AddInParameter(dbCommand, "@NumberOfCharters", DbType.Int32, agreementObj.NumberOfCharters);
            db.AddInParameter(dbCommand, "@Destination", DbType.Int64, agreementObj.Destination);
            db.AddInParameter(dbCommand,"@Active", DbType.Boolean, agreementObj.Active);
        }

        #endregion

        #region Methods for AgreementOffers

        /// <summary>
        /// Gets the agreement offer.
        /// </summary>
        /// <param name="tourID">The tour identifier.</param>
        /// <returns></returns>
        public AgreementOffers GetAgreementOffer(long tourID)
        {
            AgreementOffers agreementOffers = null;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            var dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_AgreementOffers_Get]");
            db.AddInParameter(dbCommand, "@TourId", DbType.Int64, tourID);
            try
            {
                DataSet ds = db.ExecuteDataSet(dbCommand);
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    DataTable dtOffer = ds.Tables[0];
                    DataRow firstRow = ds.Tables[0].Rows[0];
                    agreementOffers = new AgreementOffers();
                    agreementOffers.AgreementScheduleID = tourID;
                    agreementOffers.OfferTypeComp = firstRow[Offer_Type_Comp] == DBNull.Value ? false : Convert.ToBoolean(firstRow[Offer_Type_Comp]);
                    agreementOffers.OfferTypeCompId = firstRow[Offer_Type_Comp_Id] == DBNull.Value ? 0 : Convert.ToInt64(firstRow[Offer_Type_Comp_Id]);
                    agreementOffers.OfferTypeBucket = firstRow[Offer_Type_Bucket] == DBNull.Value ? false : Convert.ToBoolean(firstRow[Offer_Type_Bucket]);
                    agreementOffers.OfferTypeBucketId = firstRow[Offer_Type_Bucket_Id] == DBNull.Value ? 0 : Convert.ToInt64(firstRow[Offer_Type_Bucket_Id]);
                    agreementOffers.OfferTypeOffer = firstRow[Offer_Type_Offer] == DBNull.Value ? false : Convert.ToBoolean(firstRow[Offer_Type_Offer]);
                    agreementOffers.OfferTypePromo = firstRow[Offer_Type_Promo] == DBNull.Value ? false : Convert.ToBoolean(firstRow[Offer_Type_Promo]);
                    agreementOffers.PromoAmount = firstRow[Offer_Type_Promo_Amount] == DBNull.Value ? 0 : Convert.ToDecimal(firstRow[Offer_Type_Promo_Amount]);
                    agreementOffers.PromoExpiryHours = firstRow[Offer_Type_Promo_Expiry_Hours] == DBNull.Value ? 0 : Convert.ToInt32(firstRow[Offer_Type_Promo_Expiry_Hours]);
                    agreementOffers.PromoExpiryDays = firstRow[Offer_Type_Promo_Expiry_Days] == DBNull.Value ? 0 : Convert.ToInt32(firstRow[Offer_Type_Promo_Expiry_Days]);

                    if (agreementOffers.OfferTypeOffer)
                    {
                        if (ds.Tables.Count > 1 && ds.Tables[1].Rows.Count > 0)
                        {
                            agreementOffers.OfferTypeOfferIds = new List<long>();
                            foreach (DataRow row in ds.Tables[1].Rows)
                            {
                                agreementOffers.OfferTypeOfferIds.Add(row[Offer_Identifier] == DBNull.Value ? 0 : Convert.ToInt64(row[Offer_Identifier]));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetAgreementOffer", "AgreementsDAL", ex.Message);
            }

            return agreementOffers;
        }

        /// <summary>
        /// Inserts/Updates the agreement offers.
        /// </summary>
        /// <param name="agreementOffersObj">The agreement object.</param>
        /// <returns></returns>
        public long InsertUpdateAgreementOffers(AgreementOffers agreementOffersObj)
        {
            long agreementId = -1;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            var dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_AgreementOffers_Update]");
            PopulateAgreementOffersCommandParams(agreementOffersObj, db, dbCommand);
            try
            {
                agreementId = db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertUpdateAgreementOffers", "AgreementsDAL", ex.Message);
            }
            return agreementId;
        }

        /// <summary>
        /// Populates the agreement offers command parameters.
        /// </summary>
        /// <param name="agreementOffersObj">The agreement offers object.</param>
        /// <param name="db">The database.</param>
        /// <param name="dbCommand">The database command.</param>
        private void PopulateAgreementOffersCommandParams(AgreementOffers agreementOffersObj, Database db, System.Data.Common.DbCommand dbCommand)
        {
            db.AddInParameter(dbCommand, "@AgreementScheduleId", DbType.Int64, agreementOffersObj.AgreementScheduleID);
            db.AddInParameter(dbCommand, "@TourID", DbType.Int64, agreementOffersObj.TourID);
            db.AddInParameter(dbCommand, "@OfferTypeComp", DbType.Boolean, agreementOffersObj.OfferTypeComp);
            db.AddInParameter(dbCommand, "@OfferTypeCompId", DbType.Int64, agreementOffersObj.OfferTypeCompId);
            db.AddInParameter(dbCommand, "@OfferTypeBucket", DbType.Boolean, agreementOffersObj.OfferTypeBucket);
            db.AddInParameter(dbCommand, "@OfferTypeBucketId", DbType.Int64, agreementOffersObj.OfferTypeBucketId);
            db.AddInParameter(dbCommand, "@OfferTypeOffer", DbType.Boolean, agreementOffersObj.OfferTypeOffer);
            db.AddInParameter(dbCommand, "@OfferTypeOfferId", DbType.String, agreementOffersObj.OfferTypeOfferIds == null ? string.Empty : string.Join(",", agreementOffersObj.OfferTypeOfferIds));
            db.AddInParameter(dbCommand, "@OfferTypePromo", DbType.Boolean, agreementOffersObj.OfferTypePromo);
            db.AddInParameter(dbCommand, "@OfferTypePromoAmount", DbType.Decimal, agreementOffersObj.PromoAmount);
            db.AddInParameter(dbCommand, "@OfferTypePromoExpiryDays", DbType.Int32, agreementOffersObj.PromoExpiryDays);
            db.AddInParameter(dbCommand, "@OfferTypePromoExpiryHours", DbType.Int32, agreementOffersObj.PromoExpiryHours);
        }

        #endregion

        #region Methods for AgreementSchedule

        /// <summary>
        /// Inserts the update agreement schedule.
        /// </summary>
        /// <param name="agreementScheduleObj">The agreement schedule object.</param>
        /// <returns></returns>
        public long InsertUpdateAgreementSchedule(AgreementSchedule agreementScheduleObj)
        {
            long agreementId = -1;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            var dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_AgreementSchedule_Update]");
            PopulateAgreementScheduleCommandParams(agreementScheduleObj, db, dbCommand);
            try
            {
                agreementId = (long)db.ExecuteScalar(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertUpdateAgreementSchedule", "AgreementsDAL", ex.Message);
            }
            return agreementId;
        }

        /// <summary>
        /// Deletes the agreement schedule.
        /// </summary>
        /// <param name="agreementScheduleObj">The agreement schedule object.</param>
        /// <returns></returns>
        public long DeleteAgreementSchedule(AgreementSchedule agreementScheduleObj)
        {
            long agreementId = -1;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            var dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_AgreementSchedule_Delete]");
            db.AddInParameter(dbCommand, "@AgreementScheduleId", DbType.String, agreementScheduleObj.ID);
            try
            {
                agreementId = db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("DeleteAgreementSchedule", "AgreementsDAL", ex.Message);
            }
            return agreementId;
        }

        /// <summary>
        /// Gets the agreement schedule.
        /// </summary>
        /// <param name="agreementScheduleID">The agreement schedule identifier.</param>
        /// <returns></returns>
        public List<AgreementSchedule> GetAgreementSchedule(long agreementID)
        {
            List<AgreementSchedule> lstAgreementSchedule = new List<AgreementSchedule>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            var dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_AgreementSchedules_Get]");
            db.AddInParameter(dbCommand, "@AgreementId", DbType.Int64, agreementID);
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null)
                    {
                        while (dataReader.Read())
                        {
                            var agreementSchedule = new AgreementSchedule();
                            agreementSchedule.ID = DataParser.GetSafeLong(dataReader, "ID", 0);
                            agreementSchedule.AgreementID = DataParser.GetSafeLong(dataReader, "AgreementID", 0);
                            agreementSchedule.ScheduleName = DataParser.GetSafeString(dataReader, "ScheduleName", string.Empty);
                            agreementSchedule.ScheduleType = DataParser.GetSafeChar(dataReader, "ScheduleType", ' ');
                            agreementSchedule.SpecificStart = DataParser.GetSafeDateTime(dataReader, "SpecificStart", DateTime.MinValue);
                            agreementSchedule.SpecificEnd = DataParser.GetSafeDateTime(dataReader, "SpecificEnd", DateTime.MinValue);
                            agreementSchedule.WeeklyMonday = DataParser.GetSafeBool(dataReader, "WeeklyMonday", false);
                            agreementSchedule.WeeklyTuesday = DataParser.GetSafeBool(dataReader, "WeeklyTuesday", false);
                            agreementSchedule.WeeklyWednesday = DataParser.GetSafeBool(dataReader, "WeeklyWednesday", false);
                            agreementSchedule.WeeklyThursday = DataParser.GetSafeBool(dataReader, "WeeklyThursday", false);
                            agreementSchedule.WeeklyFriday = DataParser.GetSafeBool(dataReader, "WeeklyFriday", false);
                            agreementSchedule.WeeklySaturday = DataParser.GetSafeBool(dataReader, "WeeklySaturday", false);
                            agreementSchedule.WeeklySunday = DataParser.GetSafeBool(dataReader, "WeeklySunday", false);
                            agreementSchedule.MonthlyDay = DataParser.GetSafeInt(dataReader, "MonthyDay", 0);
                            agreementSchedule.YearlyMonth = DataParser.GetSafeInt(dataReader, "YearlyMonth", 0);
                            agreementSchedule.YearlyDay = DataParser.GetSafeInt(dataReader, "YearlyDay", 0);
                            agreementSchedule.RecurrenceStart = DataParser.GetSafeDateTime(dataReader, "RecurranceStart", DateTime.MinValue);
                            agreementSchedule.RecurrenceEnd = DataParser.GetSafeDateTime(dataReader, "RecurranceEnd", DateTime.MinValue);
                            agreementSchedule.RecurrenceCount = DataParser.GetSafeInt(dataReader, "RecurranceCount", 0);
                            agreementSchedule.TourArrival = DataParser.GetSafeTimeSpan(dataReader, "TourArrival", TimeSpan.MinValue);
                            agreementSchedule.TourDepart = DataParser.GetSafeTimeSpan(dataReader, "TourDepart", TimeSpan.MinValue);
                            agreementSchedule.TourNumberOfNights = DataParser.GetSafeInt(dataReader, "TourNumberOfNights", 0);
                            agreementSchedule.Active = DataParser.GetSafeBool(dataReader, "Active", false);
                            lstAgreementSchedule.Add(agreementSchedule);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetAgreementSchedule", "AgreementsDAL", ex.Message);
            }
            return lstAgreementSchedule;
        }

        /// <summary>
        /// Populates the agreement schedule command parameters.
        /// </summary>
        /// <param name="agreementOffersObj">The agreement offers object.</param>
        /// <param name="db">The database.</param>
        /// <param name="dbCommand">The database command.</param>
        private void PopulateAgreementScheduleCommandParams(AgreementSchedule agreementOffersObj, Database db, System.Data.Common.DbCommand dbCommand)
        {
            db.AddInParameter(dbCommand, "@ScheduleId", DbType.Int64, agreementOffersObj.ID);
            db.AddInParameter(dbCommand, "@AgreementID", DbType.Int64, agreementOffersObj.AgreementID);
            db.AddInParameter(dbCommand, "@ScheduleName", DbType.String, agreementOffersObj.ScheduleName);
            db.AddInParameter(dbCommand, "@ScheduleType", DbType.StringFixedLength, agreementOffersObj.ScheduleType);
            db.AddInParameter(dbCommand, "@SpecificStart", DbType.DateTime, agreementOffersObj.SpecificStart == DateTime.MinValue ? (object)null : agreementOffersObj.SpecificStart);
            db.AddInParameter(dbCommand, "@SpecificEnd", DbType.DateTime, agreementOffersObj.SpecificEnd == DateTime.MinValue ? (object)null : agreementOffersObj.SpecificEnd);
            db.AddInParameter(dbCommand, "@WeeklyMonday", DbType.Boolean, agreementOffersObj.WeeklyMonday);
            db.AddInParameter(dbCommand, "@WeeklyTuesday", DbType.Boolean, agreementOffersObj.WeeklyTuesday);
            db.AddInParameter(dbCommand, "@WeeklyWednesday", DbType.Boolean, agreementOffersObj.WeeklyWednesday);
            db.AddInParameter(dbCommand, "@WeeklyThursday", DbType.Boolean, agreementOffersObj.WeeklyThursday);
            db.AddInParameter(dbCommand, "@WeeklyFriday", DbType.Boolean, agreementOffersObj.WeeklyFriday);
            db.AddInParameter(dbCommand, "@WeeklySaturday", DbType.Boolean, agreementOffersObj.WeeklySaturday);
            db.AddInParameter(dbCommand, "@WeeklySunday", DbType.Boolean, agreementOffersObj.WeeklySunday);
            db.AddInParameter(dbCommand, "@MonthyDay", DbType.Int32, agreementOffersObj.MonthlyDay);
            db.AddInParameter(dbCommand, "@YearlyMonth", DbType.Int32, agreementOffersObj.YearlyMonth);
            db.AddInParameter(dbCommand, "@YearlyDay", DbType.Int32, agreementOffersObj.YearlyDay);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, agreementOffersObj.Active);
            db.AddInParameter(dbCommand, "@RecurranceStart", DbType.DateTime, agreementOffersObj.RecurrenceStart == DateTime.MinValue ? (object)null : agreementOffersObj.RecurrenceStart);
            db.AddInParameter(dbCommand, "@RecurranceEnd", DbType.DateTime, agreementOffersObj.RecurrenceEnd == DateTime.MinValue ? (object)null : agreementOffersObj.RecurrenceEnd);
            db.AddInParameter(dbCommand, "@RecurranceCount", DbType.Int32, agreementOffersObj.RecurrenceCount == 0 ? (object)null : agreementOffersObj.RecurrenceCount);
            db.AddInParameter(dbCommand, "@TourArrival", DbType.Time, Convert.ToDateTime(agreementOffersObj.TourArrival.ToString()));
            db.AddInParameter(dbCommand, "@TourDepart", DbType.Time, Convert.ToDateTime(agreementOffersObj.TourDepart.ToString()));
            db.AddInParameter(dbCommand, "@TourNumberOfNights", DbType.Int32, agreementOffersObj.TourNumberOfNights);
            if (agreementOffersObj.LetterTemplateID != -1)
            {
                db.AddInParameter(dbCommand, "@LetterTemplateID", DbType.Int64, agreementOffersObj.LetterTemplateID);
            }
            db.AddInParameter(dbCommand, "@AdCoOp", DbType.Decimal, agreementOffersObj.AdCoOp);
            db.AddInParameter(dbCommand, "@Meals", DbType.Decimal, agreementOffersObj.Meals);
            db.AddInParameter(dbCommand, "@OtherDebt", DbType.Decimal, agreementOffersObj.OtherDebt);

            db.AddInParameter(dbCommand, "@CommissionStrategy", DbType.StringFixedLength, agreementOffersObj.CommisionStrategy);
            db.AddInParameter(dbCommand, "@Amount", DbType.Decimal, agreementOffersObj.Amount);
            db.AddInParameter(dbCommand, "@TieredStrategyID", DbType.Int64, agreementOffersObj.TierStrategyID);
        }

        #endregion

        /// <summary>
        /// Inserts the update tour.
        /// </summary>
        /// <param name="tour">The tour.</param>
        /// <returns></returns>
        public long InsertUpdateTour(ScheduledTour tour)
        {
            long tourId = -1;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            using (var dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_Tour_Update]"))
            {
                db.AddInParameter(dbCommand, "@ID", DbType.Int64, tour.ID);
                db.AddInParameter(dbCommand, "@AgreementID", DbType.Int64, tour.AgreementId);
                db.AddInParameter(dbCommand, "@AgreementScheduleID", DbType.Int64, tour.AgreementScheduleId);
                db.AddInParameter(dbCommand, "@StartDate", DbType.DateTime, tour.StartDate == DateTime.MinValue ? SqlDateTime.MinValue.Value : tour.StartDate);
                db.AddInParameter(dbCommand, "@EndDate", DbType.DateTime, tour.EndDate == DateTime.MinValue ? SqlDateTime.MinValue.Value : tour.StartDate);
                db.AddInParameter(dbCommand, "@Status", DbType.String, tour.Status);
                db.AddInParameter(dbCommand, "@LetterTemplateID", DbType.Int64, tour.LetterTemplateID);
                db.AddInParameter(dbCommand, "@CommissionStrategy", DbType.String, tour.CommissionStrategy);
                db.AddInParameter(dbCommand, "@Amount", DbType.Decimal, tour.Amount);
                db.AddInParameter(dbCommand, "@TieredStrategyID", DbType.Int64, tour.TieredStrategyID);
                db.AddInParameter(dbCommand, "@Notes", DbType.String, tour.Notes);
                db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, tour.ID > 0 ? null : "HALoWebApp");
                db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, tour.ID > 0 ? (object)null : DateTime.Now);
                db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, tour.ID > 0 ? "HALoWebApp" : null);
                db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, tour.ID > 0 ? DateTime.Now : (object)null);
                db.AddInParameter(dbCommand, "@ManifestID", DbType.String, tour.Manifest);
                try
                {
                    tourId = db.ExecuteNonQuery(dbCommand);
                }
                catch (Exception ex)
                {
                    ErrorLoggerDAL.ErrorLog("InsertUpdateTour", "AgreementsDAL", ex.Message);
                }
            }
            return tourId;
        }
    }
}

using System;
using System.Data;
using System.Data.Common;
using HA.HALo.WebApp.Entity;
using HA.HALo.WebApp.Business;
using HA.HALo.WebApp.Utitlity;
using Microsoft.Practices.EnterpriseLibrary.Data;
using ATI.Loyalty.Common.Shared;

namespace BUSINESS.DAL
{
    /// <summary>
    /// AgreementScheduleDAL
    /// </summary>
    public class AgreementScheduleDAL
    {
        /// <summary>
        /// Gets the specified AgreementSchedule.
        /// </summary>
        /// <returns>
        /// AgreementSchedule
        /// </returns>
        public AgreementSchedule GetAgreementScheduleByID(long ID)
        {
            AgreementSchedule agreementSchedule = default(AgreementSchedule);
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
                DbCommand dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_GetAgreementSchedule]");
                db.AddInParameter(dbCommand, "@AgreementScheduleID", DbType.Int64, ID);
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null && dataReader.Read())
                    {
                        agreementSchedule = new AgreementSchedule();
                        agreementSchedule.ID = DataParser.GetSafeLong(dataReader, "ID", 0);
                        agreementSchedule.AgreementID = DataParser.GetSafeLong(dataReader, "AgreementID", 0);
                        agreementSchedule.ScheduleName = DataParser.GetSafeString(dataReader, "ScheduleName", string.Empty);
                        agreementSchedule.ScheduleType = DataParser.GetSafeChar(dataReader, "ScheduleType", Convert.ToChar(String.Empty));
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
                        agreementSchedule.TourArrival = DataParser.GetSafeTimeSpan(dataReader, "TourArrival", TimeSpan.Zero);
                        agreementSchedule.TourDepart = DataParser.GetSafeTimeSpan(dataReader, "TourDepart", TimeSpan.Zero);
                        agreementSchedule.TourNumberOfNights = DataParser.GetSafeInt(dataReader, "TourNumberOfNights", 0);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetAgreementScheduleByID", "AgreementScheduleDAL", ex.Message);
            }
            return agreementSchedule;
        }

        /// <summary>
        /// Inserts the specified AgreementSchedule.
        /// </summary>
        /// <returns>
        /// long
        /// </returns>
        public long InsertAgreementSchedule(AgreementSchedule agreementSchedule)
        {
            long agreementScheduleID = default(long);
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
                DbCommand dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_InsertAgreementSchedule]");
                PopulateCommandParams(agreementSchedule, db, dbCommand);
                agreementScheduleID = db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertAgreementSchedule", "AgreementScheduleDAL", ex.Message);
            }
            return agreementScheduleID;
        }

        /// <summary>
        /// Updates the specified AgreementSchedule.
        /// </summary>
        /// <returns>
        /// long
        /// </returns>
        public long UpdateAgreementSchedule(AgreementSchedule agreementSchedule)
        {
            long agreementScheduleID = default(long);
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
                DbCommand dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_UpdateAgreementSchedule]");
                PopulateCommandParams(agreementSchedule, db, dbCommand);
                agreementScheduleID = db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateAgreementSchedule", "AgreementScheduleDAL", ex.Message);
            }
            return agreementScheduleID;
        }

        private void PopulateCommandParams(AgreementSchedule agreementSchedule, Database db, System.Data.Common.DbCommand dbCommand)
        {
            db.AddInParameter(dbCommand, "@ID", DbType.Int64, agreementSchedule.ID);
            db.AddInParameter(dbCommand, "@AgreementID", DbType.Int64, agreementSchedule.AgreementID);
            db.AddInParameter(dbCommand, "@ScheduleName", DbType.String, agreementSchedule.ScheduleName);
            db.AddInParameter(dbCommand, "@ScheduleType", DbType.String, agreementSchedule.ScheduleType);
            db.AddInParameter(dbCommand, "@SpecificStart", DbType.DateTime2, agreementSchedule.SpecificStart);
            db.AddInParameter(dbCommand, "@SpecificEnd", DbType.DateTime2, agreementSchedule.SpecificEnd);
            db.AddInParameter(dbCommand, "@WeeklyMonday", DbType.Boolean, agreementSchedule.WeeklyMonday);
            db.AddInParameter(dbCommand, "@WeeklyTuesday", DbType.Boolean, agreementSchedule.WeeklyTuesday);
            db.AddInParameter(dbCommand, "@WeeklyWednesday", DbType.Boolean, agreementSchedule.WeeklyWednesday);
            db.AddInParameter(dbCommand, "@WeeklyThursday", DbType.Boolean, agreementSchedule.WeeklyThursday);
            db.AddInParameter(dbCommand, "@WeeklyFriday", DbType.Boolean, agreementSchedule.WeeklyFriday);
            db.AddInParameter(dbCommand, "@WeeklySaturday", DbType.Boolean, agreementSchedule.WeeklySaturday);
            db.AddInParameter(dbCommand, "@WeeklySunday", DbType.Boolean, agreementSchedule.WeeklySunday);
            db.AddInParameter(dbCommand, "@MonthyDay", DbType.Int32, agreementSchedule.MonthlyDay);
            db.AddInParameter(dbCommand, "@YearlyMonth", DbType.Int32, agreementSchedule.YearlyMonth);
            db.AddInParameter(dbCommand, "@YearlyDay", DbType.Int32, agreementSchedule.YearlyDay);
            db.AddInParameter(dbCommand, "@RecurranceStart", DbType.DateTime2, agreementSchedule.RecurrenceStart);
            db.AddInParameter(dbCommand, "@RecurranceEnd", DbType.DateTime2, agreementSchedule.RecurrenceEnd);
            db.AddInParameter(dbCommand, "@RecurranceCount", DbType.Int32, agreementSchedule.RecurrenceCount);
            db.AddInParameter(dbCommand, "@TourArrival", DbType.Time, agreementSchedule.TourArrival);
            db.AddInParameter(dbCommand, "@TourDepart", DbType.Time, agreementSchedule.TourDepart);
            db.AddInParameter(dbCommand, "@TourNumberOfNights", DbType.Int32, agreementSchedule.TourNumberOfNights);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data.Common;
using System.Data;

using Entity;
using HA.HALo.WebApp.Business;
using ATI.Loyalty.Common.Shared;

namespace BUSINESS.DAL
{
    public class BucketAwardBlackoutDAL
    {
        public DataSet GetBucketAwardTypeByID(long BucketAwardTypeID)
        {
            DataSet ds = new DataSet();

            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
                DbCommand dbCommand = db.GetStoredProcCommand("DBO.USP_UC_X_BucketAwardType_GetByID");
                db.AddInParameter(dbCommand, "BucketAwardTypeID", DbType.Int64, BucketAwardTypeID);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetBucketAwardTypeByID", "BucketAwardBlackoutDAL", ex.Message);
            }
            return ds;
        }
        
        public DataSet GetBucketAwardBlackoutDatesByID(long BlackoutDateID)
        {
            DataSet ds = new DataSet();

            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
                DbCommand dbCommand = db.GetStoredProcCommand("DBO.USP_UC_X_BucketAwardBlackOutDate_GetByID");
                db.AddInParameter(dbCommand, "BlackoutDateID", DbType.Int64, BlackoutDateID);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetBucketDetailsByID", "BucketAwardBlackoutDAL", ex.Message);
            }
            return ds;
        }

        public DataSet GetBucketsByFilter(string Type, string StartDate, string EndDate, int recordSkip, int recordCount)
        {
            DataSet ds = new DataSet();

            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
                DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_X_BucketAward_FilterSearch");
                
                if(Type.Length >0)
                    db.AddInParameter(dbCommand, "BucketAwardName", DbType.String, Type);
                
                if(StartDate.Length > 0)
                    db.AddInParameter(dbCommand, "StartDate", DbType.String, StartDate);
                
                if(EndDate.Length > 0)
                    db.AddInParameter(dbCommand, "EndDate", DbType.String, EndDate);

                db.AddInParameter(dbCommand, "Skip", DbType.Int32, recordSkip);
                db.AddInParameter(dbCommand, "Top", DbType.Int32, recordCount);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetBucketDetailsByID", "BucketAwardBlackoutDAL", ex.Message);
            }
            return ds;
        }

        public DataSet GetBucketAwardBlackoutDates(long BucketID)
        {
            DataSet ds = new DataSet();
            
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
                DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_X_BucketAwardBlackOutDate_Get");
                db.AddInParameter(dbCommand, "BucketAwardTypeID", DbType.Int64, BucketID);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetBucketAwardBlackoutDates", "BucketAwardBlackoutDAL", ex.Message);
            }
            return ds;
        }

        public long InsertBucketAwardBlackOutDate(BucketAwardBlackoutDetails objBucketAwardDetails)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            dbCommand = db.GetStoredProcCommand("dbo.USP_UC_X_BucketAwardBlackOutDate_Ins");
            try
            {
                db.AddInParameter(dbCommand, "@BucketAwardTypeId", DbType.Int64, objBucketAwardDetails.BucketAwardTypeID);
                db.AddInParameter(dbCommand, "@StartDate", DbType.DateTime, objBucketAwardDetails.StartDate);
                db.AddInParameter(dbCommand, "@EndDate", DbType.DateTime, objBucketAwardDetails.EndDate);
                db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, objBucketAwardDetails.CreatedBy);
                db.AddInParameter(dbCommand, "@Active", DbType.String, objBucketAwardDetails.Active);
                if (objBucketAwardDetails.MondayEnabled == true)
                {
                    db.AddInParameter(dbCommand, "@MondayStart", DbType.DateTime, objBucketAwardDetails.MondayStart);
                    db.AddInParameter(dbCommand, "@MondayEnd", DbType.DateTime, objBucketAwardDetails.MondayEnd);
                }
                if (objBucketAwardDetails.TuesdayEnabled == true)
                {
                    db.AddInParameter(dbCommand, "@TuesdayStart", DbType.DateTime, objBucketAwardDetails.TuesdayStart);
                    db.AddInParameter(dbCommand, "@TuesdayEnd", DbType.DateTime, objBucketAwardDetails.TuesdayEnd);
                }
                if (objBucketAwardDetails.WednesdayEnabled == true)
                {
                    db.AddInParameter(dbCommand, "@WednesdayStart", DbType.DateTime, objBucketAwardDetails.WednesdayStart);
                    db.AddInParameter(dbCommand, "@WednesdayEnd", DbType.DateTime, objBucketAwardDetails.WednesdayEnd);
                }
                if (objBucketAwardDetails.ThursdayEnabled == true)
                {
                    db.AddInParameter(dbCommand, "@ThursdayStart", DbType.DateTime, objBucketAwardDetails.ThursdayStart);
                    db.AddInParameter(dbCommand, "@ThursdayEnd", DbType.DateTime, objBucketAwardDetails.ThursdayEnd);
                }
                if (objBucketAwardDetails.FridayEnabled == true)
                {
                    db.AddInParameter(dbCommand, "@FridayStart", DbType.DateTime, objBucketAwardDetails.FridayStart);
                    db.AddInParameter(dbCommand, "@FridayEnd", DbType.DateTime, objBucketAwardDetails.FridayEnd);
                }
                if (objBucketAwardDetails.SaturdayEnabled == true)
                {
                    db.AddInParameter(dbCommand, "@SaturdayStart", DbType.DateTime, objBucketAwardDetails.SaturdayStart);
                    db.AddInParameter(dbCommand, "@SaturdayEnd", DbType.DateTime, objBucketAwardDetails.SaturdayEnd);
                }
                if (objBucketAwardDetails.SundayEnabled == true)
                {
                    db.AddInParameter(dbCommand, "@SundayStart", DbType.DateTime, objBucketAwardDetails.SundayStart);
                    db.AddInParameter(dbCommand, "@SundayEnd", DbType.DateTime, objBucketAwardDetails.SundayEnd);
                }
                db.AddInParameter(dbCommand, "@MondayEnabled", DbType.Boolean, objBucketAwardDetails.MondayEnabled);
                db.AddInParameter(dbCommand, "@TuesdayEnabled", DbType.Boolean, objBucketAwardDetails.TuesdayEnabled);
                db.AddInParameter(dbCommand, "@WednesdayEnabled", DbType.Boolean, objBucketAwardDetails.WednesdayEnabled);
                db.AddInParameter(dbCommand, "@ThursdayEnabled", DbType.Boolean, objBucketAwardDetails.ThursdayEnabled);
                db.AddInParameter(dbCommand, "@FridayEnabled", DbType.Boolean, objBucketAwardDetails.FridayEnabled);
                db.AddInParameter(dbCommand, "@SaturdayEnabled", DbType.Boolean, objBucketAwardDetails.SaturdayEnabled);
                db.AddInParameter(dbCommand, "@SundayEnabled", DbType.Boolean, objBucketAwardDetails.SundayEnabled);
                db.AddInParameter(dbCommand, "@MondayAllDay", DbType.Boolean, objBucketAwardDetails.MondayAllday);
                db.AddInParameter(dbCommand, "@TuesdayAllDay", DbType.Boolean, objBucketAwardDetails.TuesdayAllDay);
                db.AddInParameter(dbCommand, "@WednesdayAllDay", DbType.Boolean, objBucketAwardDetails.WednesdayAllDay);
                db.AddInParameter(dbCommand, "@ThursdayAllDay", DbType.Boolean, objBucketAwardDetails.ThursdayAllDay);
                db.AddInParameter(dbCommand, "@FridayAllDay", DbType.Boolean, objBucketAwardDetails.FridayAllDay);
                db.AddInParameter(dbCommand, "@SaturdayAllDay", DbType.Boolean, objBucketAwardDetails.SaturdayAllDay);
                db.AddInParameter(dbCommand, "@SundayAllDay", DbType.Boolean, objBucketAwardDetails.SundayAllDay);
                db.AddInParameter(dbCommand, "@BlackOutName", DbType.String, objBucketAwardDetails.BlackoutName);
                db.AddInParameter(dbCommand, "@ScheduleType", DbType.Int64, objBucketAwardDetails.ScheduleType);
                
                int iret = 0;
                iret = db.ExecuteNonQuery(dbCommand);
                
                return iret;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertBucketAwardBlackOutDate", "BucketAwardBlackoutDAL", ex.Message);
                return 0;
            }
        }

        public long UpdateBucketAwardBlackOutDate(BucketAwardBlackoutDetails objBucketAwardDetails)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            dbCommand = db.GetStoredProcCommand("DBO.USP_UC_X_BucketAwardBlackOutDate_Upd");
            try
            {
                db.AddInParameter(dbCommand, "@BlackoutDateId", DbType.Int64, objBucketAwardDetails.BlackoutDateID);
                db.AddInParameter(dbCommand, "@StartDate", DbType.DateTime, objBucketAwardDetails.StartDate);
                db.AddInParameter(dbCommand, "@EndDate", DbType.DateTime, objBucketAwardDetails.EndDate);
                db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, objBucketAwardDetails.UpdatedBy);
                db.AddInParameter(dbCommand, "@Active", DbType.String, objBucketAwardDetails.Active);
                db.AddInParameter(dbCommand, "@MondayStart", DbType.DateTime, objBucketAwardDetails.MondayStart);
                db.AddInParameter(dbCommand, "@MondayEnd", DbType.DateTime, objBucketAwardDetails.MondayEnd);
                db.AddInParameter(dbCommand, "@TuesdayStart", DbType.DateTime, objBucketAwardDetails.TuesdayStart);
                db.AddInParameter(dbCommand, "@TuesdayEnd", DbType.DateTime, objBucketAwardDetails.TuesdayEnd);
                db.AddInParameter(dbCommand, "@WednesdayStart", DbType.DateTime, objBucketAwardDetails.WednesdayStart);
                db.AddInParameter(dbCommand, "@WednesdayEnd", DbType.DateTime, objBucketAwardDetails.WednesdayEnd);
                db.AddInParameter(dbCommand, "@ThursdayStart", DbType.DateTime, objBucketAwardDetails.ThursdayStart);
                db.AddInParameter(dbCommand, "@ThursdayEnd", DbType.DateTime, objBucketAwardDetails.ThursdayEnd);
                db.AddInParameter(dbCommand, "@FridayStart", DbType.DateTime, objBucketAwardDetails.FridayStart);
                db.AddInParameter(dbCommand, "@FridayEnd", DbType.DateTime, objBucketAwardDetails.FridayEnd);
                db.AddInParameter(dbCommand, "@SaturdayStart", DbType.DateTime, objBucketAwardDetails.SaturdayStart);
                db.AddInParameter(dbCommand, "@SaturdayEnd", DbType.DateTime, objBucketAwardDetails.SaturdayEnd);
                db.AddInParameter(dbCommand, "@SundayStart", DbType.DateTime, objBucketAwardDetails.SundayStart);
                db.AddInParameter(dbCommand, "@SundayEnd", DbType.DateTime, objBucketAwardDetails.SundayEnd);
                db.AddInParameter(dbCommand, "@MondayEnabled", DbType.Boolean, objBucketAwardDetails.MondayEnabled);
                db.AddInParameter(dbCommand, "@TuesdayEnabled", DbType.Boolean, objBucketAwardDetails.TuesdayEnabled);
                db.AddInParameter(dbCommand, "@WednesdayEnabled", DbType.Boolean, objBucketAwardDetails.WednesdayEnabled);
                db.AddInParameter(dbCommand, "@ThursdayEnabled", DbType.Boolean, objBucketAwardDetails.ThursdayEnabled);
                db.AddInParameter(dbCommand, "@FridayEnabled", DbType.Boolean, objBucketAwardDetails.FridayEnabled);
                db.AddInParameter(dbCommand, "@SaturdayEnabled", DbType.Boolean, objBucketAwardDetails.SaturdayEnabled);
                db.AddInParameter(dbCommand, "@SundayEnabled", DbType.Boolean, objBucketAwardDetails.SundayEnabled);
                db.AddInParameter(dbCommand, "@MondayAllDay", DbType.Boolean, objBucketAwardDetails.MondayAllday);
                db.AddInParameter(dbCommand, "@TuesdayAllDay", DbType.Boolean, objBucketAwardDetails.TuesdayAllDay);
                db.AddInParameter(dbCommand, "@WednesdayAllDay", DbType.Boolean, objBucketAwardDetails.WednesdayAllDay);
                db.AddInParameter(dbCommand, "@ThursdayAllDay", DbType.Boolean, objBucketAwardDetails.ThursdayAllDay);
                db.AddInParameter(dbCommand, "@FridayAllDay", DbType.Boolean, objBucketAwardDetails.FridayAllDay);
                db.AddInParameter(dbCommand, "@SaturdayAllDay", DbType.Boolean, objBucketAwardDetails.SaturdayAllDay);
                db.AddInParameter(dbCommand, "@SundayAllDay", DbType.Boolean, objBucketAwardDetails.SundayAllDay);
                db.AddInParameter(dbCommand, "@BlackOutName", DbType.String, objBucketAwardDetails.BlackoutName);
                db.AddInParameter(dbCommand, "@ScheduleType", DbType.Int64, objBucketAwardDetails.ScheduleType);
                
                int iret = 0;
                iret = db.ExecuteNonQuery(dbCommand);
                
                return iret;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateBucketAwardBlackOutDate", "BucketAwardBlackoutDA", ex.Message);
                return 0;
            }
        }
    }
}

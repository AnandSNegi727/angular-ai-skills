using Entity;
using HA.Flex.DAL;
using ATI.Loyalty.Common.Shared;
using HA.HALo.WebApp.Business;
using HA.HALo.WebApp.Utitlity;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;


namespace BUSINESS.DAL
{
    public class BookingTypeDAL
    {
        #region Member Variables

        public readonly Database _db;
        public readonly LogDAL _logger;

        #endregion

        /// <summary>
        /// Insert Bco Booking Type
        /// </summary>
        /// <param name="BcoBookingType"></param>
        /// <returns>long</returns>
        public static long InsertBcoBookingType(BcoBookingTypeInfo BcoBookingType)
        {
            long saved = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("OFR.usp_UC_X_BookingType_Insert");

            db.AddInParameter(dbCommand, "@Name", DbType.String, BcoBookingType.BcoBookingTypeName);
            db.AddInParameter(dbCommand, "@Description", DbType.String, BcoBookingType.BcoBookingTypeName);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, BcoBookingType.Active);
            db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, BcoBookingType.CreatedBy);


            try
            {
                var obj = db.ExecuteScalar(dbCommand);

                if (obj != null)
                {
                    saved = Convert.ToInt64(obj);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertBcoBookingType", "BcoBookingTypeDAL", ex.Message);
            }
            return saved;
        }

        /// <summary>
        /// Update Bco Booking Type
        /// </summary>
        /// <param name="BcoBookingType"></param>
        /// <returns>long </returns>
        public static long UpdateBcoBookingType(BcoBookingTypeInfo BcoBookingType)
        {
            long saved = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("OFR.usp_UC_X_BookingType_Update");
            db.AddInParameter(dbCommand, "@ID", DbType.Int64, BcoBookingType.BcoBookingTypeId);
            db.AddInParameter(dbCommand, "@Name", DbType.String, BcoBookingType.BcoBookingTypeName);
            db.AddInParameter(dbCommand, "@Description", DbType.String, BcoBookingType.BcoBookingTypeDescription);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, BcoBookingType.Active);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, BcoBookingType.UpdatedBy);
            try
            {
                var obj = db.ExecuteScalar(dbCommand);

                if (obj != null)
                {
                    saved = Convert.ToInt64(obj);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateBcoBookingType", "UpdateBcoBookingType", ex.Message);
            }
            return saved;
        }

        /// <summary>
        /// Get Bco Booking Type
        /// </summary>
        /// <param name="BcoBookingTypeInfo"></param>
        /// <returns>List<BcoBookingTypeInfo></returns>
        public static List<BcoBookingTypeInfo> GetBcoBookingType(BcoBookingTypeInfo objEntity)
        {
            var objReturn = new List<BcoBookingTypeInfo>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("OFR.usp_UC_X_BookingType_Get");

            if (objEntity.ID > 0)
                db.AddInParameter(dbCommand, "@ID", DbType.AnsiString, objEntity.ID);
            db.AddInParameter(dbCommand, "@Name", DbType.String, objEntity.BcoBookingTypeName);
            if (objEntity.Active != null)
                db.AddInParameter(dbCommand, "@Active", DbType.Boolean, objEntity.Active);

            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    while (dataReader.Read())
                    {
                        var result = new BcoBookingTypeInfo
                        {
                            BcoBookingTypeId = DataParser.GetSafeLong(dataReader, "ID", 0),
                            BcoBookingTypeName = DataParser.GetSafeString(dataReader, "Name", string.Empty),
                            BcoBookingTypeDescription = DataParser.GetSafeString(dataReader, "Description", string.Empty),
                            Active = DataParser.GetSafeBool(dataReader, "Active", false),
                        };
                        objReturn.Add(result);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetBcoBookingType", "BcoBookingTypeDAL", ex.Message);
            }
            return objReturn;
        }
    }
}

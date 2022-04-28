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
    public class ProgramTypeDAL
    {
        #region Member Variables

        public readonly Database _db;
        public readonly LogDAL _logger;

        #endregion

        //public static DataSet GetProgramTypeListData(string ProgramTypeName, bool? active)
        //{
        //    DataSet dsProgram = new DataSet();
        //    DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                //Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
        //    DbCommand dbCommand = db.GetStoredProcCommand("OFR.usp_UC_X_ProgramType_Get");
        //    db.AddInParameter(dbCommand, "@ID", DbType.String, ProgramTypeName);
        //    try
        //    {
        //        dsProgram = db.ExecuteDataSet(dbCommand);
        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLoggerDAL.ErrorLog("GetProgramTypeListData", "ProgramTypeDAL", ex.Message);
        //    }
        //    return dsProgram;
        //}

        public static long InsertProgramType(ProgramType ProgramType)
        {
            long saved = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("OFR.usp_UC_X_ProgramType_InsertUpdate");

            db.AddInParameter(dbCommand, "@Name", DbType.String, ProgramType.ProgramTypeName);
            db.AddInParameter(dbCommand, "@Description", DbType.String, ProgramType.ProgramTypeName);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, ProgramType.Active);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, ProgramType.CreatedBy);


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
                ErrorLoggerDAL.ErrorLog("InsertProgramType", "ProgramTypeDAL", ex.Message);
            }
            return saved;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="offerType"></param>
        /// <returns></returns>
        public static long UpdateProgramType(ProgramType ProgramType)
        {
            long saved = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("OFR.usp_UC_X_ProgramType_InsertUpdate");
            db.AddInParameter(dbCommand, "@ID", DbType.Int64, ProgramType.ProgramTypeId);
            db.AddInParameter(dbCommand, "@Name", DbType.String, ProgramType.ProgramTypeName);
            db.AddInParameter(dbCommand, "@Description", DbType.String, ProgramType.ProgramTypeDescription);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, ProgramType.Active);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, ProgramType.UpdatedBy);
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
                ErrorLoggerDAL.ErrorLog("UpdateProgramType", "UpdateProgramType", ex.Message);
            }
            return saved;
        }

        /// <summary>
        /// Get Program Program Type
        /// </summary>
        /// <param name="objEntity"></param>
        /// <returns></returns>
        public static List<ProgramType> GetProgramType(ProgramType objEntity)
        {
            var objReturn = new List<ProgramType>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("OFR.usp_UC_X_ProgramType_Get");

            if (objEntity.ID > 0)
                db.AddInParameter(dbCommand, "@ID", DbType.AnsiString, objEntity.ID);
            db.AddInParameter(dbCommand, "@Name", DbType.String, objEntity.ProgramTypeName);
            if (objEntity.Active != null)
                db.AddInParameter(dbCommand, "@Active", DbType.Boolean, objEntity.Active);

            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    while (dataReader.Read())
                    {
                        var result = new ProgramType
                        {
                            ProgramTypeId = DataParser.GetSafeLong(dataReader, "ID", 0),
                            ProgramTypeName = DataParser.GetSafeString(dataReader, "Name", string.Empty),  
                            Active = DataParser.GetSafeBool(dataReader, "Active", false),
                            UpdatedBy = DataParser.GetSafeString(dataReader, "UpdatedBy", string.Empty),
                            UpdatedDate = DataParser.GetSafeDateTime(dataReader, "UpdatedDate", DateTime.Now),
                            CreatedBy = DataParser.GetSafeString(dataReader, "CreatedBy", string.Empty),
                            CreatedDate = DataParser.GetSafeDateTime(dataReader, "CreatedDate", DateTime.Now),
                        };
                        objReturn.Add(result);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetProgramType", "ProgramTypeDAL", ex.Message);
            }
            return objReturn;
        }

        /// <summary>
        /// Get Program Sub Type
        /// </summary>
        /// <param name="objEntity"></param>
        /// <returns></returns>
        public static List<ProgramSubType> GetProgramSubType(ProgramSubType objEntity)
        {
            var objReturn = new List<ProgramSubType>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("OFR.usp_UC_X_ProgramSubType_GetAll");

            if (objEntity.ProgramSubTypeId > 0)
                db.AddInParameter(dbCommand, "@ID", DbType.String, objEntity.ProgramSubTypeId);

            db.AddInParameter(dbCommand, "@ProgramTypeID", DbType.String, objEntity.ProgramTypeId);
            db.AddInParameter(dbCommand, "@Name", DbType.String, objEntity.ProgramSubTypeName);
            db.AddInParameter(dbCommand, "@Description", DbType.String, objEntity.ProgramSubTypeDescription);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, objEntity.Active);
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    while (dataReader.Read())
                    {
                        var result = new ProgramSubType
                        {
                            ProgramSubTypeId = DataParser.GetSafeLong(dataReader, "ID", 0),
                            ProgramTypeId = DataParser.GetSafeLong(dataReader, "ProgramTypeId", 0),
                            ProgramSubTypeName = DataParser.GetSafeString(dataReader, "Name", string.Empty),
                            ProgramSubTypeDescription = DataParser.GetSafeString(dataReader, "Description", string.Empty),
                            Active = DataParser.GetSafeBool(dataReader, "Active", false),
                            UpdatedBy = DataParser.GetSafeString(dataReader, "UpdatedBy", string.Empty),
                            UpdatedDate = DataParser.GetSafeDateTime(dataReader, "UpdatedDate", DateTime.Now),
                            CreatedBy = DataParser.GetSafeString(dataReader, "CreatedBy", string.Empty),
                            CreatedDate = DataParser.GetSafeDateTime(dataReader, "CreatedDate", DateTime.Now),
                        };
                        objReturn.Add(result);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetProgramSubType", "ProgramTypeDAL", ex.Message);
            }
            return objReturn;
        }

        /// <summary>
        /// Insert Program Program Sub Type
        /// </summary>
        /// <param name="objEntity"></param>
        /// <returns></returns>
        public static long InsertProgramSubType(ProgramSubType objEntity)
        {
            long saved = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("OFR.usp_UC_X_ProgramSubType_Insert");
            db.AddInParameter(dbCommand, "@ProgramTypeID", DbType.String, objEntity.ProgramTypeId);
            db.AddInParameter(dbCommand, "@Name", DbType.String, objEntity.ProgramSubTypeName);
            db.AddInParameter(dbCommand, "@Description", DbType.String, objEntity.ProgramSubTypeName);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, objEntity.Active);
            db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, objEntity.CreatedBy);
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
                ErrorLoggerDAL.ErrorLog("InsertProgramSubType", "ProgramTypeDAL", ex.Message);
            }
            return saved;
        }

        /// <summary>
        /// Update Program Program Sub Type
        /// </summary>
        /// <param name="objEntity"></param>
        /// <returns></returns>
        public static long UpdateProgramSubType(ProgramSubType objEntity)
        {
            long saved = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("OFR.usp_UC_X_ProgramSubType_Update");
            db.AddInParameter(dbCommand, "@ID", DbType.String, objEntity.ProgramSubTypeId);
            db.AddInParameter(dbCommand, "@ProgramTypeID", DbType.String, objEntity.ProgramTypeId);
            db.AddInParameter(dbCommand, "@Name", DbType.String, objEntity.ProgramSubTypeName);
            db.AddInParameter(dbCommand, "@Description", DbType.String, objEntity.ProgramSubTypeName);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, objEntity.Active);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, objEntity.UpdatedBy);
            db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, objEntity.UpdatedDate);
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
                ErrorLoggerDAL.ErrorLog("UpdateProgramSubType", "ProgramTypeDAL", ex.Message);
            }
            return saved;
        }
    }
}

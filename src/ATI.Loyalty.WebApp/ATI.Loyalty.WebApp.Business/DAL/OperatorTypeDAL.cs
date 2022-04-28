using System;
using System.Data;
using System.Data.Common;
using HA.HALo.WebApp.Entity;
using HA.HALo.WebApp.Business;
using HA.HALo.WebApp.Utitlity;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Collections.Generic;
using ATI.Loyalty.Common.Shared;

namespace BUSINESS.DAL
{
    /// <summary>
    /// OperatorTypeDAL
    /// </summary>
    public class OperatorTypeDAL
    {
        /// <summary>
        /// Gets the specified OperatorType.
        /// </summary>
        /// <returns>
        /// OperatorType
        /// </returns>
        public OperatorType GetOperatorTypeByID(long ID)
        {
            OperatorType operatorType = default(OperatorType);
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
                DbCommand dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_GetOperatorType]");
                db.AddInParameter(dbCommand, "@OperatorTypeID", DbType.Int64, ID);
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null && dataReader.Read())
                    {
                        operatorType = new OperatorType();
                        operatorType.ID = DataParser.GetSafeLong(dataReader, "ID", 0);
                        operatorType.Name = DataParser.GetSafeString(dataReader, "Name", string.Empty);
                        operatorType.Description = DataParser.GetSafeString(dataReader, "Description", string.Empty);
                        operatorType.Active = DataParser.GetSafeBool(dataReader, "Active", false);
                        operatorType.CreatedBy = DataParser.GetSafeString(dataReader, "CreatedBy", string.Empty);
                        operatorType.CreatedDate = DataParser.GetSafeDateTime(dataReader, "CreatedDate", DateTime.MinValue);
                        operatorType.UpdatedBy = DataParser.GetSafeString(dataReader, "UpdatedBy", string.Empty);
                        operatorType.UpdatedDate = DataParser.GetSafeDateTime(dataReader, "UpdatedDate", DateTime.MinValue);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetOperatorTypeByID", "OperatorTypeDAL", ex.Message);
            }
            return operatorType;
        }

        public List<OperatorType> GetOperatorType(OperatorType objEntity)
        {
            var objReturn = new List<OperatorType>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_GetOperatorType]");

            if (objEntity.ID > 0)
                db.AddInParameter(dbCommand, "@OperatorTypeID", DbType.AnsiString, objEntity.ID);

            db.AddInParameter(dbCommand, "@Name", DbType.String, objEntity.Name);
            if (objEntity.Active != null)
                db.AddInParameter(dbCommand, "@Active", DbType.Boolean, objEntity.Active);

            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    while (dataReader.Read())
                    {
                        var result = new OperatorType
                        {
                            ID = DataParser.GetSafeLong(dataReader, "ID", 0),
                            Name = DataParser.GetSafeString(dataReader, "Name", string.Empty),
                            Description = DataParser.GetSafeString(dataReader, "Description", string.Empty),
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
                ErrorLoggerDAL.ErrorLog("GetOperatorType", "OperatorTypeDAL", ex.Message);
            }
            return objReturn;
        }


        /// <summary>
        /// Inserts the specified OperatorType.
        /// </summary>
        /// <returns>
        /// long
        /// </returns>
        public long InsertOperatorType(OperatorType operatorType)
        {
            long operatorTypeID = default(long);
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
                DbCommand dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_InsertOperatorType]");
                db.AddInParameter(dbCommand, "@Name", DbType.String, operatorType.Name);
                db.AddInParameter(dbCommand, "@Description", DbType.String, operatorType.Description);
                db.AddInParameter(dbCommand, "@Active", DbType.Boolean, operatorType.Active);
                db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, operatorType.CreatedBy);
                operatorTypeID = db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertOperatorType", "OperatorTypeDAL", ex.Message);
            }
            return operatorTypeID;
        }

        /// <summary>
        /// Updates the specified OperatorType.
        /// </summary>
        /// <returns>
        /// long
        /// </returns>
        public long UpdateOperatorType(OperatorType operatorType)
        {
            long operatorTypeID = default(long);
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
                DbCommand dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_UpdateOperatorType]");
                db.AddInParameter(dbCommand, "@OperatorTypeID", DbType.Int64, operatorType.ID);
                db.AddInParameter(dbCommand, "@Name", DbType.String, operatorType.Name);
                db.AddInParameter(dbCommand, "@Description", DbType.String, operatorType.Description);
                db.AddInParameter(dbCommand, "@Active", DbType.Boolean, operatorType.Active);
                db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, operatorType.UpdatedBy);
                operatorTypeID = db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateOperatorType", "OperatorTypeDAL", ex.Message);
            }
            return operatorTypeID;
        }

        private void PopulateCommandParams(OperatorType operatorType, Database db, System.Data.Common.DbCommand dbCommand)
        {
            db.AddInParameter(dbCommand, "@ID", DbType.Int64, operatorType.ID);
            db.AddInParameter(dbCommand, "@Name", DbType.String, operatorType.Name);
            db.AddInParameter(dbCommand, "@Description", DbType.String, operatorType.Description);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, operatorType.Active);
            db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, operatorType.CreatedBy);
            db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime2, operatorType.CreatedDate);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, operatorType.UpdatedBy);
            db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime2, operatorType.UpdatedDate);
        }
    }
}

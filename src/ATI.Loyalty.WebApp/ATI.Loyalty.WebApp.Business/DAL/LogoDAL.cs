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
    /// LogoDAL
    /// </summary>
    public class LogoDAL
    {
        /// <summary>
        /// Gets the specified Logo.
        /// </summary>
        /// <returns>
        /// Logo
        /// </returns>
        public Logo GetLogoByID(long ID)
        {
            Logo logo = default(Logo);
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
                DbCommand dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_GetLogo]");
                db.AddInParameter(dbCommand, "@LogoID", DbType.Int64, ID);
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null && dataReader.Read())
                    {
                        logo = new Logo();
                        logo.ID = DataParser.GetSafeLong(dataReader, "ID", 0);
                        logo.Name = DataParser.GetSafeString(dataReader, "Name", string.Empty);
                        logo.Description = DataParser.GetSafeString(dataReader, "Description", string.Empty);
                        logo.LogoImg = DataParser.GetSafeBytes(dataReader, "LogoImg", default(byte[]));
                        logo.Active = DataParser.GetSafeBool(dataReader, "Active", false);
                        logo.CreatedBy = DataParser.GetSafeString(dataReader, "CreatedBy", string.Empty);
                        logo.CreatedDate = DataParser.GetSafeDateTime(dataReader, "CreatedDate", DateTime.MinValue);
                        logo.UpdatedBy = DataParser.GetSafeString(dataReader, "UpdatedBy", string.Empty);
                        logo.UpdatedDate = DataParser.GetSafeDateTime(dataReader, "UpdatedDate", DateTime.MinValue);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetLogoByID", "LogoDAL", ex.Message);
            }
            return logo;
        }
        public List<Logo> GetLogo(Logo objEntity)
        {
            var objReturn = new List<Logo>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_GetLogo]");

            if (objEntity.ID > 0)
                db.AddInParameter(dbCommand, "@LogoID", DbType.AnsiString, objEntity.ID);

            db.AddInParameter(dbCommand, "@Name", DbType.String, objEntity.Name);
            if (objEntity.Active != null)
                db.AddInParameter(dbCommand, "@Active", DbType.Boolean, objEntity.Active);

            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    while (dataReader.Read())
                    {
                        var result = new Logo
                        {
                            ID = DataParser.GetSafeLong(dataReader, "ID", 0),
                            Name = DataParser.GetSafeString(dataReader, "Name", string.Empty),
                            Description = DataParser.GetSafeString(dataReader, "Description", string.Empty),
                            LogoImg = DataParser.GetSafeBytes(dataReader, "Logo", default(byte[])),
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
                ErrorLoggerDAL.ErrorLog("GetLogo", "LogoDAL", ex.Message);
            }
            return objReturn;
        }

        /// <summary>
        /// Inserts the specified Logo.
        /// </summary>
        /// <returns>
        /// long
        /// </returns>
        public long InsertLogo(Logo logo)
        {
            long logoID = default(long);
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
                DbCommand dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_InsertLogo]");
                //db.AddInParameter(dbCommand, "@ID", DbType.Int64, logo.ID);
                db.AddInParameter(dbCommand, "@Name", DbType.String, logo.Name);
                db.AddInParameter(dbCommand, "@Description", DbType.String, logo.Description);
                db.AddInParameter(dbCommand, "@Logo", DbType.Binary, logo.LogoImg);
                db.AddInParameter(dbCommand, "@Active", DbType.Boolean, logo.Active);
                db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, logo.CreatedBy);
                //db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime2, logo.CreatedDate);
                //db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, logo.UpdatedBy);
                //db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime2, logo.UpdatedDate);
                logoID = db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertLogo", "LogoDAL", ex.Message);
            }
            return logoID;
        }

        /// <summary>
        /// Updates the specified Logo.
        /// </summary>
        /// <returns>
        /// long
        /// </returns>
        public long UpdateLogo(Logo logo)
        {
            long logoID = default(long);
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
                DbCommand dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_UpdateLogo]");
                db.AddInParameter(dbCommand, "@LogoID", DbType.Int64, logo.ID);
                db.AddInParameter(dbCommand, "@Name", DbType.String, logo.Name);
                db.AddInParameter(dbCommand, "@Description", DbType.String, logo.Description);
                if (logo.LogoImg!=null) db.AddInParameter(dbCommand, "@Logo", DbType.Binary, logo.LogoImg);
                db.AddInParameter(dbCommand, "@Active", DbType.Boolean, logo.Active);
                //db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, logo.CreatedBy);
                //db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime2, logo.CreatedDate);
                db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, logo.UpdatedBy);
                //db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime2, logo.UpdatedDate); logoID = db.ExecuteNonQuery(dbCommand);
                logoID = db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateLogo", "LogoDAL", ex.Message);
            }
            return logoID;
        }

        private void PopulateCommandParams(Logo logo, Database db, System.Data.Common.DbCommand dbCommand)
        {
            db.AddInParameter(dbCommand, "@ID", DbType.Int64, logo.ID);
            db.AddInParameter(dbCommand, "@Name", DbType.String, logo.Name);
            db.AddInParameter(dbCommand, "@Description", DbType.String, logo.Description);
            db.AddInParameter(dbCommand, "@Logo", DbType.Binary, logo.LogoImg);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, logo.Active);
            db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, logo.CreatedBy);
            db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime2, logo.CreatedDate);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, logo.UpdatedBy);
            db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime2, logo.UpdatedDate);
        }
    }
}

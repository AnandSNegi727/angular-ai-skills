using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HA.HALo.WebApp.Entity;
using Microsoft.Practices.EnterpriseLibrary.Data;
using HA.HALo.WebApp.Business;
using System.Data.Common;
using System.Data;
using HA.HALo.WebApp.Utitlity;
using ATI.Loyalty.Common.Shared;

namespace BUSINESS
{
    public class LetterTemplateDAL
    {
        #region LetterTemplate
        public LetterTemplate GetLetterTemplateByID(long ID)
        {
            LetterTemplate LetterTemplate = default(LetterTemplate);
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
                DbCommand dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_GetLetterTemplate]");
                db.AddInParameter(dbCommand, "@LetterTemplateID", DbType.Int64, ID);
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null && dataReader.Read())
                    {
                        LetterTemplate = new LetterTemplate();
                        LetterTemplate.ID = DataParser.GetSafeLong(dataReader, "ID", 0);
                        LetterTemplate.Name = DataParser.GetSafeString(dataReader, "Name", string.Empty);
                        LetterTemplate.Letter = DataParser.GetSafeString(dataReader, "Letter", string.Empty);
                        LetterTemplate.Active = DataParser.GetSafeBool(dataReader, "Active", false);
                        LetterTemplate.CreatedBy = DataParser.GetSafeString(dataReader, "CreatedBy", string.Empty);
                        LetterTemplate.CreatedDate = DataParser.GetSafeDateTime(dataReader, "CreatedDate", DateTime.MinValue);
                        LetterTemplate.UpdatedBy = DataParser.GetSafeString(dataReader, "UpdatedBy", string.Empty);
                        LetterTemplate.UpdatedDate = DataParser.GetSafeDateTime(dataReader, "UpdatedDate", DateTime.MinValue);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetLetterTemplateByID", "LetterTemplateDAL", ex.Message);
            }
            return LetterTemplate;
        }

        public List<LetterTemplate> GetLetterTemplate(LetterTemplate objEntity)
        {
            var objReturn = new List<LetterTemplate>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_GetLetterTemplate]");

            if (objEntity.ID > 0)
                db.AddInParameter(dbCommand, "@LetterTemplateID", DbType.AnsiString, objEntity.ID);

            db.AddInParameter(dbCommand, "@Name", DbType.String, objEntity.Name);
            if (objEntity.Active != null)
                db.AddInParameter(dbCommand, "@Active", DbType.Boolean, objEntity.Active);

            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    while (dataReader.Read())
                    {
                        var result = new LetterTemplate
                        {
                            ID = DataParser.GetSafeLong(dataReader, "ID", 0),
                            Name = DataParser.GetSafeString(dataReader, "Name", string.Empty),
                            Letter = DataParser.GetSafeString(dataReader, "Letter", string.Empty),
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
                ErrorLoggerDAL.ErrorLog("GetLetterTemplate", "LetterTemplateDAL", ex.Message);
            }
            return objReturn;
        }


        /// <summary>
        /// Inserts the specified LetterTemplate.
        /// </summary>
        /// <returns>
        /// long
        /// </returns>
        public long InsertLetterTemplate(LetterTemplate LetterTemplate)
        {
            long LetterTemplateID = default(long);
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
                DbCommand dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_InsertLetterTemplate]");
                db.AddInParameter(dbCommand, "@Name", DbType.String, LetterTemplate.Name);
                db.AddInParameter(dbCommand, "@Letter", DbType.String, LetterTemplate.Letter);
                db.AddInParameter(dbCommand, "@Active", DbType.Boolean, LetterTemplate.Active);
                db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, LetterTemplate.CreatedBy);
                var _result = db.ExecuteScalar(dbCommand);
                LetterTemplateID = Convert.ToInt64(_result);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertLetterTemplate", "LetterTemplateDAL", ex.Message);
            }
            return LetterTemplateID;
        }

        /// <summary>
        /// Updates the specified LetterTemplate.
        /// </summary>
        /// <returns>
        /// long
        /// </returns>
        public long UpdateLetterTemplate(LetterTemplate LetterTemplate)
        {
            long LetterTemplateID = default(long);
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
                DbCommand dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_UpdateLetterTemplate]");
                db.AddInParameter(dbCommand, "@LetterTemplateID", DbType.Int64, LetterTemplate.ID);
                db.AddInParameter(dbCommand, "@Name", DbType.String, LetterTemplate.Name);
                db.AddInParameter(dbCommand, "@Letter", DbType.String, LetterTemplate.Letter);
                db.AddInParameter(dbCommand, "@Active", DbType.Boolean, LetterTemplate.Active);
                db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, LetterTemplate.UpdatedBy);
                if (db.ExecuteNonQuery(dbCommand)>0)
                    LetterTemplateID = LetterTemplate.ID;
                else
                    LetterTemplateID = 0;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateLetterTemplate", "LetterTemplateDAL", ex.Message);
            }
            return LetterTemplateID;
        }
        #endregion

        #region LetterTemplateToken
        public List<LetterTemplateToken> GetLetterTemplateToken()
        {
            var objReturn = new List<LetterTemplateToken>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_GetLetterTemplateToken]");

            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    while (dataReader.Read())
                    {
                        var result = new LetterTemplateToken
                        {
                            ID = DataParser.GetSafeLong(dataReader, "ID", 0),
                            Token = DataParser.GetSafeString(dataReader, "Token", string.Empty),
                            Sample = DataParser.GetSafeString(dataReader, "Sample", string.Empty),
                        };
                        objReturn.Add(result);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetLetterTemplateToken", "LetterTemplateDAL", ex.Message);
            }
            return objReturn;
        }
        #endregion

        #region LetterTemplateProperty
        /// <summary>
        /// Gets the specified LetterTemplateProperty.
        /// </summary>
        /// <returns>
        /// LetterTemplateProperty
        /// </returns>
        public LetterTemplateProperty GetLetterTemplateProperty(long LetterTemplateID, long? PropertyID)
        {
            LetterTemplateProperty LetterTemplateProperty = default(LetterTemplateProperty);
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
                DbCommand dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_GetLetterTemplateProperty]");
                db.AddInParameter(dbCommand, "@LetterTemplateID", DbType.Int64, LetterTemplateID);
                if (PropertyID != null) db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, PropertyID);
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null && dataReader.Read())
                    {
                        LetterTemplateProperty = new LetterTemplateProperty();
                        LetterTemplateProperty.LetterTemplateID = DataParser.GetSafeLong(dataReader, "LetterTemplateID", 0);
                        LetterTemplateProperty.PropertyID = DataParser.GetSafeLong(dataReader, "PropertyID", 0);
                        //LetterTemplateProperty.Active = DataParser.GetSafeBool(dataReader, "Active", false);
                        //LetterTemplateProperty.CreatedBy = DataParser.GetSafeString(dataReader, "CreatedBy", string.Empty);
                        //LetterTemplateProperty.CreatedDate = DataParser.GetSafeDateTime(dataReader, "CreatedDate", DateTime.MinValue);
                        //LetterTemplateProperty.UpdatedBy = DataParser.GetSafeString(dataReader, "UpdatedBy", string.Empty);
                        //LetterTemplateProperty.UpdatedDate = DataParser.GetSafeDateTime(dataReader, "UpdatedDate", DateTime.MinValue);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetLetterTemplateProperty", "LetterTemplatePropertyDAL", ex.Message);
            }
            return LetterTemplateProperty;
        }

 
        /// <summary>
        /// Updates the specified LetterTemplateProperty.
        /// </summary>
        /// <returns>
        /// long
        /// </returns>
        public long UpdateLetterTemplateProperty(LetterTemplateProperty LetterTemplateProperty)
        {
            long LetterTemplatePropertyID = default(long);
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
                DbCommand dbCommand = db.GetStoredProcCommand("[BUS].[USP_UC_X_UpdateLetterTemplateProperty]");
                db.AddInParameter(dbCommand, "@LetterTemplateID", DbType.Int64, LetterTemplateProperty.LetterTemplateID);
                db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, LetterTemplateProperty.PropertyID);
                //db.AddInParameter(dbCommand, "@Active", DbType.Boolean, LetterTemplateProperty.Active);
                //db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, LetterTemplateProperty.CreatedBy);
                //db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime2, LetterTemplateProperty.CreatedDate);
                //db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, LetterTemplateProperty.UpdatedBy);
                //db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime2, LetterTemplateProperty.UpdatedDate);
                LetterTemplatePropertyID = db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateLetterTemplateProperty", "LetterTemplatePropertyDAL", ex.Message);
            }
            return LetterTemplatePropertyID;
        }

        #endregion

    }
}

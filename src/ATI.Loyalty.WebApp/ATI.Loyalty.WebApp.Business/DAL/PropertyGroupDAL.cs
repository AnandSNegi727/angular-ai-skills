using System;
using System.Collections.Generic;
using System.Data.Common;
using Entity;
using ATI.Loyalty.Common.Authentication;
using HA.HALo.WebApp.Business;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data;
using BUSINESS.Interfaces;
using System.Reflection;

namespace BUSINESS.DAL
{
    public class PropertyGroupDal: IPropertyGroupDal
    {
        #region Constants
        private const string OFFER_PROPERTIES_PROC = "BYD.usp_UC_X_GetOfferProperties";
        private const string OFFER_MASTER_ID_PARAM = "@OfferMasterId";
        private const string PROPERTY_ID_COLUMN = "PropertyId";
        private const string CORP_PROP_COLUMN = "CorpProp";
        #endregion

        /// <summary>
        /// Get Property Group
        /// </summary>
        /// <param name="objEntity"></param>
        /// <param name="loadProperties"></param>
        /// <returns></returns>
        public static List<PropertyGroup> GetPropertyGroups(PropertyGroup objEntity, bool loadProperties)
        {
            var objReturn = new List<PropertyGroup>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_PropertyGroup_GetAll");
            if (objEntity.Id > 0)
                db.AddInParameter(dbCommand, "@Id", DbType.Int64, objEntity.Id);
            if (!String.IsNullOrEmpty(objEntity.Name))
                db.AddInParameter(dbCommand, "@Name", DbType.AnsiString, objEntity.Name);
            if (!String.IsNullOrEmpty(objEntity.Description))
                db.AddInParameter(dbCommand, "@Description", DbType.AnsiString, objEntity.Description);
            if (!String.IsNullOrEmpty(objEntity.GroupCode))
                db.AddInParameter(dbCommand, "@GroupCode", DbType.AnsiString, objEntity.GroupCode);
            if (!String.IsNullOrEmpty(objEntity.DisplayValue))
                db.AddInParameter(dbCommand, "@DisplayValue", DbType.AnsiString, objEntity.DisplayValue);
            if (objEntity.Active != null)
                db.AddInParameter(dbCommand, "@Active", DbType.Boolean, objEntity.Active);
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    while (dataReader.Read())
                    {
                        var result = new PropertyGroup();
                        result.Id = DataParser.GetSafeLong(dataReader, "Id", 0);
                        result.Name = DataParser.GetSafeString(dataReader, "Name", string.Empty);
                        result.Description = DataParser.GetSafeString(dataReader, "Description", string.Empty);
                        result.GroupCode = DataParser.GetSafeString(dataReader, "GroupCode", string.Empty);
                        result.DisplayValue = DataParser.GetSafeString(dataReader, "DisplayValue", string.Empty);
                        result.Active = DataParser.GetSafeBool(dataReader, "Active", false);
                        result.UpdatedBy = DataParser.GetSafeString(dataReader, "UpdatedBy", string.Empty);                        
                        result.CreatedBy = DataParser.GetSafeString(dataReader, "CreatedBy", string.Empty);
                        result.CreatedDate = DataParser.GetSafeDateTime(dataReader, "CreatedDate", DateTime.Now);
                        if (loadProperties)
                        {
                            result.PropertyList =
                                new List<Property>(GetPropertyGroupAssociatedProperties(result.Id));
                        }
                        objReturn.Add(result);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPropertyGroups", "PropertyGroupDal", ex.Message);
            }
            return objReturn;
        }

        /// <summary>
        /// Get Group Associated Properties
        /// </summary>
        /// <param name="offerGroupPropertyId"></param>
        /// <returns></returns>
        private static IEnumerable<Property> GetPropertyGroupAssociatedProperties(long offerGroupPropertyId)
        {
            var objReturn = new List<Property>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_PropertyGroupProperty_GetAll");
            db.AddInParameter(dbCommand, "@PropertyGroupID", DbType.Int64, offerGroupPropertyId);
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    while (dataReader.Read())
                    {
                        var result = new Property
                        {
                            PropertyId= DataParser.GetSafeLong(dataReader, "PropertyID", 0),
                            PropertyName = DataParser.GetSafeString(dataReader, "PropertyName", string.Empty),
                        };
                        objReturn.Add(result);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPropertyGroupAssociatedProperties", "PropertyGroupDal", ex.Message);
            }
            return objReturn;
        }

        /// <summary>
        /// Insert Property Group
        /// </summary>
        /// <param name="objEntity"></param>
        /// <returns></returns>
        public static long InsertPropertyGroup(PropertyGroup objEntity)
        {
            long saved = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_PropertyGroup_Insert");                                      
                db.AddInParameter(dbCommand, "@Name", DbType.AnsiString, objEntity.Name);            
                db.AddInParameter(dbCommand, "@Description", DbType.AnsiString, objEntity.Description);            
                db.AddInParameter(dbCommand, "@GroupCode", DbType.AnsiString, objEntity.GroupCode);            
                db.AddInParameter(dbCommand, "@DisplayValue", DbType.AnsiString, objEntity.DisplayValue);            
                db.AddInParameter(dbCommand, "@Active", DbType.Boolean, objEntity.Active);
                db.AddInParameter(dbCommand, "@CreatedBy", DbType.AnsiString, objEntity.CreatedBy);
                db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, objEntity.CreatedDate);                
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
                ErrorLoggerDAL.ErrorLog("InsertPropertyGroup", "PropertyGroupDal", ex.Message);
            }
            return saved;
        }

        /// <summary>
        /// Update Property Group
        /// </summary>
        /// <param name="objEntity"></param>
        /// <returns></returns>
        public static long UpdatePropertyGroup(PropertyGroup objEntity)
        {
            long saved = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_PropertyGroup_Update");
            db.AddInParameter(dbCommand, "@ID", DbType.Int64, objEntity.Id);
            db.AddInParameter(dbCommand, "@Name", DbType.AnsiString, objEntity.Name);
            db.AddInParameter(dbCommand, "@Description", DbType.AnsiString, objEntity.Description);
            db.AddInParameter(dbCommand, "@GroupCode", DbType.AnsiString, objEntity.GroupCode);
            db.AddInParameter(dbCommand, "@DisplayValue", DbType.AnsiString, objEntity.DisplayValue);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, objEntity.Active);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.AnsiString, objEntity.UpdatedBy);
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
                ErrorLoggerDAL.ErrorLog("UpdatePropertyGroup", "PropertyGroupDal", ex.Message);
            }
            return saved;
        }

        /// <summary>
        /// Insert Property Group
        /// </summary>        
        /// <returns></returns>
        public static void InsertPropertyGroupProperty(long propertyGroupId, string propertyIDs)
        {           
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_PropertyGroupProperty_Insert");
            db.AddInParameter(dbCommand, "@PropertyGroupID", DbType.Int64, propertyGroupId);
            db.AddInParameter(dbCommand, "@PropertyID", DbType.AnsiString, propertyIDs);           
            try
            {
                db.ExecuteScalar(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertPropertyGroupProperty", "PropertyGroupDal", ex.Message);
            }            
        }

        /// <summary>
        /// Gets the property group properties.
        /// </summary>
        /// <param name="propertyGroupId">The property group identifier.</param>
        /// <returns></returns>
        public List<Property> GetPropertiesAssociatedWithOffer(long offerMasterId)
        {
            List<Property> properties = new List<Property>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand(OFFER_PROPERTIES_PROC);
            db.AddInParameter(dbCommand, OFFER_MASTER_ID_PARAM, DbType.Int64, offerMasterId);
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    while (dataReader.Read())
                    {
                        var result = new Property
                        {
                            PropertyId = DataParser.GetSafeLong(dataReader, PROPERTY_ID_COLUMN, 0),
                            PropertyName = DataParser.GetSafeString(dataReader, CORP_PROP_COLUMN, string.Empty),
                        };
                        properties.Add(result);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
            return properties;
        }
    }
}

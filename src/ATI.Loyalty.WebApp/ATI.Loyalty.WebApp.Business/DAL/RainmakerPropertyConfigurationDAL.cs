using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using HA.HALo.WebApp.Entity;
using HA.HALo.WebApp.Utitlity;
using Microsoft.Practices.EnterpriseLibrary.Data;
using HA.HALo.WebApp.Business;
using Entity;
using ATI.Loyalty.Common.Shared;

namespace BUSINESS.DAL
{
    public class RainmakerPropertyConfigurationDAL
    {
        public static List<RainmakerPropConfig> GetRainmakerProperty(long? propertyId, bool? isAll)
        {
            List<RainmakerPropConfig> lstRainMakerProp = new List<RainmakerPropConfig>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("[RMK].[USP_UC_X_Property_Get]");
            if (propertyId != 0)
            {
                db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, propertyId);
                db.AddInParameter(dbCommand, "@isALL", DbType.Boolean, isAll);
            }
            try
            {
                RainmakerPropConfig RainMakerProp = null;
                using (IDataReader reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        RainMakerProp = new RainmakerPropConfig();
                        RainMakerProp.PropertyName = DataParser.GetSafeString(reader, "PropertyName", string.Empty);
                        RainMakerProp.PropertyID =  DataParser.GetSafeLong(reader, "PropertyID", 0);
                        RainMakerProp.GenerateExtract = DataParser.GetSafeBool(reader, "GenerateExtract", false);
                        RainMakerProp.IncludeRetail = DataParser.GetSafeBool(reader, "IncludeRetail", false);
                        RainMakerProp.OutputDirectory = DataParser.GetSafeString(reader, "OutputDirectory", string.Empty);
                        RainMakerProp.Active = DataParser.GetSafeBool(reader, "Active", false);
                        lstRainMakerProp.Add(RainMakerProp);

                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetRainmakerProperty", "RainmakerPropertyConfigurationDAL", ex.Message);
            }
            return lstRainMakerProp;
        }
        public static List<RainmakerPropConfigGroup> GetRainmakerPropertyGroup(long? groupPropertID=null,long? PropertID=null)
        {
            List<RainmakerPropConfigGroup> lstRainMakerPropConfig = new List<RainmakerPropConfigGroup>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("[RMK].[USP_UC_X_PropertyGroupProperty_Get]");
            if (groupPropertID != 0)
            {
                db.AddInParameter(dbCommand, "@GroupPropId", DbType.Int64, groupPropertID);
            }
            if (PropertID !=0)
            {
                db.AddInParameter(dbCommand, "@ProperyID", DbType.Int64, PropertID);
            }
            try
            {
                RainmakerPropConfigGroup RainMakerConfig = null;
                using (IDataReader reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        RainMakerConfig = new RainmakerPropConfigGroup();
                        RainMakerConfig.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                        RainMakerConfig.Name = reader.GetString(reader.GetOrdinal("Name"));
                        RainMakerConfig.Active = reader.GetBoolean(reader.GetOrdinal("Active"));
                        lstRainMakerPropConfig.Add(RainMakerConfig);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetRainmakerPropertyGroup", "RainmakerPropertyConfigurationDAL", ex.Message);
            }
            return lstRainMakerPropConfig;
        }
        public static long RainmakerPropertyInsUpd(RainmakerPropConfig objRainmakerProperty)
        {
            long saved = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("[RMK].[usp_UC_X_Property_InsUpd]");
            db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, objRainmakerProperty.PropertyID);
            db.AddInParameter(dbCommand, "@GenerateExtract", DbType.Boolean, objRainmakerProperty.GenerateExtract);
            db.AddInParameter(dbCommand, "@IncludeRetail", DbType.Boolean, objRainmakerProperty.IncludeRetail);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, objRainmakerProperty.Active);
            db.AddInParameter(dbCommand, "@OutputDirectory", DbType.String, objRainmakerProperty.OutputDirectory);
            db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, objRainmakerProperty.CreatedBy);
            db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, DateTime.Now);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, objRainmakerProperty.UpdatedBy);
            db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, DateTime.Now);
            try
            {
                var obj = db.ExecuteNonQuery(dbCommand);
                saved = (long)obj;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("RainmakerPropertyInsUpd", "RainmakerPropertyConfigurationDAL", ex.Message);        
            }
            return saved;
        }

        public static long RainmakerPropertyGroupInsUpd(RainmakerPropConfigGroup objRainmakerPropertyGroup)
        {
            long saved = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("[RMK].[usp_UC_X_PropertyGroup_InsUpd]");
            db.AddInParameter(dbCommand, "@ID", DbType.Int64, objRainmakerPropertyGroup.ID);     
            db.AddInParameter(dbCommand, "@Name", DbType.String, objRainmakerPropertyGroup.Name);    
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, objRainmakerPropertyGroup.Active);
            db.AddInParameter(dbCommand, "@PropertyIDs", DbType.String, objRainmakerPropertyGroup.PropertyIDs);
            db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, objRainmakerPropertyGroup.CreatedBy);
            db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, DateTime.Now);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, objRainmakerPropertyGroup.UpdatedBy);
            db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, DateTime.Now);
            try
            {
                var obj = db.ExecuteNonQuery(dbCommand);
                saved = (long)obj;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("RainmakerPropertyGroupInsUpd", "RainmakerPropertyConfigurationDAL", ex.Message);
            }
            return saved;
        }
        public static List<RainmakerPropConfig> GetRainmakerPropertyList(long? GroupPropId)
        {
            List<RainmakerPropConfig> lstRainMakerProp = new List<RainmakerPropConfig>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("[RMK].[USP_UC_X_PropertyGroupProperty_GetPropertyList]");
            if (GroupPropId != 0)
            {
                db.AddInParameter(dbCommand, "@GroupPropId", DbType.Int64, GroupPropId);
            }
            try
            {
                RainmakerPropConfig RainMakerProp = null;
                using (IDataReader reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        RainMakerProp = new RainmakerPropConfig();
                        RainMakerProp.PropertyName = reader.GetString(reader.GetOrdinal("PropertyName"));
                        RainMakerProp.PropertyID = reader.GetInt64(reader.GetOrdinal("PropertyID"));                       
                        lstRainMakerProp.Add(RainMakerProp);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetRainmakerPropertyList", "RainmakerPropertyConfigurationDAL", ex.Message);
            }
            return lstRainMakerProp;
        }
    }
}

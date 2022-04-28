using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HA.HALo.WebApp.Entity;
using System.Data.Common;
using Microsoft.Practices.EnterpriseLibrary.Data;
using HA.Flex.DAL;
using System.Data;
using HA.HALo.WebApp.Utitlity;
using BUSINESS.Interfaces;
using ATI.Loyalty.Common.Shared;
using static System.Reflection.MethodBase;
using HA.HALo.WebApp.Business;

namespace HA.HALo.WebApp.BUSINESS
{
    public class ConfigADGroupDAL : IConfigADGroupDAL
    {
        /// <summary>
        /// The database
        /// </summary>
        Database db;
        /// <summary>
        /// The logger
        /// </summary>
        LogDAL logger = null;

        public ConfigADGroupDAL()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            logger = new LogDAL();
        }

        /// <summary>
        /// Gets the ad group list.
        /// </summary>
        /// <param name="ADGroupID">The ad group identifier.</param>
        /// <param name="ADGroupName">Name of the ad group.</param>
        /// <returns></returns>
        public List<ADGroup> GetADGroupList(long? ADGroupID, string ADGroupName)
        {
            List<ADGroup> list = new List<ADGroup>();

            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            logger = new LogDAL();
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_U_ADGroupWebApp_Get");
            db.AddInParameter(dbCommand, "@ADGroupID", DbType.Int64, ADGroupID);
            db.AddInParameter(dbCommand, "@ADGroupName", DbType.String, ADGroupName);

            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {

                    while (reader.Read())
                    {
                        var data = new ADGroup();
                        data.ID = reader.GetInt64(reader.GetOrdinal("ADGroupID"));
                        data.Name = DataParser.GetSafeString(reader, "ADGroupName", "");
                        data.Global = DataParser.GetSafeBool(reader, "Global", false);
                        list.Add(data);
                    }
                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("ConfigADGroupDAL", "GetADGroupList", ex);
            }

            return list;
        }

        /// <summary>
        /// Inserts the ad group.
        /// </summary>
        /// <param name="ADGroupName">Name of the ad group.</param>
        /// <param name="Global">if set to <c>true</c> [global].</param>
        /// <returns></returns>
        public long InsertADGroup(string ADGroupName, bool Global)
        {
            long savedID = 0;

            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            logger = new LogDAL();

            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_U_ADGroupWebApp_Insert");
            db.AddInParameter(dbCommand, "@ADGroupName", DbType.String, ADGroupName);
            db.AddInParameter(dbCommand, "@Global", DbType.Boolean, Global);

            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        savedID = reader.GetInt64(reader.GetOrdinal("RESULT"));
                    }
                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("ConfigADGroupDAL", "InsertADGroup", ex);
                savedID = 0;
            }


            return savedID;
        }

        /// <summary>
        /// Updates the ad group.
        /// </summary>
        /// <param name="ADGroupID">The ad group identifier.</param>
        /// <param name="ADGroupName">Name of the ad group.</param>
        /// <param name="Global">if set to <c>true</c> [global].</param>
        /// <returns></returns>
        public long UpdateADGroup(long ADGroupID, string ADGroupName, bool Global)
        {
            long savedID = 0;

            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            logger = new LogDAL();
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_U_ADGroupWebApp_Update");
            db.AddInParameter(dbCommand, "@ADGroupID", DbType.Int64, ADGroupID);
            db.AddInParameter(dbCommand, "@ADGroupName", DbType.String, ADGroupName);
            db.AddInParameter(dbCommand, "@Global", DbType.Boolean, Global);

            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        savedID = reader.GetInt64(reader.GetOrdinal("RESULT"));
                    }
                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("ConfigADGroupDAL", "UpdateADGroup", ex);
                savedID = 0;
            }

            return savedID;
        }

        /// <summary>
        /// Deletes the ad group.
        /// </summary>
        /// <param name="ADGroupID">The ad group identifier.</param>
        /// <returns></returns>
        public int DeleteADGroup(long ADGroupID)
        {
            int deleted = 0;

            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            logger = new LogDAL();
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_U_ADGroup_Delete");
            db.AddInParameter(dbCommand, "@ADGroupID", DbType.Int64, ADGroupID);

            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        deleted = reader.GetInt32(reader.GetOrdinal("RESULT"));
                    }
                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("ConfigADGroupDAL", "UpdateADGroup", ex);
                deleted = 0;
            }

            return deleted;
        }

        /// <summary>
        /// Saves the ad group property list.
        /// </summary>
        /// <param name="ADGroupID">The ad group identifier.</param>
        /// <param name="PropertyIDs">The property i ds.</param>
        /// <param name="UpdatedBy">The updated by.</param>
        /// <param name="DefaultPropertyID">The default property identifier.</param>
        /// <returns></returns>
        public bool SaveADGroupPropertyList(long ADGroupID, string PropertyIDs, string UpdatedBy, int DefaultPropertyID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            logger = new LogDAL();
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_X_ADGroupSiteXref_ins");
            int ret = 0;

            db.AddInParameter(dbCommand, "ADGroupId", DbType.Int64, ADGroupID);
            db.AddInParameter(dbCommand, "SiteIds", DbType.String, PropertyIDs);
            db.AddInParameter(dbCommand, "CreatedBy", DbType.String, UpdatedBy);
            if (DefaultPropertyID > 0)
            {
                db.AddInParameter(dbCommand, "DefaultSiteId", DbType.Int32, DefaultPropertyID);
            }
            try
            {
                ret = db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                logger.InsertLog("ConfigADGroupDAL", "SaveADGroupPropertyList", ex);
                return false;
            }

            return (ret > 0);
        }

        /// <summary>
        /// Gets the ad group property list.
        /// </summary>
        /// <param name="ADGroupID">The ad group identifier.</param>
        /// <returns></returns>
        public List<ADGroupProperty> GetADGroupPropertyList(long ADGroupID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            logger = new LogDAL();
            List<ADGroupProperty> adGroupPropertyList = new List<ADGroupProperty>();

            DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_X_PropForADGroup_get");
            db.AddInParameter(dbCommand, "@ADGroupID", DbType.Int64, ADGroupID);
            db.AddInParameter(dbCommand, "@SelectedFlag", DbType.String, 'Y');

            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        ADGroupProperty data = new ADGroupProperty();
                        data.PropertyID = reader.GetInt64(reader.GetOrdinal("PropertyID"));
                        data.PropertyName = reader.GetString(reader.GetOrdinal("SiteName"));
                        data.DefaultFlag = reader.GetBoolean(reader.GetOrdinal("DefaultFlag"));

                        adGroupPropertyList.Add(data);
                    }
                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("ConfigADGroupDAL", "GetADGroupPropertyList", ex);
            }

            return adGroupPropertyList;
        }

        /// <summary>
        /// Gets all active properties.
        /// </summary>
        /// <returns></returns>
        public DataSet GetAllActiveProperties()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            logger = new LogDAL();
            DataSet allProperties = new DataSet();

            DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_X_Property_GetActive");

            allProperties = db.ExecuteDataSet(dbCommand);

            return allProperties;
        }

        /// <summary>
        /// Gets the property list by ad groups.
        /// </summary>
        /// <param name="ADGroupIds">The ad group ids.</param>
        /// <param name="ADGroupNames">The ad group names.</param>
        /// <returns></returns>
        public DataSet GetPropertyListByADGroups(string ADGroupIds, string ADGroupNames)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            logger = new LogDAL();
            DataSet allProperties = new DataSet();
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_X_ADGroupPropXref_Get");
            if (!string.IsNullOrEmpty(ADGroupIds)) db.AddInParameter(dbCommand, "@ADGroupIds", DbType.String, ADGroupIds);
            if (!string.IsNullOrEmpty(ADGroupNames)) db.AddInParameter(dbCommand, "@ADGroupNames", DbType.String, ADGroupNames);
            try
            {
                allProperties = db.ExecuteDataSet(dbCommand);
                return allProperties;
            }
            catch (Exception ex)
            {
                logger.InsertLog("ConfigADGroupDAL", "GetPropertyListByADGroups", ex);
            }

            return allProperties;
        }

        /// <summary>
        /// Saves the comp limits.
        /// </summary>
        /// <param name="adGroup">The ad group.</param>
        /// <returns></returns>
        public bool SaveCompLimits(ADGroup adGroup)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_AdGroupCompLimits_mrg");
            int ret = 0;

            if (adGroup.AdGroupCompLimitXrefID > 0)
            {
                db.AddInParameter(dbCommand, "AdGroupCompLimitXrefID", DbType.String, adGroup.AdGroupCompLimitXrefID);
            }
            db.AddInParameter(dbCommand, "adgroup", DbType.String, adGroup.Name);
            db.AddInParameter(dbCommand, "LimitsPerTransaction", DbType.Decimal, adGroup.CompDollarLimit);
            db.AddInParameter(dbCommand, "LimitsPerUser", DbType.Decimal, adGroup.CompDollarUserLimit);
            db.AddInParameter(dbCommand, "MaxNegativeLimits", DbType.Decimal, adGroup.CompDollarNegativeLimit);
            db.AddInParameter(dbCommand, "LimitsPerGuest", DbType.Decimal, adGroup.CompDollarGuestLimit);
            db.AddInParameter(dbCommand, "OverrideLimitsPerTransaction", DbType.Boolean, adGroup.CompDollarLimitOverride);
            db.AddInParameter(dbCommand, "OverrideLimitsPerUser", DbType.Boolean, adGroup.CompDollarUserLimitOverride);
            db.AddInParameter(dbCommand, "OverrideMaxNegativeLimits", DbType.Boolean, adGroup.CompDollarNegativeLimitOverride);
            db.AddInParameter(dbCommand, "OverrideLimitsPerGuest", DbType.Boolean, adGroup.CompDollarGuestLimitOverride);
            db.AddInParameter(dbCommand, "CreatedBy", DbType.String, adGroup.CreatedBy);
            db.AddInParameter(dbCommand, "CreatedDate", DbType.DateTime, adGroup.CreatedDate);
            db.AddInParameter(dbCommand, "UpdatedBy", DbType.String, adGroup.UpdatedBy);
            db.AddInParameter(dbCommand, "UpdatedDate", DbType.DateTime, adGroup.UpdatedDate);

            try
            {
                ret = db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }

            return (ret > 0);
        }

    }
}

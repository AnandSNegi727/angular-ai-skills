using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utitlity;
using BUSINESS.Interfaces;
using Microsoft.Practices.EnterpriseLibrary.Data;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Transactions;
using static System.Reflection.MethodBase;

namespace ATI.Loyalty.WebApp.BUSINESS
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
            db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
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
            db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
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
            db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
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
            db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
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
            db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            logger = new LogDAL();
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_U_ADGroup_Delete");
            db.AddInParameter(dbCommand, "@ADGroupID", DbType.Int64, ADGroupID);

            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    using (var reader = db.ExecuteReader(dbCommand))

                    {
                        while (reader.Read())
                        {
                            deleted = reader.GetInt32(reader.GetOrdinal("RESULT"));
                        }
                    }
                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("ConfigADGroupDAL", "UpdateADGroup", ex);
                deleted = -1;
            }

            return deleted;
        }

        /// <summary>
        /// Saves the ad group property list.
        /// </summary>
        /// <param name="dtADGroup">datatable containg all the ADGroups to be saved</param>
        /// <param name="isBulk">determines whether this is a bulk operation</param>
        /// <param name="createdBy"> user who created it</param>
        /// <param name="isUpdate">determines if newly created or updated</param>
        /// <returns></returns>
        public Tuple<long, string> SaveADGroupPropertyList(DataTable dtADGroup, bool isBulk, string createdBy, bool isUpdate, bool isGroupPropertyMapping)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            SqlDatabase database = new SqlDatabase(db.ConnectionString);
            logger = new LogDAL();
            int ret = 0;
            long identityValue = -1;
            string errorMessage = string.Empty;
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    using (DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_X_ADGroupSiteXref_ins"))
                    {
                        database.AddInParameter(dbCommand, "ADGroup", SqlDbType.Structured, dtADGroup);
                        database.AddInParameter(dbCommand, "Isbulk", DbType.Boolean, isBulk);
                        database.AddInParameter(dbCommand, "IsUpdate", DbType.Boolean, isUpdate);
                        database.AddInParameter(dbCommand, "CreatedBy", DbType.String, createdBy);
                        database.AddInParameter(dbCommand, "IsGroupPropertyMapping", DbType.Boolean, isGroupPropertyMapping);
                        dbCommand.Parameters.Add(new SqlParameter { ParameterName = "@ADGroupId", Value =dtADGroup.Rows[0][3], SqlDbType = SqlDbType.BigInt, Direction = ParameterDirection.InputOutput });

                        ret = database.ExecuteNonQuery(dbCommand);
                        string output = database.GetParameterValue(dbCommand, "ADGroupId").ToString();

                        if (!string.IsNullOrEmpty(output))
                            identityValue = Convert.ToInt64(output);
                        scope.Complete();
                    }
                }
            }
            catch (SqlException ex)
            {
                errorMessage = ex.Message;
                logger.InsertLog("ConfigADGroupDAL", "SaveADGroupPropertyList", ex);

            }
            catch (Exception ex)
            {
                logger.InsertLog("ConfigADGroupDAL", "SaveADGroupPropertyList", ex);
                return Tuple.Create(identityValue, errorMessage);
            }

            return Tuple.Create(identityValue, errorMessage);
        }

        /// <summary>
        /// Gets the ad group property list.
        /// </summary>
        /// <param name="ADGroupID">The ad group identifier.</param>
        /// <returns></returns>
        public List<ADGroupProperty> GetADGroupPropertyList(long ADGroupID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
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
            db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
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
            db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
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
            db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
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

        public List<Ati.Buckets.Models.BO.Cache.Limits.BucketAdjustmentLimit> GetADGroupAdjustmentLimits(int bucketViewId)
        {
            List<Ati.Buckets.Models.BO.Cache.Limits.BucketAdjustmentLimit> list = new List<Ati.Buckets.Models.BO.Cache.Limits.BucketAdjustmentLimit>();

            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            logger = new LogDAL();
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_ADGroupLimits_sel");           
            db.AddInParameter(dbCommand, "BucketViewID", DbType.Int32, bucketViewId);
            
            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {

                    while (reader.Read())
                    {
                        var data = new Ati.Buckets.Models.BO.Cache.Limits.BucketAdjustmentLimit();
                        data.ADGroupLimitID = reader.GetInt64(reader.GetOrdinal("ADGroupLimitID"));
                        data.BucketViewID = reader.GetInt16(reader.GetOrdinal("BucketViewID"));
                        data.MaxAdjustment = reader.GetDecimal(reader.GetOrdinal("MaxAdjustment"));
                        data.ADGroupID = reader.GetInt64(reader.GetOrdinal("ADGroupID"));
                        data.ADGroupName = reader.GetString(reader.GetOrdinal("ADGroupName"));
                        list.Add(data);
                    }
                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("ConfigADGroupDAL", "GetADGroupAdjustmentLimits", ex);
            }

            return list;            
        }

    }
}
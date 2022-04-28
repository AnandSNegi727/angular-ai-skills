using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Transactions;
using Entity;
using HA.Flex.DAL;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Utilities;
using HA.HALo.WebApp.Entity;
using HA.HALo.WebApp.Utitlity;
using Microsoft.Practices.EnterpriseLibrary.Data;

namespace HA.HALo.WebApp.Business
{
    public class UC_X_ADGroupAdjustmentTransactionLimit
    {
        #region Public Properties
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public long ID { set; get; }

        /// <summary>
        /// Gets or sets the bucket type identifier.
        /// </summary>
        /// <value>
        /// The bucket type identifier.
        /// </value>
        public long BucketTypeID { set; get; }

        /// <summary>
        /// Gets or sets the ad group identifier.
        /// </summary>
        /// <value>
        /// The ad group identifier.
        /// </value>
        public long ADGroupID { set; get; }

        /// <summary>
        /// Gets or sets the maximum adjustment.
        /// </summary>
        /// <value>
        /// The maximum adjustment.
        /// </value>
        public decimal MaxAdjustment { set; get; }

        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="UC_X_ADGroupAdjustmentTransactionLimit"/> is active.
        /// </summary>
        /// <value>
        ///   <c>true</c> if active; otherwise, <c>false</c>.
        /// </value>
        public bool Active { set; get; }

        /// <summary>
        /// Gets or sets the updated by.
        /// </summary>
        /// <value>
        /// The updated by.
        /// </value>
        public string UpdatedBy { set; get; }

        #endregion
    }

    public class UC_X_ADGroupMaxTierAdjustment
    {
        #region Public Properties
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public long ID { set; get; }

        /// <summary>
        /// Gets or sets the ad group identifier.
        /// </summary>
        /// <value>
        /// The ad group identifier.
        /// </value>
        public long ADGroupID { set; get; }

        /// <summary>
        /// Gets or sets the maximum tier identifier.
        /// </summary>
        /// <value>
        /// The maximum tier identifier.
        /// </value>
        public long MaxTierID { set; get; }

        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="UC_X_ADGroupMaxTierAdjustment"/> is active.
        /// </summary>
        /// <value>
        ///   <c>true</c> if active; otherwise, <c>false</c>.
        /// </value>
        public bool Active { set; get; }

        /// <summary>
        /// Gets or sets the updated by.
        /// </summary>
        /// <value>
        /// The updated by.
        /// </value>
        public string UpdatedBy { set; get; }
        #endregion
    }

    /// <summary>
    /// Outlet DAL Class
    /// </summary>
    public class OutletDAL
    {
        #region Private Constants
        private const string BUCKET_TYPE_ID = "BucketTypeID";
        #endregion

        #region Public Methods
        public static List<OutletInfo> getAllOutlet(long _lnADGroupId)
        {
            List<OutletInfo> lstOutlet = new List<OutletInfo>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("USP_OutletByADGroups_List");
            if (_lnADGroupId != 0)
            {
                db.AddInParameter(dbCommand, "@ADGroupId", DbType.Int64, _lnADGroupId);
            }
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    lstOutlet = ReadOutlet(dataReader);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("getAllOutlet", "OutletDAL", ex.Message);
            }

            return lstOutlet;
        }

        public List<ADGroup> GetPlayerCompLimits(long playerId, List<long> adGroupIDs, int bucketViewId, DateTime gamingDate, long userId)
        {
            List<ADGroup> adgroupDetails = new List<ADGroup>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                string conn = db.ConnectionString;
                using (SqlConnection objSqlCon = new SqlConnection(conn))
                {
                    objSqlCon.Open();
                    SqlCommand sqlComm = new SqlCommand("usp_UCXAdGroupCompLimitsXref_sel", objSqlCon);
                    sqlComm.Parameters.Add(new SqlParameter() { ParameterName = "@PlayerID", Direction = ParameterDirection.Input, DbType = DbType.Int64, Value = playerId });
                    List<ADGroupID_TVP> adGroupItems = this.GetADGroupTVP(adGroupIDs);
                    OasisLoyaltyTableValueParameter<ADGroupID_TVP> tvp = new OasisLoyaltyTableValueParameter<ADGroupID_TVP>(ATI.Loyalty.Common.Shared.GlobalConstants.ADGroupIDs_TVP);
                    tvp.AddRange(adGroupItems);
                    sqlComm.Parameters.Add(tvp.PopulateInputParameter<ADGroupID_TVP>("@tADGroupID", adGroupItems));
                    sqlComm.Parameters.Add(new SqlParameter() { ParameterName = "@BucketViewID", Direction = ParameterDirection.Input, DbType = DbType.Int32, Value = bucketViewId });
                    sqlComm.Parameters.Add(new SqlParameter() { ParameterName = "@GamingDate", Direction = ParameterDirection.Input, DbType = DbType.DateTime, Value = gamingDate });
                    sqlComm.Parameters.Add(new SqlParameter() { ParameterName = "@UserID", Direction = ParameterDirection.Input, DbType = DbType.Int64, Value = userId });
                    sqlComm.CommandType = CommandType.StoredProcedure;
                    using (DataSet dataSet = db.ExecuteDataSet(sqlComm))
                    {
                        this.ReadAdGroupsDataSet(adgroupDetails, dataSet);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }

            return adgroupDetails;
        }

        public static List<UC_X_ADGroupMaxTierAdjustment> UC_X_ADGroupMaxTierAdjustment_GetAll(long _lnADGroupId)
        {
            List<UC_X_ADGroupMaxTierAdjustment> list = new List<UC_X_ADGroupMaxTierAdjustment>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_ADGroupMaxTierAdjustment_GetAll");
            if (_lnADGroupId != 0)
            {
                db.AddInParameter(dbCommand, "@ADGroupId", DbType.Int64, _lnADGroupId);
            }
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    list = UC_X_ADGroupMaxTierAdjustment_Read(dataReader);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("getAllOutlet", "OutletDAL", ex.Message);
            }

            return list;
        }

        public static bool UC_X_ADGroupMaxTierAdjustment_Insert(long ADGroupID, long MaxTierID, bool Active, string UpdatedBy)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_ADGroupMaxTierAdjustment_Insert");
            int ret = 0;

            db.AddInParameter(dbCommand, "ADGroupID", DbType.Int64, ADGroupID);
            db.AddInParameter(dbCommand, "MaxTierID", DbType.Int64, MaxTierID);
            db.AddInParameter(dbCommand, "Active", DbType.Boolean, Active);
            db.AddInParameter(dbCommand, "UpdatedBy", DbType.AnsiString, UpdatedBy);

            try
            {
                ret = db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                string err = ex.Message;
            }

            return (ret > 0);
        }

        public static bool UC_X_ADGroupMaxTierAdjustment_Update(long ID, long ADGroupID, long MaxTierID, bool Active, string UpdatedBy)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_ADGroupMaxTierAdjustment_Update");
            int ret = 0;

            db.AddInParameter(dbCommand, "ID", DbType.Int64, ID);
            db.AddInParameter(dbCommand, "ADGroupID", DbType.Int64, ADGroupID);
            db.AddInParameter(dbCommand, "MaxTierID", DbType.Int64, MaxTierID);
            db.AddInParameter(dbCommand, "Active", DbType.Boolean, Active);
            db.AddInParameter(dbCommand, "UpdatedBy", DbType.AnsiString, UpdatedBy);

            try
            {
                ret = db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                string err = ex.Message;
            }

            return (ret > 0);
        }

        public static bool USP_ADGroupMaxTierAdjustment_Mrg(long ADGroupID, long MaxTierID, bool Active, long userId, long? menuId = null)
        {
            int ret = 0;
            using (TransactionScope scope = new TransactionScope())
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
                DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_ADGroupMaxTierAdjustment_mrg");

                db.AddInParameter(dbCommand, "ADGroupID", DbType.Int64, ADGroupID);
                db.AddInParameter(dbCommand, "MaxTierID", DbType.Int64, MaxTierID);
                db.AddInParameter(dbCommand, "Active", DbType.Boolean, Active);
                db.AddInParameter(dbCommand, "UserID", DbType.Int64, userId);
                if (menuId != null) { db.AddInParameter(dbCommand, "MenuID", DbType.Int64, menuId); }

                try
                {
                    ret = db.ExecuteNonQuery(dbCommand);
                    scope.Complete();
                }
                catch (Exception ex)
                {
                    string err = ex.Message;
                }
            }
            return (ret > 0);
        }

        public static List<LookupInfo> USP_UC_X_ADGroupMaxTierAdjustment_GetAvailableTiers(string adgroups)
        {
            List<LookupInfo> list = new List<LookupInfo>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_X_ADGroupMaxTierAdjustment_GetAvailableTiers");

            db.AddInParameter(dbCommand, "adgroups", DbType.AnsiString, adgroups);

            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    while (dataReader.Read())
                    {
                        LookupInfo one = new LookupInfo();
                        one.ID = DataParser.GetSafeLong(dataReader, "TierID", 0);
                        one.Name = DataParser.GetSafeString(dataReader, "TierName", "");
                        list.Add(one);
                    }
                }
            }
            catch (Exception ex)
            {
                string err = ex.Message;
            }
            list = list.OrderBy(x => x.Name).ToList();
            return list;
        }

        #endregion

        #region Private Methods
        private static List<OutletInfo> ReadOutlet(IDataReader dataReader)
        {
            List<OutletInfo> lstOutlet = new List<OutletInfo>();
            if (dataReader != null)
            {
                while (dataReader.Read())
                {
                    OutletInfo objOutlet = new OutletInfo();
                    objOutlet.OutletID = DataParser.GetSafeLong(dataReader, "OutletID", 0);
                    objOutlet.OutletName = DataParser.GetSafeString(dataReader, "OutletName", string.Empty);
                    objOutlet.ADGroupID = DataParser.GetSafeLong(dataReader, "AdgroupId", 0);
                    lstOutlet.Add(objOutlet);
                }
            }
            return lstOutlet;
        }

        private ADGroup ReadAdGroup(IDataReader dataReader)
        {
            ADGroup adGroup = new ADGroup();
            if (dataReader != null)
            {
                while (dataReader.Read())
                {
                    adGroup.AdGroupCompLimitXrefID = DataParser.GetSafeLong(dataReader, "AdGroupCompLimitXrefID", 0);
                    adGroup.ID = DataParser.GetSafeLong(dataReader, "AdGroupID", 0);
                    adGroup.CompDollarLimit = DataParser.GetSafeDecimal(dataReader, "LimitsPerTransaction", 0);
                    adGroup.CompDollarUserLimit = DataParser.GetSafeDecimal(dataReader, "LimitsPerUser", 0);
                    adGroup.CompDollarGuestLimit = DataParser.GetSafeDecimal(dataReader, "LimitsPerGuest", 0);
                    adGroup.CompDollarNegativeLimit = DataParser.GetSafeDecimal(dataReader, "MaxNegativeLimits", 0);
                    adGroup.CompDollarLimitOverride = DataParser.GetSafeBool(dataReader, "OverrideLimitsPerTransaction", false);
                    adGroup.CompDollarUserLimitOverride = DataParser.GetSafeBool(dataReader, "OverrideLimitsPerUser", false);
                    adGroup.CompDollarGuestLimitOverride = DataParser.GetSafeBool(dataReader, "OverrideLimitsPerGuest", false);
                    adGroup.CompDollarNegativeLimitOverride = DataParser.GetSafeBool(dataReader, "OverrideMaxNegativeLimits", false);
                }
            }
            return adGroup;
        }

        private List<ADGroup> ReadAdGroups(IDataReader dataReader)
        {
            List<ADGroup> adGroups = new List<ADGroup>();
            if (dataReader != null)
            {
                while (dataReader.Read())
                {
                    ADGroup adGroup = new ADGroup();
                    adGroup.AdGroupCompLimitXrefID = DataParser.GetSafeLong(dataReader, "AdGroupCompLimitXrefID", 0);
                    adGroup.ID = DataParser.GetSafeLong(dataReader, "AdGroupID", 0);
                    adGroup.CompDollarLimit = DataParser.GetSafeDecimal(dataReader, "LimitsPerTransaction", 0);
                    adGroup.CompDollarUserLimit = DataParser.GetSafeDecimal(dataReader, "LimitsPerUser", 0);
                    adGroup.CompDollarGuestLimit = DataParser.GetSafeDecimal(dataReader, "LimitsPerGuest", 0);
                    adGroup.CompDollarNegativeLimit = DataParser.GetSafeDecimal(dataReader, "MaxNegativeLimits", 0);
                    adGroup.CompDollarLimitOverride = DataParser.GetSafeBool(dataReader, "OverrideLimitsPerTransaction", false);
                    adGroup.CompDollarUserLimitOverride = DataParser.GetSafeBool(dataReader, "OverrideLimitsPerUser", false);
                    adGroup.CompDollarGuestLimitOverride = DataParser.GetSafeBool(dataReader, "OverrideLimitsPerGuest", false);
                    adGroup.CompDollarNegativeLimitOverride = DataParser.GetSafeBool(dataReader, "OverrideMaxNegativeLimits", false);
                    adGroups.Add(adGroup);
                }
            }
            return adGroups;
        }

        private static List<UC_X_ADGroupAdjustmentTransactionLimit> UC_X_ADGroupAdjustmentTransactionLimit_Read(IDataReader dataReader)
        {
            List<UC_X_ADGroupAdjustmentTransactionLimit> list = new List<UC_X_ADGroupAdjustmentTransactionLimit>();
            if (dataReader != null)
            {
                while (dataReader.Read())
                {
                    UC_X_ADGroupAdjustmentTransactionLimit one = new UC_X_ADGroupAdjustmentTransactionLimit();
                    one.ID = DataParser.GetSafeLong(dataReader, "ID", 0);
                    one.ADGroupID = DataParser.GetSafeLong(dataReader, "AdgroupId", 0);
                    one.BucketTypeID = DataParser.GetSafeLong(dataReader, BUCKET_TYPE_ID, 0);
                    one.MaxAdjustment = DataParser.GetSafeDecimal(dataReader, "MaxAdjustment", 0);
                    one.Active = DataParser.GetSafeBool(dataReader, "Active", false);
                    list.Add(one);
                }
            }
            return list;
        }

        private static List<UC_X_ADGroupMaxTierAdjustment> UC_X_ADGroupMaxTierAdjustment_Read(IDataReader dataReader)
        {
            List<UC_X_ADGroupMaxTierAdjustment> list = new List<UC_X_ADGroupMaxTierAdjustment>();
            if (dataReader != null)
            {
                while (dataReader.Read())
                {
                    UC_X_ADGroupMaxTierAdjustment one = new UC_X_ADGroupMaxTierAdjustment();
                    one.ID = DataParser.GetSafeLong(dataReader, "ID", 0);
                    one.ADGroupID = DataParser.GetSafeLong(dataReader, "AdgroupId", 0);
                    one.MaxTierID = DataParser.GetSafeLong(dataReader, "MaxTierID", 0);
                    one.Active = DataParser.GetSafeBool(dataReader, "Active", false);
                    list.Add(one);
                }
            }
            return list;
        }

        private List<ADGroupID_TVP> GetADGroupTVP(List<long> adGroupIds)
        {
            List<ADGroupID_TVP> items = new List<ADGroupID_TVP>();
            adGroupIds.ForEach(x => items.Add(new ADGroupID_TVP() { ADGroupID = x }));
            return items;
        }

        private void ReadAdGroupsDataSet(List<ADGroup> adgroupDetails, DataSet dataSet)
        {
            if (dataSet.HasData())
            {
                for (int i = 0; i < dataSet.Tables[0].Rows.Count; i++)
                {
                    ADGroup adGroupItem = new ADGroup();
                    adGroupItem.AdGroupCompLimitXrefID = DBUtil.Parse<long>(dataSet.Tables[0].Rows[i]["AdGroupCompLimitXrefID"]);
                    adGroupItem.ID = DBUtil.Parse<long>(dataSet.Tables[0].Rows[i]["AdGroupID"]);
                    adGroupItem.CompDollarLimit = DBUtil.Parse<decimal>(dataSet.Tables[0].Rows[i]["LimitsPerTransaction"]);
                    adGroupItem.CompDollarUserLimit = DBUtil.Parse<decimal>(dataSet.Tables[0].Rows[i]["LimitsPerUser"]);
                    adGroupItem.CompDollarGuestLimit = DBUtil.Parse<decimal>(dataSet.Tables[0].Rows[i]["LimitsPerGuest"]);
                    adGroupItem.CompDollarNegativeLimit = DBUtil.Parse<decimal>(dataSet.Tables[0].Rows[i]["MaxNegativeLimits"]);
                    adGroupItem.CompDollarLimitOverride = DBUtil.Parse<bool>(dataSet.Tables[0].Rows[i]["OverrideLimitsPerTransaction"]);
                    adGroupItem.CompDollarUserLimitOverride = DBUtil.Parse<bool>(dataSet.Tables[0].Rows[i]["OverrideLimitsPerUser"]);
                    adGroupItem.CompDollarGuestLimitOverride = DBUtil.Parse<bool>(dataSet.Tables[0].Rows[i]["OverrideLimitsPerGuest"]);
                    adGroupItem.CompDollarNegativeLimitOverride = DBUtil.Parse<bool>(dataSet.Tables[0].Rows[i]["OverrideMaxNegativeLimits"]);
                    adgroupDetails.Add(adGroupItem);
                }
            }
        }
        #endregion
    }

}

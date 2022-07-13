using System;
using System.Data;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data.Common;
using ATI.Loyalty.WebApp.Utitlity;
using BUSINESS.Interfaces;
using ATI.Loyalty.Common.Shared;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System.Transactions;

namespace ATI.Loyalty.WebApp.Business
{
    public class AccessControlDAL : IAccessControlDAL
    {
        private const string USP_UC_AUD_PLAYERACCESSLOG = "dbo.usp_UC_AUD_PlayerAccessLog_Insert";
        private const string LOGDATETIME = "LogDateTime";
        private const string UNIVERSALPLAYERID = "UniversalPlayerID";
        private const string PROPERTYID = "PropertyID";
        private const string ACCOUNT_STATUS = "AccountStatus";
        private const string FAILED_ATTEMPT_FLAG = "FailedAttemptFlag";
        private const string USERACCESSLOG_INSERT = "userAccessLog_Insert";
        private const string ACCESSCONTROL_DAL = "AccessControlDAL";
        private const string USERNAME = "UserName";
        private const string COMMENTS = "Comments";

        /// <summary>
        /// Gets the active directory groups.
        /// </summary>
        /// <param name="GroupId">The group identifier.</param>
        /// <returns></returns>
        public DataSet getActiveDirectoryGroups(long GroupId)
        {
            DataSet dsADGroup = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create("MGMMlifeCnnString");
            DbCommand dbCommand = db.GetStoredProcCommand("MAS.ML_X_ADGroup_get");
            if (GroupId > 0)
            {
                db.AddInParameter(dbCommand, "ActiveDirectoryGroupId", DbType.Int64, GroupId);
            }
            try
            {
                dsADGroup = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("getActiveDirectoryGroups", ACCESSCONTROL_DAL, ex.Message);
            }
            return dsADGroup;
        }

        /// <summary>
        /// Gets the active directory groups.
        /// </summary>
        /// <returns></returns>
        public DataSet getActiveDirectoryGroups()
        {
            DataSet dsADGroup = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_U_ADGroup_Get");
            try
            {
                dsADGroup = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("getActiveDirectoryGroups", ACCESSCONTROL_DAL, ex.Message);
            }
            //DataRow dr = dsADGroup.Tables[0].NewRow();
            //dr["ADGroupID"] = "0";
            //dr["ADGroupName"] = "";
            //dsADGroup.Tables[0].Rows.InsertAt(dr, 0);
            //dsADGroup.Tables[0].AcceptChanges();

            return dsADGroup;
        }
        /// <summary>
        /// Gets the active directory groups by property identifier list.
        /// </summary>
        /// <param name="PropertyIdList">The property identifier list.</param>
        /// <returns></returns>
        public DataSet getActiveDirectoryGroupsByPropIdList(string PropertyIdList)
        {
            DataSet dsADGroup = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_U_ADGroup_GetByPropIDList");
            if (PropertyIdList != "")
            {
                db.AddInParameter(dbCommand, "PropertyList", DbType.String, PropertyIdList);
            }
            try
            {
                dsADGroup = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("getActiveDirectoryGroupsByPropIdList", ACCESSCONTROL_DAL, ex.Message);
            }
            return dsADGroup;
        }
        /// <summary>
        /// Gets the functions for user group.
        /// </summary>
        /// <param name="GroupId">The group identifier.</param>
        /// <param name="SelectedFlag">The selected flag.</param>
        /// <param name="blGlobalPrivilagr">if set to <c>true</c> [bl global privilagr].</param>
        /// <returns></returns>
        public DataSet getFunctionsForUserGroup(long GroupId, string SelectedFlag, bool blGlobalPrivilagr)
        {
            DataSet dsADGroup = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_X_Function_GetForPermission");
            db.AddInParameter(dbCommand, "ADGroupID", DbType.Int64, GroupId);
            db.AddInParameter(dbCommand, "SelectedFlag", DbType.String, SelectedFlag);
            db.AddInParameter(dbCommand, "Global", DbType.Boolean, blGlobalPrivilagr);
            try
            {
                dsADGroup = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("getFunctionsForUserGroup", ACCESSCONTROL_DAL, ex.Message);
            }
            return dsADGroup;
        }

        /// <summary>
        /// Gets the functions for u ser group all.
        /// </summary>
        /// <param name="GroupId">The group identifier.</param>
        /// <param name="blGlobalPrivilagr">if set to <c>true</c> [bl global privilagr].</param>
        /// <param name="functionCategoryId">The function category identifier.</param>
        /// <returns></returns>
        public DataSet getFunctionsForUSerGroupAll(long GroupId, bool blGlobalPrivilagr, long? functionCategoryId = null, bool? isExport = null)
        {
            DataSet dsADGroup = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_X_Function_GetAllPermission");
            long? _groupId = null;
            if (isExport == null || !isExport.Value)
                _groupId = GroupId;
            else
                db.AddInParameter(dbCommand, "IsExport", DbType.Boolean, isExport);

            db.AddInParameter(dbCommand, "ADGroupID", DbType.Int64, _groupId);
            db.AddInParameter(dbCommand, "Global", DbType.Boolean, blGlobalPrivilagr);
            db.AddInParameter(dbCommand, "FunctionCategoryID", DbType.Int64, functionCategoryId);
            try
            {
                dsADGroup = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("getFunctionsForUSerGroupAll", ACCESSCONTROL_DAL, ex.Message);
            }
            return dsADGroup;
        }

        /// <summary>
        /// Gets the restricted permission all.
        /// </summary>
        /// <param name="functionCategoryId">The function category identifier.</param>
        /// <returns></returns>
        public DataSet GetRestrictedPermissionAll(long? functionCategoryId = null)
        {
            DataSet dsADGroup = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_X_Function_GetRestrictedPermission");

            db.AddInParameter(dbCommand, "FunctionCategoryID", DbType.Int64, functionCategoryId);
            dsADGroup = db.ExecuteDataSet(dbCommand);
            return dsADGroup;
        }

        /// <summary>
        /// Creates the function group.
        /// </summary>
        /// <param name="GroupId">The group identifier.</param>
        /// <param name="FunctionList">The function list.</param>
        /// <param name="updatedBy">The updated by.</param>
        /// <returns></returns>
        public bool createFunctionGroup(DataTable dtFunctionGroup, string updatedBy)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            SqlDatabase database = new SqlDatabase(db.ConnectionString);
            int ret = 0;
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    using (DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_X_GroupFunctionXref_InsAndUpdate"))
                    {
                        database.AddInParameter(dbCommand, "GroupPermission", SqlDbType.Structured, dtFunctionGroup);
                        database.AddInParameter(dbCommand, "updatedBy", DbType.String, updatedBy);
                        ret = database.ExecuteNonQuery(dbCommand);
                        scope.Complete();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("createFunctionGroup", ACCESSCONTROL_DAL, ex.Message);
            }
            return (ret > 0);
        }

        /// <summary>
        /// Creates the restricted permission.
        /// </summary>
        /// <param name="FunctionList">The function list.</param>
        /// <param name="updatedBy">The updated by.</param>
        /// <returns></returns>
        public bool CreateRestrictedPermission(string FunctionList, string updatedBy)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_X_RestrictedFunction_InsAndUpdate");
            int ret = 0;

            db.AddInParameter(dbCommand, "FunctionList", DbType.String, FunctionList);
            db.AddInParameter(dbCommand, "updatedBy", DbType.String, updatedBy);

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

        /// <summary>
        /// Gets the function category list.
        /// </summary>
        /// <returns></returns>
        public DataSet GetFunctionCategoryList()
        {
            DataSet dsADGroup = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_FunctionCategory_GetAll");
            db.AddInParameter(dbCommand, "Active", DbType.Boolean, true);
            db.AddInParameter(dbCommand, "Status", DbType.String, "A");
            try
            {
                dsADGroup = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetFunctionCategoryList", ACCESSCONTROL_DAL, ex.Message);
            }
            return dsADGroup;
        }

        /// <summary>
        /// Creates the ad group site list.
        /// </summary>
        /// <param name="GroupId">The group identifier.</param>
        /// <param name="FunctionList">The function list.</param>
        /// <param name="updatedBy">The updated by.</param>
        /// <param name="DefualtSiteId">The defualt site identifier.</param>
        /// <returns></returns>
        public bool createADGroupSiteList(long GroupId, string FunctionList, string updatedBy, int DefualtSiteId)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_ADGroupSiteXref_ins");
            int ret = 0;

            db.AddInParameter(dbCommand, "ADGroupId", DbType.Int64, GroupId);
            db.AddInParameter(dbCommand, "SiteIds", DbType.String, FunctionList);
            db.AddInParameter(dbCommand, "CreatedBy", DbType.String, updatedBy);
            if (DefualtSiteId > 0)
            {
                db.AddInParameter(dbCommand, "DefaultSiteId", DbType.Int32, DefualtSiteId);
            }
            try
            {
                ret = db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("createADGroupSiteList", ACCESSCONTROL_DAL, ex.Message);
            }
            return (ret > 0);
        }

        #region GET SITES FOR AD GROUP
        /// <summary>
        /// Gets the sitesfor ad group.
        /// </summary>
        /// <param name="GroupId">The group identifier.</param>
        /// <param name="SelectedFlag">The selected flag.</param>
        /// <returns></returns>
        public DataSet getSitesforAdGroup(long GroupId, string SelectedFlag)//SelectedFlag="Y" for Selected Sites And "N" for Non Selected Sites
        {
            DataSet DsSites = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_X_PropForADGroup_get");
            db.AddInParameter(dbCommand, "ADGroupID", DbType.Int64, GroupId);
            db.AddInParameter(dbCommand, "SelectedFlag", DbType.String, SelectedFlag);
            try
            {
                DsSites = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("getSitesforAdGroup", ACCESSCONTROL_DAL, ex.Message);
            }
            return DsSites;
        }
        #endregion

        #region GET SITE IDS FOR AD GROUP AS STRING
        /// <summary>
        /// Gets the sitesfor ad group as CSV.
        /// </summary>
        /// <param name="GroupIds">The group ids.</param>
        /// <param name="GroupNames">The group names.</param>
        /// <returns></returns>
        public string getSitesforAdGroupAsCSV(String GroupIds, String GroupNames)
        {
            string returnString = "";
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_ADGroupPropXref_Get");
            if (string.IsNullOrEmpty(GroupNames) == false)
            {
                db.AddInParameter(dbCommand, "ADGroupNames", DbType.String, GroupNames);
            }
            if (string.IsNullOrEmpty(GroupIds) == false)
            {
                db.AddInParameter(dbCommand, "ADGroupIds", DbType.String, GroupIds);
            }

            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    returnString = ReaderToSiteCSV(dataReader);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("getSitesforAdGroupAsCSV", ACCESSCONTROL_DAL, ex.Message);
            }

            return returnString;
        }

        #endregion

        #region GET SITE IDS FOR AD GROUP AS DATASET
        /// <summary>
        /// Gets the sitesfor ad group as dataset.
        /// </summary>
        /// <param name="GroupIds">The group ids.</param>
        /// <param name="GroupNames">The group names.</param>
        /// <returns></returns>
        public DataSet getSitesforAdGroupAsDataset(String GroupIds, String GroupNames)
        {
            DataSet dsSites = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create("MGMMlifeCnnString");
            DbCommand dbCommand = db.GetStoredProcCommand("MAS.ML_X_ADGroupSiteXref_get");
            if (string.IsNullOrEmpty(GroupNames) == false)
            {
                db.AddInParameter(dbCommand, "ADGroupNames", DbType.String, GroupNames);
            }
            if (string.IsNullOrEmpty(GroupIds) == false)
            {
                db.AddInParameter(dbCommand, "ADGroupIds", DbType.String, GroupIds);
            }

            try
            {
                dsSites = db.ExecuteDataSet(dbCommand);
                DataRow dr = dsSites.Tables[0].NewRow();
                dr["SiteName"] = "All SITES";
                dr["SiteId"] = 0;
                dsSites.Tables[0].Rows.InsertAt(dr, 0);
                dsSites.Tables[0].AcceptChanges();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("getSitesforAdGroupAsDataset", ACCESSCONTROL_DAL, ex.Message);
            }

            return dsSites;
        }

        #endregion

        #region READER TO LIST

        /// <summary>
        /// Readers to site CSV.
        /// </summary>
        /// <param name="dataReader">The data reader.</param>
        /// <returns></returns>
        private string ReaderToSiteCSV(IDataReader dataReader)
        {

            string returnString = "";
            try
            {
                if (dataReader != null)
                {
                    while (dataReader.Read())
                    {

                        returnString = returnString + Convert.ToString(DataParser.GetSafeLong(dataReader, PROPERTYID, 0)) + ",";

                    }
                }
                if (returnString.Length > 0)
                {
                    returnString = returnString.Substring(0, returnString.Length - 1);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ReaderToSiteCSV", ACCESSCONTROL_DAL, ex.Message);
            }
            return returnString;
        }

        #endregion

        #region Player Access Log

        /// <summary>
        /// Inserts the player access log.
        /// </summary>
        /// <param name="LogDateTime">The log date time.</param>
        /// <param name="UniversalPlayerID">The universal player identifier.</param>
        /// <param name="PropertyID">The property identifier.</param>
        /// <param name="AccountStatus">The account status.</param>
        /// <param name="FailedAttemptFlag">if set to <c>true</c> [failed attempt flag].</param>
        /// <returns></returns>
        public bool insertPlayerAccessLog(DateTime LogDateTime, string UniversalPlayerID, string UserName, long PropertyID, string AccountStatus, bool FailedAttemptFlag, string Comments)
        {
            int ret = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand(USP_UC_AUD_PLAYERACCESSLOG);
            using (DbConnection con = db.CreateConnection())
            {
                con.Open();
                DbTransaction transacaction = con.BeginTransaction();
                db.AddInParameter(dbCommand, LOGDATETIME, DbType.DateTime, LogDateTime);
                db.AddInParameter(dbCommand, UNIVERSALPLAYERID, DbType.String, UniversalPlayerID);
                db.AddInParameter(dbCommand, USERNAME, DbType.String, UserName);
                db.AddInParameter(dbCommand, PROPERTYID, DbType.Int64, PropertyID);
                db.AddInParameter(dbCommand, ACCOUNT_STATUS, DbType.String, AccountStatus);
                db.AddInParameter(dbCommand, FAILED_ATTEMPT_FLAG, DbType.Boolean, FailedAttemptFlag);
                db.AddInParameter(dbCommand, COMMENTS, DbType.String, Comments);
                try
                {

                    ret = db.ExecuteNonQuery(dbCommand, transacaction);
                    transacaction.Commit();
                }
                catch (Exception ex)
                {
                    transacaction.Rollback();
                    ErrorLoggerDAL.ErrorLog(USERACCESSLOG_INSERT, ACCESSCONTROL_DAL, ex.Message);
                }
                transacaction = null;
            }
            return (ret > 0);
        }

        #endregion
    }
}
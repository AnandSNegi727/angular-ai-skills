using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using BUSINESS.Interfaces;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Common.Shared.Utilities;

namespace ATI.Loyalty.WebApp.Business
{
    public class AccessControlManager
    {
        #region Private variables
        /// <summary>
        /// The access control dal
        /// </summary>
        IAccessControlDAL _accessControlDAL = null;
        #endregion

        #region Constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="AccessControlManager"/> class.
        /// </summary>
        public AccessControlManager()
        {
            _accessControlDAL = new AccessControlDAL();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AccessControlManager"/> class.
        /// </summary>
        /// <param name="_dbop">The dbop.</param>
        public AccessControlManager(IAccessControlDAL _dbop)
        {
            _accessControlDAL = _dbop;
        }

        #endregion
        /// <summary>
        /// Gets the active directory groups.
        /// </summary>
        /// <param name="GroupId">The group identifier.</param>
        /// <returns></returns>
        public DataSet getActiveDirectoryGroups(long GroupId)
        {
            DataSet dsADGroup = new DataSet();
            dsADGroup = _accessControlDAL.getActiveDirectoryGroups(GroupId);
            return dsADGroup;
        }

        /// <summary>
        /// Gets the active directory groups.
        /// </summary>
        /// <returns></returns>
        public DataSet getActiveDirectoryGroups()
        {
            DataSet dsADGroup = new DataSet();
            dsADGroup = _accessControlDAL.getActiveDirectoryGroups();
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
            dsADGroup = _accessControlDAL.getActiveDirectoryGroupsByPropIdList(PropertyIdList);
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
            dsADGroup = _accessControlDAL.getFunctionsForUserGroup(GroupId, SelectedFlag, blGlobalPrivilagr);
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
            DataSet dsADGroup = _accessControlDAL.getFunctionsForUSerGroupAll(GroupId, blGlobalPrivilagr, functionCategoryId,isExport);
          
            DataSet ds= new DataSet();
            if (dsADGroup != null && dsADGroup.Tables.Count > 0 && dsADGroup.Tables[0].Rows.Count>0)
            {
                DataView dv = dsADGroup.Tables[0].DefaultView;
                dv.Sort = "FunctionCode";
               ds.Tables.Add( dv.ToTable());

            }
            return ds;
        }

        /// <summary>
        /// Creates the function group.
        /// </summary>
        /// <param name="GroupId">The group identifier.</param>
        /// <param name="FunctionList">The function list.</param>
        /// <param name="updatedBy">The updated by.</param>
        /// <returns></returns>
        public bool createFunctionGroup(DataTable dtFunctionGroup,string updatedBy)
        {
            return _accessControlDAL.createFunctionGroup(dtFunctionGroup, updatedBy);
        }

        /// <summary>
        /// Gets the function category list.
        /// </summary>
        /// <returns></returns>
        public DataSet GetFunctionCategoryList()
        {
            return _accessControlDAL.GetFunctionCategoryList();
        }

        /// <summary>
        /// Creates the ad group site list.
        /// </summary>
        /// <param name="GroupId">The group identifier.</param>
        /// <param name="FunctionList">The function list.</param>
        /// <param name="updatedBy">The updated by.</param>
        /// <param name="defaultsite">The defaultsite.</param>
        /// <returns></returns>
        public bool createADGroupSiteList(long GroupId, string FunctionList, string updatedBy, int defaultsite)
        {
            return _accessControlDAL.createADGroupSiteList(GroupId, FunctionList, updatedBy, defaultsite);
        }

        /// <summary>
        /// Gets the sitesfor ad group.
        /// </summary>
        /// <param name="GroupId">The group identifier.</param>
        /// <param name="SelectedFlag">The selected flag.</param>
        /// <returns></returns>
        public DataSet getSitesforAdGroup(long GroupId, string SelectedFlag)
        {
            DataSet dsSites = new DataSet();
            dsSites = _accessControlDAL.getSitesforAdGroup(GroupId, SelectedFlag);
            return dsSites;
        }

        #region GET SITE IDS FRO AD GROUP
        /// <summary>
        /// Gets the sitesfor ad group as CSV.
        /// </summary>
        /// <param name="GroupIds">The group ids.</param>
        /// <param name="GroupNames">The group names.</param>
        /// <returns></returns>
        public string getSitesforAdGroupAsCSV(String GroupIds, String GroupNames)
        {
            string returnString = _accessControlDAL.getSitesforAdGroupAsCSV(GroupIds, GroupNames);

            return returnString;
        }
        #endregion

        /// <summary>
        /// Inserts the player access log.
        /// </summary>
        /// <param name="LogDateTime">The log date time.</param>
        /// <param name="UniversalPlayerID">The universal player identifier.</param>
        /// <param name="PropertyID">The property identifier.</param>
        /// <param name="AccountStatus">The account status.</param>
        /// <param name="FailedAttemptFlag">if set to <c>true</c> [failed attempt flag].</param>
        /// <returns></returns>
        public bool insertPlayerAccessLog(DateTime LogDateTime, string UniversalPlayerID, string UserName, long PropertyID, string AccountStatus, bool FailedAttemptFlag,string Comments)
        {
            return _accessControlDAL.insertPlayerAccessLog(LogDateTime, UniversalPlayerID, UserName, PropertyID, AccountStatus, FailedAttemptFlag, Comments);
        }

        /// <summary>
        /// Gets the restricted permission.
        /// </summary>
        /// <param name="functionCategoryId">The function category identifier.</param>
        /// <returns></returns>
        public DataSet GetRestrictedPermission(long? functionCategoryId = null)
        {
            DataSet dsADGroup = new DataSet();
            dsADGroup = _accessControlDAL.GetRestrictedPermissionAll(functionCategoryId);
            return dsADGroup;
        }

        /// <summary>
        /// Creates the restricted permission.
        /// </summary>
        /// <param name="FunctionList">The function list.</param>
        /// <param name="updatedBy">The updated by.</param>
        /// <returns></returns>
        public bool CreateRestrictedPermission(string FunctionList, string updatedBy)
        {
            return _accessControlDAL.CreateRestrictedPermission(FunctionList, updatedBy);
        }
        /// <summary>
        /// GetActiveDirectoryGroupInfos 
        /// </summary>
        /// <returns></returns>
        public List<ActiveDirectoryGroupInfo> GetActiveDirectoryGroupInfos()
        {
            List<ActiveDirectoryGroupInfo> adGroupList = new List<ActiveDirectoryGroupInfo>();
            DataSet dsADUserGroups = this.getActiveDirectoryGroups();
            if (dsADUserGroups.HasData(0))
            {
                foreach (DataRow row in dsADUserGroups.Tables[0].Rows)
                {
                    ActiveDirectoryGroupInfo groupInfo = new ActiveDirectoryGroupInfo();
                    groupInfo.GroupId = Convert.ToInt64(row.ItemArray.GetValue(0).ToString());
                    groupInfo.GroupName = row.ItemArray.GetValue(1).ToString();
                    adGroupList.Add(groupInfo);
                }
            }

            return adGroupList;
        }

        public List<long> GetAdGroupList(List<ActiveDirectoryGroupInfo> adGroupList, List<string> lstADGroups, bool hasSessionGlobalPrivilege = false)
        {
            List<long> groupList = new List<long>();
            try
            {
                if (hasSessionGlobalPrivilege)
                {
                    adGroupList.Clear();
                }

                if (adGroupList.IsNullOrEmpty())
                {
                    DataSet dsADUserGroups = this.getActiveDirectoryGroups();
                    if (dsADUserGroups.HasData(0))
                    {
                        foreach (DataRow row in dsADUserGroups.Tables[0].Rows)
                        {
                            adGroupList.Add(new ActiveDirectoryGroupInfo
                            {
                                GroupId = Convert.ToInt64(row.ItemArray.GetValue(0).ToString()),
                                GroupName = row.ItemArray.GetValue(1).ToString()
                            });
                        }
                    }
                }

                if (!adGroupList.IsNullOrEmpty())
                {
                    if (!lstADGroups.IsNullOrEmpty())
                    {
                        foreach (var groupName in lstADGroups)
                        {
                            var adGroup = adGroupList.FirstOrDefault(x => groupName.Equals(x.GroupName, StringComparison.InvariantCultureIgnoreCase));
                            if (adGroup != null)
                            {
                                groupList.Add(adGroup.GroupId);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }

            return groupList;
        }
    }
}

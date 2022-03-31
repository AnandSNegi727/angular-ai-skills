using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace BUSINESS.Interfaces
{
    public interface IAccessControlDAL
    {
        /// <summary>
        /// Gets the active directory groups.
        /// </summary>
        /// <param name="GroupId">The group identifier.</param>
        /// <returns></returns>
        DataSet getActiveDirectoryGroups(long GroupId);
        /// <summary>
        /// Gets the active directory groups.
        /// </summary>
        /// <returns></returns>
        DataSet getActiveDirectoryGroups();
        /// <summary>
        /// Gets the active directory groups by property identifier list.
        /// </summary>
        /// <param name="PropertyIdList">The property identifier list.</param>
        /// <returns></returns>
        DataSet getActiveDirectoryGroupsByPropIdList(string PropertyIdList);
        /// <summary>
        /// Gets the functions for user group.
        /// </summary>
        /// <param name="GroupId">The group identifier.</param>
        /// <param name="SelectedFlag">The selected flag.</param>
        /// <param name="blGlobalPrivilagr">if set to <c>true</c> [bl global privilagr].</param>
        /// <returns></returns>
        DataSet getFunctionsForUserGroup(long GroupId, string SelectedFlag, bool blGlobalPrivilagr);
        /// <summary>
        /// Creates the function group.
        /// </summary>
        /// <param name="GroupId">The group identifier.</param>
        /// <param name="FunctionList">The function list.</param>
        /// <param name="updatedBy">The updated by.</param>
        /// <returns></returns>
        bool createFunctionGroup(long GroupId, string FunctionList, string updatedBy);
        /// <summary>
        /// Creates the ad group site list.
        /// </summary>
        /// <param name="GroupId">The group identifier.</param>
        /// <param name="FunctionList">The function list.</param>
        /// <param name="updatedBy">The updated by.</param>
        /// <param name="DefualtSiteId">The defualt site identifier.</param>
        /// <returns></returns>
        bool createADGroupSiteList(long GroupId, string FunctionList, string updatedBy, int DefualtSiteId);
        /// <summary>
        /// Gets the sitesfor ad group.
        /// </summary>
        /// <param name="GroupId">The group identifier.</param>
        /// <param name="SelectedFlag">The selected flag.</param>
        /// <returns></returns>
        DataSet getSitesforAdGroup(long GroupId, string SelectedFlag);
        /// <summary>
        /// Gets the sitesfor ad group as CSV.
        /// </summary>
        /// <param name="GroupIds">The group ids.</param>
        /// <param name="GroupNames">The group names.</param>
        /// <returns></returns>
        string getSitesforAdGroupAsCSV(String GroupIds, String GroupNames);
        /// <summary>
        /// Gets the sitesfor ad group as dataset.
        /// </summary>
        /// <param name="GroupIds">The group ids.</param>
        /// <param name="GroupNames">The group names.</param>
        /// <returns></returns>
        DataSet getSitesforAdGroupAsDataset(String GroupIds, String GroupNames);

        /// <summary>
        /// Gets the functions for u ser group all.
        /// </summary>
        /// <param name="GroupId">The group identifier.</param>
        /// <param name="blGlobalPrivilagr">if set to <c>true</c> [bl global privilagr].</param>
        /// <param name="functionCategoryId">The function category identifier.</param>
        /// <returns></returns>
        DataSet getFunctionsForUSerGroupAll(long GroupId, bool blGlobalPrivilagr, long? functionCategoryId = null);

        /// <summary>
        /// Gets the function category list.
        /// </summary>
        /// <returns></returns>
        DataSet GetFunctionCategoryList();

        /// <summary>
        /// Inserts the player access log.
        /// </summary>
        /// <param name="LogDateTime">The log date time.</param>
        /// <param name="UniversalPlayerID">The universal player identifier.</param>
        /// <param name="PropertyID">The property identifier.</param>
        /// <param name="AccountStatus">The account status.</param>
        /// <param name="FailedAttemptFlag">if set to <c>true</c> [failed attempt flag].</param>
        /// <returns></returns>
        bool insertPlayerAccessLog(DateTime LogDateTime, string UniversalPlayerID, string UserName, long PropertyID, string AccountStatus, bool FailedAttemptFlag,string Comments);

        /// <summary>
        /// Gets the restricted permission all.
        /// </summary>
        /// <param name="functionCategoryId">The function category identifier.</param>
        /// <returns></returns>
        DataSet GetRestrictedPermissionAll(long? functionCategoryId = null);
        /// <summary>
        /// Creates the restricted permission.
        /// </summary>
        /// <param name="FunctionList">The function list.</param>
        /// <param name="updatedBy">The updated by.</param>
        /// <returns></returns>
        bool CreateRestrictedPermission(string FunctionList, string updatedBy);
    }
}

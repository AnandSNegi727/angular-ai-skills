using System.Data;
using ATI.Loyalty.WebApp.Entity;

namespace BUSINESS.Interfaces
{
    /// <summary>
    /// 
    /// </summary>
    public interface IGroupPermissionDAL
    {
        /// <summary>
        /// Gets the group permission.
        /// </summary>
        /// <param name="groupList">The group list.</param>
        /// <returns></returns>
        GroupPermissionInfo GetGroupPermission(string groupList);

        /// <summary>
        /// Gets the function permissionswith password comments.
        /// </summary>
        /// <param name="adgroups">The adgroups.</param>
        /// <returns></returns>
        DataSet GetFunctionPermissionswithPwdComments(string adgroups);

        /// <summary>
        /// Gets the group permission restricted.
        /// </summary>
        /// <param name="groupList">The group list.</param>
        /// <returns></returns>
        GroupPermissionInfo GetGroupPermissionRestricted(string groupList);
    }
}

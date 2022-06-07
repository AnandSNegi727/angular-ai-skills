using System.Data;
using BUSINESS.Interfaces;
using ATI.Loyalty.WebApp.Entity;

namespace ATI.Loyalty.WebApp.BUSINESS
{
    /// <summary>
    /// 
    /// </summary>
    public class GroupPermissionManager
    {
        #region Private Members
        /// <summary>
        /// The group permission dal
        /// </summary>
        private readonly IGroupPermissionDAL _groupPermissionDAL = null;
        #endregion

        #region constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="GroupPermissionManager" /> class.
        /// </summary>
        public GroupPermissionManager()
        {
            _groupPermissionDAL = new GroupPermissionDAL();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GroupPermissionManager" /> class.
        /// </summary>
        /// <param name="_dbop">The dbop.</param>
        public GroupPermissionManager(IGroupPermissionDAL _dbop)
        {
            _groupPermissionDAL = _dbop;
        }
        #endregion

        #region GET GROUP PERMISSION

        /// <summary>
        /// Gets the group permission.
        /// </summary>
        /// <param name="groupList">The group list.</param>
        /// <returns></returns>
        public GroupPermissionInfo GetGroupPermission(string groupList)
        {
            return _groupPermissionDAL.GetGroupPermission(groupList);
        }

        /// <summary>
        /// Gets the filtered group permissions.
        /// </summary>
        /// <param name="groupList">The group list.</param>
        /// <param name="isRestrictTransaction">if set to <c>true</c> [is restrict transaction].</param>
        /// <returns></returns>
        public GroupPermissionInfo GetFilteredGroupPermissions(string groupList, bool isRestrictTransaction)
        {
            if (isRestrictTransaction)
            {
                return this.GetGroupPermissionRestricted(groupList);
            }
            else
            {
                return  this.GetGroupPermission(groupList);
            }
        }

        /// <summary>
        /// Gets the group permission restricted.
        /// </summary>
        /// <param name="groupList">The group list.</param>
        /// <returns></returns>
        public GroupPermissionInfo GetGroupPermissionRestricted(string groupList)
        {
            return _groupPermissionDAL.GetGroupPermissionRestricted(groupList);
        }

        #endregion

        /// <summary>
        /// Gets the function permissionswith password comments.
        /// </summary>
        /// <param name="groupList">The group list.</param>
        /// <returns></returns>
        public DataSet GetFunctionPermissionswithPwdComments(string groupList)
        {
            return _groupPermissionDAL.GetFunctionPermissionswithPwdComments(groupList);
        }
    }
}

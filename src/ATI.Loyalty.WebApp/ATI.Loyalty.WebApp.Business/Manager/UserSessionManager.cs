using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ATI.Loyalty.WebApp.Entity;
using System.Data;
using BUSINESS.Interfaces;

namespace ATI.Loyalty.WebApp.Business
{
    /// <summary>
    /// 
    /// </summary>
    public class UserSessionManager
    {
        #region Private variables 
        /// <summary>
        /// The user session dal
        /// </summary>
        private readonly IUserSessionDAL _userSessionDAL = null;
        #endregion

        #region constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="UserSessionManager" /> class.
        /// </summary>
        public UserSessionManager()
        {
            _userSessionDAL = new UserSessionDAL();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UserSessionManager" /> class.
        /// </summary>
        /// <param name="_dbops">The dbops.</param>
        public UserSessionManager(IUserSessionDAL _dbops)
        {
            _userSessionDAL = _dbops;
        }
        #endregion
        /// <summary>
        /// Logs the user session.
        /// </summary>
        /// <param name="objUserSessionInfo">The object user session information.</param>
        /// <returns></returns>
        public long LogUserSession(UserSessionInfo objUserSessionInfo)
        {
            return _userSessionDAL.LogUserSession(objUserSessionInfo);
        }

        /// <summary>
        /// Logs the out user session.
        /// </summary>
        /// <param name="objUserSessionInfo">The object user session information.</param>
        /// <returns></returns>
        public bool LogOutUserSession(UserSessionInfo objUserSessionInfo)
        {
            return _userSessionDAL.LogOutUserSession(objUserSessionInfo);
        }
        /// <summary>
        /// Determines whether [is session alive] [the specified session identifier].
        /// </summary>
        /// <param name="SessionId">The session identifier.</param>
        /// <param name="IPAddress">The ip address.</param>
        /// <param name="UserGroups">The user groups.</param>
        /// <returns>
        ///   <c>true</c> if [is session alive] [the specified session identifier]; otherwise, <c>false</c>.
        /// </returns>
        public bool isSessionAlive(string SessionId, string IPAddress, string UserGroups)
        {
            return _userSessionDAL.isSessionAlive(SessionId, IPAddress, UserGroups);
        }
        /// <summary>
        /// Ads the group validate global.
        /// </summary>
        /// <param name="groupList">The group list.</param>
        /// <returns></returns>
        public bool ADGroupValidateGlobal(string groupList)
        {
            return _userSessionDAL.ADGroupValidateGlobal(groupList);
        }
        /// <summary>
        /// Ads the group user property access.
        /// </summary>
        /// <param name="groupList">The group list.</param>
        /// <returns></returns>
        public DataSet ADGroupUserPropertyAccess(string groupList)
        {
            return _userSessionDAL.ADGroupUserPropertyAccess(groupList);
        }
    }
}

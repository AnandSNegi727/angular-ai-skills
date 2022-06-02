using ATI.Loyalty.WebApp.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace BUSINESS.Interfaces
{
    /// <summary>
    /// 
    /// </summary>
    public interface IUserSessionDAL
    {
        /// <summary>
        /// Logs the user session.
        /// </summary>
        /// <param name="objUserSessionInfo">The object user session information.</param>
        /// <returns></returns>
        long LogUserSession(UserSessionInfo objUserSessionInfo);
        /// <summary>
        /// Logs the out user session.
        /// </summary>
        /// <param name="objUserSessionInfo">The object user session information.</param>
        /// <returns></returns>
        bool LogOutUserSession(UserSessionInfo objUserSessionInfo);
        /// <summary>
        /// Determines whether [is session alive] [the specified session identifier].
        /// </summary>
        /// <param name="SessionId">The session identifier.</param>
        /// <param name="IPAddress">The ip address.</param>
        /// <param name="UserGroups">The user groups.</param>
        /// <returns>
        ///   <c>true</c> if [is session alive] [the specified session identifier]; otherwise, <c>false</c>.
        /// </returns>
        bool isSessionAlive(string SessionId, string IPAddress, string UserGroups);
        /// <summary>
        /// Ads the group validate global.
        /// </summary>
        /// <param name="groupList">The group list.</param>
        /// <returns></returns>
        bool ADGroupValidateGlobal(string groupList);
        /// <summary>
        /// Ads the group user property access.
        /// </summary>
        /// <param name="groupList">The group list.</param>
        /// <returns></returns>
        DataSet ADGroupUserPropertyAccess(string groupList);
    }
}

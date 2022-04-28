using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.Common;
using HA.HALo.WebApp.Entity;
using Microsoft.Practices.EnterpriseLibrary.Data;
using BUSINESS.Interfaces;

namespace HA.HALo.WebApp.Business
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="BUSINESS.Interfaces.IUserSessionDAL" />
    public class UserSessionDAL: IUserSessionDAL
    {
        /// <summary>
        /// Logs the user session.
        /// </summary>
        /// <param name="objUserSessionInfo">The object user session information.</param>
        /// <returns></returns>
        public long LogUserSession(UserSessionInfo objUserSessionInfo)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            int ret = 0;
            long SessionID = 0;
            dbCommand = db.GetStoredProcCommand("USP_UC_L_SessionLog_InsertByID");
            try
            {
   
                //db.AddInParameter(dbCommand, "UpdatedBy", DbType.String, objUserSessionInfo.UpdatedBy);
                db.AddInParameter(dbCommand, "UserName", DbType.String, objUserSessionInfo.Userid);
                db.AddInParameter(dbCommand, "LoginDateTime", DbType.DateTime, objUserSessionInfo.LoginDateTime);
                //db.AddInParameter(dbCommand, "LastActivitydatetime", DbType.DateTime, objUserSessionInfo.LastActivitydatetime);
                db.AddInParameter(dbCommand, "LogoutDateTime", DbType.DateTime, objUserSessionInfo.LastActivitydatetime);
                //db.AddInParameter(dbCommand, "ActiveFlag", DbType.Boolean, 1);
                db.AddInParameter(dbCommand, "Active", DbType.Boolean, 1);
                
                if (String.IsNullOrEmpty(objUserSessionInfo.IPAddress) == false)
                {
                    db.AddInParameter(dbCommand, "IPAddress", DbType.String, objUserSessionInfo.IPAddress);
                }
                //if (String.IsNullOrEmpty(objUserSessionInfo.UserGroups) == false)
                //{
                //    db.AddInParameter(dbCommand, "UserGroups", DbType.String, objUserSessionInfo.UserGroups);
                //}
                db.AddOutParameter(dbCommand, "UserSessionId", DbType.Int64, 0);
                dbCommand.CommandTimeout = 0;
                ret = db.ExecuteNonQuery(dbCommand);

                long.TryParse(db.GetParameterValue(dbCommand, "UserSessionId").ToString(), out SessionID);

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return (SessionID);
        }

        /// <summary>
        /// Logs the out user session.
        /// </summary>
        /// <param name="objUserSessionInfo">The object user session information.</param>
        /// <returns></returns>
        public bool LogOutUserSession(UserSessionInfo objUserSessionInfo)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            int ret = 0;
            dbCommand = db.GetStoredProcCommand("USP_UC_L_SessionLog_Update");
            try
            {
                db.AddInParameter(dbCommand, "UserSessionId", DbType.String, objUserSessionInfo.Userid);

                ret = db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return (ret > 0);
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
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            int ret = 0;
            dbCommand = db.GetStoredProcCommand("LOG.ML_U_checkSessionAlive");
            try
            {
                db.AddInParameter(dbCommand, "SessionId", DbType.String, SessionId);
                if (string.IsNullOrEmpty(IPAddress) == false)
                {
                    db.AddInParameter(dbCommand, "IPAddress", DbType.String, IPAddress);
                }
                if (string.IsNullOrEmpty(UserGroups) == false)
                {
                    db.AddInParameter(dbCommand, "UserGroups", DbType.String, UserGroups);
                }
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {

                    if (dataReader != null)
                    {
                        while (dataReader.Read())
                        {
                            ret = ret + 1;
                        }
                    }
                }
            }

            catch (Exception)
            {
                //ErrorLogger.WriteLog(ex);
            }
            return (ret > 0);
        }

        // PUMA 12 changes Sep 18

        /// <summary>
        /// Ads the group validate global.
        /// </summary>
        /// <param name="groupList">The group list.</param>
        /// <returns></returns>
        public bool ADGroupValidateGlobal(string groupList)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            bool flag = false;
            dbCommand = db.GetStoredProcCommand("USP_UC_X_ADGROUP_ValidateGlobal");
            db.AddInParameter(dbCommand, "@UserGroupList", DbType.String, groupList);
            db.AddOutParameter(dbCommand, "@FLAG", DbType.Boolean, 0);

            try
            {
                db.ExecuteNonQuery(dbCommand);
                flag = Convert.ToBoolean(db.GetParameterValue(dbCommand,"FLAG"));
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return flag;
        }
        /// <summary>
        /// Ads the group user property access.
        /// </summary>
        /// <param name="groupList">The group list.</param>
        /// <returns></returns>
        public DataSet ADGroupUserPropertyAccess(string groupList)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            DataSet DSProperty = new DataSet();
            dbCommand = db.GetStoredProcCommand("USP_UC_X_ADGROUP_USERPROPACCESS");
            db.AddInParameter(dbCommand, "@UserGroupList", DbType.String, groupList);
         
            try
            {
                DSProperty = db.ExecuteDataSet(dbCommand); 
                
                
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return DSProperty;
        }
        // PUMA 12 changes Sep 18

    }
}

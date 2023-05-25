using System;
using System.Configuration;
using System.Collections.Generic;
using ATI.Loyalty.Common.Authentication.Factory;
using System.Data;
using BulkCardPrint.Common;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data.Common;
using BulkCardPrint.Entities;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Data.Interface;
using ATI.Loyalty.Common.Data;
using System.Reflection;

namespace BulkCardPrint.DAL
{
    public class AuthenticationDAL
    {
        /// <summary>
        /// The propertyid parameter
        /// </summary>
        private const string PROPERTYID_PARAM = "@PropertyID";
        /// <summary>
        /// The userid
        /// </summary>
        private const string USERID = "@userId";
        /// <summary>
        /// The overridelog loginresult
        /// </summary>
        private const string OVERRIDELOG_LOGINRESULT = "AuthenticationDAL.USP_UC_L_OverrideLog_LoginResult";
        /// <summary>
        /// The applicationname parameter
        /// </summary>
        private const string APPLICATIONNAME_PARAM = "@applicationName";
        /// <summary>
        /// The result parameter
        /// </summary>
        private const string RESULT_PARAM = "@result";
        /// <summary>
        /// The ipaddress parameter
        /// </summary>
        private const string IPADDRESS_PARAM = "@ipAddress";
        /// <summary>
        /// The overridelog insert proc
        /// </summary>
        private const string OVERRIDELOG_INSERT_PROC = "dbo.USP_UC_L_OverrideLog_LoginResult";
        /// <summary>
        /// The adgroup userproperty access
        /// </summary>
        private const string ADGROUP_USERPROPERTY_ACCESS = "ADGroupUserPropertyAccess";

        /// <summary>
        /// The connectionstring
        /// </summary>
        private const string CONNECTIONSTRING = "LoyaltyDB";

        /// <summary>
        /// The batchcard print permission
        /// </summary>
        private const string BATCHCARD_PRINT_PERMISSION = "BATCHCARDPRINTING";

        private const string ISLOGOUT_PARAM = "@IsLogoff";

        private IUserLoginDAL _userLoginDAL = null;

        public AuthenticationDAL()
        {
            _userLoginDAL = new UserLoginDAL(GlobalConstants.HaloCoreDB);
        }
        /// <summary>
        /// Authorizes the user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="password">The password.</param>
        /// <param name="domain">The domain.</param>
        /// <param name="groupList">The group list.</param>
        /// <param name="permissions">The permissions.</param>
        /// <returns></returns>
        public static AuthorizationUser AuthorizeUser(string userId, string password, string domain, out string groupList, out List<string> permissions)
        {
            bool authorized = false;
            string adsgroup = string.Empty;
            AuthorizationUser auth = new AuthorizationUser();
            permissions = null;

            try
            {
                string connString = ConfigurationManager.ConnectionStrings[CONNECTIONSTRING].ConnectionString;

                ADSHelperFactory adsHelperFactory = new ADSHelperFactory(connString);
                PermissionListFactory permissionsFactory = new PermissionListFactory(connString);

                var adsHelper = adsHelperFactory.Create(domain);

                var groups = adsHelper.GetADUserGroup(userId, password);

                if (groups.Count > 0)
                {
                    for (int i = 0; i < groups.Count; i++)
                    {
                        adsgroup += groups[i].GroupName;
                        adsgroup += ",";
                    }

                    permissions = permissionsFactory.GetPermissions(groups);

                    if (permissions != null)
                    {
                        authorized = permissions.Contains(BATCHCARD_PRINT_PERMISSION);
                        if (authorized == false)
                        {
                            auth.Message = Constants.InvalidPermission;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                auth.Message = ex.Message;
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, "BulkCardPrint.AuthenticationDAL", ex.Message);
                authorized = false;
            }

            groupList = adsgroup;

            auth.IsValid = authorized;
            return auth;
        }

        public  UserLoginDataStore GetUserLoginDetail(string domain, string userName)
        {
            UserLoginDataStore userLogin = new UserLoginDataStore();
            try
            {
                userLogin = _userLoginDAL.GetLoginDetails(domain, userName);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, "BulkCardPrint.AuthenticationDAL", ex.Message);
            }

            return userLogin;
        }

        /// <summary>
        /// Ads the group user property access.
        /// </summary>
        /// <param name="groupList">The group list.</param>
        /// <returns></returns>
        public static DataSet ADGroupUserPropertyAccess(string groupList)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(Constants.LoyaltyDb);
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
                ErrorLoggerDAL.ErrorLog(ADGROUP_USERPROPERTY_ACCESS, "BulkCardPrint.AuthenticationDAL", ex.Message);
            }

            return DSProperty;
        }
        /// <summary>
        /// Usps the uc l override log login result.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="applicationName">Name of the application.</param>
        /// <param name="result">The result.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="ipAddress">The ip address.</param>
        /// <param name="isLogoff">if set to <c>true</c> [is logoff].</param>
        public static void USP_UC_L_OverrideLog_LoginResult(string userId, string applicationName, string result, long propertyId, string ipAddress, bool isLogoff = false)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(Constants.LoyaltyDb);
            DbCommand dbCommand = db.GetStoredProcCommand(OVERRIDELOG_INSERT_PROC);
            try
            {
                db.AddInParameter(dbCommand, USERID, DbType.String, userId);
                db.AddInParameter(dbCommand, APPLICATIONNAME_PARAM, DbType.String, applicationName);
                db.AddInParameter(dbCommand, RESULT_PARAM, DbType.String, result);
                db.AddInParameter(dbCommand, PROPERTYID_PARAM, DbType.Int64, propertyId);
                db.AddInParameter(dbCommand, IPADDRESS_PARAM, DbType.String, ipAddress);
                db.AddInParameter(dbCommand, ISLOGOUT_PARAM, DbType.Boolean, isLogoff);

                db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(OVERRIDELOG_INSERT_PROC, OVERRIDELOG_LOGINRESULT, ex.Message);
            }
        }

    }
}

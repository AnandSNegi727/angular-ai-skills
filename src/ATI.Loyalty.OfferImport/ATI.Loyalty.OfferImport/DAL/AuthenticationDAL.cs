using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Net;
using ATI.Loyalty.Common.Authentication.Factory;
using ATI.Loyalty.Common.Business.System.Common;
using ATI.Loyalty.Common.Data;
using ATI.Loyalty.Common.Data.Interface;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Helpers;
using Microsoft.Practices.EnterpriseLibrary.Data;
using ATI.Loyalty.OfferImport.Common;
using ATI.Loyalty.Common.Business.System.Configuration;

namespace ATI.Loyalty.OfferImport.DAL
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
        /// The filter
        /// </summary>
        private const string FILTER = "DefaultFlag = 1";
        /// <summary>
        /// The bulkcardprint
        /// </summary>
        private const string OFFERIMPORT = "Offer Import";
        /// <summary>
        /// The failed
        /// </summary>
        private const string FAILED = "Failed";
        /// <summary>
        /// The signin button click
        /// </summary>
        private const string SIGNIN_BUTTON_CLICK = "SignInButton_Click";
        /// <summary>
        /// The utclloginpanel
        /// </summary>
        private const string OFFERUPLOADUTILITY = "ATI.Loyalty.OfferImport.uctlLoginPanel";

        /// <summary>
        /// The islogoff parameter
        /// </summary>
        private const string ISLOGOFF_PARAM = "@IsLogoff";
        /// <summary>
        /// Authorizes the user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="password">The password.</param>
        /// <param name="domain">The domain.</param>
        /// <param name="groupList">The group list.</param>
        /// <returns></returns>
        public static bool AuthorizeUser(string userId, string password, string domain, out string groupList)
        {
            bool authorized = false;
            string adsgroup = string.Empty;

            try
            {
                string connString = ConfigurationManager.ConnectionStrings[Constants.LoyaltyCoreDB].ConnectionString;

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


                    string HostName = Dns.GetHostName();
                    string IpAddress = Dns.GetHostEntry(HostName).AddressList[0].ToString();
                    try
                    {
                        App.AdGroupList = adsgroup;
                        DataSet dsProperty = AuthenticationDAL.ADGroupUserPropertyAccess(adsgroup);

                        DataView dv = dsProperty.Tables[0].DefaultView;
                        dv.RowFilter = FILTER;
                        long userDirectoryDefaultPropertyId = Convert.ToInt64(dv.Table.Rows.Count > 0 ? dv[0][0] : dsProperty.Tables[0].Rows[0][0]);
                        bool isRestrictTransaction;
                        IConfigurationBLL configBll = new ConfigurationBLL();
                        NetworkSubnetBLL networkSubnetObj = new NetworkSubnetBLL(configBll);
                        string ipAddress = NetworkSubnetHelper.GetVisitorIpAddress();
                        long finalPropertyId = networkSubnetObj.ValidateDefaultProperty(userDirectoryDefaultPropertyId, out isRestrictTransaction, ipAddress);
                        App.UserDefaultPropId = finalPropertyId;
                        App.IsRestrictTransaction = isRestrictTransaction;
                    }
                    catch (Exception ex)
                    {
                        AuthenticationDAL.USP_UC_L_OverrideLog_LoginResult(userId, OFFERIMPORT, FAILED, App.UserDefaultPropId, IpAddress);
                        ErrorLoggerDal.ErrorLog(SIGNIN_BUTTON_CLICK, OFFERUPLOADUTILITY, ex.Message);
                    }

                    var permissions = permissionsFactory.GetPermissions(groups, App.IsRestrictTransaction);

                    if (permissions != null)
                    {
                        authorized = permissions.Contains("OFFERUPLOAD");
                        App.IsDAPOVERRIDEGranted = permissions.Contains(GlobalConstants.DAP_OVERRIDE);
                        App.IsPrivateOfferGranted = permissions.Contains(GlobalConstants.PRIVATEOFFERUPLOAD);
                        App.IsAssignBulkPrivateOfferGranted = permissions.Contains(GlobalConstants.ASSIGNBULKPRIVATEOFFER);
                    }
                }
            }
            catch(Exception ex)
            {
                ErrorLoggerDal.ErrorLog("AuthorizeUser", "ATI.Loyalty.OfferImport.AuthenticationDAL", ex.Message);
                authorized = false;
            }

            groupList = adsgroup;

            return authorized;
        }

        /// <summary>
        /// Ads the group user property access.
        /// </summary>
        /// <param name="groupList">The group list.</param>
        /// <returns></returns>
        public static DataSet ADGroupUserPropertyAccess(string groupList)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(Constants.LoyaltyCoreDB);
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
                ErrorLoggerDal.ErrorLog("ADGroupUserPropertyAccess", "ATI.Loyalty.OfferImport.AuthenticationDAL", ex.Message);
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
        public static void USP_UC_L_OverrideLog_LoginResult(string userId, string applicationName, string result, long propertyId, string ipAddress, bool isLogoff = false)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(Constants.LoyaltyCoreDB);
            DbCommand dbCommand = db.GetStoredProcCommand(OVERRIDELOG_INSERT_PROC);
            try
            {
                db.AddInParameter(dbCommand, USERID, DbType.String, userId);
                db.AddInParameter(dbCommand, APPLICATIONNAME_PARAM, DbType.String, applicationName);
                db.AddInParameter(dbCommand, RESULT_PARAM, DbType.String, result);
                db.AddInParameter(dbCommand, PROPERTYID_PARAM, DbType.Int64, propertyId);
                db.AddInParameter(dbCommand, IPADDRESS_PARAM, DbType.String, ipAddress);
                db.AddInParameter(dbCommand, ISLOGOFF_PARAM, DbType.Boolean, isLogoff);
                db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog(OVERRIDELOG_INSERT_PROC, OVERRIDELOG_LOGINRESULT, ex.Message);
            }
        }

        /// <summary>
        /// Add or Update User Login to the application
        /// </summary>
        /// <param name="domain"></param>
        /// <param name="userName"></param>

        public static void AddUpdateUserLogin(string domain, string userName)
        {
            try
            {
                IUserLoginDAL userLoginDAL = new UserLoginDAL(Constants.LoyaltyCoreDB);
                List<UserLoginDataStore> userLogins = new List<UserLoginDataStore>();
                UserLoginDataStore userLogin = new UserLoginDataStore();
                userLogin.Domain = domain;
                userLogin.UserName = userName;
                userLogins.Add(userLogin);
                userLoginDAL.AddUpdateUserLogin(userLogins);
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("error", "AddUpdateUserLogin", ex.Message);
            }
        }
    }
}
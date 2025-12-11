using System;
using System.Collections.Generic;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Common.Authentication.Business;
using ATI.Loyalty.Common.Authentication.Factory;
using ATI.Loyalty.Common.Authentication.Interfaces;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Doorman.Common.Entity;
using ATI.Loyalty.Doorman.Common.Interfaces;
using ATI.Loyalty.Doorman.Data;
using ATI.Loyalty.Doorman.Data.DAL;
using ContainerUnity = ATI.Loyalty.Common.Container.Unity;
using ILogger = Serilog.ILogger;
using UC_X_Property = ATI.Loyalty.Doorman.Common.Entity.UC_X_Property;

namespace ATI.Loyalty.Doorman.Business.LoginManager
{
    public abstract class LoginManager
    {
        /// <summary>
        /// The logger
        /// </summary>
        protected ILogger _logger = null;
        /// <summary>
        /// The configuration
        /// </summary>
        protected IConfig _config = null;
        /// <summary>
        /// The database
        /// </summary>
        protected IDoormanDAL db = null;
        /// <summary>
        /// The Doorman login permission
        /// </summary>
        static String Doorman_LOGINPERMISSION = "DOORMANLOGIN";
        /// <summary>
        /// The Doorman entry override
        /// </summary>
        static String Doorman_ENTRY_OVERRIDE = "DOORMAN_ENTRY_OVERRIDE";
        /// <summary>
        /// The Doorman void non play trip
        /// </summary>
        static String Doorman_VOIDNONPLAYTRIP = "DOORMAN_VOIDNONPLAYTRIP";

        /// <summary>
        /// The user login attempt
        /// </summary>
        private const string USER_LOGIN_ATTEMPT = "User Login Attempt";
        /// <summary>
        /// The corp property
        /// </summary>
        private const string CORP_PROP = "CorpProp";
        /// <summary>
        /// The unable to parse
        /// </summary>
        private const string UNABLE_TO_PARSE = "Unable to parse employee number from AD to an integer";
        /// <summary>
        /// The doorman
        /// </summary>
        private const string DOORMAN = "Doorman";
        /// <summary>
        /// The failed
        /// </summary>
        private const string FAILED = "Failed";
        /// <summary>
        /// The user login completed
        /// </summary>
        private const string USER_LOGIN_COMPLETED = "User Login Completed.  Success: {0}";
        /// <summary>
        /// The successfull
        /// </summary>
        private const string SUCCESSFULL = "Successful";
        /// <summary>
        /// The incorrect domain
        /// </summary>
        private const string INCORRECT_DOMAIN = "Login failed: INCORRECT DOMAIN";
        /// <summary>
        /// The login failed
        /// </summary>
        private const string LOGIN_FAILED = "Login failed: ";
        /// <summary>
        /// Initializes a new instance of the <see cref="LoginManager"/> class.
        /// </summary>
        public LoginManager(ILogger logger)
        {
            _logger = logger;
            _config = ContainerUnity.Resolve<IConfig>();
            db = ContainerUnity.Resolve<IDoormanDAL>();
        }

        /// <summary>
        /// Logins the specified user name.
        /// </summary>
        /// <param name="UserName">Name of the user.</param>
        /// <param name="Password">The password.</param>
        /// <param name="Domain">The domain.</param>
        /// <param name="LocationID">The location identifier.</param>
        /// <returns></returns>
        public abstract LoginResponse Login(string UserName, string Password, string Domain, long LocationID, string corpProp, int employeeNumber, string IpAddress = null, List<ActiveDirectoryGroupInfo> activeDirectoryGroupInfos = null);

        /// <summary>
        /// Logins the user.
        /// </summary>
        /// <param name="UserName">Name of the user.</param>
        /// <param name="Password">The password.</param>
        /// <param name="Domain">The domain.</param>
        /// <param name="LocationID">The location identifier.</param>
        /// <param name="IpAddress">The ip address.</param>
        /// <returns></returns>
        protected virtual LoginResponse LoginUser(string UserName, string Password, string Domain, long LocationID, string corpProp, int employeeNumber, string IpAddress = null, List<ActiveDirectoryGroupInfo> groups = null)
        {
            _logger.Information(USER_LOGIN_ATTEMPT);
            LoginResponse loginResponse = new LoginResponse();
            bool loginSuccess = false;
            //int employeeNumber = 0;
            bool hasOverridePermission = false;

            //Get the property
            Config objConfig = new Config();
            UC_X_Property objProperty = objConfig.GetPropertyByCorpProp(corpProp);
            if (objProperty == null)
                objProperty = new UC_X_Property { PropertyID = 0 };

            ADSHelperFactory factory = new ADSHelperFactory(db.ConnectionString);
            var helper = factory.Create(Domain);

            try
            {
                //UserLoginDataStore userLoginDataStore = new UserLoginDataStore();
                //userLoginDataStore.UserName = UserName;
                //ActiveDirectoryHelper aDHelper = new ActiveDirectoryHelper(_logger);
                //aDHelper.ProcessDirectorySearch(userLoginDataStore, helper, Password, Domain);

                //List<ActiveDirectoryGroupInfo> groups = new List<ActiveDirectoryGroupInfo>();
                //if(userLoginDataStore.UserGroups != null)
                //{
                //    foreach (var usergroup in userLoginDataStore.UserGroups)
                //    {
                //        ActiveDirectoryGroupInfo activeDirectoryGroupInfo = new ActiveDirectoryGroupInfo() { GroupName = usergroup };
                //        groups.Add(activeDirectoryGroupInfo);
                //    }
                //}                

                if (groups.Count > 0)
                {
                    loginSuccess = ValidatePermission(groups);
                    hasOverridePermission = ValidateOverridePermission(groups);
                    //if (!GetEmployeeNumber(helper, corpProp, out employeeNumber))
                    if (employeeNumber < 0)
                    {
                        _logger.Information(UNABLE_TO_PARSE);
                        db.USP_UC_L_OverrideLog_LoginResult(UserName, DOORMAN, FAILED, objProperty.PropertyID, IpAddress);
                        loginSuccess = false;
                    }
                }


                loginResponse.EntryPrice = db.usp_UC_X_GetDoormanEntryPrice(LocationID);
                loginResponse.IsOverridePermission = true;  // default to true for now
                loginResponse.Success = loginSuccess;
                loginResponse.EmployeeNumber = employeeNumber;
                loginResponse.HasOverridePermission = hasOverridePermission;
                db.USP_UC_L_OverrideLog_LoginResult(UserName, DOORMAN, SUCCESSFULL, objProperty.PropertyID, IpAddress);
                _logger.Information(String.Format(USER_LOGIN_COMPLETED, loginSuccess), 0, LocationID);
            }
            catch (Exception ex)
            {
                loginResponse.Success = false;
                _logger.Error(LOGIN_FAILED + ex.Message, 0, LocationID);
                db.USP_UC_L_OverrideLog_LoginResult(UserName, DOORMAN, FAILED, objProperty.PropertyID, IpAddress);
            }

            return loginResponse;
        }

        /// <summary>
        /// Validates the permission.
        /// </summary>
        /// <param name="groups">The groups.</param>
        /// <returns></returns>
        protected virtual bool ValidatePermission(List<ActiveDirectoryGroupInfo> groups)
        {
            bool success = false;
            PermissionListFactory permissionFact = new PermissionListFactory(db.ConnectionString);
            var permissions = permissionFact.GetPermissions(groups);

            if (permissions != null)
            {
                // Does the list contain a login permission for Doorman?
                success = permissions.Contains(Doorman_LOGINPERMISSION);
            }

            return success;
        }

        /// <summary>
        /// Validates the override permission.
        /// </summary>
        /// <param name="groups">The groups.</param>
        /// <returns></returns>
        protected virtual bool ValidateOverridePermission(List<ActiveDirectoryGroupInfo> groups)
        {
            bool overridePermission = false;
            PermissionListFactory permissionFact = new PermissionListFactory(db.ConnectionString);
            var permissions = permissionFact.GetPermissions(groups);

            if (permissions != null)
            {
                // Does the list contain an override permission for Doorman?
                overridePermission = permissions.Contains(Doorman_ENTRY_OVERRIDE);
            }

            return overridePermission;
        }

        /// <summary>
        /// Validates the void non play trip permission.
        /// </summary>
        /// <param name="groups">The groups.</param>
        /// <returns></returns>
        protected virtual bool ValidateVoidNonPlayTripPermission(List<ActiveDirectoryGroupInfo> groups)
        {
            bool overridePermission = false;
            PermissionListFactory permissionFact = new PermissionListFactory(db.ConnectionString);
            var permissions = permissionFact.GetPermissions(groups);

            if (permissions != null)
            {
                // Does the list contain an override permission for Doorman?
                overridePermission = permissions.Contains(Doorman_VOIDNONPLAYTRIP);
            }

            return overridePermission;
        }

        /// <summary>
        /// Gets the employee number.
        /// </summary>
        /// <param name="helper">The helper.</param>
        /// <param name="employeeNumber">The employee number.</param>
        /// <returns></returns>
        protected virtual bool GetEmployeeNumber(IADSHelper helper, string corpProp, out int employeeNumber)
        {
            employeeNumber = 0;
            return true;
        }


    }
}

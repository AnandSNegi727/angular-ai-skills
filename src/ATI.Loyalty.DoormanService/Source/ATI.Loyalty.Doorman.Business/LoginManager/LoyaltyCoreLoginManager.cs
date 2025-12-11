using ATI.Loyalty.Common.Authentication.Business;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Common.Authentication.Factory;
using ATI.Loyalty.Common.Data2.Helper;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Doorman.Common.Entity;
using ATI.Loyalty.Doorman.Common.Interfaces;
using ATI.Loyalty.Doorman.Data;
using System;
using System.Collections.Generic;
using UC_X_Property = ATI.Loyalty.Doorman.Common.Entity.UC_X_Property;
using Serilog.Core;
using Serilog.Plumbing;

namespace ATI.Loyalty.Doorman.Business.LoginManager
{
    public class LoyaltyCoreLoginManager : LoginManager, ILoginManager
    {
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


        public LoyaltyCoreLoginManager(Serilog.ILogger serilog_Logger) : base(serilog_Logger) 
        {
        }

        /// <summary>
        /// Logins the specified user name.
        /// </summary>
        /// <param name="UserName">Name of the user.</param>
        /// <param name="Password">The password.</param>
        /// <param name="Domain">The domain.</param>
        /// <param name="LocationID">The location identdoorifier.</param>
        /// <returns></returns>
        public override LoginResponse Login(string UserName, string Password, string Domain, long LocationID, string corpProp, int employeeNumber, string IpAddress = null, List<ActiveDirectoryGroupInfo> activeDirectoryGroupInfos=null)
        {
            return LoginUser(UserName, Password, Domain, LocationID, corpProp, employeeNumber, IpAddress, activeDirectoryGroupInfos);
        }
        private static IRepositoryHelper _helper
        {
            get
            {
                return ATI.Loyalty.Common.Container.Unity.Resolve<IRepositoryHelper>();
            }
        }

        /// <summary>
        /// Logins the specified user name.
        /// </summary>
        /// <param name="UserName">Name of the user.</param>
        /// <param name="Password">The password.</param>
        /// <param name="Domain">The domain.</param>
        /// <param name="LocationID">The location identifier.</param>
        /// <param name="corpProp">The corp prop.</param>
        /// <param name="employeeNumber">employee Number.</param>
        /// <param name="IpAddress">The ip address.</param>
        /// <param name="activeDirectoryGroupInfos">Ad groups info
        /// <returns></returns>
        protected override LoginResponse LoginUser(string UserName, string Password, string Domain, long LocationID, string corpProp, int employeeNumber, string IpAddress = null, List<ActiveDirectoryGroupInfo> groups = null)
        {
            _logger.Information(USER_LOGIN_ATTEMPT);
            LoginResponse loginResponse = new LoginResponse();
            bool loginSuccess = false;
            //int employeeNumber = 0;
            bool hasOverridePermission = false;
            bool hasVoidNonPlayTripPermission = false;
            
            //Get the property
            Config objConfig = new Config();
            UC_X_Property objProperty = objConfig.GetPropertyByCorpProp(corpProp);
            if (objProperty == null)
                objProperty = new UC_X_Property { PropertyID = 0 };


            ADSHelperFactory factory = new ADSHelperFactory(_helper.DbConnectionString);
            var helper = factory.Create(Domain);

            try
            {
                if (helper != null)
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
                        hasVoidNonPlayTripPermission = ValidateVoidNonPlayTripPermission(groups);

                        //if (!GetEmployeeNumber(helper, corpProp, out employeeNumber))
                        if (employeeNumber < 0)
                        {
                            _logger.Information(UNABLE_TO_PARSE);
                            loginSuccess = false;
                            db.USP_UC_L_OverrideLog_LoginResult(UserName, DOORMAN, FAILED, objProperty.PropertyID, IpAddress);
                        }
                    }

                    loginResponse.EntryPrice = 0;//db.usp_UC_X_GetDoormanEntryPrice(LocationID),
                    loginResponse.IsOverridePermission = true;  // default to true for now
                    loginResponse.Success = loginSuccess;
                    loginResponse.EmployeeNumber = employeeNumber;
                    loginResponse.HasOverridePermission = hasOverridePermission;
                    loginResponse.HasVoidNonPlayTripPermission = hasVoidNonPlayTripPermission;


                    _logger.Information( String.Format(USER_LOGIN_COMPLETED, loginSuccess), 0, LocationID);
                    db.USP_UC_L_OverrideLog_LoginResult(UserName, DOORMAN, SUCCESSFULL, objProperty.PropertyID, IpAddress);

                    if (loginSuccess)
                    {
                        db.AddUpdateUserLogin(Domain, UserName);
                    }
                }
                else
                {
                    loginResponse.Success = false;
                    loginResponse.failreason = 1;
                    _logger.Information(INCORRECT_DOMAIN, 0, LocationID);
                    db.USP_UC_L_OverrideLog_LoginResult(UserName, DOORMAN, FAILED, objProperty.PropertyID, IpAddress);
                }
            }
            catch (Exception ex)
            {
                loginResponse.Success = false;
                loginResponse.failreason = 0;
                _logger.Error(LOGIN_FAILED + ex.Message, 0, LocationID);
                db.USP_UC_L_OverrideLog_LoginResult(UserName, DOORMAN, FAILED, objProperty.PropertyID, IpAddress);
            }

            return loginResponse;
        }

    }

}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.WebApp.Entity;
using System.Data;
using BUSINESS.Interfaces;
using ATI.Loyalty.Common.Data.Interface;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Data;

namespace ATI.Loyalty.WebApp.Business
{
    /// <summary>
    /// 
    /// </summary>
    public class LoginManager
    {
        #region Private variables
        /// <summary>
        /// The login dal
        /// </summary>
        private readonly ILoginDAL _loginDAL = null;
        #endregion


        #region constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="LoginManager" /> class.
        /// </summary>
        public LoginManager()
        {
            _loginDAL = new LoginDAL();
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="LoginManager" /> class.
        /// </summary>
        /// <param name="_dbop">The dbop.</param>
        public LoginManager(ILoginDAL _dbop)
        {
            _loginDAL = _dbop;
        }
        #endregion

        #region GETADSETTINGS

        /// <summary>
        /// Gets the ad settings.
        /// </summary>
        /// <returns></returns>
        public ADConfigSettingsInfo getADSettings()
        {
            ADConfigSettingsInfo objConfigDetailsInfo = null;
            try
            {
                objConfigDetailsInfo = _loginDAL.getADSettings(); //CALLING DAL FUNCTION GETADSETTINGS
            }
            catch (Exception)
            {               
            }

            return objConfigDetailsInfo;
        }

        #endregion


        #region GETADSETTINGS

        /// <summary>
        /// Gets the ad domains.
        /// </summary>
        /// <returns></returns>
        public DataSet getADDomains()
        {
            try
            {
               return _loginDAL.getADDomains(); //CALLING DAL FUNCTION GETADDomains
            }
            catch (Exception)
            {
                return null;
            }

        }

        #endregion

        #region USP_UC_L_OverrideLog_LoginResult
        /// <summary>
        /// Usps the uc l override log login result.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="applicationName">Name of the application.</param>
        /// <param name="result">The result.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="ipAddress">The ip address.</param>
        public void USP_UC_L_OverrideLog_LoginResult(string userId, string applicationName, string result, long propertyId, string ipAddress, bool isLogout = false)
        {
            try
            {
                _loginDAL.USP_UC_L_OverrideLog_LoginResult(userId, applicationName, result, propertyId, ipAddress, isLogout);
            }
            catch (Exception)
            {
            }
        }
        #endregion

        #region GETADSETTINGSDETAILS

        /// <summary>
        /// Gets the ad settings details.
        /// </summary>
        /// <param name="_configdetailcode">The configdetailcode.</param>
        /// <returns></returns>
        public ADConfigSettingsInfo getADSettingsDetails(string  _configdetailcode)
        {
            ADConfigSettingsInfo objConfigDetailsInfo = null;
            try
            {
                objConfigDetailsInfo = getADSettings();
                if (objConfigDetailsInfo != null)
                {
                    //_configdetailcode is used for getting list based on configdetailcode
                    objConfigDetailsInfo = _loginDAL.getADSettingsDetails(objConfigDetailsInfo.ADDomain,_configdetailcode); //CALLING DAL FUNCTION GETADSETTINGSDETAILS
                }
            }
            catch (Exception)
            { }
            return objConfigDetailsInfo;
        }

        #endregion

        #region GETADSETTINGSDETAILS NEW

        /// <summary>
        /// Gets the ad settings details.
        /// </summary>
        /// <param name="_ADDomain">The ad domain.</param>
        /// <param name="_configdetailcode">The configdetailcode.</param>
        /// <returns></returns>
        public ADConfigSettingsInfo getADSettingsDetails(string _ADDomain, string _configdetailcode)
        {
            ADConfigSettingsInfo objConfigDetailsInfo = null;
            try
            {
                //objConfigDetailsInfo = getADSettings();

                //_configdetailcode is used for getting list based on configdetailcode
                objConfigDetailsInfo = _loginDAL.getADSettingsDetails(_ADDomain, _configdetailcode); //CALLING DAL FUNCTION GETADSETTINGSDETAILS
                
            }
            catch (Exception)
            { }
            return objConfigDetailsInfo;
        }

        #endregion

        #region GETADUSERGROUP

        /// <summary>
        /// Gets the ad user group.
        /// </summary>
        /// <param name="objConfigDetailsInfo">The object configuration details information.</param>
        /// <param name="_Username">The username.</param>
        /// <param name="_Password">The password.</param>
        /// <returns></returns>
        public List<ActiveDirectoryGroupInfo> getADUserGroup(ADConfigSettingsInfo objConfigDetailsInfo, string _Username, string _Password)
        {
            ADSHelper objADSHelper = CreateADSHelper(objConfigDetailsInfo);
            List<ActiveDirectoryGroupInfo> lstActiveDirGrpInfo = new List<ActiveDirectoryGroupInfo>();

            if (objConfigDetailsInfo.LDAPPaths == null || objConfigDetailsInfo.LDAPPaths == string.Empty)
            {
                lstActiveDirGrpInfo.Add(new ActiveDirectoryGroupInfo() { GroupName = objConfigDetailsInfo.ADGroupFilter });
            }
            else
            {
                lstActiveDirGrpInfo = objADSHelper.GetADUserGroup(_Username, _Password); //GETTING ACTIVE DIRECTORY GROUP INFO
            }
            return lstActiveDirGrpInfo;
        }

        public string getADUserGroupByAuth(string Username)
        {
            string grpName = string.Empty;
            DataSet ds = new DataSet();
            ds = LoginDAL.getADUserGroupByAuth(Username);

            if (ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {                
                foreach (DataRow item in ds.Tables[0].Rows)
                {
                    grpName += item["GroupName"].ToString();
                    grpName += ",";
                }
            }
            return grpName;
        }

        #endregion

        #region GETADPASSWORDEXPIRATION

        /// <summary>
        /// Gets the password expiration.
        /// </summary>
        /// <param name="objConfigDetailsInfo">The object configuration details information.</param>
        /// <param name="_Username">The username.</param>
        /// <param name="_Password">The password.</param>
        /// <returns></returns>
        public string getPasswordExpiration(ADConfigSettingsInfo objConfigDetailsInfo, string _Username, string _Password)
        {
            ADSHelper objADSHelper = CreateADSHelper(objConfigDetailsInfo);
            string _PasswordExpiresOn = objADSHelper.getPasswordExpireTime(_Username, _Password); //GETTING PASSWORD EXPIRE TIME
            return _PasswordExpiresOn;
        }

        #endregion

        #region "INITILIZING AD HELPER CLASS"
        /// <summary>
        /// Creates the ads helper.
        /// </summary>
        /// <param name="objConfigDetails">The object configuration details.</param>
        /// <returns></returns>
        private ADSHelper CreateADSHelper(ADConfigSettingsInfo objConfigDetails)
        {
            ADSHelper objHelper = null;

            try
            {
                objHelper = new ADSHelper()
                {
                    DirectoryPath = objConfigDetails.LDAPPaths,
                    UserName = objConfigDetails.ADLoginName,
                    Password = Cryptography.DecryptString(objConfigDetails.ADLoginPassword),
                    DomainName = objConfigDetails.ADDomains,
                    GroupPrefix = objConfigDetails.ADGroupFilter
                };
            }
            catch (Exception)
            {
                //XpressErrorHandler.CreateErrorLog("ExpressComp WebApplet", "Login", "CreateADSHelper", Request.ServerVariables["REMOTE_ADDR"].ToString(), ex.Message.ToString());
            }



            return objHelper;
        }
        #endregion "INITILIZING AD HELPER CLASS"

        #region CHANGE PASSWORD

        /// <summary>
        /// Changes the password.
        /// </summary>
        /// <param name="_Username">The username.</param>
        /// <param name="_OldPassword">The old password.</param>
        /// <param name="_NewPassword">The new password.</param>
        /// <param name="_configdetailcode">The configdetailcode.</param>
        /// <returns></returns>
        public bool ChangePassword(string _Username, string _OldPassword, string _NewPassword, string _configdetailcode)
        {
            bool PasswordChanged = false;
            try
            {
                //_configdetailcode is used for getting list based on configdetailcode
                ADSHelper objADSHelper = CreateADSHelper(getADSettingsDetails(_configdetailcode));
                PasswordChanged = objADSHelper.ChangePassword(_Username, _OldPassword, _NewPassword);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return PasswordChanged;
        }

        /// <summary>
        /// Changes the password.
        /// </summary>
        /// <param name="_Username">The username.</param>
        /// <param name="_OldPassword">The old password.</param>
        /// <param name="_NewPassword">The new password.</param>
        /// <param name="newUser">if set to <c>true</c> [new user].</param>
        /// <param name="_configdetailcode">The configdetailcode.</param>
        /// <returns></returns>
        public bool ChangePassword(string _Username, string _OldPassword, string _NewPassword, bool newUser, string _configdetailcode)
        {
            bool PasswordChanged = false;
            try
            {
                //_configdetailcode is used for getting list based on configdetailcode
                ADSHelper objADSHelper = CreateADSHelper(getADSettingsDetails(_configdetailcode));
                PasswordChanged = objADSHelper.ChangePassword(_Username, _OldPassword, _NewPassword, newUser);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return PasswordChanged;
        }
        #endregion

        /// <summary>
        /// Add or Update User Login to the application
        /// </summary>
        /// <param name="domain"></param>
        /// <param name="userName"></param>
        public void AddUpdateUserLogin(string domain, string userName, List<string> adGroups)
        {
            IUserLoginDAL userLoginDAL = new UserLoginDAL(GlobalConstants.LOYALTYCONNSTRING);
            List<UserLoginDataStore> userLogins = new List<UserLoginDataStore>();
            UserLoginDataStore userLogin = new UserLoginDataStore();
            userLogin.Domain = domain;
            userLogin.UserName = userName;
            if (adGroups != null && adGroups.Count > 0)
                userLogin.UserGroups = adGroups;
            userLogins.Add(userLogin);
            userLoginDAL.AddUpdateUserLogin(userLogins);
        }

        public UserLoginDataStore GetLoginDetails(string domain, string userName)
        {
            IUserLoginDAL userLoginDAL = new UserLoginDAL(GlobalConstants.LOYALTYCONNSTRING);
            UserLoginDataStore details = new UserLoginDataStore();
            details = userLoginDAL.GetLoginDetails(domain, userName);
            return details;
        }

        public IList<UserLoginDataStore> GetUserLogin()
        {
            IUserLoginDAL userLoginDAL = new UserLoginDAL(GlobalConstants.LOYALTYCONNSTRING);
            IList<UserLoginDataStore> details = new List<UserLoginDataStore>();
            details = userLoginDAL.GetUserLogin();
            return details;
        }

    }
}

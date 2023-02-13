using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.WebApp.Entity;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data.Common;
using System.Data;
using BUSINESS.Interfaces;
using ATI.Loyalty.Common.Shared;

namespace ATI.Loyalty.WebApp.Business
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="BUSINESS.Interfaces.ILoginDAL" />
    public class LoginDAL: ILoginDAL
    {
        /// <summary>
        /// Gets the ad domains.
        /// </summary>
        /// <returns></returns>
        public DataSet getADDomains()
        {
            DataSet dsAddomain = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_U_ADDomains_GetAll");
            try
            {
                dsAddomain = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("getADDomains", "LoginDAL", ex.Message);
            }
            return dsAddomain;
           
           
        }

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
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_L_OverrideLog_LoginResult");
            try
            {
                db.AddInParameter(dbCommand, "@userID", DbType.String, userId);
                db.AddInParameter(dbCommand, "@applicationName", DbType.String, applicationName);
                db.AddInParameter(dbCommand, "@result", DbType.String, result);
                db.AddInParameter(dbCommand, "@propertyId", DbType.Int64, propertyId);
                db.AddInParameter(dbCommand, "@ipAddress", DbType.String, ipAddress);
                db.AddInParameter(dbCommand, "@IsLogoff", DbType.Boolean, isLogout);
                db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("USP_UC_L_OverrideLog_LoginResult", "LoginDAL", ex.Message);
            }
        }

        /// <summary>
        /// Gets the ad settings.
        /// </summary>
        /// <returns></returns>
        public ADConfigSettingsInfo getADSettings()
        {
            try
            {
                string connString = System.Configuration.ConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ConnectionString;
                return new ADConfigSettings(connString).Get("USP_UC_X_Config_Get");
                
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("getADSettings", "LoginDAL", ex.Message);
                return null;
            }
        }


        /// <summary>
        /// Gets the ad settings details.
        /// </summary>
        /// <param name="_LDAPPath">The LDAP path.</param>
        /// <param name="_configdetailcode">The configdetailcode.</param>
        /// <returns></returns>
        public ADConfigSettingsInfo getADSettingsDetails(string _LDAPPath, string _configdetailcode)
        {
            string connString = System.Configuration.ConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ConnectionString;
            List<ADConfigSettingsInfo> objADConfigSettingsInfolst = new ADConfigSettings(connString).GetConfigurationDetails("USP_UC_X_ConfigDetail_GetAllByConfigCode", _LDAPPath);
            //Filter  the object list based on selected config detail code drop down value;
            List<ADConfigSettingsInfo> _subdomainlist = (objADConfigSettingsInfolst.Where(configsetting => configsetting.ADDomains == _configdetailcode)).ToList<ADConfigSettingsInfo>();

            return _subdomainlist[0];
        }

        public static DataSet getADUserGroupByAuth(string Username)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_U_GetADGroupName");
            db.AddInParameter(dbCommand, "@UserName", DbType.String, Username);
            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("getADUserGroupByAuth", "LoginDAL", ex.Message);
            }
            return ds;
        }
    }
}
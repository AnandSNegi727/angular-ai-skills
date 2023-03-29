using ATI.Loyalty.Common.Authentication.Factory;
using ATI.Loyalty.Common.Business.System.Common;
using ATI.Loyalty.Common.Business.System.Configuration;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.BusinessObjects.NetworkSubnet;
using ATI.Loyalty.Common.Shared.Helpers;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Text;

namespace ATI.Loyalty.BulkUpdateUtility.DAL
{
    public class AuthenticationDAL
    {
        #region Private Constants
        private const string DB_CONNECTION_NAME = GlobalConstants.LOYALTY_DB;
        private const string COMMA = ",";
        private const string BULK_UPDATE = "BULKUPDATE";
        private const string ROW_FILTER = "DefaultFlag = 1";
        #endregion

        /// <summary>
        /// Authorizes the user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="password">The password.</param>
        /// <param name="domain">The domain.</param>
        /// <returns></returns>
        public static bool AuthorizeUser(string userId, string password, string domain)
        {
            bool authorized = false;

            try
            {
                string connString = ConfigurationManager.ConnectionStrings[DB_CONNECTION_NAME].ConnectionString;

                ADSHelperFactory adsHelperFactory = new ADSHelperFactory(connString);
                PermissionListFactory permissionsFactory = new PermissionListFactory(connString);

                var adsHelper = adsHelperFactory.Create(domain);

                var groups = adsHelper.GetADUserGroup(userId, password);

                if (groups.Count > 0)
                {
                    var permissions = permissionsFactory.GetPermissions(groups, App.IsRestrictTransaction);

                    if (permissions != null)
                    {
                        //Does the user have mass upload permission.
                        authorized = permissions.Contains(BULK_UPDATE);
                    }
                }
            }
            catch
            {
                authorized = false;
            }

            return authorized;
        }

        /// <summary>
        /// Authorizes the user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="password">The password.</param>
        /// <param name="domain">The domain.</param>
        /// <param name="groupList">The group list.</param>
        /// <returns></returns>
        public static bool AuthorizeUser(string userId, string password, string domain, out string groupList, out long defaultPropertyId, out bool isRestrictedTransaction)
        {
            bool authorized = false;
            StringBuilder adsgroup = new StringBuilder();
            groupList = string.Empty;
            defaultPropertyId = 0;
            isRestrictedTransaction = false;

            try
            {
                string connString = ConfigurationManager.ConnectionStrings[DB_CONNECTION_NAME].ConnectionString;

                ADSHelperFactory adsHelperFactory = new ADSHelperFactory(connString);
                PermissionListFactory permissionsFactory = new PermissionListFactory(connString);

                // Get adGroup detail.
                var adsHelper = adsHelperFactory.Create(domain);

                var groups = adsHelper.GetADUserGroup(userId, password);

                if (groups.Count > 0)
                {
                    for (int i = 0; i < groups.Count; i++)
                    {
                        adsgroup.Append(groups[i].GroupName);
                        adsgroup.Append(COMMA);
                    }

                    groupList = adsgroup.ToString();

                    // Get Default Property detail.
                    defaultPropertyId = AuthenticationDAL.GetDefaultPropertytID(groupList, out isRestrictedTransaction);
                    
                    // Get Permissions.
                    var permissions = permissionsFactory.GetPermissions(groups, isRestrictedTransaction);

                    if (permissions != null)
                    {
                        authorized = permissions.Contains(BULK_UPDATE);
                        App.IsDAPOVERRIDEGranted = permissions.Contains(GlobalConstants.DAP_OVERRIDE);
                        App.IsPrivateAwardUpload = permissions.Contains(GlobalConstants.PRIVATEAWARDUPLOAD);
                        App.IsPrivateAwardAssignGranted = permissions.Contains(GlobalConstants.ASSIGNBULKPRIVATEAWARD);
                        App.IsEditCreditAccountGranted = permissions.Contains(GlobalConstants.EDITCREDITACCOUNT);
                    }
                }
            }
            catch
            {
                authorized = false;
            }

            
            return authorized;
        }

        /// <summary>
        /// Gets the default propertyt identifier.
        /// </summary>
        /// <param name="userGroupList">The user group list.</param>
        /// <param name="isRestrictedTransaction">if set to <c>true</c> [is restricted transaction].</param>
        /// <returns></returns>
        public static long GetDefaultPropertytID(string userGroupList,out bool isRestrictedTransaction)
        {
            DataSet dsProperty = AuthenticationDAL.ADGroupUserPropertyAccess(userGroupList);
            DataView dv = dsProperty.Tables[0].DefaultView;
            dv.RowFilter = ROW_FILTER;
            long userDirectoryDefaultPropertyId = Convert.ToInt64(dv.Table.Rows.Count > 0 ? dv[0][0] : dsProperty.Tables[0].Rows[0][0]);
            //NetworkSubnetBLL networkSubnetObj = new NetworkSubnetBLL(DB_CONNECTION_NAME);
            string ipAddress = NetworkSubnetHelper.GetVisitorIpAddress();
            return ValidateDefaultProperty(userDirectoryDefaultPropertyId, out isRestrictedTransaction, ipAddress);
        }

        public static long ValidateDefaultProperty(long adGroupPropertyID, out bool isRestrictTransaction, string ipAddress)
        {
            long propertyID = 0L;
            isRestrictTransaction = false;
            bool isValidIP = ValidateIPAddress(out propertyID, ipAddress);
            return DecideDefaultProperty(adGroupPropertyID, propertyID, isValidIP, out isRestrictTransaction);
        }

        public static long DecideDefaultProperty(long adGroupPropertyID, long subnetPropertyID, bool isValidIP, out bool isRestrictTransaction)
        {
            IConfigurationBLL _configurationBll = new ConfigurationBLL(GlobalConstants.LOYALTY_DB);
            isRestrictTransaction = false;
            if (isValidIP)
            {
                if (subnetPropertyID == adGroupPropertyID)
                {
                    return adGroupPropertyID;
                }

                UC_X_Config uC_X_Config = _configurationBll.LoadConfigurationByName("EnforceForeignLogin");
                bool flag = false;
                if (uC_X_Config != null && uC_X_Config.ConfigValue1 == "Y")
                {
                    flag = _configurationBll.GetConfigPropDetailByConfigAndPropID("EnforceForeignLogin", subnetPropertyID);
                }

                if (uC_X_Config != null && uC_X_Config.ConfigValue1 == "Y" && flag)
                {
                    return subnetPropertyID;
                }

                UC_X_Config uC_X_Config2 = _configurationBll.LoadConfigurationByName("RestrictTransaction");
                bool flag2 = false;
                if (uC_X_Config2 != null && uC_X_Config2.ConfigValue1 == "Y")
                {
                    flag2 = _configurationBll.GetConfigPropDetailByConfigAndPropID("RestrictTransaction", subnetPropertyID);
                }

                if (uC_X_Config2 != null && uC_X_Config2.ConfigValue1 == "Y" && flag2)
                {
                    isRestrictTransaction = true;
                    return adGroupPropertyID;
                }

                return adGroupPropertyID;
            }

            UC_X_Config uC_X_Config3 = _configurationBll.LoadConfigurationByName("RestrictTransaction");
            bool configPropDetailByConfigAndPropID = _configurationBll.GetConfigPropDetailByConfigAndPropID("RestrictTransaction", adGroupPropertyID);
            if (uC_X_Config3 != null && uC_X_Config3.ConfigValue1 == "Y" && configPropDetailByConfigAndPropID)
            {
                isRestrictTransaction = true;
            }

            return adGroupPropertyID;
        }

        public static bool ValidateIPAddress(out long propertyID, string ipAddress)
        {
            IConfigurationBLL _configurationBll = new ConfigurationBLL(GlobalConstants.LOYALTY_DB);
            propertyID = 0L;
            bool result = false;
            short[] ipAddressOctetsFromIpAddress = NetworkSubnetHelper.GetIpAddressOctetsFromIpAddress(ipAddress);
            foreach (PropertyNetworkSubnetConfig item in _configurationBll.GetAllPropertyNetworkSubnetConfig())
            {
                int num = Convert.ToInt16(item.FromOctet1);
                int num2 = Convert.ToInt16(item.FromOctet2);
                int num3 = Convert.ToInt16(item.FromOctet3);
                int num4 = Convert.ToInt16(item.ToOctet1);
                int num5 = Convert.ToInt16(item.ToOctet2);
                int num6 = Convert.ToInt16(item.ToOctet3);
                if (ipAddressOctetsFromIpAddress[0] >= num && ipAddressOctetsFromIpAddress[0] <= num4 && ipAddressOctetsFromIpAddress[1] >= num2 && ipAddressOctetsFromIpAddress[1] <= num5 && ipAddressOctetsFromIpAddress[2] >= num3 && ipAddressOctetsFromIpAddress[2] <= num6)
                {
                    propertyID = Convert.ToInt64(item.PropertyID);
                    return true;
                }
            }

            return result;
        }


        /// <summary>
        /// Ads the group user property access.
        /// </summary>
        /// <param name="groupList">The group list.</param>
        /// <returns></returns>
        public static DataSet ADGroupUserPropertyAccess(string groupList)
        {
            DataSet dsProperrty = new DataSet();

            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(DB_CONNECTION_NAME);
            using (DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_ADGROUP_USERPROPACCESS"))
            { 
                db.AddInParameter(dbCommand, "@UserGroupList", DbType.String, groupList);
                dsProperrty = db.ExecuteDataSet(dbCommand);
            }

            return dsProperrty;
        }
    }
}
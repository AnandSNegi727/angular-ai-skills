using System;
using System.Collections.Generic;
using System.Data;
using ATI.Loyalty.Common.Business.System.Configuration;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Entity;

namespace ATI.Loyalty.WebApp.Business
{
    public class ConfigDetailsManager
    {
        #region Public Methods



        #region Config Get

        /// <summary>
        /// Gets the specified string configuration code.
        /// </summary>
        /// <param name="strConfigCode">The string configuration code.</param>
        /// <returns></returns>
        public ConfigInfo Get(String strConfigCode)
        {
            return (ConfigDetailsDAL.Get(strConfigCode));
        }

        /// <summary>
        /// Gets the password exp notify period.
        /// </summary>
        /// <returns></returns>
        public int getPwdExpNotifyPeriod()
        {
            return ConfigDetailsDAL.getPwdExpNotifyPeriod();
        }

        #endregion

        #region GetConfigInfo
       
        /// <summary>
        /// Gets the configuration details information.
        /// </summary>
        /// <returns></returns>
        public DataSet GetConfigDetailsInfo()
        {
            return ConfigDetailsDAL.GetConfigDetailsInfo();
        }
        #endregion

        #region GetConfigID
        /// <summary>
        /// Gets the configuration identifier.
        /// </summary>
        /// <returns></returns>
        public DataSet GetConfigID()
        {
            return ConfigDetailsDAL.GetConfigID();
        }
        #endregion

        #region INSERT CONFIG AND CONFIG DETAIL
        /// <summary>
        /// Inserts the configuration.
        /// </summary>
        /// <param name="configCode">The configuration code.</param>
        /// <param name="configDescription">The configuration description.</param>
        /// <param name="configValue1">The configuration value1.</param>
        /// <param name="configValue2">The configuration value2.</param>
        /// <param name="groupFlag">if set to <c>true</c> [group flag].</param>
        /// <param name="groupDictionary">The group dictionary.</param>
        /// <param name="updatedBy">The updated by.</param>
        public void InsertConfig(string configCode, string configDescription, string configValue1, string configValue2, bool groupFlag, string groupDictionary, string updatedBy)
        {
            ConfigDetailsDAL objConfigDetailsDAL = new ConfigDetailsDAL();
            objConfigDetailsDAL.insertConfig(configCode, configDescription, configValue1, configValue2, groupFlag, groupDictionary, updatedBy);

        }
        /// <summary>
        /// Inserts the configuration detail.
        /// </summary>
        /// <param name="configID">The configuration identifier.</param>
        /// <param name="activeFlag">if set to <c>true</c> [active flag].</param>
        /// <param name="configValue1">The configuration value1.</param>
        /// <param name="configValue2">The configuration value2.</param>
        /// <param name="configValue3">The configuration value3.</param>
        /// <param name="configValue4">The configuration value4.</param>
        /// <param name="configValue5">The configuration value5.</param>
        /// <param name="configValue6">The configuration value6.</param>
        /// <param name="createdBy">The created by.</param>
        /// <param name="updatedBy">The updated by.</param>
        public void InsertConfigDetail( long configID, bool activeFlag, string configValue1, string configValue2, string configValue3, string configValue4, string configValue5, string configValue6, string createdBy,string updatedBy)
        {
            ConfigDetailsDAL objConfigDetailsDAL = new ConfigDetailsDAL();
            objConfigDetailsDAL.InsertConfigDetails(configID, activeFlag, configValue1, configValue2, configValue3, configValue4, configValue5, configValue6, createdBy, updatedBy);

        }
        #endregion

        #region UPDATE CONFIG AND CONFIG DETAILS
        /// <summary>
        /// Updates the configuration.
        /// </summary>
        /// <param name="configID">The configuration identifier.</param>
        /// <param name="configCode">The configuration code.</param>
        /// <param name="configDescription">The configuration description.</param>
        /// <param name="configValue1">The configuration value1.</param>
        /// <param name="configValue2">The configuration value2.</param>
        /// <param name="groupFlag">if set to <c>true</c> [group flag].</param>
        /// <param name="groupDictionary">The group dictionary.</param>
        /// <param name="updatedBy">The updated by.</param>
        public void UpdateConfig(long configID, string configCode, string configDescription, string configValue1, string configValue2, bool groupFlag, string groupDictionary, string updatedBy)
        {
            ConfigDetailsDAL objConfigDetailsDAL = new ConfigDetailsDAL();
            objConfigDetailsDAL.UpdateConfig(configID, configCode, configDescription, configValue1, configValue2, groupFlag, groupDictionary, updatedBy);
        }
        /// <summary>
        /// Updates the configuration detail.
        /// </summary>
        /// <param name="configDetailId">The configuration detail identifier.</param>
        /// <param name="configID">The configuration identifier.</param>
        /// <param name="activeFlag">if set to <c>true</c> [active flag].</param>
        /// <param name="configValue1">The configuration value1.</param>
        /// <param name="configValue2">The configuration value2.</param>
        /// <param name="configValue3">The configuration value3.</param>
        /// <param name="configValue4">The configuration value4.</param>
        /// <param name="configValue5">The configuration value5.</param>
        /// <param name="configValue6">The configuration value6.</param>
        /// <param name="updatedBy">The updated by.</param>
        public void UpdateConfigDetail(long configDetailId, long configID, bool activeFlag, string configValue1, string configValue2, string configValue3, string configValue4, string configValue5, string configValue6, string updatedBy)
        {
            ConfigDetailsDAL objConfigDetailsDAL = new ConfigDetailsDAL();
            objConfigDetailsDAL.UpdateConfigDetails(configDetailId, configID, activeFlag, configValue1, configValue2, configValue3, configValue4, configValue5, configValue6, updatedBy);
        }
        #endregion

        #region DELETE CONFIG
        /// <summary>
        /// Deletes the configuration.
        /// </summary>
        /// <param name="configId">The configuration identifier.</param>
        public void DeleteConfig(long  configId)
        {
            ConfigDetailsDAL objConfigDetailsDAL = new ConfigDetailsDAL();
            objConfigDetailsDAL.DeleteConfig(configId);
        }
        /// <summary>
        /// Deletes the configuration detail.
        /// </summary>
        /// <param name="configDetailId">The configuration detail identifier.</param>
        public void DeleteConfigDetail(long configDetailId)
        {
            ConfigDetailsDAL objConfigDetailsDAL = new ConfigDetailsDAL();
            objConfigDetailsDAL.DeleteConfigDetails(configDetailId);
        }
        #endregion


        /// <summary>
        /// Gets the configuration details.
        /// </summary>
        /// <param name="configID">The configuration identifier.</param>
        /// <returns></returns>
        public string GetConfigDetails(long configID)
        {
            return ConfigDetailsDAL.GetConfigDetails(configID);
        }
        /// <summary>
        /// Gets the configuration property details.
        /// </summary>
        /// <param name="PropertyID">The property identifier.</param>
        /// <returns></returns>
        public ConfigInfo GetConfigPropertyDetails(long PropertyID)
        {
            return ConfigDetailsDAL.GetConfigPropertyDetails(PropertyID);
        }
        /// <summary>
        /// Gets the configuration details information.
        /// </summary>
        /// <param name="configID">The configuration identifier.</param>
        /// <returns></returns>
        public DataSet GetConfigDetailsInfo(long configID)
        {
            return ConfigDetailsDAL.GetConfigDetailsInfo(configID);
        }
        /// <summary>
        /// Gets the configuration information.
        /// </summary>
        /// <param name="configID">The configuration identifier.</param>
        /// <returns></returns>
        public DataSet GetConfigInfo(long configID)
        {
            return ConfigDetailsDAL.GetConfigInfo(configID);
        }

        /// <summary>
        /// Gets the configuration property detail by configuration and property identifier.
        /// </summary>
        /// <param name="configCode">The configuration code.</param>
        /// <param name="propertyID">The property identifier.</param>
        /// <returns></returns>
        public bool GetConfigPropDetailByConfigAndPropID(string configCode, long propertyID)
        {
            IConfigurationBLL configBll = new ConfigurationBLL(GlobalConstants.HALOCoreCnnString);
            return configBll.GetConfigPropDetailByConfigAndPropID(configCode, propertyID);
        }

        public List<UC_X_ConfigPropDetail> GetPropertyConfig(string configCode, long? propertyID)
        {
            IConfigurationBLL configBll = new ConfigurationBLL(GlobalConstants.HALOCoreCnnString);
            return configBll.GetPropertyConfigByCode(configCode, propertyID);
        }
        #endregion
    }
}

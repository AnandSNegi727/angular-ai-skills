using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Utility.Utilities;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utitlity;
using Microsoft.Practices.EnterpriseLibrary.Data;

namespace ATI.Loyalty.WebApp.Business
{
    /// <summary>
    /// 
    /// </summary>
    public class ConfigDetailsDAL
    {
        #region Private Constants
        /// <summary>
        /// The tier points
        /// </summary>
        private const string TIER_POINTS = "Tier Points";
        /// <summary>
        /// The comps
        /// </summary>
        private const string COMPS = "Comps";
        /// <summary>
        /// The cashback points
        /// </summary>
        private const string CASHBACK_POINTS = "Cashback Points";
        /// <summary>
        /// The choice credits
        /// </summary>
        private const string CHOICE_CREDITS = "Choice Credits";
        /// <summary>
        /// The deferred cashback
        /// </summary>
        private const string DEFERRED_CASHBACK = "Deferred Cashback";
        /// <summary>
        /// The promo dollars
        /// </summary>
        private const string PROMO_DOLLARS = "Promo";
        /// <summary>
        /// The earned today
        /// </summary>
        private const string EARNED_TODAY = " Earned Today";
        /// <summary>
        /// The precision
        /// </summary>
        private const int precision = 2;
        /// <summary>
        /// The presentation
        /// </summary>
        private const char presentation = 'P';
        /// <summary>
        /// The round type
        /// </summary>
        private const char roundType = 'T';
        #endregion

        /// <summary>
        /// Search for configurations
        /// </summary>
        /// <param name="searchCriteria"></param>
        /// <returns></returns>
        public static List<LoyaltyConfiguration> SearchConfiguration(LoyaltyConfiguration searchCriteria)
        {
            List<LoyaltyConfiguration> configs = new List<LoyaltyConfiguration>();

            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_Config_Get");

            if (searchCriteria.ID > 0)
            {
                db.AddInParameter(dbCommand, "@ConfigID", DbType.Int64, searchCriteria.ID);
            }
            if (!string.IsNullOrEmpty(searchCriteria.Code))
            {
                db.AddInParameter(dbCommand, "@ConfigCode", DbType.String, searchCriteria.Code);
            }
            if (!string.IsNullOrEmpty(searchCriteria.Description))
            {
                db.AddInParameter(dbCommand, "@ConfigDescription", DbType.String, searchCriteria.Description);
            }
            if (!string.IsNullOrEmpty(searchCriteria.ConfigValue1))
            {
                db.AddInParameter(dbCommand, "@ConfigValue1", DbType.String, searchCriteria.ConfigValue1);
            }
            if (!string.IsNullOrEmpty(searchCriteria.ConfigValue2))
            {
                db.AddInParameter(dbCommand, "@ConfigValue2", DbType.String, searchCriteria.ConfigValue2);
            }
            if (searchCriteria.GroupFalg)
            {
                db.AddInParameter(dbCommand, "GroupFlag", DbType.Boolean, searchCriteria.GroupFalg);
            }
            if (!string.IsNullOrEmpty(searchCriteria.GroupDictionary))
            {
                db.AddInParameter(dbCommand, "@GroupDictionary", DbType.String, searchCriteria.GroupDictionary);
            }
            if (!string.IsNullOrEmpty(searchCriteria.UpdateBy))
            {
                db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, searchCriteria.UpdateBy);
            }

            try
            {
                using (IDataReader reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        LoyaltyConfiguration config = new LoyaltyConfiguration();
                        config.ID = DataParser.GetSafeLong(reader, "ConfigID", 0);
                        config.Code = DataParser.GetSafeString(reader, "ConfigCode", string.Empty);
                        config.Description = DataParser.GetSafeString(reader, "ConfigDescription", string.Empty);
                        config.ConfigValue1 = DataParser.GetSafeString(reader, "ConfigValue1", string.Empty);
                        config.ConfigValue2 = DataParser.GetSafeString(reader, "ConfigValue2", string.Empty);
                        config.GroupFalg = DataParser.GetSafeBool(reader, "GroupFlag", false);
                        config.GroupDictionary = DataParser.GetSafeString(reader, "GroupDictionary", string.Empty);
                        config.UpdateDate = DataParser.GetSafeDateTime(reader, "UpdatedDate", DateTime.MinValue);
                        config.UpdateBy = DataParser.GetSafeString(reader, "UpdatedBy", string.Empty);

                        configs.Add(config);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Get", "ConfigDetailsDAL", ex.Message);
            }

            return configs;
        }

        #region GET

        /// <summary>
        /// Gets the specified string configuration code.
        /// </summary>
        /// <param name="strConfigCode">The string configuration code.</param>
        /// <returns></returns>
        public static ConfigInfo Get(string strConfigCode)
        {
            ConfigInfo objInfo = null;

            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_Config_Get");

            if (string.IsNullOrEmpty(strConfigCode) == false)
            {
                db.AddInParameter(dbCommand, "@ConfigCode", DbType.String, strConfigCode);
            }
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    objInfo = ReaderToList(dataReader);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Get", "ConfigDetailsDAL", ex.Message);
            }
            return objInfo;
        }
        #endregion

        /// <summary>
        /// Gets the password exp notify period.
        /// </summary>
        /// <returns></returns>
        public static int getPwdExpNotifyPeriod()
        {
            int pwdExpNotifyPeriod = 0;
            try
            {

                string configCode = "PWDEXPNOTIFYPERIOD";
                string configValue1 = string.Empty;

                DataSet dsConfig = GetConfigInfoByCode(configCode);

                if (dsConfig != null && dsConfig.Tables[0].Rows.Count > 0)
                {
                    configValue1 = dsConfig.Tables[0].Rows[0]["ConfigValue1"].ToString();
                    pwdExpNotifyPeriod = Convert.ToInt16(configValue1);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Get", "ConfigDetailsDAL", ex.Message);
            }
            return pwdExpNotifyPeriod;
        }

        #region GET Config Info
        /// <summary>
        /// Gets the configuration information by code.
        /// </summary>
        /// <param name="configcode">The configcode.</param>
        /// <returns></returns>
        public static DataSet GetConfigInfoByCode(string configcode)
        {
            DataSet dsConfig = new DataSet();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
                DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_Config_Get");
                db.AddInParameter(dbCommand, "@ConfigCode", DbType.String, configcode);
                dsConfig = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetConfigInfoByCode", "ConfigDetailsDAL", ex.Message);
            }
            return dsConfig;
        }
        /// <summary>
        /// Gets the configuration information.
        /// </summary>
        /// <param name="configID">The configuration identifier.</param>
        /// <returns></returns>
        public static DataSet GetConfigInfo(long configID)
        {
            DataSet dsConfig = new DataSet();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
                DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_Config_Get");
                db.AddInParameter(dbCommand, "@ConfigID", DbType.String, configID);
                dsConfig = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetConfigInfo", "ConfigDetailsDAL", ex.Message);
            }
            //DataTable dtConfig = dsConfig.Tables[0];
            return dsConfig;
        }
        /// <summary>
        /// Gets the configuration details information.
        /// </summary>
        /// <returns></returns>
        public static DataSet GetConfigDetailsInfo()
        {
            DataSet dsConfig = new DataSet();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
                DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_Config_GetAll_WithDetails");
                db.AddInParameter(dbCommand, "@ConfigID", DbType.String);
                dsConfig = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetConfigDetailsInfo", "ConfigDetailsDAL", ex.Message);
            }
            //DataTable dtConfig = dsConfig.Tables[0];

            return dsConfig;
        }
        /// <summary>
        /// Gets the configuration details information.
        /// </summary>
        /// <param name="configID">The configuration identifier.</param>
        /// <returns></returns>
        public static DataSet GetConfigDetailsInfo(long configID)
        {
            DataSet dsConfig = new DataSet();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
                DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_Config_GetAll_WithDetails");
                db.AddInParameter(dbCommand, "@ConfigID", DbType.String, configID);
                dsConfig = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetConfigDetailsInfo", "ConfigDetailsDAL", ex.Message);
            }
            //DataTable dtConfig = dsConfig.Tables[0];

            return dsConfig;
        }
        #endregion
        //new 
        /// <summary>
        /// Gets the configuration details.
        /// </summary>
        /// <param name="configID">The configuration identifier.</param>
        /// <returns></returns>
        public static string GetConfigDetails(long configID)
        {
            string config = string.Empty;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            //Database db = DatabaseFactory.CreateDatabase(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_ConfigDetail_GetAll");

            db.AddInParameter(dbCommand, "@ConfigID", DbType.Int64, configID);

            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    config = ReadConfigDetailValue(dataReader);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetConfigDetails", "ConfigDetailsDAL", ex.Message);
            }


            return config;

        }

        /// <summary>
        /// Gets the configuration details by configuration value.
        /// </summary>
        /// <param name="StrCode">The string code.</param>
        /// <returns></returns>
        public static string GetConfigDetailsByConfigValue(string StrCode)
        {
            string configValue2 = string.Empty;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_ConfigDetail_GetAll");
            db.AddInParameter(dbCommand, "@ConfigValue1", DbType.String, StrCode);
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null)
                    {
                        while (dataReader.Read())
                        {
                            configValue2 = DataParser.GetSafeString(dataReader, "ConfigValue2", string.Empty);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetConfigDetails", "ConfigDetailsDAL", ex.Message);
            }
            return configValue2;
        }

        /// <summary>
        /// Gets the configuration details list by identifier.
        /// </summary>
        /// <param name="configID">The configuration identifier.</param>
        /// <returns></returns>
        public static List<ConfigDetailValues> GetConfigDetailsListById(long configID)
        {
            List<ConfigDetailValues> list = new List<ConfigDetailValues>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            //Database db = DatabaseFactory.CreateDatabase(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_ConfigDetail_GetAll");

            db.AddInParameter(dbCommand, "@ConfigID", DbType.Int64, configID);

            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    while (dataReader.Read())
                    {
                        ConfigDetailValues objInfoDetails = new ConfigDetailValues();
                        objInfoDetails.ConfigValue1 = DataParser.GetSafeString(dataReader, "ConfigValue1", string.Empty);
                        objInfoDetails.ConfigValue2 = DataParser.GetSafeString(dataReader, "ConfigValue2", string.Empty);
                        objInfoDetails.ConfigValue3 = DataParser.GetSafeString(dataReader, "ConfigValue3", string.Empty);
                        objInfoDetails.ConfigValue4 = DataParser.GetSafeString(dataReader, "ConfigValue4", string.Empty);
                        objInfoDetails.ConfigValue5 = DataParser.GetSafeString(dataReader, "ConfigValue5", string.Empty);
                        objInfoDetails.ConfigValue6 = DataParser.GetSafeString(dataReader, "ConfigValue6", string.Empty);
                        list.Add(objInfoDetails);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetConfigDetails", "ConfigDetailsDAL", ex.Message);
            }
            return list;

        }


        /// <summary>
        /// Gets the configuration details by identifier.
        /// </summary>
        /// <param name="configID">The configuration identifier.</param>
        /// <returns></returns>
        public static ConfigDetailValues GetConfigDetailsById(long configID)
        {
            ConfigDetailValues objInfoDetails = new ConfigDetailValues();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            //Database db = DatabaseFactory.CreateDatabase(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_ConfigDetail_GetAll");

            db.AddInParameter(dbCommand, "@ConfigID", DbType.Int64, configID);

            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    objInfoDetails = ReadConfigDetail(dataReader);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetConfigDetails", "ConfigDetailsDAL", ex.Message);
            }
            return objInfoDetails;

        }

        /// <summary>
        /// Gets the configuration details by code.
        /// </summary>
        /// <param name="configcode">The configcode.</param>
        /// <returns></returns>
        public static List<ConfigDetailValues> GetConfigDetailsByCode(string configcode)
        {
            long configID = 0;
            DataSet ds = GetConfigInfoByCode(configcode);
            if (ds != null)
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    configID = (long)ds.Tables[0].Rows[0]["ConfigID"];
                }
            }


            var objInfoDetails = new List<ConfigDetailValues>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            //Database db = DatabaseFactory.CreateDatabase(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_ConfigDetail_GetAll");

            db.AddInParameter(dbCommand, "@ConfigID", DbType.Int64, configID);

            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    objInfoDetails = ReadConfigDetails(dataReader);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetConfigDetails", "ConfigDetailsDAL", ex.Message);
            }
            return objInfoDetails;
        }

        /// <summary>
        /// Reads the configuration detail.
        /// </summary>
        /// <param name="dataReader">The data reader.</param>
        /// <returns></returns>
        internal static ConfigDetailValues ReadConfigDetail(IDataReader dataReader)
        {
            ConfigDetailValues objInfoDetails = new ConfigDetailValues();

            try
            {
                if (dataReader != null)
                {
                    while (dataReader.Read())
                    {
                        objInfoDetails.ConfigValue1 = DataParser.GetSafeString(dataReader, "ConfigValue1", string.Empty);
                        objInfoDetails.ConfigValue2 = DataParser.GetSafeString(dataReader, "ConfigValue2", string.Empty);
                        objInfoDetails.ConfigValue3 = DataParser.GetSafeString(dataReader, "ConfigValue3", string.Empty);
                        objInfoDetails.ConfigValue4 = DataParser.GetSafeString(dataReader, "ConfigValue4", string.Empty);
                        objInfoDetails.ConfigValue5 = DataParser.GetSafeString(dataReader, "ConfigValue5", string.Empty);
                        objInfoDetails.ConfigValue6 = DataParser.GetSafeString(dataReader, "ConfigValue6", string.Empty);

                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ReadConfigDetail", "ConfigDetailsDAL", ex.Message);
            }

            return objInfoDetails;
        }

        /// <summary>
        /// Reads the configuration detail.
        /// </summary>
        /// <param name="dataReader">The data reader.</param>
        /// <returns></returns>
        internal static List<ConfigDetailValues> ReadConfigDetails(IDataReader dataReader)
        {
            var objInfoDetails = new List<ConfigDetailValues>();

            try
            {
                if (dataReader != null)
                {
                    while (dataReader.Read())
                    {
                        var objInfoDetail = new ConfigDetailValues();
                        objInfoDetail.ConfigValue1 = DataParser.GetSafeString(dataReader, "ConfigValue1", string.Empty);
                        objInfoDetail.ConfigValue2 = DataParser.GetSafeString(dataReader, "ConfigValue2", string.Empty);
                        objInfoDetail.ConfigValue3 = DataParser.GetSafeString(dataReader, "ConfigValue3", string.Empty);
                        objInfoDetail.ConfigValue4 = DataParser.GetSafeString(dataReader, "ConfigValue4", string.Empty);
                        objInfoDetail.ConfigValue5 = DataParser.GetSafeString(dataReader, "ConfigValue5", string.Empty);
                        objInfoDetail.ConfigValue6 = DataParser.GetSafeString(dataReader, "ConfigValue6", string.Empty);
                        objInfoDetails.Add(objInfoDetail);

                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ReadConfigDetails", "ConfigDetailsDAL", ex.Message);
            }

            return objInfoDetails;
        }


        /// <summary>
        /// Reads the configuration detail value by code.
        /// </summary>
        /// <param name="dataReader">The data reader.</param>
        /// <param name="StrCode">The string code.</param>
        /// <returns></returns>
        internal static string ReadConfigDetailValueByCode(IDataReader dataReader, string StrCode)
        {


            string strConfigDetailval = string.Empty;

            try
            {
                if (dataReader != null)
                {
                    while (dataReader.Read())
                    {
                        string strConfigValue1 = DataParser.GetSafeString(dataReader, "ConfigValue1", string.Empty);

                        if (string.IsNullOrEmpty(strConfigValue1) == false)
                        {
                            if (strConfigValue1.ToUpper() == StrCode.ToUpper())
                            {
                                strConfigDetailval = DataParser.GetSafeString(dataReader, "ConfigValue2", string.Empty);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ReadConfigDetailValueByCode", "ConfigDetailsDAL", ex.Message);
            }
            return strConfigDetailval;

        }

        /// <summary>
        /// Reads the configuration detail value.
        /// </summary>
        /// <param name="dataReader">The data reader.</param>
        /// <returns></returns>
        internal static string ReadConfigDetailValue(IDataReader dataReader)
        {


            string strConfigDetailval = string.Empty;

            try
            {
                if (dataReader != null)
                {
                    while (dataReader.Read())
                    {
                        string strConfigValue1 = DataParser.GetSafeString(dataReader, "ConfigValue1", string.Empty);

                        if (string.IsNullOrEmpty(strConfigValue1) == false)
                        {
                            if (strConfigValue1.ToUpper() == "DAPDELETE")
                            {
                                strConfigDetailval = DataParser.GetSafeString(dataReader, "ConfigValue2", string.Empty);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ReadConfigDetailValue", "ConfigDetailsDAL", ex.Message);
            }
            return strConfigDetailval;

        }
        //new

        #region Get Config ID
        /// <summary>
        /// Gets the configuration identifier.
        /// </summary>
        /// <returns></returns>
        public static DataSet GetConfigID()
        {
            DataSet dsConfigID = new DataSet();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
                DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_GetParentConfigID");
                dsConfigID = db.ExecuteDataSet(dbCommand);
                db.ExecuteReader(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetConfigID", "ConfigDetailsDAL", ex.Message);
            }
            return dsConfigID;

        }
        #endregion

        #region READER TO LIST
        /// <summary>
        /// Readers to list.
        /// </summary>
        /// <param name="dataReader">The data reader.</param>
        /// <returns></returns>
        internal static ConfigInfo ReaderToList(IDataReader dataReader)
        {
            ConfigInfo objInfo = new ConfigInfo();

            try
            {
                if (dataReader != null)
                {
                    while (dataReader.Read())
                    {
                        string strConfigCode = DataParser.GetSafeString(dataReader, "ConfigCode", string.Empty);

                        if (string.IsNullOrEmpty(strConfigCode) == false)
                        {
                            if (strConfigCode.ToUpper() == "APPTIMEOUT")
                            {
                                string appTimeOutInterval = DataParser.GetSafeString(dataReader, "ConfigValue1", string.Empty);
                                objInfo.AppTimeOut = Convert.ToInt32(appTimeOutInterval);
                            }
                            if (strConfigCode.ToUpper() == "PWDEXPNOTIFYPERIOD")
                            {
                                string pwdExpNotifyPeriod = DataParser.GetSafeString(dataReader, "ConfigValue1", string.Empty);
                                objInfo.PwdExpNotifyPeriod = Convert.ToInt32(pwdExpNotifyPeriod);
                            }
                            if (strConfigCode.ToUpper() == "MSGEXPPERIOD")
                            {
                                string MSGEXPPERIOD = DataParser.GetSafeString(dataReader, "ConfigValue1", string.Empty);
                                objInfo.MSGEXPPERIOD = Convert.ToInt32(MSGEXPPERIOD);
                            }
                            if (strConfigCode.ToUpper() == "PIN_ENCRYPTION_KEY")
                            {
                                string ENCRYPTIONKEY = DataParser.GetSafeString(dataReader, "ConfigValue1", string.Empty);
                                objInfo.EncryptionKey = ENCRYPTIONKEY;
                            }
                            if (strConfigCode.ToUpper() == "CACHEREFRESHTIME")
                            {
                                string CacheRefreshTime = DataParser.GetSafeString(dataReader, "ConfigValue1", string.Empty);
                                objInfo.CacheRefreshTime = Convert.ToInt32(CacheRefreshTime);
                            }
                            if (strConfigCode.ToUpper() == "MERGEINQUIRYDURATION")
                            {
                                string mergeinquiryduration = DataParser.GetSafeString(dataReader, "ConfigValue1", string.Empty);
                                objInfo.MERGEINQUIRYDURATION = Convert.ToInt32(mergeinquiryduration);
                            }
                            if (strConfigCode.ToUpper() == "REPORTSERVER")
                            {
                                string ReportServer = DataParser.GetSafeString(dataReader, "ConfigValue1", string.Empty);
                                objInfo.ReportServer = Convert.ToString(ReportServer);
                                objInfo.ReportServerId = DataParser.GetSafeLong(dataReader, "ConfigID", 0);
                            }
                            if (strConfigCode.ToUpper() == "DOORMAN_CONFIG")
                            {
                                objInfo.DOORMAN_CONFIG_ID = DataParser.GetSafeLong(dataReader, "ConfigID", 0);
                            }
                            if (strConfigCode.ToUpper() == "DAPDELETEPROPERTYID")
                            {
                                string DapDeletePropertyId = DataParser.GetSafeString(dataReader, "ConfigValue1", string.Empty);
                                objInfo.DapDeletePropertyId = Convert.ToInt32(DapDeletePropertyId);
                            }
                            if (strConfigCode.ToUpper() == "CONNTIMEOUT")
                            {
                                long CONNTIMEOUT = DataParser.GetSafeLong(dataReader, "ConfigID", 0);
                                objInfo.CONNTIMEOUT = CONNTIMEOUT;
                            }

                            if (strConfigCode.ToUpper() == "PRINTCARDLIMITEXCEED")
                            {
                                long _lnPrintCardLimitExceed = DataParser.GetSafeLong(dataReader, "ConfigID", 0);
                                objInfo.PRINTCARDLIMITEXCEED = _lnPrintCardLimitExceed;
                            }

                            if (strConfigCode.ToUpper() == "SOFTMESSAGES")
                            {
                                long _lnSoftMsgID = DataParser.GetSafeLong(dataReader, "ConfigID", 0);
                                objInfo.SOFTMESSAGEID = _lnSoftMsgID;
                            }

                            if (strConfigCode.ToUpper() == "MERGESCREENTIMER")
                            {
                                string MERGESCREENEXPIRETIME = DataParser.GetSafeString(dataReader, "ConfigValue1", string.Empty);
                                objInfo.MERGESCREENEXPIRETIME = Convert.ToInt32(MERGESCREENEXPIRETIME);
                            }

                            if (strConfigCode.ToUpper() == "LAWS_ENGINE_TOTAL_PLAYERMOD")
                            {
                                string PATRONLOGIX_ENGINE_PLAYERMOD = DataParser.GetSafeString(dataReader, "ConfigValue1", string.Empty);
                                objInfo.PATRONLOGIX_ENGINE_PLAYERMOD = Convert.ToInt32(PATRONLOGIX_ENGINE_PLAYERMOD);
                            }
                            if (strConfigCode.ToUpper() == "PINCHANGEVERIFY")
                            {
                                string PINVERIFY = DataParser.GetSafeString(dataReader, "ConfigValue1", string.Empty);
                                objInfo.PINVERIFY = Convert.ToInt32(PINVERIFY);
                            }
                            if (strConfigCode.ToUpper() == "FLEXACTIVE")
                            {
                                string REWARDSACTIVE = DataParser.GetSafeString(dataReader, "ConfigValue1", string.Empty);
                                objInfo.REWARDSACTIVE = Convert.ToString(REWARDSACTIVE);
                            }
                            if (strConfigCode.ToUpper() == "SINGLEPROPERTYMODE")
                            {
                                string one = DataParser.GetSafeString(dataReader, "ConfigValue1", string.Empty);
                                objInfo.SinglePropertyMode = (one == "Y");
                            }
                            if (strConfigCode.ToUpper() == "UNIVERSALMERGEONLY")
                            {
                                string UniversalMergeOnly = DataParser.GetSafeString(dataReader, "ConfigValue1", string.Empty);
                                objInfo.UniversalMergeOnly = (UniversalMergeOnly.ToUpper() == "Y");
                            }
                            if (strConfigCode.ToUpper() == "RETRIEVECOMPBALANCELOCALLY")
                            {
                                string RetrieveCompBalanceLocally = DataParser.GetSafeString(dataReader, "ConfigValue1", string.Empty);
                                objInfo.RetrieveCompBalanceLocally = (RetrieveCompBalanceLocally.ToUpper() == "Y");
                            }
                            if (strConfigCode.ToUpper() == "CORPPROP")
                            {
                                string one = DataParser.GetSafeString(dataReader, "ConfigValue1", string.Empty);
                                objInfo.CorpProp = one;
                            }
                            if (strConfigCode.ToUpper() == "BUCKETVIEWTIER")
                            {
                                long bucketViewTierId = DataParser.GetSafeLong(dataReader, "ConfigID", 0);
                                objInfo.BucketViewTierId = bucketViewTierId;
                            }
                            if (strConfigCode.ToUpper() == "TIERDISPLAYNAME")
                            {
                                string one = DataParser.GetSafeString(dataReader, "ConfigValue1", string.Empty);
                                objInfo.TierDisplayName = one;
                            }
                            if (strConfigCode.ToUpper() == "WEBAPPDASHBOARDPIECHART")
                            {
                                long _webAppDashboardPieChartId = DataParser.GetSafeLong(dataReader, "ConfigID", 0);
                                objInfo.WebAppDashboardPieChartId = _webAppDashboardPieChartId;
                            }
                            if (strConfigCode.ToUpper() == "MINIMUMAGE")
                            {
                                int minimumAge = Convert.ToInt16(DataParser.GetSafeString(dataReader, "ConfigValue1", "0"));
                                objInfo.MinimumAge = minimumAge;
                            }
                            if (strConfigCode.ToUpper() == "DEFAULTCOMMENTEXPIRATION")
                            {
                                string expirationDaysString = DataParser.GetSafeString(dataReader, "ConfigValue1", "365");
                                int expirationDays = Int32.TryParse(expirationDaysString, out expirationDays) ? expirationDays : 365;
                                objInfo.DefaultCommentExpirationDays = expirationDays;
                                objInfo.DefaultCommentExpirationDaysSet = true;
                            }
                            if (strConfigCode.ToUpper() == "UNIVERSALDAP")
                            {
                                string UNIVERSALDAP = DataParser.GetSafeString(dataReader, "ConfigValue1", string.Empty);
                                objInfo.UNIVERSALDAP = UNIVERSALDAP;
                            }
                            if (strConfigCode.ToUpper() == "NINEDIGITPLAYERID")
                            {
                                string NineDigitPlayerId = DataParser.GetSafeString(dataReader, "ConfigValue1", string.Empty);
                                objInfo.NineDigitPlayerId = (NineDigitPlayerId == "Y");
                            }
                            if (strConfigCode.ToUpper() == "EXTERNAL_BALANCE_ACTIVE")
                            {
                                string EXTERNALBALANCEACTIVE = DataParser.GetSafeString(dataReader, "ConfigValue1", string.Empty);
                                objInfo.EXTERNAL_BALANCE_ACTIVE = (EXTERNALBALANCEACTIVE == "Y");
                            }
                            if (strConfigCode.ToUpper() == "ISBCOPACKAGEENABLED")
                            {
                                string IsBCOPackageEnabled = DataParser.GetSafeString(dataReader, "ConfigValue1", string.Empty);
                                objInfo.IsBCOPackageEnabled = (IsBCOPackageEnabled == "Y");
                            }
                            if (strConfigCode.ToUpper() == "PLAYERNAMELENGTH")
                            {
                                string playerFirstNameMaxLenght = DataParser.GetSafeString(dataReader, "ConfigValue1", string.Empty);
                                string playerLastNameMaxLenght = DataParser.GetSafeString(dataReader, "ConfigValue2", string.Empty);
                                objInfo.PlayerFirstNameMaxLength = Convert.ToInt32(playerFirstNameMaxLenght);
                                objInfo.PlayerLastNameMaxLength = Convert.ToInt32(playerLastNameMaxLenght);
                            }
                            if (strConfigCode.ToUpper() == "ISENCORESEARCHENABLED")
                            {
                                string IsEncoreSearchEnabled = DataParser.GetSafeString(dataReader, "ConfigValue1", string.Empty);
                                objInfo.IsEncoreSearchEnabled = (IsEncoreSearchEnabled == "Y");
                            }
                            if (strConfigCode.ToUpper() == "CUSTOM_CONTENT_SECURITY")
                            {
                                string Is_Custom_Content_Security = DataParser.GetSafeString(dataReader, "ConfigValue1", string.Empty);
                                objInfo.CustomContentSecurity = (Is_Custom_Content_Security == "Y");
                            }

                            if (strConfigCode.ToUpper() == "ACCOUNT_DIGIT_CONVERSION")
                            {
                                string is_Account_Digit_Conversion = DataParser.GetSafeString(dataReader, "ConfigValue1", string.Empty);
                                objInfo.IsAccountDigitConversion = (is_Account_Digit_Conversion == "Y");
                            }
                            if (strConfigCode.ToUpper() == "ENFORCEFOREIGNLOGIN")
                            {
                                string Is_EnforceForeignLogin_Active = DataParser.GetSafeString(dataReader, "ConfigValue1", string.Empty);
                                objInfo.EnforceForeignLogin = (Is_EnforceForeignLogin_Active == "Y");
                            }
                            if (strConfigCode.ToUpper() == "RESTRICTTRANSACTION")
                            {
                                string Is_RestrictTransaction_Active = DataParser.GetSafeString(dataReader, "ConfigValue1", string.Empty);
                                objInfo.RestrictTransaction = (Is_RestrictTransaction_Active == "Y");
                            }
                            if (strConfigCode.ToUpper() == "BADPINVALIDATELIMIT")
                            {
                                string BAD_PIN_VALIDATE = DataParser.GetSafeString(dataReader, "ConfigValue1", string.Empty);
                                objInfo.BadPinLimitValidate = Convert.ToInt32(BAD_PIN_VALIDATE);
                            }
                            if (strConfigCode.Equals("TodaysTierPoint", StringComparison.InvariantCultureIgnoreCase))
                            {
                                objInfo.TodaysTierPoint = DataParser.GetSafeString(dataReader, "ConfigValue1", string.Empty);
                                string todaysTierPointEnabled = DataParser.GetSafeString(dataReader, "ConfigValue2", string.Empty);
                                int.TryParse(todaysTierPointEnabled, out int value);
                                objInfo.TodaysTierPointEnables = (value.Equals(1)) ? true : false;
                            }
                            if (strConfigCode.ToUpper() == "DECIMALSCALINGVALUE")
                            {
                                string decimalScalingValue = DataParser.GetSafeString(dataReader, "ConfigValue1", "4");
                                objInfo.DecimalScalingValue = Convert.ToInt32(decimalScalingValue);
                            }
                            if (strConfigCode.Equals("USEGAMINGDATE", StringComparison.InvariantCultureIgnoreCase))
                            {
                                string useGamingDate = DataParser.GetSafeString(dataReader, "ConfigValue1", string.Empty);
                                objInfo.UseGamingDateForTrips = useGamingDate.Equals("Y");
                            }
                            if (strConfigCode.Equals("BatchSizeGroupPatronUpload", StringComparison.InvariantCultureIgnoreCase))
                            {
                                string batchSizeValue = DataParser.GetSafeString(dataReader, "ConfigValue1", string.Empty);
                                objInfo.BatchSizeGroupPatronUpload = Convert.ToInt32(batchSizeValue);
                            }

                            if (strConfigCode.ToUpper() == "DISPLAYCAPTUREIDIMAGE")
                            {
                                string IsDisplayCaptureIdImage = DataParser.GetSafeString(dataReader, "ConfigValue1", string.Empty);
                                objInfo.DisplayCaptureIdImage = IsDisplayCaptureIdImage.Equals("Y", StringComparison.InvariantCultureIgnoreCase);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ReaderToList", "ConfigDetailsDAL", ex.Message);
            }
            return objInfo;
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
        public void insertConfig(string configCode, string configDescription, string configValue1, string configValue2, bool groupFlag, string groupDictionary, string updatedBy)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_Config_Ins");


            if (string.IsNullOrEmpty(configCode) == false)
            {
                db.AddInParameter(dbCommand, "@ConfigCode", DbType.String, configCode);
            }
            if (string.IsNullOrEmpty(configDescription) == false)
            {
                db.AddInParameter(dbCommand, "@ConfigDescription", DbType.String, configDescription);
            }
            if (string.IsNullOrEmpty(configValue1) == false)
            {
                db.AddInParameter(dbCommand, "@ConfigValue1", DbType.String, configValue1);
            }
            if (string.IsNullOrEmpty(configValue2) == false)
            {
                db.AddInParameter(dbCommand, "@ConfigValue2", DbType.String, configValue2);
            }
            db.AddInParameter(dbCommand, "@GroupFlag", DbType.Boolean, groupFlag);

            if (string.IsNullOrEmpty(groupDictionary) == false)
            {
                db.AddInParameter(dbCommand, "@GroupDictionary", DbType.String, groupDictionary);
            }
            if (string.IsNullOrEmpty(updatedBy) == false)
            {
                db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, updatedBy);
            }
            //db.AddInParameter(dbCommand, "@ActiveFlag", DbType.Byte, 1);
            try
            {
                db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertConfigFn", "ConfigDetailsDAL", ex.Message);
            }

        }
        /// <summary>
        /// Inserts the configuration details.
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
        public void InsertConfigDetails(long configID, bool activeFlag, string configValue1, string configValue2, string configValue3, string configValue4, string configValue5, string configValue6, string createdBy, string updatedBy)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_ConfigDetail_Ins");

            db.AddInParameter(dbCommand, "@ConfigID", DbType.Int32, configID);
            db.AddInParameter(dbCommand, "@ActiveFlag", DbType.Boolean, activeFlag);

            if (string.IsNullOrEmpty(configValue1) == false)
            {
                db.AddInParameter(dbCommand, "@ConfigValue1", DbType.String, configValue1);
            }
            if (string.IsNullOrEmpty(configValue2) == false)
            {
                db.AddInParameter(dbCommand, "@ConfigValue2", DbType.String, configValue2);
            }
            if (string.IsNullOrEmpty(configValue3) == false)
            {
                db.AddInParameter(dbCommand, "@ConfigValue3", DbType.String, configValue3);
            }
            if (string.IsNullOrEmpty(configValue4) == false)
            {
                db.AddInParameter(dbCommand, "@ConfigValue4", DbType.String, configValue4);
            }

            if (string.IsNullOrEmpty(configValue5) == false)
            {
                db.AddInParameter(dbCommand, "@ConfigValue5", DbType.String, configValue5);
            }
            if (string.IsNullOrEmpty(configValue6) == false)
            {
                db.AddInParameter(dbCommand, "@ConfigValue6", DbType.String, configValue6);
            }
            if (string.IsNullOrEmpty(createdBy) == false)
            {
                db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, createdBy);
            }

            if (string.IsNullOrEmpty(updatedBy) == false)
            {
                db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, updatedBy);
            }
            try
            {
                db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertConfigDetailsFn", "ConfigDetailsDAL", ex.Message);
            }


        }
        #endregion

        #region UPDATE CONFIG AND CONFIG DETAIL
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
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_Config_Upd");
            db.AddInParameter(dbCommand, "@ConfigID", DbType.Int32, configID);
            if (string.IsNullOrEmpty(configCode) == false)
            {
                db.AddInParameter(dbCommand, "@ConfigCode", DbType.String, configCode);
            }
            if (string.IsNullOrEmpty(configDescription) == false)
            {
                db.AddInParameter(dbCommand, "@ConfigDescription", DbType.String, configDescription);
            }
            if (string.IsNullOrEmpty(configValue1) == false)
            {
                db.AddInParameter(dbCommand, "@ConfigValue1", DbType.String, configValue1);
            }
            if (string.IsNullOrEmpty(configValue2) == false)
            {
                db.AddInParameter(dbCommand, "@ConfigValue2", DbType.String, configValue2);
            }
            db.AddInParameter(dbCommand, "@GroupFlag", DbType.Boolean, groupFlag);

            if (string.IsNullOrEmpty(groupDictionary) == false)
            {
                db.AddInParameter(dbCommand, "@GroupDictionary", DbType.String, groupDictionary);
            }
            //db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, updatedDate);

            if (string.IsNullOrEmpty(updatedBy) == false)
            {
                db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, updatedBy);
            }
            try
            {
                db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateConfig", "ConfigDetailsDAL", ex.Message);
            }


        }
        /// <summary>
        /// Updates the configuration details.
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
        public void UpdateConfigDetails(long configDetailId, long configID, bool activeFlag, string configValue1, string configValue2, string configValue3, string configValue4, string configValue5, string configValue6, string updatedBy)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_ConfigDetail_Upd");
            db.AddInParameter(dbCommand, "@ConfigDetailID", DbType.Int64, configDetailId);
            db.AddInParameter(dbCommand, "@ConfigID", DbType.Int64, configID);
            db.AddInParameter(dbCommand, "@ActiveFlag", DbType.Boolean, activeFlag);

            if (string.IsNullOrEmpty(configValue1) == false)
            {
                db.AddInParameter(dbCommand, "@ConfigValue1", DbType.String, configValue1);
            }
            if (string.IsNullOrEmpty(configValue2) == false)
            {
                db.AddInParameter(dbCommand, "@ConfigValue2", DbType.String, configValue2);
            }
            if (string.IsNullOrEmpty(configValue3) == false)
            {
                db.AddInParameter(dbCommand, "@ConfigValue3", DbType.String, configValue3);
            }
            if (string.IsNullOrEmpty(configValue4) == false)
            {
                db.AddInParameter(dbCommand, "@ConfigValue4", DbType.String, configValue4);
            }

            if (string.IsNullOrEmpty(configValue5) == false)
            {
                db.AddInParameter(dbCommand, "@ConfigValue5", DbType.String, configValue5);
            }
            if (string.IsNullOrEmpty(configValue6) == false)
            {
                db.AddInParameter(dbCommand, "@ConfigValue6", DbType.String, configValue6);
            }
            //db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, updatedDate);

            if (string.IsNullOrEmpty(updatedBy) == false)
            {
                db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, updatedBy);
            }
            try
            {
                db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateConfigDetails", "ConfigDetailsDAL", ex.Message);
            }


        }
        #endregion

        #region DELETE CONFIG AND CONFIG DETAIL
        /// <summary>
        /// Deletes the configuration.
        /// </summary>
        /// <param name="ConfigId">The configuration identifier.</param>
        /// <returns></returns>
        public bool DeleteConfig(long ConfigId)
        {
            int ret = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_Config_Del");
            db.AddInParameter(dbCommand, "@ConfigID", DbType.Int32, ConfigId);
            try
            {
                ret = db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("DeleteConfig", "ConfigDetailsDAL", ex.Message);
            }

            return (ret > 0);
        }

        /// <summary>
        /// Deletes the configuration details.
        /// </summary>
        /// <param name="ConfigDetailId">The configuration detail identifier.</param>
        /// <returns></returns>
        public bool DeleteConfigDetails(long ConfigDetailId)
        {
            int ret = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_ConfigDetail_Del");
            db.AddInParameter(dbCommand, "@ConfigDetailID", DbType.Int32, ConfigDetailId);
            try
            {
                ret = db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("DeleteConfigDetails", "ConfigDetailsDAL", ex.Message);
            }

            return (ret > 0);
        }

        #endregion

        #region GET CONFIG PROPERTY DETAILS

        /// <summary>
        /// Gets the configuration property details.
        /// </summary>
        /// <param name="PropertyID">The property identifier.</param>
        /// <returns></returns>
        public static ConfigInfo GetConfigPropertyDetails(long PropertyID)
        {
            ConfigInfo objInfo = null;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);

            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_ConfigPropDetail_GetAll");

            db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, PropertyID);

            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    objInfo = ReadConfigPropertyDetail(dataReader);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetConfigPropertyDetails", "ConfigDetailsDAL", ex.Message);
            }


            return objInfo;

        }

        /// <summary>
        /// Reads the configuration property detail.
        /// </summary>
        /// <param name="dataReader">The data reader.</param>
        /// <returns></returns>
        internal static ConfigInfo ReadConfigPropertyDetail(IDataReader dataReader)
        {
            ConfigInfo objInfo = new ConfigInfo();

            try
            {
                if (dataReader != null)
                {
                    while (dataReader.Read())
                    {
                        string strConfigCode = DataParser.GetSafeString(dataReader, "ConfigValue1", string.Empty);

                        if (string.IsNullOrEmpty(strConfigCode) == false)
                        {
                            if (strConfigCode.ToUpper() == "APPTIMEOUT")
                            {
                                string appTimeOutInterval = DataParser.GetSafeString(dataReader, "ConfigValue2", string.Empty);
                                if (appTimeOutInterval != string.Empty)
                                    objInfo.AppTimeOut = Convert.ToInt32(appTimeOutInterval);
                            }
                            if (strConfigCode.ToUpper() == "PWDEXPNOTIFYPERIOD")
                            {
                                string pwdExpNotifyPeriod = DataParser.GetSafeString(dataReader, "ConfigValue2", string.Empty);
                                if (pwdExpNotifyPeriod != string.Empty)
                                    objInfo.PwdExpNotifyPeriod = Convert.ToInt32(pwdExpNotifyPeriod);
                            }
                            if (strConfigCode.ToUpper() == "MSGEXPPERIOD")
                            {
                                string MSGEXPPERIOD = DataParser.GetSafeString(dataReader, "ConfigValue2", string.Empty);
                                if (MSGEXPPERIOD != string.Empty)
                                    objInfo.MSGEXPPERIOD = Convert.ToInt32(MSGEXPPERIOD);
                            }
                            if (strConfigCode.ToUpper() == "PRINTCARDLIMITEXCEED")
                            {
                                long _lnPrintCardLimitExceed = DataParser.GetSafeLong(dataReader, "ConfigValue2", 0);
                                if (_lnPrintCardLimitExceed != 0)
                                    objInfo.PRINTCARDLIMITEXCEED = _lnPrintCardLimitExceed;
                            }
                            if (strConfigCode.ToUpper() == "CARDPRINTTEMPLATE")
                            {
                                string CARDPRINTTEMPLATE = DataParser.GetSafeString(dataReader, "ConfigValue2", string.Empty);
                                if (CARDPRINTTEMPLATE != string.Empty)
                                    objInfo.CARDPRINTTEMPLATE = Convert.ToString(CARDPRINTTEMPLATE);
                            }
                            if (strConfigCode.ToUpper() == "GAMINGTAX")
                            {
                                string gamingTax = DataParser.GetSafeString(dataReader, "ConfigValue2", string.Empty);
                                if (!string.IsNullOrEmpty(gamingTax))
                                    objInfo.GAMINGTAX = gamingTax;
                            }
                            if (strConfigCode.ToUpper() == "HYBRID_CMS_PROPERTY")
                            {
                                objInfo.HYBRID_CMS_PROPERTY = string.Empty;
                                bool isActive = DataParser.GetSafeBool(dataReader, "ActiveFlag", false);
                                if (isActive)
                                {
                                    string hybridCmsProperty = DataParser.GetSafeString(dataReader, "ConfigValue2", string.Empty);
                                    if (!string.IsNullOrEmpty(hybridCmsProperty))
                                    {
                                        objInfo.HYBRID_CMS_PROPERTY = hybridCmsProperty;
                                    }
                                }
                            }
                            if (strConfigCode.ToUpper() == "DIGIT_CONVERSION_PROPERTY")
                            {
                                objInfo.DIGIT_CONVERSION_PROPERTY = string.Empty;
                                bool isActive = DataParser.GetSafeBool(dataReader, "ActiveFlag", false);
                                if (isActive)
                                {
                                    string digitConversionProperty = DataParser.GetSafeString(dataReader, "ConfigValue2", string.Empty);
                                    if (!string.IsNullOrEmpty(digitConversionProperty))
                                    {
                                        objInfo.DIGIT_CONVERSION_PROPERTY = digitConversionProperty;
                                    }
                                }
                            }

                        }

                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ReadConfigPropertyDetail", "ConfigDetailsDAL", ex.Message);
            }

            return objInfo;
        }



        #endregion

        #region GET CONFIG DISPLAY NAME

        /// <summary>
        /// Gets the display name of the configuration.
        /// </summary>
        /// <returns></returns>
        public static ConfigDisplayName GetConfigDisplayName()
        {
            ConfigDisplayName one = new ConfigDisplayName()
            {
                DisplayNameTierPoints = "Tier Points",
                DisplayNameCashbackPoints = "Points",
                DisplayNameComps = "Comps",
                DisplayNameGift = "GiftPoints",
                DisplayNameBucket = "Bucket",
                NumberFormatTierPoints = "{0:N0}",
                NumberFormatComps = "{0:C}",
                NumberFormatCashbackPoints = "{0:C}",
                NumberFormatChoiceCredits = "{0:N0}"
            };
            one.NumberFormatCashbackPoints = NumberFormatterUtil.NumberFormatString(presentation, roundType, precision); // For Chumash Hardcoded
            return one;
        }
        #endregion

    }
}
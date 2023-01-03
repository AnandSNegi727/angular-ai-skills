using System;
using System.Data;
using System.Data.Common;
using BalanceLookupWidget.Common;
using BalanceLookupWidget.Entity;
using BalanceLookupWidget.Logging;
using Microsoft.Practices.EnterpriseLibrary.Data;

namespace BalanceLookupWidget.DAL
{
    /// <summary>
    /// Configuration Data Access Layer
    /// </summary>
    public static class ConfigDal
    {
        /// <summary>
        /// Get configuration by ConfigCode
        /// </summary>
        /// <param name="strConfigCode"></param>
        /// <returns></returns>
        public static ConfigInfo Get(string strConfigCode)
        {
            ConfigInfo objInfo = null;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(Constants.HaLoCoreDb);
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
                LoggingManager.LogEvent(LogLevel.Error, ex);
            }
            return objInfo;
        }       

        /// <summary>
        /// Load config details from reader with safe data validation
        /// </summary>
        /// <param name="dataReader"></param>
        /// <returns></returns>
        private static ConfigInfo ReaderToList(IDataReader dataReader)
        {
            var objInfo = new ConfigInfo();
            try
            {
                if (dataReader != null)
                {
                    while (dataReader.Read())
                    {
                        string strConfigCode = dataReader.ToString("ConfigCode", string.Empty);

                        if (strConfigCode.ToUpper() == "PIN_ENCRYPTION_KEY")
                        {
                            objInfo.ConfigValue1 = dataReader.ToString("ConfigValue1", string.Empty);
                        }
                        if (strConfigCode.ToUpper() == "OFFER_REDEEM_WIDGET_HOTKEY")
                        {
                            objInfo.ConfigValue1 = dataReader.ToString("ConfigValue1", string.Empty);
                            objInfo.ConfigValue2 = dataReader.ToString("ConfigValue2", string.Empty);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.LogEvent(LogLevel.Error, ex);
            }
            return objInfo;
        }
    }
}
using System;
using GiftPointsRedemptionClient.Entities;
using ATI.Loyalty.Common.Authentication;
using Microsoft.Practices.EnterpriseLibrary.Data;
using GiftPointsRedemptionClient.Common;
using System.Data.Common;
using System.Data;
using ATI.Loyalty.Common.Shared;

namespace GiftPointsRedemptionClient.DAL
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
            Database db = factory.Create(GlobalConstants.OasisLoyaltyDB);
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
                ErrorLoggerDal.ErrorLog("Get", "GiftPointsRedemptionClient.ConfigDAL", ex.Message);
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
                        string strConfigCode = DataParser.GetSafeString(dataReader, "ConfigCode", string.Empty);

                        if (strConfigCode.ToUpper() == "PIN_ENCRYPTION_KEY" || strConfigCode.ToUpper() == "BADPINVALIDATELIMIT" || strConfigCode.ToUpper() == "LAWS_ENGINE_TOTAL_PLAYERMOD")
                        {
                            objInfo.ConfigValue1  = DataParser.GetSafeString(dataReader, "ConfigValue1", string.Empty);                            
                        }                       
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("ReaderToList", "GiftPointsRedemptionClient.ConfigDAL", ex.Message);
            }
            return objInfo;
        }
    }
}
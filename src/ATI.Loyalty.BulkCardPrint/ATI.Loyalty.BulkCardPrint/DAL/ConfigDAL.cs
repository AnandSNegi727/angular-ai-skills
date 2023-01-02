using System;
using System.Collections.Generic;
using BulkCardPrint.Entities;
using Microsoft.Practices.EnterpriseLibrary.Data;
using BulkCardPrint.Common;
using System.Data.Common;
using System.Data;
using ATI.Loyalty.Common.Authentication;
using System.Reflection;

namespace BulkCardPrint.DAL
{
    public class ConfigDAL
    {
        public static string GetConfigValue(string strConfigCode)
        {
            string configValue = string.Empty;

            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(Constants.LoyaltyDb);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_Config_Get");

            if (string.IsNullOrEmpty(strConfigCode) == false)
            {
                db.AddInParameter(dbCommand, "@ConfigCode", DbType.String, strConfigCode);
            }
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    while (dataReader.Read())
                    {
                        configValue = DataParser.GetSafeString(dataReader, "ConfigValue1", "");
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, "GetConfigValue.ConfigDAL", ex.Message);
            }
            return configValue;
        }

        public static bool GetSpyderConfig(out string spyderServiceUrl)
        {
            spyderServiceUrl = string.Empty;
            bool isSpyderEnabled = false;

            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(Constants.LoyaltyDb);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_Config_Get");

            db.AddInParameter(dbCommand, "@ConfigCode", DbType.String, "SpyderService");
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    while (dataReader.Read())
                    {
                        isSpyderEnabled = DataParser.GetSafeString(dataReader, "ConfigValue1", "") == "Y" ? true : false;
                        spyderServiceUrl = DataParser.GetSafeString(dataReader, "ConfigValue2", ""); 
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, "GetConfigValue.ConfigDAL", ex.Message);
            }
            return isSpyderEnabled;
        }


        public static ConfigInfo Get(string strConfigCode)
        {
            var objInfo = new ConfigInfo();

            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(Constants.LoyaltyDb);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_Config_Get");

            if (string.IsNullOrEmpty(strConfigCode) == false)
            {
                db.AddInParameter(dbCommand, "@ConfigCode", DbType.String, strConfigCode);
            }
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    while (dataReader.Read())
                    {
                        objInfo.ConfigId = DataParser.GetSafeLong(dataReader, "ConfigId", 0);
                    }
                }

                dbCommand = db.GetStoredProcCommand("USP_UC_X_ConfigDetail_GetAll");
                if (string.IsNullOrEmpty(strConfigCode) == false)
                {
                    db.AddInParameter(dbCommand, "@ConfigId", DbType.String, objInfo.ConfigId);
                }
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    while (dataReader.Read())
                    {
                        strConfigCode = DataParser.GetSafeString(dataReader, "ConfigValue1", string.Empty);

                        string value;
                        if (strConfigCode.ToUpper() == "PATRON_FNAME")
                        {
                            value = DataParser.GetSafeString(dataReader, "ConfigValue2", string.Empty);
                            objInfo.FirstName = value;
                            objInfo.FirstNameConfigDetailId = DataParser.GetSafeLong(dataReader, "ConfigDetailId", 0);
                        }

                        if (strConfigCode.ToUpper() == "PATRON_LNAME")
                        {
                            value = DataParser.GetSafeString(dataReader, "ConfigValue2", string.Empty);
                            objInfo.LastName = value;
                            objInfo.LastNameConfigDetailId = DataParser.GetSafeLong(dataReader, "ConfigDetailId", 0);
                        }

                        if (strConfigCode.ToUpper() == "PATRON_ADDRESS")
                        {
                            value = DataParser.GetSafeString(dataReader, "ConfigValue2", string.Empty);
                            objInfo.Address = value;
                            objInfo.AddressConfigDetailId = DataParser.GetSafeLong(dataReader, "ConfigDetailId", 0);
                        }

                        if (strConfigCode.ToUpper() == "PATRON_CITY")
                        {
                            value = DataParser.GetSafeString(dataReader, "ConfigValue2", string.Empty);
                            objInfo.City = value;
                            objInfo.CityConfigDetailId = DataParser.GetSafeLong(dataReader, "ConfigDetailId", 0);
                        }

                        if (strConfigCode.ToUpper() == "PATRON_STATE")
                        {
                            value = DataParser.GetSafeString(dataReader, "ConfigValue2", string.Empty);
                            objInfo.State = value;
                            objInfo.StateConfigDetailId = DataParser.GetSafeLong(dataReader, "ConfigDetailId", 0);
                        }

                        if (strConfigCode.ToUpper() == "PATRON_ZIPCODE")
                        {
                            value = DataParser.GetSafeString(dataReader, "ConfigValue2", string.Empty);
                            objInfo.ZipCode = value;
                            objInfo.ZipCodeConfigDetailId = DataParser.GetSafeLong(dataReader, "ConfigDetailId", 0);
                        }

                        if (strConfigCode.ToUpper() == "PATRON_DOB")
                        {
                            value = DataParser.GetSafeString(dataReader, "ConfigValue2", string.Empty);
                            objInfo.DOB = DateTime.Parse(value);
                            objInfo.DOBConfigDetailId = DataParser.GetSafeLong(dataReader, "ConfigDetailId", 0);
                        }

                        if (strConfigCode.ToUpper() == "CARDBATCH_MAX_PRINT")
                        {
                            value = DataParser.GetSafeString(dataReader, "ConfigValue2", string.Empty);
                            objInfo.MaxCards = Convert.ToInt32(value);
                            objInfo.MaxCardsConfigDetailId = DataParser.GetSafeLong(dataReader, "ConfigDetailId", 0);
                        }

                        if (strConfigCode.ToUpper() == "CARDBATCH_DEFAULT_PRINT")
                        {
                            value = DataParser.GetSafeString(dataReader, "ConfigValue2", string.Empty);
                            objInfo.DefaultNumberToPrint = Convert.ToInt32(value);
                            objInfo.DefaultNumberToPrintConfigDetailId = DataParser.GetSafeLong(dataReader, "ConfigDetailId", 0);
                        }

                        if (strConfigCode.ToUpper() == "CARDBATCH_EXTERNAL_SERVICE")
                        {
                            value = DataParser.GetSafeString(dataReader, "ConfigValue2", string.Empty);
                            objInfo.SpyderURL = value;
                            objInfo.SpyderURLConfigDetailId = DataParser.GetSafeLong(dataReader, "ConfigDetailId", 0);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, "BulkCardPrint.ConfigDAL", ex.Message);
            }
            return objInfo;
        }

        public static bool Save(ConfigInfo configInfo)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(Constants.LoyaltyDb);
            try
            {
                //Address
                DbCommand dbCommand2 = db.GetStoredProcCommand("USP_UC_X_ConfigDetail_Update");
                db.AddInParameter(dbCommand2, "@ConfigDetailID", DbType.Int32, configInfo.AddressConfigDetailId);
                if (!string.IsNullOrEmpty(configInfo.Address))
                {
                    db.AddInParameter(dbCommand2, "@ConfigValue2", DbType.String, configInfo.Address);
                }
                db.ExecuteNonQuery(dbCommand2);

                //City
                DbCommand dbCommand3 = db.GetStoredProcCommand("USP_UC_X_ConfigDetail_Update");
                db.AddInParameter(dbCommand3, "@ConfigDetailID", DbType.Int32, configInfo.CityConfigDetailId);
                if (!string.IsNullOrEmpty(configInfo.City))
                {
                    db.AddInParameter(dbCommand3, "@ConfigValue2", DbType.String, configInfo.City);
                }
                db.ExecuteNonQuery(dbCommand3);

                //State
                DbCommand dbCommand4 = db.GetStoredProcCommand("USP_UC_X_ConfigDetail_Update");
                db.AddInParameter(dbCommand4, "@ConfigDetailID", DbType.Int32, configInfo.StateConfigDetailId);
                if (!string.IsNullOrEmpty(configInfo.State))
                {
                    db.AddInParameter(dbCommand4, "@ConfigValue2", DbType.String, configInfo.State);
                }
                db.ExecuteNonQuery(dbCommand4);

                //Zip Code
                DbCommand dbCommand5 = db.GetStoredProcCommand("USP_UC_X_ConfigDetail_Update");
                db.AddInParameter(dbCommand5, "@ConfigDetailID", DbType.Int32, configInfo.ZipCodeConfigDetailId);
                if (!string.IsNullOrEmpty(configInfo.ZipCode))
                {
                    db.AddInParameter(dbCommand5, "@ConfigValue2", DbType.String, configInfo.ZipCode);
                }
                db.ExecuteNonQuery(dbCommand5);

                //SpyderUrl
                DbCommand dbCommandSpyUrl = db.GetStoredProcCommand("USP_UC_X_ConfigDetail_Update");
                db.AddInParameter(dbCommandSpyUrl, "@ConfigDetailID", DbType.Int32, configInfo.SpyderURLConfigDetailId);
                if (!string.IsNullOrEmpty(configInfo.SpyderURL))
                {
                    db.AddInParameter(dbCommandSpyUrl, "@ConfigValue2", DbType.String, configInfo.SpyderURL);
                }
                db.ExecuteNonQuery(dbCommandSpyUrl);

                //DefaultNumberToPrint
                DbCommand dbCommandDefault = db.GetStoredProcCommand("USP_UC_X_ConfigDetail_Update");
                db.AddInParameter(dbCommandDefault, "@ConfigDetailID", DbType.Int32, configInfo.DefaultNumberToPrintConfigDetailId);

                db.AddInParameter(dbCommandDefault, "@ConfigValue2", DbType.String, configInfo.DefaultNumberToPrint.ToString());

                db.ExecuteNonQuery(dbCommandDefault);

                //MaxCards
                DbCommand dbCommandMaxCards = db.GetStoredProcCommand("USP_UC_X_ConfigDetail_Update");
                db.AddInParameter(dbCommandMaxCards, "@ConfigDetailID", DbType.Int32, configInfo.MaxCardsConfigDetailId);

                db.AddInParameter(dbCommandMaxCards, "@ConfigValue2", DbType.String, configInfo.MaxCards.ToString());

                db.ExecuteNonQuery(dbCommandMaxCards);
                return true;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, "BulkCardPrint.ConfigDAL", ex.Message);
            }
            return false;
        }

        public static EnrollmentOtherCriteria GetOtherCriteria()
        {
            EnrollmentOtherCriteria otherCriteria = new EnrollmentOtherCriteria();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(Constants.LoyaltyDb);
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_EnrollmentOtherCriteria_GET");
                var reader = db.ExecuteReader(dbCommand);
                while (reader.Read())
                {
                    otherCriteria.EnrollmentOtherCriteriaID = DataParser.GetSafeLong(reader, "EnrollmentOtherCriteriaID", 0);
                    otherCriteria.EnableContactPreference = DataParser.GetSafeBool(reader, "EnableContactPreference", false);
                    otherCriteria.EnablePrintCard = DataParser.GetSafeBool(reader, "EnablePrintCard", false);
                    otherCriteria.PromptDefault = DataParser.GetSafeBool(reader, "PromptDefault", false);
                    otherCriteria.DefaultCount = DataParser.GetSafeInt(reader, "DefaultCount", 0);
                    otherCriteria.PromptUserDefined = DataParser.GetSafeBool(reader, "PromptUserDefined", false);
                    otherCriteria.DisplaySSN = DataParser.GetSafeBool(reader, "DisplaySSN", false);
                    otherCriteria.EnableDuplicateCheck = DataParser.GetSafeBool(reader, "EnableDuplicateCheck", false);
                    otherCriteria.DisablePOBoxFor = DataParser.GetSafeBool(reader, "DisablePOBox", false);
                    otherCriteria.DefaultEnrollmentCountry = DataParser.GetSafeLong(reader, "DefaultEnrollmentCountry", 0);
                    otherCriteria.EnableTempAddress = DataParser.GetSafeBool(reader, "EnableTempAddress", false);
                    otherCriteria.MinEnrollmentAge = DataParser.GetSafeInt(reader, "MinEnrollmentAge", 0);
                    otherCriteria.ExceptionCount = DataParser.GetSafeInt(reader, "ExceptionCount", 0);
                    otherCriteria.POBox = DataParser.GetSafeString(reader, "POBox", string.Empty);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, "DuplicateCriteriaDAL", ex.Message);
            }
            return otherCriteria;
        }

        public static List<EnrollmentException> GetEnrollmentException()
        {
            List<EnrollmentException> enrollmentExceptionlst = new List<EnrollmentException>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(Constants.LoyaltyDb);
            try
            {

                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_EnrollmentException_GET");
                IDataReader dataReader = db.ExecuteReader(dbCommand);
                if (dataReader != null)
                {
                    while (dataReader.Read())
                    {
                        EnrollmentException enrollmentException = new EnrollmentException();
                        enrollmentException.PropertyID = DataParser.GetSafeLong(dataReader, "PropertyID", 0);
                        enrollmentException.Age = DataParser.GetSafeInt(dataReader, "Age", 0);
                        enrollmentExceptionlst.Add(enrollmentException);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, "ManageCampaignDAL", ex.Message);
            }
            return enrollmentExceptionlst;
        }
    }

}
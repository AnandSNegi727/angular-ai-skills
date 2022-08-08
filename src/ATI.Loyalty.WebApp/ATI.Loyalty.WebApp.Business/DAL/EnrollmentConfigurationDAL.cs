using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Linq;
using System.Transactions;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Common.Data.TVPs;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Utilities;
using BUSINESS.DAL.Interface;
using Entity;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Reflection;

namespace BUSINESS.DAL
{
    class EnrollmentConfigurationDAL : IEnrollmentConfigurationDAL
    {
        #region Private Fields
        private readonly string _connectionString = string.Empty;
        #endregion

        #region Constructors
        /// <summary>
        /// Initializes a new instance of the <see cref="ProfitabilityDAL"/> class.
        /// </summary>
        public EnrollmentConfigurationDAL()
        {
            _connectionString = GlobalConstants.LOYALTYCONNSTRING;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ProfitabilityDAL"/> class.
        /// </summary>
        /// <param name="connectionString">The connection string.</param>
        public EnrollmentConfigurationDAL(string connectionString)
        {
            _connectionString = connectionString;
        }
        #endregion

        #region Enrollment Type

        public static DataSet GetAllActiveProperties()
        {
            DataSet dsProperties = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_AllActiveProperty_Get");
            try
            {
                dsProperties = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetAllActiveProperties", "EnrollmentConfigurationDAL", ex.Message);
            }
            return dsProperties;
        }

        public static DataSet GetAccountTypeMaster(long? AccountTypeMasterID)
        {
            DataSet dsEnrollment = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_AccountTypeMaster_Get");
            db.AddInParameter(dbCommand, "@ID", DbType.Int64, AccountTypeMasterID);

            try
            {
                dsEnrollment = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetAccountTypeMaster", "EnrollmentConfigurationDAL", ex.Message);
            }
            return dsEnrollment;
        }

        public static List<EnrollmentTypeField> GetEnrollmentTypeField(long? EnrollmentTypeFieldID)
        {
            List<EnrollmentTypeField> lstEnrollmentTypeField = new List<EnrollmentTypeField>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_EnrollmentTypeField_Get");
                db.AddInParameter(dbCommand, "@ID", DbType.Int64, EnrollmentTypeFieldID);
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null)
                    {
                        while (dataReader.Read())
                        {
                            EnrollmentTypeField enrollmentTypeField = new EnrollmentTypeField();
                            enrollmentTypeField.EnrollmentTypeFieldID = DataParser.GetSafeLong(dataReader, "EnrollmentTypeFieldID", 0);
                            enrollmentTypeField.Name = DataParser.GetSafeString(dataReader, "Name", string.Empty);
                            enrollmentTypeField.Description = DataParser.GetSafeString(dataReader, "Description", string.Empty);
                            enrollmentTypeField.IsActive = DataParser.GetSafeBool(dataReader, "Active", false);
                            lstEnrollmentTypeField.Add(enrollmentTypeField);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetEnrollmentTypeField", "EnrollmentConfigurationDAL", ex.Message);
            }
            return lstEnrollmentTypeField;
        }

        public static DataSet GetEnrollmentType(long? EnrollmentTypeID, string EnrollmentName, bool? Active, long? PropertyID)
        {
            DataSet dsEnrollment = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_EnrollmentType_Get");
            db.AddInParameter(dbCommand, "@" + GlobalConstants.ENROLLMENT_TYPE_ID, DbType.Int64, EnrollmentTypeID);
            db.AddInParameter(dbCommand, "@" + GlobalConstants.NAME, DbType.String, EnrollmentName);
            db.AddInParameter(dbCommand, "@" + GlobalConstants.ACTIVE, DbType.Boolean, Active);
            db.AddInParameter(dbCommand, "@" + GlobalConstants.PROPERTY_ID, DbType.Int64, PropertyID);

            try
            {
                dsEnrollment = db.ExecuteDataSet(dbCommand);

                //Call sort extension method.
                dsEnrollment = dsEnrollment.SortDataSetByColumn(GlobalConstants.NAME);                
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }
            return dsEnrollment;
        }        

        public static long InsertAccountType(AccountType AccountType, List<long> PropertyIds, long MenuID)
        {
            long saved = 0;
            using (TransactionScope scope = new TransactionScope())
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_EnrollmentType_Insert");

                db.AddOutParameter(dbCommand, "@" + GlobalConstants.ACCOUNT_TYPE_ID, DbType.Int64, 0);
                db.AddInParameter(dbCommand, "@" + GlobalConstants.ACCOUNT_TYPE_MASTER_ID, DbType.Int64, AccountType.AccountTypeMasterData.ID);
                db.AddInParameter(dbCommand, "@" + GlobalConstants.NAME, DbType.String, AccountType.Name);
                SqlParameter paramBucketViews = new SqlParameter("@" + GlobalConstants.PROPERTIES, GetPropertiesIdDataTable(PropertyIds));
                paramBucketViews.SqlDbType = SqlDbType.Structured;
                dbCommand.Parameters.Add(paramBucketViews);
                db.AddInParameter(dbCommand, "@" + GlobalConstants.ACTIVE, DbType.Boolean, AccountType.Active);
                db.AddInParameter(dbCommand, "@" + GlobalConstants.CREATED_BY, DbType.String, AccountType.CreatedBy);
                db.AddInParameter(dbCommand, "@" + GlobalConstants.MENU_ID, DbType.Int64, MenuID);
                db.AddInParameter(dbCommand, "@" + GlobalConstants.IS_ENROLLMENT_DEFAULT, DbType.Boolean, AccountType.IsEnrollmentDefault);
                try
                {
                    db.ExecuteNonQuery(dbCommand);

                    string AccountTypeID = db.GetParameterValue(dbCommand, GlobalConstants.ACCOUNT_TYPE_ID).ToString();
                    if (!string.IsNullOrEmpty(AccountTypeID))
                    {
                        saved = Convert.ToInt64(AccountTypeID);
                    }
                    scope.Complete();
                }
                catch (Exception ex)
                {
                    scope.Complete();
                    LoggingManager.WriteError(ex);
                }
            }
            return saved;
        }

        public static long UpdateAccountType(AccountType AccountType, List<long> PropertyIds, long MenuID)
        {
            long saved = 0;
            using (TransactionScope scope = new TransactionScope())
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_EnrollmentType_Update");
                db.AddInParameter(dbCommand, "@" + GlobalConstants.ACCOUNT_TYPE_ID, DbType.Int64, AccountType.ID);
                db.AddInParameter(dbCommand, "@" + GlobalConstants.ACCOUNT_TYPE_MASTER_ID, DbType.Int64, AccountType.AccountTypeMasterData.ID);
                db.AddInParameter(dbCommand, "@" + GlobalConstants.NAME, DbType.String, AccountType.Name);
                SqlParameter paramBucketViews = new SqlParameter("@" + GlobalConstants.PROPERTIES, GetPropertiesIdDataTable(PropertyIds));
                paramBucketViews.SqlDbType = SqlDbType.Structured;
                dbCommand.Parameters.Add(paramBucketViews);
                db.AddInParameter(dbCommand, "@" + GlobalConstants.ACTIVE, DbType.Boolean, AccountType.Active);
                db.AddInParameter(dbCommand, "@" + GlobalConstants.UPDATED_BY, DbType.String, AccountType.UpdatedBy);
                db.AddInParameter(dbCommand, "@" + GlobalConstants.IS_ENROLLMENT_DEFAULT, DbType.Boolean, AccountType.IsEnrollmentDefault);
                try
                {
                    db.ExecuteNonQuery(dbCommand);
                    scope.Complete();
                    saved = AccountType.ID;
                }
                catch (Exception ex)
                {
                    scope.Complete();
                    LoggingManager.WriteError(ex);
                }
            }
            return saved;
        }

        private static DataTable GetPropertiesIdDataTable(List<long> PropertyIds)
        {
            DataTable dt = new DataTable(GlobalConstants.PROPERTIES);
            dt.Columns.Add(GlobalConstants.PROPERTY_ID, typeof(short));

            foreach (var propertyId in PropertyIds)
                dt.Rows.Add(propertyId);

            return dt;
        }

        public static EnrollmentTypeCriteria GetEnrollmentTypeCriteria(long? AccountTypeID)
        {
            EnrollmentTypeCriteria enrollCriteria = new EnrollmentTypeCriteria();
            enrollCriteria.EnrollmentTypeFieldList = new List<EnrollmentTypeField>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_EnrollmentTypeCriteria_Get");
            db.AddInParameter(dbCommand, "@" + GlobalConstants.ENROLLMENT_TYPE_ID, DbType.Int64, AccountTypeID);
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null)
                    {
                        while (dataReader.Read())
                        {
                            // Entry For AccountTypeData                                                                                                  
                            var propertyId = DataParser.GetSafeLong(dataReader, GlobalConstants.PROPERTY_ID, 0);
                            var isPropertyExist = enrollCriteria.AccountTypeData.Any(x => x.PropertyID == propertyId);
                            if (!isPropertyExist)
                            {
                                AccountType accountType = new AccountType();
                                accountType.ID = DataParser.GetSafeLong(dataReader, GlobalConstants.TYPE_ID, 0);
                                accountType.Name = DataParser.GetSafeString(dataReader, GlobalConstants.TYPE_NAME, string.Empty);
                                accountType.PropertyID = propertyId;
                                accountType.PropertyName = DataParser.GetSafeString(dataReader, GlobalConstants.PROPERTY_NAME, string.Empty);
                                accountType.AccountTypeMasterData = new AccountTypeMaster();
                                accountType.AccountTypeMasterData.ID = DataParser.GetSafeLong(dataReader, GlobalConstants.TYPE_MASTER_ID, 0);
                                accountType.IsEnrollmentDefault = DataParser.GetSafeBool(dataReader, GlobalConstants.IS_ENROLLMENT_DEFAULT, false);                                
                                enrollCriteria.AccountTypeData.Add(accountType);
                            }
                            EnrollmentTypeField enrollmentTypeField = new EnrollmentTypeField();
                            enrollmentTypeField.EnrollmentTypeFieldID = DataParser.GetSafeLong(dataReader, GlobalConstants.TYPE_FIELD_ID, 0);
                            enrollmentTypeField.EnrollmentTypeCriteriaID = DataParser.GetSafeLong(dataReader, GlobalConstants.TYPE_CRITERIA_ID, 0);
                            enrollmentTypeField.Name = DataParser.GetSafeString(dataReader, GlobalConstants.TYPE_FIELD_NAME, string.Empty);
                            enrollmentTypeField.FieldName = DataParser.GetSafeString(dataReader, GlobalConstants.FIELD_NAME, string.Empty);
                            enrollmentTypeField.IsRequired = DataParser.GetSafeBool(dataReader, GlobalConstants.IS_REQUIRED, false);
                            enrollmentTypeField.IsOptional = DataParser.GetSafeBool(dataReader, GlobalConstants.IS_OPTIONAL, false);
                            enrollmentTypeField.IsNotVisible = DataParser.GetSafeBool(dataReader, GlobalConstants.IS_NOT_VISIBLE, false);
                            enrollCriteria.EnrollmentTypeFieldList.Add(enrollmentTypeField);
                        }
                    }
                }

                if (enrollCriteria.AccountTypeData == null && enrollCriteria.AccountTypeData.Count == 0)
                {                    
                    DataSet ds = GetEnrollmentType(AccountTypeID, null, null, null);
                    if (ds.HasData())
                    {
                        AccountType accountType = new AccountType();
                        accountType.ID = Convert.ToInt64(ds.Tables[0].Rows[0][GlobalConstants.ID]);
                        accountType.Name = ds.Tables[0].Rows[0][GlobalConstants.NAME].ToString();
                        accountType.PropertyID = Convert.ToInt64(ds.Tables[0].Rows[0][GlobalConstants.PROPERTY_ID]);
                        accountType.AccountTypeMasterData = new AccountTypeMaster();
                        accountType.AccountTypeMasterData.ID = Convert.ToInt64(ds.Tables[0].Rows[0][GlobalConstants.ACCOUNT_TYPE_MASTER_ID]);
                        enrollCriteria.AccountTypeData.Add(accountType);
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }
            return enrollCriteria;
        }

        public static bool InsertEnrollmentTypeCriteria(EnrollmentTypeCriteria EnrollmentTypeCriteria)
        {
            long ID = 0;
            bool result = false;

            foreach (var accountType in EnrollmentTypeCriteria.AccountTypeData)
            {
                long AccountTypeID = accountType.ID;
                foreach (EnrollmentTypeField enrollmentTypeField in EnrollmentTypeCriteria.EnrollmentTypeFieldList)
                {
                    ID = InsertEnrollmentTypeField(AccountTypeID, enrollmentTypeField, EnrollmentTypeCriteria.User);
                }
                if (ID > 0)
                {
                    result = true;
                }
            }
            return result;
        }

        private static long InsertEnrollmentTypeField(long EnrollTypeID, EnrollmentTypeField enrollmentTypeField, string userName)
        {
            long saved = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_EnrollmentTypeCriteria_Insert");

            db.AddInParameter(dbCommand, "@EnrollmentTypeID", DbType.Int64, EnrollTypeID);
            db.AddInParameter(dbCommand, "@EnrollmentTypeFieldID", DbType.String, enrollmentTypeField.EnrollmentTypeFieldID);
            db.AddInParameter(dbCommand, "@IsRequired", DbType.Boolean, enrollmentTypeField.IsRequired);
            db.AddInParameter(dbCommand, "@IsOptional", DbType.Boolean, enrollmentTypeField.IsOptional);
            db.AddInParameter(dbCommand, "@IsNotVisible", DbType.Boolean, enrollmentTypeField.IsNotVisible);
            db.AddInParameter(dbCommand, "@User", DbType.String, userName);

            try
            {
                var obj = db.ExecuteScalar(dbCommand);
                if (obj != null)
                {
                    saved = Convert.ToInt64(obj);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertEnrollmentType", "EnrollmentConfigurationDAL", ex.Message);
            }
            return saved;
        }

        public static bool UpdateEnrollmentTypeCriteria(EnrollmentTypeCriteria EnrollmentTypeCriteria)
        {
            long ID = 0;
            bool result = false;

            foreach (var accountType in EnrollmentTypeCriteria.AccountTypeData)
            {
                long AccountTypeID = accountType.ID;
                foreach (EnrollmentTypeField enrollmentTypeField in EnrollmentTypeCriteria.EnrollmentTypeFieldList)
                {
                    ID = UpdateEnrollmentTypeField(AccountTypeID, enrollmentTypeField, EnrollmentTypeCriteria.User);
                }
                if (ID > 0)
                {
                    result = true;
                }
            }
            return result;
        }

        private static long UpdateEnrollmentTypeField(long accountTypeID, EnrollmentTypeField enrollmentTypeField, string userName)
        {
            long saved = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_EnrollmentTypeCriteria_Update");

            db.AddInParameter(dbCommand, "@AccountTypeID", DbType.Int64, accountTypeID);
            db.AddInParameter(dbCommand, "@EnrollmentTypeCriteriaID", DbType.Int64, enrollmentTypeField.EnrollmentTypeCriteriaID);
            db.AddInParameter(dbCommand, "@EnrollmentTypeFieldID", DbType.Int64, enrollmentTypeField.EnrollmentTypeFieldID);
            db.AddInParameter(dbCommand, "@IsRequired", DbType.Boolean, enrollmentTypeField.IsRequired);
            db.AddInParameter(dbCommand, "@IsOptional", DbType.Boolean, enrollmentTypeField.IsOptional);
            db.AddInParameter(dbCommand, "@IsNotVisible", DbType.Boolean, enrollmentTypeField.IsNotVisible);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, userName);

            try
            {
                var obj = db.ExecuteScalar(dbCommand);
                if (obj != null)
                {
                    saved = Convert.ToInt64(obj);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertEnrollmentType", "EnrollmentConfigurationDAL", ex.Message);
            }
            return saved;
        }

        #endregion Enrollment Type

        #region Duplicate Criteria

        #region Get / Save / Update

        public static DuplicateCriteria GetDuplicateCriteria()
        {
            DuplicateCriteria duplicateCriteria = new DuplicateCriteria();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_EnrollmentDuplicateCriteria_GET");
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        duplicateCriteria.EnrollmentDuplicateID = DataParser.GetSafeLong(reader, "EnrollmentDuplicateCriteriaID", 0);
                        duplicateCriteria.IsFirstName = DataParser.GetSafeBool(reader, "FirstName", false);
                        duplicateCriteria.IsLastName = DataParser.GetSafeBool(reader, "LastName", false);
                        duplicateCriteria.IsBirthday = DataParser.GetSafeBool(reader, "Birthday", false);
                        duplicateCriteria.IsGender = DataParser.GetSafeBool(reader, "Gender", false);
                        duplicateCriteria.IsCity = DataParser.GetSafeBool(reader, "City", false);
                        duplicateCriteria.IsState = DataParser.GetSafeBool(reader, "State", false);
                        duplicateCriteria.IsAddress = DataParser.GetSafeBool(reader, "Address", false);
                        duplicateCriteria.IsArchived = DataParser.GetSafeBool(reader, "Archived", false);
                        duplicateCriteria.IsIdentification = DataParser.GetSafeBool(reader, "Identification", false);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetDuplicateCriteria", "DuplicateCriteriaDAL", ex.Message);
            }
            return duplicateCriteria;
        }

        public static long InsertDuplicateCriteria(DuplicateCriteria duplicateCriteria)
        {
            long saved = 0;
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
                Microsoft.Practices.EnterpriseLibrary.Data.Sql.SqlDatabase database = new Microsoft.Practices.EnterpriseLibrary.Data.Sql.SqlDatabase(db.ConnectionString);
                using (TransactionScope scope = new TransactionScope())
                {
                    using (DbCommand dbComd = db.GetStoredProcCommand("usp_UC_X_EnrollmentDuplicateCriteria_InsUpd"))
                    {
                        db.AddInParameter(dbComd, "@EnrollmentDuplicateCriteriaID", DbType.Int64, duplicateCriteria.EnrollmentDuplicateID);
                        db.AddInParameter(dbComd, "@FirstName", DbType.Boolean, duplicateCriteria.IsFirstName);
                        db.AddInParameter(dbComd, "@LastName", DbType.Boolean, duplicateCriteria.IsLastName);
                        db.AddInParameter(dbComd, "@Birthday", DbType.Boolean, duplicateCriteria.IsBirthday);
                        db.AddInParameter(dbComd, "@Gender", DbType.Boolean, duplicateCriteria.IsGender);
                        db.AddInParameter(dbComd, "@City", DbType.Boolean, duplicateCriteria.IsCity);
                        db.AddInParameter(dbComd, "@State", DbType.Boolean, duplicateCriteria.IsState);
                        db.AddInParameter(dbComd, "@Address", DbType.Boolean, duplicateCriteria.IsAddress);
                        db.AddInParameter(dbComd, "@Archived", DbType.Boolean, duplicateCriteria.IsArchived);
                        db.AddInParameter(dbComd, "@Identification", DbType.Boolean, duplicateCriteria.IsIdentification);
                        db.AddInParameter(dbComd, "@MenuID", DbType.Int64, duplicateCriteria.MenuId);
                        db.AddInParameter(dbComd, "@UserID", DbType.Int64, duplicateCriteria.UserId);
                        db.AddInParameter(dbComd, "@CreatedBy", DbType.AnsiString, duplicateCriteria.CreatedBy);
                        db.AddInParameter(dbComd, "@UpdatedBy", DbType.AnsiString, duplicateCriteria.CreatedBy);
                        saved = DBUtil.Parse<Int64>(database.ExecuteScalar(dbComd));
                        scope.Complete();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertDuplicateCriteria", "DuplicateCriteriaDAL", ex.Message);
                saved = 0;
            }
            return saved;
        }

        #endregion

        #endregion

        #region Other Criteria
        public static List<ExceptionProperty> GetAllProperties()
        {
            List<ExceptionProperty> exceptionPropertylst = new List<ExceptionProperty>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = null;
            DataSet dsProperties = new DataSet();
            try
            {
                dbCommand = db.GetStoredProcCommand("USP_UC_X_Property_GetActive");
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null)
                    {
                        while (dataReader.Read())
                        {
                            ExceptionProperty enrollmentException = new ExceptionProperty();
                            enrollmentException.PropertyID = DataParser.GetSafeLong(dataReader, "PropertyID", 0);
                            enrollmentException.PropertyName = DataParser.GetSafeString(dataReader, "PropertyName", string.Empty);
                            exceptionPropertylst.Add(enrollmentException);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetAllProperties", "DuplicateCriteriaDAL", ex.Message);
            }
            return exceptionPropertylst;
        }

        public static DataSet GetAddressType()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = null;
            DataSet dsAddressType = new DataSet();
            try
            {
                dbCommand = db.GetStoredProcCommand("usp_UC_X_AddressTypeMaster_GetAll");
                dsAddressType = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetAddressType", "DuplicateCriteriaDAL", ex.Message);
            }
            return dsAddressType;
        }

        public static DataSet GetCountryCode()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = null;
            DataSet dsCountry = new DataSet();
            try
            {
                dbCommand = db.GetStoredProcCommand("usp_UC_X_CountryCodeMaster_GetAll");
                dsCountry = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetCountryCode", "DuplicateCriteriaDAL", ex.Message);
            }
            return dsCountry;
        }

        public static OtherCriteria GetOtherCriteria()
        {
            OtherCriteria otherCriteria = new OtherCriteria();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_EnrollmentOtherCriteria_GET");
                using (var reader = db.ExecuteReader(dbCommand))
                {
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
                        otherCriteria.DefaultOptIn = DataParser.GetSafeBool(reader, "DefaultOptIn", false);
                        otherCriteria.MaxActiveCards = DataParser.GetSafeInt(reader, "MaxActiveCards", 0);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetOtherCriteria", "DuplicateCriteriaDAL", ex.Message);
            }
            return otherCriteria;
        }

        public static List<EnrollmentException> GetEnrollmentException()
        {
            List<EnrollmentException> enrollmentExceptionlst = new List<EnrollmentException>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            try
            {

                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_EnrollmentException_GET");
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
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
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPlyerOffersByMasterOfferId", "ManageCampaignDAL", ex.Message);
            }
            return enrollmentExceptionlst;
        }

        public static long InsertOtherCriteria(OtherCriteria OtherCriteria)
        {
            long saved = OtherCriteria.EnrollmentOtherCriteriaID; ;
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
                using (TransactionScope scope = new TransactionScope())
                {
                    using (DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_EnrollmentOtherCriteria_upd"))
                    {
                        db.AddInParameter(dbCommand, "@EnrollmentOtherCriteriaID", DbType.Boolean, OtherCriteria.EnrollmentOtherCriteriaID);
                        db.AddInParameter(dbCommand, "@EnableContactPreference", DbType.Boolean, OtherCriteria.EnableContactPreference);
                        db.AddInParameter(dbCommand, "@EnablePrintCard", DbType.Boolean, OtherCriteria.EnablePrintCard);
                        db.AddInParameter(dbCommand, "@PromptDefault", DbType.Boolean, OtherCriteria.PromptDefault);
                        db.AddInParameter(dbCommand, "@DefaultCount", DbType.Int32, OtherCriteria.DefaultCount);
                        db.AddInParameter(dbCommand, "@PromptUserDefined", DbType.Boolean, OtherCriteria.PromptUserDefined);
                        db.AddInParameter(dbCommand, "@DisplaySSN", DbType.Boolean, OtherCriteria.DisplaySSN);
                        db.AddInParameter(dbCommand, "@EnableDuplicateCheck", DbType.Boolean, OtherCriteria.EnableDuplicateCheck);
                        db.AddInParameter(dbCommand, "@DisablePOBox", DbType.Boolean, OtherCriteria.DisablePOBoxFor);
                        db.AddInParameter(dbCommand, "@DefaultEnrollmentCountry", DbType.Int64, OtherCriteria.DefaultEnrollmentCountry);
                        db.AddInParameter(dbCommand, "@EnableTempAddress", DbType.Boolean, OtherCriteria.EnableTempAddress);
                        db.AddInParameter(dbCommand, "@MinEnrollmentAge", DbType.Int32, OtherCriteria.MinEnrollmentAge);
                        db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, OtherCriteria.CreatedBy);
                        db.AddInParameter(dbCommand, "@DefaultOptIn", DbType.Boolean, OtherCriteria.DefaultOptIn);
                        db.AddInParameter(dbCommand, "@MaxActiveCards", DbType.Int32, OtherCriteria.MaxActiveCards);
                        db.AddInParameter(dbCommand, "@MenuID", DbType.Int64, OtherCriteria.MenuId);
                        db.AddInParameter(dbCommand, "@UserID", DbType.Int32, OtherCriteria.UserId);
                        db.ExecuteScalar(dbCommand);
                        scope.Complete();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, "EnrollmentConfigurationDAL", ex.ToString());
                saved = 0;
            }
            return saved;
        }

        private static long ClearException()
        {
            long saved = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_EnrollmentException_Clear");

            try
            {
                var obj = db.ExecuteScalar(dbCommand);

                if (obj != null)
                {
                    saved = Convert.ToInt64(obj);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ClearException", "EnrollmentConfigurationDAL", ex.Message);
            }
            return saved;
        }

        public static long InsertException(List<EnrollmentException> lstEnrollmentException, string strUserName)
        {
            long saved = 0;
            saved = ClearException();
            if (saved == 1)
            {
                foreach (var enrollmentException in lstEnrollmentException)
                {
                    saved = InsertExceptionDetails(enrollmentException, strUserName);
                }
            }
            return saved;
        }

        private static long InsertExceptionDetails(EnrollmentException EnrollmentException, string strUserName)
        {
            long saved = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_EnrollmentException_Insert");

            db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, EnrollmentException.PropertyID);
            db.AddInParameter(dbCommand, "@Age", DbType.Int32, EnrollmentException.Age);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, true);
            db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, strUserName);
            try
            {
                var obj = db.ExecuteScalar(dbCommand);

                if (obj != null)
                {
                    saved = Convert.ToInt64(obj);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertEnrollmentType", "EnrollmentConfigurationDAL", ex.Message);
            }
            return saved;
        }

        public static long clearPOBoxProperty()
        {
            long saved = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_EnrollmentDisablePOBoxFor_Clear");

            try
            {
                var obj = db.ExecuteScalar(dbCommand);

                if (obj != null)
                {
                    saved = Convert.ToInt64(obj);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ClearException", "EnrollmentConfigurationDAL", ex.Message);
            }
            return saved;
        }
        public static long InsertPOBOXAddressType(List<long> lstAddressTypeID)
        {
            long saved = 0;
            saved = clearPOBoxProperty();
            if (saved == 1)
            {
                foreach (var AddressTypeID in lstAddressTypeID)
                {
                    saved = InsertPOBoxAddressTypeDetail(AddressTypeID);
                }
            }
            return saved;
        }
        public static long InsertPOBoxAddressTypeDetail(long AddressTypeID)
        {
            long saved = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_EnrollmentDisablePOBoxFor_Insert");

            db.AddInParameter(dbCommand, "@AddressTypeID", DbType.Int64, AddressTypeID);
            try
            {
                var obj = db.ExecuteScalar(dbCommand);

                if (obj != null)
                {
                    saved = Convert.ToInt64(obj);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertPOBoxAddressTypeDetail", "EnrollmentConfigurationDAL", ex.Message);
            }
            return saved;
        }

        #endregion

        #region Identification Criteria

        public static DataSet GetIdentificationType(string filterValue)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = null;
            DataSet dsAddressType = new DataSet();
            try
            {
                dbCommand = db.GetStoredProcCommand("usp_UC_X_IdentificationTypeMaster_GETALL");
                db.AddInParameter(dbCommand, "@FilterValue", DbType.String, filterValue);
                dsAddressType = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetAddressType", "DuplicateCriteriaDAL", ex.Message);
            }
            return dsAddressType;
        }

        public static List<IdentificationTypeField> GetIdentificationFields(long IdentificationMasterID)
        {
            List<IdentificationTypeField> lstIdentificationTypeField = new List<IdentificationTypeField>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_IdentificationType_GET");
                db.AddInParameter(dbCommand, "@IdentificationTypeMasterID", DbType.Int64, IdentificationMasterID);
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null)
                    {
                        while (dataReader.Read())
                        {
                            IdentificationTypeField identificationField = new IdentificationTypeField();
                            identificationField.FieldName = DataParser.GetSafeString(dataReader, "FieldName", string.Empty);
                            identificationField.IsRequired = DataParser.GetSafeBool(dataReader, "IsRequired", false);
                            identificationField.IsOptional = DataParser.GetSafeBool(dataReader, "IsOptional", false);
                            identificationField.IsNotVisible = DataParser.GetSafeBool(dataReader, "IsNotVisible", false);
                            lstIdentificationTypeField.Add(identificationField);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetIdentificationFields", "EnrollmentConfigurationDAL", ex.Message);
            }
            return lstIdentificationTypeField;
        }

        public static long InsertIdentificationCriteria(IdentificationCriteria identificationCriteria)
        {
            long saved = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_IdentificationTypeCriteria_InsUpd");

            db.AddInParameter(dbCommand, "@IdentificationTypeMasterID", DbType.Int64, identificationCriteria.IdentificationTypeMasterID);
            db.AddInParameter(dbCommand, "@IdentificationTypeName", DbType.String, identificationCriteria.IdentificationTypeName);
            db.AddInParameter(dbCommand, "@IsRequireIDNumber", DbType.Boolean, identificationCriteria.IDNumberRequired);
            db.AddInParameter(dbCommand, "@IsRequireDOB", DbType.Boolean, identificationCriteria.DOBRequired);
            db.AddInParameter(dbCommand, "@IsRequireExpirationDate", DbType.Boolean, identificationCriteria.ExpirationDateRequired);
            db.AddInParameter(dbCommand, "@IsRequireCountry", DbType.Boolean, identificationCriteria.CountryRequired);
            db.AddInParameter(dbCommand, "@IsRequireState", DbType.Boolean, identificationCriteria.StateRequired);
            db.AddInParameter(dbCommand, "@IsRequireNationality", DbType.Boolean, identificationCriteria.NationalityRequired);
            db.AddInParameter(dbCommand, "@IsRequireGender", DbType.Boolean, identificationCriteria.GenderRequired);
            db.AddInParameter(dbCommand, "@IsOptionalIDNumber", DbType.Boolean, identificationCriteria.IDNumberOptional);
            db.AddInParameter(dbCommand, "@IsOptionalDOB", DbType.Boolean, identificationCriteria.DOBOptional);
            db.AddInParameter(dbCommand, "@IsOptionalExpirationDate", DbType.Boolean, identificationCriteria.ExpirationDateOptional);
            db.AddInParameter(dbCommand, "@IsOptionalCountry", DbType.Boolean, identificationCriteria.CountryOptional);
            db.AddInParameter(dbCommand, "@IsOptionalState", DbType.Boolean, identificationCriteria.StateOptional);
            db.AddInParameter(dbCommand, "@IsOptionalNationality", DbType.Boolean, identificationCriteria.NationalityOptional);
            db.AddInParameter(dbCommand, "@IsOptionalGender", DbType.Boolean, identificationCriteria.GenderOptional);
            db.AddInParameter(dbCommand, "@IsVisibleIDNumber", DbType.Boolean, identificationCriteria.IDNumberVisible);
            db.AddInParameter(dbCommand, "@IsVisibleDOB", DbType.Boolean, identificationCriteria.DOBVisible);
            db.AddInParameter(dbCommand, "@IsVisibleExpirationDate", DbType.Boolean, identificationCriteria.ExpirationDateVisible);
            db.AddInParameter(dbCommand, "@IsVisibleCountry", DbType.Boolean, identificationCriteria.CountryVisible);
            db.AddInParameter(dbCommand, "@IsVisibleState", DbType.Boolean, identificationCriteria.StateVisible);
            db.AddInParameter(dbCommand, "@IsVisibleNationality", DbType.Boolean, identificationCriteria.NationalityVisible);
            db.AddInParameter(dbCommand, "@IsVisibleGender", DbType.Boolean, identificationCriteria.GenderVisible);

            try
            {
                var obj = db.ExecuteScalar(dbCommand);
                if (obj != null)
                {
                    saved = Convert.ToInt64(obj);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertEnrollmentType", "EnrollmentConfigurationDAL", ex.Message);
            }
            return saved;
        }
        #endregion

        #region Enrollment Default

        public DataSet GetTelephoneType()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(_connectionString);
            DbCommand dbCommand = null;
            DataSet dsTelephoneType = new DataSet();
            try
            {
                dbCommand = db.GetStoredProcCommand("usp_UC_X_PhoneTypeMaster_GetAll");
                dsTelephoneType = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }
            return dsTelephoneType;
        }

        public DataSet GetEmailType()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(_connectionString);
            DbCommand dbCommand = null;
            DataSet dsEmailType = new DataSet();
            try
            {
                dbCommand = db.GetStoredProcCommand("usp_UC_X_EmailTypeMaster_GetAll");
                dsEmailType = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }
            return dsEmailType;
        }

        public long InsertOrUpdateEnrollmentDefaults(List<EnrollmentDefault> enrollmentDefaultList, long userId, long MenuID)
        {
            long ReturnValue = 0;
            using (TransactionScope scope = new TransactionScope())
            {
                try
                {
                    DatabaseProviderFactory factory = new DatabaseProviderFactory();
                    Database db = factory.Create(_connectionString);
                    DbCommand dbCommand = db.GetStoredProcCommand("usp_EnrollmentDefaults_mrg");

                    if (!enrollmentDefaultList.IsNullOrEmpty())
                    {
                        TVP_EnrollmentDefault dataPointStatusTvp = new TVP_EnrollmentDefault(GlobalConstants.EnrollmentDefault_TVP);
                        dataPointStatusTvp.AddRange(enrollmentDefaultList);
                        dbCommand.Parameters.Add(dataPointStatusTvp.GetInputParameter<EnrollmentDefault>("@" + GlobalConstants.ENROLLMENT_DEFAULT, dataPointStatusTvp));
                    }

                    db.AddInParameter(dbCommand, "@" + GlobalConstants.USER_ID, DbType.Int32, userId);
                    db.AddInParameter(dbCommand, "@" + GlobalConstants.MENU_ID, DbType.Int64, MenuID);

                    db.ExecuteDataSet(dbCommand);
                    scope.Complete();
                    ReturnValue = 1;
                }
                catch (Exception ex)
                {
                    LoggingManager.WriteError(ex);
                    scope.Complete();
                    ReturnValue = 0;
                }
            }
            return ReturnValue;
        }

        public List<EnrollmentDefault> GetEnrollmentDefault()
        {
            List<EnrollmentDefault> enrollmentDefaultList = new List<EnrollmentDefault>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("usp_EnrollmentDefaults_sel");
                DataSet enrollmentDefaultsDataset = db.ExecuteDataSet(dbCommand);
                if (enrollmentDefaultsDataset.HasData())
                {
                    enrollmentDefaultList = ConversionHelper.ConvertDataTableToList<EnrollmentDefault>(enrollmentDefaultsDataset.Tables[0]);
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }
            return enrollmentDefaultList;
        }

        #endregion
    }
}
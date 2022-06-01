using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using BUSINESS.DAL;
using ATI.Loyalty.WebApp.Entity;
using Entity;
using ATI.Loyalty.Common.Shared.Entity;
using BUSINESS.DAL.Interface;

namespace BUSINESS.Manager
{
    public class EnrollmentConfigurationManager
    {
        private readonly IEnrollmentConfigurationDAL _enrollmentConfigurationDAL = null;

        DataSet dsEnrollmentConfiguration = new DataSet();

        #region Constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="ExpenseRevenueManager"/> class.
        /// </summary>
        public EnrollmentConfigurationManager()
        {
            _enrollmentConfigurationDAL = new EnrollmentConfigurationDAL();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ExpenseRevenueManager"/> class.
        /// </summary>
        /// <param name="expenseRevenue">The expense revenue.</param>
        public EnrollmentConfigurationManager(IEnrollmentConfigurationDAL enrollmentConfigurationDAL)
        {
            _enrollmentConfigurationDAL = enrollmentConfigurationDAL;
        }
        #endregion

        #region Enrollment Type

        public DataSet GetAllActiveProperties()
        {
            dsEnrollmentConfiguration = EnrollmentConfigurationDAL.GetAllActiveProperties();
            return dsEnrollmentConfiguration;
        }

        public DataSet GetAccountTypeMaster(long? AccountTypeMasterID)
        {
            dsEnrollmentConfiguration = EnrollmentConfigurationDAL.GetAccountTypeMaster(AccountTypeMasterID);
            return dsEnrollmentConfiguration;
        }

        public List<EnrollmentTypeField> GetEnrollmentTypeField(long? EnrollmentTypeFieldID)
        {
            List<EnrollmentTypeField> lstEnrollmentTypeField = new List<EnrollmentTypeField>();
            return lstEnrollmentTypeField = EnrollmentConfigurationDAL.GetEnrollmentTypeField(EnrollmentTypeFieldID);
        }

        public DataSet GetEnrollmentType(long? EnrollmentTypeID, string EnrollmentName, bool? IsActive, long? PropertyID)
        {
            dsEnrollmentConfiguration = EnrollmentConfigurationDAL.GetEnrollmentType(EnrollmentTypeID, EnrollmentName, IsActive, PropertyID);
            return dsEnrollmentConfiguration;
        }

        public EnrollmentTypeCriteria GetEnrollmentTypeCriteria(long? AccountTypeID)
        {
            EnrollmentTypeCriteria enrollmentTypeCriteria = new EnrollmentTypeCriteria();
            return enrollmentTypeCriteria = EnrollmentConfigurationDAL.GetEnrollmentTypeCriteria(AccountTypeID);
        }

        public long InsertAccountType(AccountType EnrollmentType, List<long> PropertyIds, long MenuID)
        {
            return EnrollmentConfigurationDAL.InsertAccountType(EnrollmentType, PropertyIds, MenuID);
        }

        public long UpdateAccountType(AccountType EnrollmentType, List<long> PropertyIds, long MenuID)
        {
            return EnrollmentConfigurationDAL.UpdateAccountType(EnrollmentType, PropertyIds, MenuID);
        }

        public bool InsertEnrollmentTypeCriteria(EnrollmentTypeCriteria EnrollmentTypeCriteria)
        {
            return EnrollmentConfigurationDAL.InsertEnrollmentTypeCriteria(EnrollmentTypeCriteria);
        }

        public bool UpdateEnrollmentTypeCriteria(EnrollmentTypeCriteria EnrollmentType)
        {
            return EnrollmentConfigurationDAL.UpdateEnrollmentTypeCriteria(EnrollmentType);
        }

        #endregion Enrollment Type

        #region Duplicate Criteria
        public DuplicateCriteria GetDuplicateCriteria()
        {
            return EnrollmentConfigurationDAL.GetDuplicateCriteria();
        }

        public long InsertDuplicateCriteria(DuplicateCriteria duplicateCriteria)
        {
            return EnrollmentConfigurationDAL.InsertDuplicateCriteria(duplicateCriteria);
        }

        #endregion

        #region Other Criteria

        public OtherCriteria GetOtherCriteria()
        {
            OtherCriteria otherCriteria = EnrollmentConfigurationDAL.GetOtherCriteria();
            if (otherCriteria.ExceptionCount > 0)
                otherCriteria.enrollmentException = EnrollmentConfigurationDAL.GetEnrollmentException();
            return otherCriteria;
        }

        public List<EnrollmentException> GetEnrollmentException()
        {
            List<EnrollmentException> lstEnrollmentException = EnrollmentConfigurationDAL.GetEnrollmentException();
            return lstEnrollmentException;
        }

        public List<ExceptionProperty> GetAllProperties()
        {
            return EnrollmentConfigurationDAL.GetAllProperties();
        }

        public DataSet GetAddressType()
        {
            dsEnrollmentConfiguration = EnrollmentConfigurationDAL.GetAddressType();
            return dsEnrollmentConfiguration;
        }

        public DataSet GetCountryCode()
        {
            dsEnrollmentConfiguration = EnrollmentConfigurationDAL.GetCountryCode();
            return dsEnrollmentConfiguration;
        }

        public long InsertOtherCriteria(OtherCriteria otherCriteria)
        {
            return EnrollmentConfigurationDAL.InsertOtherCriteria(otherCriteria);
        }

        public long InsertException(List<EnrollmentException> lstEnrollmentException, string strUserName)
        {
            return EnrollmentConfigurationDAL.InsertException(lstEnrollmentException, strUserName);
        }

        public long InsertPOBOXAddressType(List<long> AddressTypeID)
        {
            return EnrollmentConfigurationDAL.InsertPOBOXAddressType(AddressTypeID);
        }
        #endregion

        #region Identification Criteria
        public DataSet GetIdentificationType(string filterValue)
        {
            dsEnrollmentConfiguration = EnrollmentConfigurationDAL.GetIdentificationType(filterValue);
            return dsEnrollmentConfiguration;
        }

        public List<IdentificationTypeField> GetIdentificationFields(long IdentificationMasterID)
        {
            return EnrollmentConfigurationDAL.GetIdentificationFields(IdentificationMasterID);
        }

        public long InsertIdentificationCriteria(IdentificationCriteria identificationCriteria)
        {
            return EnrollmentConfigurationDAL.InsertIdentificationCriteria(identificationCriteria);
        }
        #endregion

        #region Enrollment Defaults

        public DataSet GetTelephoneType()
        {
            return _enrollmentConfigurationDAL.GetTelephoneType();
        }

        public DataSet GetEmailType()
        {
            return _enrollmentConfigurationDAL.GetEmailType();
        }

        public long InsertOrUpdateEnrollmentDefault(List<EnrollmentDefault> enrollmentDefaultsList, long userId, long MenuID)
        {
            return _enrollmentConfigurationDAL.InsertOrUpdateEnrollmentDefaults(enrollmentDefaultsList, userId, MenuID);
        }

        public List<EnrollmentDefault> GetEnrollmentDefault()
        {
            List<EnrollmentDefault> enrollmentDefaultsList = _enrollmentConfigurationDAL.GetEnrollmentDefault();
            return enrollmentDefaultsList;
        }

        #endregion

    }
}

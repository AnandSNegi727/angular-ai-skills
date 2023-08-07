using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using BUSINESS.Config;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utitlity;
using Microsoft.Practices.EnterpriseLibrary.Data;
using Entity;
using ATI.Loyalty.Common.Shared;

namespace ATI.Loyalty.WebApp.Business
{

    public class UpdateContactInformationDAL
    {
        # region Email
        /// <summary>
        /// update contact information for Email logic:sunil
        /// </summary>
        /// <param name="email"></param>
        /// <returns></returns>
        public static long UpdateContactInformationEmail(PlayerEmail email)
        {
            long emailId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_Email_Update");
            db.AddInParameter(dbCommand, "@PlayerEmailID", DbType.Int64, email.ID);
            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, email.PlayerId);
            db.AddInParameter(dbCommand, "@EmailAddress", DbType.String, email.EmailAddress);
            if (email.EmailTypeId != 0)
                db.AddInParameter(dbCommand, "@EmailTypeID", DbType.String, email.EmailTypeId);
            db.AddInParameter(dbCommand, "@Primary", DbType.Boolean, email.Primary);
            if (email.GlobalPrefrence != null)
                db.AddInParameter(dbCommand, "@GlobalPrefrence", DbType.Boolean, email.GlobalPrefrence);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, email.Active);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, email.UpdatedBy);
            db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, email.UpdatedDate);
            db.AddInParameter(dbCommand, "@BadEmail", DbType.Boolean, email.BadEmail);
            db.AddInParameter(dbCommand, "@OptIn", DbType.Boolean, email.OptIn);
            db.AddInParameter(dbCommand, "@Preferred", DbType.Boolean, email.Preferred);
            db.AddInParameter(dbCommand, "@ContactStatusTypeID", DbType.Int64, email.ContactStatusTypeID);
            db.AddInParameter(dbCommand, "@source", DbType.String, StaticGlobalValues._source);
            db.AddInParameter(dbCommand, "@sourcePropertyID", DbType.Int64, email.sourcePropertyID);
            db.AddInParameter(dbCommand, "@userId", DbType.String, email.userId);
            db.AddInParameter(dbCommand, "@authorizerID", DbType.String, email.authorizerID);
            db.AddInParameter(dbCommand, "@transactionDate", DbType.DateTime, DateTime.Now);
            db.AddInParameter(dbCommand, "@ContactVerificationStatusId", DbType.Byte, email.ContactVerificationStatusId);
            db.AddInParameter(dbCommand, "@EnableContactVerificationFlag", DbType.Boolean, StaticGlobalInfo.objConfigInfo.ENABLECONTACTVERIFICATION);
            try
            {
                emailId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateContactInformationEmail", "UpdateContactInformationDAL", ex.Message);
            }
            return emailId;
        }

        public static long InsertContactInformationEmail(PlayerEmail email)
        {
            long emailId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_Email_Insert");
            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, email.PlayerId);
            db.AddInParameter(dbCommand, "@EmailAddress", DbType.String, email.EmailAddress);
            db.AddInParameter(dbCommand, "@EmailTypeID", DbType.String, email.EmailTypeId);
            db.AddInParameter(dbCommand, "@Primary", DbType.Boolean, email.Primary);
            db.AddInParameter(dbCommand, "@GlobalPrefrence", DbType.Boolean, email.GlobalPrefrence);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, email.Active);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, email.UpdatedBy);
            db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, email.UpdatedDate);
            db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, email.CreatedBy);
            db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, email.CreatedDate);
            db.AddInParameter(dbCommand, "@BadEmail", DbType.Boolean, email.BadEmail);
            db.AddInParameter(dbCommand, "@OptIn", DbType.Boolean, email.OptIn);
            db.AddInParameter(dbCommand, "@Preferred", DbType.Boolean, email.Preferred);
            db.AddInParameter(dbCommand, "@ContactStatusTypeID", DbType.Int64, email.ContactStatusTypeID);
            db.AddInParameter(dbCommand, "@source", DbType.String, StaticGlobalValues._source);
            db.AddInParameter(dbCommand, "@sourcePropertyID", DbType.Int64, email.sourcePropertyID);
            db.AddInParameter(dbCommand, "@userId", DbType.String, email.userId);
            db.AddInParameter(dbCommand, "@authorizerID", DbType.String, email.authorizerID);
            db.AddInParameter(dbCommand, "@transactionDate", DbType.DateTime, DateTime.Now);
            db.AddInParameter(dbCommand, "@ContactVerificationStatusId", DbType.Byte, email.ContactVerificationStatusId);
            db.AddInParameter(dbCommand, "@EnableContactVerificationFlag", DbType.Boolean, StaticGlobalInfo.objConfigInfo.ENABLECONTACTVERIFICATION);
            try
            {
                emailId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateContactInformationEmail", "UpdateContactInformationDAL", ex.Message);
            }
            return emailId;
        }

        public static DataSet GetEmailTypeList(long? propertyId = null, long? EmailTypeID = null)
        {
            DataSet dsSysnc = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_EmailType_GetAll");
            db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, propertyId);
            db.AddInParameter(dbCommand, "@EmailTypeID", DbType.Int64, EmailTypeID);
            try
            {
                dsSysnc = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetEmailTypeList", "PlayerDAL", ex.Message);
            }

            return dsSysnc;

        }

        # endregion Email

        # region Mail
        /// <summary>
        /// Timeframe overlapping
        /// </summary>        
        /// <returns></returns>
        public static bool IsTimeFrameOverlap(long playerId, long playerAddrId, DateTime startDate,DateTime endDate)
        {
            bool _return = true;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_Address_TimeFrameOverlap");
            db.AddInParameter(dbCommand, "@PlayerAddrID", DbType.Int64, playerAddrId);
            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerId);
            db.AddInParameter(dbCommand, "@StartDate", DbType.DateTime, startDate);
            db.AddInParameter(dbCommand, "@EndDate", DbType.DateTime, endDate); 
            try
            {
                _return = Convert.ToBoolean(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("IsTimeFrameOverlap", "UpdateContactInformationDAL", ex.Message);
            }
            return _return;
        }

        public static DataSet GetCountryCodeList(long? propertyId = null, long? CountryCodeId = null)
        {
            DataSet dsSysnc = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_CountryCode_GetAllByCountryCode");
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, true);
            db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, propertyId);
            db.AddInParameter(dbCommand, "@CountryCodeID", DbType.Int64, CountryCodeId);
            try
            {
                dsSysnc = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetCountryCodeList", "UpdateContactInfoDAL", ex.Message);
            }

            return dsSysnc;

        }

        public static DataSet GetStateCodeList(long? countryCodeId = null)
        {
            DataSet dsSysnc = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_StateCode_GetAll");
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, true);
            db.AddInParameter(dbCommand, "@CountryCodeId", DbType.Int64, countryCodeId);
            try
            {
                dsSysnc = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetStateCodeList", "PlayerDAL", ex.Message);
            }

            return dsSysnc;

        }

        public static DataSet GetAddressTypeList(long? propertyId = null, long? AddressTypeID = null)
        {
            DataSet dsSysnc = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_AddressType_GetAll_ByPropertyID");

            db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, propertyId);
            db.AddInParameter(dbCommand, "@AddressTypeID", DbType.Int64, AddressTypeID);
            try
            {
                dsSysnc = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetAddressTypeList", "PlayerDAL", ex.Message);
            }

            return dsSysnc;

        }

        public static List<PlayerAddress> getAddress(string str_UniversalPlayerID, long playerAddrID)
        {
            List<PlayerAddress> lstObjPlayerInfo = new List<PlayerAddress>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_Address_Get");
            if (str_UniversalPlayerID != "")
            {
                db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.String, str_UniversalPlayerID);
                db.AddInParameter(dbCommand, "@PlayerAddrID", DbType.Int64, playerAddrID);
            }

            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    lstObjPlayerInfo = ReadAddress(dataReader);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("getPlayerAddressByAdressID", "PlayerDAL", ex.Message);
            }

            return lstObjPlayerInfo;
        }

        /// <summary>
        /// update contact information Mail
        /// </summary>
        /// <param name="address"></param>
        /// <returns></returns>
        public static long UpdateContactInformationMailDefault(PlayerAddress address)
        {
            long addressId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_Address_Update");
            db.AddInParameter(dbCommand, "@PlayerAddrID", DbType.Int64, address.ID);
            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, address.PlayerId);
            if (address.AddressTypeID != 0)
                db.AddInParameter(dbCommand, "@AddressTypeID", DbType.Int64, address.AddressTypeID);
            db.AddInParameter(dbCommand, "@Address1", DbType.String, address.Address1);
            db.AddInParameter(dbCommand, "@Address2", DbType.String, address.Address2);
            db.AddInParameter(dbCommand, "@City", DbType.String, address.City);
            db.AddInParameter(dbCommand, "@StateCodeID", DbType.String, address.StateCodeID);
            db.AddInParameter(dbCommand, "@ZipCode", DbType.String, address.ZipCode);
            db.AddInParameter(dbCommand, "@ZipPlusFour", DbType.String, address.ZipPlusFour);
            if (address.CountryCodeID > 0)
                db.AddInParameter(dbCommand, "@CountryCodeID", DbType.String, address.CountryCodeID);
            db.AddInParameter(dbCommand, "@Primary", DbType.Boolean, true);
            if (address.GlobalPrefrence != null)
                db.AddInParameter(dbCommand, "@GlobalPrefrence", DbType.Boolean, address.GlobalPrefrence);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, address.Active);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, address.UpdatedBy);
            db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, address.UpdatedDate);
            db.AddInParameter(dbCommand, "@BadAddress", DbType.Boolean, address.Bad);
            db.AddInParameter(dbCommand, "@OptIn", DbType.Boolean, address.OptIn);
            db.AddInParameter(dbCommand, "@Preferred", DbType.Boolean, address.Preferred);
            db.AddInParameter(dbCommand, "@source", DbType.String, StaticGlobalValues._source);
            db.AddInParameter(dbCommand, "@sourcePropertyID", DbType.Int64, address.sourcePropertyID);
            db.AddInParameter(dbCommand, "@userId", DbType.String, address.userId);
            db.AddInParameter(dbCommand, "@authorizerID", DbType.String, address.authorizerID);
            db.AddInParameter(dbCommand, "@transactionDate", DbType.DateTime, DateTime.Now);
            db.AddInParameter(dbCommand, "@ContactVerificationStatusId", DbType.Byte, address.ContactVerificationStatusId);
            db.AddInParameter(dbCommand, "@EnableContactVerificationFlag", DbType.Boolean, StaticGlobalInfo.objConfigInfo.ENABLECONTACTVERIFICATION);
            if (address.IsTempAddress)
            {
                db.AddInParameter(dbCommand, "@IsTemporary", DbType.String, address.IsTempAddress);
                db.AddInParameter(dbCommand, "@ValidFrom", DbType.String, address.TempAddressStartDateTime);
                db.AddInParameter(dbCommand, "@ValidTo", DbType.String, address.TempAddressEndDateTime);
            }
            try
            {
                addressId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateContactInformationMailDefault", "UpdateContactInformationDAL", ex.Message);
            }
            return addressId;
        }

        /// <summary>
        /// Inserts the contact information mail default.
        /// </summary>
        /// <param name="address">The address.</param>
        /// <returns></returns>
        public static long InsertContactInformationMailDefault(PlayerAddress address)
        {
            long addressId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_Address_Insert");
            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, address.PlayerId);
            db.AddInParameter(dbCommand, "@AddressTypeID", DbType.Int64, address.AddressTypeID);
            db.AddInParameter(dbCommand, "@Address1", DbType.String, address.Address1);
            db.AddInParameter(dbCommand, "@Address2", DbType.String, address.Address2);
            db.AddInParameter(dbCommand, "@City", DbType.String, address.City);
            db.AddInParameter(dbCommand, "@StateCodeID", DbType.String, address.StateCodeID);
            db.AddInParameter(dbCommand, "@ZipCode", DbType.String, address.ZipCode);
            db.AddInParameter(dbCommand, "@ZipPlusFour", DbType.String, address.ZipPlusFour);
            if (address.CountryCodeID > 0)
                 db.AddInParameter(dbCommand, "@CountryCodeID", DbType.String, address.CountryCodeID);
            db.AddInParameter(dbCommand, "@Primary", DbType.Boolean, true);
            db.AddInParameter(dbCommand, "@Preferred", DbType.Boolean, address.Preferred);
            db.AddInParameter(dbCommand, "@GlobalPrefrence", DbType.Boolean, address.GlobalPrefrence);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, address.Active);
            db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, address.CreatedBy);
            db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, address.CreatedDate);
            db.AddInParameter(dbCommand, "@BadAddress", DbType.Boolean, address.Bad);
            db.AddInParameter(dbCommand, "@OptIn", DbType.Boolean, address.OptIn);
            db.AddInParameter(dbCommand, "@source", DbType.String, StaticGlobalValues._source);
            db.AddInParameter(dbCommand, "@sourcePropertyID", DbType.Int64, address.sourcePropertyID);
            db.AddInParameter(dbCommand, "@userId", DbType.String, address.userId);
            db.AddInParameter(dbCommand, "@authorizerID", DbType.String, address.authorizerID);
            db.AddInParameter(dbCommand, "@transactionDate", DbType.DateTime, DateTime.Now);
            db.AddInParameter(dbCommand, "@ContactVerificationStatusId", DbType.Byte, address.ContactVerificationStatusId);
            db.AddInParameter(dbCommand, "@EnableContactVerificationFlag", DbType.Boolean, StaticGlobalInfo.objConfigInfo.ENABLECONTACTVERIFICATION);

            if (address.IsTempAddress)
            {
                db.AddInParameter(dbCommand, "@IsTemporary", DbType.String, address.IsTempAddress);
                db.AddInParameter(dbCommand, "@ValidFrom", DbType.String, address.TempAddressStartDateTime);
                db.AddInParameter(dbCommand, "@ValidTo", DbType.String, address.TempAddressEndDateTime);
            }
            try
            {
                addressId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertContactInformationMailDefault", "UpdateContactInformationDAL", ex.Message);
            }
            return addressId;
        }

        private static List<PlayerAddress> ReadAddress(IDataReader dataReader)
        {
            List<PlayerAddress> lstPlayerAddressInfo = new List<PlayerAddress>();
            try
            {
                if (dataReader != null)
                {
                    while (dataReader.Read())
                    {
                        var objPlayerAddressInfo = new PlayerAddress
                        {
                            ID = DataParser.GetSafeLong(dataReader, "PlayerAddrID", 0),
                            Address1 = DataParser.GetSafeString(dataReader, "Address1", string.Empty),
                            Address2 = DataParser.GetSafeString(dataReader, "Address2", string.Empty),
                            Address3 = DataParser.GetSafeString(dataReader, "Address3", string.Empty),
                            AddressTypeID = DataParser.GetSafeLong(dataReader, "AddressTypeID", 0),
                            Primary = DataParser.GetSafeBool(dataReader, "Primary", false),
                            Preferred = DataParser.GetSafeBool(dataReader, "Preferred", false),
                            Active = DataParser.GetSafeBool(dataReader, "Active", false),
                            GlobalPrefrence = DataParser.GetSafeBool(dataReader, "GlobalPrefrence", false),
                            City = DataParser.GetSafeString(dataReader, "City", string.Empty),
                            ZipCode = DataParser.GetSafeString(dataReader, "ZipCode", string.Empty),
                            ZipPlusFour = DataParser.GetSafeString(dataReader, "ZipPlusFour", string.Empty),
                            StateCodeID = DataParser.GetSafeLong(dataReader, "stateCodeID", 0),
                            CountryCodeID = DataParser.GetSafeLong(dataReader, "CountryCodeID1", 0),
                            Bad = DataParser.GetSafeBool(dataReader, "BadAddress", false),
                            OptIn = DataParser.GetSafeBool(dataReader, "OptIn", false),
                            PropertyId = DataParser.GetSafeLong(dataReader, "PropertyId", 0),
                            TempAddressStartDateTime = DataParser.GetSafeDateTime(dataReader,
                                "ValidFrom", DateTime.MinValue),
                            TempAddressEndDateTime = DataParser.GetSafeDateTime(dataReader,
                            "ValidTo", DateTime.MinValue),
                            IsTempAddress = (DataParser.GetSafeDateTime(dataReader,
                                "ValidFrom", DateTime.MinValue) != DateTime.MinValue),
                            ContactVerificationStatusId = DataParser.GetSafeByte(dataReader, "ContactVerificationStatusID",1),
                        };

                        lstPlayerAddressInfo.Add(objPlayerAddressInfo);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ReadPlayerAddressInfo", "PlayerDAL", ex.Message);
            }
            return lstPlayerAddressInfo;
        }
        #endregion Mail

        #region Telephone
        public static DataSet GetPhoneTypeList(long? propertyId = null, long? phoneTypeID = null)
        {
            DataSet dsSysnc = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_PhoneType_GetAll");
            db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, propertyId);
            db.AddInParameter(dbCommand, "@PhoneTypeID", DbType.Int64, phoneTypeID);
            try
            {
                dsSysnc = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPhoneTypeList", "UpdateContactInfoDAL", ex.Message);
            }

            return dsSysnc;

        }

        public static long UpdatePlayerPhone(PlayerPhone phone)
        {
            long phoneId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_Phone_Update");
            db.AddInParameter(dbCommand, "@PlayerID", DbType.String, phone.PlayerId);
            db.AddInParameter(dbCommand, "@PlayerPhoneID", DbType.Int64, phone.ID);
            db.AddInParameter(dbCommand, "@PhoneNumber", DbType.String, phone.PhoneNumber);
            if (phone.PhoneAreaCode != null)
            {
                db.AddInParameter(dbCommand, "@PhoneAreaCode", DbType.String, phone.PhoneAreaCode);
            }        
            if (phone.PhoneTypeID != 0)
            {
                db.AddInParameter(dbCommand, "@PhoneTypeID", DbType.Int64, phone.PhoneTypeID);
            }              
            db.AddInParameter(dbCommand, "@Primary", DbType.Boolean, true);
            db.AddInParameter(dbCommand, "@Preferred", DbType.Boolean, phone.Preferred);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, phone.Active);           
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, phone.UpdatedBy);
            db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, phone.UpdatedDate);
            if (phone.GlobalPrefrence != null)
            {
                db.AddInParameter(dbCommand, "@GlobalPrefrence", DbType.Boolean, phone.GlobalPrefrence);
            }               
            db.AddInParameter(dbCommand, "@BadPhone", DbType.Boolean, phone.BadPhone);
            db.AddInParameter(dbCommand, "@OptIn", DbType.Boolean, phone.OptIn);
            db.AddInParameter(dbCommand, "@source", DbType.String, StaticGlobalValues._source);
            db.AddInParameter(dbCommand, "@sourcePropertyID", DbType.Int64, phone.sourcePropertyID);
            db.AddInParameter(dbCommand, "@userId", DbType.String, phone.userId);
            db.AddInParameter(dbCommand, "@authorizerID", DbType.String, phone.authorizerID);
            db.AddInParameter(dbCommand, "@transactionDate", DbType.DateTime, DateTime.Now);
            db.AddInParameter(dbCommand, "@ContactStatusTypeID", DbType.Int64, phone.ContactStatusTypeID);
            try
            {
                phoneId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdatePlayerPhone", "UpdateContactInfoDal", ex.Message);
            }
            return phoneId;
        }

        public static long InsertPlayerPhone(PlayerPhone phone)
        {
            long phoneId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_Phone_Insert");
            db.AddInParameter(dbCommand, "@PlayerID", DbType.String, phone.PlayerId);
            db.AddInParameter(dbCommand, "@PhoneNumber", DbType.String, phone.PhoneNumber);
            if (phone.PhoneAreaCode != null)
            {
                db.AddInParameter(dbCommand, "@PhoneAreaCode", DbType.String, phone.PhoneAreaCode);
            }            
            db.AddInParameter(dbCommand, "@PhoneTypeID", DbType.Int64, phone.PhoneTypeID);
            db.AddInParameter(dbCommand, "@Primary", DbType.Boolean, true);
            db.AddInParameter(dbCommand, "@Preferred", DbType.Boolean, phone.Preferred);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, phone.Active);
            db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, phone.CreatedBy);
            db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, phone.CreatedDate);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, phone.UpdatedBy);
            db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, phone.UpdatedDate);
            db.AddInParameter(dbCommand, "@GlobalPrefrence", DbType.Boolean, phone.GlobalPrefrence);
            db.AddInParameter(dbCommand, "@BadPhone", DbType.Boolean, phone.BadPhone);
            db.AddInParameter(dbCommand, "@OptIn", DbType.Boolean, phone.OptIn);
            db.AddInParameter(dbCommand, "@source", DbType.String, StaticGlobalValues._source);
            db.AddInParameter(dbCommand, "@sourcePropertyID", DbType.Int64, phone.sourcePropertyID);
            db.AddInParameter(dbCommand, "@userId", DbType.String, phone.userId);
            db.AddInParameter(dbCommand, "@authorizerID", DbType.String, phone.authorizerID);
            db.AddInParameter(dbCommand, "@transactionDate", DbType.DateTime, DateTime.Now);
            db.AddInParameter(dbCommand, "@ContactStatusTypeID", DbType.String, phone.ContactStatusTypeID);

            try
            {
                phoneId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdatePlayerPhone", "UpdateContactInfoDal", ex.Message);
            }
            return phoneId;
        }

        #endregion

        #region SMS
        public static long UpdateContactInfoSMS(ContactSMS ContactSMS)
        {
            long saved = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("[dbo].[usp_UC_PL_Sms_Update]");
            db.AddInParameter(dbCommand, "@PLayerSmsID", DbType.Int64, ContactSMS.PlayerSMSID);
            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, ContactSMS.PlayerID);
            db.AddInParameter(dbCommand, "@SmsNumber", DbType.String, ContactSMS.Number);
            if (ContactSMS.SmsTypeID != 0)
                db.AddInParameter(dbCommand, "@SmsTypeID", DbType.Int64, ContactSMS.SmsTypeID);
            db.AddInParameter(dbCommand, "@Primary", DbType.Boolean, true);
            db.AddInParameter(dbCommand, "@Preferred", DbType.Boolean, ContactSMS.Preferred);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, ContactSMS.Status);
            if (ContactSMS.GlobalPreferences != null)
                db.AddInParameter(dbCommand, "@GlobalPrefrence", DbType.Boolean, ContactSMS.GlobalPreferences);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, ContactSMS.UpdatedBy);
            db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, ContactSMS.UpdatedDate);
            db.AddInParameter(dbCommand, "@BadSMS", DbType.Boolean, ContactSMS.BadSMS);
            db.AddInParameter(dbCommand, "@OptIn", DbType.Boolean, ContactSMS.OptIn);
            db.AddInParameter(dbCommand, "@ContactStatusTypeID", DbType.Int64, ContactSMS.ContactStatusTypeID);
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
                ErrorLoggerDAL.ErrorLog("GetSMSDetails", "CompDAL", ex.Message);
            }
            return saved;
        }

        public static long InsertContactInfoSMS(ContactSMS ContactSMS)
        {
            long saved = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("[dbo].[usp_UC_PL_Sms_Insert]");
            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, ContactSMS.PlayerID);
            db.AddInParameter(dbCommand, "@SmsNumber", DbType.String, ContactSMS.Number);
            db.AddInParameter(dbCommand, "@SmsTypeID", DbType.Int64, ContactSMS.SmsTypeID);
            db.AddInParameter(dbCommand, "@Primary", DbType.Boolean, true);
            db.AddInParameter(dbCommand, "@Preferred", DbType.Boolean, ContactSMS.Preferred);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, ContactSMS.Status);
            db.AddInParameter(dbCommand, "@GlobalPrefrence", DbType.Boolean, ContactSMS.GlobalPreferences);
            db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, ContactSMS.CreatedBy);
            db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, ContactSMS.CreatedDate);
            db.AddInParameter(dbCommand, "@BadSMS", DbType.Boolean, ContactSMS.BadSMS);
            db.AddInParameter(dbCommand, "@OptIn", DbType.Boolean, ContactSMS.OptIn);
            db.AddInParameter(dbCommand, "@ContactStatusTypeID", DbType.Int64, ContactSMS.ContactStatusTypeID); 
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
                ErrorLoggerDAL.ErrorLog("GetSMSDetails", "CompDAL", ex.Message);
            }
            return saved;
        }

        public static DataSet GetSMSTypeList()
        {
            DataSet dsSMSList = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("[dbo].[usp_UC_X_SmsType_GetAll]");
            try
            {
                dsSMSList = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetSMSTypeList", "Update Contact InfoDAL", ex.Message);
            }

            return dsSMSList;

        }
        #endregion

        #region Social
        public static long UpdateContactInfoSocial(ContactSocial ContactSocial)
        {
            long saved = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("[dbo].[usp_UC_PL_Social_Update]");
            db.AddInParameter(dbCommand, "@PlayerSocialID", DbType.Int64, ContactSocial.PlayerSocialID);
            if (ContactSocial.SocialTypeID != 0)
                db.AddInParameter(dbCommand, "@SocialTypeID", DbType.Int64, ContactSocial.SocialTypeID);
            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, ContactSocial.PlayerID);
            db.AddInParameter(dbCommand, "@AccountIdentifier", DbType.String, ContactSocial.AccountIdentifier);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, ContactSocial.Status);
            db.AddInParameter(dbCommand, "@Primary", DbType.Boolean, true);
            db.AddInParameter(dbCommand, "@Preferred", DbType.Boolean, ContactSocial.Preferred);
            if (ContactSocial.GlobalPreferences != null)
                db.AddInParameter(dbCommand, "@GlobalPrefrence", DbType.Boolean, ContactSocial.GlobalPreferences);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, ContactSocial.UpdatedBy);
            db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, ContactSocial.UpdatedDate);
            db.AddInParameter(dbCommand, "@BadSocial", DbType.Boolean, ContactSocial.BadSocial);
            db.AddInParameter(dbCommand, "@OptIn", DbType.Boolean, ContactSocial.OptIn);
            db.AddInParameter(dbCommand, "@ContactStatusTypeID", DbType.Int64, ContactSocial.ContactStatusTypeID);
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
                ErrorLoggerDAL.ErrorLog("UpdateContactInfoSocial", "UpdateContactInformationDAL", ex.Message);
            }
            return saved;
        }

        public static long InsertContactInfoSocial(ContactSocial ContactSocial)
        {
            long saved = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("[dbo].[usp_UC_PL_Social_Insert]");
            db.AddInParameter(dbCommand, "@SocialTypeID", DbType.Int64, ContactSocial.SocialTypeID);
            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, ContactSocial.PlayerID);
            db.AddInParameter(dbCommand, "@AccountIdentifier", DbType.String, ContactSocial.AccountIdentifier);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, ContactSocial.Status);
            db.AddInParameter(dbCommand, "@Primary", DbType.Boolean, true);
            db.AddInParameter(dbCommand, "@Preferred", DbType.Boolean, ContactSocial.Preferred);
            db.AddInParameter(dbCommand, "@GlobalPrefrence", DbType.Boolean, ContactSocial.GlobalPreferences);
            db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, ContactSocial.CreatedBy);
            db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, ContactSocial.CreatedDate);
            db.AddInParameter(dbCommand, "@BadSocial", DbType.Boolean, ContactSocial.BadSocial);
            db.AddInParameter(dbCommand, "@OptIn", DbType.Boolean, ContactSocial.OptIn);
            db.AddInParameter(dbCommand, "@ContactStatusTypeID", DbType.Int64, ContactSocial.ContactStatusTypeID);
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
                ErrorLoggerDAL.ErrorLog("InsertContactInfoSocial", "UpdateContactInformationDAL", ex.Message);
            }
            return saved;
        }

        public static DataSet GetSocialTypeList()
        {
            DataSet dsSocialList = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("[dbo].[usp_UC_X_SocialType_GetAll]");
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, true);
            try
            {
                dsSocialList = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetSocialTypeList", "UpdateContactInfoDAL", ex.Message);
            }

            return dsSocialList;
        }
        #endregion

        #region Manage Contact Info
        public static List<PlayerAddress> GetPlayerAddress(long playerId)
        {
            List<PlayerAddress> lstObjPlayerInfo = new List<PlayerAddress>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_Address_Get");
            if (playerId >0)
            {
                db.AddInParameter(dbCommand, "@playerId", DbType.Int64, playerId);
            }

            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    lstObjPlayerInfo = ReadPlayerAddress(dataReader);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("getPlayerAddressByAdressID", "PlayerDAL", ex.Message);
            }

            return lstObjPlayerInfo;
        }
        private static List<PlayerAddress> ReadPlayerAddress(IDataReader dataReader)
        {
            List<PlayerAddress> lstPlayerAddressInfo = new List<PlayerAddress>();
            try
            {
                if (dataReader != null)
                {
                    while (dataReader.Read())
                    {
                        PlayerAddress objPlayerAddressInfo = new PlayerAddress();
                        objPlayerAddressInfo.ID = DataParser.GetSafeLong(dataReader, "PlayerAddrID", 0);
                        objPlayerAddressInfo.Address1 = DataParser.GetSafeString(dataReader, "Address1", string.Empty);
                        objPlayerAddressInfo.Address2 = DataParser.GetSafeString(dataReader, "Address2", string.Empty);
                        objPlayerAddressInfo.Address3 = DataParser.GetSafeString(dataReader, "Address3", string.Empty);
                        objPlayerAddressInfo.City = DataParser.GetSafeString(dataReader, "City", string.Empty);
                        objPlayerAddressInfo.ZipCode = DataParser.GetSafeString(dataReader, "ZipCode", string.Empty);
                        objPlayerAddressInfo.ZipPlusFour = DataParser.GetSafeString(dataReader, "ZipPlusFour", string.Empty);
                        objPlayerAddressInfo.CountryCode = DataParser.GetSafeString(dataReader, "CountryCodeID", string.Empty);
                        objPlayerAddressInfo.CountryCodeID = DataParser.GetSafeLong(dataReader, "CountryCodeID1", 0);
                        objPlayerAddressInfo.StateCode = DataParser.GetSafeString(dataReader, "StateCode", string.Empty);
                        objPlayerAddressInfo.AddressType = DataParser.GetSafeString(dataReader, "AddressType", string.Empty);
                        objPlayerAddressInfo.AddressTypeID = DataParser.GetSafeLong(dataReader, "AddressTypeID", 0);
                        objPlayerAddressInfo.Primary = DataParser.GetSafeBool(dataReader, "Preferred", false);
                        objPlayerAddressInfo.Active = DataParser.GetSafeBool(dataReader, "Active", false);
                        objPlayerAddressInfo.GlobalPrefrence = DataParser.GetSafeBool(dataReader, "GlobalPrefrence", false);
                        objPlayerAddressInfo.Preferred = DataParser.GetSafeBool(dataReader, "Preferred", false);
                        objPlayerAddressInfo.OptIn = DataParser.GetSafeBool(dataReader, "OptIn", false);
                        objPlayerAddressInfo.Bad = DataParser.GetSafeBool(dataReader, "BadAddress", false);
                        objPlayerAddressInfo.StateCodeID = DataParser.GetSafeLong(dataReader, "stateCodeID", 0);
                        objPlayerAddressInfo.TempAddressStartDateTime = DataParser.GetSafeDateTime(dataReader,
                            "ValidFrom", DateTime.MinValue);
                        objPlayerAddressInfo.TempAddressEndDateTime = DataParser.GetSafeDateTime(dataReader,
                            "ValidTo", DateTime.MinValue);
                        objPlayerAddressInfo.IsTempAddress = (DataParser.GetSafeDateTime(dataReader,
                            "ValidFrom", DateTime.MinValue) != DateTime.MinValue);
                        objPlayerAddressInfo.PlayerId = DataParser.GetSafeLong(dataReader, "PlayerID", 0);
                        objPlayerAddressInfo.UpdatedDate = DataParser.GetSafeDateTime(dataReader, "UpdatedDate", DateTime.Now);
                        objPlayerAddressInfo.ContactVerificationStatusId = DataParser.GetSafeByte(dataReader, "ContactVerificationStatusID", 1);
                        if (objPlayerAddressInfo.Active)
                            lstPlayerAddressInfo.Add(objPlayerAddressInfo);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ReadPlayerAddressInfo", "PlayerDAL", ex.Message);
            }
            return lstPlayerAddressInfo;
        }
        public static List<PlayerEmail> GetAllEmail(string str_UniversalPlayerID)
        {
            List<PlayerEmail> lstObjPlayerInfo = new List<PlayerEmail>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_GetEmailByUnivPlayer_ID");
            if (str_UniversalPlayerID != "")
            {
                db.AddInParameter(dbCommand, "@UnivPlayerID", DbType.String, str_UniversalPlayerID);
            }

            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    lstObjPlayerInfo = ReadPlayerEmail(dataReader);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetAllEmailInfo", "PlayerDAL", ex.Message);
            }

            return lstObjPlayerInfo;
        }
        private static List<PlayerEmail> ReadPlayerEmail(IDataReader dataReader)
        {
            List<PlayerEmail> lstPlayerEmailInfo = new List<PlayerEmail>();
            try
            {
                if (dataReader != null)
                {
                    while (dataReader.Read())
                    {
                        var objPlayerEmailInfo = new PlayerEmail
                        {
                            ID = DataParser.GetSafeLong(dataReader, "PLayerEmailID", 0),
                            EmailAddress = DataParser.GetSafeString(dataReader, "EmailAddress1", string.Empty),
                            EmailTypeId = DataParser.GetSafeLong(dataReader, "EmailTypeID", 0),
                            EmailTypeDesc = DataParser.GetSafeString(dataReader, "EmailTypeDesc", string.Empty),
                            Primary = DataParser.GetSafeBool(dataReader, "Primary", false),
                            Preferred = DataParser.GetSafeBool(dataReader, "Preferred", false),
                            Active = DataParser.GetSafeBool(dataReader, "Active", false),
                            GlobalPrefrence = DataParser.GetSafeBool(dataReader, "GlobalPrefrence", false),
                            BadEmail = DataParser.GetSafeBool(dataReader, "BadEmail", false),
                            OptIn = DataParser.GetSafeBool(dataReader, "OptIn", false),
                            ContactStatusTypeID = DataParser.GetSafeLong(dataReader, "ContactStatusTypeID", 0),
                            ContactStatusDesc = DataParser.GetSafeString(dataReader, "Description", string.Empty),
                            PlayerId = DataParser.GetSafeLong(dataReader, "PlayerID", 0),
                            UpdatedDate = DataParser.GetSafeDateTime(dataReader, "UpdatedDate", DateTime.Now),
                            ContactVerificationStatusId = DataParser.GetSafeByte(dataReader, "ContactVerificationStatusId", 0)
                        };

                        if(objPlayerEmailInfo.Active)
                            lstPlayerEmailInfo.Add(objPlayerEmailInfo);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ReadPlayerEmailInfo", "PlayerDAL", ex.Message);
            }
            return lstPlayerEmailInfo;
        }
        public static List<PlayerPhone> getPlayerPhone(string str_UniversalPlayerID)
        {
            List<PlayerPhone> lstObjPlayerInfo = new List<PlayerPhone>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_Phone_Get");
            if (str_UniversalPlayerID != "")
            {
                db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.String, str_UniversalPlayerID);
            }

            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    lstObjPlayerInfo = ReadPlayerPhone(dataReader);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("getPlayerPhoneInfo", "PlayerDAL", ex.Message);
            }

            return lstObjPlayerInfo;
        }

        public static PlayerPhone GetPhoneById(long PlayerPhoneID)
        {
            PlayerPhone playerPhone = new PlayerPhone();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_Phone_GetFirst");
            db.AddInParameter(dbCommand, "@PlayerPhoneID", DbType.Int64, PlayerPhoneID);
            using (IDataReader dataReader = db.ExecuteReader(dbCommand))
            {
                playerPhone = ReadTelephone(dataReader);
            }

            return playerPhone;

        }

        private static PlayerPhone ReadTelephone(IDataReader dataReader)
        {
            PlayerPhone playerPhone = new PlayerPhone();
            try
            {
                if (dataReader != null)
                {
                    while (dataReader.Read())
                    {

                        playerPhone = new PlayerPhone
                        {
                            PhoneAreaCode = DataParser.GetSafeString(dataReader, "PhoneAreaCode", string.Empty),
                            PhoneNumber = DataParser.GetSafeString(dataReader, "PhoneNumber", string.Empty),
                            PhoneTypeID = DataParser.GetSafeLong(dataReader, "PhoneTypeID", 0),
                            Primary = DataParser.GetSafeBool(dataReader, "Primary", false),
                            Active = DataParser.GetSafeBool(dataReader, "Active", false),
                            GlobalPrefrence = DataParser.GetSafeBool(dataReader, "GlobalPrefrence", false),
                            BadPhone = DataParser.GetSafeBool(dataReader, "BadPhone", false),
                            OptIn = DataParser.GetSafeBool(dataReader, "OptIn", false),
                            Preferred = DataParser.GetSafeBool(dataReader, "Preferred", false),                            
                            ContactStatusTypeID = DataParser.GetSafeLong(dataReader, "ContactStatusTypeID", 0)
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ReadPlayerPhoneInfo", "PlayerDAL", ex.Message);
            }
            return playerPhone;
        }

        private static List<PlayerPhone> ReadPlayerPhone(IDataReader dataReader)
        {
            List<PlayerPhone> lstPlayerAddressInfo = new List<PlayerPhone>();
            try
            {
                if (dataReader != null)
                {
                    while (dataReader.Read())
                    {
                        var objPlayerAddressInfo = new PlayerPhone
                        {
                            PhoneNumber = DataParser.GetSafeString(dataReader, "PhoneNumber1", string.Empty),
                            PhoneTypeID = DataParser.GetSafeLong(dataReader, "PhoneTypeID", 0),
                            Primary = DataParser.GetSafeBool(dataReader, "Primary", false),
                            Preferred = DataParser.GetSafeBool(dataReader, "Preferred", false),
                            ID = DataParser.GetSafeLong(dataReader, "PlayerPhoneID", 0),
                            PhoneAreaCode = DataParser.GetSafeString(dataReader, "PhoneAreaCode", string.Empty),
                            PhoneCountry = DataParser.GetSafeString(dataReader, "PhoneCountry", string.Empty),
                            Active = DataParser.GetSafeBool(dataReader, "Active", false),
                            GlobalPrefrence = DataParser.GetSafeBool(dataReader, "GlobalPrefrence", false),
                            OptIn = DataParser.GetSafeBool(dataReader, "OptIn", false),
                            BadPhone = DataParser.GetSafeBool(dataReader, "BadPhone", false),
                            PhoneTypeDesc = DataParser.GetSafeString(dataReader, "PhoneTypeDesc", string.Empty),
                            ContactStatusTypeID = DataParser.GetSafeLong(dataReader, "ContactStatusTypeID", 0),
                            ContactStatusDesc = DataParser.GetSafeString(dataReader, "Description", string.Empty),
                            PlayerId = DataParser.GetSafeLong(dataReader, "PlayerID", 0),
                            UpdatedDate = DataParser.GetSafeDateTime(dataReader, "UpdatedDate", DateTime.Now)
                        };
                        if(objPlayerAddressInfo.Active)
                            lstPlayerAddressInfo.Add(objPlayerAddressInfo);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ReadPlayerPhoneInfo", "PlayerDAL", ex.Message);
            }
            return lstPlayerAddressInfo;
        }
        public static List<ContactSMS> getPlayerSMS(long PlayerID, long? SMSID)
        {
            List<ContactSMS> lstObjPlayerInfo = new List<ContactSMS>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_SMS_GetAll");

            db.AddInParameter(dbCommand, "@PlayerID", DbType.String, PlayerID);
            if (SMSID != null)
                db.AddInParameter(dbCommand, "@PlayerSmsID", DbType.String, SMSID);
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    lstObjPlayerInfo = ReadPlayerSMS(dataReader);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("getPlayerAddressByAdressID", "PlayerDAL", ex.Message);
            }

            return lstObjPlayerInfo;
        }
        private static List<ContactSMS> ReadPlayerSMS(IDataReader dataReader)
        {
            List<ContactSMS> lstPlayerSMSInfo = new List<ContactSMS>();
            try
            {
                if (dataReader != null)
                {
                    while (dataReader.Read())
                    {
                        ContactSMS objPlayerSMS = new ContactSMS();
                        objPlayerSMS.PlayerSMSID = DataParser.GetSafeLong(dataReader, "PlayerSmsID", 0);
                        objPlayerSMS.Number = DataParser.GetSafeString(dataReader, "SmsNumber", string.Empty);
                        objPlayerSMS.SmsTypeID = DataParser.GetSafeLong(dataReader, "SmsTypeID", 0);
                        objPlayerSMS.Primary = DataParser.GetSafeBool(dataReader, "Primary", false);
                        objPlayerSMS.Preferred = DataParser.GetSafeBool(dataReader, "Preferred", false);
                        objPlayerSMS.Status = DataParser.GetSafeBool(dataReader, "Active", false);
                        objPlayerSMS.Type = DataParser.GetSafeString(dataReader, "SmsType", string.Empty);
                        objPlayerSMS.GlobalPreferences = DataParser.GetSafeBool(dataReader, "GlobalPrefrence", false);
                        objPlayerSMS.BadSMS = DataParser.GetSafeBool(dataReader, "BadSMS", false);
                        objPlayerSMS.OptIn = DataParser.GetSafeBool(dataReader, "OptIn", false);
                        objPlayerSMS.ContactStatusTypeID = DataParser.GetSafeLong(dataReader, "ContactStatusTypeID", 0);
                        objPlayerSMS.ContactStatusDesc = DataParser.GetSafeString(dataReader, "Description", string.Empty);
                        objPlayerSMS.PlayerID = DataParser.GetSafeLong(dataReader, "PlayerID", 0);
                        objPlayerSMS.UpdatedDate = DataParser.GetSafeDateTime(dataReader, "UpdatedDate", DateTime.Now);
                        if (objPlayerSMS.Status)
                            lstPlayerSMSInfo.Add(objPlayerSMS);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ReadPlayerAddressInfo", "PlayerDAL", ex.Message);
            }
            return lstPlayerSMSInfo;
        }
        public static List<ContactSocial> getPlayerSocial(long PlayerID, long? SocialID)
        {
            List<ContactSocial> lstObjPlayerInfo = new List<ContactSocial>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_SOCIAL_GetAll");

            db.AddInParameter(dbCommand, "@PlayerID", DbType.String, PlayerID);
            if (SocialID != null)
                db.AddInParameter(dbCommand, "@PlayerSocialID", DbType.String, SocialID);
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    lstObjPlayerInfo = ReadPlayerSocial(dataReader);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("getPlayerAddressByAdressID", "PlayerDAL", ex.Message);
            }

            return lstObjPlayerInfo;
        }
        private static List<ContactSocial> ReadPlayerSocial(IDataReader dataReader)
        {
            List<ContactSocial> lstPlayerSocialInfo = new List<ContactSocial>();
            try
            {
                if (dataReader != null)
                {
                    while (dataReader.Read())
                    {
                        ContactSocial objPlayerSocial = new ContactSocial();
                        objPlayerSocial.PlayerSocialID = DataParser.GetSafeLong(dataReader, "PlayerSocialID", 0);
                        objPlayerSocial.AccountIdentifier = DataParser.GetSafeString(dataReader, "AccountIdentifier", string.Empty);
                        objPlayerSocial.Preferred = DataParser.GetSafeBool(dataReader, "Preferred", false);
                        objPlayerSocial.Primary = DataParser.GetSafeBool(dataReader, "Primary", false);
                        objPlayerSocial.SocialTypeID = DataParser.GetSafeLong(dataReader, "SocialTypeID", 0);
                        objPlayerSocial.Status = DataParser.GetSafeBool(dataReader, "Active", false);
                        objPlayerSocial.Type = DataParser.GetSafeString(dataReader, "SocialType", string.Empty);
                        objPlayerSocial.GlobalPreferences = DataParser.GetSafeBool(dataReader, "GlobalPrefrence", false);
                        objPlayerSocial.BadSocial = DataParser.GetSafeBool(dataReader, "BadSocial", false);
                        objPlayerSocial.OptIn = DataParser.GetSafeBool(dataReader, "OptIn", false);
                        objPlayerSocial.ContactStatusTypeID = DataParser.GetSafeLong(dataReader, "ContactStatusTypeID", 0);
                        objPlayerSocial.ContactStatusDesc = DataParser.GetSafeString(dataReader, "Description", string.Empty);
                        objPlayerSocial.PlayerID = DataParser.GetSafeLong(dataReader, "PlayerID", 0);
                        objPlayerSocial.UpdatedDate = DataParser.GetSafeDateTime(dataReader, "UpdatedDate", DateTime.Now);
                        if (objPlayerSocial.Status)
                            lstPlayerSocialInfo.Add(objPlayerSocial);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ReadPlayerAddressInfo", "PlayerDAL", ex.Message);
            }
            return lstPlayerSocialInfo;
        }

        public static long GetPropertyId(long PlayerId)
        {
            long enrollPropertyID = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("[dbo].[UC_PL_GetEnrollPropertyID]");
            db.AddInParameter(dbCommand, "@PlayerId", DbType.Int64, PlayerId);
            try
            {
                enrollPropertyID = (long)db.ExecuteScalar(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPropertyId", "PlayerDAL", ex.Message);
            }

            return enrollPropertyID;

        }

        #endregion
    }
}
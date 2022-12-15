using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Web;
using BUSINESS.SyncPlayer;
using Entity;
using ATI.Loyalty.Common.Enrollment;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utitlity;
using Microsoft.Practices.EnterpriseLibrary.Data;
using ATI.Loyalty.Common.Business.System.Common;
using CommonSharedEntity = ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Common.Shared.Enum;
using System.Linq;
using System.Transactions;
using ATI.Loyalty.Models.Enums.Player.ContactInformation;

namespace ATI.Loyalty.WebApp.Business
{
    public class EnrollmentDAL
    {
        #region Member Variables

        static LogDAL logger = new LogDAL();

        #endregion

        #region Get Masters (DropDown Bindings)

        public static DataSet GetSuffixList(long propertyId)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            var dbCommand = db.GetStoredProcCommand("USP_UC_X_Suffix_GetAll");

            db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, propertyId);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, true);
            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetSuffixList", "EnrollmentDAL", ex.Message);
            }
            return ds;
        }

        public static DataSet GetPrefixList(long propertyId, long? titleID)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            var dbCommand = db.GetStoredProcCommand("USP_UC_X_Title_Get");

            db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, propertyId);
            db.AddInParameter(dbCommand, "@TitleID", DbType.Int64, titleID);
            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPrefixList", "EnrollmentDAL", ex.Message);
            }
            return ds;
        }

        public static DataSet GetCountryCodeList(long? propertyId = null, long? countryCodeId = null)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            var dbCommand = db.GetStoredProcCommand("usp_UC_X_CountryCode_GetAllByCountryCode");
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, true);
            db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, propertyId);
            db.AddInParameter(dbCommand, "@CountryCodeID", DbType.Int64, countryCodeId);
            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetCountryCodeList", "EnrollmentDAL", ex.Message);
            }
            return ds;
        }

        public static DataSet GetCountryName(string countryCode)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            var dbCommand = db.GetStoredProcCommand("usp_UC_X_CountryCode_GetAllByCountryCode");
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, true);            
            db.AddInParameter(dbCommand, "@CountryCode", DbType.String, countryCode);
            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetCountryName", "EnrollmentDAL", ex.ToString());
            }
            return ds;
        }

        public static DataSet GetStateName(string stateCode)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            var dbCommand = db.GetStoredProcCommand("USP_UC_X_StateCode_GetAll");
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, true);
            db.AddInParameter(dbCommand, "@StateCode", DbType.String, stateCode);
            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetStateName", "EnrollmentDAL", ex.ToString());
            }
            return ds;
        }

        public static DataSet GetStateCodeList(long? countryCodeId = null)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            var dbCommand = db.GetStoredProcCommand("USP_UC_X_StateCode_GetAll");
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, true);
            db.AddInParameter(dbCommand, "@CountryCodeId", DbType.Int64, countryCodeId);
            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetStateCodeList", "EnrollmentDAL", ex.Message);
            }
            return ds;
        }

        public static DataSet GetSmsTypeList()
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            var dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_SmsType_GetAll");
            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetSMSTypeList", "Update Contact InfoDAL", ex.Message);
            }
            return ds;
        }

        public static DataSet GetAddressTypeList(long? propertyId = null, long? addressTypeId = null)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            var dbCommand = db.GetStoredProcCommand("usp_UC_X_AddressType_GetAll_ByPropertyID");

            db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, propertyId);
            db.AddInParameter(dbCommand, "@AddressTypeID", DbType.Int64, addressTypeId);
            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetAddressTypeList", "EnrollmentDAL", ex.Message);
            }
            return ds;
        }

        public static DataSet GetPhoneTypeList(long? propertyId = null, long? phoneTypeId = null)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            var dbCommand = db.GetStoredProcCommand("USP_UC_X_PhoneType_GetAll");
            db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, propertyId);
            db.AddInParameter(dbCommand, "@PhoneTypeID", DbType.Int64, phoneTypeId);
            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPhoneTypeList", "EnrollmentDAL", ex.Message);
            }
            return ds;
        }

        public static DataSet GetSocialTypeList()
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            var dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_SocialType_GetAll");
            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetSocialTypeList", "EnrollmentDAL", ex.Message);
            }
            return ds;
        }

        public static DataSet GetEmailTypeList(long? propertyId = null, long? emailTypeId = null)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            var dbCommand = db.GetStoredProcCommand("USP_UC_X_EmailType_GetAll");
            db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, propertyId);
            db.AddInParameter(dbCommand, "@EmailTypeID", DbType.Int64, emailTypeId);
            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetEmailTypeList", "EnrollmentDAL", ex.Message);
            }
            return ds;
        }

        public static DataSet GetIdentificationTypeList(long propertyId)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            var dbCommand = db.GetStoredProcCommand("USP_UC_X_IdentificationType_GetAll");
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, true);
            db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, propertyId);
            try
            {
                ds = db.ExecuteDataSet(dbCommand);


            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetIdentificationTypeList", "EnrollmentDAL", ex.Message);
            }
            return ds;
        }

        public static DataSet GetOptInTypeList()
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            var dbCommand = db.GetStoredProcCommand("usp_UC_X_OptinType_GetAll");
            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetOptInTypeList", "EnrollmentDAL", ex.Message);
            }
            return ds;
        }
        /// <summary>
        /// Gets the type of the gender.
        /// </summary>
        /// <returns></returns>
        public static List<TypeInfo> GetGenderType()
        {
            List<TypeInfo> genders = new List<TypeInfo>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_Gender_Get");
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    if (dataReader != null)
                    {
                        while (dataReader.Read())
                        {
                            genders.Add(new TypeInfo
                            {
                                TypeID = DataParser.GetSafeLong(dataReader, "GenderID", 0),
                                TypeName = DataParser.GetSafeString(dataReader, "GenderCode", string.Empty),
                                TypeDesc = DataParser.GetSafeString(dataReader, "GenderName", string.Empty)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetSocialTypeListData", "SocialTypeDAL", ex.Message);
            }
            return genders;
        }

        public static DataSet GetEnrollmentTypeList(bool? active, long? PropertyID, long? enrollmentTypeId = null)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            var dbCommand = db.GetStoredProcCommand("USP_UC_X_EnrollmentType_Get");
            try
            {
                db.AddInParameter(dbCommand, "@Active", DbType.Boolean, active);
                db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, PropertyID);
                db.AddInParameter(dbCommand, "@EnrollmentTypeID", DbType.Int64, enrollmentTypeId);
                ds = db.ExecuteDataSet(dbCommand);

                //Call sort extension method.
                ds = ds.SortDataSetByColumn(GlobalConstants.NAME);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetEnrollmentTypeList", "EnrollmentDAL", ex.Message);
            }
            return ds;
        }       

        public static DataSet GetNationalityList()
        {
            DataSet dsSysnc = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_Nationality_GetAll");

            try
            {
                dsSysnc = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetNationalityList", "EnrollPlayerDAL", ex.Message);
            }

            return dsSysnc;

        }

        public static string GetNextUniveralPlayerId()
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_GetNextUniveralPlayerID");

            try
            {
                ds = db.ExecuteDataSet(dbCommand);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    return ds.Tables[0].Rows[0][0].ToString();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetNextUniveralPlayerID", "EnrollmentDAL", ex.Message);
            }

            return "";

        }
        #endregion

        #region Player Identity

        public static long UpdatePlayer(PlayerInfo playerInfo)
        {
            long playerId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            try
            {
                using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required))
                {
                    using (DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_Player_Update"))
                    {
                        db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerInfo.PlayerId);
                        db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.String, playerInfo.UniversalPlayerId);
                        db.AddInParameter(dbCommand, "@FirstName", DbType.String, playerInfo.FIRSTNAME);
                        db.AddInParameter(dbCommand, "@MiddleName", DbType.String, playerInfo.MIDDLENAME);
                        db.AddInParameter(dbCommand, "@LastName", DbType.String, playerInfo.LASTNAME);
                        if (playerInfo.Suffix != "-1")
                            db.AddInParameter(dbCommand, "@Suffix", DbType.String, playerInfo.Suffix);
                        db.AddInParameter(dbCommand, "@PreferredName", DbType.String, playerInfo.Preffered);
                        db.AddInParameter(dbCommand, "@FullName", DbType.String, playerInfo.DisplayName);
                        db.AddInParameter(dbCommand, "@PlayerVIP", DbType.Boolean, playerInfo.IsPlayerVIP);
                        db.AddInParameter(dbCommand, "@Hosted", DbType.Boolean, playerInfo.IsHosted);
                        db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, playerInfo.UpdatedBy);
                        db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, playerInfo.UpdatedDate);
                        db.AddInParameter(dbCommand, "@HexValue", DbType.String, playerInfo.HexValue);
                        if (playerInfo.DATEOFBIRTH != DateTime.MinValue)
                            db.AddInParameter(dbCommand, "@BirthDate", DbType.DateTime, playerInfo.DATEOFBIRTH);
                        if (playerInfo.TitleId != -1)
                            db.AddInParameter(dbCommand, "@TitleID", DbType.Int64, playerInfo.TitleId);
                        if (playerInfo.Gender != "-1")
                            db.AddInParameter(dbCommand, "@Gender", DbType.String, playerInfo.Gender);
                        db.AddInParameter(dbCommand, "@EnrollmentTypeId", DbType.Int64, playerInfo.EnrollmentTypeId);
                        if (playerInfo.EnrollmentPropertyId > 0)
                        {
                            db.AddInParameter(dbCommand, "@propertyID", DbType.Int64, playerInfo.EnrollmentPropertyId);
                        }

                        db.AddInParameter(dbCommand, "@source", DbType.String, StaticGlobalValues._source);
                        db.AddInParameter(dbCommand, "@sourcePropertyID", DbType.Int64, playerInfo.sourcePropertyID);
                        db.AddInParameter(dbCommand, "@userId", DbType.String, playerInfo.UpdatedBy);
                        db.AddInParameter(dbCommand, "@authorizerID", DbType.String, playerInfo.authorizerID);
                        db.AddInParameter(dbCommand, "@transactionDate", DbType.DateTime, DateTime.Now);
                        db.AddInParameter(dbCommand, "@Occupation", DbType.String, playerInfo.Occupation);
                        playerId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
                        playerInfo.PlayerId = playerId;
                    }

                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, typeof(EnrollmentDAL).Name, ex.ToString());
            }

            return playerId;
        }

        /// <summary>
        /// Inserts the player.
        /// </summary>
        /// <param name="playerInfo">The player information.</param>
        /// <returns></returns>
        public static EnrollmentSpyder InsertPlayer(PlayerInfo playerInfo)
        {
            string connectionString = ConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ConnectionString;
            EnrollmentSpyder objEnrollmentSpyder = new EnrollmentSpyder();
            bool isSpyderServiceEnabled = false;
            string spyderServiceUrl = string.Empty;
            DataSet dsConfig = ConfigDetailsDAL.GetConfigInfoByCode("SpyderService");
            if (dsConfig != null && dsConfig.Tables[0].Rows.Count > 0)
            {
                isSpyderServiceEnabled = dsConfig.Tables[0].Rows[0]["ConfigValue1"].ToString() == "Y" ? true : false;
                spyderServiceUrl = dsConfig.Tables[0].Rows[0]["ConfigValue2"].ToString();
            }

            //Get Account Digit Conversion config detail

            bool isAccountDigitConversionEnabled = false;
            DataSet dsAccountConfig = ConfigDetailsDAL.GetConfigInfoByCode("ACCOUNT_DIGIT_CONVERSION");
            if (dsAccountConfig != null && dsAccountConfig.Tables[0].Rows.Count > 0)
                isAccountDigitConversionEnabled = dsAccountConfig.Tables[0].Rows[0]["ConfigValue1"].ToString() == "Y" ? true : false;

            if (isAccountDigitConversionEnabled)
            {
                isSpyderServiceEnabled = isSpyderServiceEnabled ? CheckIfPropertyHasSypderMode(playerInfo.EnrollmentPropertyId) : isSpyderServiceEnabled;
            }
            IPlayerEnrollment playerEnroll = new EnrollFactory().CreateInstance(isSpyderServiceEnabled, spyderServiceUrl, connectionString);
            EnrollRequest request = new EnrollRequest();
            //Assembla Ticket #7684 - BOYD: WebApp / Batch Card Print : Enrollmentment- Spyder accept only 10 character for UserID and SystemUserID - So take take right 10 character if length is greater than 10.
            if (isAccountDigitConversionEnabled)
            {
                request.CreatedBy = playerInfo.CreatedBy;
            }
            else
            {
                request.CreatedBy = playerInfo.CreatedBy.Length > 10 ? playerInfo.CreatedBy.Substring(playerInfo.CreatedBy.Length - 10) : playerInfo.CreatedBy;
            }
            request.PropertyId = playerInfo.EnrollmentPropertyId;
            request.DOB = playerInfo.DATEOFBIRTH;
            request.EnrollmentTypeId = playerInfo.EnrollmentTypeId.ToString();
            request.FirstName = playerInfo.FIRSTNAME;
            request.FullName = playerInfo.FullName;
            request.Gender = playerInfo.Gender;
            request.Hosted = playerInfo.IsHosted;
            request.LastName = playerInfo.LASTNAME;
            request.MiddleName = string.IsNullOrEmpty(playerInfo.MIDDLENAME) ? string.Empty : playerInfo.MIDDLENAME.Substring(0, 1);
            request.NamePrefix = playerInfo.TITLE;
            request.NameSuffix = playerInfo.Suffix;
            request.PlayerVIP = playerInfo.IsPlayerVIP;
            request.SourcePropertyID = playerInfo.sourcePropertyID.GetValueOrDefault();
            request.TitleId = playerInfo.TitleId;
            request.Occupation = playerInfo.Occupation;
            request.IsAccountDigitConversionEnabled = isAccountDigitConversionEnabled;

            if (isSpyderServiceEnabled)//If SpyderService is enabled, Fetch Borrowed property ID for enrolling
            {
                request.PropertyId = FetchEnrollmentPropertyID(playerInfo.EnrollmentPropertyId);
            }
            objEnrollmentSpyder.IsSpyderServiceEnabled = isSpyderServiceEnabled;
            objEnrollmentSpyder.EnrolledPropertyId = playerInfo.EnrollmentPropertyId;
            objEnrollmentSpyder.BorrowedPropertyId = request.PropertyId;

            try
            {
                EnrollResponse response = playerEnroll.EnrollPlayer(request);
                if (response.ResultCode == ResultCode.Success)
                {
                    playerInfo.PlayerId = response.PlayerId;
                    playerInfo.UniversalPlayerId = response.UniversalPlayerID;

                    objEnrollmentSpyder.PlayerId = response.PlayerId;
                    objEnrollmentSpyder.UniversalPlayerID = response.UniversalPlayerID;
                    objEnrollmentSpyder.ErrorDescription = response.ErrorDescription;

                    if (playerInfo.UniversalPlayerId != null && playerInfo.UniversalPlayerId.Length < 9)
                    {
                        playerInfo.UniversalPlayerId = playerInfo.UniversalPlayerId.PadLeft(9, '0');
                    }
                    string encryptionKey = string.Empty;
                    DataSet dsEncConfig = ConfigDetailsDAL.GetConfigInfoByCode("PIN_ENCRYPTION_KEY");
                    if (dsEncConfig != null && dsEncConfig.Tables[0].Rows.Count > 0)
                    {
                        encryptionKey = dsEncConfig.Tables[0].Rows[0]["ConfigValue1"].ToString();
                    }

                    string hexValue = EncryptionUtil.Encrypt(playerInfo.UniversalPlayerId, encryptionKey);
                    UpdatePlayerHex(playerInfo.PlayerId, hexValue);

                    //Update 
                    if (isSpyderServiceEnabled && request.PropertyId != playerInfo.EnrollmentPropertyId) // Spyder service is enabled and borrowed property is not same as hybrid property
                    {
                        UpdatePlayerEnrollmentPropertyId(playerInfo.PlayerId, playerInfo.EnrollmentPropertyId); //Update EnrollmentPropertyID to Hybrid PropertyID 
                    }
                    //processing player tier bonus
                    var playerBLL = new PlayerBLL();
                    var processTierBonusRequest = new CommonSharedEntity.ProcessTierBonusRequest();
                    processTierBonusRequest.PlayerId = response.PlayerId;
                    processTierBonusRequest.UserId = playerInfo.UserId;
                    processTierBonusRequest.DefaultPropertyId = playerInfo.EnrollmentPropertyId;
                    processTierBonusRequest.InterfacesEnum = Ati.Buckets.Models.Enums.InterfacesEnum.OasisLoyaltyWeb;
                    playerBLL.ProcessTierBonus(processTierBonusRequest);
                    //Generate new OCR based on ENABLEMAXCARD configuration
                    playerBLL.GenerateNewOCR(processTierBonusRequest.PlayerId);
                }
                else
                {
                    objEnrollmentSpyder.PlayerId = response.PlayerId;
                    objEnrollmentSpyder.UniversalPlayerID = response.UniversalPlayerID;
                    objEnrollmentSpyder.ErrorDescription = response.ErrorDescription;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertPlayer", "EnrollmentDAL", ex.Message);
            }
            return objEnrollmentSpyder;
        }

     
        /// <summary>
        /// Fetches the enrollment property identifier.
        /// </summary>
        /// <param name="EnrollmentPropertyId">The enrollment property identifier.</param>
        /// <returns></returns>
        public static long FetchEnrollmentPropertyID(long EnrollmentPropertyId)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            var dbCommand = db.GetStoredProcCommand("dbo.USP_UC_X_CheckAltSpyEnrollment_Get");
            long borrowProperty = EnrollmentPropertyId;
            db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, EnrollmentPropertyId);
            db.AddOutParameter(dbCommand, "@Result", DbType.Int64, 4);
            try
            {
                borrowProperty = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertPlayer", "EnrollmentDAL", ex.Message);
            }
            return borrowProperty;
        }

        public static void UpdatePlayerHex(long playerId, string hexValue)
        {
            PlayerInfo objPlayerInfo = new PlayerInfo();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_Player_Update_Hex");
            if (playerId != 0)
            {
                db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerId);
                db.AddInParameter(dbCommand, "@HexValue", DbType.String, hexValue);
            }

            try
            {
                db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdatePlayerHex", "EnrollmentDAL", ex.Message);
            }
        }

        /// <summary>
        /// Updates the player enrollment property identifier.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="EnrollmentPropertyId">The enrollment property identifier.</param>
        public static void UpdatePlayerEnrollmentPropertyId(long playerId, long EnrollmentPropertyId)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_EnrollmentPropertyID_Update");
            if (playerId != 0)
            {
                db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerId);
                db.AddInParameter(dbCommand, "@EnrollmentPropertyID", DbType.Int64, EnrollmentPropertyId);
                db.AddOutParameter(dbCommand, "@ModifiedPlayerId", DbType.Int64, 0);
            }
            try
            {
                db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdatePlayerEnrollmentPropertyId", "EnrollmentDAL", ex.Message);
            }
        }

        /// <summary>
        /// Synchronizes the player after update.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="universalPlayerID">The universal player identifier.</param>
        /// <param name="propertyId">The property identifier.</param>
        public static void SyncPlayerAfterUpdate(long playerID, string universalPlayerID, long propertyId)
        {
            try
            {
                long loginUserId;
                var loginId = Convert.ToString(HttpContext.Current.Session["LoginUserId"]);
                long.TryParse(loginId, out loginUserId);
                SessionInfo _objSessionInfo = new SessionInfo();
                if (HttpContext.Current.Session["UserSessionData"] != null)
                {
                    _objSessionInfo = (SessionInfo)HttpContext.Current.Session["UserSessionData"];
                }

                new System.Threading.Thread(() =>
                {
                    try
                    {
                        if (playerID > 0)
                        {
                            SyncPlayerData syncPlayer = new SyncPlayerData(playerID, universalPlayerID, "", _objSessionInfo.LoginName, 0, true, true, true, true, false, true, true);
                            syncPlayer.DeliveryForeignPlayer(propertyId, loginUserId, true);
                        }
                    }
                    catch (Exception ex)
                    {
                        ErrorLoggerDAL.ErrorLog("SyncPlayer", "EnrollmentDAL", ex.Message);
                    }
                }).Start();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ForceUpdate", "EnrollNewPlayer", ex.Message);
            }
        }

        /// <summary>
        /// Validates whether the player account is of wallet type or not
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns><c>true</c> if player account is of wallet type; otherwise <c>false</c></returns>
        public static PlayerInfo GetPlayerInfo(long playerId)
        {
            PlayerInfo objPlayerInfo = new PlayerInfo();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_Player_Get");
            if (playerId != 0)
            {
                db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerId);
            }

            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    objPlayerInfo = ReadPlayerInfo(dataReader);
                }

                if (objPlayerInfo.EnrollmentTypeId > 0)
                {
                    var playerFlags = PlayerDAL.GetPlayerFlagTypes(objPlayerInfo.PlayerId);
                    foreach (var flag in playerFlags)
                    {
                        if (playerFlags.IsNullOrEmpty())
                        {
                            break;
                        }

                        objPlayerInfo.IsCredit = playerFlags.Any(x => x.Equals(PlayerFlagType.Credit.GetDescription(), StringComparison.InvariantCultureIgnoreCase));
                        objPlayerInfo.IsLimited = playerFlags.Any(x => x.Equals(PlayerFlagType.CreditLimited.GetDescription(), StringComparison.InvariantCultureIgnoreCase));
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPlayerInfo", "EnrollmentDAL", ex.Message);
            }

            return objPlayerInfo;
        }

        private static PlayerInfo ReadPlayerInfo(IDataReader dataReader)
        {
            PlayerInfo playerInfo = new PlayerInfo();
            try
            {
                if (dataReader != null)
                {
                    while (dataReader.Read())
                    {
                        playerInfo.PlayerId = DataParser.GetSafeLong(dataReader, "PlayerID", 0);
                        playerInfo.UniversalPlayerId = DataParser.GetSafeString(dataReader, "UniversalPlayerID", string.Empty);
                        playerInfo.EnrollmentName = DataParser.GetSafeString(dataReader, "EnrollmentName", string.Empty);
                        playerInfo.FIRSTNAME = DataParser.GetSafeString(dataReader, "FirstName", string.Empty);
                        playerInfo.MIDDLENAME = DataParser.GetSafeString(dataReader, "MiddleName", string.Empty);
                        playerInfo.LASTNAME = DataParser.GetSafeString(dataReader, "LastName", string.Empty);
                        playerInfo.DATEOFBIRTH = DataParser.GetSafeDateTime(dataReader, "BirthDate", DateTime.MinValue);
                        playerInfo.EnrollmentPropertyId = DataParser.GetSafeLong(dataReader, "EnrollmentPropertyId", 0);
                        playerInfo.EnrollmentTypeId = DataParser.GetSafeLong(dataReader, "EnrollmentTypeID", 0);
                        playerInfo.EnrollmentTypeMasterId = DataParser.GetSafeLong(dataReader, "EnrollmentTypeMasterID", 0);
                        playerInfo.Suffix = DataParser.GetSafeString(dataReader, "Suffix", string.Empty);
                        playerInfo.TitleId = DataParser.GetSafeLong(dataReader, "TitleID", 0);
                        playerInfo.Gender = DataParser.GetSafeString(dataReader, "GenderType", string.Empty);
                        playerInfo.Occupation = DataParser.GetSafeString(dataReader, "Occupation", string.Empty);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ReadPlayerInfo", "EnrollmentDAL", ex.Message);
            }
            return playerInfo;
        }
        #endregion

        #region Player PIN
        public static long InsUpdPin(EnrollPlayerPin pinInfo)
        {
            long playerId = 0;
            //var db = DatabaseFactory.CreateDatabase(GlobalConstants.LOYALTYCONNSTRING);
            //var dbCommand = db.GetStoredProcCommand("usp_UC_PL_Address_Insert");           
            //try
            //{
            //    addressId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            //}
            //catch (Exception ex)
            //{
            //    ErrorLoggerDAL.ErrorLog("InsUpdPin", "EnrollmentDAL", ex.Message);
            //}
            return playerId;
        }
        #endregion

        # region Address
        public static long DeleteAddress(PlayerAddress address)
        {
            long addressId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            var dbCommand = db.GetStoredProcCommand("usp_UC_PL_Address_Update");
            db.AddInParameter(dbCommand, "@PlayerAddrID", DbType.Int64, address.ID);
            if (address.PlayerId != 0)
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
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, address.Active);
            db.AddInParameter(dbCommand, "@source", DbType.String, StaticGlobalValues._source);
            db.AddInParameter(dbCommand, "@sourcePropertyID", DbType.Int64, address.sourcePropertyID);
            db.AddInParameter(dbCommand, "@userId", DbType.String, address.userId);
            db.AddInParameter(dbCommand, "@authorizerID", DbType.String, address.authorizerID);
            db.AddInParameter(dbCommand, "@transactionDate", DbType.DateTime, DateTime.Now);
            if (address.IsTempAddress)
            {
                db.AddInParameter(dbCommand, "@IsTemporary", DbType.String, address.IsTempAddress);
            }

            try
            {
                addressId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("DeleteAddress", "EnrollmentDAL", ex.Message);
            }
            return addressId;
        }

        public static long UpdateAddress(PlayerAddress address)
        {
            long addressId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            var dbCommand = db.GetStoredProcCommand("usp_UC_PL_Address_Update");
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
            db.AddInParameter(dbCommand, "@Primary", DbType.Boolean, address.Primary);
            db.AddInParameter(dbCommand, "@Preferred", DbType.Boolean, address.Preferred);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, address.Active);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, address.UpdatedBy);
            db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, address.UpdatedDate);
            db.AddInParameter(dbCommand, "@BadAddress", DbType.Boolean, address.Bad);
            db.AddInParameter(dbCommand, "@OptIn", DbType.Boolean, address.OptIn);
            db.AddInParameter(dbCommand, "@source", DbType.String, StaticGlobalValues._source);
            db.AddInParameter(dbCommand, "@sourcePropertyID", DbType.Int64, address.sourcePropertyID);
            db.AddInParameter(dbCommand, "@userId", DbType.String, address.userId);
            db.AddInParameter(dbCommand, "@authorizerID", DbType.String, address.authorizerID);
            db.AddInParameter(dbCommand, "@transactionDate", DbType.DateTime, DateTime.Now);

            if (address.IsTempAddress)
            {
                db.AddInParameter(dbCommand, "@IsTemporary", DbType.String, address.IsTempAddress);
                db.AddInParameter(dbCommand, "@ValidFrom", DbType.String, address.TempAddressStartDateTime);
                db.AddInParameter(dbCommand, "@ValidTo", DbType.String, address.TempAddressEndDateTime);
            }

            if (address.GlobalPrefrence != null)
                db.AddInParameter(dbCommand, "@GlobalPrefrence", DbType.Boolean, address.GlobalPrefrence);

            try
            {
                addressId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateAddress", "EnrollmentDAL", ex.Message);
            }
            return addressId;
        }

        public static long InsertAddress(PlayerAddress address)
        {
            long addressId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            var dbCommand = db.GetStoredProcCommand("usp_UC_PL_Address_Insert");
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
            db.AddInParameter(dbCommand, "@Preferred", DbType.Boolean, address.Preferred);
            db.AddInParameter(dbCommand, "@Primary", DbType.Boolean, address.Primary);
            db.AddInParameter(dbCommand, "@GlobalPrefrence", DbType.Boolean, address.GlobalPrefrence);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, address.Active);
            db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, address.CreatedBy);
            db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, address.CreatedDate);
            db.AddInParameter(dbCommand, "@BadAddress", DbType.Boolean, address.Bad);
            db.AddInParameter(dbCommand, "@OptIn", DbType.Boolean, address.OptIn);
            db.AddInParameter(dbCommand, "@IsTemporary", DbType.String, address.IsTempAddress);
            db.AddInParameter(dbCommand, "@ValidFrom", DbType.String, address.TempAddressStartDateTime);
            db.AddInParameter(dbCommand, "@ValidTo", DbType.String, address.TempAddressEndDateTime);
            db.AddInParameter(dbCommand, "@source", DbType.String, StaticGlobalValues._source);
            db.AddInParameter(dbCommand, "@sourcePropertyID", DbType.Int64, address.sourcePropertyID);
            db.AddInParameter(dbCommand, "@userId", DbType.String, address.userId);
            db.AddInParameter(dbCommand, "@authorizerID", DbType.String, address.authorizerID);
            db.AddInParameter(dbCommand, "@transactionDate", DbType.DateTime, DateTime.Now);

            try
            {
                addressId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertAddress", "EnrollmentDAL", ex.Message);
            }
            return addressId;
        }

        public static List<PlayerAddress> GetAddress(long playerId, long? playerAddressId)
        {
            var lstObjPlayerInfo = new List<PlayerAddress>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            var dbCommand = db.GetStoredProcCommand("USP_UC_PL_Address_Get");

            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerId);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, true);
            if (playerAddressId != null)
                db.AddInParameter(dbCommand, "@PlayerAddrID", DbType.Int64, playerAddressId);
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    lstObjPlayerInfo = ReadAddress(dataReader);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetAddress", "EnrollmentDAL", ex.Message);
            }

            return lstObjPlayerInfo;
        }

        private static List<PlayerAddress> ReadAddress(IDataReader dataReader)
        {
            var lstPlayerAddressInfo = new List<PlayerAddress>();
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
                            Active = DataParser.GetSafeBool(dataReader, "Active", false),
                            GlobalPrefrence = DataParser.GetSafeBool(dataReader, "GlobalPrefrence", false),
                            City = DataParser.GetSafeString(dataReader, "City", string.Empty),
                            ZipCode = DataParser.GetSafeString(dataReader, "ZipCode", string.Empty),
                            ZipPlusFour = DataParser.GetSafeString(dataReader, "ZipPlusFour", string.Empty),
                            StateCodeID = DataParser.GetSafeLong(dataReader, "stateCodeID", 0),
                            CountryCodeID = DataParser.GetSafeLong(dataReader, "CountryCodeID1", 0),
                            Bad = DataParser.GetSafeBool(dataReader, "BadAddress", false),
                            OptIn = DataParser.GetSafeBool(dataReader, "OptIn", false),
                            Preferred = DataParser.GetSafeBool(dataReader, "Preferred", false),
                            TempAddressStartDateTime = DataParser.GetSafeDateTime(dataReader, "ValidFrom", DateTime.MinValue),
                            TempAddressEndDateTime = DataParser.GetSafeDateTime(dataReader, "ValidTo", DateTime.MinValue),
                            PropertyId = DataParser.GetSafeLong(dataReader, "PropertyID", 0)
                        };
                        lstPlayerAddressInfo.Add(objPlayerAddressInfo);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ReadAddress", "EnrollmentDAL", ex.Message);
            }
            return lstPlayerAddressInfo;
        }
        #endregion

        #region Email
        public static long DeleteEmail(PlayerEmail email)
        {
            long emailId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            var dbCommand = db.GetStoredProcCommand("usp_UC_PL_Email_Update");
            db.AddInParameter(dbCommand, "@PlayerEmailID", DbType.Int64, email.ID);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, email.Active);
            db.AddInParameter(dbCommand, "@source", DbType.String, StaticGlobalValues._source);
            db.AddInParameter(dbCommand, "@sourcePropertyID", DbType.Int64, email.sourcePropertyID);
            db.AddInParameter(dbCommand, "@userId", DbType.String, email.userId);
            db.AddInParameter(dbCommand, "@authorizerID", DbType.String, email.authorizerID);
            db.AddInParameter(dbCommand, "@transactionDate", DbType.DateTime, DateTime.Now);
            try
            {
                emailId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateEmail", "EnrollmentDAL", ex.Message);
            }
            return emailId;
        }

        public static long UpdateEmail(PlayerEmail email)
        {
            long emailId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            var dbCommand = db.GetStoredProcCommand("usp_UC_PL_Email_Update");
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
            db.AddInParameter(dbCommand, "@source", DbType.String, StaticGlobalValues._source);
            db.AddInParameter(dbCommand, "@sourcePropertyID", DbType.Int64, email.sourcePropertyID);
            db.AddInParameter(dbCommand, "@userId", DbType.String, email.userId);
            db.AddInParameter(dbCommand, "@authorizerID", DbType.String, email.authorizerID);
            db.AddInParameter(dbCommand, "@transactionDate", DbType.DateTime, DateTime.Now);
            if (email.ContactStatusTypeID != 0)
                db.AddInParameter(dbCommand, "@ContactStatusTypeID", DbType.Int64, email.ContactStatusTypeID);
            try
            {
                emailId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateEmail", "EnrollmentDAL", ex.Message);
            }
            return emailId;
        }

        public static long InsertEmail(PlayerEmail email)
        {
            long emailId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            var dbCommand = db.GetStoredProcCommand("usp_UC_PL_Email_Insert");
            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, email.PlayerId);
            db.AddInParameter(dbCommand, "@EmailAddress", DbType.String, email.EmailAddress);
            db.AddInParameter(dbCommand, "@EmailTypeID", DbType.String, email.EmailTypeId);
            db.AddInParameter(dbCommand, "@Primary", DbType.Boolean, email.Primary);
            db.AddInParameter(dbCommand, "@GlobalPrefrence", DbType.Boolean, email.GlobalPrefrence);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, email.Active);
            db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, email.CreatedBy);
            db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, email.CreatedDate);
            db.AddInParameter(dbCommand, "@BadEmail", DbType.Boolean, email.BadEmail);
            db.AddInParameter(dbCommand, "@OptIn", DbType.Boolean, email.OptIn);
            db.AddInParameter(dbCommand, "@Preferred", DbType.Boolean, email.Preferred);
            db.AddInParameter(dbCommand, "@source", DbType.String, StaticGlobalValues._source);
            db.AddInParameter(dbCommand, "@sourcePropertyID", DbType.Int64, email.sourcePropertyID);
            db.AddInParameter(dbCommand, "@userId", DbType.String, email.userId);
            db.AddInParameter(dbCommand, "@authorizerID", DbType.String, email.authorizerID);
            db.AddInParameter(dbCommand, "@transactionDate", DbType.DateTime, DateTime.Now);
            if (email.ContactStatusTypeID != 0)
                db.AddInParameter(dbCommand, "@ContactStatusTypeID", DbType.Int64, email.ContactStatusTypeID);
            try
            {
                emailId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertEmail", "EnrollmentDAL", ex.Message);
            }
            return emailId;
        }

        public static List<PlayerEmail> GetEmail(long playerId, long? playerEmailId, bool isPreferredEmailRequired=false)
        {
            var lstObjPlayerInfo = new List<PlayerEmail>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            var dbCommand = db.GetStoredProcCommand("USP_UC_PL_Email_Get");

            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerId);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, true);
            if(isPreferredEmailRequired)
            {
                db.AddInParameter(dbCommand, "@Preferred", DbType.Boolean, true);
            }
            if (playerEmailId != null)
                db.AddInParameter(dbCommand, "@PlayerEmailID", DbType.Int64, playerEmailId);

            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    lstObjPlayerInfo = ReadEmail(dataReader);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetEmail", "EnrollmentDAL", ex.Message);
            }

            return lstObjPlayerInfo;
        }
        private static List<PlayerEmail> ReadEmail(IDataReader dataReader)
        {
            var lstPlayerEmailInfo = new List<PlayerEmail>();
            try
            {
                if (dataReader != null)
                {
                    while (dataReader.Read())
                    {
                        var objPlayerEmailInfo = new PlayerEmail
                        {
                            ID = DataParser.GetSafeLong(dataReader, "PLayerEmailID", 0),
                            EmailAddress = DataParser.GetSafeString(dataReader, "EmailAddress", string.Empty),
                            EmailTypeId = DataParser.GetSafeLong(dataReader, "EmailTypeID", 0),
                            //EmailTypeDesc = DataParser.GetSafeString(dataReader, "EmailTypeDesc", string.Empty),
                            Primary = DataParser.GetSafeBool(dataReader, "Primary", false),
                            Active = DataParser.GetSafeBool(dataReader, "Active", false),
                            GlobalPrefrence = DataParser.GetSafeBool(dataReader, "GlobalPrefrence", false),
                            BadEmail = DataParser.GetSafeBool(dataReader, "BadEmail", false),
                            OptIn = DataParser.GetSafeBool(dataReader, "OptIn", false),
                            Preferred = DataParser.GetSafeBool(dataReader, "Preferred", false),
                            ContactStatusTypeID = DataParser.GetSafeLong(dataReader, "ContactStatusTypeID", 0),
                            PropertyId = DataParser.GetSafeLong(dataReader, "PropertyID", 0)
                        };

                        lstPlayerEmailInfo.Add(objPlayerEmailInfo);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ReadEmail", "EnrollmentDAL", ex.Message);
            }
            return lstPlayerEmailInfo;
        }
        #endregion

        #region Telephone
        public static long DeletePhone(PlayerPhone phone)
        {
            long phoneId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            var dbCommand = db.GetStoredProcCommand("usp_UC_PL_Phone_Update");
            db.AddInParameter(dbCommand, "@PlayerPhoneID", DbType.String, phone.ID);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, phone.Active);
            db.AddInParameter(dbCommand, "@source", DbType.String, StaticGlobalValues._source);
            db.AddInParameter(dbCommand, "@sourcePropertyID", DbType.Int64, phone.sourcePropertyID);
            db.AddInParameter(dbCommand, "@userId", DbType.String, phone.userId);
            db.AddInParameter(dbCommand, "@authorizerID", DbType.String, phone.authorizerID);
            db.AddInParameter(dbCommand, "@transactionDate", DbType.DateTime, DateTime.Now);
            try
            {
                phoneId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdatePhone", "EnrollmentDAL", ex.Message);
            }
            return phoneId;
        }

        public static long UpdatePhone(PlayerPhone phone)
        {
            long phoneId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            var dbCommand = db.GetStoredProcCommand("usp_UC_PL_Phone_Update");
            db.AddInParameter(dbCommand, "@PlayerID", DbType.String, phone.PlayerId);
            db.AddInParameter(dbCommand, "@PlayerPhoneID", DbType.Int64, phone.ID);
            db.AddInParameter(dbCommand, "@PhoneNumber", DbType.String, phone.PhoneNumber);
            if (phone.PhoneAreaCode != null)
                db.AddInParameter(dbCommand, "@PhoneAreaCode", DbType.String, phone.PhoneAreaCode);
            if (phone.PhoneTypeID != 0)
                db.AddInParameter(dbCommand, "@PhoneTypeID", DbType.Int64, phone.PhoneTypeID);
            db.AddInParameter(dbCommand, "@Primary", DbType.Boolean, phone.Primary);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, phone.Active);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, phone.UpdatedBy);
            db.AddInParameter(dbCommand, "@UpdatedDate", DbType.String, phone.UpdatedDate);
            if (phone.GlobalPrefrence != null)
                db.AddInParameter(dbCommand, "@GlobalPrefrence", DbType.Boolean, phone.GlobalPrefrence);
            db.AddInParameter(dbCommand, "@BadPhone", DbType.Boolean, phone.BadPhone);
            db.AddInParameter(dbCommand, "@OptIn", DbType.Boolean, phone.OptIn);
            db.AddInParameter(dbCommand, "@Preferred", DbType.Boolean, phone.Preferred);
            db.AddInParameter(dbCommand, "@source", DbType.String, StaticGlobalValues._source);
            db.AddInParameter(dbCommand, "@sourcePropertyID", DbType.Int64, phone.sourcePropertyID);
            db.AddInParameter(dbCommand, "@userId", DbType.String, phone.userId);
            db.AddInParameter(dbCommand, "@authorizerID", DbType.String, phone.authorizerID);
            db.AddInParameter(dbCommand, "@transactionDate", DbType.DateTime, DateTime.Now);
            if (phone.ContactStatusTypeID != 0)
                db.AddInParameter(dbCommand, "@ContactStatusTypeID", DbType.Int64, phone.ContactStatusTypeID);
            try
            {
                phoneId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdatePhone", "EnrollmentDAL", ex.Message);
            }
            return phoneId;
        }

        public static long InsertPhone(PlayerPhone phone)
        {
            long phoneId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            var dbCommand = db.GetStoredProcCommand("usp_UC_PL_Phone_Insert");
            db.AddInParameter(dbCommand, "@PlayerID", DbType.String, phone.PlayerId);
            db.AddInParameter(dbCommand, "@PhoneNumber", DbType.String, phone.PhoneNumber);
            if (phone.PhoneAreaCode != null)
                db.AddInParameter(dbCommand, "@PhoneAreaCode", DbType.String, phone.PhoneAreaCode);
            db.AddInParameter(dbCommand, "@PhoneTypeID", DbType.Int64, phone.PhoneTypeID);
            db.AddInParameter(dbCommand, "@Primary", DbType.Boolean, phone.Primary);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, phone.Active);
            db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, phone.CreatedBy);
            db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, phone.CreatedDate);
            db.AddInParameter(dbCommand, "@GlobalPrefrence", DbType.Boolean, phone.GlobalPrefrence);
            db.AddInParameter(dbCommand, "@BadPhone", DbType.Boolean, phone.BadPhone);
            db.AddInParameter(dbCommand, "@OptIn", DbType.Boolean, phone.OptIn);
            db.AddInParameter(dbCommand, "@Preferred", DbType.Boolean, phone.Preferred);
            db.AddInParameter(dbCommand, "@source", DbType.String, StaticGlobalValues._source);
            db.AddInParameter(dbCommand, "@sourcePropertyID", DbType.Int64, phone.sourcePropertyID);
            db.AddInParameter(dbCommand, "@userId", DbType.String, phone.userId);
            db.AddInParameter(dbCommand, "@authorizerID", DbType.String, phone.authorizerID);
            db.AddInParameter(dbCommand, "@transactionDate", DbType.DateTime, DateTime.Now);
            if (phone.ContactStatusTypeID != 0)
                db.AddInParameter(dbCommand, "@ContactStatusTypeID", DbType.Int64, phone.ContactStatusTypeID);
            try
            {
                phoneId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertPhone", "EnrollmentDAL", ex.Message);
            }
            return phoneId;
        }

        public static List<PlayerPhone> GetPhone(long playerId, long? playerPhoneId)
        {
            var lstObjPlayerInfo = new List<PlayerPhone>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            var dbCommand = db.GetStoredProcCommand("USP_UC_PL_Phone_Get");

            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerId);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, true);
            if (playerPhoneId != null)
                db.AddInParameter(dbCommand, "@PlayerPhoneID", DbType.Int64, playerPhoneId);
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    lstObjPlayerInfo = ReadPhone(dataReader);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPhone", "EnrollmentDAL", ex.Message);
            }

            return lstObjPlayerInfo;
        }
        private static List<PlayerPhone> ReadPhone(IDataReader dataReader)
        {
            var lstPlayerAddressInfo = new List<PlayerPhone>();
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
                            ID = DataParser.GetSafeLong(dataReader, "PlayerPhoneID", 0),
                            PhoneAreaCode = DataParser.GetSafeString(dataReader, "PhoneAreaCode", string.Empty),
                            PhoneCountry = DataParser.GetSafeString(dataReader, "PhoneCountry", string.Empty),
                            Active = DataParser.GetSafeBool(dataReader, "Active", false),
                            GlobalPrefrence = DataParser.GetSafeBool(dataReader, "GlobalPrefrence", false),
                            OptIn = DataParser.GetSafeBool(dataReader, "OptIn", false),
                            Preferred = DataParser.GetSafeBool(dataReader, "Preferred", false),
                            PhoneTypeDesc = DataParser.GetSafeString(dataReader, "PhoneTypeDesc", string.Empty),
                            ContactStatusTypeID = DataParser.GetSafeLong(dataReader, "ContactStatusTypeID", 0),
                            PropertyId = DataParser.GetSafeLong(dataReader, "PropertyID", 0),
                            BadPhone = DataParser.GetSafeBool(dataReader, "BadPhone", false)
                        };
                        lstPlayerAddressInfo.Add(objPlayerAddressInfo);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ReadPhone", "EnrollmentDAL", ex.Message);
            }
            return lstPlayerAddressInfo;
        }
        #endregion

        #region SMS
        public static int DeleteSms(ContactSMS contactSms)
        {
            int saved = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            var dbCommand = db.GetStoredProcCommand("dbo.usp_UC_PL_Sms_Update");
            db.AddInParameter(dbCommand, "@PLayerSmsID", DbType.Int64, contactSms.PlayerSMSID);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, contactSms.Status);

            try
            {
                var obj = db.ExecuteScalar(dbCommand);
                if (obj != null)
                {
                    saved = Convert.ToInt32(obj);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateSms", "EnrollmentDAL", ex.Message);
            }
            return saved;
        }

        public static int UpdateSms(ContactSMS contactSms)
        {
            int saved = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            var dbCommand = db.GetStoredProcCommand("dbo.usp_UC_PL_Sms_Update");
            db.AddInParameter(dbCommand, "@PLayerSmsID", DbType.Int64, contactSms.PlayerSMSID);
            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, contactSms.PlayerID);
            db.AddInParameter(dbCommand, "@SmsNumber", DbType.String, contactSms.Number);
            if (contactSms.SmsTypeID != 0)
                db.AddInParameter(dbCommand, "@SmsTypeID", DbType.Int64, contactSms.SmsTypeID);
            db.AddInParameter(dbCommand, "@Primary", DbType.Boolean, true);

            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, contactSms.Status);
            if (contactSms.GlobalPreferences != null)
                db.AddInParameter(dbCommand, "@GlobalPrefrence", DbType.Boolean, contactSms.GlobalPreferences);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, contactSms.UpdatedBy);
            db.AddInParameter(dbCommand, "@UpdatedDate", DbType.String, contactSms.UpdatedDate);
            db.AddInParameter(dbCommand, "@BadSMS", DbType.Boolean, contactSms.BadSMS);
            db.AddInParameter(dbCommand, "@OptIn", DbType.Boolean, contactSms.OptIn);
            db.AddInParameter(dbCommand, "@Preferred", DbType.Boolean, contactSms.Preferred);
            db.AddInParameter(dbCommand, "@ContactStatusTypeID", DbType.Int64, contactSms.ContactStatusTypeID);
            try
            {
                var obj = db.ExecuteScalar(dbCommand);
                if (obj != null)
                {
                    saved = Convert.ToInt32(obj);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateSms", "EnrollmentDAL", ex.Message);
            }
            return saved;
        }

        public static int InsertSms(ContactSMS contactSms)
        {
            int saved = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            var dbCommand = db.GetStoredProcCommand("dbo.usp_UC_PL_Sms_Insert");
            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, contactSms.PlayerID);
            db.AddInParameter(dbCommand, "@SmsNumber", DbType.String, contactSms.Number);
            db.AddInParameter(dbCommand, "@SmsTypeID", DbType.Int64, contactSms.SmsTypeID);
            db.AddInParameter(dbCommand, "@Primary", DbType.Boolean, true);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, contactSms.Status);
            db.AddInParameter(dbCommand, "@GlobalPrefrence", DbType.Boolean, contactSms.GlobalPreferences);
            db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, contactSms.CreatedBy);
            db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, contactSms.CreatedDate);
            db.AddInParameter(dbCommand, "@BadSMS", DbType.Boolean, contactSms.BadSMS);
            db.AddInParameter(dbCommand, "@OptIn", DbType.Boolean, contactSms.OptIn);
            db.AddInParameter(dbCommand, "@Preferred", DbType.Boolean, contactSms.Preferred);
            db.AddInParameter(dbCommand, "@ContactStatusTypeID", DbType.Int64, contactSms.ContactStatusTypeID);
            try
            {
                var obj = db.ExecuteScalar(dbCommand);
                if (obj != null)
                {
                    saved = Convert.ToInt32(obj);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertSms", "EnrollmentDAL", ex.Message);
            }
            return saved;
        }

        public static List<ContactSMS> GetSms(long playerId, long? playerSmsid)
        {
            var lstObjPlayerInfo = new List<ContactSMS>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            var dbCommand = db.GetStoredProcCommand("usp_UC_PL_SMS_GetAll");

            db.AddInParameter(dbCommand, "@PlayerID", DbType.String, playerId);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, true);
            if (playerSmsid != null)
                db.AddInParameter(dbCommand, "@PlayerSmsID", DbType.String, playerSmsid);
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    lstObjPlayerInfo = ReadSms(dataReader);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetSms", "EnrollmentDAL", ex.Message);
            }

            return lstObjPlayerInfo;
        }
        private static List<ContactSMS> ReadSms(IDataReader dataReader)
        {
            var lstObjPlayerInfo = new List<ContactSMS>();
            try
            {
                if (dataReader != null)
                {
                    while (dataReader.Read())
                    {
                        var objPlayerSms = new ContactSMS
                        {
                            PlayerSMSID = DataParser.GetSafeLong(dataReader, "PlayerSmsID", 0),
                            Number = DataParser.GetSafeString(dataReader, "SmsNumber", string.Empty),
                            SmsTypeID = DataParser.GetSafeLong(dataReader, "SmsTypeID", 0),
                            Primary = DataParser.GetSafeBool(dataReader, "Primary", false),
                            Preferred = DataParser.GetSafeBool(dataReader, "Preferred", false),
                            Status = DataParser.GetSafeBool(dataReader, "Active", false),
                            Type = DataParser.GetSafeString(dataReader, "SmsType", string.Empty),
                            GlobalPreferences = DataParser.GetSafeBool(dataReader, "GlobalPrefrence", false),
                            BadSMS = DataParser.GetSafeBool(dataReader, "BadSMS", false),
                            OptIn = DataParser.GetSafeBool(dataReader, "OptIn", false),
                            ContactStatusTypeID = DataParser.GetSafeLong(dataReader, "ContactStatusTypeID", 0),
                        };
                        lstObjPlayerInfo.Add(objPlayerSms);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ReadSms", "EnrollmentDAL", ex.Message);
            }
            return lstObjPlayerInfo;
        }
        #endregion

        #region Social Information
        public static int DeleteSocial(ContactSocial contactSocial)
        {
            int saved = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            var dbCommand = db.GetStoredProcCommand("dbo.usp_UC_PL_Social_Update");
            db.AddInParameter(dbCommand, "@PlayerSocialID", DbType.Int64, contactSocial.PlayerSocialID);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, contactSocial.Status);
            try
            {
                var obj = db.ExecuteScalar(dbCommand);
                if (obj != null)
                {
                    saved = Convert.ToInt32(obj);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateSocial", "EnrollmentDAL", ex.Message);
            }
            return saved;
        }

        public static int UpdateSocial(ContactSocial contactSocial)
        {
            int saved = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            var dbCommand = db.GetStoredProcCommand("dbo.usp_UC_PL_Social_Update");
            db.AddInParameter(dbCommand, "@PlayerSocialID", DbType.Int64, contactSocial.PlayerSocialID);
            if (contactSocial.SocialTypeID != 0)
                db.AddInParameter(dbCommand, "@SocialTypeID", DbType.Int64, contactSocial.SocialTypeID);
            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, contactSocial.PlayerID);
            db.AddInParameter(dbCommand, "@AccountIdentifier", DbType.String, contactSocial.AccountIdentifier);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, contactSocial.Status);
            db.AddInParameter(dbCommand, "@Primary", DbType.Boolean, true);
            if (contactSocial.GlobalPreferences != null)
                db.AddInParameter(dbCommand, "@GlobalPrefrence", DbType.Boolean, contactSocial.GlobalPreferences);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, contactSocial.UpdatedBy);
            db.AddInParameter(dbCommand, "@UpdatedDate", DbType.String, contactSocial.UpdatedDate);
            db.AddInParameter(dbCommand, "@BadSocial", DbType.Boolean, contactSocial.BadSocial);
            db.AddInParameter(dbCommand, "@OptIn", DbType.Boolean, contactSocial.OptIn);
            db.AddInParameter(dbCommand, "@Preferred", DbType.Boolean, contactSocial.Preferred);
            db.AddInParameter(dbCommand, "@ContactStatusTypeID", DbType.Int64, contactSocial.ContactStatusTypeID);
            try
            {
                var obj = db.ExecuteScalar(dbCommand);
                if (obj != null)
                {
                    saved = Convert.ToInt32(obj);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateSocial", "EnrollmentDAL", ex.Message);
            }
            return saved;
        }

        public static int InsertSocial(ContactSocial contactSocial)
        {
            int saved = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            var dbCommand = db.GetStoredProcCommand("dbo.usp_UC_PL_Social_Insert");
            db.AddInParameter(dbCommand, "@SocialTypeID", DbType.Int64, contactSocial.SocialTypeID);
            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, contactSocial.PlayerID);
            db.AddInParameter(dbCommand, "@AccountIdentifier", DbType.String, contactSocial.AccountIdentifier);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, contactSocial.Status);
            db.AddInParameter(dbCommand, "@Primary", DbType.Boolean, true);
            db.AddInParameter(dbCommand, "@GlobalPrefrence", DbType.Boolean, contactSocial.GlobalPreferences);
            db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, contactSocial.CreatedBy);
            db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, contactSocial.CreatedDate);
            db.AddInParameter(dbCommand, "@BadSocial", DbType.Boolean, contactSocial.BadSocial);
            db.AddInParameter(dbCommand, "@OptIn", DbType.Boolean, contactSocial.OptIn);
            db.AddInParameter(dbCommand, "@Preferred", DbType.Boolean, contactSocial.Preferred);
            db.AddInParameter(dbCommand, "@ContactStatusTypeID", DbType.Int64, contactSocial.ContactStatusTypeID);
            try
            {
                var obj = db.ExecuteScalar(dbCommand);
                if (obj != null)
                {
                    saved = Convert.ToInt32(obj);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertSocial", "EnrollmentDAL", ex.Message);
            }
            return saved;
        }

        public static List<ContactSocial> GetSocial(long playerId, long? playerSocialId)
        {
            var lstObjPlayerInfo = new List<ContactSocial>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            var dbCommand = db.GetStoredProcCommand("usp_UC_PL_SOCIAL_GetAll");

            db.AddInParameter(dbCommand, "@PlayerID", DbType.String, playerId);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, true);
            if (playerSocialId != null)
                db.AddInParameter(dbCommand, "@PlayerSocialID", DbType.String, playerSocialId);
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    lstObjPlayerInfo = ReadSocial(dataReader);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetSocial", "EnrollmentDAL", ex.Message);
            }

            return lstObjPlayerInfo;
        }
        private static List<ContactSocial> ReadSocial(IDataReader dataReader)
        {
            var lstObjPlayerInfo = new List<ContactSocial>();
            try
            {
                if (dataReader != null)
                {
                    while (dataReader.Read())
                    {
                        var objPlayerSms = new ContactSocial
                        {
                            PlayerSocialID = DataParser.GetSafeLong(dataReader, "PlayerSocialID", 0),
                            AccountIdentifier = DataParser.GetSafeString(dataReader, "AccountIdentifier", string.Empty),
                            Preferred = DataParser.GetSafeBool(dataReader, "Preferred", false),
                            Primary = DataParser.GetSafeBool(dataReader, "Primary", false),
                            SocialTypeID = DataParser.GetSafeLong(dataReader, "SocialTypeID", 0),
                            Status = DataParser.GetSafeBool(dataReader, "Active", false),
                            Type = DataParser.GetSafeString(dataReader, "SocialType", string.Empty),
                            GlobalPreferences = DataParser.GetSafeBool(dataReader, "GlobalPrefrence", false),
                            BadSocial = DataParser.GetSafeBool(dataReader, "BadSocial", false),
                            OptIn = DataParser.GetSafeBool(dataReader, "OptIn", false),
                            ContactStatusTypeID = DataParser.GetSafeLong(dataReader, "ContactStatusTypeID", 0)
                        };
                        lstObjPlayerInfo.Add(objPlayerSms);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ReadSocial", "EnrollmentDAL", ex.Message);
            }
            return lstObjPlayerInfo;
        }
        #endregion

        #region Duplicate Account

        public static DataSet GetDuplicateAccount(string firstName, string lastName, DateTime? birthDate, string gender, string city, string state, string address,string typeId,string identificationId)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            var dbCommand = db.GetStoredProcCommand("usp_UC_PL_Enroll_GetDuplicate");

            if (!string.IsNullOrEmpty(firstName) && firstName.Trim() != "")
                db.AddInParameter(dbCommand, "@FirstName", DbType.String, firstName);
            if (!string.IsNullOrEmpty(lastName) && lastName.Trim() != "")
                db.AddInParameter(dbCommand, "@LastName", DbType.String, lastName);
            if (birthDate != null)
                db.AddInParameter(dbCommand, "@BirthdDate", DbType.DateTime, birthDate);
            if (!string.IsNullOrEmpty(gender) && gender.Trim() != "")
                db.AddInParameter(dbCommand, "@Gender", DbType.String, gender);
            if (!string.IsNullOrEmpty(city) && city.Trim() != "")
                db.AddInParameter(dbCommand, "@City", DbType.String, city);
            if (!string.IsNullOrEmpty(state) && state.Trim() != "")
                db.AddInParameter(dbCommand, "@State", DbType.String, state);
            if (!string.IsNullOrEmpty(address) && address.Trim() != "")
                db.AddInParameter(dbCommand, "@Address", DbType.String, address);
            if (!string.IsNullOrEmpty(typeId) && typeId.Trim() != "")
                db.AddInParameter(dbCommand, "@TypeID", DbType.String, typeId);
            if (!string.IsNullOrEmpty(identificationId) && identificationId.Trim() != "")
                db.AddInParameter(dbCommand, "@IdentificationID", DbType.String, identificationId);

            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetDuplicateAccount", "EnrollmentDAL", ex.Message);
            }
            return ds;
        }

        #endregion

        #region Identification
        public static long DeleteIdentification(PlayerIdentification identity)
        {
            long identificationId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_Identification_Update");
            db.AddInParameter(dbCommand, "@PlayerIdentificationID", DbType.Int64, identity.ID);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, false);
            db.AddInParameter(dbCommand, "@source", DbType.String, StaticGlobalValues._source);
            db.AddInParameter(dbCommand, "@sourcePropertyID", DbType.Int64, identity.sourcePropertyID);
            db.AddInParameter(dbCommand, "@userId", DbType.String, identity.userId);
            db.AddInParameter(dbCommand, "@authorizerID", DbType.String, identity.authorizerID);
            db.AddInParameter(dbCommand, "@transactionDate", DbType.DateTime, DateTime.Now);
            try
            {
                identificationId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("PlayerIdentificationInsUpd", "EnrollPlayerDAL", ex.Message);
            }
            return identificationId;
        }

        public static long InsertIdentification(PlayerIdentification identity)
        {
            long identificationId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_Identification_Insert");
            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, identity.PlayerId);
            db.AddInParameter(dbCommand, "@IDNumber", DbType.String, identity.IDNumber);
            if (identity.ExpireDate != DateTime.MinValue)
                db.AddInParameter(dbCommand, "@ExpireDate", DbType.DateTime, identity.ExpireDate);
            else
                db.AddInParameter(dbCommand, "@ExpireDate", DbType.DateTime, new DateTime(2079, 6, 6));

            db.AddInParameter(dbCommand, "@IdentificationTypeID", DbType.Int64, identity.IdentificationTypeId);
            if (identity.Gender != "-1")
                db.AddInParameter(dbCommand, "@Gender", DbType.AnsiString, identity.Gender);
            if (identity.CountryCodeId > 0)
                db.AddInParameter(dbCommand, "@CountryCodeID", DbType.Int64, identity.CountryCodeId);
            if (identity.StateCodeId > 0)
                db.AddInParameter(dbCommand, "@StateCodeID", DbType.Int64, identity.StateCodeId);
            db.AddInParameter(dbCommand, "@IDVerify", DbType.Boolean, identity.IDVerify);
            if (identity.IDVerifyDate != DateTime.MinValue)
                db.AddInParameter(dbCommand, "@IDVerifyDate", DbType.DateTime, identity.IDVerifyDate);

            if (identity.BirthDay != DateTime.MinValue)
                db.AddInParameter(dbCommand, "@BirthDay", DbType.DateTime, identity.BirthDay);

            if (identity.NationalityId > 0)
                db.AddInParameter(dbCommand, "@NationalityID", DbType.Int64, identity.NationalityId);

            db.AddInParameter(dbCommand, "@Primary", DbType.Boolean, identity.Primary);
            db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, identity.CreatedBy);
            db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, identity.CreatedDate);
            db.AddInParameter(dbCommand, "@source", DbType.String, StaticGlobalValues._source);
            db.AddInParameter(dbCommand, "@sourcePropertyID", DbType.Int64, identity.sourcePropertyID);
            db.AddInParameter(dbCommand, "@userId", DbType.String, identity.userId);
            db.AddInParameter(dbCommand, "@authorizerID", DbType.String, identity.authorizerID);
            db.AddInParameter(dbCommand, "@transactionDate", DbType.DateTime, DateTime.Now);
            db.AddInParameter(dbCommand, "@IsNonUSCitizen", DbType.Boolean, identity.NonUSCitizen);
            try
            {
                identificationId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("PlayerIdentificationInsUpd", "EnrollPlayerDAL", ex.Message);
            }
            return identificationId;
        }

        public static long UpdateIdentification(PlayerIdentification identity)
        {
            long identificationId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_Identification_Update");
            db.AddInParameter(dbCommand, "@PlayerIdentificationID", DbType.Int64, identity.ID);
            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, identity.PlayerId);
            db.AddInParameter(dbCommand, "@IDNumber", DbType.String, identity.IDNumber);
            if (identity.ExpireDate != DateTime.MinValue)
                db.AddInParameter(dbCommand, "@ExpireDate", DbType.DateTime, identity.ExpireDate);
            else
                db.AddInParameter(dbCommand, "@ExpireDate", DbType.DateTime, new DateTime(2079, 6, 6));
            db.AddInParameter(dbCommand, "@IdentificationTypeID", DbType.Int64, identity.IdentificationTypeId);
            if (identity.Gender != "-1")
                db.AddInParameter(dbCommand, "@Gender", DbType.AnsiString, identity.Gender);
            if (identity.CountryCodeId > 0)
                db.AddInParameter(dbCommand, "@CountryCodeID", DbType.Int64, identity.CountryCodeId);
            if (identity.StateCodeId > 0)
                db.AddInParameter(dbCommand, "@StateCodeID", DbType.Int64, identity.StateCodeId);
            db.AddInParameter(dbCommand, "@IDVerify", DbType.Boolean, identity.IDVerify);
            if (identity.IDVerifyDate != DateTime.MinValue)
                db.AddInParameter(dbCommand, "@IDVerifyDate", DbType.DateTime, identity.IDVerifyDate);

            if (identity.BirthDay != DateTime.MinValue)
                db.AddInParameter(dbCommand, "@BirthDay", DbType.DateTime, identity.BirthDay);

            if (identity.NationalityId > 0)
                db.AddInParameter(dbCommand, "@NationalityID", DbType.Int64, identity.NationalityId);

            db.AddInParameter(dbCommand, "@Primary", DbType.Boolean, identity.Primary);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, true);
            db.AddInParameter(dbCommand, "@Bad", DbType.Boolean, identity.Bad);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, identity.UpdatedBy);
            db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, identity.UpdatedDate);
            db.AddInParameter(dbCommand, "@source", DbType.String, StaticGlobalValues._source);
            db.AddInParameter(dbCommand, "@sourcePropertyID", DbType.Int64, identity.sourcePropertyID);
            db.AddInParameter(dbCommand, "@userId", DbType.String, identity.userId);
            db.AddInParameter(dbCommand, "@authorizerID", DbType.String, identity.authorizerID);
            db.AddInParameter(dbCommand, "@transactionDate", DbType.DateTime, DateTime.Now);
            db.AddInParameter(dbCommand, "@IsNonUSCitizen", DbType.Boolean, identity.NonUSCitizen);

            if (identity.IDImage != null)
                db.AddInParameter(dbCommand, "@IDImage", DbType.Binary, identity.IDImage);


            try
            {
                identificationId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("PlayerIdentificationInsUpd", "EnrollPlayerDAL", ex.Message);
            }
            return identificationId;
        }

        public static List<PlayerIdentification> GetIdentification(long playerId, long? playerIdentificationId)
        {
            var lstObjPlayerInfo = new List<PlayerIdentification>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            var dbCommand = db.GetStoredProcCommand("USP_UC_PL_Identification_Get");

            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerId);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, true);
            if (playerIdentificationId != null)
                db.AddInParameter(dbCommand, "@PlayerIdentificationID", DbType.Int64, playerIdentificationId);

            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    lstObjPlayerInfo = ReadIdentification(dataReader);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetIdentification", "EnrollmentDAL", ex.Message);
            }

            return lstObjPlayerInfo;
        }
        private static List<PlayerIdentification> ReadIdentification(IDataReader dataReader)
        {
            var lstPlayerInfo = new List<PlayerIdentification>();
            try
            {
                if (dataReader != null)
                {
                    while (dataReader.Read())
                    {
                        var objPlayerInfo = new PlayerIdentification
                        {
                            ID = DataParser.GetSafeLong(dataReader, "PLayerIdentificationID", 0),
                            PlayerId = DataParser.GetSafeLong(dataReader, "PLayerID", 0),
                            IDNumber = DataParser.GetSafeString(dataReader, "IDNumber", ""),
                            ExpireDate = DataParser.GetSafeDateTime(dataReader, "ExpireDate", DateTime.MinValue),
                            IdentificationTypeId = DataParser.GetSafeLong(dataReader, "IdentificationTypeID", 0),
                            CountryCodeId = DataParser.GetSafeLong(dataReader, "CountryCodeID", 0),
                            StateCodeId = DataParser.GetSafeLong(dataReader, "StateCodeID", 0),
                            IDVerify = DataParser.GetSafeBool(dataReader, "IDVerify", false),
                            IDVerifyDate = DataParser.GetSafeDateTime(dataReader, "IDVerifyDate", DateTime.Now),
                            BirthDay = DataParser.GetSafeDateTime(dataReader, "BirthDay", DateTime.MinValue),
                            NationalityId = DataParser.GetSafeLong(dataReader, "NationalityID", 0),
                            Primary = DataParser.GetSafeBool(dataReader, "Primary", false),
                            Gender = DataParser.GetSafeString(dataReader, "Gender", ""),
                            Bad = DataParser.GetSafeBool(dataReader, "Bad", false),
                            PropertyId = DataParser.GetSafeLong(dataReader, "PropertyID", 0),
                            IsSSN = DataParser.GetSafeBool(dataReader, "IsSSN", false),
                            NonUSCitizen = DataParser.GetSafeBool(dataReader, "IsNonUSCitizen", false),
                        };

                        lstPlayerInfo.Add(objPlayerInfo);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ReadIdentification", "EnrollmentDAL", ex.Message);
            }
            return lstPlayerInfo;
        }
        #endregion

        public static DataSet GetDuplicateAccountDetail(long playerId)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            var dbCommand = db.GetStoredProcCommand("usp_UC_PL_Enroll_GetDuplicateAccountDetail");

            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerId);
            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetDuplicateAccountDetail", "EnrollmentDAL", ex.Message);
            }
            return ds;
        }

        public static DataSet GetContactTypeStatus()
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            var dbCommand = db.GetStoredProcCommand("usp_UC_X_ContactTypeStatus_GetAll");

            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetContactTypeStatus", "EnrollmentDAL", ex.Message);
            }
            return ds;
        }

        #region PlayerStatusFlags
        public static DataSet GetPlayerStatusFlagsList(long playerid)
        {
            DataSet dsSysnc = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_FlagType_GetAll");
            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerid);
            try
            {
                dsSysnc = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPlayerStatusFlagsList", "PlayerStatusFlagsDAL", ex.Message);
            }

            return dsSysnc;

        }

        public static long UpdatePlayerStatusFlags(PlayerStatusFlags playerStatusFlag)
        {
            long flagTypeId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_PlayerFlagType_InsUpd");
            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerStatusFlag.PlayerId);
            db.AddInParameter(dbCommand, "@FlagTypeID", DbType.Int64, playerStatusFlag.FlagTypeID);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, playerStatusFlag.Active);
            db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, playerStatusFlag.CreatedBy);

            try
            {
                flagTypeId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPlayerStatusFlagsList", "PlayerStatusFlagsDAL", ex.Message);
            }
            return flagTypeId;
        }
        # endregion

        public static DataSet GetScanDataByKey(string ScanDataKey,long propertyId)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_ScanData_Get");
                db.AddInParameter(dbCommand, "@ScanDataKey", DbType.String, ScanDataKey);
                db.AddInParameter(dbCommand, "@PropertyID", DbType.String, propertyId);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetScanDataByKey", "EnrollmentDAL", ex.Message);
            }
            return ds;
        }

        // <summary>
        /// get country code
        /// </summary>
        public static DataSet GetCountryCode(long? countrycodeId, long? propertyId)
        {
            DataSet dsSysnc = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_CountryCode_GetAll");
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, true);
            db.AddInParameter(dbCommand, "@CountryCodeID", DbType.Int64, countrycodeId);
            db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, propertyId);
            try
            {
                dsSysnc = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetCountryCodeList", "PlayerDAL", ex.Message);
            }

            return dsSysnc;

        }

        public static bool CheckIfPropertyHasSypderMode(long propertyId)
        {
            bool isSpyderMode = true;
            DataSet dsEnrollmentConfigDetail = GetPropertyEnrollmentConfigDetail(propertyId);
            if (dsEnrollmentConfigDetail != null && dsEnrollmentConfigDetail.Tables[0].Rows.Count > 0)
            {
                isSpyderMode = Convert.ToBoolean(dsEnrollmentConfigDetail.Tables[0].Rows[0]["EnrollmentMode"]) ? true : false;
            }

            return isSpyderMode;
        }

        public static DataSet GetPropertyEnrollmentConfigDetail(long propertyId)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_EnrollmentConfig_GetByPropertyID");
                db.AddInParameter(dbCommand, "@PropertyId", DbType.Int64, propertyId);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPropertyEnrollmentConfigDetail", "EnrollmentDAL", ex.Message);
            }

            return ds;
        }

        public static long GetContactStatusId(ContactStatusTypeEnum contactStatus)
        {
            long result = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            var dbCommand = db.GetStoredProcCommand("dbo.USP_UC_X_GetContactStatusId");
            var value = GetValidContactStatus(contactStatus).GetDisplayShortName();
            db.AddInParameter(dbCommand, "@contactStatus", DbType.String, value);
            try
            {
                result = Convert.ToInt64(db.ExecuteScalar(dbCommand));
                return result;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("USP_UC_X_GetContactStatusId", "EnrollmentDAL", ex.Message);
            }

            return result;
        }

        private static ContactStatusTypeEnum GetValidContactStatus(ContactStatusTypeEnum contactStatus)
        {
            if (contactStatus.GetDisplayShortName().IsIn(ContactStatusTypeEnum.No.GetDisplayShortName(), ContactStatusTypeEnum.NoneProvided.GetDisplayShortName()))
            {
                contactStatus = ContactStatusTypeEnum.RefusedNoneProvided;
            }

            return contactStatus;
        }
    }
}

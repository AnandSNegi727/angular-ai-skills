using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Linq;
using BUSINESS.Interfaces;
using Entity;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utitlity;
using Microsoft.Practices.EnterpriseLibrary.Data;

namespace ATI.Loyalty.WebApp.BUSINESS
{
    /// <summary>
    /// Class CorporateRewardsDAL.
    /// </summary>
    /// <seealso cref="BUSINESS.Interfaces.ICorporateRewardsDAL" />
    public class CorporateRewardsDAL : ICorporateRewardsDAL
    {
        #region Constants        

        /// <summary>
        /// The usp uc pl corporate reward mapping bulk insert
        /// </summary>
        private const string Usp_UC_PL_CorporateRewardMapping_BulkInsert = "usp_UC_PL_CorporateRewardMapping_BulkInsert";

        /// <summary>
        /// The udt player corporate reward information
        /// </summary>
        private const string UDTPlayerCorporateRewardInfo = "@UDTPlayerCorporateRewardInfo";

        /// <summary>
        /// The corporate reward identifier
        /// </summary>
        private const string CorporateRewardId = "@CorporateRewardId";

        /// <summary>
        /// The player identifier return
        /// </summary>
        private const string UPDATED_BY = "@UpdatedBy";
        #endregion

        #region Interface Implementation

        /// <summary>
        /// Players the corporate information bulk insert.
        /// </summary>
        /// <param name="corporateRewardInfo">The corporate reward information.</param>
        /// <param name="FailedPlayerIDs">The failed player i ds.</param>
        /// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
        public bool PlayerCorporateInfoBulkInsert(CorporateRewardInfo corporateRewardInfo)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(XCCnnString);
            SqlConnection objSqlCon = null;
            try
            {
                string conn = db.ConnectionString;
                using (objSqlCon = new SqlConnection(conn))
                {
                    objSqlCon.Open();
                    SqlCommand sqlComm = new SqlCommand(Usp_UC_PL_CorporateRewardMapping_BulkInsert, objSqlCon);
                    OasisLoyaltyTableValueParameter<PlayerInfo> tvp = new OasisLoyaltyTableValueParameter<PlayerInfo>(ATI.Loyalty.Common.Shared.GlobalConstants.PlayerCorporateRewardInfoTVP);
                    tvp.AddRange(corporateRewardInfo.AssociatedPlayers);
                    sqlComm.Parameters.Add(tvp.PopulateInputParameter<PlayerInfo>(UDTPlayerCorporateRewardInfo, corporateRewardInfo.AssociatedPlayers));
                    SqlParameter corporateRewardIdParam = new SqlParameter(CorporateRewardId, SqlDbType.BigInt);
                    corporateRewardIdParam.Value = corporateRewardInfo.CorporateRewardID;
                    sqlComm.Parameters.Add(corporateRewardIdParam);
                    sqlComm.Parameters.AddWithValue(UPDATED_BY, corporateRewardInfo.UserName);
                    sqlComm.CommandType = CommandType.StoredProcedure;
                    sqlComm.ExecuteNonQuery();
                    objSqlCon.Close();
                }
            }
            catch (SqlException ex)
            {
                ErrorLoggerDAL.ErrorLog("PlayerCorporateInfoBulkInsert", "CorporateRewardDAL", ex.Message);
                return false;
            }
            finally
            {
                if (objSqlCon != null && objSqlCon.State == ConnectionState.Open)
                    objSqlCon.Close();
            }

            return true;
        }

        #endregion


        #region Member Variables
        private const string XCCnnString = "LoyaltyConnString";
        #endregion

        #region Public Methods
        /// <summary>
        /// Inserts a corporate reward in table UC_X_CorporateReward.
        /// </summary>
        /// <param name="corporateReward">CorporateReward to be inserted.</param>
        /// <returns>once the CorporateReward is inserted it returns the CorporateRewardID.</returns>
        public long CorporateReward_Insert(CorporateRewardInfo corporateReward)
        {
            long corporateRewardId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand;

            string PropertyIDs = string.Empty;
            string PropertyGroupIDs = string.Empty;

            if (corporateReward.AssociatedProperties != null && corporateReward.AssociatedProperties.Any())
            {
                PropertyGroupIDs = String.Join(",", corporateReward.AssociatedProperties.Where(x => x.IsPropertyGroup == true).Select(x => x.PropertyId));
                PropertyIDs = String.Join(",", corporateReward.AssociatedProperties.Where(x => x.IsPropertyGroup == false).Select(x => x.PropertyId));
            }

            dbCommand = db.GetStoredProcCommand("USP_UC_X_CorporateReward_Insert");
            db.AddInParameter(dbCommand, "@Name", DbType.String, corporateReward.Name);
            db.AddInParameter(dbCommand, "@Description", DbType.String, corporateReward.Description);
            db.AddInParameter(dbCommand, "@Address1", DbType.String, corporateReward.Address1);
            db.AddInParameter(dbCommand, "@Address2", DbType.String, corporateReward.Address2);
            db.AddInParameter(dbCommand, "@Address3", DbType.String, corporateReward.Address3);
            db.AddInParameter(dbCommand, "@Country", DbType.String, corporateReward.Country);
            db.AddInParameter(dbCommand, "@City", DbType.String, corporateReward.City);
            db.AddInParameter(dbCommand, "@State", DbType.String, corporateReward.State);
            db.AddInParameter(dbCommand, "@Zip", DbType.String, corporateReward.Zip);
            db.AddInParameter(dbCommand, "@Phone", DbType.String, corporateReward.Phone);
            db.AddInParameter(dbCommand, "@Email", DbType.String, corporateReward.Email);
            db.AddInParameter(dbCommand, "@WebSite", DbType.String, corporateReward.Website);
            db.AddInParameter(dbCommand, "@Contact", DbType.String, corporateReward.Contact);
            db.AddInParameter(dbCommand, "@CompanyCode", DbType.String, corporateReward.CompanyCode);
            db.AddInParameter(dbCommand, "@CompanyName", DbType.String, corporateReward.CompanyName);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, corporateReward.Active);
            db.AddInParameter(dbCommand, "@User", DbType.String, corporateReward.UserName);
            db.AddInParameter(dbCommand, "@PropertyGroupIDs", DbType.String, PropertyGroupIDs);
            db.AddInParameter(dbCommand, "@PropertyIDs", DbType.String, PropertyIDs);



            try
            {
                corporateRewardId = SafeDataUtil.SafeLong(db.ExecuteScalar(dbCommand));

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("CorporateReward_Insert", "CorporateRewardsDAL", ex.Message);
            }
            return corporateRewardId;
        }

        /// <summary>
        /// Gets the detail of the particular Corporate Reward for the given CorporateRewardID.
        /// </summary>
        /// <param name="corporateRewardID">CorporateRewardID against whom details has to be retrieved.</param>
        /// <returns>List of CorporateReward Details</returns>
        public List<CorporateRewardInfo> CorporateReward_Get(long? corporateRewardID = null)
        {
            List<CorporateRewardInfo> lstCorporateRewardInfo = new List<CorporateRewardInfo>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand;

            dbCommand = db.GetStoredProcCommand("USP_UC_X_CorporateReward_Get");
            db.AddInParameter(dbCommand, "@CorporateRewardID", DbType.Int64, corporateRewardID);
            try
            {
                using (IDataReader reader = db.ExecuteReader(dbCommand))
                {
                    while (reader != null && reader.Read())
                    {
                        CorporateRewardInfo objCorporateReward = new CorporateRewardInfo();
                        objCorporateReward.CorporateRewardID = SafeDataUtil.SafeLong(reader["ID"]);
                        string Name = SafeDataUtil.SafeString(reader["NAME"]);
                        objCorporateReward.Name = string.IsNullOrEmpty(Name) ? null : Name;
                        objCorporateReward.Description = SafeDataUtil.SafeString(reader["Description"]);
                        objCorporateReward.Address1 = SafeDataUtil.SafeString(reader["Address1"]);
                        objCorporateReward.Address2 = SafeDataUtil.SafeString(reader["Address2"]);
                        objCorporateReward.Address3 = SafeDataUtil.SafeString(reader["Address3"]);
                        objCorporateReward.Country = SafeDataUtil.SafeString(reader["Country"]);
                        objCorporateReward.City = SafeDataUtil.SafeString(reader["City"]);
                        objCorporateReward.State = SafeDataUtil.SafeString(reader["State"]);
                        objCorporateReward.Zip = SafeDataUtil.SafeString(reader["Zip"]);
                        objCorporateReward.Phone = SafeDataUtil.SafeString(reader["Phone"]);
                        objCorporateReward.Email = SafeDataUtil.SafeString(reader["Email"]);
                        objCorporateReward.Website = SafeDataUtil.SafeString(reader["WebSite"]);
                        objCorporateReward.Contact = SafeDataUtil.SafeString(reader["Contact"]);
                        objCorporateReward.Active = SafeDataUtil.SafeBool(reader["Active"].ToString());
                        string CompanyCode = SafeDataUtil.SafeString(reader["CompanyCode"]);
                        objCorporateReward.CompanyCode = string.IsNullOrEmpty(CompanyCode) ? null : CompanyCode;
                        string CompanyName = SafeDataUtil.SafeString(reader["CompanyName"]);
                        objCorporateReward.CompanyName = string.IsNullOrEmpty(CompanyName) ? null : CompanyName;
                        lstCorporateRewardInfo.Add(objCorporateReward);
                    }
                }
            }

            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("CorporateReward_Get", "CorporateRewardsDAL", ex.Message);
            }
            return lstCorporateRewardInfo;
        }

        /// <summary>
        /// Updates corporate reward details in table UC_X_CorporateReward for given CorporateRewardID.
        /// </summary>
        /// <param name="corporateReward">CorporateReward Details to be Updated.</param>
        /// <returns>once the CorporateReward is Updated it returns CorporateRewardID.</returns>
        public long CorporateReward_Update(CorporateRewardInfo corporateReward)
        {
            long corporateRewardId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand;

            string PropertyIDs = string.Empty;
            string PropertyGroupIDs = string.Empty;

            if (corporateReward.AssociatedProperties != null && corporateReward.AssociatedProperties.Any())
            {
                PropertyGroupIDs = String.Join(",", corporateReward.AssociatedProperties.Where(x => x.IsPropertyGroup == true).Select(x => x.PropertyId));
                PropertyIDs = String.Join(",", corporateReward.AssociatedProperties.Where(x => x.IsPropertyGroup == false).Select(x => x.PropertyId));
            }

            dbCommand = db.GetStoredProcCommand("USP_UC_X_CorporateReward_Update");

            db.AddInParameter(dbCommand, "@CorporateRewardID", DbType.Int64, corporateReward.CorporateRewardID);
            db.AddInParameter(dbCommand, "@Name", DbType.String, corporateReward.Name);
            db.AddInParameter(dbCommand, "@Description", DbType.String, corporateReward.Description);
            db.AddInParameter(dbCommand, "@Address1", DbType.String, corporateReward.Address1);
            db.AddInParameter(dbCommand, "@Address2", DbType.String, corporateReward.Address2);
            db.AddInParameter(dbCommand, "@Address3", DbType.String, corporateReward.Address3);
            db.AddInParameter(dbCommand, "@Country", DbType.String, corporateReward.Country);
            db.AddInParameter(dbCommand, "@City", DbType.String, corporateReward.City);
            db.AddInParameter(dbCommand, "@State", DbType.String, corporateReward.State);
            db.AddInParameter(dbCommand, "@Zip", DbType.String, corporateReward.Zip);
            db.AddInParameter(dbCommand, "@Phone", DbType.String, corporateReward.Phone);
            db.AddInParameter(dbCommand, "@Email", DbType.String, corporateReward.Email);
            db.AddInParameter(dbCommand, "@WebSite", DbType.String, corporateReward.Website);
            db.AddInParameter(dbCommand, "@Contact", DbType.String, corporateReward.Contact);
            db.AddInParameter(dbCommand, "@CompanyCode", DbType.String, corporateReward.CompanyCode);
            db.AddInParameter(dbCommand, "@CompanyName", DbType.String, corporateReward.CompanyName);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, corporateReward.Active);
            db.AddInParameter(dbCommand, "@User", DbType.String, corporateReward.UserName);
            db.AddInParameter(dbCommand, "@PropertyGroupIDs", DbType.String, PropertyGroupIDs);
            db.AddInParameter(dbCommand, "@PropertyIDs", DbType.String, PropertyIDs);

            try
            {
                corporateRewardId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("CorporateReward_Update", "CorporateRewardsDAL", ex.Message);
            }
            return corporateRewardId;
        }

        /// <summary>
        /// This method inserts the CorporateReward-Property Mappings in table UC_X_PropertyCorporateRewardMapping.
        /// </summary>
        /// <param name="corporateRewardID">CorporateRewardID against whom the Properties are to be associated.</param>
        /// <param name="propertyIDs">propertyIDs in string form separated by ','. For EX "1,2,3,4"</param>
        /// <returns>once the PropertyCorporateRewardMapping is Updated it returns PropertyCorporateRewardMappingID.</returns>
        public string USP_UC_X_PropertyCorporateRewardMapping_Insert(long corporateRewardID, string propertyIDs)
        {
            string result = string.Empty;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand;
            dbCommand = db.GetStoredProcCommand("USP_UC_X_PropertyCorporateRewardMapping_Insert");

            db.AddInParameter(dbCommand, "@CorporateRewardID", DbType.Int64, corporateRewardID);
            db.AddInParameter(dbCommand, "@PropertyIDs", DbType.String, propertyIDs);

            try
            {

                DataSet ds = db.ExecuteDataSet(dbCommand);
                DataTable dt = ds.Tables[0];
                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    result = row["ResultReason"].ToString();
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("USP_UC_X_PropertyCorporateRewardMapping_Insert", "CorporateRewardsDAL", ex.Message);
            }

            return result;
        }

        /// <summary>
        /// Gets the CorporateReward-Property Mappings for given CorporateReward.
        /// </summary>
        /// <param name="corporateReward">CorporateReward against whom mappings has to be retrieved.</param>
        /// <returns>Corporate Reward Instance with updated Mappings.</returns>
        public List<Property> USP_UC_X_PropertyCorporateRewardMapping_Get(long corporateRewardID)
        {
            List<Property> lstProperty = new List<Property>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand;

            dbCommand = db.GetStoredProcCommand("USP_UC_X_PropertyCorporateRewardMapping_Get");
            db.AddInParameter(dbCommand, "@CorporateRewardID", DbType.Int64, corporateRewardID);
            try
            {
                using (IDataReader reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        Property propertyDetails = new Property();
                        propertyDetails.PropertyId = SafeDataUtil.SafeLong(reader["PropertyID"]);
                        propertyDetails.PropertyName = SafeDataUtil.SafeString(reader["PropertyName"]);
                        propertyDetails.IsPropertyGroup = SafeDataUtil.SafeBool(reader["IsGroup"].ToString());
                        lstProperty.Add(propertyDetails);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("USP_UC_X_PropertyCorporateRewardMapping_Get", "CorporateRewardsDAL", ex.Message);
            }
            return lstProperty;

        }

        /// <summary>
        /// Inserts AdjustmentEntry in table UC_PL_CorporateRewardAdjustment for given CorporateRewardID.
        /// </summary>
        /// <param name="corporateReward">>CorporateReward against whom Adjustment has to be inserted.</param>
        /// <returns>CorporateRewardAdjustmentID after successfully insertion of Adjustment.</returns>
        public long USP_UC_PL_CorporateRewardAdjustment_Insert(CorporateRewardInfo corporateReward)
        {
            long CorporateRewardAdjustmentID = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand;

            dbCommand = db.GetStoredProcCommand("USP_UC_PL_CorporateRewardAdjustment_Insert");
            db.AddInParameter(dbCommand, "@CorporateRewardID", DbType.Int64, corporateReward.CorporateRewardID);
            db.AddInParameter(dbCommand, "@UserID", DbType.String, corporateReward.UserName);
            db.AddInParameter(dbCommand, "@Workstation", DbType.String, corporateReward.WorkStation);
            db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, corporateReward.AdjustmentPropertyID);
            db.AddInParameter(dbCommand, "@AdjustedAmount", DbType.Decimal, corporateReward.Amount);
            db.AddInParameter(dbCommand, "@GamingDate", DbType.DateTime, DateTime.Now);
            db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, corporateReward.UserName);
            db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, DateTime.Now);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, corporateReward.UserName);
            db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, DateTime.Now);

            try
            {
                CorporateRewardAdjustmentID = SafeDataUtil.SafeLong(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("USP_UC_PL_CorporateRewardAdjustment_Insert", "CorporateRewardsDAL", ex.Message);
            }
            return CorporateRewardAdjustmentID;
        }

        /// <summary>
        /// Gets the CorporateReward-Player Mappings for given CorporateRewardID.
        /// </summary>
        /// <param name="corporateReward">CorporateReward against whom mappings has to be retrieved.</param>
        /// <returns>Corporate Reward Instance with updated Mappings.</returns>
        public CorporateRewardInfo USP_UC_PL_PlayerCorporateRewardMapping_Get(long CorporateRewardID, string UniversalPlayerID)
        {
            CorporateRewardInfo corporateReward = new CorporateRewardInfo();
            corporateReward.AssociatedProperties = new List<Property>();
            corporateReward.AssociatedPlayers = new List<PlayerInfo>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand;
            dbCommand = db.GetStoredProcCommand("USP_UC_PL_PlayerCorporateRewardMapping_Get");
            db.AddInParameter(dbCommand, "@CorporateRewardID", DbType.Int64, CorporateRewardID);
            if (!String.IsNullOrEmpty(UniversalPlayerID))
            {
                db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.String, UniversalPlayerID);
            }
            try
            {
                using (IDataReader reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        PlayerInfo playerDetails = new PlayerInfo();
                        playerDetails.FIRSTNAME = SafeDataUtil.SafeString(reader["FullName"]).Trim();
                        playerDetails.UniversalPlayerId = SafeDataUtil.SafeString(reader["UniversalPlayerID"]).Trim();
                        playerDetails.IsEarner = SafeDataUtil.SafeBool(reader["IsEarner"].ToString());
                        playerDetails.IsRedeemer = SafeDataUtil.SafeBool(reader["IsRedeemer"].ToString());
                        playerDetails.Active = SafeDataUtil.SafeBool(reader["IsActive"].ToString());
                        corporateReward.AssociatedPlayers.Add(playerDetails);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("USP_UC_PL_PlayerCorporateRewardMapping_Get", "CorporateRewardsDAL", ex.Message);
            }
            return corporateReward;
        }

        /// <summary>
        /// Gets the reward running balances.
        /// </summary>
        /// <param name="corporateRewardId">The corporate reward identifier.</param>
        /// <returns>List of reward running balance</returns>
        public List<RewardRunningBalance> GetRewardRunningBalances(long corporateRewardId)
        {
            List<RewardRunningBalance> balances = new List<RewardRunningBalance>();

            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand;
            dbCommand = db.GetStoredProcCommand("USP_UC_PL_BalanceRundown_Get");
            db.AddInParameter(dbCommand, "@CorporateRewardId", DbType.Int64, corporateRewardId);

            try
            {
                using (IDataReader reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        balances.Add(new RewardRunningBalance()
                        {
                            Amount = SafeDataUtil.SafeDecimal(reader["Amount"]),
                            Balance = SafeDataUtil.SafeDecimal(reader["Balance"]),
                            Location = SafeDataUtil.SafeString(reader["Location"]),
                            PatronId = SafeDataUtil.SafeString(reader["PatronId"]),
                            TransactionDateTime = SafeDataUtil.SafeDateTime(reader["TransactionDateTime"]),
                            TransactionId = SafeDataUtil.SafeLong(reader["TransactionId"]),
                            TransactionType = SafeDataUtil.SafeString(reader["TransactionType"])
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("USP_UC_PL_BalanceRundown_Get", "CorporateRewardsDAL", ex.Message);
            }

            return balances;
        }

        /// <summary>
        /// Gets the reward redemption detail.
        /// </summary>
        /// <param name="transactionId">The transaction identifier.</param>
        /// <returns></returns>
        public RewardRedemptionDetail GetRewardRedemptionDetail(long transactionId)
        {
            RewardRedemptionDetail detail = null;

            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand;
            dbCommand = db.GetStoredProcCommand("USP_UC_PL_CorporateRewardRedemption_GetById");
            db.AddInParameter(dbCommand, "@TransactionId", DbType.Int64, transactionId);

            try
            {
                using (IDataReader reader = db.ExecuteReader(dbCommand))
                {
                    reader.Read();

                    detail = new RewardRedemptionDetail()
                    {
                        Amount = SafeDataUtil.SafeDecimal(reader["RedeemedAmount"]),
                        GamingDate = SafeDataUtil.SafeDateTime(reader["GamingDate"]),
                        Location = SafeDataUtil.SafeString(reader["RedemptionLocation"]),
                        OutletId = SafeDataUtil.SafeLong(reader["OutletID"]),
                        PlayerId = SafeDataUtil.SafeString(reader["UniversalPlayerID"]),
                        TransactionDateTime = SafeDataUtil.SafeDateTime(reader["TransactionDateTime"])
                    };
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("USP_UC_PL_CorporateRewardRedemption_GetById", "CorporateRewardsDAL", ex.Message);
            }

            return detail;
        }

        /// <summary>
        /// Gets the reward earning detail.
        /// </summary>
        /// <param name="transactionId">The transaction identifier.</param>
        /// <returns></returns>
        public static RewardEarningDetail GetRewardEarningDetail(long transactionId)
        {
            RewardEarningDetail detail = null;

            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand;
            dbCommand = db.GetStoredProcCommand("USP_UC_PL_CorporateRewardEarning_GetById");
            db.AddInParameter(dbCommand, "@TransactionId", DbType.Int64, transactionId);

            try
            {
                using (IDataReader reader = db.ExecuteReader(dbCommand))
                {
                    reader.Read();

                    detail = new RewardEarningDetail()
                    {
                        Amount = SafeDataUtil.SafeDecimal(reader["Earned"]),
                        ExpirationDate = SafeDataUtil.SafeDateTime(reader["ExpirationDateTime"]),
                        RewardsRuleId = SafeDataUtil.SafeLong(reader["FlexRuleId"]),
                        GamingDate = SafeDataUtil.SafeDateTime(reader["GamingDate"]),
                        Location = SafeDataUtil.SafeString(reader["PropertyName"]),
                        OutletId = 0, //Earning doesn't contain OutletId
                        PlayerId = SafeDataUtil.SafeString(reader["UniversalPlayerID"]),
                        TransactionDateTime = SafeDataUtil.SafeDateTime(reader["TransactionDate"])
                    };
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("USP_UC_PL_CorporateRewardEarning_GetById", "CorporateRewardsDAL", ex.Message);
            }

            return detail;
        }

        /// <summary>
        /// Gets the reward adjustment detail.
        /// </summary>
        /// <param name="transactionId">The transaction identifier.</param>
        /// <returns></returns>
        public static RewardAdjustmentDetail GetRewardAdjustmentDetail(long transactionId)
        {
            RewardAdjustmentDetail detail = null;

            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand;
            dbCommand = db.GetStoredProcCommand("USP_UC_PL_CorporateRewardAdjustment_GetById");
            db.AddInParameter(dbCommand, "@TransactionId", DbType.Int64, transactionId);

            try
            {
                using (IDataReader reader = db.ExecuteReader(dbCommand))
                {
                    reader.Read();

                    detail = new RewardAdjustmentDetail()
                    {
                        Amount = SafeDataUtil.SafeDecimal(reader["Adjusted"]),
                        ExpirationDate = SafeDataUtil.SafeDateTime(reader["ExpirationDateTime"]),
                        GamingDate = SafeDataUtil.SafeDateTime(reader["GamingDate"]),
                        Location = SafeDataUtil.SafeString(reader["PropertyName"]),
                        TransactionDateTime = SafeDataUtil.SafeDateTime(reader["TransactionDate"]),
                        UserId = SafeDataUtil.SafeString(reader["UserID"]),
                        WorkStation = SafeDataUtil.SafeString(reader["Workstation"])
                    };
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetRewardAdjustmentDetail", "CorporateRewardsDAL", ex.Message);
            }

            return detail;
        }

        public static List<Property> GetRedemptionLocations()
        {
            List<Property> lstProp = new List<Property>();

            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand;
            dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_Property_GetAll");

            try
            {
                using (IDataReader reader = db.ExecuteReader(dbCommand))
                {
                    while (reader != null && reader.Read())
                    {
                        Property objProperty = new Property();
                        objProperty.PropertyId = SafeDataUtil.SafeLong(reader["PropertyID"]);
                        objProperty.PropertyName = SafeDataUtil.SafeString(reader["PropertyName"]);
                        objProperty.IsSelected = SafeDataUtil.SafeBool(reader["Active"].ToString());
                        lstProp.Add(objProperty);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetRedemptionLocation", "CorporateRewardsDAL", ex.Message);
            }

            return lstProp;
        }

        public static List<Property> GetRedemptionAllLocations(long? corporateRewardID = null)
        {
            List<Property> lstProp = new List<Property>();

            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand;
            dbCommand = db.GetStoredProcCommand("dbo.USP_UC_X_CorporateReward_PropertyGroupProperty_Get");
            db.AddInParameter(dbCommand, "@PropertyIDs", DbType.Int64, corporateRewardID);

            try
            {
                using (IDataReader reader = db.ExecuteReader(dbCommand))
                {
                    while (reader != null && reader.Read())
                    {
                        Property objProperty = new Property();
                        objProperty.PropertyId = SafeDataUtil.SafeLong(reader["Id"]);
                        objProperty.PropertyName = SafeDataUtil.SafeString(reader["PropertyName"]);
                        objProperty.IsPropertyGroup = SafeDataUtil.SafeBool(reader["IsPropertyGroup"].ToString());
                        lstProp.Add(objProperty);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetRedemptionLocation", "CorporateRewardsDAL", ex.Message);
            }

            return lstProp;
        }

        public static string USP_UC_PL_CorporateRewardMapping_Insert(long CorporateRewardID, PlayerInfo playerInfo)
        {
            string result = string.Empty;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand;

            dbCommand = db.GetStoredProcCommand("USP_UC_PL_PlayerCorporateRewardMapping_Insert");
            db.AddInParameter(dbCommand, "@CorporateRewardID", DbType.Int64, CorporateRewardID);
            db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.String, playerInfo.UniversalPlayerId);
            db.AddInParameter(dbCommand, "@IsRedeemer", DbType.Boolean, playerInfo.IsRedeemer);
            db.AddInParameter(dbCommand, "@IsEarner", DbType.Boolean, playerInfo.IsEarner);
            db.AddInParameter(dbCommand, "@IsActive", DbType.Boolean, playerInfo.IsActive);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, playerInfo.UpdatedBy);
            try
            {
                DataSet ds = db.ExecuteDataSet(dbCommand);
                DataTable dt = ds.Tables[0];
                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    result = row["ResultReason"].ToString();
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("USP_UC_PL_CorporateRewardMapping_Insert", "CorporateRewardsDAL", ex.Message);
            }
            return result;
        }
        #endregion

        public static DataSet GetAuthorisationReason()
        {
            DataSet ds = new DataSet();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.LOYALTYCONNSTRING);
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_CorporateRewardAdjustmentReason_Get");
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetAuthorisationReason", "CorporateRewardDAL", ex.Message);
            }

            return ds;

        }


        #region Corporate Reward Matrix
        public static bool PlayerCorporateInfoBulkInsert(CorporateRewardInfo corporateRewardInfo, out string FailedPlayerIDs)
        {
            FailedPlayerIDs = string.Empty;

            DataTable dtPlayerInfo = new DataTable();
            dtPlayerInfo.Columns.Add("CorporateRewardID", typeof(long));
            dtPlayerInfo.Columns.Add("UniversalPlayerID", typeof(string));
            dtPlayerInfo.Columns.Add("PlayerID", typeof(long));
            dtPlayerInfo.Columns.Add("ProgramParticipantType", typeof(string));
            dtPlayerInfo.Columns.Add("IsActive", typeof(string));

            foreach (var item in corporateRewardInfo.AssociatedPlayers)
            {
                if (item.IsEarner)
                    dtPlayerInfo.Rows.Add(corporateRewardInfo.CorporateRewardID, Convert.ToString(item.UniversalPlayerId), 0, "EARNER", item.IsActive);

                if (item.IsRedeemer)
                    dtPlayerInfo.Rows.Add(corporateRewardInfo.CorporateRewardID, Convert.ToString(item.UniversalPlayerId), 0, "REDEEMER", item.IsActive);
            }

            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(XCCnnString);
            DataSet PlayerDS = new DataSet();
            SqlConnection objSqlCon = null;
            try
            {
                string conn = db.ConnectionString;

                using (objSqlCon = new SqlConnection(conn))
                {
                    objSqlCon.Open();
                    SqlCommand sqlComm = new SqlCommand("USP_UC_PL_CorporateRewardMapping_BulkInsert", objSqlCon);

                    SqlParameter playerParam = new SqlParameter("@UDTPlayerCorporateRewardInfo", SqlDbType.Structured)
                    {
                        TypeName = "PlayerCorporateRewardInfo",
                        Value = dtPlayerInfo
                    };
  
                    SqlParameter failedPlayerIDs = new SqlParameter("@PlayerIDReturn", SqlDbType.VarChar)
                        {
                            Direction = ParameterDirection.Output,
                            Size = -1
                        };

                    sqlComm.Parameters.Add(playerParam);
                    sqlComm.Parameters.Add(failedPlayerIDs);
                    sqlComm.CommandType = CommandType.StoredProcedure;

                    sqlComm.ExecuteNonQuery();

                    FailedPlayerIDs = Convert.ToString(sqlComm.Parameters["@PlayerIDReturn"].Value);
                    if (!string.IsNullOrWhiteSpace(FailedPlayerIDs))
                    {
                        FailedPlayerIDs = string.Join(",", FailedPlayerIDs.Split(',').Distinct<string>().ToList<string>());
                    }

                    objSqlCon.Close();
                }
            }
            catch (SqlException ex)
            {
                ErrorLoggerDAL.ErrorLog("PlayerCorporateInfoBulkInsert", "CorporateRewardDAL", ex.Message);
                return false;
            }
            finally
            {
                if (objSqlCon != null && objSqlCon.State == ConnectionState.Open)
                    objSqlCon.Close();
            }
            return true;
        }
        public static long USP_UC_X_CorporateRewardMatrix_InsUpd(CorpRewardMatrix corporateRewardMatrix)
        {
            long CorporateRewardMatrixID = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand;

            dbCommand = db.GetStoredProcCommand("[dbo].[usp_UC_X_CorporateRewardMatrix_InsUpd]");
            db.AddInParameter(dbCommand, "@ID", DbType.Int64, corporateRewardMatrix.ID);
            db.AddInParameter(dbCommand, "@CorporateRewardID", DbType.Int64, corporateRewardMatrix.CorporateRewardID);
            db.AddInParameter(dbCommand, "@CorporateRewardMatrixName", DbType.String, corporateRewardMatrix.RewardMatrixName);
            db.AddInParameter(dbCommand, "@RatingTypeID", DbType.Int64, corporateRewardMatrix.RatingTypeID);
            db.AddInParameter(dbCommand, "@RatingEarningSourceId", DbType.Int64, corporateRewardMatrix.RatingEarningSourceId);
            db.AddInParameter(dbCommand, "@Factor", DbType.Int64, corporateRewardMatrix.Factor);
            db.AddInParameter(dbCommand, "@Basis", DbType.Int64, corporateRewardMatrix.Basis);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, corporateRewardMatrix.Active);
            db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, corporateRewardMatrix.CreatedBy);
            db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, DateTime.Now);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, corporateRewardMatrix.UpdatedBy);
            db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, DateTime.Now);
            try
            {
                CorporateRewardMatrixID = SafeDataUtil.SafeLong(db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("USP_UC_PL_CorporateRewardMatrix_InsUpd", "CorporateRewardsDAL", ex.Message);
            }
            return CorporateRewardMatrixID;
        }

        public static List<CorpRewardMatrix> GetAllRatingType()
        {
            List<CorpRewardMatrix> lstRatingType = new List<CorpRewardMatrix>();

            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_RatingTypes_GetAll");
            try
            {
                CorpRewardMatrix _corporateRewardType = null;
                using (IDataReader reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        _corporateRewardType = new CorpRewardMatrix();
                        _corporateRewardType.ID = DataParser.GetSafeLong(reader, "ID", 0);
                        _corporateRewardType.RatingTypeID = DataParser.GetSafeLong(reader, "RatingTypeID", 0);
                        _corporateRewardType.RatingTypeName = DataParser.GetSafeString(reader, "RatingTypeName", string.Empty);
                        _corporateRewardType.Active = DataParser.GetSafeBool(reader, "Active", false);
                        lstRatingType.Add(_corporateRewardType);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetAllRatingType", "CorporateRewardDAL", ex.Message);
            }
            return lstRatingType;
        }

        public static List<CorpRewardEarningSource> GetCorporateRewardEarningSource(long ratingTypeID)
        {
            List<CorpRewardEarningSource> lstCorporateRewardEarningSource = new List<CorpRewardEarningSource>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("[dbo].[USP_UC_X_CorporateRewardEarningSource_Get]");
            db.AddInParameter(dbCommand, "@RatingTypeID", DbType.Int64, ratingTypeID);
            try
            {
                CorpRewardEarningSource _corporateRewardEarningSource = null;
                using (IDataReader reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        _corporateRewardEarningSource = new CorpRewardEarningSource();
                        _corporateRewardEarningSource.ID = DataParser.GetSafeLong(reader, "ID", 0);
                        _corporateRewardEarningSource.RatingTypeID = DataParser.GetSafeLong(reader, "RatingTypeID", 0);
                        _corporateRewardEarningSource.RatingSource = DataParser.GetSafeString(reader, "RatingSource", string.Empty);
                        _corporateRewardEarningSource.Active = DataParser.GetSafeBool(reader, "Active", false);
                        lstCorporateRewardEarningSource.Add(_corporateRewardEarningSource);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetCorporateRewardEarningSource", "CorporateRewardsDAL", ex.Message);
            }
            return lstCorporateRewardEarningSource;
        }
        #endregion


        #region Get Corporate Reward Matrix Get
        public static List<CorpRewardMatrix> GetCorpRewardMatrix(long? RewardMatrixID = null, long? corporateRewardID = null)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.LOYALTYCONNSTRING);
            List<CorpRewardMatrix> lstCorpRewardMatrix = new List<CorpRewardMatrix>();
            DbCommand dbCommand = db.GetStoredProcCommand("[dbo].[USP_UC_X_CorporateRewardMatrix_GetById]");
            if (RewardMatrixID != 0)
            {
                db.AddInParameter(dbCommand, "@ID", DbType.Int64, RewardMatrixID);
                db.AddInParameter(dbCommand, "@corporateRewardID", DbType.Int64, corporateRewardID);
            }
            try
            {
                CorpRewardMatrix CorpRewardMatrix = null;
                using (IDataReader reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        CorpRewardMatrix = new CorpRewardMatrix();
                        CorpRewardMatrix.ID = DataParser.GetSafeLong(reader, "ID", 0);
                        CorpRewardMatrix.RewardMatrixName = DataParser.GetSafeString(reader, "CorporateRewardMatrixName", string.Empty);
                        CorpRewardMatrix.RatingTypeID = DataParser.GetSafeLong(reader, "RatingTypeID", 0);
                        CorpRewardMatrix.RatingTypeName = DataParser.GetSafeString(reader, "RatingTypeName", string.Empty);
                        CorpRewardMatrix.RatingEarningSourceId = DataParser.GetSafeLong(reader, "RatingEarningSourceId", 0);
                        CorpRewardMatrix.Active = DataParser.GetSafeBool(reader, "Active", false);
                        CorpRewardMatrix.Factor = DataParser.GetSafeLong(reader, "Factor", 0);
                        CorpRewardMatrix.Basis = DataParser.GetSafeLong(reader, "Basis", 0);
                        lstCorpRewardMatrix.Add(CorpRewardMatrix);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetCorpRewardMatrix", "CorporateRewardsDAL", ex.Message);
            }
            return lstCorpRewardMatrix;
        }
        #endregion
    }
}
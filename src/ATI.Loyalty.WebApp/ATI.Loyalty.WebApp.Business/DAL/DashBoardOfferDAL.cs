using ATI.Loyalty.Common.Business.Utilities;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.WebApp.Entity;
using BUSINESS.Interfaces;
using Entity;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Transactions;
using System.Web.Configuration;

namespace ATI.Loyalty.WebApp.Business
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="BUSINESS.Interfaces.IDashboardOfferDAL" />
    public class DashBoardOfferDAL : IDashboardOfferDAL
    {
        #region Constants
        private const string PLAYER_ID_VAR_NAME = "PlayerID";
        private const string PROPERTY_FILTER_VAR_NAME = "PropertyIDs";
        private const string DEFAULT_PROPERTY_VAR_NAME = "DefaultPropertyID";
        private const string GET_ACTIVE_MASTER_OFFERS_PROCEDURE_NAME = "OFR.USP_UC_PL_Offer_Get_NotAssignedByPlayer";
        private const string OFFER_MASTER_ID_PARAM_NAME = "OfferMasterId";
        private const string OFFER_TYPE_ID_PARAM_NAME = "OfferTypeId";
        private const string OFFER_NAME_PARAM_NAME = "OfferName";
        private const string OFFER_CODE_PARAM_NAME = "OfferCode";
        private const string OFFER_TYPE_PARAM_NAME = "OfferTypeName";
        private const string OFFER_START_DATE_PARAM_NAME = "AvailableStartDate";
        private const string OFFER_END_DATE_PARAM_NAME = "AvailableEndDate";
        private const string OFFER_BLACKOUT_PARAM_NAME = "BlackOut";
        private const string OFFER_AMOUNT_PARAM_NAME = "Amount";
        private const string OFFER_PROPERTY_PARAM_NAME = "PropertyName";
        private const string OFFER_PROPERTYS_PARAM_NAME = "PropertyNames";
        private const string OFFER_CORPPROPS_PARAM_NAME = "CorpProps";
        private const string IS_KIOSK_PARAM_NAME = "IsKiosk";
        private const string TOP = "@Top";
        private const string SKIP = "@Skip";
        private const string STATUS_LIST = "StatusList";
        private const string IS_PRIVATE = "IsPrivate";
        private const string ExcludeKioskAndBonusing = "@ExcludeIsBonusAndKiosk";
        private const string IS_ASSIGNED_FROM_GROUPSOPTION = "@IsAssignedFromGroupsOption";
        private const string CAMPAIGN_CODE = "@CampaignCode";
        private const string SELECTED_OFFER_MASTERID = "@SelectedOfferMasterId";
        private const string VALIDATE_FROM_DATE_PARM = "ValidFromDate";
        private const string VALIDATE_TO_DATE_PARM = "ValidToDate";
        private const string PLAYER_OFFER_ID_PARAM = "PlayerOfferID";
        //Procedures
        private const string OFR_USP_UC_PL_Offer_Get_ActiveByPlayer = "OFR.USP_UC_PL_Offer_Get_ActiveByPlayer";
        private const string OFR_USP_UC_X_OfferReason_Get = "OFR.usp_UC_X_OfferReason_Get";
        private const string OFR_USP_UC_X_GetPropertyID = "OFR.USP_UC_X_GetPropertyID";
        private const string OFR_USP_UC_X_OfferMaster_GetActive = "OFR.usp_UC_X_OfferMaster_GetActive";
        private const string OFR_USP_UC_PL_Offer_GetByPlayerOfferID = "OFR.USP_UC_PL_Offer_GetByPlayerOfferID";
        private const string OFR_UC_X_OfferMasterExclusion_GetByOfferId = "OFR.UC_X_OfferMasterExclusion_GetByOfferId";
        private const string OFR_USP_UC_PL_Offer_Insert = "ofr.usp_UC_PL_Offer_Insert";
        private const string OFR_USP_UC_PL_Offer_RemoveOfferFromPlayer = "OFR.usp_UC_PL_Offer_RemoveOfferFromPlayer";
        private const string OFR_USP_UC_PL_Offer_Reserve = "ofr.usp_UC_PL_Offer_Reserve";
        private const string OFR_USP_UC_PL_Offer_VoidByOfferMasterId = "OFR.usp_UC_PL_Offer_VoidByOfferMasterId";
        private const string OFR_USP_UC_PL_OfferRedeem_Redeem = "ofr.usp_UC_PL_OfferRedeem_Redeem";
        private const string OFR_USP_UC_X_OfferMaster_VoidByOfferMasterId = "OFR.USP_UC_X_OfferMaster_VoidByOfferMasterId";
        private const string USP_UC_X_Property_CurrentDatetime = "dbo.usp_UC_X_Property_CurrentDatetime";
        private const string OFR_USP_UC_PL_AssignedOfferByBarcode = "OFR.USP_UC_PL_AssignedOfferByBarcode";
        private const string OFR_USP_UC_PL_Offer_Update = "OFR.usp_UC_PL_Offer_Update";
        private const string OFR_USP_PlayerOfferBulkUpload_Ins = "OFR.USP_PlayerOfferBulkUpload_Ins";
        private const string OFR_USP_PlayerOfferBulk_upd = "OFR.USP_PlayerOfferBulk_upd";

        #endregion
        #region GetOfferByPlayerID

        /// <summary>
        /// Gets the offer reason.
        /// </summary>
        /// <returns></returns>
        public DataSet GetOfferReason()
        {
            DataSet ds = new DataSet();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
                DbCommand dbCommand = db.GetStoredProcCommand(OFR_USP_UC_X_OfferReason_Get);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }

            return ds;

        }


        /// <summary>
        /// Gets the offer.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <param name="Status">The status.</param>
        /// <param name="PropertyIDs">The property i ds.</param>
        /// <param name="DefaultPropertyID">The default property identifier.</param>
        /// <param name="DAPOVERRIDE"></param>
        /// <returns></returns>
        public DataSet GetOffer(long PlayerID, string Status, string PropertyIDs, long DefaultPropertyID, int skip, int top, string offerName, DateTime? ValidDateFrom, DateTime? ValidToDate)
        {
            DataSet ds = new DataSet();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
                DbCommand dbCommand = db.GetStoredProcCommand(OFR_USP_UC_PL_Offer_Get_ActiveByPlayer);
                if (PlayerID != 0)
                    db.AddInParameter(dbCommand, PLAYER_ID_VAR_NAME, DbType.Int64, PlayerID);
                db.AddInParameter(dbCommand, STATUS_LIST, DbType.AnsiString, Status);
                if (PropertyIDs != "")
                    db.AddInParameter(dbCommand, PROPERTY_FILTER_VAR_NAME, DbType.String, PropertyIDs);
                if (DefaultPropertyID != 0)
                    db.AddInParameter(dbCommand, DEFAULT_PROPERTY_VAR_NAME, DbType.Int64, DefaultPropertyID);
                db.AddInParameter(dbCommand, TOP, DbType.Int32, top);
                db.AddInParameter(dbCommand, SKIP, DbType.Int32, skip);
                if (!string.IsNullOrEmpty(offerName))
                    db.AddInParameter(dbCommand, OFFER_NAME_PARAM_NAME, DbType.String, offerName);
                if (ValidDateFrom != null)
                    db.AddInParameter(dbCommand, VALIDATE_FROM_DATE_PARM, DbType.DateTime, ValidDateFrom);
                if (ValidToDate != null)
                    db.AddInParameter(dbCommand, VALIDATE_TO_DATE_PARM, DbType.DateTime, ValidToDate);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }

            return ds;

        }



        /// <summary>
        /// Gets the dap property list.
        /// </summary>
        /// <param name="OfferMasterID">The offer master identifier.</param>
        /// <param name="playerId">The player identifier.</param>
        /// <returns></returns>
        public DataSet GetDapPropertyList(long OfferMasterID, long playerId)
        {
            DataSet ds = new DataSet();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
                DbCommand dbCommand = db.GetStoredProcCommand(OFR_USP_UC_X_GetPropertyID);
                db.AddInParameter(dbCommand, OFFER_MASTER_ID_PARAM_NAME, DbType.Int64, OfferMasterID);
                db.AddInParameter(dbCommand, PLAYER_ID_VAR_NAME, DbType.Int64, playerId);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }

            return ds;

        }

        /// <summary>
        /// Gets the active offer master.
        /// </summary>
        /// <returns></returns>
        public DataSet GetActiveOfferMaster(bool? isPrivate = null)
        {
            DataSet ds = new DataSet();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
                DbCommand dbCommand = db.GetStoredProcCommand(OFR_USP_UC_X_OfferMaster_GetActive);
                if (isPrivate.HasValue)
                    db.AddInParameter(dbCommand, "@IsPrivate", DbType.Boolean, isPrivate.Value);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }

            return ds;
        }

        /// <summary>
        /// Gets the not assigned offer.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="propertyIDs">The property i ds.</param>
        /// <param name="defaultPropertyID">The default property identifier.</param>
        /// <returns></returns>
        public List<MasterOffer> GetNotAssignedOffer(long playerID, string propertyIDs, long defaultPropertyID, bool? isPrivate, int skip = 0, int top = 54, string offerName = null, 
                                                     DateTime? validFrom = null, DateTime? validTo = null, string campaignCode = null, string selectedOfferIds = null, bool isAdvanceSearch = false)
        {
            List<MasterOffer> offers = new List<MasterOffer>();
            MasterOffer masterOffer;
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
                DbCommand dbCommand = db.GetStoredProcCommand(GET_ACTIVE_MASTER_OFFERS_PROCEDURE_NAME);
                if (playerID != 0)
                    db.AddInParameter(dbCommand, PLAYER_ID_VAR_NAME, DbType.Int64, playerID);
                if (!string.IsNullOrEmpty(propertyIDs))
                    db.AddInParameter(dbCommand, PROPERTY_FILTER_VAR_NAME, DbType.String, propertyIDs);
                if (defaultPropertyID != 0)
                    db.AddInParameter(dbCommand, DEFAULT_PROPERTY_VAR_NAME, DbType.Int64, defaultPropertyID);
                db.AddInParameter(dbCommand, TOP, DbType.Int32, top);
                db.AddInParameter(dbCommand, SKIP, DbType.Int32, skip);
                if (!string.IsNullOrWhiteSpace(offerName))
                    db.AddInParameter(dbCommand, OFFER_NAME_PARAM_NAME, DbType.AnsiString, offerName);
                if (validFrom.HasValue)
                    db.AddInParameter(dbCommand, VALIDATE_FROM_DATE_PARM, DbType.DateTime, validFrom.Value);
                if (validTo.HasValue)
                {
                    System.TimeSpan duration = new System.TimeSpan(0, 23, 59, 59);
                    DateTime toDate = validTo.Value + duration;
                    db.AddInParameter(dbCommand, VALIDATE_TO_DATE_PARM, DbType.DateTime, toDate);
                }
                    
                if (isPrivate != null)
                    db.AddInParameter(dbCommand, IS_PRIVATE, DbType.Boolean, isPrivate);
                if (!string.IsNullOrWhiteSpace(campaignCode))
                    db.AddInParameter(dbCommand, CAMPAIGN_CODE, DbType.String, campaignCode);
                if (!string.IsNullOrWhiteSpace(selectedOfferIds))
                    db.AddInParameter(dbCommand, SELECTED_OFFER_MASTERID, DbType.String, selectedOfferIds);

                db.AddInParameter(dbCommand, ExcludeKioskAndBonusing, DbType.Boolean, true);
                db.AddInParameter(dbCommand, IS_ASSIGNED_FROM_GROUPSOPTION, DbType.Boolean, isAdvanceSearch);
                DataSet dsMasterOffers = db.ExecuteDataSet(dbCommand);

                if (dsMasterOffers != null && dsMasterOffers.Tables.Count > 0)
                {
                    foreach (DataRow offer in dsMasterOffers.Tables[0].AsEnumerable())
                    {
                        masterOffer = new MasterOffer();
                        masterOffer.OfferMasterId = SafeDataUtil.SafeLong(offer[OFFER_MASTER_ID_PARAM_NAME]);
                        masterOffer.OfferTypeId = SafeDataUtil.SafeLong(offer[OFFER_TYPE_ID_PARAM_NAME]);
                        masterOffer.OfferName = SafeDataUtil.SafeString(offer[OFFER_NAME_PARAM_NAME]);
                        masterOffer.OfferCode = SafeDataUtil.SafeString(offer[OFFER_CODE_PARAM_NAME]);
                        masterOffer.OfferTypeName = SafeDataUtil.SafeString(offer[OFFER_TYPE_PARAM_NAME]);
                        masterOffer.AvailableStartDate = SafeDataUtil.SafeDateTime(offer[OFFER_START_DATE_PARAM_NAME]);
                        masterOffer.AvailableEndDate = SafeDataUtil.SafeDateTime(offer[OFFER_END_DATE_PARAM_NAME]);
                        masterOffer.BlackOut = SafeDataUtil.SafeInt(offer[OFFER_BLACKOUT_PARAM_NAME]);
                        masterOffer.Amount = SafeDataUtil.SafeDecimal(offer[OFFER_AMOUNT_PARAM_NAME]);
                        masterOffer.PropertyName = SafeDataUtil.SafeString(offer[OFFER_PROPERTY_PARAM_NAME]);
                        masterOffer.PropertyNames = SafeDataUtil.SafeString(offer[OFFER_PROPERTYS_PARAM_NAME]);
                        masterOffer.CorpProps = SafeDataUtil.SafeString(offer[OFFER_CORPPROPS_PARAM_NAME]);
                        masterOffer.IsKiosk = SafeDataUtil.SafeBool(offer[IS_KIOSK_PARAM_NAME].ToString());
                        masterOffer.IsPrivate = SafeDataUtil.SafeBool(offer[IS_PRIVATE].ToString());
                        offers.Add(masterOffer);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            return offers;
        }

        /// <summary>
        /// Gets the offer detail.
        /// </summary>
        /// <param name="PlayerOfferID"></param>
        /// <param name="OfferMasterID"></param>
        /// <param name="propertyIDs"></param>
        /// <param name="sqlConnectionObj"></param>
        /// <param name="sqlTransaction"></param>
        /// <returns></returns>
        public DataSet GetOfferDetail(long PlayerOfferID = 0, long OfferMasterID = 0, string propertyIDs = "", SqlConnection sqlConnectionObj = null, SqlTransaction sqlTransaction = null)
        {
            DataSet ds = new DataSet();
            string strConnectionString = WebConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ConnectionString;
            if (sqlConnectionObj == null)
            {
                using (var objSqlCon = new SqlConnection(strConnectionString))
                {
                    GetOfferDetailExecute(PlayerOfferID, OfferMasterID, propertyIDs, ds, objSqlCon, sqlTransaction);
                }
            }
            else
            {
                GetOfferDetailExecute(PlayerOfferID, OfferMasterID, propertyIDs, ds, sqlConnectionObj, sqlTransaction);
            }

            return ds;
        }

        private void GetOfferDetailExecute(long PlayerOfferID, long OfferMasterID, string propertyIDs, DataSet ds, SqlConnection objSqlCon, SqlTransaction sqlTransaction)
        {
            try
            {
                SqlCommand sqlCommand = new SqlCommand(OFR_USP_UC_PL_Offer_GetByPlayerOfferID, objSqlCon, sqlTransaction);
                sqlCommand.CommandType = CommandType.StoredProcedure;
                if (PlayerOfferID != 0)
                    sqlCommand.Parameters.AddWithValue($"@{PLAYER_OFFER_ID_PARAM}", PlayerOfferID);
                if (OfferMasterID != 0)
                    sqlCommand.Parameters.AddWithValue($"@{OFFER_MASTER_ID_PARAM_NAME}", OfferMasterID);
                if (propertyIDs != "")
                    sqlCommand.Parameters.AddWithValue($"@{PROPERTY_FILTER_VAR_NAME}", propertyIDs);

                if (objSqlCon.State != ConnectionState.Open)
                    objSqlCon.Open();
                using (SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand))
                {
                    sqlDataAdapter.Fill(ds);
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex.ToString());
            }
        }

        /// <summary>
        /// Gets the offer exculsion.
        /// </summary>
        /// <param name="OfferMasterPropertyId">The offer master property identifier.</param>
        /// <returns></returns>
        public DataSet GetOfferExculsion(long OfferMasterPropertyId)
        {
            DataSet ds = new DataSet();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
                DbCommand dbCommand = db.GetStoredProcCommand(OFR_UC_X_OfferMasterExclusion_GetByOfferId);
                db.AddInParameter(dbCommand, OFFER_MASTER_ID_PARAM_NAME, DbType.Int64, OfferMasterPropertyId);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }

            return ds;

        }

        #endregion

        /// <summary>
        /// Usps the uc pl offer insert.
        /// </summary>
        /// <param name="OfferMasterId">The offer master identifier.</param>
        /// <param name="PlayerID">The player identifier.</param>
        /// <param name="PlayerMod">The player mod.</param>
        /// <param name="OutletID">The outlet identifier.</param>
        /// <param name="GamingDate">The gaming date.</param>
        /// <param name="TransactionDate">The transaction date.</param>
        /// <param name="Quantity">The quantity.</param>
        /// <param name="GrossAmount">The gross amount.</param>
        /// <param name="Memo">The memo.</param>
        /// <param name="Expiration">The expiration.</param>
        /// <param name="Status">The status.</param>
        /// <param name="UserID">The user identifier.</param>
        /// <param name="RedeemdDate">The redeemd date.</param>
        /// <param name="VoidedDate">The voided date.</param>
        /// <param name="UpdatedBy">The updated by.</param>
        /// <param name="ValidationNumber">The validation number.</param>
        /// <param name="AuthorizerID">The authorizer identifier.</param>
        /// <param name="sourcePropertyID"></param>
        /// <param name="authorizerID"></param>
        /// <returns></returns>
        public long usp_UC_PL_Offer_Insert(long OfferMasterId, long PlayerID, int PlayerMod, long? OutletID = null, DateTime? GamingDate = null, DateTime? TransactionDate = null, long? Quantity = null, decimal? GrossAmount = null, string Memo = null, DateTime? Expiration = null, long? Status = null, string UserID = null, DateTime? RedeemdDate = null, DateTime? VoidedDate = null, string UpdatedBy = null, string ValidationNumber = null, long? sourcePropertyID = null, string authorizerID = null)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = null;

            dbCommand = db.GetStoredProcCommand(OFR_USP_UC_PL_Offer_Insert);
            try
            {
                db.AddInParameter(dbCommand, "@OfferMasterId", DbType.Int64, OfferMasterId);
                db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, PlayerID);
                db.AddInParameter(dbCommand, "@PlayerMod", DbType.Int32, PlayerMod);
                db.AddInParameter(dbCommand, "@OutletID", DbType.Int64, OutletID);
                db.AddInParameter(dbCommand, "@GamingDate", DbType.Date, GamingDate);
                db.AddInParameter(dbCommand, "@TransactionDate", DbType.DateTime, TransactionDate);
                db.AddInParameter(dbCommand, "@Quantity", DbType.Int64, Quantity);
                db.AddInParameter(dbCommand, "@GrossAmount", DbType.Decimal, GrossAmount);
                db.AddInParameter(dbCommand, "@Memo", DbType.AnsiString, Memo);
                db.AddInParameter(dbCommand, "@Expiration", DbType.DateTime, Expiration);
                db.AddInParameter(dbCommand, "@Status", DbType.Int64, Status);
                db.AddInParameter(dbCommand, "@UserID", DbType.AnsiString, UserID);
                db.AddInParameter(dbCommand, "@source", DbType.String, Entity.StaticGlobalValues._source);
                db.AddInParameter(dbCommand, "@sourcePropertyID", DbType.Int64, sourcePropertyID);

                db.AddInParameter(dbCommand, "@authorizerID", DbType.String, authorizerID);
                long iret = 0;
                iret = Convert.ToInt64(db.ExecuteScalar(dbCommand));
                return iret;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                return 0;
            }
        }

        /// <summary>
        /// Usps the uc pl offer remove offer from player.
        /// </summary>
        /// <param name="PlayerOfferID">The player offer identifier.</param>
        /// <param name="updatedBy">The updated by.</param>
        /// <param name="sourcePropertyID"></param>
        /// <param name="authorizerID"></param>
        /// <returns></returns>
        public int usp_UC_PL_Offer_RemoveOfferFromPlayer(long PlayerOfferID, string updatedBy, long? sourcePropertyID, string authorizerID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = null;

            dbCommand = db.GetStoredProcCommand(OFR_USP_UC_PL_Offer_RemoveOfferFromPlayer);
            try
            {
                db.AddInParameter(dbCommand, "@ID", DbType.Int64, PlayerOfferID);
                db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, updatedBy);
                db.AddInParameter(dbCommand, "@source", DbType.String, StaticGlobalValues._source);
                db.AddInParameter(dbCommand, "@sourcePropertyId", DbType.Int64, sourcePropertyID);
                db.AddInParameter(dbCommand, "@userID", DbType.String, updatedBy);
                db.AddInParameter(dbCommand, "@authorizerID", DbType.String, authorizerID);
                db.AddInParameter(dbCommand, "@transactionDate", DbType.DateTime, DateTime.Now);
                int iret = 0;
                iret = db.ExecuteNonQuery(dbCommand);
                return iret;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                return 0;
            }
        }

        /// <summary>
        /// Usps the uc pl offer reserve offer.
        /// </summary>
        /// <param name="PlayerOfferID">The player offer identifier.</param>
        /// <param name="isReserve">if set to <c>true</c> [is reserve].</param>
        /// <param name="updatedBy">The updated by.</param>
        /// <param name="sourcePropertyID"></param>
        /// <param name="authorizerID"></param>
        /// <returns></returns>
        public int usp_UC_PL_Offer_ReserveOffer(long PlayerOfferID, bool isReserve, string updatedBy, long? sourcePropertyID, string authorizerID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = null;

            dbCommand = db.GetStoredProcCommand(OFR_USP_UC_PL_Offer_Reserve);
            try
            {
                db.AddInParameter(dbCommand, "@PlayerOfferID", DbType.Int64, PlayerOfferID);
                db.AddInParameter(dbCommand, "@IsReserve", DbType.Boolean, isReserve);
                db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, updatedBy);
                db.AddInParameter(dbCommand, "@source", DbType.String, StaticGlobalValues._source);
                db.AddInParameter(dbCommand, "@sourcePropertyId", DbType.Int64, sourcePropertyID);
                db.AddInParameter(dbCommand, "@userID", DbType.String, updatedBy);
                db.AddInParameter(dbCommand, "@authorizerID", DbType.String, authorizerID);
                db.AddInParameter(dbCommand, "@transactionDate", DbType.DateTime, DateTime.Now);
                int iret = 0;
                iret = db.ExecuteNonQuery(dbCommand);
                return iret;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                return 0;
            }
        }

        /// <summary>
        /// Usps the uc pl offer void by offer master identifier.
        /// </summary>
        /// <param name="OfferId">The offer identifier.</param>
        /// <returns></returns>
        public int usp_UC_PL_Offer_VoidByOfferMasterId(long OfferId)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = null;

            dbCommand = db.GetStoredProcCommand(OFR_USP_UC_PL_Offer_VoidByOfferMasterId);
            try
            {
                db.AddInParameter(dbCommand, OFFER_MASTER_ID_PARAM_NAME, DbType.Int64, OfferId);
                int iret = 0;
                iret = Convert.ToInt32(db.ExecuteScalar(dbCommand));
                return iret;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                return 0;
            }
        }

        /// <summary>
        /// Usps the uc pl offer redeem redeem.
        /// </summary>
        /// <param name="PlayerOfferID">The player offer identifier.</param>
        /// <param name="RedemptionAmount">The redemption amount.</param>
        /// <param name="OutletId">The outlet identifier.</param>
        /// <param name="RedeemedBy">The redeemed by.</param>
        /// <param name="RedeemPropertyID">The redeem property identifier.</param>
        /// <param name="sourcePropertyID"></param>
        /// <param name="userId"></param>
        /// <param name="authorizerID"></param>
        /// <param name="isDapOverride"></param>
        /// <returns></returns>
        public long usp_UC_PL_OfferRedeem_Redeem(long PlayerOfferID, decimal RedemptionAmount, long? OutletId, string RedeemedBy, long RedeemPropertyID, long? sourcePropertyID, string userId, string authorizerID, bool isDapOverride)
        {
            var currDefaultPropertyTime = TimeZoneHelper.Instance.ConvertedPropertyDateTimeByPropertyId(DateTime.Now, RedeemPropertyID);
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = null;

            dbCommand = db.GetStoredProcCommand(OFR_USP_UC_PL_OfferRedeem_Redeem);
            try
            {
                db.AddInParameter(dbCommand, "@PlayerOfferID", DbType.Int64, PlayerOfferID);
                if (OutletId != null)
                {
                    db.AddInParameter(dbCommand, "@OutletId", DbType.Int64, OutletId.GetValueOrDefault());
                }
                db.AddInParameter(dbCommand, "@RedemptionAmount", DbType.Decimal, RedemptionAmount);
                db.AddInParameter(dbCommand, "@RedeemedBy", DbType.AnsiString, RedeemedBy);
                db.AddInParameter(dbCommand, "@RedeemPropertyID", DbType.Int64, RedeemPropertyID);
                db.AddInParameter(dbCommand, "@Memo", DbType.AnsiString, RedeemedBy + " - WEBAPP");
                db.AddInParameter(dbCommand, "@source", DbType.String, StaticGlobalValues._source);
                db.AddInParameter(dbCommand, "@sourcePropertyID", DbType.Int64, sourcePropertyID);
                db.AddInParameter(dbCommand, "@userId", DbType.String, RedeemedBy);
                db.AddInParameter(dbCommand, "@authorizerID", DbType.String, authorizerID);
                db.AddInParameter(dbCommand, "@transactionDate", DbType.DateTime, currDefaultPropertyTime);
                db.AddInParameter(dbCommand, "@IsDAPOverride", DbType.Boolean, isDapOverride);
                long iret = 0;
                iret = Convert.ToInt64(db.ExecuteScalar(dbCommand));
                return iret;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                return 0;
            }
        }

        /// <summary>
        /// Usps the uc x offer master void by offer master identifier.
        /// </summary>
        /// <param name="OfferId">The offer identifier.</param>
        /// <param name="sourcePropertyID"></param>
        /// <param name="userId"></param>
        /// <param name="authorizerID"></param>
        /// <returns></returns>
        public int USP_UC_X_OfferMaster_VoidByOfferMasterId(long OfferId, long? sourcePropertyID, string userId, string authorizerID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = null;

            dbCommand = db.GetStoredProcCommand(OFR_USP_UC_X_OfferMaster_VoidByOfferMasterId);
            db.AddInParameter(dbCommand, "@source", DbType.String, StaticGlobalValues._source);
            db.AddInParameter(dbCommand, "@sourcePropertyID", DbType.Int64, sourcePropertyID);
            db.AddInParameter(dbCommand, "@userId", DbType.String, userId);
            db.AddInParameter(dbCommand, "@authorizerID", DbType.String, authorizerID);
            db.AddInParameter(dbCommand, "@transactionDate", DbType.DateTime, DateTime.Now);
            try
            {
                db.AddInParameter(dbCommand, OFFER_MASTER_ID_PARAM_NAME, DbType.Int64, OfferId);
                int iret = 0;
                iret = Convert.ToInt32(db.ExecuteScalar(dbCommand));
                return iret;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                return 0;
            }
        }

        /// <summary>
        /// Usps the uc x property current datetime.
        /// </summary>
        /// <param name="propertyID">The property identifier.</param>
        /// <returns></returns>
        public DateTime usp_UC_X_Property_CurrentDatetime(long propertyID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = null;

            dbCommand = db.GetStoredProcCommand(USP_UC_X_Property_CurrentDatetime);
            try
            {
                db.AddInParameter(dbCommand, "@propertyID", DbType.Int64, propertyID);
                DateTime iret = Convert.ToDateTime(db.ExecuteScalar(dbCommand));
                return iret;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                return DateTime.Now;
            }
        }

        /// <summary>
        /// Assigneds the offer by barcode.
        /// </summary>
        /// <param name="barCode">The bar code.</param>
        /// <param name="PlayerID">The player identifier.</param>
        /// <param name="UserID">The user identifier.</param>
        /// <param name="_lnPropId">The ln property identifier.</param>
        /// <param name="propertyIDs">The property i ds.</param>
        /// <returns></returns>
        public DataSet AssignedOfferByBarcode(string barCode, long PlayerID, string UserID, long _lnPropId, string propertyIDs, bool hasAssignPrivateOfferPermission)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = null;
            DataSet dsData = new DataSet();
            try
            {
                dbCommand = db.GetStoredProcCommand(OFR_USP_UC_PL_AssignedOfferByBarcode);
                db.AddInParameter(dbCommand, "@barcode", DbType.String, barCode);
                db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, PlayerID);
                db.AddInParameter(dbCommand, "@UserID", DbType.String, UserID);
                db.AddInParameter(dbCommand, "@DefaultPropertyID", DbType.Int64, _lnPropId);
                db.AddInParameter(dbCommand, "@PropertyIDs", DbType.String, propertyIDs);
                db.AddInParameter(dbCommand, "@HasPrivateOfferPermission", DbType.Boolean, hasAssignPrivateOfferPermission);
                dsData = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            return dsData;
        }

        /// <summary>
        /// update the status of the offer assigned to player
        /// </summary>
        /// <param name="offerID"></param>
        /// <param name="playerOfferId"></param>
        /// <param name="playerId"></param>
        /// <param name="userId"></param>
        /// <param name="status"></param>
        /// <param name="transactionDate"></param>
        /// <returns></returns>
        public int USP_UC_PL_Offer_Update(long offerID, long playerOfferId, long playerId, string userId, int status, DateTime transactionDate)
        {
            Database db = DatabaseFactory.CreateDatabase(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = null;

            dbCommand = db.GetStoredProcCommand(OFR_USP_UC_PL_Offer_Update);
            db.AddInParameter(dbCommand, "@OfferID", DbType.Int64, offerID);
            db.AddInParameter(dbCommand, "@ID", DbType.String, playerOfferId);
            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerId);
            db.AddInParameter(dbCommand, "@userId", DbType.String, userId);
            db.AddInParameter(dbCommand, "@Status", DbType.Int16, status);
            db.AddInParameter(dbCommand, "@transactionDate", DbType.DateTime, transactionDate);

            try
            {
                int iret = 0;
                iret = Convert.ToInt32(db.ExecuteScalar(dbCommand));
                return iret;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                return 0;
            }
        }
        /// <summary>
        /// insert an offer aginst multiple players
        /// </summary>
        /// <param name="patronOffer"></param>
        /// <param name="sqlConnectionObj"></param>
        /// <param name="sqlTransaction"></param>
        /// <returns></returns>
        public DataSet USP_PlayerOfferBulkUpload_Ins(PatronOffer patronOffer, SqlConnection sqlConnectionObj = null, SqlTransaction sqlTransaction = null)
        {
            DataSet ds = new DataSet();
            string strConnectionString = WebConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ConnectionString;
            if (sqlConnectionObj == null)
            {
                using (var objSqlCon = new SqlConnection(strConnectionString))
                {
                    USP_PlayerOfferBulkUpload_Ins_Execute(patronOffer, ds, objSqlCon, sqlTransaction);
                }
            }
            else
            {
                USP_PlayerOfferBulkUpload_Ins_Execute(patronOffer, ds, sqlConnectionObj, sqlTransaction);
            }

            return ds;
        }

        private static void USP_PlayerOfferBulkUpload_Ins_Execute(PatronOffer patronOffer, DataSet ds, SqlConnection objSqlCon, SqlTransaction sqlTransaction)
        {
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    SqlCommand sqlCommand = new SqlCommand(OFR_USP_PlayerOfferBulkUpload_Ins, objSqlCon, sqlTransaction);
                    sqlCommand.CommandType = CommandType.StoredProcedure;
                    sqlCommand.Parameters.AddWithValue("@OfferMasterId", patronOffer.OfferMasterId);
                    SqlParameter playerGroupsParam = new SqlParameter("@PlayerGroups", SqlDbType.Structured) { Value = patronOffer.PlayerIds };
                    sqlCommand.Parameters.Add(playerGroupsParam);
                    sqlCommand.Parameters.AddWithValue("@PlayerMod", patronOffer.PlayerMode);
                    sqlCommand.Parameters.AddWithValue("@OutletID", patronOffer.OutletId.GetValueOrDefault(0));
                    sqlCommand.Parameters.AddWithValue("@GamingDate", patronOffer.GamingDate);
                    sqlCommand.Parameters.AddWithValue("@TransactionDate", patronOffer.TransactionDate);
                    sqlCommand.Parameters.AddWithValue("@Quantity", patronOffer.Quantity);
                    sqlCommand.Parameters.AddWithValue("@GrossAmount", patronOffer.Amount);
                    sqlCommand.Parameters.AddWithValue("@Memo", patronOffer.Memo??string.Empty);
                    sqlCommand.Parameters.AddWithValue("@Status", patronOffer.Status);
                    sqlCommand.Parameters.AddWithValue("@UserID", patronOffer.UserId);
                    sqlCommand.Parameters.AddWithValue("@Source", Entity.StaticGlobalValues._source);
                    sqlCommand.Parameters.AddWithValue("@AssignmentSource", patronOffer.AssignmentSource);
                    sqlCommand.Parameters.AddWithValue("@sourcePropertyID", patronOffer.SourcePropertyId);
                    sqlCommand.Parameters.AddWithValue("@AuthorizerID", patronOffer.AuthorizerId);
                    sqlCommand.Parameters.AddWithValue("@NewValue", string.Empty);
                    sqlCommand.Parameters.AddWithValue("@OriginalValue", string.Empty);
                    sqlCommand.Parameters.AddWithValue("@IPAddress", patronOffer.IPAddress);
                    sqlCommand.Parameters.AddWithValue("@Comments", patronOffer.Comments);
                    sqlCommand.Parameters.AddWithValue("@OverrideTypeId", Convert.ToInt64(patronOffer.OverrideTypeId));
                    if (patronOffer.ReasonId.GetValueOrDefault(0) > 0)
                    {
                        sqlCommand.Parameters.AddWithValue("@ReasonID", patronOffer.ReasonId);
                    }
                    sqlCommand.Parameters.AddWithValue("@PasswordUsed", patronOffer.PasswordUsed);
                    sqlCommand.Parameters.AddWithValue("@SupervisorLogin", string.Empty);

                    if (objSqlCon.State != ConnectionState.Open)
                        objSqlCon.Open();
                    using (SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand))
                    {
                        sqlDataAdapter.Fill(ds);
                    }

                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex.ToString());
            }
        }
        /// <summary>
        /// Removes an offer form  multiple players
        /// </summary>
        /// <param name="offerMasterId"></param>
        /// <param name="playerIds"></param>
        /// <param name="updatedBy"></param>
        /// <param name="sourcePropertyID"></param>
        /// <param name="authorizerID"></param>
        /// <param name="assignmentSource"></param>
        /// <param name="ipAddress"></param>
        /// <param name="comment"></param>
        /// <param name="reasonId"></param>
        /// <param name="overrideTypeId"></param>
        /// <param name="eventScheduleBlockID"></param>
        /// <param name="groupMasterIDs"></param>
        /// <param name="sqlConnectionObj"></param>
        /// <param name="sqlTransaction"></param>
        /// <returns></returns>
        public DataSet USP_PlayerOfferBulk_upd(long offerMasterId, DataTable playerIds, string updatedBy, long? sourcePropertyID, string authorizerID, string assignmentSource,string ipAddress,string comment,long? reasonId,long overrideTypeId, long eventScheduleBlockID, DataTable groupMasterIDs, SqlConnection sqlConnectionObj = null, SqlTransaction sqlTransaction = null)
        {
            DataSet ds = new DataSet();
            string strConnectionString = WebConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ConnectionString;
            if (sqlConnectionObj == null)
            {
                using (var objSqlCon = new SqlConnection(strConnectionString))
                {
                    USP_PlayerOfferBulk_upd_Execute(offerMasterId, playerIds, updatedBy, sourcePropertyID, authorizerID, assignmentSource, ipAddress, comment, reasonId, overrideTypeId, eventScheduleBlockID, groupMasterIDs, ds, objSqlCon, sqlTransaction);
                }
            }
            else
            {
                USP_PlayerOfferBulk_upd_Execute(offerMasterId, playerIds, updatedBy, sourcePropertyID, authorizerID, assignmentSource, ipAddress, comment, reasonId, overrideTypeId, eventScheduleBlockID, groupMasterIDs, ds, sqlConnectionObj, sqlTransaction);
            }

            return ds;
        }

        private static void USP_PlayerOfferBulk_upd_Execute(long offerMasterId, DataTable playerIds, string updatedBy, long? sourcePropertyID, string authorizerID, string assignmentSource, string ipAddress, string comment, long? reasonId, long overrideTypeId, long eventScheduleBlockID, DataTable groupMasterIDs, DataSet ds, SqlConnection objSqlCon, SqlTransaction sqlTransaction)
        {
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    SqlCommand sqlCommand = new SqlCommand(OFR_USP_PlayerOfferBulk_upd, objSqlCon, sqlTransaction);
                    sqlCommand.CommandType = CommandType.StoredProcedure;
                    SqlParameter playerGroupsParam = new SqlParameter("@PlayerIDs", SqlDbType.Structured) { Value = playerIds };
                    sqlCommand.Parameters.Add(playerGroupsParam);
                    sqlCommand.Parameters.AddWithValue("@OfferMasterID", offerMasterId);
                    sqlCommand.Parameters.AddWithValue("@UpdatedBy", updatedBy);
                    sqlCommand.Parameters.AddWithValue("@source", StaticGlobalValues._source);
                    sqlCommand.Parameters.AddWithValue("@sourcePropertyId", sourcePropertyID);
                    sqlCommand.Parameters.AddWithValue("@userID", updatedBy);
                    sqlCommand.Parameters.AddWithValue("@authorizerID", authorizerID);
                    sqlCommand.Parameters.AddWithValue("@assignmentSource", assignmentSource);
                    sqlCommand.Parameters.AddWithValue("@NewValue", string.Empty);
                    sqlCommand.Parameters.AddWithValue("@OriginalValue", string.Empty);
                    sqlCommand.Parameters.AddWithValue("@IPAddress", ipAddress);
                    sqlCommand.Parameters.AddWithValue("@Comments", comment);
                    sqlCommand.Parameters.AddWithValue("@OverrideTypeId", Convert.ToInt64(overrideTypeId));
                    if (reasonId.GetValueOrDefault(0) > 0)
                    {
                        sqlCommand.Parameters.AddWithValue("@ReasonID", reasonId);
                    }

                    sqlCommand.Parameters.AddWithValue("@PasswordUsed", true);
                    sqlCommand.Parameters.AddWithValue("@SupervisorLogin", string.Empty);
                    SqlParameter groupMasterIdsParam = new SqlParameter("@GroupMasterIDs", SqlDbType.Structured) { Value = groupMasterIDs };
                    sqlCommand.Parameters.Add(groupMasterIdsParam);
                    sqlCommand.Parameters.AddWithValue("@EventScheduleBlockID", eventScheduleBlockID);
                    if (objSqlCon.State != ConnectionState.Open)
                        objSqlCon.Open();
                    using (SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand))
                    {
                        sqlDataAdapter.Fill(ds);
                    }

                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }
        }
    }
}
using ATI.Loyalty.Common.Data;
using ATI.Loyalty.Common.Shared;
using BUSINESS.Interfaces;
using Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace ATI.Loyalty.WebApp.Business
{
    public class DashBoardOfferManager
    {
        #region Constants
        /// <summary>
        /// The trans station
        /// </summary>
        private const string TRANS_STATION = "Oasis Loyalty";
        private const string OFFER_BUCKET_EXPRESSION = "BucketTypeID = {0} and BucketTypeDesc = 'Promo Offer'";
        private const string BUCKET_ID_COLUMN_NAME = "BucketID";
        #endregion

        #region private variables
        /// <summary>
        /// The dashboard offer dal
        /// </summary>
        private readonly IDashboardOfferDAL _dashboardOfferDAL = null;
        /// <summary>
        /// The configuration bucket dal
        /// </summary>
        private readonly IConfigBucketDetailDAL _configBucketDAL = null;
        /// <summary>
        /// The balance dal
        /// </summary>
        private readonly IBalanceDAL _balanceDAL = null;
        #endregion

        #region constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="DashBoardOfferManager" /> class.
        /// </summary>
        public DashBoardOfferManager()
        {
            _dashboardOfferDAL = new DashBoardOfferDAL();
            _configBucketDAL = new ConfigBucketDetailDAL();
            _balanceDAL = new BalanceDAL(GlobalConstants.LOYALTYCONNSTRING);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DashBoardOfferManager" /> class.
        /// </summary>
        /// <param name="dashboardOfferDal">The dbop.</param>
        /// <param name="configBucketDal">The configuration bucket dal.</param>
        /// <param name="balanceDal">The balance dal.</param>
        public DashBoardOfferManager(IDashboardOfferDAL dashboardOfferDal, IConfigBucketDetailDAL configBucketDal, IBalanceDAL balanceDal)
        {
            _dashboardOfferDAL = dashboardOfferDal;
            _configBucketDAL = configBucketDal;
            _balanceDAL = balanceDal;
        }
        #endregion

        #region GetOfferByPlayerID
        /// <summary>
        /// Gets the offer.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <param name="Status">The status.</param>
        /// <param name="PropertyIDs">The property i ds.</param>
        /// <param name="DefaultPropertyID">The default property identifier.</param>
        /// <param name="DAPOVERRIDE">if set to <c>true</c> [dapoverride].</param>
        /// <returns></returns>
        public DataSet GetOffer(long PlayerID, string Status, string PropertyIDs, long DefaultPropertyID, int skip, int top, string offerName, DateTime? ValidDateFrom, DateTime? ValidToDate)
        {
            return _dashboardOfferDAL.GetOffer(PlayerID, Status, PropertyIDs, DefaultPropertyID, skip, top, offerName, ValidDateFrom, ValidToDate);
        }

        /// <summary>
        /// Gets the dap property list.
        /// </summary>
        /// <param name="OfferMasterID">The offer master identifier.</param>
        /// <param name="playerId">The player identifier.</param>
        /// <returns></returns>
        public DataSet GetDapPropertyList(long OfferMasterID, long playerId)
        {
            return _dashboardOfferDAL.GetDapPropertyList(OfferMasterID, playerId);
        }

        /// <summary>
        /// Gets the offer reason.
        /// </summary>
        /// <returns></returns>
        public DataSet GetOfferReason()
        {
            return _dashboardOfferDAL.GetOfferReason();
        }


        /// <summary>
        /// Gets the active offer master.
        /// </summary>
        /// <param name="isPrivate"></param>
        /// <returns></returns>
        public DataSet GetActiveOfferMaster(bool? isPrivate = null)
        {
            return _dashboardOfferDAL.GetActiveOfferMaster(isPrivate);
        }

        /// <summary>
        /// Gets the not assigned offer.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="propertyIDs">The property i ds.</param>
        /// <param name="defaultPropertyID">The default property identifier.</param>
        /// <returns></returns>
        public List<MasterOffer> GetNotAssignedOffer(long playerID, string propertyIDs, long defaultPropertyID, bool? isPrivate, int skip = 0, int top = 54, string offerName = null, DateTime? validFrom = null, DateTime? validTo = null, 
                                                     string campaignCode = null, string selectedOfferIds = null, bool isAdvanceSearch = false)
        {
            List<MasterOffer> offers = _dashboardOfferDAL.GetNotAssignedOffer(playerID, propertyIDs, defaultPropertyID, isPrivate, skip, top, offerName: offerName, validFrom: validFrom, validTo: validTo,
                campaignCode: campaignCode, selectedOfferIds: selectedOfferIds, isAdvanceSearch: isAdvanceSearch);
            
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
        public DataSet GetOfferDetail(long PlayerOfferID, long OfferMasterID, string propertyIDs, SqlConnection sqlConnectionObj = null, SqlTransaction sqlTransaction = null)
        {
            return _dashboardOfferDAL.GetOfferDetail(PlayerOfferID, OfferMasterID, propertyIDs, sqlConnectionObj : sqlConnectionObj, sqlTransaction:sqlTransaction);
        }
        /// <summary>
        /// Gets the offer exculsion.
        /// </summary>
        /// <param name="OfferMasterPropertyId">The offer master property identifier.</param>
        /// <returns></returns>
        public DataSet GetOfferExculsion(long OfferMasterPropertyId)
        {
            return _dashboardOfferDAL.GetOfferExculsion(OfferMasterPropertyId);
        }

        /// <summary>
        /// Assigns the offer to player.
        /// </summary>
        /// <param name="patronOffer">The patron offer.</param>
        /// <returns></returns>
        public long AssignOfferToPlayer(PatronOffer patronOffer)
        {
            long playerOfferId = 0;
            playerOfferId = _dashboardOfferDAL.usp_UC_PL_Offer_Insert(patronOffer.OfferMasterId, patronOffer.PlayerId, patronOffer.PlayerMode, patronOffer.OutletId, patronOffer.GamingDate, patronOffer.TransactionDate, patronOffer.Quantity, patronOffer.Amount, patronOffer.Memo, patronOffer.ExpirationDate, patronOffer.Status, patronOffer.UserId, patronOffer.RedeemedDate, patronOffer.VoidedDate, patronOffer.UserId, null, patronOffer.SourcePropertyId, patronOffer.AuthorizerId);
            return playerOfferId;
        }

        /// <summary>
        /// Usps the uc pl offer remove offer from player.
        /// </summary>
        /// <param name="PlayerOfferID">The player offer identifier.</param>
        /// <param name="updatedBy">The updated by.</param>
        /// <param name="sourcePropertyID">The source property identifier.</param>
        /// <param name="authorizerID">The authorizer identifier.</param>
        /// <returns></returns>
        public int usp_UC_PL_Offer_RemoveOfferFromPlayer(long PlayerOfferID, string updatedBy, long? sourcePropertyID, string authorizerID)
        {
            return _dashboardOfferDAL.usp_UC_PL_Offer_RemoveOfferFromPlayer(PlayerOfferID, updatedBy, sourcePropertyID, authorizerID);
        }

        /// <summary>
        /// Usps the uc pl offer reserve offer.
        /// </summary>
        /// <param name="PlayerOfferID">The player offer identifier.</param>
        /// <param name="isReserver">if set to <c>true</c> [is reserver].</param>
        /// <param name="updatedBy">The updated by.</param>
        /// <param name="sourcePropertyID">The source property identifier.</param>
        /// <param name="authorizerID">The authorizer identifier.</param>
        /// <returns></returns>
        public int USP_UC_PL_Offer_ReserveOffer(long PlayerOfferID, bool isReserver, string updatedBy, long? sourcePropertyID, string authorizerID)
        {
            return _dashboardOfferDAL.usp_UC_PL_Offer_ReserveOffer(PlayerOfferID, isReserver, updatedBy, sourcePropertyID, authorizerID);
        }

        /// <summary>
        /// Usps the uc pl offer void by offer master identifier.
        /// </summary>
        /// <param name="OfferID">The offer identifier.</param>
        /// <returns></returns>
        public int usp_UC_PL_Offer_VoidByOfferMasterId(long OfferID)
        {
            return _dashboardOfferDAL.usp_UC_PL_Offer_VoidByOfferMasterId(OfferID);
        }

        /// <summary>
        /// Usps the uc pl offer redeem redeem.
        /// </summary>
        /// <param name="PlayerOfferID">The player offer identifier.</param>
        /// <param name="RedemptionAmount">The redemption amount.</param>
        /// <param name="outletId">The outlet identifier.</param>
        /// <param name="RedeemedBy">The redeemed by.</param>
        /// <param name="RedeemPropertyID">The redeem property identifier.</param>
        /// <param name="sourcePropertyID">The source property identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="authorizerID">The authorizer identifier.</param>
        /// <param name="isDapOverride">if set to <c>true</c> [is dap override].</param>
        /// <returns></returns>
        public long usp_UC_PL_OfferRedeem_Redeem(long PlayerOfferID, decimal RedemptionAmount, long? outletId, string RedeemedBy, long RedeemPropertyID, long? sourcePropertyID, string userId, string authorizerID, bool isDapOverride)
        {
            return _dashboardOfferDAL.usp_UC_PL_OfferRedeem_Redeem(PlayerOfferID, RedemptionAmount, outletId, RedeemedBy, RedeemPropertyID, sourcePropertyID, userId, authorizerID, isDapOverride);
        }

        /// <summary>
        /// Usps the uc x offer master void by offer master identifier.
        /// </summary>
        /// <param name="OfferID">The offer identifier.</param>
        /// <param name="sourcePropertyID">The source property identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="authorizerID">The authorizer identifier.</param>
        /// <returns></returns>
        public int USP_UC_X_OfferMaster_VoidByOfferMasterId(long OfferID, long? sourcePropertyID, string userId, string authorizerID)
        {
            return _dashboardOfferDAL.USP_UC_X_OfferMaster_VoidByOfferMasterId(OfferID, sourcePropertyID, userId, authorizerID);
        }

        /// <summary>
        /// Usps the uc x property current datetime.
        /// </summary>
        /// <param name="propertyID">The property identifier.</param>
        /// <returns></returns>
        public DateTime usp_UC_X_Property_CurrentDatetime(long propertyID)
        {
            return _dashboardOfferDAL.usp_UC_X_Property_CurrentDatetime(propertyID);
        }

        /// <summary>
        /// Assigneds the offer by barcode.
        /// </summary>
        /// <param name="Barcode">The barcode.</param>
        /// <param name="PlayerID">The player identifier.</param>
        /// <param name="UserID">The user identifier.</param>
        /// <param name="_lnPropId">The ln property identifier.</param>
        /// <param name="propertyIDs">The property i ds.</param>
        /// <returns></returns>
        public DataSet AssignedOfferByBarcode(string Barcode, long PlayerID, string UserID, long _lnPropId, string propertyIDs, bool hasAssignPrivateOfferPermission)
        {
            return _dashboardOfferDAL.AssignedOfferByBarcode(Barcode, PlayerID, UserID, _lnPropId, propertyIDs, hasAssignPrivateOfferPermission);
        }

        /// <summary>
        /// Empties the table.
        /// </summary>
        /// <returns></returns>
        public DataTable EmptyTable()
        {
            // Here we create a DataTable with four columns.
            DataTable table = new DataTable();
            table.Columns.Add("id", typeof(int));
            table.Columns.Add("Name", typeof(string));
            table.Columns.Add("Col1", typeof(string));
            table.Columns.Add("Col2", typeof(string));
            table.Columns.Add("Col3", typeof(string));
            table.Columns.Add("Col4", typeof(string));
            table.Columns.Add("Col5", typeof(string));
            table.Columns.Add("Col6", typeof(string));
            table.Columns.Add("Col7", typeof(string));
            table.Columns.Add("Col8", typeof(string));
            table.Columns.Add("Col9", typeof(string));
            table.Columns.Add("Col10", typeof(string));
            table.Columns.Add("Col11", typeof(string));
            table.Columns.Add("Col12", typeof(string));
            table.Columns.Add("Col13", typeof(string));
            table.Columns.Add("Col14", typeof(string));
            table.Columns.Add("Col15", typeof(string));
            table.Columns.Add("Col16", typeof(string));
            table.Columns.Add("Col17", typeof(string));
            table.Columns.Add("Col18", typeof(string));
            table.Columns.Add("Col19", typeof(string));
            table.Columns.Add("Col20", typeof(string));
            table.Columns.Add("Col21", typeof(string));
            table.Columns.Add("Col22", typeof(string));
            table.Columns.Add("Col23", typeof(string));


            // Here we add five DataRows.
            table.Rows.Add(1, "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "");
            return table;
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
            return _dashboardOfferDAL.USP_UC_PL_Offer_Update(offerID, playerOfferId, playerId, userId, status, transactionDate);
        }

        /// <summary>
        /// assign an offer to multiple players
        /// </summary>
        /// <param name="patronOffer"></param>
        /// <param name="sqlConnectionObj"></param>
        /// <param name="sqlTransaction"></param>
        /// <returns></returns>
        public DataSet AssignSameOffertoMultiplePatron(PatronOffer patronOffer, SqlConnection sqlConnectionObj = null, SqlTransaction sqlTransaction = null)

        {
            return _dashboardOfferDAL.USP_PlayerOfferBulkUpload_Ins(patronOffer, sqlConnectionObj : sqlConnectionObj, sqlTransaction:sqlTransaction);
        }
        /// <summary>
        /// remove an offer from multiple players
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
        public DataSet RemoveOfferFromMultiPlePlayers(long offerMasterId, DataTable playerIds, string updatedBy, long? sourcePropertyID, string authorizerID, string assignmentSource, string ipAddress, string comment, long? reasonId, long overrideTypeId, long eventScheduleBlockID, DataTable groupMasterIDs, SqlConnection sqlConnectionObj = null, SqlTransaction sqlTransaction = null)
        {
            return _dashboardOfferDAL.USP_PlayerOfferBulk_upd(offerMasterId, playerIds, updatedBy, sourcePropertyID, authorizerID, assignmentSource,ipAddress,comment,reasonId,overrideTypeId, eventScheduleBlockID, groupMasterIDs, sqlConnectionObj : sqlConnectionObj, sqlTransaction: sqlTransaction);
        }
        #endregion
    }
}

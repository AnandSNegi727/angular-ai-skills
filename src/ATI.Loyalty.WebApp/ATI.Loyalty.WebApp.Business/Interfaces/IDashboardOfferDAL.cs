using Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace BUSINESS.Interfaces
{
    /// <summary>
    /// 
    /// </summary>
    public interface IDashboardOfferDAL
    {
        /// <summary>
        /// Gets the dap property list.
        /// </summary>
        /// <param name="OfferMasterID">The offer master identifier.</param>
        /// <param name="playerId">The player identifier.</param>
        /// <returns></returns>
        DataSet GetDapPropertyList(long OfferMasterID, long playerId);
        /// <summary>
        /// Gets the offer reason.
        /// </summary>
        /// <returns></returns>
        DataSet GetOfferReason();
        /// <summary>
        /// Gets the offer.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <param name="Status">The status.</param>
        /// <param name="PropertyIDs">The property i ds.</param>
        /// <param name="DefaultPropertyID">The default property identifier.</param>
        /// <returns></returns>
        DataSet GetOffer(long PlayerID, string Status, string PropertyIDs, long DefaultPropertyID, int skip, int top, string offerName, DateTime? ValidDateFrom, DateTime? ValidDateTo);

        /// <summary>
        /// Gets the active offer master.
        /// </summary>
        /// <returns></returns>
        DataSet GetActiveOfferMaster(bool? isPrivate = null);

        /// <summary>
        ///   /// <summary>
        /// Gets the not assigned offer.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <param name="PropertyIDs">The property i ds.</param>
        /// <param name="DefaultPropertyID">The default property identifier.</param>
        /// <param name="isPrivate"></param>
        /// <param name="top"></param>
        /// <param name="skip"></param>
        /// <param name="offerName"></param>
        /// <param name="validFrom"></param>
        /// <param name="validTo"></param>
        /// <param name="campaignCode"></param>
        /// <param name="selectedOfferIds"></param>
        /// <param name="isAdvanceSearch"></param>
        /// <returns></returns>
        List<MasterOffer> GetNotAssignedOffer(long playerID, string propertyIDs, long defaultPropertyID, bool? isPrivate, int top, int skip, string offerName = null, DateTime? validFrom = null, DateTime? validTo = null, string campaignCode = null, string selectedOfferIds = null,  bool isAdvanceSearch = false);

        /// <summary>
        /// Gets the offer detail.
        /// </summary>
        /// <param name="PlayerOfferID"></param>
        /// <param name="OfferMasterID"></param>
        /// <param name="propertyIDs"></param>
        /// <param name="sqlConnectionObj"></param>
        /// <param name="sqlTransaction"></param>
        /// <returns></returns>
        DataSet GetOfferDetail(long PlayerOfferID = 0, long OfferMasterID = 0, string propertyIDs = "", SqlConnection sqlConnectionObj = null, SqlTransaction sqlTransaction = null);
        /// <summary>
        /// Gets the offer exculsion.
        /// </summary>
        /// <param name="OfferMasterPropertyId">The offer master property identifier.</param>
        /// <returns></returns>
        DataSet GetOfferExculsion(long OfferMasterPropertyId);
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
        /// <returns></returns>
        long usp_UC_PL_Offer_Insert(long OfferMasterId, long PlayerID, int PlayerMod, long? OutletID = null, DateTime? GamingDate=null , DateTime? TransactionDate = null, long? Quantity = null, decimal? GrossAmount = null, string Memo = null, DateTime? Expiration = null, long? Status = null, string UserID = null, DateTime? RedeemdDate = null, DateTime? VoidedDate = null, string UpdatedBy = null, string ValidationNumber = null, long? sourcePropertyID = null, string authorizerID = null);
        /// <summary>
        /// Usps the uc pl offer remove offer from player.
        /// </summary>
        /// <param name="PlayerOfferID">The player offer identifier.</param>
        /// <param name="updatedBy">The updated by.</param>
        /// <returns></returns>
        int usp_UC_PL_Offer_RemoveOfferFromPlayer(long PlayerOfferID, string updatedBy, long? sourcePropertyID, string authorizerID);
        /// <summary>
        /// Usps the uc pl offer reserve offer.
        /// </summary>
        /// <param name="PlayerOfferID">The player offer identifier.</param>
        /// <param name="isReserve">if set to <c>true</c> [is reserve].</param>
        /// <param name="updatedBy">The updated by.</param>
        /// <returns></returns>
        int usp_UC_PL_Offer_ReserveOffer(long PlayerOfferID, bool isReserve, string updatedBy, long? sourcePropertyID, string authorizerID);
        /// <summary>
        /// Usps the uc pl offer void by offer master identifier.
        /// </summary>
        /// <param name="OfferId">The offer identifier.</param>
        /// <returns></returns>
        int usp_UC_PL_Offer_VoidByOfferMasterId(long OfferId);
        /// <summary>
        /// Usps the uc pl offer redeem redeem.
        /// </summary>
        /// <param name="PlayerOfferID">The player offer identifier.</param>
        /// <param name="RedemptionAmount">The redemption amount.</param>
        /// <param name="OutletId">The outlet identifier.</param>
        /// <param name="RedeemedBy">The redeemed by.</param>
        /// <param name="RedeemPropertyID">The redeem property identifier.</param>
        /// <returns></returns>
        long usp_UC_PL_OfferRedeem_Redeem(long PlayerOfferID, decimal RedemptionAmount, long? OutletId, string RedeemedBy, long RedeemPropertyID, long? sourcePropertyID, string userId, string authorizerID, bool isDapOverride);
        /// <summary>
        /// Usps the uc x offer master void by offer master identifier.
        /// </summary>
        /// <param name="OfferId">The offer identifier.</param>
        /// <returns></returns>
        int USP_UC_X_OfferMaster_VoidByOfferMasterId(long OfferId, long? sourcePropertyID, string userId, string authorizerID);
        /// <summary>
        /// Usps the uc x property current datetime.
        /// </summary>
        /// <param name="propertyID">The property identifier.</param>
        /// <returns></returns>
        DateTime usp_UC_X_Property_CurrentDatetime(long propertyID);

        /// <summary>
        /// Assigneds the offer by barcode.
        /// </summary>
        /// <param name="barCode">The bar code.</param>
        /// <param name="PlayerID">The player identifier.</param>
        /// <param name="UserID">The user identifier.</param>
        /// <param name="_lnPropId">The ln property identifier.</param>
        /// <param name="propertyIDs">The property i ds.</param>
        /// <returns></returns>
        DataSet AssignedOfferByBarcode(string barCode, long PlayerID, string UserID, long _lnPropId, string propertyIDs,bool hasAssignPrivateOfferPermission);
       
        /// <summary>
        /// update the status of the offer assigned to player
        /// </summary>
        /// <param name="offerID"></param>
        /// <param name="playerOfferId"></param>
        /// <param name="userId"></param>
        /// <param name="status"></param>
        /// <param name="transactionDate"></param>
        /// <returns></returns>
         int USP_UC_PL_Offer_Update(long offerID, long playerOfferId, long playerId, string userId, int status, DateTime transactionDate);

        /// <summary>
        /// this method assign an offer to multiple players based on playerIds
        /// </summary>
        /// <param name="patronOffer"></param>
        /// <param name="sqlConnectionObj"></param>
        /// <param name="sqlTransaction"></param>
        /// <returns></returns>
        DataSet USP_PlayerOfferBulkUpload_Ins(PatronOffer patronOffer, SqlConnection sqlConnectionObj = null, SqlTransaction sqlTransaction = null);

        /// <summary>
        /// remove an offer assigned to multiple players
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
        DataSet USP_PlayerOfferBulk_upd(long offerMasterId, DataTable playerIds, string updatedBy, long? sourcePropertyID, string authorizerID, string assignmentSource, string ipAddress, string comment, long? reasonId, long overrideTypeId, long eventScheduleBlockID, DataTable groupMasterIDs, SqlConnection sqlConnectionObj = null, SqlTransaction sqlTransaction = null);

    }
}

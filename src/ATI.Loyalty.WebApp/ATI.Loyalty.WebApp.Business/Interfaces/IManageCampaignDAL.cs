using ATI.Loyalty.WebApp.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace BUSINESS.Interfaces
{
    /// <summary>
    /// 
    /// </summary>
    public interface IManageCampaignDAL
    {
        /// <summary>
        /// Gets all user associated properties.
        /// </summary>
        /// <param name="userName">Name of the user.</param>
        /// <returns></returns>
        DataSet GetAllUserAssociatedProperties(string userName);
        /// <summary>
        /// Gets the campaign codes.
        /// </summary>
        /// <param name="CampaignCode">The campaign code.</param>
        /// <param name="CampaignName">Name of the campaign.</param>
        /// <param name="StartDate">The start date.</param>
        /// <param name="EndDate">The end date.</param>
        /// <param name="PropertyList">The property list.</param>
        /// <returns></returns>
        DataSet GetCampaignCodes(string CampaignCode, string CampaignName, DateTime? StartDate, DateTime? EndDate, List<long> PropertyList);
        /// <summary>
        /// Gets the segment by campaign.
        /// </summary>
        /// <param name="CampaignID">The campaign identifier.</param>
        /// <returns></returns>
        DataSet GetSegmentByCampaign(List<long> CampaignID);
        /// <summary>
        /// Gets the master offers by segment.
        /// </summary>
        /// <param name="CampaignId">The campaign identifier.</param>
        /// <param name="SegmentIDs">The segment i ds.</param>
        /// <returns></returns>
        DataSet GetMasterOffersBySegment(List<long> CampaignId, List<long> SegmentIDs);
        /// <summary>
        /// Gets the campaigns data.
        /// </summary>
        /// <param name="CampaignId">The campaign identifier.</param>
        /// <param name="SegmentId">The segment identifier.</param>
        /// <param name="MasterOfferIDs">The master offer i ds.</param>
        /// <returns></returns>
        DataSet GetCampaignsData(List<long> CampaignId, List<long> SegmentId, List<long> MasterOfferIDs);
        /// <summary>
        /// Gets the plyers by segment.
        /// </summary>
        /// <param name="SegmentID">The segment identifier.</param>
        /// <returns></returns>
        DataSet GetPlyersBySegment(long SegmentID);
        /// <summary>
        /// Gets the plyer offers by master offer identifier.
        /// </summary>
        /// <param name="MasterId">The master identifier.</param>
        /// <returns></returns>
        List<PlyersOfferByMasterOfferId> GetPlyerOffersByMasterOfferId(long MasterId);
        /// <summary>
        /// Offers the master get expired by a week.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <returns></returns>
        DataSet OfferMasterGetExpiredByAWeek(long propertyId);
        /// <summary>
        /// Gets the redemptions details.
        /// </summary>
        /// <param name="CampaignID">The campaign identifier.</param>
        /// <param name="SegmentID">The segment identifier.</param>
        /// <param name="OfferMasterID">The offer master identifier.</param>
        /// <returns></returns>
        DataSet GetRedemptionsDetails(long? CampaignID, long? SegmentID, long? OfferMasterID);
        /// <summary>
        /// Gets the redemptions details.
        /// </summary>
        /// <param name="offerType">Type of the offer.</param>
        /// <returns></returns>
        long GetRedemptionsDetails(string offerType);
        /// <summary>
        /// Updates the player offer status.
        /// </summary>
        /// <param name="barCode">The bar code.</param>
        /// <param name="transactionDate">The transaction date.</param>
        /// <param name="offerStatus">The offer status.</param>
        /// <param name="updatedBy">The updated by.</param>
        /// <param name="redeemPropertyId">The redeem property identifier.</param>
        /// <returns></returns>
        DataSet UpdatePlayerOfferStatus(string barCode, DateTime transactionDate, long offerStatus, string updatedBy, long? redeemPropertyId, bool dapOverride);
        /// <summary>
        /// Undoes the player offer status.
        /// </summary>
        /// <param name="OldAmount">The old amount.</param>
        /// <param name="OldRedeemedDate">The old redeemed date.</param>
        /// <param name="OldUserId">The old user identifier.</param>
        /// <param name="UpdatedBy">The updated by.</param>
        /// <param name="UpdatedDate">The updated date.</param>
        /// <param name="OldStatus">The old status.</param>
        /// <param name="RedeemOfferId">The redeem offer identifier.</param>
        /// <param name="OldVoidedDate">The old voided date.</param>
        /// <param name="PlayerOfferId">The player offer identifier.</param>
        /// <param name="NewStatus">The new status.</param>
        /// <returns></returns>
        long UndoPlayerOfferStatus(Decimal OldAmount, string OldRedeemedDate, string OldUserId, string UpdatedBy, string UpdatedDate, long OldStatus, string RedeemOfferId, string OldVoidedDate, long PlayerOfferId, long NewStatus);
        /// <summary>
        /// Inserts the campaign.
        /// </summary>
        /// <param name="CampaignCode">The campaign code.</param>
        /// <param name="CampaignName">Name of the campaign.</param>
        /// <param name="visibleAfterDate">The visible after date.</param>
        /// <param name="CreatedBy">The created by.</param>
        /// <returns></returns>
        long InsertCampaign(string CampaignCode, string CampaignName, DateTime? visibleAfterDate, string CreatedBy);
        /// <summary>
        /// Inserts the master offer.
        /// </summary>
        /// <param name="CampaignID">The campaign identifier.</param>
        /// <param name="SegmentId">The segment identifier.</param>
        /// <param name="OfferCode">The offer code.</param>
        /// <param name="OfferName">Name of the offer.</param>
        /// <param name="Description">The description.</param>
        /// <param name="OfferType">Type of the offer.</param>
        /// <param name="Amount">The amount.</param>
        /// <param name="AvailableStartDate">The available start date.</param>
        /// <param name="AvailableEndDate">The available end date.</param>
        /// <param name="Printable">if set to <c>true</c> [printable].</param>
        /// <param name="CreatedBy">The created by.</param>
        /// <returns></returns>
        long InsertMasterOffer(long CampaignID, long SegmentId, string OfferCode, string OfferName, string Description, string OfferType, decimal Amount, DateTime? AvailableStartDate, DateTime? AvailableEndDate, bool Printable, string CreatedBy);
        /// <summary>
        /// Updates the master offer.
        /// </summary>
        /// <param name="MasterOfferId">The master offer identifier.</param>
        /// <param name="OfferType">Type of the offer.</param>
        /// <param name="Name">The name.</param>
        /// <param name="Description">The description.</param>
        /// <param name="AutoRedeem">The automatic redeem.</param>
        /// <param name="Amount">The amount.</param>
        /// <param name="AllowPartialRedemption">The allow partial redemption.</param>
        /// <param name="Active">if set to <c>true</c> [active].</param>
        /// <param name="printable">if set to <c>true</c> [printable].</param>
        /// <param name="UpdatedBy">The updated by.</param>
        /// <param name="AvailableStartDate">The available start date.</param>
        /// <param name="AvailableEndDate">The available end date.</param>
        /// <returns></returns>
        bool UpdateMasterOffer(long MasterOfferId, string OfferType, string Name, string Description, bool? AutoRedeem, decimal Amount, bool? AllowPartialRedemption, bool Active, bool printable, string UpdatedBy, DateTime? AvailableStartDate, DateTime? AvailableEndDate);
        /// <summary>
        /// Inserts the segment.
        /// </summary>
        /// <param name="CampaignID">The campaign identifier.</param>
        /// <param name="SegmentName">Name of the segment.</param>
        /// <param name="CreatedBy">The created by.</param>
        /// <returns></returns>
        long InsertSegment(long CampaignID, string SegmentName, string CreatedBy);
        /// <summary>
        /// Updates the campaign.
        /// </summary>
        /// <param name="CampaignID">The campaign identifier.</param>
        /// <param name="CampaignCode">The campaign code.</param>
        /// <param name="CampaignName">Name of the campaign.</param>
        /// <param name="visibleAfterDate">The visible after date.</param>
        /// <param name="CreatedBy">The created by.</param>
        /// <returns></returns>
        bool UpdateCampaign(long CampaignID, string CampaignCode, string CampaignName, DateTime? visibleAfterDate, string CreatedBy);
        /// <summary>
        /// Updates the segment.
        /// </summary>
        /// <param name="SegmentIdID">The segment identifier identifier.</param>
        /// <param name="SegmentName">Name of the segment.</param>
        /// <param name="CreatedBy">The created by.</param>
        /// <param name="active">The active.</param>
        /// <returns></returns>
        bool UpdateSegment(long SegmentIdID, string SegmentName, string CreatedBy, bool? active = null);
        /// <summary>
        /// Clears the players from segment.
        /// </summary>
        /// <param name="SegmentIdID">The segment identifier identifier.</param>
        /// <param name="UpdatedBy">The updated by.</param>
        /// <returns></returns>
        bool ClearPlayersFromSegment(long SegmentIdID, string UpdatedBy);
        /// <summary>
        /// Inserts the offer master black out date.
        /// </summary>
        /// <param name="offerMasterId">The offer master identifier.</param>
        /// <param name="startDate">The start date.</param>
        /// <param name="endDate">The end date.</param>
        /// <param name="CreatedBy">The created by.</param>
        /// <returns></returns>
        bool InsertOfferMasterBlackOutDate(long offerMasterId, DateTime startDate, DateTime endDate, string CreatedBy);
        /// <summary>
        /// Updates the offer master black out date.
        /// </summary>
        /// <param name="blackoutDateId">The blackout date identifier.</param>
        /// <param name="startDate">The start date.</param>
        /// <param name="endDate">The end date.</param>
        /// <param name="updatedBy">The updated by.</param>
        /// <returns></returns>
        bool UpdateOfferMasterBlackOutDate(long blackoutDateId, DateTime startDate, DateTime endDate, string updatedBy);
        /// <summary>
        /// Inserts the update offer master property.
        /// </summary>
        /// <param name="offerMasterId">The offer master identifier.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="status">if set to <c>true</c> [status].</param>
        /// <param name="user">The user.</param>
        /// <returns></returns>
        bool InsertUpdateOfferMasterProperty(long offerMasterId, long propertyId, bool status, string user);
        /// <summary>
        /// Deletes the campaign.
        /// </summary>
        /// <param name="CampaignID">The campaign identifier.</param>
        /// <param name="UpdatedBy">The updated by.</param>
        /// <returns></returns>
        bool DeleteCampaign(long CampaignID, string UpdatedBy);
        /// <summary>
        /// Deletes the segment.
        /// </summary>
        /// <param name="SegmentID">The segment identifier.</param>
        /// <param name="UpdatedBy">The updated by.</param>
        /// <returns></returns>
        bool DeleteSegment(long SegmentID, string UpdatedBy);
        /// <summary>
        /// Deletes the master offer.
        /// </summary>
        /// <param name="OfferMasterID">The offer master identifier.</param>
        /// <param name="UpdatedBy">The updated by.</param>
        /// <returns></returns>
        bool DeleteMasterOffer(long OfferMasterID, string UpdatedBy);
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Entity;
using System.Data;
using ATI.Loyalty.WebApp.Entity;

namespace BUSINESS.Interfaces
{
    /// <summary>
    /// ICampaignManagementDAL
    /// </summary>
    public interface ICampaignManagementDAL
    {
        /// <summary>
        /// Gets all user associated properties.
        /// </summary>
        /// <param name="userName">Name of the user.</param>
        /// <param name="propertyIDs">The property i ds.</param>
        /// <returns></returns>
        DataSet GetAllUserAssociatedProperties(string userName, string propertyIDs);

        /// <summary>
        /// Gets the property and property group.
        /// </summary>
        /// <param name="OfferMasterID">The offer master identifier.</param>
        /// <param name="DisclaimerId">The disclaimer identifier.</param>
        /// <param name="propertyIDs">The property i ds.</param>
        /// <returns></returns>
        List<OfferProperty> GetPropAndPropGroup(long? OfferMasterID, long? DisclaimerId, string propertyIDs = "");

        /// <summary>
        /// Gets the campaigns data.
        /// </summary>
        /// <param name="objCampaign">The object campaign.</param>
        /// <returns></returns>
        List<Campaign> GetCampaignsData(Campaign objCampaign);

        /// <summary>
        /// Gets the offer master maximum end date minimum start date by campaign identifier.
        /// </summary>
        /// <param name="CampaignID">The campaign identifier.</param>
        /// <returns></returns>
        DataSet GetOfferMasterMaxEndDateMinStartDateByCampaignID(long CampaignID);

        /// <summary>
        /// Gets all campaign list.
        /// </summary>
        /// <returns></returns>
        List<Campaign> GetAllCampaignList();

        /// <summary>
        /// Gets the campaign details.
        /// </summary>
        /// <param name="CampaignID">The campaign identifier.</param>
        /// <returns></returns>
        DataSet GetCampaignDetails(long CampaignID);

        /// <summary>
        /// Gets the campaign offers.
        /// </summary>
        /// <param name="CampaignID">The campaign identifier.</param>
        /// <returns></returns>
        DataSet GetCampaignOffers(long CampaignID);

        /// <summary>
        /// Gets the campaign offers by campaign and player identifier.
        /// </summary>
        /// <param name="CampaignID">The campaign identifier.</param>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns></returns>
        DataSet GetCampaignOffersByCampaignAndPlayerID(long CampaignID, long PlayerID);

        /// <summary>
        /// Inserts the campaign.
        /// </summary>
        /// <param name="objCamapign">The object camapign.</param>
        /// <returns></returns>
        long InsertCampaign(Campaign objCamapign);

        /// <summary>
        /// Updates the campaign.
        /// </summary>
        /// <param name="objCamapign">The object camapign.</param>
        /// <returns></returns>
        long UpdateCampaign(Campaign objCamapign);

        /// <summary>
        /// Voids the by offer campaign identifier.
        /// </summary>
        /// <param name="CampaignID">The campaign identifier.</param>
        /// <param name="PlayerID">The player identifier.</param>
        /// <param name="loginName">Name of the login.</param>
        /// <param name="sourcePropertyID">The source property identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="authorizerID">The authorizer identifier.</param>
        /// <returns></returns>
        long VoidByOfferCampaignId(long CampaignID, long PlayerID, string loginName, long? sourcePropertyID, string userId, string authorizerID);

        /// <summary>
        /// Voids the by offer all player campaign identifier.
        /// </summary>
        /// <param name="CampaignID">The campaign identifier.</param>
        /// <param name="loginName">Name of the login.</param>
        /// <param name="sourcePropertyID">The source property identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="authorizerID">The authorizer identifier.</param>
        /// <returns></returns>
        long VoidByOfferAllPlayerCampaignId(long CampaignID, string loginName, long? sourcePropertyID, string userId, string authorizerID);

        /// <summary>
        /// Inserts the update bco package.
        /// </summary>
        /// <param name="bcoPackages">The bco packages.</param>
        /// <param name="loginName">Name of the login.</param>
        /// <returns></returns>
        bool InsertUpdateBCOPackage(List<CampaignBCOPackage> bcoPackages, string loginName);

        /// <summary>
        /// Gets the segment by campaign.
        /// </summary>
        /// <param name="objSegment">The object segment.</param>
        /// <returns></returns>
        List<Segment> GetSegmentByCampaign(Segment objSegment);

        /// <summary>
        /// Gets the segments by campaign identifier all.
        /// </summary>
        /// <param name="CampaignId">The campaign identifier.</param>
        /// <returns></returns>
        List<Segment> GetSegmentsByCampaignIdAll(long CampaignId);

        /// <summary>
        /// Gets the segment by segment identifier.
        /// </summary>
        /// <param name="objSegment">The object segment.</param>
        /// <returns></returns>
        DataSet GetSegmentBySegmentID(Segment objSegment);

        /// <summary>
        /// Gets the segment by segment.
        /// </summary>
        /// <param name="CampaignID">The campaign identifier.</param>
        /// <param name="SegmentId">The segment identifier.</param>
        /// <param name="status">The status.</param>
        /// <returns></returns>
        DataSet GetSegmentBySegment(List<long> CampaignID, long SegmentId, string status);

        /// <summary>
        /// Clears the players from segment.
        /// </summary>
        /// <param name="SegmentIdID">The segment identifier identifier.</param>
        /// <param name="UpdatedBy">The updated by.</param>
        /// <returns></returns>
        long ClearPlayersFromSegment(long SegmentIdID, string UpdatedBy);

        /// <summary>
        /// Inserts the segment.
        /// </summary>
        /// <param name="CampaignID">The campaign identifier.</param>
        /// <param name="SegmentName">Name of the segment.</param>
        /// <param name="Active">The active.</param>
        /// <param name="CreatedBy">The created by.</param>
        /// <returns></returns>
        long InsertSegment(long CampaignID, string SegmentName, string Active, string CreatedBy);

        /// <summary>
        /// Updates the segment.
        /// </summary>
        /// <param name="SegmentIdID">The segment identifier identifier.</param>
        /// <param name="SegmentName">Name of the segment.</param>
        /// <param name="UpdatedBy">The updated by.</param>
        /// <param name="active">The active.</param>
        /// <returns></returns>
        long UpdateSegment(long SegmentIdID, string SegmentName, string UpdatedBy, string active);

        /// <summary>
        /// Gets the plyers by segment.
        /// </summary>
        /// <param name="objPlyers">The object plyers.</param>
        /// <returns></returns>
        DataSet GetPlyersBySegment(PlyersOffer objPlyers);

        /// <summary>
        /// Gets the player offer by segment identifier.
        /// </summary>
        /// <param name="objPlyers">The object plyers.</param>
        /// <returns></returns>
        DataSet GetPlayerOfferBySegmentID(PlyersOffer objPlyers);

        /// <summary>
        /// Gets the player offer by campaign identifier.
        /// </summary>
        /// <param name="objPlyers">The object plyers.</param>
        /// <returns></returns>
        DataSet GetPlayerOfferByCampaignID(PlyersOffer objPlyers);

        /// <summary>
        /// Gets the player offer by identifier.
        /// </summary>
        /// <param name="PlayerOfferID">The player offer identifier.</param>
        /// <returns></returns>
        DataSet GetPlayerOfferByID(long PlayerOfferID);

        /// <summary>
        /// Determines whether [is barcode exists] [the specified barcode].
        /// </summary>
        /// <param name="barcode">The barcode.</param>
        /// <param name="playerOfferID">The player offer identifier.</param>
        /// <returns>
        ///   <c>true</c> if [is barcode exists] [the specified barcode]; otherwise, <c>false</c>.
        /// </returns>
        bool IsBarcodeExists(string barcode, long? playerOfferID);

        /// <summary>
        /// Updates the offer player detail.
        /// </summary>
        /// <param name="objPlyersOffer">The object plyers offer.</param>
        /// <returns></returns>
        long UpdateOfferPlayerDetail(PlyersOffer objPlyersOffer);

        /// <summary>
        /// Gets the player information.
        /// </summary>
        /// <param name="str_UniversalPlayerID">The string universal player identifier.</param>
        /// <returns></returns>
        DataSet getPlayerInfo(string str_UniversalPlayerID);

        /// <summary>
        /// Usps the uc pl offer insert.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <param name="SegmentID">The segment identifier.</param>
        /// <param name="PlayerMod">The player mod.</param>
        /// <param name="OutletID">The outlet identifier.</param>
        /// <param name="GamingDate">The gaming date.</param>
        /// <param name="TransactionDate">The transaction date.</param>
        /// <param name="UpdatedBy">The updated by.</param>
        /// <param name="Barcode">The barcode.</param>
        /// <returns></returns>
        int AssignOfferToPlayer(long playerID, long segmentID, long playerMod, long propertyId, long? outletID = null, DateTime? gamingDate = null, DateTime? transactionDate = null, string updatedBy = null, string barcode = null, string authrizerid = null);

        /// <summary>
        /// Gets the type of the offer.
        /// </summary>
        /// <param name="offerTypeID">The offer type identifier.</param>
        /// <returns></returns>
        DataSet GetOfferType(long? offerTypeID);

        /// <summary>
        /// Gets the offer detailby offer identifier.
        /// </summary>
        /// <param name="objofferDetails">The objoffer details.</param>
        /// <returns></returns>
        DataSet GetOfferDetailbyOfferId(OfferDetails objofferDetails);

        /// <summary>
        /// Gets the master offers by segment.
        /// </summary>
        /// <param name="objOfferDetails">The object offer details.</param>
        /// <returns></returns>
        List<OfferDetails> GetMasterOffersBySegment(OfferDetails objOfferDetails);

        /// <summary>
        /// Gets the master offers by campaign.
        /// </summary>
        /// <param name="objOfferDetails">The object offer details.</param>
        /// <returns></returns>
        List<OfferDetails> GetMasterOffersByCampaign(OfferDetails objOfferDetails);

        /// <summary>
        /// Gets the master offers by campaign data set.
        /// </summary>
        /// <param name="objOfferDetails">The object offer details.</param>
        /// <returns></returns>
        DataSet GetMasterOffersByCampaignDataSet(OfferDetails objOfferDetails);

        /// <summary>
        /// Gets the master offers list by segment identifier.
        /// </summary>
        /// <param name="SegmnetId">The segmnet identifier.</param>
        /// <returns></returns>
        List<OfferDetails> GetMasterOffersListBySegmentID(long SegmnetId);

        /// <summary>
        /// Inserts the master offer details.
        /// </summary>
        /// <param name="objOfferDetails">The object offer details.</param>
        /// <returns></returns>
        long InsertMasterOfferDetails(OfferDetails objOfferDetails);

        /// <summary>
        /// Updates the master offer details.
        /// </summary>
        /// <param name="objOfferDetails">The object offer details.</param>
        /// <returns></returns>
        long UpdateMasterOfferDetails(OfferDetails objOfferDetails);

        /// <summary>
        /// Updates the master offer details campaign.
        /// </summary>
        /// <param name="objOfferDetails">The object offer details.</param>
        /// <returns></returns>
        long UpdateMasterOfferDetailsCampaign(OfferDetails objOfferDetails);

        /// <summary>
        /// Updates the master offer start end date.
        /// </summary>
        /// <param name="OfferID">The offer identifier.</param>
        /// <param name="AvailableStartDateTime">The available start date time.</param>
        /// <param name="AvailableEndDateTime">The available end date time.</param>
        /// <param name="UpdatedBy">The updated by.</param>
        /// <returns></returns>
        long UpdateMasterOfferStartEndDate(long OfferID, DateTime AvailableStartDateTime, DateTime AvailableEndDateTime, string UpdatedBy);

        /// <summary>
        /// Validates the get barcode details.
        /// </summary>
        /// <param name="VrifyBarcode">The vrify barcode.</param>
        /// <returns></returns>
        DataSet ValidateGetBarcodeDetails(string VrifyBarcode);

        /// <summary>
        /// Gets the offer details by identifier.
        /// </summary>
        /// <param name="OfferId">The offer identifier.</param>
        /// <returns></returns>
        DataSet GetOfferDetailsByID(long OfferId);

        /// <summary>
        /// Gets the offer blackouts.
        /// </summary>
        /// <param name="objOfferDetails">The object offer details.</param>
        /// <returns></returns>
        DataSet GetOfferBlackouts(OfferDetails objOfferDetails);

        /// <summary>
        /// Gets the offer blackouts by identifier.
        /// </summary>
        /// <param name="BlackOutOfferID">The black out offer identifier.</param>
        /// <returns></returns>
        DataSet GetOfferBlackoutsByID(long BlackOutOfferID);

        /// <summary>
        /// Inserts the offer master black out date.
        /// </summary>
        /// <param name="objOfferDetails">The object offer details.</param>
        /// <returns></returns>
        long InsertOfferMasterBlackOutDate(OfferDetails objOfferDetails);

        /// <summary>
        /// Updates the offer master black out date.
        /// </summary>
        /// <param name="objOfferDetails">The object offer details.</param>
        /// <returns></returns>
        long UpdateOfferMasterBlackOutDate(OfferDetails objOfferDetails);

        /// <summary>
        /// Gets the bco package.
        /// </summary>
        /// <param name="packageID">The package identifier.</param>
        /// <param name="campaignId">The campaign identifier.</param>
        /// <returns></returns>
        DataSet GetBCOPackage(long? packageID, long? campaignId);

        /// <summary>
        /// Gets the type of the bco program.
        /// </summary>
        /// <param name="programtypeID">The programtype identifier.</param>
        /// <returns></returns>
        DataSet GetBCOProgramType(long? programtypeID);

        /// <summary>
        /// Gets the bco program.
        /// </summary>
        /// <param name="programtypeID">The programtype identifier.</param>
        /// <returns></returns>
        DataSet GetBCOProgram(long? programtypeID);

        /// <summary>
        /// Gets the type of the bco booking.
        /// </summary>
        /// <param name="bookingTypeID">The booking type identifier.</param>
        /// <returns></returns>
        DataSet GetBCOBookingType(long? bookingTypeID);

        /// <summary>
        /// Gets the campaign status.
        /// </summary>
        /// <param name="StatusId">The status identifier.</param>
        /// <returns></returns>
        DataSet GetCampaignStatus(long? StatusId);

        /// <summary>
        /// Gets the type of the remainder.
        /// </summary>
        /// <param name="RemainderId">The remainder identifier.</param>
        /// <returns></returns>
        DataSet GetRemainderType(long? RemainderId);

        /// <summary>
        /// Gets the distribution channel list.
        /// </summary>
        /// <returns></returns>
        DataSet GetDistributionChannelList();

        /// <summary>
        /// Gets the type of the offer sub.
        /// </summary>
        /// <param name="offerTypeID">The offer type identifier.</param>
        /// <returns></returns>
        DataSet GetOfferSubType(long? offerTypeID);

        /// <summary>
        /// Gets the disclaimer.
        /// </summary>
        /// <param name="ID">The identifier.</param>
        /// <param name="OfrSubType">Type of the ofr sub.</param>
        /// <param name="PropertyIDs">The property i ds.</param>
        /// <param name="PropertyGrpIDs">The property GRP i ds.</param>
        /// <returns></returns>
        DataSet GetDisclaimer(long? ID, long? OfrSubType, string PropertyIDs, string PropertyGrpIDs);

        /// <summary>
        /// Gets the offer sub type panel.
        /// </summary>
        /// <param name="OfferSubTypeID">The offer sub type identifier.</param>
        /// <returns></returns>
        DataSet GetOfferSubTypePanel(long? OfferSubTypeID);

        /// <summary>
        /// Inserts the campaign documents.
        /// </summary>
        /// <param name="objCampaignDocuments">The object campaign documents.</param>
        /// <returns></returns>
        long InsertCampaignDocuments(CampaignDocuments objCampaignDocuments);

        /// <summary>
        /// Updates the campaign documents.
        /// </summary>
        /// <param name="objCampaignDocuments">The object campaign documents.</param>
        /// <returns></returns>
        long UpdateCampaignDocuments(CampaignDocuments objCampaignDocuments);

        /// <summary>
        /// Gets the campaign documents.
        /// </summary>
        /// <param name="objCampaignDocuments">The object campaign documents.</param>
        /// <returns></returns>
        List<CampaignDocuments> GetCampaignDocuments(CampaignDocuments objCampaignDocuments);

        /// <summary>
        /// Gets the type of the campaign document.
        /// </summary>
        /// <param name="objCampaignDocumentType">Type of the object campaign document.</param>
        /// <returns></returns>
        List<CampaignDocumentType> GetCampaignDocumentType(CampaignDocumentType objCampaignDocumentType);

        /// <summary>
        /// Gets the disclaimer variables.
        /// </summary>
        /// <param name="objDisclaimerVariables">The object disclaimer variables.</param>
        /// <returns></returns>
        List<DisclaimerVariables> GetDisclaimerVariables(DisclaimerVariables objDisclaimerVariables);

        /// <summary>
        /// Gets the segment comparisons.
        /// </summary>
        /// <param name="sourceCampaignID">The source campaign identifier.</param>
        /// <param name="targetCampaignID">The target campaign identifier.</param>
        /// <returns></returns>
        List<SegmentCompare> GetSegmentComparisons(long sourceCampaignID, long targetCampaignID);

        /// <summary>
        /// Gets all active campaigns.
        /// </summary>
        /// <returns></returns>
        List<Campaign> GetAllActiveCampaigns();

        /// <summary>
        /// Copies the offers by segment identifier.
        /// </summary>
        /// <param name="fromCampaignId">From campaign identifier.</param>
        /// <param name="toCampaignID">To campaign identifier.</param>
        /// <param name="fromSegmentID">From segment identifier.</param>
        /// <param name="toSegmentID">To segment identifier.</param>
        /// <param name="createdBy">The created by.</param>
        /// <param name="AssignedProperties">The assigned properties.</param>
        void CopyOffersBySegmentId(long fromCampaignId, long toCampaignID, long fromSegmentID, long? toSegmentID, string createdBy, string AssignedProperties);

        /// <summary>
        /// Copies the bco package.
        /// </summary>
        /// <param name="fromCampaignId">From campaign identifier.</param>
        /// <param name="toCampaignID">To campaign identifier.</param>
        void CopyBcoPackage(long fromCampaignId, long toCampaignID);

        /// <summary>
        /// Gets the sub type element.
        /// </summary>
        /// <param name="panel">The panel.</param>
        /// <param name="subType">Type of the sub.</param>
        /// <returns></returns>
        List<SubTypeElement> GetSubTypeElement(PanelTypeEnum panel, string subType);

        /// <summary>
        /// Deploys the campaign.
        /// </summary>
        /// <param name="campaignId">The campaign identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="workstation">The workstation.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <returns></returns>
        long DeployCampaign(long campaignId, string userId, string workstation, long propertyId);

        /// <summary>
        /// Campaigns the notification email ins upd.
        /// </summary>
        /// <param name="objEmail">The object email.</param>
        /// <returns></returns>
        long CampaignNotificationEmail_InsUpd(CampaignEmailsNotification objEmail);

        /// <summary>
        /// Gets the campaign email notification data.
        /// </summary>
        /// <param name="objCampaignEmail">The object campaign email.</param>
        /// <returns></returns>
        List<CampaignEmailsNotification> GetCampaignEmailNotificationData(CampaignEmailsNotification objCampaignEmail);

        /// <summary>
        /// Gets the pre post message data.
        /// </summary>
        /// <param name="objPrePostMessage">The object pre post message.</param>
        /// <returns></returns>
        DataSet GetPrePostMessageData(CampaignEmailsNotification objPrePostMessage);

    }
}

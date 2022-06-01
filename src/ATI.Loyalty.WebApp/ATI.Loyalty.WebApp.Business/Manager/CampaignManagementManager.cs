using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Data;
using BUSINESS.DAL;
using ATI.Loyalty.WebApp.Entity;
using Entity;
using BUSINESS.Interfaces;

namespace BUSINESS.Manager
{
    public class CampaignManagementManager
    {
        #region Private Variable
        /// <summary>
        /// The campaign management dal
        /// </summary>
        private readonly ICampaignManagementDAL _campaignManagementDAL = null;
        #endregion

        #region constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignManagementManager"/> class.
        /// </summary>
        public CampaignManagementManager()
        {
            _campaignManagementDAL = new CampaignManagementDAL();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignManagementManager"/> class.
        /// </summary>
        /// <param name="_dbop">The dbop.</param>
        public CampaignManagementManager(ICampaignManagementDAL _dbop)
        {
            _campaignManagementDAL = _dbop;
        }
        #endregion

        #region "Member Variables"

        DataSet dsCampaign = new DataSet();
        DataSet dsBarcode;
        #endregion

        #region Manage Campaign

        /// <summary>
        /// Gets all user associated properties.
        /// </summary>
        /// <param name="userName">Name of the user.</param>
        /// <param name="propertyIDs">The property i ds.</param>
        /// <returns></returns>
        public DataSet GetAllUserAssociatedProperties(string userName, string propertyIDs)
        {
            dsCampaign = _campaignManagementDAL.GetAllUserAssociatedProperties(userName, propertyIDs);
            return dsCampaign;
        }

        /// <summary>
        /// Gets the property and property group.
        /// </summary>
        /// <param name="propertyIDs">The property i ds.</param>
        /// <returns></returns>
        public List<OfferProperty> GetPropAndPropGroup(string propertyIDs)
        {
            List<OfferProperty> lstProperty = new List<OfferProperty>();
            lstProperty = _campaignManagementDAL.GetPropAndPropGroup(null, null, propertyIDs);
            return lstProperty;
        }

        /// <summary>
        /// Gets the campaign details.
        /// </summary>
        /// <param name="campaignID">The campaign identifier.</param>
        /// <returns></returns>
        public DataSet GetCampaignDetails(long campaignID)
        {
            dsCampaign = _campaignManagementDAL.GetCampaignDetails(campaignID);
            return dsCampaign;
        }
        /// <summary>
        /// Validates the get barcode details.
        /// </summary>
        /// <param name="VrifyBarcode">The vrify barcode.</param>
        /// <returns></returns>
        public DataSet ValidateGetBarcodeDetails(string VrifyBarcode)
        {
            dsBarcode = _campaignManagementDAL.ValidateGetBarcodeDetails(VrifyBarcode);
            return dsBarcode;
        }
        /// <summary>
        /// Gets the campaign offers.
        /// </summary>
        /// <param name="campaignID">The campaign identifier.</param>
        /// <returns></returns>
        public DataSet GetCampaignOffers(long campaignID)
        {
            dsCampaign = _campaignManagementDAL.GetCampaignOffers(campaignID);
            return dsCampaign;
        }

        /// <summary>
        /// Gets the campaign offers by campaign and player identifier.
        /// </summary>
        /// <param name="campaignID">The campaign identifier.</param>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        public DataSet GetCampaignOffersByCampaignAndPlayerID(long campaignID,long playerID)
        {
            dsCampaign = _campaignManagementDAL.GetCampaignOffersByCampaignAndPlayerID(campaignID, playerID);
            return dsCampaign;
        }

        /// <summary>
        /// Gets the campaigns filter search.
        /// </summary>
        /// <param name="objCampaign">The object campaign.</param>
        /// <returns></returns>
        public List<Campaign> GetCampaignsFilterSearch(Campaign objCampaign)
        {
            return _campaignManagementDAL.GetCampaignsData(objCampaign);

        }

        /// <summary>
        /// Gets the offer master maximum end date minimum start date by campaign identifier.
        /// </summary>
        /// <param name="CampaignID">The campaign identifier.</param>
        /// <returns></returns>
        public DataSet GetOfferMasterMaxEndDateMinStartDateByCampaignID(long CampaignID)
        {
            return _campaignManagementDAL.GetOfferMasterMaxEndDateMinStartDateByCampaignID(CampaignID);
        }

        /// <summary>
        /// Gets all campaign list.
        /// </summary>
        /// <returns></returns>
        public List<Campaign> GetAllCampaignList()
        {
            return _campaignManagementDAL.GetAllCampaignList();
        }

        /// <summary>
        /// Inserts the campaign.
        /// </summary>
        /// <param name="objCamapign">The object camapign.</param>
        /// <returns></returns>
        public long InsertCampaign(Campaign objCamapign)
        {
            return _campaignManagementDAL.InsertCampaign(objCamapign);
        }

        /// <summary>
        /// Updates the campaign.
        /// </summary>
        /// <param name="objCamapign">The object camapign.</param>
        /// <returns></returns>
        public long UpdateCampaign(Campaign objCamapign)
        {
            return _campaignManagementDAL.UpdateCampaign(objCamapign);
        }

        /// <summary>
        /// Voids the by offer campaign identifier.
        /// </summary>
        /// <param name="campaignID">The campaign identifier.</param>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="loginName">Name of the login.</param>
        /// <param name="sourcePropertyID">The source property identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="authorizerID">The authorizer identifier.</param>
        /// <returns></returns>
        public long VoidByOfferCampaignId(long campaignID, long playerID, string loginName, long? sourcePropertyID, string userId, string authorizerID)
        {
            return _campaignManagementDAL.VoidByOfferCampaignId(campaignID, playerID, loginName, sourcePropertyID, userId, authorizerID);
        }

        /// <summary>
        /// Voids the by offer all player campaign identifier.
        /// </summary>
        /// <param name="campaignID">The campaign identifier.</param>
        /// <param name="loginName">Name of the login.</param>
        /// <param name="sourcePropertyID">The source property identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="authorizerID">The authorizer identifier.</param>
        /// <returns></returns>
        public long VoidByOfferAllPlayerCampaignId(long campaignID,string loginName, long? sourcePropertyID, string userId, string authorizerID)
        {
            return _campaignManagementDAL.VoidByOfferAllPlayerCampaignId(campaignID, loginName, sourcePropertyID, userId, authorizerID);
        }
        #endregion

        #region Manage Segment

        /// <summary>
        /// Gets the segment by campaign.
        /// </summary>
        /// <param name="objSegment">The object segment.</param>
        /// <returns></returns>
        public List<Segment> GetSegmentByCampaign(Segment objSegment)
        {
            return _campaignManagementDAL.GetSegmentByCampaign(objSegment);

        }

        /// <summary>
        /// Gets the segments by campaign identifier all.
        /// </summary>
        /// <param name="CampaignId">The campaign identifier.</param>
        /// <returns></returns>
        public List<Segment> GetSegmentsByCampaignIdAll(long CampaignId)
        {
            return _campaignManagementDAL.GetSegmentsByCampaignIdAll(CampaignId);
        }

        /// <summary>
        /// Gets the segment by segment identifier.
        /// </summary>
        /// <param name="objSegment">The object segment.</param>
        /// <returns></returns>
        public DataSet GetSegmentBySegmentID(Segment objSegment)
        {
            return _campaignManagementDAL.GetSegmentBySegmentID(objSegment);

        }

        /// <summary>
        /// Gets the segment by segment.
        /// </summary>
        /// <param name="campaignId">The campaign identifier.</param>
        /// <param name="SegmentId">The segment identifier.</param>
        /// <param name="status">The status.</param>
        /// <returns></returns>
        public DataSet GetSegmentBySegment(List<long> campaignId, long SegmentId, string status)
        {
            dsCampaign = _campaignManagementDAL.GetSegmentBySegment(campaignId, SegmentId, status);
            return dsCampaign;
        }

        /// <summary>
        /// Clears the players from segment.
        /// </summary>
        /// <param name="objSegment">The object segment.</param>
        /// <returns></returns>
        public long ClearPlayersFromSegment(Segment objSegment)
        {
            return _campaignManagementDAL.ClearPlayersFromSegment(objSegment.SegmentID, objSegment.UpdatedBy);
        }

        /// <summary>
        /// Inserts the segment.
        /// </summary>
        /// <param name="objSegment">The object segment.</param>
        /// <returns></returns>
        public long InsertSegment(Segment objSegment)
        {
            return _campaignManagementDAL.InsertSegment(objSegment.CampaignID, objSegment.SegmentName, objSegment.IsActive, objSegment.CreatedBy);
        }

        /// <summary>
        /// Updates the segment.
        /// </summary>
        /// <param name="objSegment">The object segment.</param>
        /// <returns></returns>
        public long UpdateSegment(Segment objSegment)
        {
            return _campaignManagementDAL.UpdateSegment(objSegment.SegmentID, objSegment.SegmentName, objSegment.UpdatedBy, objSegment.IsActive);
        }

        #endregion

        #region Manage Players

        /// <summary>
        /// Gets the plyers by segment.
        /// </summary>
        /// <param name="objPlyers">The object plyers.</param>
        /// <returns></returns>
        public DataSet GetPlyersBySegment(PlyersOffer objPlyers)
        {
            return _campaignManagementDAL.GetPlyersBySegment(objPlyers);
        }

        /// <summary>
        /// Gets the player offer by segment identifier.
        /// </summary>
        /// <param name="objPlyers">The object plyers.</param>
        /// <returns></returns>
        public DataSet GetPlayerOfferBySegmentID(PlyersOffer objPlyers)
        {
            return _campaignManagementDAL.GetPlayerOfferBySegmentID(objPlyers);
        }

        /// <summary>
        /// Gets the player offer by campaign identifier.
        /// </summary>
        /// <param name="objPlyers">The object plyers.</param>
        /// <returns></returns>
        public DataSet GetPlayerOfferByCampaignID(PlyersOffer objPlyers)
        {
            return _campaignManagementDAL.GetPlayerOfferByCampaignID(objPlyers);
        }

        /// <summary>
        /// Gets the player offer by identifier.
        /// </summary>
        /// <param name="PlayerOfferID">The player offer identifier.</param>
        /// <returns></returns>
        public DataSet GetPlayerOfferByID(long PlayerOfferID)
        {
            dsCampaign = _campaignManagementDAL.GetPlayerOfferByID(PlayerOfferID);
            return dsCampaign;
        }

        /// <summary>
        /// Updates the offer player detail.
        /// </summary>
        /// <param name="objPlyersOffer">The object plyers offer.</param>
        /// <returns></returns>
        public long UpdateOfferPlayerDetail(PlyersOffer objPlyersOffer)
        {
            return _campaignManagementDAL.UpdateOfferPlayerDetail(objPlyersOffer);
        }

        /// <summary>
        /// Gets the player information.
        /// </summary>
        /// <param name="str_UniversalPlayerID">The string universal player identifier.</param>
        /// <returns></returns>
        public DataSet getPlayerInfo(string str_UniversalPlayerID)
        {
            return _campaignManagementDAL.getPlayerInfo(str_UniversalPlayerID);
        }

        /// <summary>
        /// Usps the uc pl offer insert.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="segmentId">The segment identifier.</param>
        /// <param name="playerMod">The player mod.</param>
        /// <param name="outletID">The outlet identifier.</param>
        /// <param name="gamingDate">The gaming date.</param>
        /// <param name="transactionDate">The transaction date.</param>
        /// <param name="updatedBy">The updated by.</param>
        /// <param name="barcode">The barcode.</param>       
        /// <param name="authrizerid">The Authrizer Id.</param>
        /// <returns></returns>
        public long AssignOfferToPlayer(long playerId, long segmentId, long playerMod, long propertyId, long? outletID = null, DateTime? gamingDate = null, DateTime? transactionDate = null, string updatedBy = null, string barcode = null, string authorizerid = null)
        {
            return _campaignManagementDAL.AssignOfferToPlayer(playerId, segmentId, playerMod, propertyId, outletID, gamingDate, transactionDate, updatedBy, barcode, authorizerid);
        }

        /// <summary>
        /// Determines whether [is barcode exists] [the specified barcode].
        /// </summary>
        /// <param name="barcode">The barcode.</param>
        /// <param name="playerOfferID">The player offer identifier.</param>
        /// <returns>
        ///   <c>true</c> if [is barcode exists] [the specified barcode]; otherwise, <c>false</c>.
        /// </returns>
        public bool IsBarcodeExists(string barcode, long? playerOfferID)
        {
            return _campaignManagementDAL.IsBarcodeExists(barcode, playerOfferID);
        }

        #endregion

        #region Manage Master Offers

        /// <summary>
        /// Gets the master offers by segment.
        /// </summary>
        /// <param name="objOfferDetails">The object offer details.</param>
        /// <returns></returns>
        public List<OfferDetails> GetMasterOffersBySegment(OfferDetails objOfferDetails)
        {
            return _campaignManagementDAL.GetMasterOffersBySegment(objOfferDetails);
        }
        /// <summary>
        /// Gets the master offers by campaign.
        /// </summary>
        /// <param name="objOfferDetails">The object offer details.</param>
        /// <returns></returns>
        public List<OfferDetails> GetMasterOffersByCampaign(OfferDetails objOfferDetails)
        {
            return _campaignManagementDAL.GetMasterOffersByCampaign(objOfferDetails);
        }

        /// <summary>
        /// Gets the master offers by campaign data set.
        /// </summary>
        /// <param name="objOfferDetails">The object offer details.</param>
        /// <returns></returns>
        public DataSet GetMasterOffersByCampaignDataSet(OfferDetails objOfferDetails)
        {
            return _campaignManagementDAL.GetMasterOffersByCampaignDataSet(objOfferDetails);
        }

        /// <summary>
        /// Gets the master offers list by segment identifier.
        /// </summary>
        /// <param name="SegmentId">The segment identifier.</param>
        /// <returns></returns>
        public List<OfferDetails> GetMasterOffersListBySegmentID(long SegmentId)
        {
            return _campaignManagementDAL.GetMasterOffersListBySegmentID(SegmentId);
        }
        /// <summary>
        /// Gets the type of the offer.
        /// </summary>
        /// <param name="offerTypeId">The offer type identifier.</param>
        /// <returns></returns>
        public DataSet GetOfferType(long? offerTypeId)
        {
            return _campaignManagementDAL.GetOfferType(offerTypeId);
        }
        /// <summary>
        /// Gets the offer detailby offer identifier.
        /// </summary>
        /// <param name="objOfferDetails">The object offer details.</param>
        /// <returns></returns>
        public DataSet GetOfferDetailbyOfferId(OfferDetails objOfferDetails)
        {
            return _campaignManagementDAL.GetOfferDetailbyOfferId(objOfferDetails);

        }

        /// <summary>
        /// Gets the offer detailby offer identifier.
        /// </summary>
        /// <param name="OfferID">The offer identifier.</param>
        /// <returns></returns>
        public DataSet GetOfferDetailbyOfferId(long OfferID)
        {
            return _campaignManagementDAL.GetOfferDetailsByID(OfferID);
        }

        /// <summary>
        /// Inserts the master offer details.
        /// </summary>
        /// <param name="objOfferDetails">The object offer details.</param>
        /// <returns></returns>
        public long InsertMasterOfferDetails(OfferDetails objOfferDetails)
        {
            return _campaignManagementDAL.InsertMasterOfferDetails(objOfferDetails);
        }

        /// <summary>
        /// Updates the master offer details.
        /// </summary>
        /// <param name="objOfferDetails">The object offer details.</param>
        /// <returns></returns>
        public long UpdateMasterOfferDetails(OfferDetails objOfferDetails)
        {
            return _campaignManagementDAL.UpdateMasterOfferDetails(objOfferDetails);
        }

        /// <summary>
        /// Updates the master offer details campaign.
        /// </summary>
        /// <param name="objOfferDetails">The object offer details.</param>
        /// <returns></returns>
        public long UpdateMasterOfferDetailsCampaign(OfferDetails objOfferDetails)
        {
            return _campaignManagementDAL.UpdateMasterOfferDetailsCampaign(objOfferDetails);
        }

        #endregion

        #region Manage Master Offer Blackouts

        /// <summary>
        /// Gets the master offers black out dates.
        /// </summary>
        /// <param name="objOfferDetails">The object offer details.</param>
        /// <returns></returns>
        public DataSet GetMasterOffersBlackOutDates(OfferDetails objOfferDetails)
        {
            dsCampaign = _campaignManagementDAL.GetOfferBlackouts(objOfferDetails);
            return dsCampaign;
        }

        /// <summary>
        /// Gets the offer blackouts by identifier.
        /// </summary>
        /// <param name="BlackOutOfferID">The black out offer identifier.</param>
        /// <returns></returns>
        public DataSet GetOfferBlackoutsByID(long BlackOutOfferID)
        {
            dsCampaign = _campaignManagementDAL.GetOfferBlackoutsByID(BlackOutOfferID);
            return dsCampaign;
        }

        /// <summary>
        /// Inserts the offer master black out date.
        /// </summary>
        /// <param name="objOfferDetails">The object offer details.</param>
        /// <returns></returns>
        public long InsertOfferMasterBlackOutDate(OfferDetails objOfferDetails)
        {
            return _campaignManagementDAL.InsertOfferMasterBlackOutDate(objOfferDetails);
        }

        /// <summary>
        /// Updates the offer master black out date.
        /// </summary>
        /// <param name="objOfferDetails">The object offer details.</param>
        /// <returns></returns>
        public long UpdateOfferMasterBlackOutDate(OfferDetails objOfferDetails)
        {
            return _campaignManagementDAL.UpdateOfferMasterBlackOutDate(objOfferDetails);
        }

        #endregion

        #region Package/Program

        /// <summary>
        /// Gets the bco package.
        /// </summary>
        /// <param name="packageID">The package identifier.</param>
        /// <param name="campaignId">The campaign identifier.</param>
        /// <returns></returns>
        public DataSet GetBCOPackage(long? packageID, long? campaignId)
        {
            return _campaignManagementDAL.GetBCOPackage(packageID, campaignId);
        }

        /// <summary>
        /// Inserts the update bco package.
        /// </summary>
        /// <param name="bcoPackages">The bco packages.</param>
        /// <param name="loginName">Name of the login.</param>
        /// <returns></returns>
        public bool InsertUpdateBCOPackage(List<CampaignBCOPackage> bcoPackages, string loginName)
        {
            return _campaignManagementDAL.InsertUpdateBCOPackage(bcoPackages, loginName);
        }

        /// <summary>
        /// Updates the master offer start end date.
        /// </summary>
        /// <param name="OfferID">The offer identifier.</param>
        /// <param name="AvailableStartDateTime">The available start date time.</param>
        /// <param name="AvailableEndDateTime">The available end date time.</param>
        /// <param name="UpdatedBy">The updated by.</param>
        /// <returns></returns>
        public long UpdateMasterOfferStartEndDate(long OfferID, DateTime AvailableStartDateTime, DateTime AvailableEndDateTime, string UpdatedBy)
        {
            return _campaignManagementDAL.UpdateMasterOfferStartEndDate(OfferID, AvailableStartDateTime, AvailableEndDateTime, UpdatedBy);
        }

        /// <summary>
        /// Gets the type of the bco program.
        /// </summary>
        /// <param name="programtypeID">The programtype identifier.</param>
        /// <returns></returns>
        public DataSet GetBCOProgramType(long? programtypeID)
        {
            return _campaignManagementDAL.GetBCOProgramType(programtypeID);
        }

        /// <summary>
        /// Gets the bco program.
        /// </summary>
        /// <param name="programtypeID">The programtype identifier.</param>
        /// <returns></returns>
        public DataSet GetBCOProgram(long? programtypeID)
        {
            return _campaignManagementDAL.GetBCOProgram(programtypeID);
        }
        /// <summary>
        /// Gets the type of the bco booking.
        /// </summary>
        /// <param name="bookingTypeID">The booking type identifier.</param>
        /// <returns></returns>
        public DataSet GetBCOBookingType(long? bookingTypeID)
        {
            return _campaignManagementDAL.GetBCOBookingType(bookingTypeID);
        }
        /// <summary>
        /// Gets the campaign status.
        /// </summary>
        /// <param name="statusId">The status identifier.</param>
        /// <returns></returns>
        public DataSet GetCampaignStatus(long? statusId)
        {
            return _campaignManagementDAL.GetCampaignStatus(statusId);
        }
        /// <summary>
        /// Gets the type of the remainder.
        /// </summary>
        /// <param name="RemainderId">The remainder identifier.</param>
        /// <returns></returns>
        public DataSet GetRemainderType(long? RemainderId)
        {
            return _campaignManagementDAL.GetRemainderType(RemainderId);
        }
        /// <summary>
        /// Gets the distribution channel list.
        /// </summary>
        /// <returns></returns>
        public DataSet GetDistributionChannelList()
        {
            return _campaignManagementDAL.GetDistributionChannelList();
        }

        /// <summary>
        /// Gets the type of the offer sub.
        /// </summary>
        /// <param name="offerTypeId">The offer type identifier.</param>
        /// <returns></returns>
        public DataSet GetOfferSubType(long? offerTypeId)
        {
            return _campaignManagementDAL.GetOfferSubType(offerTypeId);
        }

        /// <summary>
        /// Gets the disclaimer.
        /// </summary>
        /// <param name="ID">The identifier.</param>
        /// <param name="OfrSubType">Type of the ofr sub.</param>
        /// <param name="PropertyIDs">The property i ds.</param>
        /// <param name="PropertyGrpIDs">The property GRP i ds.</param>
        /// <returns></returns>
        public DataSet GetDisclaimer(long? ID, long? OfrSubType, string PropertyIDs, string PropertyGrpIDs)
        {
            return _campaignManagementDAL.GetDisclaimer(ID, OfrSubType, PropertyIDs, PropertyGrpIDs);
        }

        /// <summary>
        /// Gets the offer sub type panel.
        /// </summary>
        /// <param name="OfferSubTypeID">The offer sub type identifier.</param>
        /// <returns></returns>
        public DataSet GetOfferSubTypePanel(long? OfferSubTypeID)
        {
            return _campaignManagementDAL.GetOfferSubTypePanel(OfferSubTypeID);
        }


        #endregion

        #region  CampaignDocumentType

        /// <summary>
        /// Gets the type of the campaign document.
        /// </summary>
        /// <param name="objCampaignDocumentType">Type of the object campaign document.</param>
        /// <returns></returns>
        public List<CampaignDocumentType> GetCampaignDocumentType(CampaignDocumentType objCampaignDocumentType)
        {
            return _campaignManagementDAL.GetCampaignDocumentType(objCampaignDocumentType);
        }
        
        #endregion

        #region  CampaignDocuments
        /// <summary>
        /// Inserts the campaign documents.
        /// </summary>
        /// <param name="objCampaignDocuments">The object campaign documents.</param>
        /// <returns></returns>
        public long InsertCampaignDocuments(CampaignDocuments objCampaignDocuments)
        {
            return _campaignManagementDAL.InsertCampaignDocuments(objCampaignDocuments);
        }

        /// <summary>
        /// Updates the campaign documents.
        /// </summary>
        /// <param name="objCampaignDocuments">The object campaign documents.</param>
        /// <returns></returns>
        public long UpdateCampaignDocuments(CampaignDocuments objCampaignDocuments)
        {
            return _campaignManagementDAL.UpdateCampaignDocuments(objCampaignDocuments);
        }

        /// <summary>
        /// Gets the campaign documents.
        /// </summary>
        /// <param name="objCampaignDocument">The object campaign document.</param>
        /// <returns></returns>
        public List<CampaignDocuments> GetCampaignDocuments(CampaignDocuments objCampaignDocument)
        {
            return _campaignManagementDAL.GetCampaignDocuments(objCampaignDocument);

        }
        #endregion

        /// <summary>
        /// Gets the sub type element.
        /// </summary>
        /// <param name="panel">The panel.</param>
        /// <param name="subType">Type of the sub.</param>
        /// <returns></returns>
        public List<SubTypeElement> GetSubTypeElement(PanelTypeEnum panel, string subType)
        {
            return _campaignManagementDAL.GetSubTypeElement(panel, subType);
        }

        /// <summary>
        /// Deploys the campaign.
        /// </summary>
        /// <param name="campaignId">The campaign identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="workstation">The workstation.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <returns></returns>
        public long DeployCampaign(long campaignId, string userId, string workstation, long propertyId)
        {
            return _campaignManagementDAL.DeployCampaign(campaignId, userId, workstation, propertyId);
        }

        #region Email Notification
        /// <summary>
        /// Campaigns the notification email ins upd.
        /// </summary>
        /// <param name="objEmail">The object email.</param>
        /// <returns></returns>
        public long CampaignNotificationEmail_InsUpd(CampaignEmailsNotification objEmail)
        {
            return _campaignManagementDAL.CampaignNotificationEmail_InsUpd(objEmail);
        }
        /// <summary>
        /// Gets the campaign email notification data.
        /// </summary>
        /// <param name="objCampaignEmail">The object campaign email.</param>
        /// <returns></returns>
        public List<CampaignEmailsNotification> GetCampaignEmailNotificationData(CampaignEmailsNotification objCampaignEmail)
        {
            return _campaignManagementDAL.GetCampaignEmailNotificationData(objCampaignEmail);
        }

        /// <summary>
        /// Gets the pre post message data.
        /// </summary>
        /// <param name="objPrePostMessage">The object pre post message.</param>
        /// <returns></returns>
        public DataSet GetPrePostMessageData(CampaignEmailsNotification objPrePostMessage)
        {
            return _campaignManagementDAL.GetPrePostMessageData(objPrePostMessage);
        }
        #endregion

        /// <summary>
        /// Copies the offers by segment identifier.
        /// </summary>
        /// <param name="fromCampaignId">From campaign identifier.</param>
        /// <param name="toCampaignID">To campaign identifier.</param>
        /// <param name="fromSegmentID">From segment identifier.</param>
        /// <param name="toSegmentID">To segment identifier.</param>
        /// <param name="createdBy">The created by.</param>
        /// <param name="AssignedProperties">The assigned properties.</param>
        public void CopyOffersBySegmentId(long fromCampaignId, long toCampaignID, long fromSegmentID, long? toSegmentID, string createdBy, string AssignedProperties)
        {
            _campaignManagementDAL.CopyOffersBySegmentId(fromCampaignId, toCampaignID, fromSegmentID, toSegmentID, createdBy, AssignedProperties);
        }

        /// <summary>
        /// Copies the bco package.
        /// </summary>
        /// <param name="fromCampaignId">From campaign identifier.</param>
        /// <param name="toCampaignID">To campaign identifier.</param>
        public void CopyBcoPackage(long fromCampaignId, long toCampaignID)
        {
            _campaignManagementDAL.CopyBcoPackage(fromCampaignId, toCampaignID);
        }

        /// <summary>
        /// Gets the segment comparisons.
        /// </summary>
        /// <param name="sourceCampaignID">The source campaign identifier.</param>
        /// <param name="targetCampaignID">The target campaign identifier.</param>
        /// <returns></returns>
        public List<SegmentCompare> GetSegmentComparisons(long sourceCampaignID, long targetCampaignID)
        {
           return _campaignManagementDAL.GetSegmentComparisons(sourceCampaignID, targetCampaignID);
        }

        /// <summary>
        /// Gets all active campaigns.
        /// </summary>
        /// <returns></returns>
        public List<Campaign> GetAllActiveCampaigns()
        {
            return _campaignManagementDAL.GetAllActiveCampaigns();
        }

    }
}

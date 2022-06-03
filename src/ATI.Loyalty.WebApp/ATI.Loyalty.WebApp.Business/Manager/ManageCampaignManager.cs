using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using BUSINESS.DAL;
using ATI.Loyalty.WebApp.Entity;
using BUSINESS.Interfaces;

namespace BUSINESS.Manager
{
    public class ManageCampaignManager
    {
        #region Private variables
        /// <summary>
        /// The manage campaign dal
        /// </summary>
        private readonly IManageCampaignDAL _manageCampaignDAL = null;
        #endregion

        #region constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="ManageCampaignManager"/> class.
        /// </summary>
        public ManageCampaignManager()
        {
            _manageCampaignDAL = new ManageCampaignDAL();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ManageCampaignManager"/> class.
        /// </summary>
        /// <param name="_dbop">The dbop.</param>
        public ManageCampaignManager(IManageCampaignDAL _dbop)
        {
            _manageCampaignDAL = _dbop;
        }
        #endregion

        DataSet dsCampaign = new DataSet();
        public DataSet GetAllUserAssociatedProperties(string userName)
        {
            dsCampaign = _manageCampaignDAL.GetAllUserAssociatedProperties(userName);
            return dsCampaign;
        }
        
        public DataSet GetCampaignCodes(string campaignCode, string campaignName, DateTime? startDate, DateTime? endDate, List<long> propertyList)
        {
            dsCampaign = _manageCampaignDAL.GetCampaignCodes(campaignCode, campaignName, startDate, endDate, propertyList);
            return dsCampaign;
        }
        public DataSet GetSegmentByCampaign(List<long> campaignId)
        {
            dsCampaign = _manageCampaignDAL.GetSegmentByCampaign(campaignId);
            return dsCampaign;
        }
        public DataSet GetMasterOffersBySegment(List<long> CampaignId, List<long> SegmentId)
        {
            dsCampaign = _manageCampaignDAL.GetMasterOffersBySegment(CampaignId, SegmentId);
            return dsCampaign;
        }
        public DataSet GetCampaignsData(List<long> campaignId, List<long> segmentId, List<long> masterOfferId)
        {
            dsCampaign = _manageCampaignDAL.GetCampaignsData(campaignId, segmentId, masterOfferId);
            return dsCampaign;
        }

        public DataSet GetPlyersBySegment(long SegmentId)
        {
            return _manageCampaignDAL.GetPlyersBySegment(SegmentId);
        }
        public List<PlyersOfferByMasterOfferId> GetPlyersOfferByMasterOfferId(long masterId)
        {
            List<PlyersOfferByMasterOfferId> plyersOfferByMasterOfferId = new List<PlyersOfferByMasterOfferId>();
            plyersOfferByMasterOfferId = _manageCampaignDAL.GetPlyerOffersByMasterOfferId(masterId);
            return plyersOfferByMasterOfferId;
        }
        public DataSet OfferMasterGetExpiredByAWeek(long propertyId)
        {
            dsCampaign = _manageCampaignDAL.OfferMasterGetExpiredByAWeek(propertyId);
            return dsCampaign;
        }
        public DataSet GetRedemptionsDetails(long? CampaignID, long? SegmentID, long? OfferMasterID)
        {
            dsCampaign = _manageCampaignDAL.GetRedemptionsDetails(CampaignID, SegmentID, OfferMasterID);
            return dsCampaign;
        }


        /// <summary>
        /// Updates the player offer status.
        /// </summary>
        /// <param name="barCode">The bar code.</param>
        /// <param name="transactionDate">The transaction date.</param>
        /// <param name="offerStatus">The offer status.</param>
        /// <param name="updatedBy">The updated by.</param>
        /// <param name="redeemPropertyId">The redeem property identifier.</param>
        /// <returns></returns>
        public DataSet UpdatePlayerOfferStatus(string barCode, DateTime transactionDate, long offerStatus, string updatedBy, long? redeemPropertyId, bool dapOverride)
        {
            return _manageCampaignDAL.UpdatePlayerOfferStatus(barCode, transactionDate, offerStatus, updatedBy, redeemPropertyId, dapOverride);
        }

        public long UndoPlayerOfferStatus(Decimal OldAmount, string OldRedeemedDate, string OldUserId, string UpdatedBy, string UpdatedDate, long OldStatus, string RedeemOfferId, string OldVoidedDate, long PlayerOfferId, long NewStatus)
        {
            return _manageCampaignDAL.UndoPlayerOfferStatus(OldAmount, OldRedeemedDate, OldUserId, UpdatedBy,  UpdatedDate, OldStatus, RedeemOfferId, OldVoidedDate, PlayerOfferId, NewStatus);
        }

        public long InsertCampaign(string CampaignCode, string CampaignName, DateTime visibleAfterDate, string CreatedBy)
        {
            return _manageCampaignDAL.InsertCampaign(CampaignCode, CampaignName, visibleAfterDate, CreatedBy);
        }
        public long InsertMasterOffer(long CampaignID, long SegmentId, string OfferCode, string OfferName, string Description, string OfferType, decimal Amount, DateTime? AvailableStartDate, DateTime? AvailableEndDate, bool Printable, string CreatedBy)
        {
            return _manageCampaignDAL.InsertMasterOffer(CampaignID, SegmentId, OfferCode, OfferName, Description, OfferType, Amount, AvailableStartDate, AvailableEndDate, Printable, CreatedBy);
        }
        public bool UpdateMasterOffer(long MasterOfferId, string OfferType, string Name, string Description, bool? AutoRedeem, decimal Amount, bool? AllowPartialRedemption, bool Active, bool printable, string UpdatedBy, DateTime? AvailableStartDate, DateTime? AvailableEndDate)
        {
            return _manageCampaignDAL.UpdateMasterOffer(MasterOfferId, OfferType, Name, Description, AutoRedeem, Amount, AllowPartialRedemption, Active, printable, UpdatedBy, AvailableStartDate, AvailableEndDate);
        }
        public long InsertSegment(long CampaignID, string SegmentName, string CreatedBy)
        {
            return _manageCampaignDAL.InsertSegment(CampaignID, SegmentName, CreatedBy);
        }
        public bool UpdateCampaign(long CampaignID, string CampaignCode, string CampaignName, DateTime? visibleAfterDate, string CreatedBy)
        {
            return _manageCampaignDAL.UpdateCampaign(CampaignID, CampaignCode, CampaignName, visibleAfterDate, CreatedBy);
        }
        public bool UpdateSegment(long SegmentID, string SegmentName, string CreatedBy, bool? active = null)
        {
            return _manageCampaignDAL.UpdateSegment(SegmentID, SegmentName, CreatedBy, active);
        }
        public bool ClearPlayersFromSegment(long SegmentID, string UpdatedBy)
        {
            return _manageCampaignDAL.ClearPlayersFromSegment(SegmentID, UpdatedBy);
        }
        public bool InsertOfferMasterBlackOutDate(long offerMasterId, DateTime startDate, DateTime endDate, string CreatedBy)
        {
            return _manageCampaignDAL.InsertOfferMasterBlackOutDate(offerMasterId, startDate, endDate, CreatedBy);
        }

        public bool UpdateOfferMasterBlackOutDate(long blackoutDateId, DateTime startDate, DateTime endDate, string updatedBy)
        {
            return _manageCampaignDAL.UpdateOfferMasterBlackOutDate(blackoutDateId, startDate, endDate, updatedBy);
        }

        public bool InsertUpdateOfferMasterProperty(long offerMasterId, long propertyId, bool status, string user)
        {
            return _manageCampaignDAL.InsertUpdateOfferMasterProperty(offerMasterId, propertyId, status, user);
        }
        public bool DeleteCampaign(long CampaignID,string UpdatedBy)
        {
            return _manageCampaignDAL.DeleteCampaign(CampaignID, UpdatedBy);
        }
        public bool DeleteSegment(long SegmentID, string UpdatedBy)
        {
            return _manageCampaignDAL.DeleteSegment(SegmentID, UpdatedBy);
        }
        public bool DeleteMasterOffer(long OfferMasterID, string UpdatedBy)
        {
            return _manageCampaignDAL.DeleteMasterOffer(OfferMasterID, UpdatedBy);
        }
    }
}

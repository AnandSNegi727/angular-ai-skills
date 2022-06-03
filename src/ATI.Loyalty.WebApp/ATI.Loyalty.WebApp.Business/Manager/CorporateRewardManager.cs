using Entity;
using ATI.Loyalty.WebApp.BUSINESS;
using ATI.Loyalty.WebApp.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using BUSINESS.Interfaces;

namespace BUSINESS.Manager
{
    /// <summary>
    /// Class CorporateRewardManager.
    /// </summary>
    /// <seealso cref="BUSINESS.Interfaces.ICorporateRewardManager" />
    public class CorporateRewardManager : ICorporateRewardManager
    {
        #region Private Fields
        /// <summary>
        /// The corporate reward dal
        /// </summary>
        private ICorporateRewardsDAL corporateRewardDAL;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="CorporateRewardManager"/> class.
        /// </summary>
        public CorporateRewardManager()
        {
            this.corporateRewardDAL = new CorporateRewardsDAL();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CorporateRewardManager"/> class.
        /// </summary>
        /// <param name="corporateRewardDAL">The corporate reward dal.</param>
        public CorporateRewardManager(ICorporateRewardsDAL corporateRewardDAL)
        {
            this.corporateRewardDAL = corporateRewardDAL;
        } 
        #endregion

        public long InsertCorporateReward(CorporateRewardInfo corporateReward)
        {
            return corporateRewardDAL.CorporateReward_Insert(corporateReward);
        }
        public List<CorporateRewardInfo> GetCorporateReward(long? corporateRewardID=null)
        {
            return corporateRewardDAL.CorporateReward_Get(corporateRewardID);
        }
        public long UpdateCorporateReward(CorporateRewardInfo corporateReward)
        {
            return corporateRewardDAL.CorporateReward_Update(corporateReward);
        }
        public string InsertPropertyCorporateRewardMapping(long corporateRewardID, string propertyIDs)
        {
            return corporateRewardDAL.USP_UC_X_PropertyCorporateRewardMapping_Insert(corporateRewardID, propertyIDs);
        }
        public List<Property> GetPropertyCorporateRewardMapping(long corporateRewardID)
        {
            return corporateRewardDAL.USP_UC_X_PropertyCorporateRewardMapping_Get(corporateRewardID);
        }
        public long InsertCorporateRewardAdjustment(CorporateRewardInfo corporateReward)
        {
            return corporateRewardDAL.USP_UC_PL_CorporateRewardAdjustment_Insert(corporateReward);
        }
        public CorporateRewardInfo GetPlayerCorporateRewardMapping(long CorporateRewardID, string UniversalPlayerID)
        {
            return corporateRewardDAL.USP_UC_PL_PlayerCorporateRewardMapping_Get(CorporateRewardID, UniversalPlayerID);
        }
        public List<RewardRunningBalance> GetRewardRunningBalances(long corporateRewardId)
        {
            return corporateRewardDAL.GetRewardRunningBalances(corporateRewardId);
        }
        public RewardRedemptionDetail GetRewardRedemptionDetail(long transactionId)
        {
            return corporateRewardDAL.GetRewardRedemptionDetail(transactionId);
        }
        public RewardEarningDetail GetRewardEarningDetail(long transactionId)
        {
            return CorporateRewardsDAL.GetRewardEarningDetail(transactionId);
        }
        public RewardAdjustmentDetail GetRewardAdjustmentDetail(long transactionId)
        {
            return CorporateRewardsDAL.GetRewardAdjustmentDetail(transactionId);
        }       
        public List<Property> GetRedemptionLocations()
        {
            return CorporateRewardsDAL.GetRedemptionLocations();
        }

        public List<Property> GetAllRedemptionLocations(long? corporateRewardID = null)
        {
            return CorporateRewardsDAL.GetRedemptionAllLocations(corporateRewardID);
        }

        public string USP_UC_PL_CorporateRewardMapping_Insert(long CorporateRewardID,PlayerInfo playerInfo)
        {
            return CorporateRewardsDAL.USP_UC_PL_CorporateRewardMapping_Insert(CorporateRewardID, playerInfo);
        }

        /// <summary>
        /// Players the bulk insert.
        /// </summary>
        /// <param name="corporateRewardInfo">The corporate reward information.</param>
        /// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
        public bool PlayerBulkInsert(CorporateRewardInfo corporateRewardInfo)
        {
            return this.corporateRewardDAL.PlayerCorporateInfoBulkInsert(corporateRewardInfo);
        }

        public DataSet GetAuthorisationReason()
        {
            return CorporateRewardsDAL.GetAuthorisationReason();
        }
        public long CorporateRewardMatrixInsUpd(CorpRewardMatrix corporateRewardMatrix)
        {
            return CorporateRewardsDAL.USP_UC_X_CorporateRewardMatrix_InsUpd(corporateRewardMatrix);
        }
        public List<CorpRewardEarningSource> GetCorporateRewardEarningSource(long ratingTypeID)
        {
            return CorporateRewardsDAL.GetCorporateRewardEarningSource(ratingTypeID);
        }
        public List<CorpRewardMatrix> GetCorpRewardMatrix(long? RatingTypeId = null, long? corporateRewardID = null)
        {
            return CorporateRewardsDAL.GetCorpRewardMatrix(RatingTypeId, corporateRewardID);
        }
        public List<CorpRewardMatrix> GetAllRatingType()
        {
            return CorporateRewardsDAL.GetAllRatingType();
        }
    }
}

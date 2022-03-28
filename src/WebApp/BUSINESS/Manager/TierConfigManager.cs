using BUSINESS.DAL;
using BUSINESS.Interfaces;
using System;
using System.Data;
using static ATI.Loyalty.Common.Shared.CoreCommonEnums;

namespace BUSINESS.Manager
{
    /// <summary>
    /// 
    /// </summary>
    public class TierConfigManager
    {
        #region private variables
        /// <summary>
        /// The tier configuration dal
        /// </summary>
        private readonly ITierConfigDAL _tierConfigDAL = null;
        #endregion

        #region constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="TierConfigManager" /> class.
        /// </summary>
        public TierConfigManager()
        {
            _tierConfigDAL = new TierConfigDAL();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TierConfigManager" /> class.
        /// </summary>
        /// <param name="_dbop">The dbop.</param>
        public TierConfigManager(ITierConfigDAL _dbop)
        {
            _tierConfigDAL = _dbop;
        }
        #endregion       

        #region GET ALL UC_X_TIER

        /// <summary>
        /// Gets all uc x tiers.
        /// </summary>
        /// <returns></returns>
        public DataSet GetAllUC_X_Tiers()
        {
            return _tierConfigDAL.GetAllUC_X_Tiers();
        }
        #endregion

        #region GET TIER CONFIG SLICE DETAILS

        /// <summary>
        /// Gets the tier configuration slice detals.
        /// </summary>
        /// <returns></returns>
        public DataSet GetTierConfigSliceDetals()
        {
            return _tierConfigDAL.GetTierConfigSliceDetails();
        }
        #endregion

        #region GET TIER CONFIG SLICE OFF DETAILS

        /// <summary>
        /// Gets the tier configuration slice off detals.
        /// </summary>
        /// <returns></returns>
        public DataSet GetTierConfigSliceOffDetals()
        {
            return _tierConfigDAL.GetTierConfigSliceOffDetails();
        }
        #endregion

        #region UPDATE TIER CONFIG STATUS
        /// <summary>
        /// Updates the slice status.
        /// </summary>
        /// <param name="tierID">The tier identifier.</param>
        /// <param name="tierName">Name of the tier.</param>
        /// <param name="TierThreshold">The tier threshold.</param>
        /// <param name="autoPromote">if set to <c>true</c> [automatic promote].</param>
        /// <param name="autoDemote">if set to <c>true</c> [automatic demote].</param>
        /// <param name="InvitationOnly">if set to <c>true</c> [invitation only].</param>
        /// <param name="Visible">if set to <c>true</c> [visible].</param>
        /// <param name="SortOrder">The sort order.</param>
        /// <param name="activeFlag">if set to <c>true</c> [active flag].</param>
        /// <param name="userName">Name of the user.</param>
        /// <param name="ATITierID">The ati tier identifier.</param>
        /// <param name="BallyTierID">The bally tier identifier.</param>
        /// <param name="BallyTierID2">The bally tier i d2.</param>
        /// <param name="DiaplayExpiration">if set to <c>true</c> [diaplay expiration].</param>
        /// <param name="PrintExpirationDate">if set to <c>true</c> [print expiration date].</param>
        /// <returns></returns>
        public int UpdateSliceStatus(long tierID, string tierName, Decimal TierThreshold, bool autoPromote, bool autoDemote, bool InvitationOnly, bool Visible, int SortOrder, bool activeFlag, string userName, string ATITierID, string BallyTierID, string BallyTierID2, bool DiaplayExpiration, bool PrintExpirationDate)
        {
            return _tierConfigDAL.UpdateConfig(tierID, tierName, TierThreshold, autoPromote, autoDemote, InvitationOnly, Visible, SortOrder, activeFlag, userName, ATITierID, BallyTierID, BallyTierID2, DiaplayExpiration, PrintExpirationDate);
        }
        #endregion

        #region INSERT TIER CONFIG STATUS
        /// <summary>
        /// Inserts the tier slice details.
        /// </summary>
        /// <param name="tierID">The tier identifier.</param>
        /// <param name="tierName">Name of the tier.</param>
        /// <param name="TierThreshold">The tier threshold.</param>
        /// <param name="autoPromote">if set to <c>true</c> [automatic promote].</param>
        /// <param name="autoDemote">if set to <c>true</c> [automatic demote].</param>
        /// <param name="InvitationOnly">if set to <c>true</c> [invitation only].</param>
        /// <param name="Visible">if set to <c>true</c> [visible].</param>
        /// <param name="SortOrder">The sort order.</param>
        /// <param name="activeFlag">if set to <c>true</c> [active flag].</param>
        /// <param name="user">The user.</param>
        /// <param name="ATITierID">The ati tier identifier.</param>
        /// <param name="BallyTierID">The bally tier identifier.</param>
        /// <param name="BallyTierID2">The bally tier i d2.</param>
        /// <param name="DiaplayExpiration">if set to <c>true</c> [diaplay expiration].</param>
        /// <param name="PrintExpirationDate">if set to <c>true</c> [print expiration date].</param>
        public void InsertTierSliceDetails(long tierID, string tierName, Decimal TierThreshold, bool autoPromote, bool autoDemote, bool InvitationOnly, bool Visible, int SortOrder, bool activeFlag, string user, string ATITierID, string BallyTierID, string BallyTierID2, bool DiaplayExpiration, bool PrintExpirationDate)
        {
            _tierConfigDAL.insertTierConfig(tierID, tierName, TierThreshold, autoPromote, autoDemote, InvitationOnly, Visible, SortOrder, activeFlag, user, ATITierID, BallyTierID, BallyTierID2, DiaplayExpiration, PrintExpirationDate);
        }
        #endregion

        #region Tier BONUS Configuration

        /// <summary>
        /// Gets the tier bonuses.
        /// </summary>
        /// <param name="tierID">The tier identifier.</param>
        /// <returns></returns>
        public DataSet GetTierBonuses(long tierID)
        {
            return _tierConfigDAL.GetTierBonuses(tierID);
        }

        /// <summary>
        /// Adds the tier bonus.
        /// </summary>
        /// <param name="tierId">The tier identifier.</param>
        /// <param name="bucketTypeId">The bucket type identifier.</param>
        /// <param name="bonus">The bonus.</param>
        /// <param name="userName">Name of the user.</param>
        /// <param name="expirationDays">The expiration days.</param>
        /// <returns></returns>
        public bool AddTierBonus(int bucketViewId, long tierId,  decimal bonus, string userName, int? expirationDays = null)
        {
            return _tierConfigDAL.SaveTierBonusData(null, tierId, bonus, userName, expirationDays, (char)DBAction.INSERT, bucketViewId);
        }

        /// <summary>
        /// Updates the tier bonus data.
        /// </summary>
        /// <param name="tierBonusId">The tier bonus identifier.</param>
        /// <param name="bonus">The bonus.</param>
        /// <param name="userName">Name of the user.</param>
        /// <param name="expirationDays">The expiration days.</param>
        /// <returns></returns>
        public bool UpdateTierBonusData(int tierBonusId, decimal bonus, string userName, int? expirationDays = null)
        {
            return _tierConfigDAL.SaveTierBonusData(tierBonusId, null, bonus, userName, expirationDays, (char)DBAction.UPDATE, null);
        }



        /// <summary>
        /// Deletes the tier bonus.
        /// </summary>
        /// <param name="tierBonusId">The tier bonus identifier.</param>
        /// <param name="userName">Name of the user.</param>
        /// <returns></returns>
        public bool DeleteTierBonus(int tierBonusId, string userName)
        {
            return _tierConfigDAL.SaveTierBonusData(tierBonusId, null, null, userName, null, (char)DBAction.DELETE,null);
        }

        

        #endregion

        #region DELETE TIER CONFIG STATUS

        /// <summary>
        /// Deletes the tier slice details.
        /// </summary>
        /// <param name="tierID">The tier identifier.</param>
        /// <returns></returns>
        public int DeleteTierSliceDetails(long tierID)
        {
            return _tierConfigDAL.DeleteTierConfig(tierID);
        }

        #endregion

    }
}

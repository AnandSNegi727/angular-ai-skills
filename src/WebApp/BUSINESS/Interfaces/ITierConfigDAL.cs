using System.Data;

namespace BUSINESS.Interfaces
{
    /// <summary>
    /// 
    /// </summary>
    public interface ITierConfigDAL
    {
        /// <summary>
        /// Gets all uc x tiers.
        /// </summary>
        /// <returns></returns>
        DataSet GetAllUC_X_Tiers();

        /// <summary>
        /// Gets the tier configuration slice details.
        /// </summary>
        /// <returns></returns>
        DataSet GetTierConfigSliceDetails();

        /// <summary>
        /// Gets the tier configuration slice off details.
        /// </summary>
        /// <returns></returns>
        DataSet GetTierConfigSliceOffDetails();

        /// <summary>
        /// Updates the configuration.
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
        /// <returns></returns>
        int UpdateConfig(long tierID, string tierName, decimal TierThreshold, bool autoPromote, bool autoDemote, bool InvitationOnly, bool Visible, int SortOrder, bool activeFlag, string user, string ATITierID, string BallyTierID, string BallyTierID2, bool DiaplayExpiration, bool PrintExpirationDate);

        /// <summary>
        /// Deletes the tier configuration.
        /// </summary>
        /// <param name="tierID">The tier identifier.</param>
        /// <returns></returns>
        int DeleteTierConfig(long tierID);

        /// <summary>
        /// Inserts the tier configuration.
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
        void insertTierConfig(long tierID, string tierName, decimal TierThreshold, bool autoPromote, bool autoDemote, bool InvitationOnly, bool Visible, int SortOrder, bool activeFlag, string user, string ATITierID, string BallyTierID, string BallyTierID2, bool DiaplayExpiration, bool PrintExpirationDate);

        /// <summary>
        /// Gets the tier bonuses.
        /// </summary>
        /// <param name="tierID">The tier identifier.</param>
        /// <returns></returns>
        DataSet GetTierBonuses(long tierID);
        /// <summary>
        /// Saves the tier bonus data.
        /// </summary>
        /// <param name="tierBonusId">The tier bonus identifier.</param>
        /// <param name="tierId">The tier identifier.</param>
        /// <param name="bucketTypeId">The bucket type identifier.</param>
        /// <param name="bonus">The bonus.</param>
        /// <param name="userName">Name of the user.</param>
        /// <param name="expirationDays">The expiration days.</param>
        /// <param name="action">The action.</param>
        /// <returns></returns>
        bool SaveTierBonusData(int? tierBonusId, long? tierId, decimal? bonus, string userName, int? expirationDays = null, char action = 'I', int? bucketViewId =null);
    }
}

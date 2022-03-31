using System.Data;

namespace BUSINESS.Interfaces
{
    /// <summary>
    /// 
    /// </summary>
    public interface IDashboardTPEarningDAL
    {
        /// <summary>
        /// Gets the dash board tier point ratings tables games get by identifier.
        /// </summary>
        /// <param name="iRatingId">The i rating identifier.</param>
        /// <returns></returns>
        DataSet GetDashBoardTierPointRatingsTablesGamesGetById(long iRatingId);
        /// <summary>
        /// Gets the dash board tier point rating slot games get by identifier.
        /// </summary>
        /// <param name="iRatingId">The i rating identifier.</param>
        /// <returns></returns>
        DataSet GetDashBoardTierPointRatingSlotGamesGetById(long iRatingId);
        /// <summary>
        /// Gets the dash board rating retail get by identifier.
        /// </summary>
        /// <param name="iRatingId">The i rating identifier.</param>
        /// <returns></returns>
        DataSet GetDashBoardRatingRetailGetById(long iRatingId);

        /// <summary>
        /// Gets the dash board rating parimutuel get by identifier.
        /// </summary>
        /// <param name="iRatingId">The i rating identifier.</param>
        /// <returns></returns>
        DataSet GetDashBoardRatingParimutuelGetById(long iRatingId);
        /// <summary>
        /// Gets the dash board rating other get by identifier.
        /// </summary>
        /// <param name="iRatingId">The i rating identifier.</param>
        /// <returns></returns>
        DataSet GetDashBoardRatingOtherGetById(long iRatingId);
        /// <summary>
        /// Gets the dash board rating hotel get by identifier.
        /// </summary>
        /// <param name="iRatingId">The i rating identifier.</param>
        /// <returns></returns>
        DataSet GetDashBoardRatingHotelGetById(long iRatingId);
        void UpdatePendingEarningStatus(long pendingEarningId, char status, int userId, long propertyId, short interfaceId);

    }
}

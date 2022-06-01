using System.Data;
using BUSINESS.Interfaces;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Data;

namespace ATI.Loyalty.WebApp.Business
{
    /// <summary>
    /// 
    /// </summary>
    public class DashBoardTPEarningsManager
    {
        #region Private Variables
        /// <summary>
        /// The dashboard tp earning dal
        /// </summary>
        private readonly IDashboardTPEarningDAL _dashboardTPEarningDAL = null;

        /// <summary>
        /// The balance dal
        /// </summary>
        private readonly IBalanceDAL _balanceDAL = null;

        #endregion

        #region constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="DashBoardTPEarningsManager" /> class.
        /// </summary>
        public DashBoardTPEarningsManager()
        {
            _dashboardTPEarningDAL = new DashBoardTPEarningsDAL();
            _balanceDAL = new BalanceDAL(GlobalConstants.HALOCoreCnnString);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DashBoardTPEarningsManager" /> class.
        /// </summary>
        /// <param name="_dbop">The dbop.</param>
        public DashBoardTPEarningsManager(IDashboardTPEarningDAL _dbop, IBalanceDAL balanceDal)
        {
            _dashboardTPEarningDAL = _dbop;
            _balanceDAL = balanceDal;
        }
        #endregion

        /// <summary>
        /// Gets the dash board tier point ratings tables games get by identifier.
        /// </summary>
        /// <param name="iRatingId">The i rating identifier.</param>
        /// <returns></returns>
        public DataSet GetDashBoardTierPointRatingsTablesGamesGetById(long iRatingId)
        {
            return (_dashboardTPEarningDAL.GetDashBoardTierPointRatingsTablesGamesGetById(iRatingId));
        }
        /// <summary>
        /// Gets the dash board rating retail get by identifier.
        /// </summary>
        /// <param name="iRatingId">The i rating identifier.</param>
        /// <returns></returns>
        public DataSet GetDashBoardRatingRetailGetById(long iRatingId)
        {
            return (_dashboardTPEarningDAL.GetDashBoardRatingRetailGetById(iRatingId));
        }

        /// <summary>
        /// Gets the dash board rating hotel get by identifier.
        /// </summary>
        /// <param name="iRatingId">The i rating identifier.</param>
        /// <returns></returns>
        public DataSet GetDashBoardRatingHotelGetById(long iRatingId)
        {
            return (_dashboardTPEarningDAL.GetDashBoardRatingHotelGetById(iRatingId));
        }

        /// <summary>
        /// Gets the dash board rating parimutuel get by identifier.
        /// </summary>
        /// <param name="iRatingId">The i rating identifier.</param>
        /// <returns></returns>
        public DataSet GetDashBoardRatingParimutuelGetById(long iRatingId)
        {
            return (_dashboardTPEarningDAL.GetDashBoardRatingParimutuelGetById(iRatingId));
        }

        /// <summary>
        /// Gets the dash board rating other get by identifier.
        /// </summary>
        /// <param name="iRatingId">The i rating identifier.</param>
        /// <returns></returns>
        public DataSet GetDashBoardRatingOtherGetById(long iRatingId)
        {
            return (_dashboardTPEarningDAL.GetDashBoardRatingOtherGetById(iRatingId));
        }

        /// <summary>
        /// Gets the dash board tier point rating slot games get by identifier.
        /// </summary>
        /// <param name="iRatingId">The i rating identifier.</param>
        /// <returns></returns>
        public DataSet GetDashBoardTierPointRatingSlotGamesGetById(long iRatingId)
        {
            return (_dashboardTPEarningDAL.GetDashBoardTierPointRatingSlotGamesGetById(iRatingId));
        }

        public void UpdatePendingEarningStatus(long pendingEarningId,char status,int userId,long propertyId, short interfaceId)
        {
             _dashboardTPEarningDAL.UpdatePendingEarningStatus(pendingEarningId, status,userId,propertyId, interfaceId);
        }
    }
}

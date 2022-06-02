using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using BUSINESS.Interfaces;

namespace ATI.Loyalty.WebApp.Business
{
    /// <summary>
    /// 
    /// </summary>
    public class DashBoardTierHistoryManager
    {
        #region Private variables
        /// <summary>
        /// The dashboard tier history dal
        /// </summary>
        private readonly IDashboardTierHistoryDAL _dashboardTierHistoryDAL = null;
        #endregion

        #region constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="DashBoardTierHistoryManager" /> class.
        /// </summary>
        public DashBoardTierHistoryManager()
        {
            _dashboardTierHistoryDAL = new DashBoardTierHistoryDAL();
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="DashBoardTierHistoryManager" /> class.
        /// </summary>
        /// <param name="_dbop">The dbop.</param>
        public DashBoardTierHistoryManager(IDashboardTierHistoryDAL _dbop)
        {
            _dashboardTierHistoryDAL = _dbop;

        }
        #endregion

        #region GetTierHistoryByPlayerID
        /// <summary>
        /// Gets the tier history.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns></returns>
        public List<TierHistory> GetTierHistory(long PlayerID)
        {
            return _dashboardTierHistoryDAL.GetTierHistory(PlayerID);
        }

        #endregion
    }
}

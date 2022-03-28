using System;
using System.Collections.Generic;
using ATI.Oasis.Loyalty.Common.Data;
using ATI.Oasis.Loyalty.Common.Data.Interface;
using BUSINESS.DAL;
using BUSINESS.DAL.Interface;
using HA.HALo.Common.Shared.Entity;

namespace BUSINESS.Manager
{
    /// <summary>
    /// ExpenseRevenueManager Class
    /// </summary>
    public class ExpenseRevenueManager
    {
        #region Private Variable
        private readonly IExpenseRevenueDAL _expenseRevenue = null;
        private readonly IProfitabilityDAL _profitabilityDAL = null;
        #endregion

        #region Constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="ExpenseRevenueManager"/> class.
        /// </summary>
        public ExpenseRevenueManager()
        {
            _expenseRevenue = new ExpenseRevenueDAL();
            _profitabilityDAL = new ProfitabilityDAL();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ExpenseRevenueManager"/> class.
        /// </summary>
        /// <param name="expenseRevenue">The expense revenue.</param>
        public ExpenseRevenueManager(IExpenseRevenueDAL expenseRevenue, IProfitabilityDAL profitabilityDAL)
        {
            _expenseRevenue = expenseRevenue;
            _profitabilityDAL = profitabilityDAL;
        }
        #endregion

        #region Public Methods
        /// <summary>
        /// Get Profitability Configuration Data
        /// </summary>
        /// <returns></returns>
        public ProfitabilityConfigurationData GetProfitabilityConfigurationData()
        {
            return _expenseRevenue.GetProfitabilityConfigurationData();
        }

        /// <summary>
        /// Updates Profitability Configuration
        /// </summary>
        /// <param name="configurationData"></param>
        /// <returns></returns>
        public bool UpdateProfitabilityConfiguration(ProfitabilityConfigurationData configurationData)
        {
            return _profitabilityDAL.UpdateProfitabilityConfiguration(configurationData);
        }


        public PlayerProfitabilityData GetPlayerProfitabilityData(long playerId, string propertyIdCsv, DateTime currentPropertyDateTime, DateTime startDate, DateTime? endDate, int truncationLength, int userId, List<long> adGroupIds, bool isLinkedPlayerDetailNeeded = false)
        {
            return _expenseRevenue.GetPlayerProfitabilityData(playerId, propertyIdCsv, currentPropertyDateTime, startDate, endDate, truncationLength, userId, adGroupIds, isLinkedPlayerDetailNeeded);
        }
        #endregion
    }
}

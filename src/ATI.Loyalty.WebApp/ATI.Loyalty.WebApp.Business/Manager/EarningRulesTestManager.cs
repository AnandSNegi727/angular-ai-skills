using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Business;
using BUSINESS.Interfaces;

namespace ATI.Loyalty.WebApp.Business
{
    /// <summary>
    /// 
    /// </summary>
    public class EarningRulesTestManager
    {
        #region Private variables
        /// <summary>
        /// The earning rules test dal
        /// </summary>
        private readonly IEarningRulesTestDAL _earningRulesTestDAL = null;
        #endregion

        #region constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="EarningRulesTestManager" /> class.
        /// </summary>
        public EarningRulesTestManager()
        {
            _earningRulesTestDAL = new EarningRulesTestDAL();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="EarningRulesTestManager" /> class.
        /// </summary>
        /// <param name="_dbop">The dbop.</param>
        public EarningRulesTestManager(IEarningRulesTestDAL _dbop)
        {
            _earningRulesTestDAL = _dbop;
        }
        #endregion

        #region GetAllProperty
        /// <summary>
        /// Gets all property.
        /// </summary>
        /// <returns></returns>
        public DataSet GetAllProperty()
        {
            return _earningRulesTestDAL.GetAllProperty();
        }
        #endregion

        #region GetAllGameTypes
        /// <summary>
        /// Gets all game types.
        /// </summary>
        /// <returns></returns>
        public DataSet GetAllGameTypes()
        {
            return _earningRulesTestDAL.GetAllGameTypes();
        }
        #endregion

        #region GetAllRateTypes
        /// <summary>
        /// Gets all rate types.
        /// </summary>
        /// <returns></returns>
        public DataSet GetAllRateTypes()
        {
            return _earningRulesTestDAL.GetAllRateTypes();
        }
        #endregion

        #region InsertEarningRules()
        /// <summary>
        /// Inserts the earning rules.
        /// </summary>
        /// <param name="objEarningRuleInfo">The object earning rule information.</param>
        public void InsertEarningRules(EarningRuleInfo objEarningRuleInfo)
        {
            _earningRulesTestDAL.InsertEarningRules(objEarningRuleInfo);
        }

        #endregion

    }
}

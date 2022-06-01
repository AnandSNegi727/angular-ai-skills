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
    public class EarningRulesBucketManager
    {
        #region private variables
        /// <summary>
        /// The earning rules bucket dal
        /// </summary>
        private readonly IEarningRulesBucketDAL _earningRulesBucketDAL = null;
        #endregion

        #region constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="EarningRulesBucketManager" /> class.
        /// </summary>
        public EarningRulesBucketManager()
        {
            _earningRulesBucketDAL = new EarningRulesBucketDAL();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="EarningRulesBucketManager" /> class.
        /// </summary>
        /// <param name="_dbop">The dbop.</param>
        public EarningRulesBucketManager(IEarningRulesBucketDAL _dbop)
        {
            _earningRulesBucketDAL = _dbop;
        }
        #endregion

        #region 
        /// <summary>
        /// Gets the earning rules.
        /// </summary>
        /// <returns></returns>
        public DataSet GetEarningRules()
        {
            //EarningRulesBucketDAL objEarningRuleDAL = new EarningRulesBucketDAL();
            return _earningRulesBucketDAL.GetEarningRules();
        }

        /// <summary>
        /// Gets the specific earning rules.
        /// </summary>
        /// <param name="lEarningRuleId">The l earning rule identifier.</param>
        /// <returns></returns>
        public DataSet GetSpecificEarningRules(long lEarningRuleId)
        {
            EarningRulesBucketDAL objEarningRuleDAL = new EarningRulesBucketDAL();
            return objEarningRuleDAL.GetSpecificEarningRules(lEarningRuleId);
        }
        /// <summary>
        /// Deletes the earning rules.
        /// </summary>
        /// <param name="lEarningRuleId">The l earning rule identifier.</param>
        /// <returns></returns>
        public int DeleteEarningRules(long lEarningRuleId)
        {
            EarningRulesBucketDAL objEarningRuleDAL = new EarningRulesBucketDAL();
            return objEarningRuleDAL.DeleteEarningRules(lEarningRuleId);

        }
        #endregion
    }
}

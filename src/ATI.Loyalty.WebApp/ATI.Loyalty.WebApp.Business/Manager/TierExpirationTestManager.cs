using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using ATI.Loyalty.WebApp.Entity;
using BUSINESS.Interfaces;

namespace ATI.Loyalty.WebApp.Business
{
    public class TierExpirationTestManager
    {
        private readonly ITierExpirationTestDAL objTierExpirationTestDAL = null;

        #region Constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="TierExpirationTestManager"/> class.
        /// </summary>
        public TierExpirationTestManager()
        {
            objTierExpirationTestDAL = new TierExpirationTestDAL();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TierExpirationTestManager"/> class.
        /// </summary>
        /// <param name="_dbop">The dbop.</param>
        public TierExpirationTestManager(ITierExpirationTestDAL _dbop)
        {
            objTierExpirationTestDAL = _dbop;
        }

        #endregion
        #region Insert Tier ExpirationRules After Validation
        /// <summary>
        /// Inserts the tier expiration rules.
        /// </summary>
        /// <param name="objTierExpirationRuleInfo">The object tier expiration rule information.</param>
        /// <returns></returns>
        public bool InsertTierExpirationRules(TierExpirationRuleInfo objTierExpirationRuleInfo)
        {
            return objTierExpirationTestDAL.InsertTierExpirationRules(objTierExpirationRuleInfo);
        }

        #endregion
    }
}

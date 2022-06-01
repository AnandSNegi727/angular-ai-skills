using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Business;
using BUSINESS.Interfaces;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Entity;

namespace ATI.Loyalty.WebApp.Business
{
    public class ExpirationRuleTestManager
    {
        /// <summary>
        /// The object expiration rule test dal
        /// </summary>
        private readonly IExpirationRuleTestDAL objExpirationRuleTestDAL = null;

        #region Constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="ExpirationRuleTestManager"/> class.
        /// </summary>
        public ExpirationRuleTestManager()
        {
            objExpirationRuleTestDAL = new ExpirationRuleTestDAL();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ExpirationRuleTestManager"/> class.
        /// </summary>
        /// <param name="_dbop">The dbop.</param>
        public ExpirationRuleTestManager(IExpirationRuleTestDAL _dbop)
        {
            objExpirationRuleTestDAL = _dbop;
        } 
        #endregion

        #region Insert ExpirationRules After Validation
        public void InsertExpirationRules(ExpirationRuleInfo objExpirationRuleInfo)
        {
            objExpirationRuleTestDAL.InsertExpirationRules(objExpirationRuleInfo);
        }

        #endregion

        #region To get the expiration date
        public DataSet GetExpirationDate(Int64 TimePeriod, Int64 ScheduleTimePeriodValue, Int64 ScheduleStartTime, bool BeginFlag, bool MiddleFlag, bool EndFlag, bool SkipSunday, bool SkipMonday, bool SkipTuesday, bool SkipWednesday, bool SkipThursday, bool SkipFriday, bool SkipSaturday)
        {
            return objExpirationRuleTestDAL.GetExpirationDate(TimePeriod, ScheduleTimePeriodValue, ScheduleStartTime, BeginFlag, MiddleFlag, EndFlag, SkipSunday, SkipMonday, SkipTuesday, SkipWednesday, SkipThursday, SkipFriday, SkipSaturday);
        }
        #endregion

    }
}

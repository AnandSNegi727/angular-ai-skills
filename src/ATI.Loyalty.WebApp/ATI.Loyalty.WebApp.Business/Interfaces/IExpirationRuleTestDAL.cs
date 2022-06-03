using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.WebApp.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace BUSINESS.Interfaces
{
    public interface IExpirationRuleTestDAL
    {
        /// <summary>
        /// Inserts the expiration rules.
        /// </summary>
        /// <param name="objExpirationRuleInfo">The object expiration rule information.</param>
        void InsertExpirationRules(ExpirationRuleInfo objExpirationRuleInfo);
        /// <summary>
        /// Gets the expiration date.
        /// </summary>
        /// <param name="iTimePeriod">The i time period.</param>
        /// <param name="ScheduleTimePeriodValue">The schedule time period value.</param>
        /// <param name="ScheduleStartTime">The schedule start time.</param>
        /// <param name="BeginFlag">if set to <c>true</c> [begin flag].</param>
        /// <param name="MiddleFlag">if set to <c>true</c> [middle flag].</param>
        /// <param name="EndFlag">if set to <c>true</c> [end flag].</param>
        /// <param name="SkipSunday">if set to <c>true</c> [skip sunday].</param>
        /// <param name="SkipMonday">if set to <c>true</c> [skip monday].</param>
        /// <param name="SkipTuesday">if set to <c>true</c> [skip tuesday].</param>
        /// <param name="SkipWednesday">if set to <c>true</c> [skip wednesday].</param>
        /// <param name="SkipThursday">if set to <c>true</c> [skip thursday].</param>
        /// <param name="SkipFriday">if set to <c>true</c> [skip friday].</param>
        /// <param name="SkipSaturday">if set to <c>true</c> [skip saturday].</param>
        /// <returns></returns>
        DataSet GetExpirationDate(Int64 iTimePeriod, Int64 ScheduleTimePeriodValue, Int64 ScheduleStartTime, bool BeginFlag, bool MiddleFlag, bool EndFlag, bool SkipSunday,
           bool SkipMonday, bool SkipTuesday, bool SkipWednesday, bool SkipThursday, bool SkipFriday, bool SkipSaturday);

    }
}

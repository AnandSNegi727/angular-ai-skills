using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data.Common;
using ATI.Loyalty.WebApp.Entity;
using BUSINESS.Interfaces;

namespace ATI.Loyalty.WebApp.Business
{
    public class TierExpirationTestDAL: ITierExpirationTestDAL
    {
        #region Method To Insert Tier Expiration Rules
        /// <summary>
        /// Inserts the tier expiration rules.
        /// </summary>
        /// <param name="objTierExpirationRuleInfo">The object tier expiration rule information.</param>
        /// <returns></returns>
        public bool InsertTierExpirationRules(TierExpirationRuleInfo objTierExpirationRuleInfo)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = null;

            dbCommand = db.GetStoredProcCommand("USP_UC_X_TierExpirationRule_Ins");
            try
            {

                if (objTierExpirationRuleInfo.TierExpirationRuleID != 0)
                    db.AddInParameter(dbCommand, "@TierExpirationRuleID", DbType.Int64, objTierExpirationRuleInfo.TierExpirationRuleID);
                db.AddInParameter(dbCommand, "@ExpirationRuleName", DbType.String, objTierExpirationRuleInfo.ExpirationRuleName);
                db.AddInParameter(dbCommand, "@ExpirationRuleDesc", DbType.String, objTierExpirationRuleInfo.ExpirationRuleDesc);
                if (objTierExpirationRuleInfo.ExpireMethodID != 0)
                    db.AddInParameter(dbCommand, "@ExpireMethodID", DbType.Int64, objTierExpirationRuleInfo.ExpireMethodID);
                if (objTierExpirationRuleInfo.RangeTimePeriodID != 0)
                    db.AddInParameter(dbCommand, "@RangeTimePeriodID", DbType.Int64, objTierExpirationRuleInfo.RangeTimePeriodID);

                db.AddInParameter(dbCommand, "@RangeTimePeriodValue", DbType.Int64, objTierExpirationRuleInfo.RangeTimePeriodValue);
                if (objTierExpirationRuleInfo.FrequencyTimePeriodID != 0)
                    db.AddInParameter(dbCommand, "@FrequencyTimePeriodID", DbType.Int64, objTierExpirationRuleInfo.FrequencyTimePeriodID);

                db.AddInParameter(dbCommand, "@FrequencyTimePeriodValue", DbType.Int64, objTierExpirationRuleInfo.FrequencyTimePeriodValue);
                if (objTierExpirationRuleInfo.ScheduleTimePeriodID != 0)
                    db.AddInParameter(dbCommand, "@ScheduleTimePeriodID", DbType.Int64, objTierExpirationRuleInfo.ScheduleTimePeriodID);


                db.AddInParameter(dbCommand, "@ScheduleTimePeriodValue", DbType.Int64, objTierExpirationRuleInfo.ScheduleTimePeriodValue);

                db.AddInParameter(dbCommand, "@ScheduleStartTime", DbType.Int64, objTierExpirationRuleInfo.ScheduleStartTime);

                db.AddInParameter(dbCommand, "@SkipMonday", DbType.Boolean, objTierExpirationRuleInfo.SkipMonday);


                db.AddInParameter(dbCommand, "@SkipTuesday", DbType.Boolean, objTierExpirationRuleInfo.SkipTuesday);
                db.AddInParameter(dbCommand, "@SkipWednesday", DbType.Boolean, objTierExpirationRuleInfo.SkipWednesday);
                db.AddInParameter(dbCommand, "@SkipThursday", DbType.Boolean, objTierExpirationRuleInfo.SkipThursday);
                db.AddInParameter(dbCommand, "@SkipFriday", DbType.Boolean, objTierExpirationRuleInfo.SkipFriday);
                db.AddInParameter(dbCommand, "@SkipSaturday", DbType.Boolean, objTierExpirationRuleInfo.SkipSaturday);
                db.AddInParameter(dbCommand, "@SkipSunday", DbType.Boolean, objTierExpirationRuleInfo.SkipSunday);
                db.AddInParameter(dbCommand, "@PlayerInactivity", DbType.Boolean, objTierExpirationRuleInfo.PlayerInactivity);
                if (objTierExpirationRuleInfo.PlayerInactivityPeriodID != 0)
                    db.AddInParameter(dbCommand, "@PlayerInactivityPeriodID", DbType.Int64, objTierExpirationRuleInfo.PlayerInactivityPeriodID);
                db.AddInParameter(dbCommand, "@PlayerInactivityPeriodValue", DbType.Int64, objTierExpirationRuleInfo.PlayerInactivityPeriodValue);

                db.AddInParameter(dbCommand, "@Active", DbType.Boolean, objTierExpirationRuleInfo.Active);
                db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, objTierExpirationRuleInfo.CreatedBy);
                db.AddInParameter(dbCommand, "@ExBegining", DbType.Boolean, objTierExpirationRuleInfo.ExBeginning);
                db.AddInParameter(dbCommand, "@ExMiddle", DbType.Boolean, objTierExpirationRuleInfo.ExMiddle);
                db.AddInParameter(dbCommand, "@ExEnd", DbType.Boolean, objTierExpirationRuleInfo.ExEnd);
                //db.AddInParameter(dbCommand, "@ScheduleStartDate", DbType.DateTime, objTierExpirationRuleInfo.ScheduleStartDate);
                int iret = 0;
                iret = db.ExecuteNonQuery(dbCommand);
                if (iret >= 0)
                    return true;
                else
                    return false;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertTierExpirationRules", "TierExpirationTestDAL", ex.Message);
                return false;
            }
        }
        #endregion
    }
}
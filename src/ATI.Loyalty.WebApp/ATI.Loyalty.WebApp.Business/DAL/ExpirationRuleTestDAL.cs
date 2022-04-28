using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data.Common;
using HA.HALo.WebApp.Entity;
using HA.HALo.WebApp.Business;
using System.Data;
using BUSINESS.Interfaces;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Entity;

namespace HA.HALo.WebApp.Business
{
    public class ExpirationRuleTestDAL: IExpirationRuleTestDAL
    {
        #region Method To Insert Earning Rules
        /// <summary>
        /// Inserts the expiration rules.
        /// </summary>
        /// <param name="objExpirationRuleInfo">The object expiration rule information.</param>
        public void InsertExpirationRules(ExpirationRuleInfo objExpirationRuleInfo)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            int ret = 0;

            string strRuleTranscationids = string.Empty;


            dbCommand = db.GetStoredProcCommand("USP_UC_X_ExpirationRule_Ins");
            try
            {
                List<ExpirationRuleTransactionTypeInfo> lstRuleTransactionInfo = objExpirationRuleInfo.ExpirationRuleTransactionTypeInfo;


                if (objExpirationRuleInfo.ExpirationRuleID != 0)
                    db.AddInParameter(dbCommand, "@ExpirationRuleID", DbType.Int64, objExpirationRuleInfo.ExpirationRuleID);
                db.AddInParameter(dbCommand, "@ExpirationRuleName", DbType.String, objExpirationRuleInfo.ExpirationRuleName);
                db.AddInParameter(dbCommand, "@ExpirationRuleDesc", DbType.String, objExpirationRuleInfo.ExpirationRuleDesc);
                db.AddInParameter(dbCommand, "@ExpireMethodID", DbType.Int64, objExpirationRuleInfo.ExpireMethodID);
                db.AddInParameter(dbCommand, "@Active", DbType.Boolean, objExpirationRuleInfo.Active);
                db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, objExpirationRuleInfo.CreatedBy);
                db.AddInParameter(dbCommand, "@BucketID", DbType.Int64, objExpirationRuleInfo.BucketID);
                db.AddInParameter(dbCommand, "@RangeTimePeriodID", DbType.Int64, objExpirationRuleInfo.RangeTimePeriodID);

                db.AddInParameter(dbCommand, "@RangeTimePeriodValue", DbType.Int64, objExpirationRuleInfo.RangeTimePeriodValue);

                db.AddInParameter(dbCommand, "@FrequencyTimePeriodID", DbType.Int64, objExpirationRuleInfo.FrequencyTimePeriodID);

                db.AddInParameter(dbCommand, "@FrequencyTimePeriodValue", DbType.Int64, objExpirationRuleInfo.FrequencyTimePeriodValue);

                db.AddInParameter(dbCommand, "@ScheduleTimePeriodID", DbType.Int64, objExpirationRuleInfo.ScheduleTimePeriodID);


                db.AddInParameter(dbCommand, "@ScheduleTimePeriodValue", DbType.Int64, objExpirationRuleInfo.ScheduleTimePeriodValue);

                db.AddInParameter(dbCommand, "@ScheduleStartTime", DbType.Int64, objExpirationRuleInfo.ScheduleStartTime);

                db.AddInParameter(dbCommand, "@SkipMonday", DbType.Boolean, objExpirationRuleInfo.SkipMonday);


                db.AddInParameter(dbCommand, "@SkipTuesday", DbType.Boolean, objExpirationRuleInfo.SkipTuesday);
                db.AddInParameter(dbCommand, "@SkipWednesday", DbType.Boolean, objExpirationRuleInfo.SkipWednesday);
                db.AddInParameter(dbCommand, "@SkipThursday", DbType.Boolean, objExpirationRuleInfo.SkipThursday);
                db.AddInParameter(dbCommand, "@SkipFriday", DbType.Boolean, objExpirationRuleInfo.SkipFriday);
                db.AddInParameter(dbCommand, "@SkipSaturday", DbType.Boolean, objExpirationRuleInfo.SkipSaturday);
                db.AddInParameter(dbCommand, "@SkipSunday", DbType.Boolean, objExpirationRuleInfo.SkipSunday);
                db.AddInParameter(dbCommand, "@PlayerInactivity", DbType.Boolean, objExpirationRuleInfo.PlayerInactivity);
                db.AddInParameter(dbCommand, "@PlayerInactivityPeriodID", DbType.Int64, objExpirationRuleInfo.PlayerInactivityPeriodID);
                db.AddInParameter(dbCommand, "@PlayerInactivityPeriodValue", DbType.Int64, objExpirationRuleInfo.PlayerInactivityPeriodValue);

                if (lstRuleTransactionInfo != null)
                {
                    for (int i = 0; i < objExpirationRuleInfo.ExpirationRuleTransactionTypeInfo.Count; i++)
                    {
                        strRuleTranscationids = strRuleTranscationids + lstRuleTransactionInfo[i].TransactionTypeID + ',';
                    }
                }

                if (!string.IsNullOrEmpty(strRuleTranscationids))
                    db.AddInParameter(dbCommand, "@TransactionTypeID", DbType.String, strRuleTranscationids.Remove(strRuleTranscationids.Length - 1));



                ret = db.ExecuteNonQuery(dbCommand);


            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertExpirationRules", "ExpirationRuleTestDAL", ex.Message);
            }
        }
        /// <summary>
        /// Function to Retrieve the Expration Date From the DataBase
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
        public DataSet GetExpirationDate(Int64 iTimePeriod, Int64 ScheduleTimePeriodValue, Int64 ScheduleStartTime, bool BeginFlag, bool MiddleFlag, bool EndFlag, bool SkipSunday, 
            bool SkipMonday, bool SkipTuesday, bool SkipWednesday, bool SkipThursday, bool SkipFriday, bool SkipSaturday)
        {
            DataSet dsExpiration = new DataSet();

            try
            {

                DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
                DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_ExpirationRule_CalNext");
                db.AddInParameter(dbCommand, "@TimePeriod", DbType.Int64, iTimePeriod);
                db.AddInParameter(dbCommand, "@ScheduleTimePeriodValue", DbType.Int64, ScheduleTimePeriodValue);
                db.AddInParameter(dbCommand, "@ScheduleStartTime", DbType.Int64, ScheduleStartTime);
                db.AddInParameter(dbCommand, "@BeginFlag", DbType.Boolean, BeginFlag);
                db.AddInParameter(dbCommand, "@MiddleFlag", DbType.Boolean, MiddleFlag);
                db.AddInParameter(dbCommand, "@EndFlag", DbType.Boolean, MiddleFlag);
                db.AddInParameter(dbCommand, "@SkipSunday", DbType.Boolean, SkipSunday);
                db.AddInParameter(dbCommand, "@SkipMonday", DbType.Boolean, SkipMonday);
                db.AddInParameter(dbCommand, "@SkipTuesday", DbType.Boolean, SkipTuesday);
                db.AddInParameter(dbCommand, "@SkipWednesday", DbType.Boolean, SkipWednesday);
                db.AddInParameter(dbCommand, "@SkipThursday", DbType.Boolean, SkipThursday);
                db.AddInParameter(dbCommand, "@SkipFriday", DbType.Boolean, SkipFriday);
                db.AddInParameter(dbCommand, "@SkipSaturday", DbType.Boolean, SkipSaturday);

                dsExpiration = db.ExecuteDataSet(dbCommand);
                return dsExpiration;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetExpirationDate", "ExpirationRuleTestDAL", ex.Message);

            }
            return dsExpiration;
        }
        #endregion
    }
}

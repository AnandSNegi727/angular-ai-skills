using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data.Common;
using BUSINESS.Interfaces;
using Entity;
using HA.HALo.WebApp.Entity;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Entity;
using System.Data.SqlClient;
using System.Web.Configuration;
using System.Transactions;

namespace HA.HALo.WebApp.Business
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="BUSINESS.Interfaces.IExpirationRuleBucketDAL" />
    public class ExpirationRulesBucketDAL: IExpirationRuleBucketDAL
    {
        #region "Member Variables"
        private const string INSERT_PROMO_EXPIRATION_RULES = "usp_UC_X_PromoExpirationRule_Ins";
        private const string EXPIRATION_RULE_ID_PARAM = "@ExpirationRuleID";
        private const string EXPIRATION_RULE_NAME_PARAM = "@ExpirationRuleName";
        private const string EXPIRATION_RULE_DESC_PARAM = "@ExpirationRuleDesc";
        private const string ACTIVE_PARAM = "@Active";
        private const string CREATED_BY_PARAM = "@CreatedBy";
        private const string RANGE_TIME_PERIOD_VALUE_PARAM = "@RangeTimePeriodValue";
        private const string OUTPUT_PARAM = "@Output";
        private const string TRANSACTION_TYPE_ID_PARAM = "@TransactionTypeID";
        private const string INSERT_EXPIRATION_METHOD_NAME = "InsertExpirationRules";
        private const string EXPIRATION_DAL = "ExpirationRulesBucketDAL";
        #endregion

        #region GET

        /// <summary>
        /// Function to return the ExpirationRule Details
        /// </summary>
        /// <returns>
        /// DataSet
        /// </returns>
        public DataSet GetExpirationRules()
        {
            DataSet dsExpirationRules = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_BalanceExpirationRules_sel");

            dsExpirationRules = db.ExecuteDataSet(dbCommand);

            return dsExpirationRules;

        }

        public DataSet GetExpirationSchedule(long balanceExpirationRuleId)
        {
            DataSet dsSchedules = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);         
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_ExpirationSchedules_sel");
            db.AddInParameter(dbCommand, "@BalanceExpirationRuleID", DbType.Int16, balanceExpirationRuleId);
            dsSchedules = db.ExecuteDataSet(dbCommand);
            return dsSchedules;
        }

        public short InsertExpirationRule(Ati.Buckets.Models.BO.ExpirationRule expirationRule, int userId, long menuId, bool IsUpdate)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            int ret = 0;
            dbCommand = db.GetStoredProcCommand("usp_BalanceExpirationRules_mrg");
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    db.AddInParameter(dbCommand, "@BalanceExpirationRuleName", DbType.String, expirationRule.BalanceExpirationRuleName);
                    db.AddInParameter(dbCommand, "@IsActive", DbType.Boolean, expirationRule.IsActive);
                    db.AddInParameter(dbCommand, "@ExpirationRuleTypeID", DbType.Byte, expirationRule.ExpirationRuleTypeId);
                    db.AddInParameter(dbCommand, "@BucketViewID", DbType.Int16, expirationRule.BucketViewId);
                    db.AddInParameter(dbCommand, "@Value", DbType.String, expirationRule.Value);                 
                    db.AddInParameter(dbCommand, "@TimePeriodID", DbType.Int64, expirationRule.TimePeriodId != 0 ? expirationRule.TimePeriodId : null);           
                    db.AddInParameter(dbCommand, "@UserId", DbType.Int32, userId);
                    db.AddInParameter(dbCommand, "@MenuId", DbType.Int64, menuId);
                    if (IsUpdate)
                    {
                        db.AddInParameter(dbCommand, "@BalanceExpirationRuleID", DbType.Int16, expirationRule.BalanceExpirationRuleId);

                    }                        
                    else
                    {
                        db.AddOutParameter(dbCommand, "@BalanceExpirationRuleID", DbType.Int16, 1);
                    }
                       

                    ret = db.ExecuteNonQuery(dbCommand);
                    string output = db.GetParameterValue(dbCommand, "@BalanceExpirationRuleID").ToString();
                    scope.Complete();
                    return Convert.ToInt16(output);
                }
                
            }
            catch (SqlException ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertExpirationRule", EXPIRATION_DAL, ex.Message);
                if(ex.Number.Equals(90048))
                {
                    return -100;
                }
                return 0;
            }
            catch(Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertExpirationRule", EXPIRATION_DAL, ex.Message);
                return 0;
            }
        }

        public long InsertExpirationSchedule(Ati.Buckets.Models.BO.ExpirationSchedule expirationSchedule, int userId, long menuId, bool IsUpdate)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            int ret = 0;
            dbCommand = db.GetStoredProcCommand("usp_ExpirationSchedules_mrg");
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    db.AddInParameter(dbCommand, "@BalanceExpirationRuleID", DbType.Int16, expirationSchedule.BalanceExpirationRuleId);
                    db.AddInParameter(dbCommand, "@ScheduleTypeID", DbType.String, expirationSchedule.ScheduleTypeID);
                    db.AddInParameter(dbCommand, "@ScheduleDate", DbType.DateTime, expirationSchedule.ScheduleDate != DateTime.MinValue ? expirationSchedule.ScheduleDate : null);
                    db.AddInParameter(dbCommand, "@ScheduleTime", DbType.Time,(DateTime.Now.Date + expirationSchedule.ScheduleTime));
                    db.AddInParameter(dbCommand, "@Value", DbType.String, expirationSchedule.Value);
                    db.AddInParameter(dbCommand, "@ScheduleMonth", DbType.Int64, expirationSchedule.ScheduleMonth != 0  ? expirationSchedule.ScheduleMonth : null);
                    db.AddInParameter(dbCommand, "@Frequency", DbType.Int32, expirationSchedule.Frequency);
                    db.AddInParameter(dbCommand, "@UserId", DbType.Int32, userId);
                    db.AddInParameter(dbCommand, "@MenuId", DbType.Int64, menuId);
                    if(IsUpdate)
                    {
                        db.AddInParameter(dbCommand, "@ExpirationScheduleID", DbType.Int64,  expirationSchedule.ExpirationScheduleId );
                    }
                    else
                    {
                        db.AddOutParameter(dbCommand, "@ExpirationScheduleID", DbType.Int64, 1);
                    }
                    

                    ret = db.ExecuteNonQuery(dbCommand);
                    string output = db.GetParameterValue(dbCommand, "@ExpirationScheduleID").ToString();
                    scope.Complete();
                    return Convert.ToInt16(output);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertExpirationSchedule", EXPIRATION_DAL, ex.Message);
                return 0;
            }
        }

        /// <summary>
        /// Gets the expiration method.
        /// </summary>
        /// <returns></returns>
        public DataSet GetExpirationMethod()
        {
            DataSet dsExpirationMethods = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_ExpireMethod_Get");
            dsExpirationMethods = db.ExecuteDataSet(dbCommand);

            return dsExpirationMethods;

        }

        /// <summary>
        /// Gets the specific expiration rules.
        /// </summary>
        /// <param name="lExpirationRuleId">The l expiration rule identifier.</param>
        /// <returns></returns>
        public DataSet GetSpecificExpirationRules(long lExpirationRuleId)
        {
            DataSet dsExpirationRules = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_ExpirationRule_Get");
            db.AddInParameter(dbCommand, "@ExpirationRuleID", DbType.Int64, lExpirationRuleId);
            dsExpirationRules = db.ExecuteDataSet(dbCommand);

            return dsExpirationRules;

        }
        /// <summary>
        /// Gets the expiration rule transaction types.
        /// </summary>
        /// <param name="l_ExpirationRuleId">The l expiration rule identifier.</param>
        /// <returns></returns>
        public IDataReader GetExpirationRuleTransactionTypes(long l_ExpirationRuleId)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_ExpirationRuleTransactionTypeXRef_Get");
            db.AddInParameter(dbCommand, "@ExpirationRuleID", DbType.Int64, l_ExpirationRuleId);
            try
            {
                return db.ExecuteReader(dbCommand);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }       

        /// <summary>
        /// Inserts the expiration rules.
        /// </summary>
        /// <param name="expirationRule">The object expiration rule information.</param>
        /// <returns></returns>
        public long InsertExpirationRules(ExpirationRuleInfo expirationRule)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            int ret = 0;
            string transactionTypes = string.Empty;
            dbCommand = db.GetStoredProcCommand(INSERT_PROMO_EXPIRATION_RULES);
            try
            {

                if (expirationRule.ExpirationRuleID != 0)
                    db.AddInParameter(dbCommand, EXPIRATION_RULE_ID_PARAM, DbType.Int64, expirationRule.ExpirationRuleID);
                db.AddInParameter(dbCommand, EXPIRATION_RULE_NAME_PARAM, DbType.String, expirationRule.ExpirationRuleName);
                db.AddInParameter(dbCommand, EXPIRATION_RULE_DESC_PARAM, DbType.String, expirationRule.ExpirationRuleDesc);
                db.AddInParameter(dbCommand, ACTIVE_PARAM, DbType.Boolean, expirationRule.Active);
                db.AddInParameter(dbCommand, CREATED_BY_PARAM, DbType.String, expirationRule.CreatedBy);
                db.AddInParameter(dbCommand, RANGE_TIME_PERIOD_VALUE_PARAM, DbType.Int64, expirationRule.RangeTimePeriodValue);
                db.AddOutParameter(dbCommand, OUTPUT_PARAM, DbType.Int64, 1);

                List<ExpirationRuleTransactionTypeInfo> lstRuleTransactionInfo = expirationRule.ExpirationRuleTransactionTypeInfo;
                if (lstRuleTransactionInfo != null)
                {
                    for (int i = 0; i < expirationRule.ExpirationRuleTransactionTypeInfo.Count; i++)
                    {
                        transactionTypes = transactionTypes + lstRuleTransactionInfo[i].TransactionTypeID + ',';
                    }
                }

                if (!string.IsNullOrEmpty(transactionTypes))
                    db.AddInParameter(dbCommand, TRANSACTION_TYPE_ID_PARAM, DbType.String, transactionTypes.Remove(transactionTypes.Length - 1));

                ret = db.ExecuteNonQuery(dbCommand);
                string output = db.GetParameterValue(dbCommand, OUTPUT_PARAM).ToString();
                return Convert.ToInt64(output);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(INSERT_EXPIRATION_METHOD_NAME, EXPIRATION_DAL, ex.Message);
                return 0;
            }
        }
        public long InsertExpirationTVP(List<ExpirationRuleInfo> expirationRuleList, long userId)
        {
            using (TransactionScope scope = new TransactionScope())
            {
                try
                {
                    string strConnectionString = WebConfigurationManager.ConnectionStrings[GlobalConstants.HALOCoreCnnString].ConnectionString;

                    using (var objSqlCon = new SqlConnection(strConnectionString))
                    {
                        DataTable tvpDatatable = new DataTable();
                        tvpDatatable.Columns.Add("ExpirationRuleID", typeof(short));
                        tvpDatatable.Columns.Add("ExpireTimePeriodInDays", typeof(short));
                        tvpDatatable.Columns.Add("TransactionType", typeof(string));
                        foreach (var expirationRule in expirationRuleList)
                        {
                            tvpDatatable.Rows.Add(expirationRule.ExpirationRuleID, expirationRule.RangeTimePeriodValue, expirationRule.ExpirationRuleTransactionTypeInfo[0].TransactionTypeName);
                        }

                        SqlCommand sqlCommand = new SqlCommand("dbo.usp_ExpirationRules_mrg", objSqlCon);
                        sqlCommand.CommandType = CommandType.StoredProcedure;
                        SqlParameter tvpParam = sqlCommand.Parameters.AddWithValue("@ExpirationRules", tvpDatatable);
                        tvpParam.SqlDbType = SqlDbType.Structured;

                        SqlParameter param1 = new SqlParameter();
                        param1.ParameterName = "@UserId";
                        param1.Value = userId;

                        sqlCommand.Parameters.Add(param1);

                        if (objSqlCon.State != ConnectionState.Open)
                            objSqlCon.Open();
                        sqlCommand.ExecuteNonQuery();
                        scope.Complete();
                        return 1;

                    }
                }
                catch (Exception ex)
                {
                    ErrorLoggerDAL.ErrorLog(INSERT_EXPIRATION_METHOD_NAME, EXPIRATION_DAL, ex.Message);
                    scope.Complete();
                    return 0;
                }
            }
        }

        /// <summary>
        /// Gets the seed bucket ranges.
        /// </summary>
        /// <param name="expirationRuleId">The expiration rule identifier.</param>
        /// <returns></returns>
        public IDataReader GetSeedBuckeRanges(Int16 expirationRuleId)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("usp_BucketSeedingRules_sel");
            db.AddInParameter(dbCommand, "@BalanceExpirationRuleID", DbType.Int16, expirationRuleId);
            try
            {
                return db.ExecuteReader(dbCommand);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public Int16 InsertExpirationBucketSeeding(Ati.Buckets.Models.BO.ExpirationBucketSeeding expirationBucketSeeding, int userId, long menuId, bool IsUpdate)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = null;
            int ret = 0;
            dbCommand = db.GetStoredProcCommand("usp_BucketSeeding_mrg");
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    db.AddInParameter(dbCommand, "@BalanceExpirationRuleID", DbType.Int16, expirationBucketSeeding.BalanceExpirationRuleID);
                    db.AddInParameter(dbCommand, "@BucketSeedingTypeID", DbType.Byte, expirationBucketSeeding.BucketSeedingTypeID);
                    db.AddInParameter(dbCommand, "@RecalculateTier", DbType.Boolean, expirationBucketSeeding.RecalculateTier);
                    db.AddInParameter(dbCommand, "@UserId", DbType.Int32, userId);
                    db.AddInParameter(dbCommand, "@MenuId", DbType.Int64, menuId);
                    if (IsUpdate)
                    {
                        db.AddInParameter(dbCommand, "@BucketSeedingID", DbType.Int16, expirationBucketSeeding.BucketSeedingID);
                    }
                    else
                    {
                        db.AddOutParameter(dbCommand, "@BucketSeedingID", DbType.Int64, 1);
                    }
                    ret = db.ExecuteNonQuery(dbCommand);
                    string output = db.GetParameterValue(dbCommand, "@BucketSeedingID").ToString();
                    scope.Complete();
                    return Convert.ToInt16(output);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertExpirationBucketSeeding", EXPIRATION_DAL, ex.Message);
                return 0;
            }
        }
        public Int16 InsertExpirationConfigRange(Ati.Buckets.Models.BO.ExpirationBucketSeeding expirationBucketSeeding, int userId, long menuId, bool IsUpdate)
        {
            Int64? tierID=null;
            using (TransactionScope scope = new TransactionScope())
            {
                try
                {
                    string strConnectionString = WebConfigurationManager.ConnectionStrings[GlobalConstants.HALOCoreCnnString].ConnectionString;

                    using (var objSqlCon = new SqlConnection(strConnectionString))
                    {     
                        DataTable tvpDatatable = new DataTable();
                        tvpDatatable.Columns.Add("TypeID", typeof(short));
                        tvpDatatable.Columns.Add("TierID", typeof(long));
                        tvpDatatable.Columns.Add("MinValue", typeof(int));
                        tvpDatatable.Columns.Add("MaxValue", typeof(int));
                        tvpDatatable.Columns.Add("Criteria", typeof(string));
                        tvpDatatable.Columns.Add("Value", typeof(decimal));
                        tvpDatatable.Columns.Add("CarryOverValue", typeof(int));
                        foreach (var range in expirationBucketSeeding.ConfigureExpirationRange)
                        {
                            tierID = range.TierID;
                            if (range.TierID == 0)
                                tierID = null;

                            tvpDatatable.Rows.Add(range.TypeID, tierID, range.MinValue, range.MaxValue, range.Criteria, range.Value, range.CarryOverValue);
                        }

                        SqlCommand sqlCommand = new SqlCommand("dbo.usp_BucketSeedingRules_mrg", objSqlCon);
                        sqlCommand.CommandType = CommandType.StoredProcedure;
                        SqlParameter tvpParam = sqlCommand.Parameters.AddWithValue("@BucketSeedingRules", tvpDatatable);
                        tvpParam.SqlDbType = SqlDbType.Structured;

                        SqlParameter sqlParamBalanceExpirationRuleID = new SqlParameter();
                        sqlParamBalanceExpirationRuleID.ParameterName = "@BalanceExpirationRuleID";
                        sqlParamBalanceExpirationRuleID.Value = expirationBucketSeeding.BalanceExpirationRuleID;                        

                        SqlParameter sqlParamUserId = new SqlParameter();
                        sqlParamUserId.ParameterName = "@UserId";
                        sqlParamUserId.Value = userId;

                        SqlParameter sqlParamMenuID = new SqlParameter();
                        sqlParamMenuID.ParameterName = "@MenuID";
                        sqlParamMenuID.Value = menuId;
                       

                        sqlCommand.Parameters.Add(sqlParamUserId);
                        sqlCommand.Parameters.Add(sqlParamMenuID);
                        sqlCommand.Parameters.Add(sqlParamBalanceExpirationRuleID); 

                        if (objSqlCon.State != ConnectionState.Open)
                            objSqlCon.Open();
                        sqlCommand.ExecuteNonQuery();
                        scope.Complete();
                        return 1;

                    }
                }
                catch (Exception ex)
                {
                    ErrorLoggerDAL.ErrorLog("InsertExpirationConfigRange", EXPIRATION_DAL, ex.Message);
                    scope.Complete();
                    return 0;
                }
            }
        }
        public int BucketSeedingDeletePlayers(short balanceExpirationRuleID, DataTable dtPlayers)
        {
           
            using (TransactionScope scope = new TransactionScope())
            {
                try
                {
                    string strConnectionString = WebConfigurationManager.ConnectionStrings[GlobalConstants.HALOCoreCnnString].ConnectionString;

                    using (var objSqlCon = new SqlConnection(strConnectionString))
                    {
                        DataTable tvpDatatable = new DataTable();
                        tvpDatatable.Columns.Add("UniversalPlayerID", typeof(string));
                      
                        foreach (DataRow row  in dtPlayers.Rows)
                        {
                            DataRow dtrow = tvpDatatable.NewRow();
                            dtrow["UniversalPlayerID"] = row["UniversalPlayerID"];
                            tvpDatatable.Rows.Add(dtrow);
                        }

                        SqlCommand sqlCommand = new SqlCommand("dbo.usp_BucketSeedingBulkUpload_del", objSqlCon);
                        sqlCommand.CommandType = CommandType.StoredProcedure;
                        SqlParameter tvpParam = sqlCommand.Parameters.AddWithValue("@UniversalPlayers", tvpDatatable);
                        tvpParam.SqlDbType = SqlDbType.Structured;

                        SqlParameter sqlParamBalanceExpirationRuleID = new SqlParameter();
                        sqlParamBalanceExpirationRuleID.ParameterName = "@BalanceExpirationRuleID";
                        sqlParamBalanceExpirationRuleID.Value = balanceExpirationRuleID;

                        sqlCommand.Parameters.Add(sqlParamBalanceExpirationRuleID);

                        if (objSqlCon.State != ConnectionState.Open)
                            objSqlCon.Open();
                        sqlCommand.ExecuteNonQuery();
                        scope.Complete();
                        return 1;

                    }
                }
                catch (Exception ex)
                {
                    ErrorLoggerDAL.ErrorLog("InsertExpirationConfigRange", EXPIRATION_DAL, ex.Message);
                    scope.Complete();
                    return 0;
                }
            }
        }
  
        public DataSet GetBucketExpirationSeeding(long balanceExpirationRuleId)
        {
            DataSet dsSchedules = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_BucketSeeding_sel");
            db.AddInParameter(dbCommand, "@BalanceExpirationRuleID", DbType.Int16, balanceExpirationRuleId);
            dsSchedules = db.ExecuteDataSet(dbCommand);
            return dsSchedules;
        }

        #endregion
    }
}

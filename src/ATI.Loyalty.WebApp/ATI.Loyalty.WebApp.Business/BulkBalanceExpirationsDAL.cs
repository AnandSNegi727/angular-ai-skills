using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Transactions;
using BUSINESS.Interfaces;
using ATI.Loyalty.Common.Utilities;
using HA.Flex.DAL;
using ATI.Loyalty.Common.Shared;
using HA.HALo.WebApp.Business;
using HA.HALo.WebApp.Utitlity;
using Microsoft.Practices.EnterpriseLibrary.Data;
using static BUSINESS.DAL.BulkBalanceExpirationDAL;

namespace BUSINESS
{
    public class BulkBalanceExpirationsDAL : IBulkBalanceExpirationDAL
    {
        private readonly LogDAL _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="BalanceExpirationsDAL"/> class.
        /// </summary>
        public BulkBalanceExpirationsDAL()
        {

            _logger = new LogDAL();
        }


        /// <summary>
        /// Gets RunId 
        /// </summary>
        /// <param name="fileName">File name</param>
        /// <param name="interFaceId">Menu Id</param
        /// <param name="userId">User Id</param>
        /// <returns>Returns unique long RunId</returns>
        public long GetRunId(string fileName, long interFaceId, string userId, long propId)
        {
            long runId = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_MU_OnboardingRun_Insert");
            db.AddInParameter(dbCommand, "UpdateType", DbType.Int64, interFaceId);
            db.AddInParameter(dbCommand, "FileName", DbType.String, fileName);
            db.AddInParameter(dbCommand, "CreatedBy", DbType.String, userId);
            db.AddInParameter(dbCommand, "CreatedDate", DbType.DateTime, DateTime.Now);
            db.AddInParameter(dbCommand, "UpdatedBy", DbType.String, userId);
            db.AddInParameter(dbCommand, "UpdatedDate", DbType.DateTime, DateTime.Now);
            db.AddInParameter(dbCommand, "Active", DbType.Boolean, true);
            db.AddInParameter(dbCommand, "UploadStatus", DbType.String, "O");
            db.AddInParameter(dbCommand, "ProcessStatus", DbType.String, "O");
            db.AddInParameter(dbCommand, "PushStatus", DbType.String, "O");
            db.AddInParameter(dbCommand, "RunStatusDate", DbType.DateTime, DateTime.Now);
            db.AddInParameter(dbCommand, "PropertyID", DbType.Int64, propId);
            try
            {
                SafeData safeData = new SafeData();

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        runId = safeData.SafeLong(reader["RESULT"], 0);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateBulkUIds", this.GetType().Name, ex.ToString());
                runId = -1;
            }
            return runId;
        }

        /// <summary>
        /// Update palyers data 
        /// </summary>
        /// <param name="lstBuckets">Bucket Ids list</param>    
        /// <param name="runId">Run id.</param>     
        /// <param name="userId">User Id</param>     
        /// <param name="propertyId">Property ID</param>     
        /// <param name="interFaceId">Menu Id</param>    
        /// <returns>Returns status 1 or 0 1:success 0:error</returns>
        public int UpdateBulkUIds(long runId, List<short> lstBucktets, int userId, long propertyId, short interFaceId, bool hasDapOverridePermission = false)
        {

            try
            {
                string strConnectionString = ConfigurationManager.ConnectionStrings[GlobalConstants.HALOCoreCnnString].ConnectionString;
                if (!int.TryParse(ConfigurationManager.AppSettings["BulkConnectionTimeout"], out int timeout) || timeout <= 0)
                {
                    timeout = 300;
                }
                using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required,
                        new TransactionOptions { IsolationLevel = System.Transactions.IsolationLevel.ReadCommitted }, TransactionScopeAsyncFlowOption.Enabled))
                {
                    using (var objSqlCon = new SqlConnection(strConnectionString))
                    {
                        using (SqlCommand sqlCommand = new SqlCommand("dbo.usp_UCMUBalanceExpirationExceptions_mrg", objSqlCon))
                        {
                            sqlCommand.CommandType = CommandType.StoredProcedure;
                            sqlCommand.CommandTimeout = timeout;
                            sqlCommand.Parameters.AddWithValue("@RunID", runId);
                            sqlCommand.Parameters.AddWithValue("@PropertyID", propertyId);
                            sqlCommand.Parameters.AddWithValue("@UserId", userId);
                            sqlCommand.Parameters.AddWithValue("@InterfaceID", interFaceId);
                            sqlCommand.Parameters.AddWithValue("@IsDapOverrideGranted", hasDapOverridePermission);
                            DataTable tvpDatatable = new DataTable();
                            tvpDatatable.Columns.Add("BucketViewID", typeof(short));
                            if (lstBucktets != null && lstBucktets.Count > 0)
                            {
                                foreach (var bucket in lstBucktets)
                                {
                                    tvpDatatable.Rows.Add(bucket);
                                }
                            }
                            SqlParameter tvpParam = sqlCommand.Parameters.AddWithValue("@ExceptionBucketViews", tvpDatatable);
                            tvpParam.SqlDbType = SqlDbType.Structured;

                            if (objSqlCon.State != ConnectionState.Open)
                                objSqlCon.Open();
                            sqlCommand.ExecuteNonQuery();
                        }
                        scope.Complete();
                        return 1;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateBulkUIds", this.GetType().Name, ex.ToString());
                return 0;
            }
        }

        /// <summary>
        /// Inserts bult list of universal palyers
        /// </summary>
        /// <param name="dtUniversalId">Data table of universal Id.</param>        
        /// <param name="dateTimeOffset">Datetime offset.</param>     
        /// <param name="runId">Run id.</param>          
        /// <returns>Returns status 1 or 0 1:success 0:error</returns>
        public int BulkInsertUniversalIds(DataTable dtUniversalIds, DateTimeOffset dateTimeOffset, long runId)
        {
            int id = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            using (DbConnection con = db.CreateConnection())
            {
                try
                {
                    int timeout = 300;
                    if (ConfigurationManager.AppSettings["BulkConnectionTimeout"] != null)
                        timeout = Convert.ToInt32(ConfigurationManager.AppSettings["BulkConnectionTimeout"].ToString());

                    DataTable dtBulkData = new DataTable();
                    dtBulkData.Columns.Add("RunID", typeof(long));
                    dtBulkData.Columns.Add("UniversalPlayerID", typeof(string));
                    dtBulkData.Columns.Add("ProcessStatus", typeof(char));
                    dtBulkData.Columns.Add("ProcessStatusDate", typeof(DateTimeOffset));
                    using (var bulkCopy = new SqlBulkCopy(con.ConnectionString))
                    {
                        foreach (var column in dtBulkData.Columns)
                        {
                            bulkCopy.ColumnMappings.Add(column.ToString(), column.ToString());
                        }
                        foreach (DataRow row in dtUniversalIds.Rows)
                        {
                            if (row["Universal ID"] != null && row["Universal ID"].ToString().Trim().Length > 0)
                            {
                                DataRow dtrow = dtBulkData.NewRow();
                                dtrow["RunID"] = runId;
                                dtrow["UniversalPlayerID"] = row["Universal ID"];
                                dtrow["ProcessStatus"] = "O";
                                dtrow["ProcessStatusDate"] = dateTimeOffset;
                                dtBulkData.Rows.Add(dtrow);
                            }
                        }
                        bulkCopy.DestinationTableName = "UC_MU_BalanceExpirationExceptions";
                        bulkCopy.BulkCopyTimeout = timeout;
                        bulkCopy.WriteToServer(dtBulkData);
                        id = 1;
                    }
                }

                catch (Exception ex)
                {
                    ErrorLoggerDAL.ErrorLog("BulkInsertUniversalIds", "BulkBalanceExpirationsDAL", ex.ToString());
                }
            }
            return id;
        }


        public DataSet GetErrorLogs(long? runId)
        {
            DataSet dataSet = new DataSet();
             DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UCMUBalanceExpirationExceptions_sel");
            db.AddInParameter(dbCommand, "@RunID", DbType.Int64, runId);
            dataSet = db.ExecuteDataSet(dbCommand);
            return dataSet;
        }

        /// <summary>
        /// Reads Error logs.
        /// </summary>
        /// <param name="runId">Run Id.</param>
        /// <returns></returns>
        public List<BulkErrors> GetErrorCount(long? runId)
        {
            List<BulkErrors> lstBulkErrors = new List<BulkErrors>();
            BulkErrors bulkErrors;
            try
            {
                using (IDataReader dataReader = GetBulkErrors(runId))
                {
                    if (dataReader != null)
                    {
                        String connString = ConfigurationManager.ConnectionStrings[GlobalConstants.HALOCoreCnnString].ConnectionString;
                        while (dataReader.Read())
                        {
                            bulkErrors = new BulkErrors()
                            {
                                RunId = DataParser.GetSafeLong(dataReader, "RunID", 0),
                                ErrorCount = DataParser.GetSafeInt(dataReader, "ErrorCount", 0),
                                ProcessedCount = DataParser.GetSafeInt(dataReader, "ProcessedCount", 0)
                            };
                            lstBulkErrors.Add(bulkErrors);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetErrorLogs", this.GetType().Name, ex.ToString());
            }
            return lstBulkErrors;
        }

        /// <summary>
        /// Gets Error logs.
        /// </summary>
        /// <param name="runId">Run Id.</param>
        /// <returns></returns>
        public IDataReader GetBulkErrors(long? runId)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UCMUBalanceExpirationExceptions_sel");
            db.AddInParameter(dbCommand, "@RunID", DbType.Int64, runId);
            return db.ExecuteReader(dbCommand);
        }
    }
}

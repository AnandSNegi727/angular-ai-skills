using System;
using System.Collections.Generic;
using System.Data;
using BUSINESS.Manager;
using ATI.Loyalty.Rewards.DAL;

namespace BUSINESS.DAL
{

    public class BulkBalanceExpirationDAL
    {
        private readonly LogDAL _logger;
        /// <summary>
        /// Initializes a new instance of the <see cref="BulkBalanceExpirationDAL"/> class.
        /// </summary>
        public BulkBalanceExpirationDAL()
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
            long result = 0;
            try
            {
                BulkBalanceExpirationManager bulkbalanceExpirationManager = new BulkBalanceExpirationManager();
                result = bulkbalanceExpirationManager.GetRunId(fileName,interFaceId,userId, propId);
            }
            catch (Exception ex)
            {
                _logger.InsertLog("ApplyExceptions", this.GetType().Name, ex);
            }
            return result;
        }
        /// <summary>
        /// Apply Exceptions to list of universal players
        /// </summary>
        /// <param name="dtUniversalId">Data table of universal Id.</param>        
        /// <param name="dateTimeOffset">Datetime offset.</param>     
        /// <param name="runId">Run id.</param>     
        /// <param name="lstBuckets">Bucket Ids list</param>     
        /// <param name="userId">User Id</param>     
        /// <param name="propertyId">Property ID</param>     
        /// <param name="interFaceId">Menu Id</param>    
        /// <returns>Returns status 1 or 0 1:success 0:error</returns>
        public int   ApplyExceptions(DataTable dtUniversalId, DateTimeOffset dateTimeOffset,long runId, List<short> lstBuckets, int userId, long propertyId, short interFaceId, bool hasDapOverridePermission = false)
        {
            int result = 0;
            try
            {
                BulkBalanceExpirationManager bulkbalanceExpirationManager = new BulkBalanceExpirationManager();
                result= bulkbalanceExpirationManager.BulkInsertUniversalIds(dtUniversalId, dateTimeOffset, runId);
                if (result == 1)
                {
                    result = bulkbalanceExpirationManager.UpdateBulkUIds(runId, lstBuckets, userId, propertyId, interFaceId, hasDapOverridePermission);
                }
            }
            catch (Exception ex)
            {
                _logger.InsertLog("GetExceptions", this.GetType().Name, ex);
            }
            return result;
        }

        /// <summary>
        /// Gets RunId 
        /// </summary>
        /// <param name="fileName">File name</param>
        /// <param name="interFaceId">Menu Id</param
        /// <param name="userId">User Id</param>
        /// <returns>Returns unique long RunId</returns>
        public List<BulkErrors> GetErrorCount(long? runId)
        {
            List<BulkErrors> bulkErrors =new List<BulkErrors>();
            try
            {
                BulkBalanceExpirationManager bulkbalanceExpirationManager = new BulkBalanceExpirationManager();
                bulkErrors = bulkbalanceExpirationManager.GetErrorCount(runId);
            }
            catch (Exception ex)
            {
                _logger.InsertLog("GetErrorCount", this.GetType().Name, ex);
            }
            return bulkErrors;
        }

        /// <summary>
        /// Gets RunId 
        /// </summary>
        /// <param name="fileName">File name</param>
        /// <param name="interFaceId">Menu Id</param
        /// <param name="userId">User Id</param>
        /// <returns>Returns unique long RunId</returns>
        public DataSet GetErrorLogs(long? runId)
        {
            DataSet dataSet = new DataSet();  
            try
            {
                BulkBalanceExpirationManager bulkbalanceExpirationManager = new BulkBalanceExpirationManager();
                dataSet = bulkbalanceExpirationManager.GetErrorLogs(runId);
            }
            catch (Exception ex)
            {
                _logger.InsertLog("GetErrorLogs", this.GetType().Name, ex);
            }
            return dataSet;
        }

        [Serializable]
        public class BulkErrors
        {
            public long RunId { set; get; }
            public int ErrorCount { set; get; }
            public int ProcessedCount { set; get; }
              
        }

    }
    
   
}

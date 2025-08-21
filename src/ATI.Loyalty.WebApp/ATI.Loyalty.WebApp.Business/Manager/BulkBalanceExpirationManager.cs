using System;
using System.Collections.Generic;
using System.Data;
using BUSINESS.Interfaces;
using ATI.Loyalty.Rewards.DAL;
using static BUSINESS.DAL.BulkBalanceExpirationDAL;

namespace BUSINESS.Manager
{
    public class BulkBalanceExpirationManager
    {
        #region private variables
        /// <summary>
        /// The expiration bucket dal
        /// </summary>
        private readonly IBulkBalanceExpirationDAL _bulkBalanceExpirationDAL = null;
        private readonly LogDAL _logger;
        #endregion

        #region constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="BalanceExpirationManager"/> class.
        /// </summary>
        public BulkBalanceExpirationManager()
        {
            _bulkBalanceExpirationDAL = new BulkBalanceExpirationsDal();
            _logger = new LogDAL();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BalanceExpirationManager"/> class.
        /// </summary>
        public BulkBalanceExpirationManager(IBulkBalanceExpirationDAL bulkBalanceExpirationDAL)
        {
            _bulkBalanceExpirationDAL = bulkBalanceExpirationDAL;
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
            return _bulkBalanceExpirationDAL.GetRunId(fileName, interFaceId, userId, propId);
        }

        /// <summary>
        /// Inserts bult list of universal palyers
        /// </summary>
        /// <param name="dtUniversalId">Data table of universal Id.</param>        
        /// <param name="dateTimeOffset">Datetime offset.</param>     
        /// <param name="runId">Run id.</param>          
        /// <returns>Returns status 1 or 0 1:success 0:error</returns>
        public int BulkInsertUniversalIds(DataTable dtUniversalId, DateTimeOffset dateTimeOffset, long runId)
        {
            return _bulkBalanceExpirationDAL.BulkInsertUniversalIds(dtUniversalId, dateTimeOffset, runId);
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
            return _bulkBalanceExpirationDAL.UpdateBulkUIds(runId,lstBucktets, userId, propertyId, interFaceId, hasDapOverridePermission);
        }

        /// <summary>
        /// Gets Error Logs 
        /// </summary>
        /// <param name="runId">RunId</param>       
        public List<BulkErrors> GetErrorCount(long? runId)
        {
            return _bulkBalanceExpirationDAL.GetErrorCount(runId);
        }
        /// <summary>
        /// Gets Error Logs 
        /// </summary>
        /// <param name="runId">RunId</param>       
        public DataSet GetErrorLogs(long? runId)
        {
            return _bulkBalanceExpirationDAL.GetErrorLogs(runId);
        }

        #endregion
    }
}

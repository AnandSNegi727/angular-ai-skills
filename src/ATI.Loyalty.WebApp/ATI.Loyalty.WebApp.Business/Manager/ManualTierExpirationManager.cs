using System.Data;
using BUSINESS.DAL;
using Entity;
using BUSINESS.Interfaces;

namespace ATI.Loyalty.WebApp.Business
{
    /// <summary>
    /// 
    /// </summary>
    public class ManualTierExpirationManager
    {
        #region private variables
        /// <summary>
        /// The manualtier expiration dal
        /// </summary>
        private readonly IManualTierExpirationDAL _manualtierExpirationDAL = null;
        #endregion

        #region constructors
        /// <summary>
        /// Initializes a new instance of the <see cref="ManualTierExpirationManager" /> class.
        /// </summary>
        public ManualTierExpirationManager()
        {
            _manualtierExpirationDAL = new ManualTierExpirationDAL();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ManualTierExpirationManager" /> class.
        /// </summary>
        /// <param name="_dbop">The dbop.</param>
        public ManualTierExpirationManager(IManualTierExpirationDAL _dbop)
        {
            _manualtierExpirationDAL = _dbop;
        }
        #endregion
        /// <summary>
        /// Tiers the expiration batch insert.
        /// </summary>
        /// <param name="createdBy">The created by.</param>
        /// <returns></returns>
        public long TierExpirationBatchInsert(string createdBy = null)
        {
            return _manualtierExpirationDAL.TierExpirationBatchInsert(createdBy);
        }

        /// <summary>
        /// Lasts the running batch status.
        /// </summary>
        /// <returns></returns>
        public bool LastRunningBatchStatus()
        {
            return _manualtierExpirationDAL.LastRunningBatchStatus();
        }

        /// <summary>
        /// Lasts the running error status.
        /// </summary>
        /// <returns></returns>
        public bool LastRunningErrorStatus()
        {
            return _manualtierExpirationDAL.LastRunningErrorStatus();
        }

        /// <summary>
        /// Lasts the running batch identifier.
        /// </summary>
        /// <returns></returns>
        public long LastRunningBatchId()
        {
            return _manualtierExpirationDAL.LastRunningBatchID();
        }

        /// <summary>
        /// Gets the manual tier expiratin configuration value.
        /// </summary>
        /// <returns></returns>
        public DataSet GetManualTierExpiratinConfigValue()
        {
            return _manualtierExpirationDAL.GetManualTierExpiratinConfigValue();

        }

        /// <summary>
        /// Cancels the tier process.
        /// </summary>
        /// <param name="BatchID">The batch identifier.</param>
        public void CancelTierProcess(long BatchID)
        {
            _manualtierExpirationDAL.CancelTierExpirationProcess(BatchID);
        }

        /// <summary>
        /// Reprocesses the failure.
        /// </summary>
        /// <param name="BatchID">The batch identifier.</param>
        public void ReprocessFailure(long BatchID)
        {
            _manualtierExpirationDAL.ReprocessFailedProcess(BatchID);
        }

        /// <summary>
        /// Checks the tier expiration.
        /// </summary>
        /// <returns></returns>
        public bool CheckTierExpiration()
        {
            return _manualtierExpirationDAL.CheckTierExpiration();
        }

        /// <summary>
        /// Gets the tier expiration detail by batch identifier.
        /// </summary>
        /// <param name="BatchID">The batch identifier.</param>
        /// <returns></returns>
        public DataSet GetTierExpirationDetail_ByBatchID(long BatchID)
        {
            return _manualtierExpirationDAL.GetTierExpirationDetail_ByBatchID(BatchID);
        }
    }
}

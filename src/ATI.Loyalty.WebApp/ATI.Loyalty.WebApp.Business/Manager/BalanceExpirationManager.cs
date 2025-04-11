using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ati.Buckets.Models.BO;
using BUSINESS.DAL;
using BUSINESS.Interfaces;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.WebApp.Utitlity;

namespace BUSINESS.Manager
{
    public class BalanceExpirationManager
    {
        #region private variables
        /// <summary>
        /// The expiration bucket dal
        /// </summary>
        private readonly IBalanceExpirationDAL _balanceExpirationDAL = null;
        private readonly LogDAL _logger;
        #endregion

        #region constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="BalanceExpirationManager"/> class.
        /// </summary>
        public BalanceExpirationManager()
        {
            _balanceExpirationDAL = new BalanceExpirationsDal();
            _logger = new LogDAL();
        }
        /// <summary>
        /// Save and upadate balance expiration exceptions
        /// </summary>
        /// <param name="balanceExpirations">Balance expiration exceptions details .</param>  
        /// <returns>result, save or update</returns>
        public int ApplyExceptions(BalanceExpiration balanceExpirations)
        {
            return _balanceExpirationDAL.ApplyExceptions(balanceExpirations);
        }
        /// <summary>
        /// Returns list of  balance expiration exceptions by playerId
        /// </summary>
        /// <param name="PlayerId">Player id.</param>        
        public List<BalanceExpiration> GetExceptions(long PlayerId)
        {
            List<BalanceExpiration> lstBalanceExpiration = new List<BalanceExpiration>();
            try
            {
                using (IDataReader dataReader = _balanceExpirationDAL.GetExceptions(PlayerId))
                {
                    if (dataReader != null)
                    {
                        while (dataReader.Read())
                        {
                            BalanceExpiration balanceExpiration = new BalanceExpiration()
                            {
                                PlayerId = DataParser.GetSafeLong(dataReader, "PlayerID", 0),
                                DisplayName = DataParser.GetSafeString(dataReader, "BucketViewDisplayName", string.Empty)
                            };
                            lstBalanceExpiration.Add(balanceExpiration);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.InsertLog("GetExceptions", this.GetType().Name, ex);
            }
           
            return lstBalanceExpiration;
        }


        #endregion
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using BUSINESS.DAL;
using ATI.Loyalty.WebApp.Entity;
using BUSINESS.Interfaces;

namespace ATI.Loyalty.WebApp.Business
{
    /// <summary>
    /// 
    /// </summary>
    public class TierInfoManager
    {

        #region Member Variables
        /// <summary>
        /// The tier information dal
        /// </summary>
        private readonly ITierInfoDal _tierInfoDal = null;
        #endregion

        #region Constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="TierInfoManager" /> class.
        /// </summary>
        public TierInfoManager()
        {
            _tierInfoDal = new TierInfoDAL();

        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TierInfoManager" /> class.
        /// </summary>
        /// <param name="tierInfoDal">The tier information dal.</param>
        public TierInfoManager(ITierInfoDal tierInfoDal)
        {
            _tierInfoDal = tierInfoDal;
        }
        #endregion
        #region GET TIER POINT EXPIRED HISTORY

        /// <summary>
        /// Gets the tier progress information.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <returns></returns>
        public DataSet GetTierProgressInfo(long playerID,int? tierBucketID)
        {
            return _tierInfoDal.GetTierProgressInfo(playerID, tierBucketID);
        }

        /// <summary>
        /// Gets the tier image information by tier identifier.
        /// </summary>
        /// <param name="tierID">The tier identifier.</param>
        /// <returns></returns>
        public TierImageInfo GetTierImageInfoByTierID(long tierID)
        {
            return _tierInfoDal.GetTierImageInfoByTierID(tierID);
        }

        /// <summary>
        /// Inserts the tier image information.
        /// </summary>
        /// <param name="objTierImageInfo">The object tier image information.</param>
        /// <returns></returns>
        public long InsertTierImageInfo(TierImageInfo objTierImageInfo)
        {
            return _tierInfoDal.InsertTierImageInfo(objTierImageInfo);
        }
        #endregion
    }
}

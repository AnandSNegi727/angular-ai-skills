using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using BUSINESS.Interfaces;

namespace ATI.Loyalty.WebApp.Business
{
    /// <summary>
    /// 
    /// </summary>
    public class OverflowEarningsManager
    {
        #region private variables
        /// <summary>
        /// The overflow earnings dal
        /// </summary>
        private readonly IOverflowEarningsDAL _overflowEarningsDAL = null;
        #endregion

        #region constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="OverflowEarningsManager" /> class.
        /// </summary>
        public OverflowEarningsManager()
        {
            _overflowEarningsDAL = new OverflowEarningsDAL();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OverflowEarningsManager" /> class.
        /// </summary>
        /// <param name="_dbop">The dbop.</param>
        public OverflowEarningsManager(IOverflowEarningsDAL _dbop)
        {
            _overflowEarningsDAL = _dbop;
        }
        #endregion 


        /// <summary>
        /// Gets the bucket conversion by bucket property.
        /// </summary>
        /// <param name="bucketTypeId">The bucket type identifier.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <returns></returns>
        public DataSet GetBucketConversionByBucketProperty(long bucketViewId, long propertyId)
        {
            return _overflowEarningsDAL.GetBucketConversionByBucketProperty(bucketViewId, propertyId);
        }
        
        public void UpdateEarningStatus(long earningOverflowId, bool active, long? bucketConversionId,int userId, short interfaceId, long propertyId)
        {
             _overflowEarningsDAL.UpdateEarningStatus(earningOverflowId, active, bucketConversionId,userId,interfaceId,propertyId);
        }
    }
}

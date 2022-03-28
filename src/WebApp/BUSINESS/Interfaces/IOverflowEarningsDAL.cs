using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace BUSINESS.Interfaces
{
    /// <summary>
    /// 
    /// </summary>
    public interface IOverflowEarningsDAL
    {
       
        /// <summary>
        /// Gets the bucket conversion by bucket property.
        /// </summary>
        /// <param name="bucketTypeId">The bucket type identifier.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <returns></returns>
        DataSet GetBucketConversionByBucketProperty(long bucketViewId, long propertyId);

        void UpdateEarningStatus(long earningOverflowId, bool active, long? bucketConversionId, int userId, short interfaceId, long propertyId);
    }
}

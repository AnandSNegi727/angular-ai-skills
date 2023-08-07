using Entity;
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
    public interface IDashboardBucketAwardDAL
    {
        /// <summary>
        /// Gets the bucket award reason.
        /// </summary>
        /// <returns></returns>
        DataSet GetBucketAwardReason();
        /// <summary>
        /// Gets the bucket award.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <param name="Status">The status.</param>
        /// <param name="DAPOverRidePermission">if set to <c>true</c> [dap over ride permission].</param>
        /// <param name="recordCount">Row count</param>
        /// <param name="recordSkip">Skip count</param>
        /// <returns>List of bucket wards</returns>
        List<BucketAward> GetBucketAward(long PlayerID, string Status, bool DAPOverRidePermission, int recordSkip, int recordCount, List<short> bucketViewId = null, List<int> propertyIds = null, string bucketAwardName = null);
        /// <summary>
        /// Gets the not assigned bucket award.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <param name="status">The status.</param>
        /// <returns>List of bucket wards</returns>
        List<BucketAward> GetNotAssignedBucketAward(long PlayerID, string status, int recordSkip, int recordCount, bool? IsPrivate, List<short> bucketViewId = null, 
                                                    List<int> propertyIds = null, string bucketAwardName = null, DateTime? startDate = null, DateTime? endDate = null,
                                                    List<long> awardIds = null, bool? isKiosk = null, bool isAdvanceSearch = false);
        /// <summary>
        /// Gets the bucket award transaction.
        /// </summary>
        /// <param name="bucketAwardId">The bucket award identifier.</param>
        /// <returns>List of bucket wards</returns>
        DataSet GetBucketAwardTransaction(long bucketAwardId);
        /// <summary>
        /// Usps the uc pl bucket award get by bucket award identifier.
        /// </summary>
        /// <param name="BucketAwardId">The bucket award identifier.</param>
        /// <param name="bucketTransId">The bucket trans identifier.</param>
        /// <returns></returns>
        DataSet USP_UC_PL_BucketAward_GetByBucketAwardID(long? BucketAwardId, long? bucketTransId);
        /// <summary>
        /// Usps the uc pl bucket award insert.
        /// </summary>
        /// <param name="bucketAwardTypeId">The bucket award type identifier.</param>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="createdBy">The created by.</param>
        /// <param name="defaultProperty">The default property.</param>
        /// <param name="startDate">Award Start Date</param>
        /// <param name="endDate">Award End Date</param>
        /// <returns></returns>
        long usp_UC_PL_BucketAward_Insert(long bucketAwardTypeId, long playerId, int createdBy, long defaultProperty, DateTime startDate, DateTime endDate);
        
        /// <summary>
        /// Usps the uc x property current datetime.
        /// </summary>
        /// <param name="propertyID">The property identifier.</param>
        /// <returns></returns>
        DateTime usp_UC_X_Property_CurrentDatetime(long propertyID);
        /// <summary>
        /// Gets the void uploaded award batch.
        /// </summary>
        /// <param name="BatchId">The batch identifier.</param>
        /// <returns></returns>
        DataSet GetVoidUploadedAwardBatch(long? BatchId, int Skip, int Top = 50);
        /// <summary>
        /// Buckets the award void.
        /// </summary>
        /// <param name="batchId">The batch id.</param>
        /// <param name="updatedby">The updatedby.</param>
        /// <param name="bucketAwardID">the bucket award id</param>
        /// <param name="userPropertyId">the user property  id</param>
        /// <param name="isDapOverrideGranted">is dap override granted</param>
        /// <returns></returns>
        long VoidUploadedAwardBatch(long? batchId, long? bucketAwardID, long UpdatedBy, long userPropertyId, bool isDapOverrideGranted);

        /// <summary>
        /// Gets the bucket award exculsion.
        /// </summary>
        /// <param name="BucketAwardTypeID">The bucket award type identifier.</param>
        /// <param name="playerId">The player identifier.</param>
        /// <returns></returns>
        DataSet GetBucketAwardExculsion(long BucketAwardTypeID, long playerId);

    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using BUSINESS.Interfaces;
using ATI.Loyalty.Common.Data;
using static ATI.Loyalty.Common.Shared.CoreCommonEnums;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.BusinessObjects;
using ATI.Loyalty.Common.Business.Utilities;
using Entity;

namespace ATI.Loyalty.WebApp.Business
{
    /// <summary>
    /// 
    /// </summary>
    public class DashBoardBucketAwardManager
    {
        #region Private variables
        /// <summary>
        /// The dashboard bucket dal
        /// </summary>
        private readonly IDashboardBucketAwardDAL _dashboardBucketDAL = null;
        private readonly IConfigBucketDetailDAL _configBucketDAL = null;
        private readonly IBalanceDAL _balanceDAL = null;
        private const string TRANS_STATION = "Oasis Loyalty";
        private const Int32 FirstElement = 0;
        private const string BUCKET_EXPRESSION = "BucketTypeID = {0} and BucketTypeDesc = 'Promo Award'";
        private const string BUCKET_ID = "BucketID";
        #endregion

        #region constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="DashBoardBucketAwardManager" /> class.
        /// </summary>
        public DashBoardBucketAwardManager()
        {
            _dashboardBucketDAL = new DashBoardBucketAwardDAL();
            _configBucketDAL = new ConfigBucketDetailDAL();
            _balanceDAL = new BalanceDAL(GlobalConstants.LOYALTYCONNSTRING);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DashBoardBucketAwardManager" /> class.
        /// </summary>
        /// <param name="_dbop">The dbop.</param>
        public DashBoardBucketAwardManager(IDashboardBucketAwardDAL _dbop)
        {
            _dashboardBucketDAL = _dbop;
        }
        #endregion

        #region GetBucketAwardByPlayerID
        /// <summary>
        /// Gets the bucket award.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <param name="Status">The status.</param>
        /// <param name="DAPOverRidePermission">if set to <c>true</c> [dap over ride permission].</param>
        /// <param name="recordCount">Row count</param>
        /// <param name="recordSkip">Skip count</param>
        /// <returns>List of bucket wards</returns>
        public List<BucketAward> GetBucketAward(long PlayerID, string Status, bool DAPOverRidePermission, int recordSkip, int recordCount,
            List<short> bucketViewId = null, List<int> propertyIds = null, string awardName = null)
        {
            return _dashboardBucketDAL.GetBucketAward(PlayerID, Status, DAPOverRidePermission, recordSkip, recordCount, bucketViewId, propertyIds, awardName);
        }

        /// <summary>
        /// Gets the bucket award reason.
        /// </summary>
        /// <returns></returns>
        public DataSet GetBucketAwardReason()
        {
            return _dashboardBucketDAL.GetBucketAwardReason();
        }

        /// <summary>
        /// Gets the not assigned bucket award.
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <param name="status">The status.</param>
        /// <returns>List of bucket wards</returns>
        public List<BucketAward> GetNotAssignedBucketAward(long PlayerID, string status, int recordSkip, int recordCount, bool? isPrivate, List<short> bucketViewId = null,
                                                           List<int> propertyIds = null, string bucketAwardName = null, DateTime? startDate = null, DateTime? endDate = null,
                                                           List<long> awardIds = null, bool? isKiosk = null,  bool isAdvanceSearch = false)
        {
            return _dashboardBucketDAL.GetNotAssignedBucketAward(PlayerID, status, recordSkip, recordCount,isPrivate, bucketViewId, propertyIds, 
                                                                 bucketAwardName, startDate , endDate, awardIds, isKiosk, isAdvanceSearch);
        }

        /// <summary>
        /// Gets the bucket award transaction.
        /// </summary>
        /// <param name="bucketAwardId">The bucket award identifier.</param>
        /// <returns></returns>
        public DataSet GetBucketAwardTransaction(long bucketAwardId)
        {
            return _dashboardBucketDAL.GetBucketAwardTransaction(bucketAwardId);
        }

        /// <summary>
        /// Gets the by bucket award identifier.
        /// </summary>
        /// <param name="BucketAwardId">The bucket award identifier.</param>
        /// <param name="bucketTransId">The bucket trans identifier.</param>
        /// <returns></returns>
        public DataSet GetByBucketAwardID(long? BucketAwardId, long? bucketTransId)
        {
            return _dashboardBucketDAL.USP_UC_PL_BucketAward_GetByBucketAwardID(BucketAwardId, bucketTransId);
        }

        #endregion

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
        public long AddAwardToPlayer(long bucketAwardTypeId, long playerId, int createdBy, long defaultProperty, DateTime startDate, DateTime endDate)
        {
            return _dashboardBucketDAL.usp_UC_PL_BucketAward_Insert(bucketAwardTypeId, playerId, createdBy, defaultProperty, startDate, endDate);
        }

        /// <summary>
        /// Usps the uc x property current datetime.
        /// </summary>
        /// <param name="propertyID">The property identifier.</param>
        /// <returns></returns>
        public DateTime usp_UC_X_Property_CurrentDatetime(long propertyID)
        {
            return _dashboardBucketDAL.usp_UC_X_Property_CurrentDatetime(propertyID);
        }

        /// <summary>
        /// Empties the table.
        /// </summary>
        /// <returns></returns>
        public DataTable EmptyTable()
        {
            // Here we create a DataTable with four columns.
            DataTable table = new DataTable();
            table.Columns.Add("id", typeof(int));
            table.Columns.Add("Name", typeof(string));
            table.Columns.Add("Col1", typeof(string));
            table.Columns.Add("Col2", typeof(string));
            table.Columns.Add("Col3", typeof(string));
            table.Columns.Add("Col4", typeof(string));
            table.Columns.Add("Col5", typeof(string));
            table.Columns.Add("Col6", typeof(string));
            table.Columns.Add("Col7", typeof(string));
            table.Columns.Add("Col8", typeof(string));
            table.Columns.Add("Col9", typeof(string));
            table.Columns.Add("Col10", typeof(string));
            table.Columns.Add("Col11", typeof(string));
            table.Columns.Add("Col12", typeof(string));
            table.Columns.Add("Col13", typeof(string));
            table.Columns.Add("Col14", typeof(string));
            table.Columns.Add("Col15", typeof(string));
            table.Columns.Add("Col16", typeof(string));
            table.Columns.Add("Col17", typeof(string));
            table.Columns.Add("Col18", typeof(string));
            table.Columns.Add("Col19", typeof(string));
            table.Columns.Add("Col20", typeof(string));
            table.Columns.Add("Col21", typeof(string));
            table.Columns.Add("Col22", typeof(string));
            table.Columns.Add("Col23", typeof(string));


            // Here we add five DataRows.
            table.Rows.Add(1, "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "");
            return table;
        }

        /// <summary>
        /// Gets the void uploaded award batch.
        /// </summary>
        /// <param name="BatchId">The batch identifier.</param>
        /// <returns></returns>
        public DataSet GetVoidUploadedAwardBatch(long? BatchId, int Skip = 0)
        {
            return _dashboardBucketDAL.GetVoidUploadedAwardBatch(BatchId, Skip);
        }

        /// <summary>
        /// Buckets the award void batch.
        /// </summary>
        /// <param name="AwardIds">The award ids.</param>
        /// <param name="updatedby">The updatedby.</param>
        /// <param name="DefaultProperty">The default property.</param>
        /// <returns></returns>
        public long VoidUploadedAwardBatch(long? batchId, long? bucketAwardID, long UpdatedBy, long userPropertyId, bool isDapOverrideGranted)
        {
            return _dashboardBucketDAL.VoidUploadedAwardBatch(batchId, bucketAwardID, UpdatedBy, userPropertyId, isDapOverrideGranted);
        }

        /// <summary>
        /// Gets the bucket award exculsion.
        /// </summary>
        /// <param name="BucketID">The bucket identifier.</param>
        /// <param name="playerId">The player identifier.</param>
        /// <returns></returns>
        public DataSet GetBucketAwardExculsion(long BucketID, long playerId)
        {
            return _dashboardBucketDAL.GetBucketAwardExculsion(BucketID, playerId);
        }

    }
}

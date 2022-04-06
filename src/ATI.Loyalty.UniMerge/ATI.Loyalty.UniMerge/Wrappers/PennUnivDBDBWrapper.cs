using ATI.Loyalty.Common.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ATI.Loyalty.Common.Shared;

namespace QuickMerge.Wrappers
{
    public class PennUnivDBDBWrapper : IPennUnivDBDBWrapper
    {
        #region Private variables

        /// <summary>
        /// The database
        /// </summary>
        private PennUnivDBDB _db = null;

        #endregion

        #region Constructors
        /// <summary>
        /// Initializes a new instance of the <see cref="PennUnivDBDBWrapper"/> class.
        /// </summary>
        public PennUnivDBDBWrapper()
        {
            _db = new PennUnivDBDB();
        }

        #endregion

        #region Public Methods
        /// <summary>
        /// Usps the uc l laws process log insert.
        /// </summary>
        /// <param name="LogDateTime">The log date time.</param>
        /// <param name="TransactionID">The transaction identifier.</param>
        /// <param name="PlayerID">The player identifier.</param>
        /// <param name="TransactionType">Type of the transaction.</param>
        /// <param name="PropertyID">The property identifier.</param>
        /// <param name="BucketID">The bucket identifier.</param>
        /// <param name="EarningRuleID">The earning rule identifier.</param>
        /// <param name="ExecutionStatus">The execution status.</param>
        /// <param name="Earning">The earning.</param>
        /// <param name="LogDesc">The log desc.</param>
        /// <returns></returns>
        public long usp_UC_L_LawsProcessLog_Insert(DateTime? LogDateTime = default(DateTime?), long? TransactionID = default(long?), long? PlayerID = default(long?), string TransactionType = null, long? PropertyID = default(long?), long? BucketID = default(long?), long? EarningRuleID = default(long?), string ExecutionStatus = null, decimal? Earning = default(decimal?), string LogDesc = null)
        {
            return _db.usp_UC_L_LawsProcessLog_Insert(LogDateTime, TransactionID, PlayerID, TransactionType, PropertyID, BucketID, EarningRuleID, ExecutionStatus, Earning, LogDesc);
        }

        /// <summary>
        /// Usps the uc x address type get first.
        /// </summary>
        /// <param name="AddressTypeID">The address type identifier.</param>
        /// <param name="PropertyID">The property identifier.</param>
        /// <param name="AddressType">Type of the address.</param>
        /// <param name="AddressTypeDesc">The address type desc.</param>
        /// <param name="Active">The active.</param>
        /// <param name="CreatedDate">The created date.</param>
        /// <param name="CreatedBy">The created by.</param>
        /// <param name="UpdatedDate">The updated date.</param>
        /// <param name="UpdatedBy">The updated by.</param>
        /// <param name="AddressTypeMasterID">The address type master identifier.</param>
        /// <returns></returns>
        public UC_X_AddressType usp_UC_X_AddressType_GetFirst(long? AddressTypeID = default(long?), long? PropertyID = default(long?), string AddressType = null, string AddressTypeDesc = null, bool? Active = default(bool?), DateTime? CreatedDate = default(DateTime?), string CreatedBy = null, DateTime? UpdatedDate = default(DateTime?), string UpdatedBy = null, long? AddressTypeMasterID = default(long?))
        {
            return _db.usp_UC_X_AddressType_GetFirst(AddressTypeID: AddressTypeID);
        }
        #endregion
    }
}

using System;
using System.Collections.Generic;
using System.Data;
using ATI.Loyalty.Common.Data;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Helpers;
using static ATI.Loyalty.Common.Shared.CoreCommonEnums;

namespace ATI.Loyalty.WebApp.Business
{
    public class BucketTransactionManager
    {
        #region Member Variable
        private readonly PennUnivDBDB _commonDAL = null;

        #endregion

        #region Constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="TripManager"/> class.
        /// </summary>
        public BucketTransactionManager()
        {
            _commonDAL = new PennUnivDBDB(GlobalConstants.HALOCoreCnnString);
        }

        #endregion

       
        /// <summary>
        /// Get transaction type name by id
        /// </summary>
        /// <param name="transactionType"></param>
        /// <returns></returns>
        public string GetTransactionTypeName(long transactionType)
        {
            switch ((BucketTransactionType)transactionType)
            {
                case BucketTransactionType.Reward:
                    return "Reward";
                case BucketTransactionType.Deposit:
                    return "Deposit";
                case BucketTransactionType.Adjustment:
                    return "Adjustment";
                case BucketTransactionType.Redeem:
                    return "Redeem";
                case BucketTransactionType.Withdraw:
                    return "Withdraw";
                case BucketTransactionType.Expire:
                    return "Expire";
                case BucketTransactionType.Void:
                    return "Void";
                case BucketTransactionType.WATIn:
                    return "WATIn";
                case BucketTransactionType.WATOut:
                    return "WATOut";
                case BucketTransactionType.CEPIn:
                    return "CEPIn";
                case BucketTransactionType.CEPOut:
                    return "CEPOut";
                case BucketTransactionType.NCEPIn:
                    return "NCEP IN (PBT Promo $Down)";
                case BucketTransactionType.NCEPOut:
                    return "NCEP OUT (PBT Promo $Up)";
            }

            return null;
        }

        /// <summary>
        /// Gets the transaction types.
        /// </summary>
        /// <param name="transactionTypeID">The transaction type identifier.</param>
        /// <param name="transactionType">Type of the transaction.</param>
        /// <param name="transactionTypeName">Name of the transaction type.</param>
        /// <param name="transactionTypeDesc">The transaction type desc.</param>
        /// <param name="createdDate">The created date.</param>
        /// <param name="createdBy">The created by.</param>
        /// <param name="updatedDate">The updated date.</param>
        /// <param name="updatedBy">The updated by.</param>
        /// <param name="earningBasisID">The earning basis identifier.</param>
        /// <returns></returns>
        public List<UC_X_TransactionType> GetTransactionTypes(long? transactionTypeID = null, string transactionType = null, string transactionTypeName = null, string transactionTypeDesc = null, DateTime? createdDate = null, string createdBy = null, DateTime? updatedDate = null, string updatedBy = null, long? earningBasisID = null)
        {
            return _commonDAL.usp_UC_X_TransactionType_GetAll(transactionTypeID, transactionType, transactionTypeName, transactionTypeDesc, createdDate, createdBy, updatedDate, updatedBy, earningBasisID);
        }
    }
}

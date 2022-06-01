using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ATI.Loyalty.WebApp.Entity;
using System.Data;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data.Common;
using ATI.Loyalty.WebApp.Utitlity;
using BUSINESS.Interfaces;
using Entity;
using BUSINESS;
using ATI.Loyalty.Common.Data;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Entity;

namespace ATI.Loyalty.WebApp.Business
{
    public class ExpirationRulesBucketManager
    {
        #region private variables
        /// <summary>
        /// The expiration bucket dal
        /// </summary>
        private readonly IExpirationRuleBucketDAL _expirationBucketDAL = null;
        private readonly IExpirationDAL _expiration = null;
        private const long ERROR_CODE = -1;
        private const long ERROR_RULE_ID = 0;
        #endregion

        #region constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="ExpirationRulesBucketManager"/> class.
        /// </summary>
        public ExpirationRulesBucketManager()
        {
            _expirationBucketDAL = new ExpirationRulesBucketDAL();
            _expiration = new ExpirationDAL(GlobalConstants.HALOCoreCnnString);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ExpirationRulesBucketManager"/> class.
        /// </summary>
        /// <param name="_dbop">The dbop.</param>
        public ExpirationRulesBucketManager(IExpirationRuleBucketDAL dbop, IExpirationDAL dal)
        {
            _expirationBucketDAL = dbop;
            _expiration = dal;
        }
        #endregion

        #region GET

        /// <summary>
        /// Gets the expiration rules.
        /// </summary>
        /// <returns></returns>
        public DataSet GetExpirationRules()
        {
            return _expirationBucketDAL.GetExpirationRules();
        }

        public DataSet GetExpirationSchedule(long balanceExpirationRuleId)
        {
            return _expirationBucketDAL.GetExpirationSchedule(balanceExpirationRuleId);
        }

        public short InsertExpirationRule(Ati.Buckets.Models.BO.ExpirationRule expirationRule, int userId, long menuId, bool IsUpdate)
        {
            return _expirationBucketDAL.InsertExpirationRule(expirationRule,userId,menuId, IsUpdate);
        }

        public long InsertExpirationSchedule(Ati.Buckets.Models.BO.ExpirationSchedule expirationSchedule, int userId, long menuId,bool IsUpdate)
        {
            return _expirationBucketDAL.InsertExpirationSchedule(expirationSchedule,userId,menuId, IsUpdate);
        }
        
        /// <summary>
        /// Gets the expiration method.
        /// </summary>
        /// <returns></returns>
        public DataSet GetExpirationMethod()
        {
            return _expirationBucketDAL.GetExpirationMethod();
        }
        /// <summary>
        /// Gets the specific expiration rules.
        /// </summary>
        /// <param name="expiraionRuleId">The l expiraion rule identifier.</param>
        /// <returns></returns>
        public DataSet GetSpecificExpirationRules(long expiraionRuleId)
        {
            return _expirationBucketDAL.GetSpecificExpirationRules(expiraionRuleId);
        }

        /// <summary>
        /// Gets the expiration rule transaction types.
        /// </summary>
        /// <param name="expirationRuleId">The l expiration rule identifier.</param>
        /// <returns></returns>
        public List<ExpirationRuleTransactionTypeInfo> GetExpirationRuleTransactionTypes(long expirationRuleId)
        {
            List<ExpirationRuleTransactionTypeInfo> lstExpirationRuleTransactionType = new List<ExpirationRuleTransactionTypeInfo>();
            using (IDataReader dataReader = _expirationBucketDAL.GetExpirationRuleTransactionTypes(expirationRuleId))
            {
                if (dataReader != null)
                {
                    while (dataReader.Read())
                    {
                        ExpirationRuleTransactionTypeInfo objExpirationRuleTransactionTypeInfo = new ExpirationRuleTransactionTypeInfo();
                        objExpirationRuleTransactionTypeInfo.TransactionTypeID = DataParser.GetSafeLong(dataReader, "TransactionTypeID", 0);
                        objExpirationRuleTransactionTypeInfo.TransactionTypeName = DataParser.GetSafeString(dataReader, "TransactionTypeName", string.Empty);
                        objExpirationRuleTransactionTypeInfo.TransactionTypeDesc = DataParser.GetSafeString(dataReader, "TransactionTypeDesc", string.Empty);
                        objExpirationRuleTransactionTypeInfo.TransactionIDAndName = Convert.ToString(objExpirationRuleTransactionTypeInfo.TransactionTypeID) + ", " + Convert.ToString(objExpirationRuleTransactionTypeInfo.TransactionTypeName);
                        lstExpirationRuleTransactionType.Add(objExpirationRuleTransactionTypeInfo);
                    }
                }
            }
            return lstExpirationRuleTransactionType;
        }

        /// <summary>
        /// Gets the type of the promo dollar transaction.
        /// </summary>
        /// <returns></returns>
        public List<TransactionType> GetPromoDollarTransactionType()
        {
            return _expiration.GetPromoDollarTransactionType();
        }

        /// <summary>
        /// Gets the promo dollar expiration rules.
        /// </summary>
        /// <returns></returns>
        public List<ExpirationRuleInfo> GetPromoDollarExpirationRules()
        {
            return _expiration.GetPromoDollarExpirationRules();
        }

        /// <summary>
        /// Saves the expiration rule.
        /// </summary>
        /// <param name="rule">The rule.</param>
        /// <param name="expirationRuleTransaction">The expiration rule transaction.</param>
        /// <returns></returns>
        public long SaveExpirationRule(ExpirationRule rule, List<ExpirationRuleTransactionTypeInfo> expirationRuleTransaction)
        {
            ExpirationRuleInfo expirationRule = new ExpirationRuleInfo()
            {
                ExpirationRuleID = rule.ExpirationRuleID == ERROR_CODE ? ERROR_RULE_ID : rule.ExpirationRuleID,
                ExpirationRuleName = rule.ExpirationRuleName,
                ExpirationRuleDesc = rule.ExpirationRuleDesc,
                RangeTimePeriodValue = rule.RangeTimePeriodValue,
                Active = rule.Active,
                UpdatedBy = rule.UpdatedBy,
                CreatedBy = rule.UpdatedBy,
                ExpirationRuleTransactionTypeInfo = expirationRuleTransaction
            };

            return _expirationBucketDAL.InsertExpirationRules(expirationRule);
        }


        /// <summary>
        /// Gets the promo expiration date.
        /// </summary>
        /// <param name="adjustmentDate">The adjustment date.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="ruleName">Name of the rule.</param>
        /// <returns></returns>
        public ExpirationRuleInfo GetPromoExpirationDate(DateTime adjustmentDate, long propertyId, string ruleName)
        {
            return _expiration.GetPromoExpirationDate(adjustmentDate, propertyId, ruleName);
        }

        public long SaveExpirationTVP(List<ExpirationRuleInfo> expirationRuleList, long userId)
        {
            return _expirationBucketDAL.InsertExpirationTVP(expirationRuleList,userId);
        }

        /// <summary>
        /// Gets the expiration rule transaction types.
        /// </summary>
        /// <param name="expirationRuleId">The l expiration rule identifier.</param>
        /// <returns></returns>
        public List<BucketSeedingRange> GetSeedBuckeRanges(Int16 expirationRuleId)
        {
            List<BucketSeedingRange> lstBucketSeedingRange = new List<BucketSeedingRange>();
            using (IDataReader dataReader = _expirationBucketDAL.GetSeedBuckeRanges(expirationRuleId))
            {
                if (dataReader != null)
                {
                    while (dataReader.Read())
                    {
                        BucketSeedingRange bucketSeedingRange = new BucketSeedingRange()
                        {
                            BucketSeedingRuleID = DataParser.GetSafeShort(dataReader, "BucketSeedingRuleID", 0),
                            BalanceExpirationRuleID = DataParser.GetSafeShort(dataReader, "BalanceExpirationRuleID", 0),
                            TierID = DataParser.GetSafeLong(dataReader, "TierID", 0),
                            MinValue = DataParser.GetSafeInt(dataReader, "RangeMinValue", 0),
                            MaxValue = DataParser.GetSafeInt(dataReader, "RangeMaxValue", 0),
                            BucketSeedingCriteria = DataParser.GetSafeString(dataReader, "BucketSeedingCriteria", string.Empty),
                            CriteriaValue = DataParser.GetSafeDecimal(dataReader, "CriteriaValue", 0),
                            CarryOverValue = DataParser.GetSafeInt(dataReader, "CarryOverValue", 0)
                        };
                        lstBucketSeedingRange.Add(bucketSeedingRange);
                    }
                }
            }
            return lstBucketSeedingRange;
        }

        public Int16 InsertExpirationBucketSeeding(Ati.Buckets.Models.BO.ExpirationBucketSeeding expirationBucketSeeding, int userId, long menuId, bool IsUpdate)
        {
            return _expirationBucketDAL.InsertExpirationBucketSeeding(expirationBucketSeeding, userId, menuId, IsUpdate);
        }
        public Int16 InsertExpirationConfigRange(Ati.Buckets.Models.BO.ExpirationBucketSeeding expirationBucketSeeding, int userId, long menuId, bool IsUpdate)
        {
            return _expirationBucketDAL.InsertExpirationConfigRange(expirationBucketSeeding, userId, menuId, IsUpdate);
        }

        public int BucketSeedingDeletePlayers(short balanceExpirationRuleID,DataTable dtPlayers)
        {
            return _expirationBucketDAL.BucketSeedingDeletePlayers(balanceExpirationRuleID, dtPlayers);
        }
        public DataSet GetBucketExpirationSeeding(long balanceExpirationRuleId)
        {
            return _expirationBucketDAL.GetBucketExpirationSeeding(balanceExpirationRuleId);
        }

        #endregion

    }
}

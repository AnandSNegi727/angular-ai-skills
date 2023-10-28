using ATI.Loyalty.Common.Shared.BusinessObjects.S2S126.ATIOutboundAllMessages;
using ATI.Loyalty.Shared.Interfaces;
using OasisLoyalty.UniMergeService.Business.Transactions;
using ATI.Loyalty.UniMergeService.Shared.Entities;
using Microsoft.Extensions.Configuration;
using ATI.Loyalty.API.Common.Factory;

namespace OasisLoyalty.UniMergeService.Business.TransactionFactory
{
    /// <summary>
    /// Transaction Factory to generate diffrent Merge Transaction Objects.
    /// </summary>
    /// <seealso cref="ATI.Common.Shared.Interfaces.IGenericTransactionFactory{OasisLoyalty.UniMergeService.Shared.Entities.MergeTransactionDetail}" />
    public class TransactionFactory : IGenericTransactionFactory<MergeTransactionDetail>
    {
        #region Private constants
        private const string MERGE_INQUIRY_TRANSACTION = "I";
        private const string FOREIGN_ENROLLMENT_TRANSACTION = "A";
        private const string PROPERTY_MERGE_TRANSACTION = "M";
        private const string UNIVERSAL_MERGE_TRANSACTION = "U";
        private const string FOREIGN_ENROLLMENT_VALIDATION = "FEV";
        private const string PROPERTY_MERGE_VALIDATION = "PMV";
        private const string STOP_CODE_TRANSACTION = "S";
        private const string STOP_CODE_VALIDATION_TRANSACTION = "SCV";
        private const string UNMERGE_INQUIRY_TRANSACTION = "D";
        private const string PROPERTY_UNMERGE_TRANSACTION = "P";
        private const string UNIVERSAL_UNMERGE_TRANSACTION = "!";
        private const string PROPERTY_UNMERGE_VALIDATION = "PUV";
        #endregion

        private readonly IConfiguration _configuration;
        private readonly IBusFactory _bus;

        public TransactionFactory(IConfiguration configuration, IBusFactory busFactory)
        {
            _configuration = configuration;
            _bus = busFactory;
        }

        /// <summary>
        /// Generates the specified transaction.
        /// </summary>
        /// <param name="transaction">The transaction.</param>
        /// <returns></returns>
        public ITransaction Generate(MergeTransactionDetail transaction)
        {
            switch (transaction.Action)
            {
                case MERGE_INQUIRY_TRANSACTION:
                    return new MergeInquiryTransaction(transaction);

                case FOREIGN_ENROLLMENT_TRANSACTION:
                    return new ForeignEnrollmentTransaction(transaction);

                case UNIVERSAL_MERGE_TRANSACTION:
                    return new UniverseMergeTransaction(transaction);

                case PROPERTY_MERGE_TRANSACTION:
                    return new PropertyMergeTransaction(transaction, _configuration, _bus);

                case FOREIGN_ENROLLMENT_VALIDATION:
                    return new ForeignEnrollmentValidationTransaction(transaction);

                case PROPERTY_MERGE_VALIDATION:
                    return new PropertyMergeValidationTransaction(transaction);

                case STOP_CODE_TRANSACTION:
                    return new StopCodeUpdateTransaction(transaction, _configuration, _bus);

                case STOP_CODE_VALIDATION_TRANSACTION:
                    return new StopCodeValidationTransaction(transaction);
                case UNMERGE_INQUIRY_TRANSACTION:
                    return new InquiryUnmergeTransaction(transaction);
                case PROPERTY_UNMERGE_TRANSACTION:
                    return new PropertyUnmergeTransaction(transaction, _configuration, _bus);
                case UNIVERSAL_UNMERGE_TRANSACTION:
                    return new UniverseUnmergeTransaction(transaction);
                case PROPERTY_UNMERGE_VALIDATION:
                    return new PropertyUnmergeValidationTransaction(transaction);
                default:
                    return new UnknownTransaction(transaction);
            }
        }
    }
}

using UnityContainer = ATI.Loyalty.Common.Container;
using ATI.Loyalty.Shared.Interfaces;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using OasisLoyalty.UniMergeService.Business.TransactionFactory;
using ATI.Loyalty.UniMergeService.Shared.Entities;
using ATI.Loyalty.UniMergeService.Shared.Interfaces;
using ATI.Loyalty.UniMergeService.Business.Interfaces;
using ATI.Loyalty.Common.Data2.DAL.Abstractions;
using ATI.Loyalty.Common.Data2.Helper;
using ATI.Loyalty.API.Common.Factory;
using Microsoft.Extensions.Configuration;

namespace OasisLoyalty.UniMergeService.UnitTest.TransactionFactoryTest
{
    [TestClass]
    public class TransactionFactoryTest
    {

        #region Private variables
        private TransactionFactory _transactionFactory = null;
        private MergeTransactionDetail _mergeTransactionDetail = null;
        private Mock<ITransactionStatusUpdater> _transactionStatusUpdater = null;
        private Mock<ILogger> _logger = null;
        private Mock<IUniMergeServiceDAL> _unimergeServiceDAL = null;
        private Mock<IPennUnivDB> _pennUnivDB = null;
        private Mock<IPlayerMergeS2SMessage151> _playerMergeS2SMessage151 = null;
        private Mock<IRepositoryHelper> _repositroyHelper = null;
        private Mock<IConfig> _configDAL = null;
        private static Mock<IBusFactory> _busfactory = null;
        private static Mock<IConfiguration> _configuration = null;
        #endregion

        #region Private constants
        private const string MERGE_INQUIRY_TRANSACTION = "MergeInquiryTransaction";
        private const string FOREIGN_ENROLLMENT_TRANSACTION = "ForeignEnrollmentTransaction";
        private const string PROPERTY_MERGE_TRANSACTION = "PropertyMergeTransaction";
        private const string UNIVERSE_MERGE_TRANSACTION = "UniverseMergeTransaction";
        private const string UNKNOWN_TRANSACTION = "UnknownTransaction";
        private const string TXT_I = "I";
        private const string TXT_M = "M";
        private const string TXT_U = "U";
        private const string TXT_A = "A";
        private const string TXT_UNKNOWN = "UNKNOWN";
        private const string FOREIGN_ENROLLMENT_VALIDATION = "FEV";
        private const string PROPERTY_MERGE_VALIDATION = "PMV";
        private const string FOREIGN_ENROLLMENT_VALIDATION_TRANSACTION = "ForeignEnrollmentValidationTransaction";
        private const string PROPERTY_MERGE_VALIDATION_TRANSACTION = "PropertyMergeValidationTransaction";
        private const string STOPCODE_UPDATE_TRANSACTION = "StopCodeUpdateTransaction";
        private const string STOPCODE_VALIDATION_TRANSACTION = "StopCodeValidationTransaction";
        private const string STOP_CODE_TRANSACTION = "S";
        private const string STOP_CODE_VALIDATION_TRANSACTION = "SCV";
        private const string INQUIRYUNMERGETRANSACTION = "InquiryUnmergeTransaction";
        private const string INQUIRY_UNMERGE_TRANSACTION = "D";
        private const string PROPERTYUNMERGETRANSACTION = "PropertyUnmergeTransaction";
        private const string PROPERTY_UNMERGE_TRANSACTION = "P";
        private const string UNIVERSEUNMERGETRANSACTION = "UniverseUnmergeTransaction";
        private const string UNIVERSE_UNMERGE_TRANSACTION = "!";
        private const string PROPERTYUNMERGEVALIDATIONTRANSACTION = "PropertyUnmergeValidationTransaction";
        private const string PROPERTY_UNMERGE_VALIDATION_TRANSACTION = "PUV";
        #endregion

        #region Test Initialise

        /// <summary>
        /// Initialises this instance.
        /// </summary>
        [TestInitialize]
        public void Initialise()
        {
            _busfactory = new Mock<IBusFactory>();
            _configuration = new Mock<IConfiguration>();
            _transactionFactory = new TransactionFactory(_configuration.Object, _busfactory.Object);
            _mergeTransactionDetail = new MergeTransactionDetail();
            _transactionStatusUpdater = new Mock<ITransactionStatusUpdater>();
            _repositroyHelper = new Mock<IRepositoryHelper>();
            _configDAL = new Mock<IConfig>();
            UnityContainer.Unity.CheckRegistered<ITransactionStatusUpdater>(_transactionStatusUpdater.Object);
            _logger = new Mock<ILogger>();
            UnityContainer.Unity.CheckRegistered<ILogger>(_logger.Object);
            _unimergeServiceDAL = new Mock<IUniMergeServiceDAL>();
            UnityContainer.Unity.CheckRegistered<IUniMergeServiceDAL>(_unimergeServiceDAL.Object);
            UnityContainer.Unity.RegisterInstance<IUniMergeServiceDAL>(_unimergeServiceDAL.Object);
            _pennUnivDB = new Mock<IPennUnivDB>();
            UnityContainer.Unity.CheckRegistered<IPennUnivDB>(_pennUnivDB.Object);
            _playerMergeS2SMessage151 = new Mock<IPlayerMergeS2SMessage151>();
            UnityContainer.Unity.CheckRegistered<IPlayerMergeS2SMessage151>(_playerMergeS2SMessage151.Object);
            UnityContainer.Unity.CheckRegistered<IRepositoryHelper>(_repositroyHelper.Object);
            UnityContainer.Unity.CheckRegistered<IConfig>(_configDAL.Object);
        }
        #endregion

        #region Test Methods

        /// <summary>
        /// Executes the when generate returns inquiry merge as action.
        /// </summary>
        [TestMethod]
        public void Execute_When_Generate_Returns_InquiryMerge_As_Action()
        {
            //Arrange
            _mergeTransactionDetail.Action = TXT_I;

            //Act
            var transaction = _transactionFactory.Generate(_mergeTransactionDetail);

            //Assert
            Assert.IsNotNull(transaction.GetType().ToString());
            Assert.IsTrue(transaction.GetType().ToString().Contains(MERGE_INQUIRY_TRANSACTION));
        }

        /// <summary>
        /// Executes the when generate returns foreign enroll as action.
        /// </summary>
        [TestMethod]
        public void Execute_When_Generate_Returns_ForeignEnroll_As_Action()
        {
            //Arrange
            _mergeTransactionDetail.Action = TXT_A;

            //Act
            var transaction = _transactionFactory.Generate(_mergeTransactionDetail);

            //Assert
            Assert.IsNotNull(transaction.GetType().ToString());
            Assert.IsTrue(transaction.GetType().ToString().Contains(FOREIGN_ENROLLMENT_TRANSACTION));
        }

        /// <summary>
        /// Executes the when generate returns property merge as action.
        /// </summary>
        [TestMethod]
        public void Execute_When_Generate_Returns_PropertyMerge_As_Action()
        {
            //Arrange
            _mergeTransactionDetail.Action = TXT_M;

            //Act
            //var transaction = _transactionFactory.Generate(_mergeTransactionDetail);

            ////Assert
            //Assert.IsNotNull(transaction.GetType().ToString());
            //Assert.IsTrue(transaction.GetType().ToString().Contains(PROPERTY_MERGE_TRANSACTION));
        }

        /// <summary>
        /// Executes the when generate returns universe merge as action.
        /// </summary>
        [TestMethod]
        public void Execute_When_Generate_Returns_UniverseMerge_As_Action()
        {
            //Arrange
            _mergeTransactionDetail.Action = TXT_U;
            _playerMergeS2SMessage151.Setup(x=> x.SendMergeToServiceBus(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<long>())).Returns(true);
            //Act
            var transaction = _transactionFactory.Generate(_mergeTransactionDetail);

            //Assert
            Assert.IsNotNull(transaction.GetType().ToString());
            Assert.IsTrue(transaction.GetType().ToString().Contains(UNIVERSE_MERGE_TRANSACTION));
        }

        /// <summary>
        /// Executes the when generate returns unknown transaction as action.
        /// </summary>
        [TestMethod]
        public void Execute_When_Generate_Returns_UnknownTransaction_As_Action()
        {
            //Arrange
            _mergeTransactionDetail.Action = TXT_UNKNOWN;

            //Act
            var transaction = _transactionFactory.Generate(_mergeTransactionDetail);

            //Assert
            Assert.IsNotNull(transaction.GetType().ToString());
            Assert.IsTrue(transaction.GetType().ToString().Contains(UNKNOWN_TRANSACTION));
        }

        /// <summary>
        /// Executes the when generate returns foreign enrollment validation as action.
        /// </summary>
        [TestMethod]
        public void Execute_When_Generate_Returns_ForeignEnrollmentValidation_As_Action()
        {
            //Arrange
            _mergeTransactionDetail.Action = FOREIGN_ENROLLMENT_VALIDATION;

            //Act
            var transaction = _transactionFactory.Generate(_mergeTransactionDetail);

            //Assert
            Assert.IsNotNull(transaction.GetType().ToString());
            Assert.IsTrue(transaction.GetType().ToString().Contains(FOREIGN_ENROLLMENT_VALIDATION_TRANSACTION));
        }

        /// <summary>
        /// Executes the when generate returns property merge validation as action.
        /// </summary>
        [TestMethod]
        public void Execute_When_Generate_Returns_PropertyMergeValidation_As_Action()
        {
            //Arrange
            _mergeTransactionDetail.Action = PROPERTY_MERGE_VALIDATION;

            //Act
            var transaction = _transactionFactory.Generate(_mergeTransactionDetail);

            //Assert
            Assert.IsNotNull(transaction.GetType().ToString());
            Assert.IsTrue(transaction.GetType().ToString().Contains(PROPERTY_MERGE_VALIDATION_TRANSACTION));
        }

        [TestMethod]
        public void Execute_When_Generate_Returns_StopCodeUpdateTransaction_As_Action()
        {
            //Arrange
            _mergeTransactionDetail.Action = STOP_CODE_TRANSACTION;

            //Act
            var transaction = _transactionFactory.Generate(_mergeTransactionDetail);

            //Assert
            Assert.IsNotNull(transaction.GetType().ToString());
            Assert.IsTrue(transaction.GetType().ToString().Contains(STOPCODE_UPDATE_TRANSACTION));
        }

        [TestMethod]
        public void Execute_When_Generate_Returns_StopCodeValidateTransaction_As_Action()
        {
            //Arrange
            _mergeTransactionDetail.Action = STOP_CODE_VALIDATION_TRANSACTION;

            //Act
            var transaction = _transactionFactory.Generate(_mergeTransactionDetail);

            //Assert
            Assert.IsNotNull(transaction.GetType().ToString());
            Assert.IsTrue(transaction.GetType().ToString().Contains(STOPCODE_VALIDATION_TRANSACTION));
        }

        [TestMethod]
        public void Execute_When_Generate_Returns_InquiryUnmergeTransaction_As_Action()
        {
            //Arrange
            _mergeTransactionDetail.Action = INQUIRY_UNMERGE_TRANSACTION;

            //Act
            var transaction = _transactionFactory.Generate(_mergeTransactionDetail);

            //Assert
            Assert.IsNotNull(transaction.GetType().ToString());
            Assert.IsTrue(transaction.GetType().ToString().Contains(INQUIRYUNMERGETRANSACTION));
        }

        [TestMethod]
        public void Execute_When_Generate_Returns_PropertyUnmergeTransaction_As_Action()
        {
            //Arrange
            _mergeTransactionDetail.Action = PROPERTY_UNMERGE_TRANSACTION;

            //Act
            var transaction = _transactionFactory.Generate(_mergeTransactionDetail);

            //Assert
            Assert.IsNotNull(transaction.GetType().ToString());
            Assert.IsTrue(transaction.GetType().ToString().Contains(PROPERTYUNMERGETRANSACTION));
        }


        [TestMethod]
        public void Execute_When_Generate_Returns_UniverseUnmergeTransaction_As_Action()
        {
            //Arrange
            _mergeTransactionDetail.Action = UNIVERSE_UNMERGE_TRANSACTION;

            //Act
            var transaction = _transactionFactory.Generate(_mergeTransactionDetail);

            //Assert
            Assert.IsNotNull(transaction.GetType().ToString());
            Assert.IsTrue(transaction.GetType().ToString().Contains(UNIVERSEUNMERGETRANSACTION));
        }

        [TestMethod]
        public void Execute_When_Generate_Returns_PropertyUnmergeValidationTransaction_As_Action()
        {
            //Arrange
            _mergeTransactionDetail.Action = PROPERTY_UNMERGE_VALIDATION_TRANSACTION;

            //Act
            var transaction = _transactionFactory.Generate(_mergeTransactionDetail);

            //Assert
            Assert.IsNotNull(transaction.GetType().ToString());
            Assert.IsTrue(transaction.GetType().ToString().Contains(PROPERTYUNMERGEVALIDATIONTRANSACTION));
        }

        #endregion

        #region Test Cleanup

        /// <summary>
        /// Cleanups this instance.
        /// </summary>
        [TestCleanup]
        public void Cleanup()
        {
            _mergeTransactionDetail = null;
            _transactionFactory = null;
            _transactionStatusUpdater = null;
        }
        #endregion
    }
}

using ATI.Loyalty.Common.Container;
using ATI.Loyalty.Common.Data;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Shared.Interfaces;
using ATI.Loyalty.UniMergeService.Shared;
using ATI.Loyalty.UniMergeService.Shared.Entities;
using ATI.Loyalty.UniMergeService.Shared.Interfaces;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using OasisLoyalty.UniMergeService.Business.Transactions;

namespace ATI.Loyalty.UniMergeService.UnitTest.TransactionsTest
{
    [TestClass]
    public class PropertyUnmergeTransactionTest
    {
        //private static Mock<MergeTransactionDetail> _mergeTrasanction;
        private static PropertyUnmergeTransaction _propertyUnmergeTransaction;
        private static Mock<ITransactionStatusUpdater> _transactionStatus;
        private static Mock<IUniMergeServiceDAL> _uniMergeService;
        private static Mock<ILogger> _logger;
        private static Mock<PennUnivDBDB> _pennUnivDB;
        [TestInitialize]
        public void Initialize()
        {
            _pennUnivDB = new Mock<PennUnivDBDB>();
            _logger = new Mock<ILogger>();
            _transactionStatus = new Mock<ITransactionStatusUpdater>();
            _uniMergeService = new Mock<IUniMergeServiceDAL>();
            Unity.CheckRegistered<ITransactionStatusUpdater>(_transactionStatus.Object);
            Unity.CheckRegistered<IUniMergeServiceDAL>(_uniMergeService.Object);
            Unity.CheckRegistered<ILogger>(_logger.Object);
            _propertyUnmergeTransaction = new PropertyUnmergeTransaction(new MergeTransactionDetail { MergeEnquirySessionId = 5});


        }

        [TestMethod]
        public void Test_Process()
        {
            //Arrange
            var configValue = ApplicationVariables.PushEnginePlayerModConfig = ApplicationVariables.PushEnginePropertyModConfig = new UC_X_Config();

            //Act
            bool result = _propertyUnmergeTransaction.Process();

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(false, result);
        }

        [TestMethod]
        public void Test_SetError()
        {
            //Arrange
            _transactionStatus.Setup(x => x.SetError(It.IsAny<long>()));

            //Act
            _propertyUnmergeTransaction.SetError();

            //Assert
            Assert.IsTrue(true);
        }

        [TestMethod]
        public void Test_SetInProcess()
        {
            //Arrange
            _transactionStatus.Setup(x => x.SetInProcess(It.IsAny<long>()));

            //Act
            _propertyUnmergeTransaction.SetInProcess();

            //Assert
            Assert.IsTrue(true);
        }

    }
}

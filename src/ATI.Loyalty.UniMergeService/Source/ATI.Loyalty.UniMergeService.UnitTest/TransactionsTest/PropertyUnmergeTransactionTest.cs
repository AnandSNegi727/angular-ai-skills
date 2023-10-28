using UnityContainer = ATI.Loyalty.Common.Container;
using ATI.Loyalty.Common.Data2.DAL.Repositories;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Shared.Interfaces;
using ATI.Loyalty.UniMergeService.Shared;
using ATI.Loyalty.UniMergeService.Shared.Entities;
using ATI.Loyalty.UniMergeService.Shared.Interfaces;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using OasisLoyalty.UniMergeService.Business.Transactions;
using ATI.Loyalty.Common.Data2.Helper;
using ATI.Loyalty.API.Common.Factory;
using Microsoft.Extensions.Configuration;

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
        private static Mock<PennUnivDB> _pennUnivDB;
        private static Mock<IRepositoryHelper> _repositoryHelper;
        private static Mock<IBusFactory> _busfactory;
        private static Mock<IConfiguration> _configuration;
        [TestInitialize]
        public void Initialize()
        {
            _pennUnivDB = new Mock<PennUnivDB>();
            _logger = new Mock<ILogger>();
            _transactionStatus = new Mock<ITransactionStatusUpdater>();
            _uniMergeService = new Mock<IUniMergeServiceDAL>();
            _repositoryHelper = new Mock<IRepositoryHelper>();
            _busfactory = new Mock<IBusFactory>();
            _configuration = new Mock<IConfiguration>();
            UnityContainer.Unity.CheckRegistered<IRepositoryHelper>(_repositoryHelper.Object);
            UnityContainer.Unity.CheckRegistered<ITransactionStatusUpdater>(_transactionStatus.Object);
            UnityContainer.Unity.CheckRegistered<IUniMergeServiceDAL>(_uniMergeService.Object);
            UnityContainer.Unity.CheckRegistered<ILogger>(_logger.Object);
            _propertyUnmergeTransaction = new PropertyUnmergeTransaction(new MergeTransactionDetail { MergeEnquirySessionId = 5}, _configuration.Object ,_busfactory.Object);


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

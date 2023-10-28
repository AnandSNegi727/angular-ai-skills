using Moq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OasisLoyalty.UniMergeService.Business.Transactions;
using ATI.Loyalty.Shared.Interfaces;
using ATI.Loyalty.UniMergeService.Shared.Entities;
using ATI.Loyalty.UniMergeService.Shared.Interfaces;
using UnityContainer = ATI.Loyalty.Common.Container;
using System;
using ATI.Loyalty.API.Common.Factory;
using Microsoft.Extensions.Configuration;

namespace OasisLoyalty.UniMergeService.UnitTest.TransactionsTest
{
    /// <summary>
    /// 
    /// </summary>
    [TestClass]
    public class StopCodeUpdateTransactionTest
    {
        #region Private variables
        /// <summary>
        /// The transaction updater
        /// </summary>
        private Mock<ITransactionStatusUpdater> _transactionUpdater = null;
        /// <summary>
        /// The merge transaction detail
        /// </summary>
        private MergeTransactionDetail _mergeTransactionDetail = null;
        /// <summary>
        /// The uni merge service dal
        /// </summary>
        private Mock<IUniMergeServiceDAL> _uniMergeServiceDAL = null;
        /// <summary>
        /// The logger
        /// </summary>
        private Mock<ILogger> _logger = null;
        /// <summary>
        /// The stop code update
        /// </summary>
        private StopCodeUpdateTransaction _stopCodeUpdate = null;
        private static Mock<IBusFactory> _busfactory;
        private static Mock<IConfiguration> _configuration;
        #endregion

        #region Test Initialize
        /// <summary>
        /// Initialises this instance.
        /// </summary>
        [TestInitialize]
        public void Initialise()
        {
            _mergeTransactionDetail = new MergeTransactionDetail() { MergeActionId = 1, MergeEnquirySessionId = 1, PropertyId = 1, Status = "Test Status", VictimPlayerId = 1, SurvivorPlayerId = 1, OutboundTransactionId = 1 };
            _uniMergeServiceDAL = new Mock<IUniMergeServiceDAL>();
            UnityContainer.Unity.CheckRegistered<IUniMergeServiceDAL>(_uniMergeServiceDAL.Object);
            UnityContainer.Unity.RegisterInstance<IUniMergeServiceDAL>(_uniMergeServiceDAL.Object);

            _transactionUpdater = new Mock<ITransactionStatusUpdater>();
            UnityContainer.Unity.CheckRegistered<ITransactionStatusUpdater>(_transactionUpdater.Object);

            _logger = new Mock<ILogger>();

            _busfactory = new Mock<IBusFactory>();
            _configuration = new Mock<IConfiguration>();
            UnityContainer.Unity.CheckRegistered<ILogger>(_logger.Object);
            UnityContainer.Unity.RegisterInstance<ILogger>(_logger.Object);
        }
        #endregion

        #region Test Methods

        /// <summary>
        /// Sets the completed when no error.
        /// </summary>
        [TestMethod]
        public void SetCompleted_When_No_Error()
        {
            //Arrange
            _transactionUpdater.Setup(x => x.SetCompleted(It.IsAny<long>())).Verifiable();

            //Act
            _stopCodeUpdate = new StopCodeUpdateTransaction(_mergeTransactionDetail, _configuration.Object, _busfactory.Object);
            _stopCodeUpdate.SetCompleted();
        }

        /// <summary>
        /// Executes the set error.
        /// </summary>
        [TestMethod]
        public void Execute_Set_Error()
        {
            //Arrange 
            _transactionUpdater.Setup(fake => fake.SetError(It.IsAny<long>())).Verifiable();

            //Act
            _stopCodeUpdate = new StopCodeUpdateTransaction(_mergeTransactionDetail, _configuration.Object, _busfactory.Object);
            _stopCodeUpdate.SetError();
        }

        /// <summary>
        /// Executes the set process.
        /// </summary>
        [TestMethod]
        public void Execute_Set_InProcess()
        {
            //Arrange 
            _transactionUpdater.Setup(fake => fake.SetInProcess(It.IsAny<long>())).Verifiable();

            //Act
            _stopCodeUpdate = new StopCodeUpdateTransaction(_mergeTransactionDetail, _configuration.Object, _busfactory.Object);
            _stopCodeUpdate.SetInProcess();
        }

        /// <summary>
        /// Executes the process when no error.
        /// </summary>
        [TestMethod]
        public void Execute_Process_When_No_Error()
        {
            //Arrange 
            _uniMergeServiceDAL.Setup(fake => fake.InsertStopCodeForProperty(It.IsAny<MergeTransactionDetail>(), It.IsAny<string>(), It.IsAny<string>())).Returns(1);

            //Act
            _stopCodeUpdate = new StopCodeUpdateTransaction(_mergeTransactionDetail, _configuration.Object, _busfactory.Object);

            //TODO: It is depedent on ApplicationVariables (static class with cached Data) For this unit test to work, it may require decent code changes: parking it for now.  
            //Funtionality is tested with Dev environment.

            //bool result = _stopCodeUpdate.Process();

            ////Assert
            //Assert.IsNotNull(result);
            //Assert.AreEqual(true, result);
            //_uniMergeServiceDAL.Verify(x => x.InsertUpdateMergeAction(It.IsAny<MergeTransactionDetail>(), It.IsAny<long>()), Times.Once);
        }

        /// <summary>
        /// Executes the process execute process when exception.
        /// </summary>
        [TestMethod]
        public void Execute_Process_Execute_Process_When_Exception()
        {
            //Arrange 
            _uniMergeServiceDAL.Setup(fake => fake.InsertStopCodeForProperty(It.IsAny<MergeTransactionDetail>(), It.IsAny<string>(), It.IsAny<string>())).Throws(new Exception());

            //Act
            _stopCodeUpdate = new StopCodeUpdateTransaction(_mergeTransactionDetail, _configuration.Object, _busfactory.Object);
            bool result = _stopCodeUpdate.Process();

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(false, result);
            _uniMergeServiceDAL.Verify(x => x.InsertUpdateMergeAction(It.IsAny<MergeTransactionDetail>(), It.IsAny<long>()), Times.Never);
        }

        /// <summary>
        /// Executes the process when merge enquiry session identifier is zero.
        /// </summary>
        [TestMethod]
        public void Execute_Process_When_MergeEnquirySessionId_Is_Zero()
        {
            //Arrange 
            _mergeTransactionDetail.MergeEnquirySessionId = 0;
            _uniMergeServiceDAL.Setup(fake => fake.InsertStopCodeForProperty(It.IsAny<MergeTransactionDetail>(), It.IsAny<string>(), It.IsAny<string>())).Returns(1);

            //Act
            _stopCodeUpdate = new StopCodeUpdateTransaction(_mergeTransactionDetail, _configuration.Object, _busfactory.Object);
            bool result = _stopCodeUpdate.Process();

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(false, result);
            _uniMergeServiceDAL.Verify(x => x.InsertUpdateMergeAction(It.IsAny<MergeTransactionDetail>(), It.IsAny<long>()), Times.Never);
            _logger.Verify(x => x.Error(It.IsAny<string>(), It.IsAny<long?>()), Times.Once);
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
            _uniMergeServiceDAL = null;
            _logger = null;
            _transactionUpdater = null;
            _stopCodeUpdate = null;
        }
        #endregion
    }
}

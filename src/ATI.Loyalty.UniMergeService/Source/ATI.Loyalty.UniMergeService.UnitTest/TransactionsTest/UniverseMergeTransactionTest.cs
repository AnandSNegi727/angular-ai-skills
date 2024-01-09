using Moq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OasisLoyalty.UniMergeService.Business.Transactions;
using ATI.Loyalty.Shared.Interfaces;
using UnityContainer = ATI.Loyalty.Common.Container;
using ATI.Loyalty.UniMergeService.Shared.Entities;
using ATI.Loyalty.UniMergeService.Shared.Interfaces;
using System;
using System.Collections.Generic;
using ATI.Loyalty.UniMergeService.Business.Interfaces;

namespace OasisLoyalty.UniMergeService.UnitTest.TransactionsTest
{
    [TestClass]
    public class UniverseMergeTransactionTest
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
        /// The unimerge service dal
        /// </summary>
        private Mock<IUniMergeServiceDAL> _unimergeServiceDAL = null;
        /// <summary>
        /// The logger
        /// </summary>
        private Mock<ILogger> _logger = null;
        /// <summary>
        /// The merge inquiry transaction
        /// </summary>
        private UniverseMergeTransaction _universeMergeTransaction = null;

        private Mock<IPlayerMergeS2SMessage151> _playerMergeS2SMessage151 = null;

        #endregion

        #region Test Initialise

        /// <summary>
        /// Initialises this instance.
        /// </summary>
        [TestInitialize]
        public void Initialise()
        {
            _mergeTransactionDetail = new MergeTransactionDetail();

            _transactionUpdater = new Mock<ITransactionStatusUpdater>();
            UnityContainer.Unity.CheckRegistered<ITransactionStatusUpdater>(_transactionUpdater.Object);

            _unimergeServiceDAL = new Mock<IUniMergeServiceDAL>();
            UnityContainer.Unity.CheckRegistered<IUniMergeServiceDAL>(_unimergeServiceDAL.Object);
            UnityContainer.Unity.RegisterInstance<IUniMergeServiceDAL>(_unimergeServiceDAL.Object);

            _logger = new Mock<ILogger>();
            UnityContainer.Unity.CheckRegistered<ILogger>(_logger.Object);

            _playerMergeS2SMessage151 = new Mock<IPlayerMergeS2SMessage151>();
            UnityContainer.Unity.CheckRegistered<IPlayerMergeS2SMessage151>(_playerMergeS2SMessage151.Object);
            UnityContainer.Unity.RegisterInstance<IPlayerMergeS2SMessage151>(_playerMergeS2SMessage151.Object);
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
            _universeMergeTransaction = new UniverseMergeTransaction(_mergeTransactionDetail);
            _universeMergeTransaction.SetCompleted();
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
            _universeMergeTransaction = new UniverseMergeTransaction(_mergeTransactionDetail);
            _universeMergeTransaction.SetError();
        }

        /// <summary>
        /// Executes the set process.
        /// </summary>
        [TestMethod]
        public void Execute_Set_Process()
        {
            //Arrange 
            _transactionUpdater.Setup(fake => fake.SetInProcess(It.IsAny<long>())).Verifiable();

            //Act
            _universeMergeTransaction = new UniverseMergeTransaction(_mergeTransactionDetail);
            _universeMergeTransaction.SetInProcess();
        }

        /// <summary>
        /// Executes the process when process returns true.
        /// </summary>
        [TestMethod]
        public void Execute_Process_When_Process_Returns_True()
        {
            //Arrange
            _unimergeServiceDAL.Setup(fake => fake.MergeStopCode(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>())).Returns(true);
            _unimergeServiceDAL.Setup(fake => fake.MergePlayerInfo(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>())).Returns(true);
            _unimergeServiceDAL.Setup(fake => fake.MergePlayerEBBuckets(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<long>())).Returns(true);
            _unimergeServiceDAL.Setup(fake => fake.MergeTierPoints(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<bool>())).Returns(true);
            _unimergeServiceDAL.Setup(fake => fake.MergePlayerHosts(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>())).Returns(true);
            _unimergeServiceDAL.Setup(fake => fake.MergeEventBlock(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>())).Returns(true);
            _unimergeServiceDAL.Setup(fake => fake.MergeTransportationManagement(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>())).Returns(true);
            _unimergeServiceDAL.Setup(fake => fake.MergeStatus(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>())).Returns(true);
            _unimergeServiceDAL.Setup(fake => fake.MergePlay(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>())).Returns(true);
            _unimergeServiceDAL.Setup(fake => fake.RebuildTrips(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>())).Returns(true);
            _unimergeServiceDAL.Setup(fake => fake.GetConfigDetailsByConfigCode(It.IsAny<string>())).Returns("Y");
            _unimergeServiceDAL.Setup(fake => fake.GetStopCodePropertyList(It.IsAny<long>())).Returns(new List<long> { 1, 2 });
            _unimergeServiceDAL.Setup(fake => fake.MergeErrorFlag_Mrg(It.IsAny<long>(), It.IsAny<bool>(), It.IsAny<string>()));
            _unimergeServiceDAL.Setup(fake => fake.ReprocessPlayerRunningBalances(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>())).Returns(true);
            _unimergeServiceDAL.Setup(fake => fake.ReprocessPlayerRunningBalancesAwardOffers(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>())).Returns(true);
            _unimergeServiceDAL.Setup(fake => fake.MergeErrorFlag_Mrg(It.IsAny<long>(), It.IsAny<bool>(), It.IsAny<string>()));
            _playerMergeS2SMessage151.Setup(fake => fake.SendMergeToServiceBus(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<long>())).Returns(true);
            //Act
            _universeMergeTransaction = new UniverseMergeTransaction(_mergeTransactionDetail);
            bool result = _universeMergeTransaction.Process();

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(true, result);
        }

        /// <summary>
        /// Executes the process when process returns false.
        /// </summary>
        [TestMethod]
        public void Execute_Process_When_Process_Returns_False()
        {
            //Arrange
            _unimergeServiceDAL.Setup(x => x.MergeStopCode(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>())).Throws(new Exception { Source = "Moq" });

            //Act
            _universeMergeTransaction = new UniverseMergeTransaction(_mergeTransactionDetail);
            bool result = _universeMergeTransaction.Process();

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(false, result);
        }

        /// <summary>
        /// Executes the process when send stop code is yes.
        /// </summary>
        [TestMethod]
        public void Execute_Process_When_SendStopCode_Is_YES()
        {
            //Arrange
            _unimergeServiceDAL.Setup(fake => fake.MergeStopCode(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>())).Returns(true);
            _unimergeServiceDAL.Setup(fake => fake.MergePlayerInfo(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>())).Returns(true);
            _unimergeServiceDAL.Setup(fake => fake.MergePlayerEBBuckets(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<long>())).Returns(true);
            _unimergeServiceDAL.Setup(fake => fake.MergeTierPoints(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<bool>())).Returns(true);
            _unimergeServiceDAL.Setup(fake => fake.MergePlayerHosts(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>())).Returns(true);
            _unimergeServiceDAL.Setup(fake => fake.MergeEventBlock(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>())).Returns(true);
            _unimergeServiceDAL.Setup(fake => fake.MergeTransportationManagement(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>())).Returns(true);
            _unimergeServiceDAL.Setup(fake => fake.MergeStatus(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>())).Returns(true);
            _unimergeServiceDAL.Setup(fake => fake.MergePlay(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>())).Returns(true);
            _unimergeServiceDAL.Setup(fake => fake.RebuildTrips(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>())).Returns(true);
            _unimergeServiceDAL.Setup(fake => fake.GetConfigDetailsByConfigCode(It.IsAny<string>())).Returns("Y");
            _unimergeServiceDAL.Setup(fake => fake.GetStopCodePropertyList(It.IsAny<long>())).Returns(new List<long> { 1, 2 });
            _unimergeServiceDAL.Setup(fake => fake.MergeErrorFlag_Mrg(It.IsAny<long>(), It.IsAny<bool>(), It.IsAny<string>()));
            _unimergeServiceDAL.Setup(fake => fake.ReprocessPlayerRunningBalances(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>())).Returns(true);
            _unimergeServiceDAL.Setup(fake => fake.ReprocessPlayerRunningBalancesAwardOffers(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>())).Returns(true);
            _playerMergeS2SMessage151.Setup(x => x.SendMergeToServiceBus(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<long>())).Returns(true);
            //Act
            _universeMergeTransaction = new UniverseMergeTransaction(_mergeTransactionDetail);
            bool result = _universeMergeTransaction.Process();

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(true, result);
            _unimergeServiceDAL.Verify(x => x.InsertUpdateMergeAction(It.IsAny<MergeTransactionDetail>(), It.IsAny<long>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Executes the process when send stop code is no.
        /// </summary>
        [TestMethod]
        public void Execute_Process_When_SendStopCode_Is_NO()
        {
            //Arrange
            _mergeTransactionDetail.MassMergeId = 1;
            _unimergeServiceDAL.Setup(fake => fake.MergeStopCode(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>())).Returns(true);
            _unimergeServiceDAL.Setup(fake => fake.MergePlayerInfo(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>())).Returns(true);
            _unimergeServiceDAL.Setup(fake => fake.MergePlayerEBBuckets(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<long>())).Returns(true);
            _unimergeServiceDAL.Setup(fake => fake.MergeTierPoints(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<bool>())).Returns(true);
            _unimergeServiceDAL.Setup(fake => fake.MergePlayerHosts(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>())).Returns(true);
            _unimergeServiceDAL.Setup(fake => fake.MergeEventBlock(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>())).Returns(true);
            _unimergeServiceDAL.Setup(fake => fake.MergeTransportationManagement(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>())).Returns(true);
            _unimergeServiceDAL.Setup(fake => fake.MergeStatus(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>())).Returns(true);
            _unimergeServiceDAL.Setup(fake => fake.MergePlay(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>())).Returns(true);
            _unimergeServiceDAL.Setup(fake => fake.RebuildTrips(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>())).Returns(true);
            _unimergeServiceDAL.Setup(fake => fake.GetConfigDetailsByConfigCode(It.IsAny<string>())).Returns("N");
            _unimergeServiceDAL.Setup(fake => fake.MergeErrorFlag_Mrg(It.IsAny<long>(), It.IsAny<bool>(), It.IsAny<string>()));
            _unimergeServiceDAL.Setup(fake => fake.ReprocessPlayerRunningBalances(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>())).Returns(true);
            _unimergeServiceDAL.Setup(fake => fake.ReprocessPlayerRunningBalancesAwardOffers(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>())).Returns(true);
            _playerMergeS2SMessage151.Setup(x => x.SendMergeToServiceBus(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<long>())).Returns(true);
            //Act
            _universeMergeTransaction = new UniverseMergeTransaction(_mergeTransactionDetail);
            bool result = _universeMergeTransaction.Process();

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(true, result);
            _unimergeServiceDAL.Verify(x => x.InsertUpdateMergeAction(It.IsAny<MergeTransactionDetail>(), It.IsAny<long>()), Times.Never);
            _unimergeServiceDAL.Verify(x => x.InsertMergeSessionValues(It.IsAny<string>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<long>(), It.IsAny<DateTimeOffset>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>()), Times.Once);
        }

        /// <summary>
        /// Executes the process when send stop code is yes and get stop code property list throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_Process_When_SendStopCode_Is_YES_And_GetStopCodePropertyList_ThrowsException()
        {
            //Arrange
            _unimergeServiceDAL.Setup(fake => fake.MergeStopCode(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>())).Returns(true);
            _unimergeServiceDAL.Setup(fake => fake.MergePlayerInfo(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>())).Returns(true);
            _unimergeServiceDAL.Setup(fake => fake.MergePlayerEBBuckets(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<long>())).Returns(true);
            _unimergeServiceDAL.Setup(fake => fake.MergeTierPoints(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<bool>())).Returns(true);
            _unimergeServiceDAL.Setup(fake => fake.MergePlayerHosts(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>())).Returns(true);
            _unimergeServiceDAL.Setup(fake => fake.MergeEventBlock(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>())).Returns(true);
            _unimergeServiceDAL.Setup(fake => fake.MergeTransportationManagement(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>())).Returns(true);
            _unimergeServiceDAL.Setup(fake => fake.MergeStatus(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>())).Returns(true);
            _unimergeServiceDAL.Setup(fake => fake.MergePlay(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>())).Returns(true);
            _unimergeServiceDAL.Setup(fake => fake.RebuildTrips(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>())).Returns(true);
            _unimergeServiceDAL.Setup(fake => fake.GetConfigDetailsByConfigCode(It.IsAny<string>())).Returns("Y");
            _unimergeServiceDAL.Setup(fake => fake.GetStopCodePropertyList(It.IsAny<long>())).Throws(new Exception());

            //Act
            _universeMergeTransaction = new UniverseMergeTransaction(_mergeTransactionDetail);
            bool result = _universeMergeTransaction.Process();

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(false, result);
        }
        #endregion

        #region Test Cleanup

        /// <summary>
        /// Cleanups this instance.
        /// </summary>
        [TestCleanup]
        public void Cleanup()
        {
            _transactionUpdater = null;
            _mergeTransactionDetail = null;
            _universeMergeTransaction = null;
            _unimergeServiceDAL = null;
            _logger = null;
            _playerMergeS2SMessage151 = null;
        }
        #endregion

    }
}

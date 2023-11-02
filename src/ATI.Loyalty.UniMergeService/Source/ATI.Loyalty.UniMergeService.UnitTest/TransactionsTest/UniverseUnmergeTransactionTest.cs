using UnityContainer = ATI.Loyalty.Common.Container;
using ATI.Loyalty.Shared.Interfaces;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using OasisLoyalty.UniMergeService.Business.Transactions;
using ATI.Loyalty.UniMergeService.Shared.Entities;
using ATI.Loyalty.UniMergeService.Shared.Interfaces;
using System;
using System.Collections.Generic;
using ATI.Loyalty.UniMergeService.Business.Interfaces;

namespace OasisLoyalty.UniMergeService.UnitTest.TransactionsTest
{
    [TestClass]
    public class UniverseUnmergeTransactionTest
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
        private UniverseUnmergeTransaction _universeUnMergeTransaction = null;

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
            UnityContainer.Unity.RegisterInstance<ILogger>(_logger.Object);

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
            _universeUnMergeTransaction = new UniverseUnmergeTransaction(_mergeTransactionDetail);
            _universeUnMergeTransaction.SetCompleted();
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
            _universeUnMergeTransaction = new UniverseUnmergeTransaction(_mergeTransactionDetail);
            _universeUnMergeTransaction.SetError();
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
            _universeUnMergeTransaction = new UniverseUnmergeTransaction(_mergeTransactionDetail);
            _universeUnMergeTransaction.SetInProcess();
        }

        /// <summary>
        /// Executes the process when process returns true.
        /// </summary>
        [TestMethod]
        public void Execute_Process_When_Process_Returns_True()
        {
            //Arrange
            _unimergeServiceDAL.Setup(fake => fake.UnMergePersonalInfo(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>())).Returns(true);
            _unimergeServiceDAL.Setup(fake => fake.UnMergePlayerEBBuckets(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<long>())).Returns(true);
            _unimergeServiceDAL.Setup(fake => fake.MergeTierPoints(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<bool>())).Returns(true);
            _unimergeServiceDAL.Setup(fake => fake.RebuildTrips(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>())).Returns(true);
            _unimergeServiceDAL.Setup(fake => fake.MergeErrorFlag_Mrg(It.IsAny<long>(), It.IsAny<bool>(), It.IsAny<string>()));
            _unimergeServiceDAL.Setup(fake => fake.GetUniversalPlayerID(It.IsAny<long>())).Returns("ABC");
            _unimergeServiceDAL.Setup(fake => fake.ReprocessPlayerRunningBalances(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>())).Returns(true);
            _unimergeServiceDAL.Setup(fake => fake.ReprocessPlayerRunningBalancesAwardOffers(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>())).Returns(true);
            _playerMergeS2SMessage151.Setup(fake => fake.SendMergeToServiceBus(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<long>())).Returns(true);
            //Act
            _universeUnMergeTransaction = new UniverseUnmergeTransaction(_mergeTransactionDetail);
            bool result = _universeUnMergeTransaction.Process();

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
            _unimergeServiceDAL.Setup(x => x.MergeTierPoints(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<bool>())).Throws(new Exception { Source = "Moq" });

            //Act
            _universeUnMergeTransaction = new UniverseUnmergeTransaction(_mergeTransactionDetail);
            bool result = _universeUnMergeTransaction.Process();

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(false, result);
        }

        //Achievers are not used anymore in 2.0 unmerge

        //[TestMethod]
        //public void Execute_Process_When_UnMergeAchievers_ThrowsException()
        //{
        //    //Arrange
        //    _unimergeServiceDAL.Setup(fake => fake.UnMergeAchievers(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>())).Throws(new Exception { Source="Moq"});
        //    _unimergeServiceDAL.Setup(fake => fake.UnMergeBuckets(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>()));
        //    _unimergeServiceDAL.Setup(fake => fake.UnMergeCompPoints(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>()));
        //    _unimergeServiceDAL.Setup(fake => fake.UnMergePersonalInfo(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>()));
        //    _unimergeServiceDAL.Setup(fake => fake.UnMergePromo(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>()));
        //    _unimergeServiceDAL.Setup(fake => fake.UnMergePromotions(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>()));
        //    _unimergeServiceDAL.Setup(fake => fake.UnMergeRatingTrips(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>()));
        //    _unimergeServiceDAL.Setup(fake => fake.UnMergeTierPoints(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>()));
        //    _unimergeServiceDAL.Setup(fake => fake.GetConfigDetailsByConfigCode(It.IsAny<string>())).Returns("Y");
        //    _unimergeServiceDAL.Setup(fake => fake.GetStopCodePropertyList(It.IsAny<long>())).Returns(new List<long> { 1, 2 });

        //    //Act
        //    _universeUnMergeTransaction = new UniverseUnmergeTransaction(_mergeTransactionDetail);
        //    bool result = _universeUnMergeTransaction.Process();

        //    //Assert
        //    Assert.IsNotNull(result);
        //    Assert.AreEqual(false, result);
        //    _logger.Verify(x => x.Log(It.IsAny<string>(),It.IsAny<long?>()), Times.Once);
        //}

        [TestMethod]
        public void Execute_Process_When_UnMergeBuckets_ThrowsException()
        {
            //Arrange
            _unimergeServiceDAL.Setup(fake => fake.UnMergePlayerEBBuckets(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<long>())).Throws(new Exception { Source = "Moq" });
            _unimergeServiceDAL.Setup(fake => fake.UnMergePersonalInfo(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>()));
            _unimergeServiceDAL.Setup(fake => fake.MergeTierPoints(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<bool>()));
            _unimergeServiceDAL.Setup(fake => fake.GetConfigDetailsByConfigCode(It.IsAny<string>())).Returns("Y");
            _unimergeServiceDAL.Setup(fake => fake.GetStopCodePropertyList(It.IsAny<long>())).Returns(new List<long> { 1, 2 });

            //Act
            _universeUnMergeTransaction = new UniverseUnmergeTransaction(_mergeTransactionDetail);
            bool result = _universeUnMergeTransaction.Process();

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(false, result);
            _logger.Verify(x => x.Log(It.IsAny<string>(), It.IsAny<long?>()), Times.Once);
        }

        //Not required anymore

        //[TestMethod]
        //public void Execute_Process_When_UnMergeCompPoints_ThrowsException()
        //{
        //    //Arrange
        //    _unimergeServiceDAL.Setup(fake => fake.UnMergeAchievers(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>()));
        //    _unimergeServiceDAL.Setup(fake => fake.UnMergeBuckets(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>()));
        //    _unimergeServiceDAL.Setup(fake => fake.UnMergeCompPoints(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>())).Throws(new Exception { Source = "Moq" });
        //    _unimergeServiceDAL.Setup(fake => fake.UnMergePersonalInfo(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>()));
        //    _unimergeServiceDAL.Setup(fake => fake.UnMergePromo(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>()));
        //    _unimergeServiceDAL.Setup(fake => fake.UnMergePromotions(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>()));
        //    _unimergeServiceDAL.Setup(fake => fake.UnMergeRatingTrips(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>()));
        //    _unimergeServiceDAL.Setup(fake => fake.UnMergeTierPoints(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>()));
        //    _unimergeServiceDAL.Setup(fake => fake.GetConfigDetailsByConfigCode(It.IsAny<string>())).Returns("Y");
        //    _unimergeServiceDAL.Setup(fake => fake.GetStopCodePropertyList(It.IsAny<long>())).Returns(new List<long> { 1, 2 });

        //    //Act
        //    _universeUnMergeTransaction = new UniverseUnmergeTransaction(_mergeTransactionDetail);
        //    bool result = _universeUnMergeTransaction.Process();

        //    //Assert
        //    Assert.IsNotNull(result);
        //    Assert.AreEqual(false, result);
        //    _logger.Verify(x => x.Log(It.IsAny<string>(), It.IsAny<long?>()), Times.Once);
        //}

        [TestMethod]
        public void Execute_Process_When_UnMergePersonalInfo_ThrowsException()
        {
            //Arrange
            _unimergeServiceDAL.Setup(fake => fake.UnMergePersonalInfo(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>())).Throws(new Exception { Source = "Moq" });
            _unimergeServiceDAL.Setup(fake => fake.UnMergePlayerEBBuckets(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<long>())).Returns(true);
            _unimergeServiceDAL.Setup(fake => fake.MergeTierPoints(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<bool>())).Returns(true);
            _unimergeServiceDAL.Setup(fake => fake.RebuildTrips(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>())).Returns(true);
            _unimergeServiceDAL.Setup(fake => fake.MergeErrorFlag_Mrg(It.IsAny<long>(), It.IsAny<bool>(), It.IsAny<string>()));
            //Act
            _universeUnMergeTransaction = new UniverseUnmergeTransaction(_mergeTransactionDetail);
            bool result = _universeUnMergeTransaction.Process();

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(false, result);
            _logger.Verify(x => x.Log(It.IsAny<string>(), It.IsAny<long?>()), Times.Once);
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
            _universeUnMergeTransaction = null;
            _unimergeServiceDAL = null;
            _logger = null;
        }
        #endregion
    }
}

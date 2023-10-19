using Moq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OasisLoyalty.UniMergeService.Business.Transactions;
using ATI.Loyalty.Shared.Interfaces;
using UnityContainer = ATI.Loyalty.Common.Container;
using ATI.Loyalty.UniMergeService.Shared.Entities;
using ATI.Loyalty.UniMergeService.Shared.Interfaces;
using ATI.Loyalty.UniMergeService.Shared.Foreign_Enrollment;
using System;
using ATI.Loyalty.Common.Shared;
using System.Collections.Generic;
using ATI.Loyalty.Common.Data2.DAL.Abstractions;
using ATI.Loyalty.Common.Data2.DAL.Repositories;

namespace OasisLoyalty.UniMergeService.UnitTest.TransactionsTest
{
    [TestClass]
    public class ForeignEnrollmentTransactionTest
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
        /// The merge inquiry transaction
        /// </summary>
        private ForeignEnrollmentTransaction _foreignEnrollmentTransaction = null;
        /// <summary>
        /// The logger
        /// </summary>
        private Mock<ILogger> _logger = null;
        /// <summary>
        /// The unimerge service dal
        /// </summary>
        private Mock<IUniMergeServiceDAL> _unimergeServiceDAL = null;
        /// <summary>
        /// The penn
        /// </summary>
        private Mock<IConfig> _configDAL = null;
        private Mock<IPlayerDAL> _playerDAL = null;

        #endregion

        #region Test Initialise

        /// <summary>
        /// Initialises this instance.
        /// </summary>
        [TestInitialize]
        public void Initialise()
        {

            _transactionUpdater = new Mock<ITransactionStatusUpdater>();
            _logger = new Mock<ILogger>();
            _unimergeServiceDAL = new Mock<IUniMergeServiceDAL>();
            _configDAL = new Mock<IConfig>();
            _playerDAL = new Mock<IPlayerDAL>();

            UnityContainer.Unity.CheckRegistered<ILogger>(_logger.Object);
            UnityContainer.Unity.CheckRegistered<ITransactionStatusUpdater>(_transactionUpdater.Object);
            UnityContainer.Unity.CheckRegistered<IUniMergeServiceDAL>(_unimergeServiceDAL.Object);
            UnityContainer.Unity.RegisterInstance<IUniMergeServiceDAL>(_unimergeServiceDAL.Object);
            UnityContainer.Unity.CheckRegistered<IConfig>(_configDAL.Object);
            UnityContainer.Unity.CheckRegistered<IPlayerDAL>(_playerDAL.Object);

            _mergeTransactionDetail = new MergeTransactionDetail();
            _mergeTransactionDetail.SurvivorPlayerId = 100000;
            _mergeTransactionDetail.PropertyId = 1;
            _foreignEnrollmentTransaction = new ForeignEnrollmentTransaction(_mergeTransactionDetail);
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
            _foreignEnrollmentTransaction = new ForeignEnrollmentTransaction(_mergeTransactionDetail);
            _foreignEnrollmentTransaction.SetCompleted();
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
            _foreignEnrollmentTransaction = new ForeignEnrollmentTransaction(_mergeTransactionDetail);
            _foreignEnrollmentTransaction.SetError();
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
            _foreignEnrollmentTransaction = new ForeignEnrollmentTransaction(_mergeTransactionDetail);
            _foreignEnrollmentTransaction.SetInProcess();
        }

        [TestMethod]

        public void Execute_Process_When_Process_Returns_True()
        {
            //Arrange
            _unimergeServiceDAL.Setup(x => x.GetUniversalPlayerID(It.IsAny<long>())).Returns("A00000007");
            _unimergeServiceDAL.Setup(x => x.InsertUpdateMergeAction(It.IsAny<MergeTransactionDetail>(), It.IsAny<long>())).Returns(1);
            _configDAL.Setup(x => x.usp_UC_X_Config_GetFirst(It.IsAny<long?>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool?>(), It.IsAny<string>(), It.IsAny<DateTime?>(), It.IsAny<string>())).Returns(new UC_X_Config { ConfigCode = "test", ConfigValue1 = "1", ConfigValue2 = "2", ConfigID= 1 });
            _configDAL.Setup(x => x.usp_UC_X_ConfigDetail_GetAll(It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<bool?>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<DateTime?>(), It.IsAny<string>(), It.IsAny<DateTime?>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(new List<UC_X_ConfigDetail> { new UC_X_ConfigDetail { ConfigValue1 = "1", ConfigValue2 = "2" } });
            _configDAL.Setup(x => x.usp_UC_X_Property_GetPushEnrollmentPropertyDetail(It.IsAny<long?>(), It.IsAny<string>())).Returns(new List<UC_X_Property> { });
            _configDAL.Setup(x => x.usp_UC_X_EnrollSource_GetFirst(It.IsAny<long?>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool?>(), It.IsAny<DateTime?>(), It.IsAny<string>(), It.IsAny<DateTime?>(), It.IsAny<string>())).Returns(new UC_X_EnrollSource { });
            _configDAL.Setup(x => x.usp_UC_X_EnrollSource_Insert(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool?>(), It.IsAny<DateTime?>(), It.IsAny<string>(), It.IsAny<DateTime?>(), It.IsAny<string>())).Returns(1);
            _playerDAL.Setup(x => x.usp_UC_PL_EnrollSource_Insert(It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<DateTime?>(), It.IsAny<string>(), It.IsAny<DateTime?>(), It.IsAny<string>(), It.IsAny<DateTime?>())).Returns(1);
            _playerDAL.Setup(x => x.usp_UC_PL_PropPlay_Create_Update(It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), It.IsAny<string>(), It.IsAny<DateTime?>(), It.IsAny<string>())).Returns(1);
            _playerDAL.Setup(x => x.USP_UC_PL_ExternalFlags_Add(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(1);
            //_playerDAL.Setup(x => x.usp_UC_PL_ProcessMessageToOutBoundStage(It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<int?>(), It.IsAny<long?>(), It.IsAny<DateTime?>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long?>(), It.IsAny<DateTime?>(), It.IsAny<string>(), It.IsAny<DateTime?>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int?>(), It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<long?>())).Returns(new System.Data.DataSet());  TODO ; check this
            _playerDAL.Setup(x => x.usp_UC_PL_PlayerPIN_GetAll(It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<string>(), It.IsAny<bool?>(), It.IsAny<DateTime?>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<DateTime?>(), It.IsAny<string>(), It.IsAny<DateTime?>(), It.IsAny<string>(), It.IsAny<DateTime?>())).Returns(new List<UC_PL_PlayerPIN> { });

            //Act
            _foreignEnrollmentTransaction = new ForeignEnrollmentTransaction(_mergeTransactionDetail);
            bool result = _foreignEnrollmentTransaction.Process();

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(true, result);
        }

        [TestMethod]
        public void Execute_Process_When_Process_Returns_False()
        {
            //Arrange
            _unimergeServiceDAL.Setup(x => x.GetUniversalPlayerID(It.IsAny<long>())).Throws(new Exception { Source = "Moq" });

            //Act
            _foreignEnrollmentTransaction = new ForeignEnrollmentTransaction(_mergeTransactionDetail);
            bool result = _foreignEnrollmentTransaction.Process();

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
            _unimergeServiceDAL = null;
            _logger = null;
            _transactionUpdater = null;
            _mergeTransactionDetail = null;
            _foreignEnrollmentTransaction = null;
        }
        #endregion
    }
}

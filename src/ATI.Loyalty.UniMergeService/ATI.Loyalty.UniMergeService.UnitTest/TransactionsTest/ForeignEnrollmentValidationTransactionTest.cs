using Moq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OasisLoyalty.UniMergeService.Business.Transactions;
using ATI.Loyalty.Shared.Interfaces;
using UnityContainer = ATI.Loyalty.Common.Container;
using ATI.Loyalty.UniMergeService.Shared.Entities;
using ATI.Loyalty.UniMergeService.Shared.Interfaces;
using System;

namespace OasisLoyalty.UniMergeService.UnitTest.TransactionsTest
{
    [TestClass]
    public class ForeignEnrollmentValidationTransactionTest
    {
        #region Private constants 
        private const string TEST_STATUS = "Test Status";
        private const string TXT_M = "M";
        #endregion

        #region Private variables

        /// <summary>
        /// The merge transaction detail
        /// </summary>
        private MergeTransactionDetail _mergeTransactionDetail = null;
        /// <summary>
        /// The foreign enrollment validation transaction
        /// </summary>
        private ForeignEnrollmentValidationTransaction _foreignEnrollmentValidationTransaction = null;
        /// <summary>
        /// The uni merge service dal
        /// </summary>
        private Mock<IUniMergeServiceDAL> _uniMergeServiceDAL = null;
        /// <summary>
        /// The logger
        /// </summary>
        private Mock<ILogger> _logger = null;

        #endregion

        #region Test Initialize

        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _mergeTransactionDetail = new MergeTransactionDetail() { MergeActionId = 1, MergeEnquirySessionId = 1, PropertyId = 1, Status = TEST_STATUS, VictimPlayerId = 1, SurvivorPlayerId = 1, OutboundTransactionId = 1 };

            _uniMergeServiceDAL = new Mock<IUniMergeServiceDAL>();
            UnityContainer.Unity.CheckRegistered<IUniMergeServiceDAL>(_uniMergeServiceDAL.Object);
            UnityContainer.Unity.RegisterInstance<IUniMergeServiceDAL>(_uniMergeServiceDAL.Object);

            _logger = new Mock<ILogger>();
            UnityContainer.Unity.CheckRegistered<ILogger>(_logger.Object);
        }

        #endregion

        #region Test Methods

        /// <summary>
        /// Executes the process when no error.
        /// </summary>
        [TestMethod]
        public void Execute_Process_When_No_Error()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.InsertUpdateMergeAction(It.IsAny<MergeTransactionDetail>(), It.IsAny<long>())).Returns(1);
            _uniMergeServiceDAL.Setup(x => x.Get(It.IsAny<string>())).Returns(new ConfigInfo { UniversalMergeOnly = true });
            //Act
            _foreignEnrollmentValidationTransaction = new ForeignEnrollmentValidationTransaction(_mergeTransactionDetail);
            bool result = _foreignEnrollmentValidationTransaction.Process();

            //Assert
            Assert.AreEqual(true, result);
        }

        /// <summary>
        /// Executes the process when exception.
        /// </summary>
        [TestMethod]
        public void Execute_Process_When_Exception()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.InsertUpdateMergeAction(It.IsAny<MergeTransactionDetail>(), It.IsAny<long>())).Throws(new Exception());

            //Act
            _foreignEnrollmentValidationTransaction = new ForeignEnrollmentValidationTransaction(_mergeTransactionDetail);
            bool result = _foreignEnrollmentValidationTransaction.Process();

            //Assert
            Assert.AreEqual(false, result);
        }

        /// <summary>
        /// Executes the process when no error and property merge.
        /// </summary>
        [TestMethod]
        public void Execute_Process_When_No_Error_And_PropertyMerge()
        {
            //Arrange
            _uniMergeServiceDAL.Setup(x => x.InsertUpdateMergeAction(It.IsAny<MergeTransactionDetail>(), It.IsAny<long>())).Returns(1);
            _uniMergeServiceDAL.Setup(x => x.Get(It.IsAny<string>())).Returns(new ConfigInfo { UniversalMergeOnly = false });
            //Act
            _foreignEnrollmentValidationTransaction = new ForeignEnrollmentValidationTransaction(_mergeTransactionDetail);
            bool result = _foreignEnrollmentValidationTransaction.Process();

            //Assert
            Assert.AreEqual(true, result);
        }

        /// <summary>
        /// Executes the set error.
        /// </summary>
        [TestMethod]
        public void Execute_Set_Error()
        {
            //Arrange 
            _logger.Setup(fake => fake.Error(It.IsAny<string>(),It.IsAny<long>())).Verifiable();

            //Act
            _foreignEnrollmentValidationTransaction = new ForeignEnrollmentValidationTransaction(_mergeTransactionDetail);
            _foreignEnrollmentValidationTransaction.SetError();
        }

        #endregion

        #region Test Cleanup

        /// <summary>
        /// Cleanups this instance.
        /// </summary>
        [TestCleanup]
        public void Cleanup()
        {
            _uniMergeServiceDAL = null;
            _mergeTransactionDetail = null;
            _logger = null;
            _foreignEnrollmentValidationTransaction = null;
        }
        #endregion
    }
}

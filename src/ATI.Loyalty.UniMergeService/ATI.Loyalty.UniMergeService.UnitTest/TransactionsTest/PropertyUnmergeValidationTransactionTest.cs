using UnityContainer = ATI.Loyalty.Common.Container;
using ATI.Loyalty.Shared.Interfaces;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using OasisLoyalty.UniMergeService.Business.Transactions;
using ATI.Loyalty.UniMergeService.Shared.Entities;
using ATI.Loyalty.UniMergeService.Shared.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OasisLoyalty.UniMergeService.UnitTest.TransactionsTest
{
    [TestClass]
    public class PropertyUnmergeValidationTransactionTest
    {
        #region Private constants 
        private const string TEST_STATUS = "Test Status";
        private const string TXT_P = "P";
        #endregion

        #region Private variables

        /// <summary>
        /// The merge transaction detail
        /// </summary>
        private MergeTransactionDetail _mergeTransactionDetail = null;
        /// <summary>
        /// The foreign enrollment validation transaction
        /// </summary>
        private PropertyUnmergeValidationTransaction _propertyUnMergeValidationTransaction = null;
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

            //Act
            _propertyUnMergeValidationTransaction = new PropertyUnmergeValidationTransaction(_mergeTransactionDetail);
            bool result = _propertyUnMergeValidationTransaction.Process();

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
            _propertyUnMergeValidationTransaction = new PropertyUnmergeValidationTransaction(_mergeTransactionDetail);
            bool result = _propertyUnMergeValidationTransaction.Process();

            //Assert
            Assert.AreEqual(false, result);
        }

        /// <summary>
        /// Executes the set error.
        /// </summary>
        [TestMethod]
        public void Execute_Set_Error()
        {
            //Arrange 
            _logger.Setup(fake => fake.Error(It.IsAny<string>(), It.IsAny<long>())).Verifiable();

            //Act
            _propertyUnMergeValidationTransaction = new PropertyUnmergeValidationTransaction(_mergeTransactionDetail);
            _propertyUnMergeValidationTransaction.SetError();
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
            _propertyUnMergeValidationTransaction = null;
        }
        #endregion
    }
}

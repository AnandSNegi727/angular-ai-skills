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
    public class PropertUnmergeTransactionTest
    {
        #region Private constants 
        private const string TEST_STATUS = "Test Status";
        private const string TXT_P = "P";
        #endregion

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

        #endregion

        #region Test Initialise

        /// <summary>
        /// Initialises this instance.
        /// </summary>
        [TestInitialize]
        public void Initialise()
        {
            _mergeTransactionDetail = new MergeTransactionDetail() { MergeActionId = 1, MergeEnquirySessionId = 1, PropertyId = 1, Status = TEST_STATUS, VictimPlayerId = 1, SurvivorPlayerId = 1, OutboundTransactionId = 1 };
            _uniMergeServiceDAL = new Mock<IUniMergeServiceDAL>();
            UnityContainer.Unity.CheckRegistered<IUniMergeServiceDAL>(_uniMergeServiceDAL.Object);
            UnityContainer.Unity.RegisterInstance<IUniMergeServiceDAL>(_uniMergeServiceDAL.Object);

            _transactionUpdater = new Mock<ITransactionStatusUpdater>();
            UnityContainer.Unity.CheckRegistered<ITransactionStatusUpdater>(_transactionUpdater.Object);

            _logger = new Mock<ILogger>();
            UnityContainer.Unity.CheckRegistered<ILogger>(_logger.Object);

        }

        #endregion

        #region Test Methods
//Property Unmerge is changed completely now we don't use database to send the outbound messages


        ///// <summary>
        ///// Sets the completed when no error.
        ///// </summary>
        //[TestMethod]
        //public void SetCompleted_When_No_Error()
        //{
        //    //Arrange
        //    _transactionUpdater.Setup(x => x.SetCompleted(It.IsAny<long>())).Verifiable();

        //    //Act
        //    _propertyUnMergeTransaction = new PropertyUnmergeTransaction(_mergeTransactionDetail);
        //    _propertyUnMergeTransaction.SetCompleted();
        //}

        ///// <summary>
        ///// Executes the set error.
        ///// </summary>
        //[TestMethod]
        //public void Execute_Set_Error()
        //{
        //    //Arrange 
        //    _transactionUpdater.Setup(fake => fake.SetError(It.IsAny<long>())).Verifiable();

        //    //Act
        //    _propertyUnMergeTransaction = new PropertyUnmergeTransaction(_mergeTransactionDetail);
        //    _propertyUnMergeTransaction.SetError();
        //}

        ///// <summary>
        ///// Executes the set process.
        ///// </summary>
        //[TestMethod]
        //public void Execute_Set_Process()
        //{
        //    //Arrange 
        //    _transactionUpdater.Setup(fake => fake.SetInProcess(It.IsAny<long>())).Verifiable();

        //    //Act
        //    _propertyUnMergeTransaction = new PropertyUnmergeTransaction(_mergeTransactionDetail);
        //    _propertyUnMergeTransaction.SetInProcess();
        //}

        ///// <summary>
        ///// Executes the process when no error.
        ///// </summary>
        //[TestMethod]
        //public void Execute_Process_When_No_Error()
        //{
        //    //Arrange 
        //    _uniMergeServiceDAL.Setup(fake => fake.MergeOutbound(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<char>(), It.IsAny<long>())).Verifiable();

        //    //Act
        //    _propertyUnMergeTransaction = new PropertyUnmergeTransaction(_mergeTransactionDetail);
        //    bool result = _propertyUnMergeTransaction.Process();

        //    //Assert
        //    Assert.AreEqual(true, result);
        //}

        //[TestMethod]
        //public void Execute_Process_When_InvalidMergeInquirySession()
        //{
        //    //Arrange 
        //    _uniMergeServiceDAL.Setup(fake => fake.MergeOutbound(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<char>(), It.IsAny<long>())).Verifiable();
        //    _mergeTransactionDetail.MergeEnquirySessionId = 0;

        //    //Act
        //    _propertyUnMergeTransaction = new PropertyUnmergeTransaction(_mergeTransactionDetail);
        //    bool result = _propertyUnMergeTransaction.Process();

        //    //Assert
        //    Assert.IsFalse(result);
        //}

        ///// <summary>
        ///// Executes the process when exception.
        ///// </summary>
        //[TestMethod]
        //public void Execute_Process_When_Exception()
        //{
        //    //Arrange
        //    _uniMergeServiceDAL.Setup(fake => fake.MergeOutbound(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<char>(), It.IsAny<long>())).Throws(new Exception());

        //    //Act
        //    _propertyUnMergeTransaction = new PropertyUnmergeTransaction(_mergeTransactionDetail);
        //    bool result = _propertyUnMergeTransaction.Process();

        //    //Assert
        //    Assert.AreEqual(false, result);
        //}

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
        }
        #endregion
    }
}

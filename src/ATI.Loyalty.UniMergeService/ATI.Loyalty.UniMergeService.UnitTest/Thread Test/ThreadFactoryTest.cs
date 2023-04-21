using UnityContainer = ATI.Loyalty.Common.Container;
using ATI.Loyalty.Shared.Entities;
using ATI.Loyalty.Shared.Interfaces;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using OasisLoyalty.UniMergeService.Business.Threads;
using System.Collections.Generic;

namespace OasisLoyalty.UniMergeService.UnitTest.Thread_Test
{
    [TestClass]
    public class ThreadFactoryTest
    {
        #region Private Variables
        private ThreadFactory _threadFactory = null;
        private Mock<ITransactionSource> _transactionSource = null;
        private Mock<ILogger> _logger = null;
        private Mock<ServiceConfig> _config = null;
        private List<ITransaction> transactions = null;
        #endregion

        #region Private Constants
        private const string MERGE_PROCESS_THREAD = "MergeProcessThread";
        #endregion

        #region Test Initialise
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _logger = new Mock<ILogger>();
            _config = new Mock<ServiceConfig>();
            _transactionSource = new Mock<ITransactionSource>();
            _threadFactory = new ThreadFactory();
            transactions = new List<ITransaction>();
            Mock<ITransaction> mTransaction = new Mock<ITransaction>();
            mTransaction.Name = "test";
            transactions.Add(mTransaction.Object);
            UnityContainer.Unity.CheckRegistered<ITransactionSource>(_transactionSource.Object);
        }
        #endregion

        #region Test method
        /// <summary>
        /// Executes the get instance when true.
        /// </summary>
        [TestMethod]
        public void Execute_GetInstance_When_True()
        {
            //Arrange
            _transactionSource.Setup(x => x.GetActiveTransactions(It.IsAny<int>(), It.IsAny<int>())).Returns(transactions);

            //Act
            var processThread = _threadFactory.GetInstance(It.IsAny<int>(), It.IsAny<ServiceConfig>());

            //Assert
            Assert.IsNotNull(processThread.GetType().ToString());
            Assert.IsTrue(processThread.GetType().ToString().Contains(MERGE_PROCESS_THREAD));
        }

        #endregion

        #region Test CleanUp
        /// <summary>
        /// Cleanups this instance.
        /// </summary>
        [TestCleanup]
        public void Cleanup()
        {
            _transactionSource = null;
            _logger = null;
        }
        #endregion
    }
}

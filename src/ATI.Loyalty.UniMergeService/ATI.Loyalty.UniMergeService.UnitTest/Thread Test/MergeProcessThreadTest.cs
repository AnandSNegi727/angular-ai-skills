using ATI.Loyalty.Shared.Entities;
using ATI.Loyalty.Shared.Interfaces;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using OasisLoyalty.UniMergeService.Business.Threads;
using System;
using System.Collections.Generic;
using System.Threading;

namespace OasisLoyalty.UniMergeService.UnitTest.Thread_Test
{
    [TestClass]
    public class ProcessThreadTest
    {
        #region Private variables

        private IProcessThread _processThread = null;
        private Mock<ServiceConfig> _config = null;
        private Mock<ITransactionSource> _transactionSource = null;
        private Mock<ILogger> _logger = null;
        private int playerMod = 0;
        private List<ITransaction> transactions = null;

        #endregion

        #region Private Constant
        private const string TEST = "Test";
        #endregion

        #region Test Initialise

        /// <summary>
        /// Initialises this instance.
        /// </summary>
        [TestInitialize]
        public void Initialise()
        {
            _config = new Mock<ServiceConfig>();
            _logger = new Mock<ILogger>();
            transactions = new List<ITransaction>();
            Mock<ITransaction> mTransaction = new Mock<ITransaction>();
            mTransaction.Name = TEST;
            _transactionSource = new Mock<ITransactionSource>();
            playerMod = 1;
            _config.Object.ItemCount = 50;
            _config.Object.Delay = 25000;
            transactions.Add(mTransaction.Object);
        }

        #endregion

        #region Test Methods

        /// <summary>
        /// Processes the transactions start when no error.
        /// </summary>
        [TestMethod]
        public void ProcessTransactions_Start_When_No_Error()
        {
            //Arrange
            _transactionSource.Setup(x => x.GetActiveTransactions(It.IsAny<int>(), It.IsAny<int>())).Returns(transactions);

            //Act
            _processThread = new MergeProcessThread(playerMod, _config.Object, _logger.Object, _transactionSource.Object);
            _processThread.Start();
            Thread.Sleep(2000);

            //Assert
            Assert.AreEqual(true, _processThread.IsActive);
        }


        /// <summary>
        /// Processes the transactions start when error.
        /// </summary>
        [TestMethod]
        public void ProcessTransactions_Start_When_Error()
        {
            //Arrange
            _transactionSource.Setup(x => x.GetActiveTransactions(It.IsAny<int>(), It.IsAny<int>())).Throws(new Exception());

            //Act
            _processThread = new MergeProcessThread(playerMod, _config.Object, _logger.Object, _transactionSource.Object);
            _processThread.Start();
            Thread.Sleep(10000);

            //Assert
            _logger.Verify(x => x.Error(It.IsAny<string>(), It.IsAny<long?>()), Times.AtLeastOnce);
            Assert.AreEqual(true, _processThread.IsActive);
        }

        /// <summary>
        /// Processes the transactions pause when no error.
        /// </summary>
        [TestMethod]
        public void ProcessTransactions_Pause_When_No_Error()
        {
            //Act
            _processThread = new MergeProcessThread(playerMod, _config.Object,_logger.Object,_transactionSource.Object);
            _processThread.Pause();

            //Assert
            Assert.AreEqual(false, _processThread.IsActive);
        }

        /// <summary>
        /// Processes the transactions stop when no error.
        /// </summary>
        [TestMethod]
        public void ProcessTransactions_Stop_When_No_Error()
        {
            //Arrange
            _transactionSource.Setup(x => x.GetActiveTransactions(It.IsAny<int>(), It.IsAny<int>())).Returns(transactions);

            //Act
            _processThread = new MergeProcessThread(playerMod, _config.Object, _logger.Object, _transactionSource.Object);
            _processThread.Start();
            _processThread.Stop();

            //Assert
            Assert.AreEqual(false, _processThread.IsActive);
        }

        /// <summary>
        /// Processes the transactions start when item count zero.
        /// </summary>
        [TestMethod]
        public void ProcessTransactions_Start_When_ItemCount_Zero()
        {
            //Arrange
            _config.Object.ItemCount = 0;

            //Act
            _processThread = new MergeProcessThread(playerMod, _config.Object, _logger.Object, _transactionSource.Object);
            _processThread.Start();
            Thread.Sleep(2000);

            //Assert
            _logger.Verify(x => x.Error(It.IsAny<string>(), It.IsAny<long?>()), Times.AtLeastOnce);
        }

        #endregion

        #region Test Cleanup

        /// <summary>
        /// Cleanups this instance.
        /// </summary>
        [TestCleanup]
        public void Cleanup()
        {
            _transactionSource = null;
            _processThread = null;
            _config = null;
            _logger = null;
            transactions = null;
        }
        #endregion
    }

}

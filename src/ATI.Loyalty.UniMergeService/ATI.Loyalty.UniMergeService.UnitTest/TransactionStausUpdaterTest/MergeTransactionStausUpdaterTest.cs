using UnityContainer = ATI.Loyalty.Common.Container;
using ATI.Loyalty.Shared.Entities;
using ATI.Loyalty.Shared.Interfaces;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using OasisLoyalty.UniMergeService.Business.Threads;
using OasisLoyalty.UniMergeService.Business.TransactionStausUpdater;
using ATI.Loyalty.UniMergeService.Shared.Interfaces;
using System.Collections.Generic;

namespace OasisLoyalty.UniMergeService.UnitTest.TransactionStausUpdaterTest
{
    [TestClass]
    public class MergeTransactionStausUpdaterTest
    {
        #region Private Variables
        private Mock<IUniMergeServiceDAL> _unimergeServiceDAL = null;
        private MergeTransactionStatusUpdater _mergeTransactionStatusUpdater = null;
        #endregion

        #region Private Constants
        private const string SUCCESS = "Success";
        private const string FAILED = "Failed";
        private const string IN_PROGRESS = "In Progress";
        #endregion

        #region Test Initialise

        /// <summary>
        /// Initialises this instance.
        /// </summary>
        [TestInitialize]
        public void Initialise()
        {
            _unimergeServiceDAL = new Mock<IUniMergeServiceDAL>();
            UnityContainer.Unity.CheckRegistered<IUniMergeServiceDAL>(_unimergeServiceDAL.Object);
            UnityContainer.Unity.RegisterInstance<IUniMergeServiceDAL>(_unimergeServiceDAL.Object);
            _mergeTransactionStatusUpdater = new MergeTransactionStatusUpdater();
        }
        #endregion

        #region Test Methods

        /// <summary>
        /// Executes the set completed when true.
        /// </summary>
        [TestMethod]
        public void Execute_SetCompleted_When_True()
        {
            //Arrange
            _mergeTransactionStatusUpdater.SetCompleted(1);

            //Assert
            _unimergeServiceDAL.Verify(x => x.UpdateMergeActionStatus(It.IsAny<long>(), It.IsAny<string>(),It.IsAny<string>()),Times.Once);
        }

        /// <summary>
        /// Executes the set error when true.
        /// </summary>
        [TestMethod]
        public void Execute_SetError_When_True()
        {
            //Arrange
            _mergeTransactionStatusUpdater.SetError(1);

            //Assert
            _unimergeServiceDAL.Verify(x => x.UpdateMergeActionStatus(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>()), Times.Once);
        }

        /// <summary>
        /// Executes the set in process when true.
        /// </summary>
        [TestMethod]
        public void Execute_SetInProcess_When_True()
        {
            //Arrange
            _mergeTransactionStatusUpdater.SetInProcess(1);

            //Assert
            _unimergeServiceDAL.Verify(x => x.UpdateMergeActionStatus(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>()), Times.Once);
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
        }
        #endregion

    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using ATI.Loyalty.Shared.Interfaces;
using ATI.Loyalty.UniMergeService.Shared.Interfaces;
using UnityContainer = ATI.Loyalty.Common.Container;
using ATI.Loyalty.UniMergeService.Shared.Entities;
using OasisLoyalty.UniMergeService.Business.TransactionSource;

namespace OasisLoyalty.UniMergeService.UnitTest.TransactionSourceTest
{
    [TestClass]
    public class MergeTransactionSourceTest
    {
        #region Private variables
        private Mock<ILogger> _logger = null;
        private Mock<IUniMergeServiceDAL> _unimergeServiceDAL = null;
        private Mock<IGenericTransactionFactory<MergeTransactionDetail>> _transactionFactory = null;
        private MergeTransactionSource _mergeTransactionSource = null;
        #endregion

        private const string EXCEPTION = "Exception of type 'System.Exception' was thrown.";

        #region Test Initialise

        /// <summary>
        /// Initialises this instance.
        /// </summary>
        [TestInitialize]
        public void Initialise()
        {
            _logger = new Mock<ILogger>();
            _unimergeServiceDAL = new Mock<IUniMergeServiceDAL>();
            _transactionFactory = new Mock<IGenericTransactionFactory<MergeTransactionDetail>>();
            UnityContainer.Unity.CheckRegistered<ILogger>(_logger.Object);
            UnityContainer.Unity.CheckRegistered<IUniMergeServiceDAL>(_unimergeServiceDAL.Object);
            UnityContainer.Unity.RegisterInstance<IUniMergeServiceDAL>(_unimergeServiceDAL.Object);
            UnityContainer.Unity.RegisterInstance<ILogger>(_logger.Object);
            UnityContainer.Unity.CheckRegistered<IGenericTransactionFactory<MergeTransactionDetail>>(_transactionFactory.Object);
            _mergeTransactionSource = new MergeTransactionSource();
        }
        #endregion

        #region Test Method

        /// <summary>
        /// Executes the get all active transactions when return null.
        /// </summary>
        [TestMethod]
        public void Exec_GetAllActiveTransactions_When_ReturnNull()
        {
            //Arrange
            IEnumerable<ITransaction> transactions = new List<ITransaction>();
            _unimergeServiceDAL.Setup(x => x.GetAllActiveTransactions(It.IsAny<int>(), It.IsAny<long>(), It.IsAny<char>(), It.IsAny<long>(),It.IsAny<long>(), It.IsAny<string>()));

            //Act
            transactions = _mergeTransactionSource.GetActiveTransactions(1, 1);

            //Assert
            Assert.IsNotNull(transactions);
        }

        /// <summary>
        /// Executes the get all active transactions error.
        /// </summary>
        [TestMethod]
        public void Exec_GetAllActiveTransactions_Error()
        {
            //Arrange
            IEnumerable<ITransaction> transactions = new List<ITransaction>();
            _unimergeServiceDAL.Setup(x => x.GetAllCompletedForeignEnrollmentTransactions(It.IsAny<int>())).Throws(new Exception());

            //Act
            transactions = _mergeTransactionSource.GetActiveTransactions(1, 1);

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
            _unimergeServiceDAL = null;
            _logger = null;
            _transactionFactory = null;
            _mergeTransactionSource = null;
        }
        #endregion

    }
}

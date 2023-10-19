using UnityContainer = ATI.Loyalty.Common.Container;
using ATI.Loyalty.Shared.Interfaces;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using OasisLoyalty.UniMergeService.Business.Transactions;
using ATI.Loyalty.UniMergeService.Shared.Entities;
using ATI.Loyalty.UniMergeService.Shared.Interfaces;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ATI.Loyalty.Common.Data2.DAL.Abstractions;

namespace OasisLoyalty.UniMergeService.UnitTest.TransactionsTest
{
    [TestClass]
    public class InquiryUnmergeTransactionTest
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
        private InquiryUnmergeTransaction _inquiryUnmergeTransaction = null;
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
        private Mock<IPennUnivDB> _penn = null;

        #endregion

        #region Constants
        public const string PROPERTIES = "Properties";
        public const string PROPERTY_ID = "PropertyId";
        public const string SYSSUPPORTED_ID = "SysSupportedID";
        public const string ISNONCASINO = "IsNonCasino";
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

            _penn = new Mock<IPennUnivDB>();

            UnityContainer.Unity.CheckRegistered<ILogger>(_logger.Object);
            UnityContainer.Unity.CheckRegistered<ITransactionStatusUpdater>(_transactionUpdater.Object);
            UnityContainer.Unity.CheckRegistered<IUniMergeServiceDAL>(_unimergeServiceDAL.Object);
            UnityContainer.Unity.RegisterInstance<IUniMergeServiceDAL>(_unimergeServiceDAL.Object);
            UnityContainer.Unity.CheckRegistered<IPennUnivDB>(_penn.Object);

            _mergeTransactionDetail = new MergeTransactionDetail();
            _mergeTransactionDetail.SurvivorPlayerId = 100000;
            _mergeTransactionDetail.PropertyId = 1;
            _inquiryUnmergeTransaction = new InquiryUnmergeTransaction(_mergeTransactionDetail);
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
            _inquiryUnmergeTransaction = new InquiryUnmergeTransaction(_mergeTransactionDetail);
            _inquiryUnmergeTransaction.SetCompleted();
        }

        [TestMethod]
        public void Process_When_InvalidInquirySession()
        {
            //Arrange
            DataTable property = new DataTable(PROPERTIES);
            property.Columns.Add(PROPERTY_ID);
            property.Columns.Add(SYSSUPPORTED_ID);
            property.Columns.Add(ISNONCASINO);
            property.Rows.Add(1, 1, false);
            property.Rows.Add(2, 2, false);
            DataSet dsProperty = new DataSet(PROPERTIES);
            dsProperty.Tables.Add(property);
            _unimergeServiceDAL.Setup(x => x.GetAllActiveProperties()).Returns(dsProperty);
            UnityContainer.Unity.RegisterInstance<IUniMergeServiceDAL>(_unimergeServiceDAL.Object);

            //Act
            _inquiryUnmergeTransaction = new InquiryUnmergeTransaction(_mergeTransactionDetail);
            bool success = _inquiryUnmergeTransaction.Process();

            //Assert
            Assert.IsFalse(success);
        }

        [TestMethod]
        public void Process_When_UpdateMergeAction_ThrowsError()
        {
            //Arrange
            DataTable property = new DataTable(PROPERTIES);
            property.Columns.Add(PROPERTY_ID);
            property.Columns.Add(SYSSUPPORTED_ID);
            property.Columns.Add(ISNONCASINO);
            property.Rows.Add(1, 1, false);
            property.Rows.Add(2, 2, false);
            DataSet dsProperty = new DataSet(PROPERTIES);
            dsProperty.Tables.Add(property);
            _unimergeServiceDAL.Setup(x => x.GetAllActiveProperties()).Returns(dsProperty);
            _unimergeServiceDAL.Setup(x => x.InsertUpdateMergeAction(It.IsAny<MergeTransactionDetail>(), It.IsAny<long>())).Throws(new Exception("SQL Exception"));
            UnityContainer.Unity.RegisterInstance<IUniMergeServiceDAL>(_unimergeServiceDAL.Object);

            _mergeTransactionDetail.MergeEnquirySessionId = 1;
            _mergeTransactionDetail.MergeActionId = 1;
            
            //Act
            _inquiryUnmergeTransaction = new InquiryUnmergeTransaction(_mergeTransactionDetail);
            bool success = _inquiryUnmergeTransaction.Process();

            //Assert
            Assert.IsFalse(success);
        }
        [TestMethod]
        public void Process_When_No_ValidInquirySession()
        {
            //Arrange
            DataTable property = new DataTable(PROPERTIES);
            property.Columns.Add(PROPERTY_ID);
            property.Columns.Add(SYSSUPPORTED_ID);
            property.Columns.Add(ISNONCASINO);
            property.Rows.Add(1, 1, false);
            property.Rows.Add(2, 2, false);
            DataSet dsProperty = new DataSet(PROPERTIES);
            dsProperty.Tables.Add(property);
            _unimergeServiceDAL.Setup(x => x.GetAllActiveProperties()).Returns(dsProperty);
            UnityContainer.Unity.RegisterInstance<IUniMergeServiceDAL>(_unimergeServiceDAL.Object);
            _mergeTransactionDetail.MergeEnquirySessionId = 1;
            _mergeTransactionDetail.MergeActionId = 1;

            //Act
            _inquiryUnmergeTransaction = new InquiryUnmergeTransaction(_mergeTransactionDetail);
            bool success = _inquiryUnmergeTransaction.Process();

            //Assert
            Assert.IsTrue(success);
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
            _inquiryUnmergeTransaction = new InquiryUnmergeTransaction(_mergeTransactionDetail);
            _inquiryUnmergeTransaction.SetError();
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
            _inquiryUnmergeTransaction = new InquiryUnmergeTransaction(_mergeTransactionDetail);
            _inquiryUnmergeTransaction.SetInProcess();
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
            _inquiryUnmergeTransaction = null;
        }
        #endregion
    }
}

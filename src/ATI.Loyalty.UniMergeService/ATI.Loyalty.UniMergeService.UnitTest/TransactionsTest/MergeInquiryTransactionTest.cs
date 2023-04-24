using Moq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OasisLoyalty.UniMergeService.Business.Transactions;
using ATI.Loyalty.Shared.Interfaces;
using UnityContainer = ATI.Loyalty.Common.Container;
using ATI.Loyalty.UniMergeService.Shared.Entities;
using ATI.Loyalty.UniMergeService.Shared.Interfaces;
using System.Collections.Generic;
using System.Data;
using System;

namespace OasisLoyalty.UniMergeService.UnitTest.Transactions
{
    /// <summary>
    /// 
    /// </summary>
    [TestClass]
    public class MergeInquiryTransactionTest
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
        private MergeInquiryTransaction _mergeInquiryTransaction = null;
        private Mock<IUniMergeServiceDAL> _unimergeServiceDAL = null;
        private Mock<ILogger> _logger = null;

        #endregion

        #region Test Initialise

        /// <summary>
        /// Initialises this instance.
        /// </summary>
        [TestInitialize]
        public void Initialise()
        {
            _mergeTransactionDetail = new MergeTransactionDetail();
            _mergeTransactionDetail.SurvivorPlayerId = 100000;
            _mergeTransactionDetail.PropertyId = 1;
            _mergeTransactionDetail.MergeEnquirySessionId = 1;

            _unimergeServiceDAL = new Mock<IUniMergeServiceDAL>();
            UnityContainer.Unity.CheckRegistered<IUniMergeServiceDAL>(_unimergeServiceDAL.Object);
            UnityContainer.Unity.RegisterInstance<IUniMergeServiceDAL>(_unimergeServiceDAL.Object);

            _logger = new Mock<ILogger>();
            UnityContainer.Unity.CheckRegistered<ILogger>(_logger.Object);

            _transactionUpdater = new Mock<ITransactionStatusUpdater>();
            UnityContainer.Unity.CheckRegistered<ITransactionStatusUpdater>(_transactionUpdater.Object);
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
            _mergeInquiryTransaction = new MergeInquiryTransaction(_mergeTransactionDetail);
            _mergeInquiryTransaction.SetCompleted();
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
            _mergeInquiryTransaction = new MergeInquiryTransaction(_mergeTransactionDetail);
            _mergeInquiryTransaction.SetError();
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
            _mergeInquiryTransaction = new MergeInquiryTransaction(_mergeTransactionDetail);
            _mergeInquiryTransaction.SetInProcess();
        }

        /// <summary>
        /// Executes the process when true.
        /// </summary>
        [TestMethod]
        public void Execute_Process_When_True_And_ForeignEnrollment()
        {
            //Arrange
            List<PropertyInfo> propInfo = new List<PropertyInfo>();
            propInfo.Add(new PropertyInfo { PropertyId = 1, PropertyName = "test1"});

            _unimergeServiceDAL.Setup(x => x.Get(It.IsAny<string>())).Returns(new ConfigInfo());
            _unimergeServiceDAL.Setup(x => x.GetPropertyListForForeignEnrollment(It.IsAny<long>())).Returns(propInfo);
            _unimergeServiceDAL.Setup(x => x.InsertUpdateMergeAction(It.IsAny<MergeTransactionDetail>(), It.IsAny<long>())).Returns(1);

            //Act
            _mergeInquiryTransaction = new MergeInquiryTransaction(_mergeTransactionDetail);
            bool result = _mergeInquiryTransaction.Process();

            //Assert
            Assert.AreEqual(true, result);
        }

        /// <summary>
        /// Executes the process when insert update merge action throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_Process_When_InsertUpdateMergeAction_Throws_Exception()
        {
            //Arrange
            List<PropertyInfo> propInfo = new List<PropertyInfo>();
            propInfo.Add(new PropertyInfo { PropertyId = 1, PropertyName = "test1" });

            _unimergeServiceDAL.Setup(x => x.Get(It.IsAny<string>())).Returns(new ConfigInfo());
            _unimergeServiceDAL.Setup(x => x.GetPropertyListForForeignEnrollment(It.IsAny<long>())).Returns(propInfo);
            _unimergeServiceDAL.Setup(x => x.InsertUpdateMergeAction(It.IsAny<MergeTransactionDetail>(), It.IsAny<long>())).Throws(new Exception());

            //Act
            _mergeInquiryTransaction = new MergeInquiryTransaction(_mergeTransactionDetail);
            bool result = _mergeInquiryTransaction.Process();

            //Assert
            Assert.AreEqual(false, result);
        }

        /// <summary>
        /// Executes the process when true and property merge.
        /// </summary>
        [TestMethod]
        public void Execute_Process_When_True_And_PropertyMerge()
        {
            //Arrange
            _unimergeServiceDAL.Setup(x => x.Get(It.IsAny<string>())).Returns(new ConfigInfo { UniversalMergeOnly = false });
            _unimergeServiceDAL.Setup(x => x.GetPropertyListForForeignEnrollment(It.IsAny<long>())).Returns(new List<PropertyInfo>());
            _unimergeServiceDAL.Setup(x => x.InsertUpdateMergeAction(It.IsAny<MergeTransactionDetail>(), It.IsAny<long>())).Returns(1);
            _unimergeServiceDAL.Setup(x => x.GetPropertyToMerge(It.IsAny<long>(), It.IsAny<long>())).Returns(new DataSet());

            //Act
            _mergeInquiryTransaction = new MergeInquiryTransaction(_mergeTransactionDetail);
            bool result = _mergeInquiryTransaction.Process();

            //Assert
            Assert.AreEqual(true, result);
        }

        /// <summary>
        /// Executes the process when true and universal merge.
        /// </summary>
        [TestMethod]
        public void Execute_Process_When_True_And_UniversalMerge()
        {
            //Arrange
            _unimergeServiceDAL.Setup(x => x.Get(It.IsAny<string>())).Returns(new ConfigInfo { UniversalMergeOnly = true});
            _unimergeServiceDAL.Setup(x => x.GetPropertyListForForeignEnrollment(It.IsAny<long>())).Returns(new List<PropertyInfo>());
            _unimergeServiceDAL.Setup(x => x.InsertUpdateMergeAction(It.IsAny<MergeTransactionDetail>(), It.IsAny<long>())).Returns(1);
            _unimergeServiceDAL.Setup(x => x.GetPropertyToMerge(It.IsAny<long>(), It.IsAny<long>())).Returns(new DataSet());

            //Act
            _mergeInquiryTransaction = new MergeInquiryTransaction(_mergeTransactionDetail);
            bool result = _mergeInquiryTransaction.Process();

            //Assert
            Assert.AreEqual(true, result);
        }

        /// <summary>
        /// Executes the process when data is null.
        /// </summary>
        [TestMethod]
        public void Execute_Process_When_Data_IsNull()
        {
            //Arrange
            _unimergeServiceDAL.Setup(x => x.Get(It.IsAny<string>())).Returns(new ConfigInfo { UniversalMergeOnly = true });
            _unimergeServiceDAL.Setup(x => x.GetPropertyListForForeignEnrollment(It.IsAny<long>())).Returns(new List<PropertyInfo>());
            _unimergeServiceDAL.Setup(x => x.InsertUpdateMergeAction(It.IsAny<MergeTransactionDetail>(), It.IsAny<long>())).Returns(1);
            _unimergeServiceDAL.Setup(x => x.GetPropertyToMerge(It.IsAny<long>(), It.IsAny<long>())).Returns(new DataSet());

            //Act
            _mergeInquiryTransaction = new MergeInquiryTransaction(null);
            bool result = _mergeInquiryTransaction.Process();

            //Assert
            Assert.AreEqual(false, result);
        }

        /// <summary>
        /// Executes the process when get property list for foreign enrollment throws exception.
        /// </summary>
        [TestMethod]
        public void Execute_Process_When_GetPropertyListForForeignEnrollment_Throws_Exception()
        {
            //Arrange
            List<PropertyInfo> propInfo = new List<PropertyInfo>();
            propInfo.Add(new PropertyInfo { PropertyId = 1, PropertyName = "test1" });

            _unimergeServiceDAL.Setup(x => x.Get(It.IsAny<string>())).Returns(new ConfigInfo());
            _unimergeServiceDAL.Setup(x => x.GetPropertyListForForeignEnrollment(It.IsAny<long>())).Throws(new Exception());
            _unimergeServiceDAL.Setup(x => x.InsertUpdateMergeAction(It.IsAny<MergeTransactionDetail>(), It.IsAny<long>())).Returns(1);

            //Act
            _mergeInquiryTransaction = new MergeInquiryTransaction(_mergeTransactionDetail);
            bool result = _mergeInquiryTransaction.Process();

            //Assert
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
            _transactionUpdater = null;
            _mergeTransactionDetail = null;
            _mergeInquiryTransaction = null;
            _unimergeServiceDAL = null;
            _logger = null;
        }
        #endregion

    }
}

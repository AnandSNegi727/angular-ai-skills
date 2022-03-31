using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using OasisLoyalty.UniMergeService.Shared.Entities;
using OasisLoyalty.UniMergeService.Shared.Interfaces;
using QuickMerge.Logging;
using QuickMerge.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuickMerge.UnitTest.View_Models
{
    /// <summary>
    /// 
    /// </summary>
    [TestClass]
    public class MergeDetailViewModelTest
    {
        #region Private constants
        /// <summary>
        /// The moq
        /// </summary>
        private const string MOQ = "Moq";
        /// <summary>
        /// The test
        /// </summary>
        private const string TEST = "Test";
        #endregion

        #region Private variables
        /// <summary>
        /// The merge detail view model
        /// </summary>
        MergeDetailViewModel _mergeDetailViewModel;
        /// <summary>
        /// The unimerge web service
        /// </summary>
        Mock<IUniMergeWebService> _unimergeWebService;
        /// <summary>
        /// The merge transaction detail
        /// </summary>
        MergeTransactionDetail _mergeTransactionDetail;
        /// <summary>
        /// The logging manager wrapper
        /// </summary>
        Mock<ILoggingManagerWrapper> _loggingManagerWrapper;
        #endregion

        #region Test Initialise
        /// <summary>
        /// Tests the initialise.
        /// </summary>
        [TestInitialize]
        public void TestInitialise()
        {
            _mergeTransactionDetail = new MergeTransactionDetail();
            _unimergeWebService = new Mock<IUniMergeWebService>();
            _loggingManagerWrapper = new Mock<ILoggingManagerWrapper>();
            _mergeDetailViewModel = new MergeDetailViewModel(_mergeTransactionDetail, _unimergeWebService.Object, _loggingManagerWrapper.Object);

        }
        #endregion

        #region Test Methods
        /// <summary>
        /// Tests the action.
        /// </summary>
        [TestMethod]
        public void TestAction()
        {
            //Arrange
            _mergeTransactionDetail.Action = TEST;
            //Assert
            Assert.IsNotNull(_mergeDetailViewModel.Action);
            Assert.AreEqual(TEST, _mergeDetailViewModel.Action);
        }
        /// <summary>
        /// Tests the action description.
        /// </summary>
        [TestMethod]
        public void TestActionDescription()
        {
            //Arrange
            _mergeTransactionDetail.ActionDescription = TEST;
            //Assert
            Assert.IsNotNull(_mergeDetailViewModel.ActionDescription);
            Assert.AreEqual(TEST, _mergeDetailViewModel.ActionDescription);
        }
        /// <summary>
        /// Tests the can retry returns false.
        /// </summary>
        [TestMethod]
        public void TestCanRetryReturnsFalse()
        {
            //Arrange
            _mergeTransactionDetail.CanRetry = false;
            //Assert
            Assert.IsNotNull(_mergeDetailViewModel.CanRetry);
            Assert.AreEqual(false, _mergeDetailViewModel.CanRetry);
        }
        /// <summary>
        /// Tests the can retry returns true.
        /// </summary>
        [TestMethod]
        public void TestCanRetryReturnsTrue()
        {
            //Arrange
            _mergeTransactionDetail.CanRetry = true;
            //Assert
            Assert.IsNotNull(_mergeDetailViewModel.CanRetry);
            Assert.AreEqual(true, _mergeDetailViewModel.CanRetry);
        }
        /// <summary>
        /// Tests the last updated date time.
        /// </summary>
        [TestMethod]
        public void TestLastUpdatedDateTime()
        {
            //Arrange
            _mergeTransactionDetail.LastUpdatedDateTime = DateTime.MinValue;
            //Assert
            Assert.IsNotNull(_mergeDetailViewModel.LastUpdatedDateTime);
            Assert.AreEqual(DateTime.MinValue, _mergeDetailViewModel.LastUpdatedDateTime);
        }
        /// <summary>
        /// Tests the long status.
        /// </summary>
        [TestMethod]
        public void TestLongStatus()
        {
            //Arrange
            _mergeTransactionDetail.LongStatus = TEST;
            //Assert
            Assert.IsNotNull(_mergeDetailViewModel.LongStatus);
            Assert.AreEqual(TEST, _mergeDetailViewModel.LongStatus);
        }
        /// <summary>
        /// Tests the manual retry count.
        /// </summary>
        [TestMethod]
        public void TestManualRetryCount()
        {
            //Arrange
            _mergeTransactionDetail.ManualRetryCount = 1;
            //Assert
            Assert.IsNotNull(_mergeDetailViewModel.ManualRetryCount);
            Assert.AreEqual(1, _mergeDetailViewModel.ManualRetryCount);
        }
        /// <summary>
        /// Tests the merge action identifier.
        /// </summary>
        [TestMethod]
        public void TestMergeActionID()
        {
            //Arrange
            _mergeTransactionDetail.MergeActionId = 10;
            //Assert
            Assert.IsNotNull(_mergeDetailViewModel.MergeActionId);
            Assert.AreEqual(10, _mergeDetailViewModel.MergeActionId);
        }
        /// <summary>
        /// Tests the merge detail identifier.
        /// </summary>
        [TestMethod]
        public void TestMergeDetailID()
        {
            //Arrange
            _mergeTransactionDetail.MergeDetailID = 10;
            //Assert
            Assert.IsNotNull(_mergeDetailViewModel.MergeDetailID);
            Assert.AreEqual(10, _mergeDetailViewModel.MergeDetailID);
        }
        /// <summary>
        /// Tests the merge enquiry session identifier.
        /// </summary>
        [TestMethod]
        public void TestMergeEnquirySessionId()
        {
            //Arrange
            _mergeTransactionDetail.MergeEnquirySessionId = 10;
            //Assert
            Assert.IsNotNull(_mergeDetailViewModel.MergeEnquirySessionId);
            Assert.AreEqual(10, _mergeDetailViewModel.MergeEnquirySessionId);
        }
        /// <summary>
        /// Tests the outbound transaction identifier.
        /// </summary>
        [TestMethod]
        public void TestOutboundTransactionId()
        {
            //Arrange
            _mergeTransactionDetail.OutboundTransactionId = 10;
            //Assert
            Assert.IsNotNull(_mergeDetailViewModel.OutboundTransactionId);
            Assert.AreEqual(10, _mergeDetailViewModel.OutboundTransactionId);
        }
        /// <summary>
        /// Tests the property identifier.
        /// </summary>
        [TestMethod]
        public void TestPropertyId()
        {
            //Arrange
            _mergeTransactionDetail.PropertyId = 10;
            //Assert
            Assert.IsNotNull(_mergeDetailViewModel.PropertyId);
            Assert.AreEqual(10, _mergeDetailViewModel.PropertyId);
        }
        /// <summary>
        /// Tests the name of the property.
        /// </summary>
        [TestMethod]
        public void TestPropertyName()
        {
            //Arrange
            _mergeTransactionDetail.PropertyName = TEST;
            //Assert
            Assert.IsNotNull(_mergeDetailViewModel.PropertyName);
            Assert.AreEqual(TEST, _mergeDetailViewModel.PropertyName);
        }
        /// <summary>
        /// Tests the reason comment.
        /// </summary>
        [TestMethod]
        public void TestReasonComment()
        {
            //Arrange
            _mergeTransactionDetail.ReasonComment = TEST;
            //Assert
            Assert.IsNotNull(_mergeDetailViewModel.ReasonComment);
            Assert.AreEqual(TEST, _mergeDetailViewModel.ReasonComment);
        }
        /// <summary>
        /// Tests the reference entity.
        /// </summary>
        [TestMethod]
        public void TestReferenceEntity()
        {
            //Arrange
            _mergeTransactionDetail.ReferenceEntity = TEST;
            //Assert
            Assert.IsNotNull(_mergeDetailViewModel.ReferenceEntity);
            Assert.AreEqual(TEST, _mergeDetailViewModel.ReferenceEntity);
        }
        /// <summary>
        /// Tests the reference identifier.
        /// </summary>
        [TestMethod]
        public void TestReferenceID()
        {
            //Arrange
            _mergeTransactionDetail.ReferenceID = 10;
            //Assert
            Assert.IsNotNull(_mergeDetailViewModel.ReferenceID);
            Assert.AreEqual(10, _mergeDetailViewModel.ReferenceID);
        }
        /// <summary>
        /// Tests the row status.
        /// </summary>
        [TestMethod]
        public void TestRowStatus()
        {
            //Arrange
            _mergeTransactionDetail.RowStatus = TEST;
            //Assert
            Assert.IsNotNull(_mergeDetailViewModel.RowStatus);
            Assert.AreEqual(TEST, _mergeDetailViewModel.RowStatus);
        }
        /// <summary>
        /// Tests the status.
        /// </summary>
        [TestMethod]
        public void TestStatus()
        {
            //Arrange
            _mergeTransactionDetail.Status = TEST;
            //Assert
            Assert.IsNotNull(_mergeDetailViewModel.Status);
            Assert.AreEqual(TEST, _mergeDetailViewModel.Status);
        }
        /// <summary>
        /// Tests the survivor player identifier.
        /// </summary>
        [TestMethod]
        public void TestSurvivorPlayerId()
        {
            //Arrange
            _mergeTransactionDetail.SurvivorPlayerId = 10;
            //Assert
            Assert.IsNotNull(_mergeDetailViewModel.SurvivorPlayerId);
            Assert.AreEqual(10, _mergeDetailViewModel.SurvivorPlayerId);
        }
        /// <summary>
        /// Tests the survivor universal player identifier.
        /// </summary>
        [TestMethod]
        public void TestSurvivorUniversalPlayerID()
        {
            //Arrange
            _mergeTransactionDetail.SurvivorUniversalPlayerID = TEST;
            //Assert
            Assert.IsNotNull(_mergeDetailViewModel.SurvivorUniversalPlayerID);
            Assert.AreEqual(TEST, _mergeDetailViewModel.SurvivorUniversalPlayerID);
        }
        /// <summary>
        /// Tests the transaction date time.
        /// </summary>
        [TestMethod]
        public void TestTransactionDateTime()
        {
            //Arrange
            _mergeTransactionDetail.TransactionDateTime = DateTimeOffset.MinValue;
            //Assert
            Assert.IsNotNull(_mergeDetailViewModel.TransactionDateTime);
            Assert.AreEqual(DateTimeOffset.MinValue, _mergeDetailViewModel.TransactionDateTime);
        }
        /// <summary>
        /// Tests the victim player identifier.
        /// </summary>
        [TestMethod]
        public void TestVictimPlayerId()
        {
            //Arrange
            _mergeTransactionDetail.VictimPlayerId = 10;
            //Assert
            Assert.IsNotNull(_mergeDetailViewModel.VictimPlayerId);
            Assert.AreEqual(10, _mergeDetailViewModel.VictimPlayerId);
        }
        /// <summary>
        /// Tests the victim universal player identifier.
        /// </summary>
        [TestMethod]
        public void TestVictimUniversalPlayerID()
        {
            //Arrange
            _mergeTransactionDetail.VictimUniversalPlayerID = TEST;
            //Assert
            Assert.IsNotNull(_mergeDetailViewModel.VictimUniversalPlayerID);
            Assert.AreEqual(TEST, _mergeDetailViewModel.VictimUniversalPlayerID);
        }
        /// <summary>
        /// Tests the process validate retry.
        /// </summary>
        [TestMethod]
        public void TestProcessValidateRetry()
        {
            //Act
            bool result = _mergeDetailViewModel.RetryCommand.CanExecute(null);
            //Assert
            Assert.IsTrue(result);
            Assert.IsNotNull(result);
        }
        /// <summary>
        /// Tests the process retry when parameter is null.
        /// </summary>
        [TestMethod]
        public void TestProcessRetry_When_param_Is_Null()
        {
            //Arrange
            _unimergeWebService.Setup(x => x.InsertUpdateMergeAction(It.IsAny<MergeTransactionDetail>(), It.IsAny<long>())).Returns(1);
            _unimergeWebService.Setup(x => x.GetAllActiveTransactions(It.IsAny<int>(), It.IsAny<long?>(), It.IsAny<char>(), It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<string>())).Returns(new List<MergeTransactionDetail> { new MergeTransactionDetail { Status = "Success", ReasonComment = TEST, ManualRetryCount = 1 } });
            App.ConfigValues = new ConfigInfo();
            App.ConfigValues.MaximumManualRetryCount = 3;
            //Act
            _mergeDetailViewModel.RetryCommand.Execute(null);
            //Assert
            _unimergeWebService.Verify(x => x.GetAllActiveTransactions(It.IsAny<int>(), It.IsAny<long?>(), It.IsAny<char?>(), It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<string>()), Times.Never);
            _unimergeWebService.Verify(x => x.ErrorLog(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }
        /// <summary>
        /// Tests the process retry when parameter is not null.
        /// </summary>
        [TestMethod]
        public void TestProcessRetry_When_param_Is_Not_Null()
        {
            //Arrange
            _unimergeWebService.Setup(x => x.InsertUpdateMergeAction(It.IsAny<MergeTransactionDetail>(), It.IsAny<long>())).Returns(1);
            _unimergeWebService.Setup(x => x.GetAllActiveTransactions(It.IsAny<int>(), It.IsAny<long?>(), It.IsAny<char?>(), It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<string>())).Returns(new List<MergeTransactionDetail> { new MergeTransactionDetail { Status = "Success", ReasonComment = TEST, ManualRetryCount = 1 } });
            App.ConfigValues = new ConfigInfo();
            App.ConfigValues.MaximumManualRetryCount = 3;
            //Act
            object param = new object();
            _mergeDetailViewModel.RetryCommand.Execute(param);
            //Assert
            _unimergeWebService.Verify(x => x.GetAllActiveTransactions(It.IsAny<int>(), It.IsAny<long?>(), It.IsAny<char?>(), It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<string>()), Times.Once);
            _unimergeWebService.Verify(x => x.ErrorLog(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }
        /// <summary>
        /// Tests the process retry when insert update merge action throws error.
        /// </summary>
        [TestMethod]
        public void TestProcessRetry_When_InsertUpdateMergeAction_Throws_Error()
        {
            //Arrange
            _unimergeWebService.Setup(x => x.InsertUpdateMergeAction(It.IsAny<MergeTransactionDetail>(), It.IsAny<long>())).Throws(new Exception { });
            _unimergeWebService.Setup(x => x.GetAllActiveTransactions(It.IsAny<int>(), It.IsAny<long?>(), It.IsAny<char?>(), It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<string>())).Returns(new List<MergeTransactionDetail> { new MergeTransactionDetail { Status = "Success", ReasonComment = TEST, ManualRetryCount = 1 } });
            App.ConfigValues = new ConfigInfo();
            App.ConfigValues.MaximumManualRetryCount = 3;
            _loggingManagerWrapper.Setup(x => x.WriteError(It.IsAny<object>()));
            _unimergeWebService.Setup(x => x.ErrorLog(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()));
            //Act
            object param = new object();
            _mergeDetailViewModel.RetryCommand.Execute(param);
            //Assert
            _unimergeWebService.Verify(x => x.GetAllActiveTransactions(It.IsAny<int>(), It.IsAny<long?>(), It.IsAny<char?>(), It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<string>()), Times.Never);
            _unimergeWebService.Verify(x => x.ErrorLog(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Once);
            _loggingManagerWrapper.Verify(x => x.WriteError(It.IsAny<object>()), Times.Once);
        }
        /// <summary>
        /// Tests the process retry when get all active transactions throws error.
        /// </summary>
        [TestMethod]
        public void TestProcessRetry_When_GetAllActiveTransactions_Throws_Error()
        {
            //Arrange
            _unimergeWebService.Setup(x => x.InsertUpdateMergeAction(It.IsAny<MergeTransactionDetail>(), It.IsAny<long>())).Returns(1);
            _unimergeWebService.Setup(x => x.GetAllActiveTransactions(It.IsAny<int>(), It.IsAny<long?>(), It.IsAny<char?>(), It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<string>())).Throws(new Exception { });
            App.ConfigValues = new ConfigInfo();
            App.ConfigValues.MaximumManualRetryCount = 3;
            _loggingManagerWrapper.Setup(x => x.WriteError(It.IsAny<object>()));
            _unimergeWebService.Setup(x => x.ErrorLog(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()));
            //Act
            object param = new object();
            _mergeDetailViewModel.RetryCommand.Execute(param);
            //Assert
            _unimergeWebService.Verify(x => x.GetAllActiveTransactions(It.IsAny<int>(), It.IsAny<long?>(), It.IsAny<char?>(), It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<string>()), Times.Once);
            _unimergeWebService.Verify(x => x.ErrorLog(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Once);
            _loggingManagerWrapper.Verify(x => x.WriteError(It.IsAny<object>()), Times.Once);
        }
        #endregion

        #region Test Cleanup
        /// <summary>
        /// Tests the cleanup.
        /// </summary>
        [TestCleanup]
        public void TestCleanup()
        {
            _unimergeWebService = null;
            _mergeTransactionDetail = null;
            _loggingManagerWrapper = null;
        }
        #endregion

    }
}

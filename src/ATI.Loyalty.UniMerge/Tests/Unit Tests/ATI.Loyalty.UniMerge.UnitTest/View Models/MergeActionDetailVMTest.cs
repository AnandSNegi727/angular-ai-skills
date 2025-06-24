using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using ATI.Loyalty.UniMergeService.Shared.Entities;
using ATI.Loyalty.UniMergeService.Shared.Interfaces;
using UniMerge.Common;
using UniMerge.Logging;
using UniMerge.ViewModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniMerge.UnitTest
{
    /// <summary>
    /// 
    /// </summary>
    [TestClass]
    public class MergeActionDetailVMTest
    {
        #region Private Constants
        /// <summary>
        /// The moq
        /// </summary>
        private const string MOQ = "Moq";
        /// <summary>
        /// The exception
        /// </summary>
        private const string EXCEPTION = "Exception of type 'System.Exception' was thrown.";
        /// <summary>
        /// The test
        /// </summary>
        private const string TEST = "Test";
        /// <summary>
        /// a
        /// </summary>
        private const string A = "A";
        #endregion

        #region Private variables
        /// <summary>
        /// The merge action detail vm
        /// </summary>
        private MergeActionDetailVM _mergeActionDetailVM;
        /// <summary>
        /// The unimerge web service
        /// </summary>
        private Mock<IUniMergeWebService> _unimergeWebService;
        /// <summary>
        /// The logging manager wrapper
        /// </summary>
        private Mock<ILoggingManagerWrapper> _loggingManagerWrapper;
        /// <summary>
        /// The merge utility wrapper
        /// </summary>
        private Mock<IMergeUtlityWrapper> _mergeUtilityWrapper;
        #endregion

        #region Test Initialise
        /// <summary>
        /// Tests the initialise.
        /// </summary>
        [TestInitialize]
        public void TestInitialise()
        {
            _unimergeWebService = new Mock<IUniMergeWebService>();
            _loggingManagerWrapper = new Mock<ILoggingManagerWrapper>();
            _mergeUtilityWrapper = new Mock<IMergeUtlityWrapper>();
            _mergeActionDetailVM = new MergeActionDetailVM(_unimergeWebService.Object, _loggingManagerWrapper.Object,_mergeUtilityWrapper.Object);
        }
        #endregion

        #region Test Methods
        /// <summary>
        /// Tests the merge enquiry session.
        /// </summary>
        [TestMethod]
        public void TestMergeEnquirySession()
        {
            //Arrange
            _mergeActionDetailVM.MergeEnquirySessionID = 10;
            //Act
            long result = _mergeActionDetailVM.MergeEnquirySessionID;
            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(10, result);
        }
        /// <summary>
        /// Tests the records.
        /// </summary>
        [TestMethod]
        public void TestRecords()
        {
            //Arrange
            ObservableCollection<MergeDetailViewModel> _records = new ObservableCollection<MergeDetailViewModel>();
            MergeTransactionDetail mergeTransactionDetail = new MergeTransactionDetail();
            mergeTransactionDetail.Action = A;
            mergeTransactionDetail.CanRetry = true;
            mergeTransactionDetail.LongStatus = TEST;
            mergeTransactionDetail.ManualRetryCount = 0;

            MergeDetailViewModel mergeDetailViewModel = new MergeDetailViewModel(mergeTransactionDetail, _unimergeWebService.Object, _loggingManagerWrapper.Object);
            _records.Add(mergeDetailViewModel);

            //Act
            _mergeActionDetailVM.Records = _records;
            ObservableCollection<MergeDetailViewModel> expected = _mergeActionDetailVM.Records;

            //Assert
            Assert.AreEqual(A, expected[0].Action);
            Assert.AreEqual(TEST, expected[0].LongStatus);
            Assert.AreEqual(true, expected[0].CanRetry);
            Assert.AreEqual(0, expected[0].ManualRetryCount);
        }
        /// <summary>
        /// Tests the validate close.
        /// </summary>
        [TestMethod]
        public void TestValidateClose()
        {
            //Act
            bool result = _mergeActionDetailVM.CloseCommand.CanExecute(null);
            //Assert
            Assert.IsTrue(result);
            Assert.IsNotNull(result);
        }

        /// <summary>
        /// Tests the process retry all when status is success.
        /// </summary>
        [TestMethod]
        public void TestProcessRetryAllWhenStatusIsSuccess()
        {
            //Arrange
            _unimergeWebService.Setup(x => x.GetAllActiveTransactions(It.IsAny<int>(), It.IsAny<long?>(), It.IsAny<char?>(), It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<string>())).Returns(new List<MergeTransactionDetail> { new MergeTransactionDetail { Status = "Success" } });
            //Act
            _mergeActionDetailVM.RetryAllCommand.Execute(null);
            //Assert
            _unimergeWebService.Verify(x => x.GetAllActiveTransactions(It.IsAny<int>(), It.IsAny<long?>(), It.IsAny<char?>(), It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<string>()), Times.Once);
            _unimergeWebService.Verify(x => x.ErrorLog(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        [TestMethod]
        public void TestProcessRetryAllWhenStatusIsSuccessWithRetry()
        {
            //Arrange
            _unimergeWebService.Setup(x => x.GetAllActiveTransactions(It.IsAny<int>(), It.IsAny<long?>(), It.IsAny<char?>(), It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<string>())).Returns(new List<MergeTransactionDetail> {
            { new MergeTransactionDetail { Status = "Success" } },
            { new MergeTransactionDetail { Status = "Failed" } },
            { new MergeTransactionDetail { Status = "InProgress" } }});
            App.ConfigValues = new ConfigInfo();
            App.ConfigValues.MaximumManualRetryCount = 0;
            //Act
            _mergeActionDetailVM.RetryAllCommand.Execute(null);
            //Assert
            _unimergeWebService.Verify(x => x.GetAllActiveTransactions(It.IsAny<int>(), It.IsAny<long?>(), It.IsAny<char?>(), It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<string>()), Times.Once);
            _unimergeWebService.Verify(x => x.ErrorLog(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        /// <summary>
        /// Tests the process retry all when status is failed.
        /// </summary>
        [TestMethod]
        public void TestProcessRetryAllWhenStatusIsFailed()
        {
            //Arrange
            _unimergeWebService.Setup(x => x.GetAllActiveTransactions(It.IsAny<int>(), It.IsAny<long?>(), It.IsAny<char?>(), It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<string>())).Returns(new List<MergeTransactionDetail> { new MergeTransactionDetail { Status = "Failed", ManualRetryCount = 3 } });
            App.ConfigValues = new ConfigInfo();
            App.ConfigValues.MaximumManualRetryCount = 1;
            //Act
            _mergeActionDetailVM.RetryAllCommand.Execute(null);
            //Assert
            _unimergeWebService.Verify(x => x.GetAllActiveTransactions(It.IsAny<int>(), It.IsAny<long?>(), It.IsAny<char?>(), It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<string>()), Times.Once);
            _unimergeWebService.Verify(x => x.ErrorLog(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }
        /// <summary>
        /// Tests the process retry all when get active transaction throws exception.
        /// </summary>
        [TestMethod]
        public void TestProcessRetryAllWhenGetActiveTransactionThrowsException()
        {
            //Arrange
            _unimergeWebService.Setup(x => x.GetAllActiveTransactions(It.IsAny<int>(), It.IsAny<long?>(), It.IsAny<char?>(), It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<string>())).Throws(new Exception { });
            _loggingManagerWrapper.Setup(x => x.WriteError(It.IsAny<object>()));
            App.ConfigValues = new ConfigInfo();
            App.ConfigValues.MaximumManualRetryCount = 1;
            //Act
            _mergeActionDetailVM.RetryAllCommand.Execute(null);
            //Assert
            _unimergeWebService.Verify(x => x.GetAllActiveTransactions(It.IsAny<int>(), It.IsAny<long?>(), It.IsAny<char?>(), It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<string>()), Times.Once);
            _loggingManagerWrapper.Verify(x => x.WriteError(It.IsAny<object>()), Times.Once);
            _unimergeWebService.Verify(x => x.ErrorLog(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Once);
        }
        /// <summary>
        /// Tests the process retry all when logging manager throws exception.
        /// </summary>
        [TestMethod]
        public void TestProcessRetryAllWhenLoggingManagerThrowsException()
        {
            //Arrange
            _unimergeWebService.Setup(x => x.GetAllActiveTransactions(It.IsAny<int>(), It.IsAny<long?>(), It.IsAny<char?>(), It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<string>())).Throws(new Exception { });
            _loggingManagerWrapper.Setup(x => x.WriteError(It.IsAny<object>())).Throws(new Exception { });
            App.ConfigValues = new ConfigInfo();
            App.ConfigValues.MaximumManualRetryCount = 1;
            try
            {
                //Act
                _mergeActionDetailVM.RetryAllCommand.Execute(null);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(MOQ, ex.Source);
                Assert.AreEqual(EXCEPTION, ex.Message);
                _unimergeWebService.Verify(x => x.ErrorLog(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
            }
        }

        /// <summary>
        /// Tests the close command.
        /// </summary>
        [TestMethod]
        public void Test_Close_Command()
        {
            //Arrange
            _mergeUtilityWrapper.Setup(x => x.HidePopUpControl());
            //Act
            _mergeActionDetailVM.CloseCommand.Execute(null);
            //Assert
            _mergeUtilityWrapper.Verify(x => x.HidePopUpControl(), Times.Once);
        }

        /// <summary>
        /// Tests the close command throws error.
        /// </summary>
        [TestMethod]
        public void Test_Close_Command_Throws_Error()
        {
            //Arrange
            _mergeUtilityWrapper.Setup(x => x.HidePopUpControl()).Throws(new Exception { });
            //Act
            _mergeActionDetailVM.CloseCommand.Execute(null);
            //Assert
            _loggingManagerWrapper.Verify(x => x.WriteError(It.IsAny<object>()), Times.Once);
            _unimergeWebService.Verify(x => x.ErrorLog(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Once);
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
            _loggingManagerWrapper = null;
            _mergeUtilityWrapper = null;
        }
        #endregion
    }
}

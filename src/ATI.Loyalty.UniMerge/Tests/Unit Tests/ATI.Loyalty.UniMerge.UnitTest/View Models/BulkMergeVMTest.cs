using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using OasisLoyalty.UniMergeService.Shared.Entities;
using OasisLoyalty.UniMergeService.Shared.Interfaces;
using QuickMerge.Common;
using QuickMerge.Logging;
using QuickMerge.ViewModel;
using System;
using System.Collections.Generic;
using System.Data;

namespace QuickMerge.UnitTest.View_Models
{
    [TestClass]
    public class BulkMergeVMTest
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
        /// <summary>
        /// The survivor
        /// </summary>
        private const string Survivor = "Test001";
        /// <summary>
        /// The victim
        /// </summary>
        private const string Victim = "Test002";
        #endregion

        #region Private variables
        /// <summary>
        /// The merge detail view model
        /// </summary>
        BulkMergeVM _bulkMergeVM;
        /// <summary>
        /// The unimerge web service
        /// </summary>
        Mock<IUniMergeWebService> _unimergeWebService;
        /// <summary>
        /// The logging manager wrapper
        /// </summary>
        Mock<ILoggingManagerWrapper> _loggingManagerWrapper;
        /// <summary>
        /// The merge utility wrapper
        /// </summary>
        Mock<IMergeUtlityWrapper> _mergeUtilityWrapper;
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
            _bulkMergeVM = new BulkMergeVM(_unimergeWebService.Object, _loggingManagerWrapper.Object, _mergeUtilityWrapper.Object);
        }
        #endregion

        #region Test Methods

        /// <summary>
        /// Tests the failed records.
        /// </summary>
        [TestMethod]
        public void TestFailedRecords()
        {
            //Arrange
            _bulkMergeVM.FailedRecords = new DataTable();
            //Act
            DataTable dt = _bulkMergeVM.FailedRecords;
            //Assert
            Assert.IsNotNull(dt);
        }

        /// <summary>
        /// Tests the records to process.
        /// </summary>
        [TestMethod]
        public void TestRecordsToProcess()
        {
            //Arrange
            _bulkMergeVM.RecordsToProcess = new DataTable();
            //Act
            DataTable dt = _bulkMergeVM.RecordsToProcess;
            //Assert
            Assert.IsNotNull(dt);
        }

        /// <summary>
        /// Tests the error message.
        /// </summary>
        [TestMethod]
        public void TestErrorMessage()
        {
            //Arrange
            _bulkMergeVM.ErrorMessage = TEST;
            //Assert
            Assert.IsNotNull(_bulkMergeVM.ErrorMessage);
            Assert.AreEqual(TEST, _bulkMergeVM.ErrorMessage);
        }

        /// <summary>
        /// Tests the name of the file.
        /// </summary>
        [TestMethod]
        public void TestFileName()
        {
            //Arrange
            _bulkMergeVM.FileName = TEST;
            //Assert
            Assert.IsNotNull(_bulkMergeVM.FileName);
            Assert.AreEqual(TEST, _bulkMergeVM.FileName);
        }

        /// <summary>
        /// Tests the upload label.
        /// </summary>
        [TestMethod]
        public void TestUploadLabel()
        {
            //Arrange
            _bulkMergeVM.UploadLabel = TEST;
            //Assert
            Assert.IsNotNull(_bulkMergeVM.UploadLabel);
            Assert.AreEqual(TEST, _bulkMergeVM.UploadLabel);
        }

        /// <summary>
        /// Tests the validate initiate merge.
        /// </summary>
        [TestMethod]
        public void TestValidateInitiateMerge()
        {
            //Arrange
            object param = new object();

            DataTable dt = new DataTable();
            dt.Columns.Add("Survivor");
            dt.Columns.Add("Victim");
            DataRow _dr = dt.NewRow();
            _dr["Survivor"] = Survivor;
            _dr["Victim"] = Victim;
            dt.Rows.Add(_dr);
            _bulkMergeVM.RecordsToProcess = dt;

            //Act
            bool result = _bulkMergeVM.InitiateMerge.CanExecute(param);

            //Assert
            Assert.IsTrue(result);
            Assert.IsNotNull(result);
        }

        /// <summary>
        /// Tests the initiate merge process.
        /// </summary>
        [TestMethod]
        public void TestInitiateMergeProcess_When_param_Is_Null()
        {
            //Arrange
            _unimergeWebService.Setup(x => x.GetMassMergeID(It.IsAny<int>())).Returns(1);
            _unimergeWebService.Setup(x => x.GetMergePlayerInfo(It.IsAny<string>())).Returns(1);
            _unimergeWebService.Setup(x => x.InsertMergeSessionValues(It.IsAny<string>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<long>(), It.IsAny<DateTimeOffset>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>())).Returns(1);
            _unimergeWebService.Setup(x => x.InsertUpdateMergeAction(It.IsAny<MergeTransactionDetail>(), It.IsAny<long>())).Returns(1);
           
            //Act
            _bulkMergeVM.InitiateMerge.Execute(null);
            
            //Assert
            _unimergeWebService.Verify(x => x.ErrorLog(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
            _unimergeWebService.Verify(x => x.InsertMergeSessionValues(It.IsAny<string>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<long>(), It.IsAny<DateTimeOffset>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>()), Times.Never);
         }

        /// <summary>
        /// Tests the initiate merge process when parameter is not null.
        /// </summary>
        [TestMethod]
        public void TestInitiateMergeProcess_When_param_Is_Not_Null()
        {
            //Arrange
            object param = new object();

            DataTable dt = new DataTable();
            dt.Columns.Add("Survivor");
            dt.Columns.Add("Victim");
            DataRow _dr = dt.NewRow();
            _dr["Survivor"] = Survivor;
            _dr["Victim"] = Victim;
            dt.Rows.Add(_dr);
            _bulkMergeVM.RecordsToProcess = dt;

            _unimergeWebService.Setup(x => x.GetMassMergeID(It.IsAny<int>())).Returns(1);
            _unimergeWebService.Setup(x => x.GetMergePlayerInfo(It.IsAny<string>())).Returns(1);
            _unimergeWebService.Setup(x => x.InsertMergeSessionValues(It.IsAny<string>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<long>(), It.IsAny<DateTimeOffset>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long?>())).Returns(1);
            _unimergeWebService.Setup(x => x.InsertUpdateMergeAction(It.IsAny<MergeTransactionDetail>(), It.IsAny<long>())).Returns(1);
            
            //Act
            _bulkMergeVM.InitiateMerge.Execute(param);
            
            //Assert
            _unimergeWebService.Verify(x => x.ErrorLog(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
            _unimergeWebService.Verify(x => x.GetMassMergeID(It.IsAny<int>()), Times.Once);
            _unimergeWebService.Verify(x => x.GetMergePlayerInfo(It.IsAny<string>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Tests the initiate merge process when get mass merge identifier throws exception.
        /// </summary>
        [TestMethod]
        public void TestInitiateMergeProcess_When_GetMassMergeID_ThrowsException()
        {
            //Arrange
            object param = new object();

            DataTable dt = new DataTable();
            dt.Columns.Add("Survivor");
            dt.Columns.Add("Victim");
            DataRow _dr = dt.NewRow();
            _dr["Survivor"] = Survivor;
            _dr["Victim"] = Victim;
            dt.Rows.Add(_dr);
            _bulkMergeVM.RecordsToProcess = dt;

            _unimergeWebService.Setup(x => x.GetMassMergeID(It.IsAny<int>())).Throws(new Exception());
            _unimergeWebService.Setup(x => x.GetMergePlayerInfo(It.IsAny<string>())).Returns(1);
            _unimergeWebService.Setup(x => x.InsertMergeSessionValues(It.IsAny<string>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>(), It.IsAny<long>(), It.IsAny<DateTimeOffset>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long?>())).Returns(1);
            _unimergeWebService.Setup(x => x.InsertUpdateMergeAction(It.IsAny<MergeTransactionDetail>(), It.IsAny<long>())).Returns(1);

            //Act
            _bulkMergeVM.InitiateMerge.Execute(param);

            //Assert
            _unimergeWebService.Verify(x => x.ErrorLog(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Once);
            _loggingManagerWrapper.Verify(x => x.WriteError(It.IsAny<object>()), Times.Once);
        }

        /// <summary>
        /// Tests the validate cancel upload.
        /// </summary>
        [TestMethod]
        public void TestValidateCancelUpload()
        {
            //Act
            bool result = _bulkMergeVM.CancelUpload.CanExecute(null);
            //Assert
            Assert.IsTrue(result);
            Assert.IsNotNull(result);
        }

        /// <summary>
        /// Tests the validate view past merges.
        /// </summary>
        [TestMethod]
        public void TestValidateViewPastMerges()
        {
            //Act
            bool result = _bulkMergeVM.ViewPastMerges.CanExecute(null);
            //Assert
            Assert.IsTrue(result);
            Assert.IsNotNull(result);
        }

        /// <summary>
        /// Tests the validate down load report.
        /// </summary>
        [TestMethod]
        public void TestValidateDownLoadReport()
        {
            //Act
            bool result = _bulkMergeVM.DownloadReport.CanExecute(null);
            //Assert
            Assert.IsTrue(result);
            Assert.IsNotNull(result);
        }

        /// <summary>
        /// Tests the browse command.
        /// </summary>
        [TestMethod]
        public void TestValidateBrowseCommand()
        {
            //Act
            bool result = _bulkMergeVM.BrowseCommand.CanExecute(null);
            //Assert
            Assert.IsTrue(result);
            Assert.IsNotNull(result);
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
            _bulkMergeVM = null;
            _loggingManagerWrapper = null;
        }
        #endregion
    }
}

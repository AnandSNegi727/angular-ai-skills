using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using ATI.Loyalty.UniMergeService.Shared.Entities;
using ATI.Loyalty.UniMergeService.Shared.Interfaces;
using UniMerge.Common;
using UniMerge.Entities;
using UniMerge.Logging;
using UniMerge.ViewModel;
using UniMerge.Wrappers;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace UniMerge.UnitTest.View_Models
{
    /// <summary>
    /// 
    /// </summary>
    [TestClass]
    public class MergeHistorySessionVMTest
    {
        #region Private Constants
        /// <summary>
        /// The test
        /// </summary>
        private const string TEST = "Test";
        /// <summary>
        /// The moq
        /// </summary>
        private const string MOQ = "Moq";
        /// <summary>
        /// The none
        /// </summary>
        private const string NONE = "<none>";
        #endregion

        #region Private Variables
        /// <summary>
        /// The unimerge web service
        /// </summary>
        Mock<IUniMergeWebService> _unimergeWebService;
        /// <summary>
        /// The logging manager wrapper
        /// </summary>
        Mock<ILoggingManagerWrapper> _loggingManagerWrapper;
        /// <summary>
        /// The CSV wrapper
        /// </summary>
        Mock<ICSVWrapper> _csvWrapper;
        /// <summary>
        /// The merge history session vm
        /// </summary>
        MergeHistorySessionVM _mergeHistorySessionVM;
        /// <summary>
        /// The merge utility wrapper
        /// </summary>
        Mock<IMergeUtlityWrapper> _mergeUtilityWrapper;
        long totalRecords;
        #endregion

        #region Test Initialise
        /// <summary>
        /// Tests the intialise.
        /// </summary>
        [TestInitialize]
        public void TestIntialise()
        {
            _unimergeWebService = new Mock<IUniMergeWebService>();
            _loggingManagerWrapper = new Mock<ILoggingManagerWrapper>();
            _csvWrapper = new Mock<ICSVWrapper>();
            _mergeUtilityWrapper = new Mock<IMergeUtlityWrapper>();
            _mergeHistorySessionVM = new MergeHistorySessionVM(_unimergeWebService.Object, _loggingManagerWrapper.Object, _csvWrapper.Object, _mergeUtilityWrapper.Object);
        }
        #endregion

        #region Test Methods
        /// <summary>
        /// Tests the end date filter.
        /// </summary>
        [TestMethod]
        public void Test_EndDateFilter()
        {
            //Arrange
            _mergeHistorySessionVM.EndDateFilter = DateTime.MaxValue;
            //Assert
            Assert.AreEqual(DateTime.MaxValue, _mergeHistorySessionVM.EndDateFilter);
        }
        /// <summary>
        /// Tests the nullable end date filter.
        /// </summary>
        [TestMethod]
        public void Test_Nullable_EndDateFilter()
        {
            //Arrange
            _mergeHistorySessionVM.EndDateFilter = null;
            //Assert
            Assert.IsNull(_mergeHistorySessionVM.EndDateFilter);
        }
        /// <summary>
        /// Tests the start date filter.
        /// </summary>
        [TestMethod]
        public void Test_StartDateFilter()
        {
            //Arrange
            _mergeHistorySessionVM.StartDateFilter = DateTime.MaxValue;
            //Assert
            Assert.AreEqual(DateTime.MaxValue, _mergeHistorySessionVM.StartDateFilter);
        }
        /// <summary>
        /// Tests the nullable start date filter.
        /// </summary>
        [TestMethod]
        public void Test_Nullable_StartDateFilter()
        {
            //Arrange
            _mergeHistorySessionVM.StartDateFilter = null;
            //Assert
            Assert.IsNull(_mergeHistorySessionVM.StartDateFilter);
        }
        /// <summary>
        /// Tests the merge history records.
        /// </summary>
        [TestMethod]
        public void Test_MergeHistoryRecords()
        {
            //Arrange
            _mergeHistorySessionVM.MergeHistoryRecords = new ObservableCollection<MergeEnquiryHistory>(new List<MergeEnquiryHistory> { new MergeEnquiryHistory { MassMergeId = 10, Status = TEST } });
            //Assert
            Assert.IsNotNull(_mergeHistorySessionVM.MergeHistoryRecords);
            Assert.AreEqual(10, _mergeHistorySessionVM.MergeHistoryRecords[0].MassMergeId);
            Assert.AreEqual(TEST, _mergeHistorySessionVM.MergeHistoryRecords[0].Status);
        }
        /// <summary>
        /// Tests the merge operation type filter.
        /// </summary>
        [TestMethod]
        public void Test_MergeOperationTypeFilter()
        {
            //Arrange
            _mergeHistorySessionVM.MergeOperationTypeFilter = MergeOperationType.All;
            //Assert
            Assert.IsNotNull(_mergeHistorySessionVM.MergeOperationTypeFilter);
            Assert.AreEqual(3, Convert.ToInt32(_mergeHistorySessionVM.MergeOperationTypeFilter));
        }
        /// <summary>
        /// Tests the merge status filter.
        /// </summary>
        [TestMethod]
        public void Test_MergeStatusFilter()
        {
            //Arrange
            _mergeHistorySessionVM.MergeStatusFilter = MergeStatus.Failed;
            //Assert
            Assert.IsNotNull(_mergeHistorySessionVM.MergeStatusFilter);
            Assert.AreEqual(4, Convert.ToInt32(_mergeHistorySessionVM.MergeStatusFilter));
        }
        /// <summary>
        /// Tests the users.
        /// </summary>
        [TestMethod]
        public void Test_Users()
        {
            //Arrange
            _mergeHistorySessionVM.Users = new ObservableCollection<CheckedListVM>();
            //Assert
            Assert.IsNotNull(_mergeHistorySessionVM.Users);
        }
        /// <summary>
        /// Tests the is user panel visible when visible.
        /// </summary>
        [TestMethod]
        public void Test_IsUserPanelVisible_When_Visible()
        {
            //Arrange
            App.CanMergeViewAllOperations = true;
            //Assert
            Assert.IsNotNull(_mergeHistorySessionVM.IsUserPanelVisible);
            Assert.AreEqual(Visibility.Visible, _mergeHistorySessionVM.IsUserPanelVisible);
        }
        /// <summary>
        /// Tests the is user panel visible when collapsed.
        /// </summary>
        [TestMethod]
        public void Test_IsUserPanelVisible_When_Collapsed()
        {
            //Arrange
            App.CanMergeViewAllOperations = false;
            //Assert
            Assert.IsNotNull(_mergeHistorySessionVM.IsUserPanelVisible);
            Assert.AreEqual(Visibility.Collapsed, _mergeHistorySessionVM.IsUserPanelVisible);
        }
        /// <summary>
        /// Tests the user text.
        /// </summary>
        [TestMethod]
        public void Test_UserText()
        {
            //Arrange
            _mergeHistorySessionVM.Users = null;
            //Assert
            Assert.IsNotNull(_mergeHistorySessionVM.UserText);
            Assert.AreEqual(NONE, _mergeHistorySessionVM.UserText);
        }
        /// <summary>
        /// Tests the search command can execute.
        /// </summary>
        [TestMethod]
        public void Test_SearchCommand_CanExecute()
        {
            //Act
            bool result = _mergeHistorySessionVM.SearchCommand.CanExecute(null);
            //Assert
            Assert.IsTrue(result);
            Assert.IsNotNull(result);
        }
        /// <summary>
        /// Tests the row selection command can execute.
        /// </summary>
        [TestMethod]
        public void Test_RowSelectionCommand_CanExecute()
        {
            //Act
            bool result = _mergeHistorySessionVM.RowSelectionCommand.CanExecute(null);
            //Assert
            Assert.IsTrue(result);
            Assert.IsNotNull(result);
        }
        /// <summary>
        /// Tests the export command can execute.
        /// </summary>
        [TestMethod]
        public void Test_ExportCommand_CanExecute()
        {
            //Act
            bool result = _mergeHistorySessionVM.ExportCommand.CanExecute(null);
            //Assert
            Assert.IsTrue(result);
            Assert.IsNotNull(result);
        }
        /// <summary>
        /// Tests the close command can execute.
        /// </summary>
        [TestMethod]
        public void Test_CloseCommand_CanExecute()
        {
            //Act
            bool result = _mergeHistorySessionVM.CloseCommand.CanExecute(null);
            //Assert
            Assert.IsTrue(result);
            Assert.IsNotNull(result);
        }
        /// <summary>
        /// Tests the exceute search when start date has value.
        /// </summary>
        [TestMethod]
        public void Test_Exceute_Search_WhenStartDate_HasValue()
        {
            //Arrange
            _mergeHistorySessionVM.StartDateFilter = DateTime.Now;
            _mergeHistorySessionVM.MergeOperationTypeFilter = MergeOperationType.All;
            _mergeHistorySessionVM.Users = new ObservableCollection<CheckedListVM>();
            CheckedListVM users = new CheckedListVM("oladmin");
            
            _unimergeWebService.Setup(x => x.GetMergeSessionHistory(It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<string>(), It.IsAny<DateTimeOffset?>(), It.IsAny<DateTimeOffset?>(), It.IsAny<DataTable>(), It.IsAny<int>(), out totalRecords, It.IsAny<long>(), It.IsAny<long>())).Returns(new List<MergeEnquiryHistory> { new MergeEnquiryHistory { MassMergeId = 10, Status = TEST } });
            //Act
            _mergeHistorySessionVM.SearchCommand.Execute(null);
            //Assert
            Assert.IsNotNull(_mergeHistorySessionVM.MergeHistoryRecords);
        }

        /// <summary>
        /// Tests the exceute search when start date has no value.
        /// </summary>
        [TestMethod]
        public void Test_Exceute_Search_WhenStartDateNotSent_HasValue()
        {
            //Arrange
            _mergeHistorySessionVM.MergeOperationTypeFilter = MergeOperationType.All;
            _mergeHistorySessionVM.Users = new ObservableCollection<CheckedListVM>();
            CheckedListVM users = new CheckedListVM("oladmin");

            _unimergeWebService.Setup(x => x.GetMergeSessionHistory(It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<string>(), It.IsAny<DateTimeOffset?>(), It.IsAny<DateTimeOffset?>(), It.IsAny<DataTable>(), It.IsAny<int>(), out totalRecords, It.IsAny<long>(), It.IsAny<long>())).Returns(new List<MergeEnquiryHistory> { new MergeEnquiryHistory { MassMergeId = 10, Status = TEST } });
            //Act
            _mergeHistorySessionVM.SearchCommand.Execute(null);
            //Assert
            Assert.IsNotNull(_mergeHistorySessionVM.MergeHistoryRecords);
        }

        /// <summary>
        /// Tests the exceute search when start date and enddate both have value.
        /// </summary>
        [TestMethod]
        public void Test_Exceute_Search_WhenInvalidEndDate_HasValue()
        {
            //Arrange
            _mergeHistorySessionVM.StartDateFilter = DateTime.Now;
            _mergeHistorySessionVM.EndDateFilter = DateTime.Now;
            _mergeHistorySessionVM.MergeOperationTypeFilter = MergeOperationType.All;
            _mergeHistorySessionVM.Users = new ObservableCollection<CheckedListVM>();
            CheckedListVM users = new CheckedListVM("oladmin");
            var mockMergeUtility = new Mock<MergeUtlity>();
            _unimergeWebService.Setup(x => x.GetMergeSessionHistory(It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<string>(), It.IsAny<DateTimeOffset?>(), It.IsAny<DateTimeOffset?>(), It.IsAny<DataTable>(), It.IsAny<int>(), out totalRecords, It.IsAny<long>(), It.IsAny<long>())).Returns(new List<MergeEnquiryHistory> { new MergeEnquiryHistory { MassMergeId = 10, Status = TEST } });
            //Act
            _mergeHistorySessionVM.SearchCommand.Execute(null);
            //Assert
            Assert.IsNotNull(_mergeHistorySessionVM.MergeHistoryRecords);
        }

        /// <summary>
        /// Tests the exceute search when start date and enddate both have value.
        /// </summary>
        [TestMethod]
        public void Test_Exceute_Search_WhenUsersList_HasValue()
        {
            //Arrange
            _mergeHistorySessionVM.StartDateFilter = DateTime.Now;
            _mergeHistorySessionVM.EndDateFilter = DateTime.Now;
            _mergeHistorySessionVM.MergeOperationTypeFilter = MergeOperationType.All;
            _mergeHistorySessionVM.Users = new ObservableCollection<CheckedListVM>();
            CheckedListVM users = new CheckedListVM("oladmin");
            _mergeHistorySessionVM.Users.Add(users);
            var mockMergeUtility = new Mock<MergeUtlity>();
            _unimergeWebService.Setup(x => x.GetMergeSessionHistory(It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<string>(), It.IsAny<DateTimeOffset?>(), It.IsAny<DateTimeOffset?>(), It.IsAny<DataTable>(), It.IsAny<int>(), out totalRecords, It.IsAny<long>(), It.IsAny<long>())).Returns(new List<MergeEnquiryHistory> { new MergeEnquiryHistory { MassMergeId = 10, Status = TEST } });
            //Act
            _mergeHistorySessionVM.SearchCommand.Execute(null);
            //Assert
            Assert.IsNotNull(_mergeHistorySessionVM.MergeHistoryRecords);
        }

        /// <summary>
        /// Tests the exceute search when start date and enddate both have value.
        /// </summary>
        [TestMethod]
        public void Test_Exceute_Search_WhenUsersListIsChecked_HasValue()
        {
            //Arrange
            _mergeHistorySessionVM.StartDateFilter = DateTime.Now;
            _mergeHistorySessionVM.EndDateFilter = DateTime.Now;
            _mergeHistorySessionVM.MergeOperationTypeFilter = MergeOperationType.All;
            _mergeHistorySessionVM.Users = new ObservableCollection<CheckedListVM>();
            CheckedListVM users = new CheckedListVM("oladmin");
            users.IsChecked = true;
            _mergeHistorySessionVM.Users.Add(users);
            var mockMergeUtility = new Mock<MergeUtlity>();
            _unimergeWebService.Setup(x => x.GetMergeSessionHistory(It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<string>(), It.IsAny<DateTimeOffset?>(), It.IsAny<DateTimeOffset?>(), It.IsAny<DataTable>(), It.IsAny<int>(), out totalRecords, It.IsAny<long>(), It.IsAny<long>())).Returns(new List<MergeEnquiryHistory> { new MergeEnquiryHistory { MassMergeId = 10, Status = TEST } });
            //Act
            _mergeHistorySessionVM.SearchCommand.Execute(null);
            //Assert
            Assert.IsNotNull(_mergeHistorySessionVM.MergeHistoryRecords);
        }

        /// <summary>
        /// Tests the exceute search when get merge session history throws error.
        /// </summary>
        [TestMethod]
        public void Test_Exceute_Search_WhenGetMergeSessionHistory_ThrowsError()
        {
            //Arrange
            _mergeHistorySessionVM.StartDateFilter = DateTime.Now;
            _mergeHistorySessionVM.MergeOperationTypeFilter = MergeOperationType.All;
            _unimergeWebService.Setup(x => x.GetMergeSessionHistory(It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<string>(), It.IsAny<DateTimeOffset?>(), It.IsAny<DateTimeOffset?>(), It.IsAny<DataTable>(), It.IsAny<int>(), out totalRecords, It.IsAny<long>(), It.IsAny<long>())).Throws(new Exception { });
            //Act
            _mergeHistorySessionVM.SearchCommand.Execute(null);
            //Assert
            _unimergeWebService.Verify(x => x.ErrorLog(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Once);
            _loggingManagerWrapper.Verify(x => x.WriteError(It.IsAny<object>()), Times.Once);
        }
        /// <summary>
        /// Tests the exceute search when error log throws error.
        /// </summary>
        [TestMethod]
        public void Test_Exceute_Search_WhenErrorLog_ThrowsError()
        {
            //Arrange
            _mergeHistorySessionVM.StartDateFilter = DateTime.Now;
            _mergeHistorySessionVM.MergeOperationTypeFilter = MergeOperationType.All;
            _unimergeWebService.Setup(x => x.GetMergeSessionHistory(It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<string>(), It.IsAny<DateTimeOffset?>(), It.IsAny<DateTimeOffset?>(), It.IsAny<DataTable>(), It.IsAny<int>(), out totalRecords, It.IsAny<long>(), It.IsAny<long>())).Throws(new Exception { });
            _unimergeWebService.Setup(x => x.ErrorLog(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Throws(new Exception { });

            try
            {
                //Act
                _mergeHistorySessionVM.SearchCommand.Execute(null);
            }

            catch (Exception ex)
            {
                //Assert
                _unimergeWebService.Verify(x => x.ErrorLog(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Once);
                _loggingManagerWrapper.Verify(x => x.WriteError(It.IsAny<object>()), Times.Once);
                Assert.IsNotNull(ex);
                Assert.AreEqual(MOQ, ex.Source);
            }
        }
        /// <summary>
        /// Tests the exceute search when write error throws error.
        /// </summary>
        [TestMethod]
        public void Test_Exceute_Search_WhenWriteError_ThrowsError()
        {
            //Arrange
            _mergeHistorySessionVM.StartDateFilter = DateTime.Now;
            _mergeHistorySessionVM.MergeOperationTypeFilter = MergeOperationType.All;
            _unimergeWebService.Setup(x => x.GetMergeSessionHistory(It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<string>(), It.IsAny<DateTimeOffset?>(), It.IsAny<DateTimeOffset?>(), It.IsAny<DataTable>(), It.IsAny<int>(), out totalRecords, It.IsAny<long>(), It.IsAny<long>())).Throws(new Exception { });
            _loggingManagerWrapper.Setup(x => x.WriteError(It.IsAny<object>())).Throws(new Exception { });

            try
            {
                //Act
                _mergeHistorySessionVM.SearchCommand.Execute(null);
            }

            catch (Exception ex)
            {
                //Assert
                _unimergeWebService.Verify(x => x.ErrorLog(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
                _loggingManagerWrapper.Verify(x => x.WriteError(It.IsAny<object>()), Times.Once);
                Assert.IsNotNull(ex);
                Assert.AreEqual(MOQ, ex.Source);
            }
        }

        /// <summary>
        /// Executes the close.
        /// </summary>
        [TestMethod]
        public void Execute_Close()
        {
            //Arrange
            _mergeUtilityWrapper.Setup(x => x.Redirect(It.IsAny<string>()));
            //Act
            _mergeHistorySessionVM.CloseCommand.Execute(null);
            //Assert
            _mergeUtilityWrapper.Verify(x => x.Redirect(It.IsAny<string>()), Times.Once);
        }

        /// <summary>
        /// Executes the when close throws error.
        /// </summary>
        [TestMethod]
        public void Execute_When_Close_Throws_Error()
        {
            //Arrange
            _mergeUtilityWrapper.Setup(x => x.Redirect(It.IsAny<string>())).Throws(new Exception { });
            //Act
            _mergeHistorySessionVM.CloseCommand.Execute(null);
            //Assert
            _loggingManagerWrapper.Verify(x => x.WriteError(It.IsAny<object>()), Times.Once);
            _unimergeWebService.Verify(x => x.ErrorLog(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Once);
        }

        /// <summary>
        /// Executes the row selection command.
        /// </summary>
        [TestMethod]
        public void Execute_RowSelection_Command()
        {
            //Arrange
            MergeEnquiryHistory param = new MergeEnquiryHistory();
            param.MergeEnquirySessionId = 10;
            _mergeUtilityWrapper.Setup(x => x.ShowPopUpControl(It.IsAny<string>()));
            //Act
            _mergeHistorySessionVM.RowSelectionCommand.Execute(param);
            //Assert
            _mergeUtilityWrapper.Verify(x => x.ShowPopUpControl(It.IsAny<string>()), Times.Once);
        }

        /// <summary>
        /// Executes the row selection command throws error.
        /// </summary>
        [TestMethod]
        public void Execute_RowSelection_Command_ThrowsError()
        {
            //Arrange
            MergeEnquiryHistory param = new MergeEnquiryHistory();
            param.MergeEnquirySessionId = 10;
            _mergeUtilityWrapper.Setup(x => x.ShowPopUpControl(It.IsAny<string>())).Throws(new Exception { });
            //Act
            _mergeHistorySessionVM.RowSelectionCommand.Execute(param);
            //Assert
            _loggingManagerWrapper.Verify(x => x.WriteError(It.IsAny<object>()), Times.Once);
            _unimergeWebService.Verify(x => x.ErrorLog(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Once);
        }
        #endregion

        #region TestCleanup
        /// <summary>
        /// Tests the cleanup.
        /// </summary>
        [TestCleanup]
        public void TestCleanup()
        {
            _csvWrapper = null;
            _loggingManagerWrapper = null;
            _unimergeWebService = null;
            _mergeUtilityWrapper = null;
        }
        #endregion
    }
}

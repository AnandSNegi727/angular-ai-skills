using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using ATI.Loyalty.UniMergeService.Shared.Entities;
using ATI.Loyalty.UniMergeService.Shared.Interfaces;
using UniMerge.Common;
using UniMerge.Entities;
using UniMerge.Logging;
using UniMerge.ViewModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Windows;
using System.ComponentModel;

namespace UniMerge.UnitTest.View_Models
{
    [TestClass]
    public class UnMergeDetailVMTest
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
        /// The merge utility wrapper
        /// </summary>
        Mock<IMergeUtlityWrapper> _mergeUtilityWrapper;
        /// <summary>
        /// The unmerge detail vm
        /// </summary>
        UnMergeDetailVM _unmergeDetailVM;
        private long totalRecords;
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
            _mergeUtilityWrapper = new Mock<IMergeUtlityWrapper>();
            _unmergeDetailVM = new UnMergeDetailVM(_unimergeWebService.Object, _loggingManagerWrapper.Object, _mergeUtilityWrapper.Object);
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
            _unmergeDetailVM.EndDateFilter = DateTime.MaxValue;
            //Assert
            Assert.AreEqual(DateTime.MaxValue, _unmergeDetailVM.EndDateFilter);
        }

        /// <summary>
        /// Tests the nullable end date filter.
        /// </summary>
        [TestMethod]
        public void Test_Nullable_EndDateFilter()
        {
            //Arrange
            _unmergeDetailVM.EndDateFilter = null;
            //Assert
            Assert.IsNull(_unmergeDetailVM.EndDateFilter);
        }

        /// <summary>
        /// Tests the start date filter.
        /// </summary>
        [TestMethod]
        public void Test_StartDateFilter()
        {
            //Arrange
            _unmergeDetailVM.StartDateFilter = DateTime.MaxValue;
            //Assert
            Assert.AreEqual(DateTime.MaxValue, _unmergeDetailVM.StartDateFilter);
        }

        /// <summary>
        /// Tests the nullable start date filter.
        /// </summary>
        [TestMethod]
        public void Test_Nullable_StartDateFilter()
        {
            //Arrange
            _unmergeDetailVM.StartDateFilter = null;
            //Assert
            Assert.IsNull(_unmergeDetailVM.StartDateFilter);
        }

        /// <summary>
        /// Tests the merge history records.
        /// </summary>
        [TestMethod]
        public void Test_MergeHistoryRecords()
        {
            //Arrange
            _unmergeDetailVM.MergeHistoryRecords = new ObservableCollection<MergeEnquiryHistory>(new List<MergeEnquiryHistory> { new MergeEnquiryHistory { MassMergeId = 10, Status = TEST } });
            //Assert
            Assert.IsNotNull(_unmergeDetailVM.MergeHistoryRecords);
            Assert.AreEqual(10, _unmergeDetailVM.MergeHistoryRecords[0].MassMergeId);
            Assert.AreEqual(TEST, _unmergeDetailVM.MergeHistoryRecords[0].Status);
        }

        /// <summary>
        /// Tests the merge status filter.
        /// </summary>
        [TestMethod]
        public void Test_MergeStatusFilter()
        {
            //Arrange
            _unmergeDetailVM.MergeStatusFilter = MergeStatus.Failed;
            //Assert
            Assert.IsNotNull(_unmergeDetailVM.MergeStatusFilter);
            Assert.AreEqual(4, Convert.ToInt32(_unmergeDetailVM.MergeStatusFilter));
        }

        /// <summary>
        /// Tests the users.
        /// </summary>
        [TestMethod]
        public void Test_Users()
        {
            //Arrange
            _unmergeDetailVM.Users = new ObservableCollection<CheckedListVM>();
            //Assert
            Assert.IsNotNull(_unmergeDetailVM.Users);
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
            Assert.IsNotNull(_unmergeDetailVM.IsUserPanelVisible);
            Assert.AreEqual(Visibility.Visible, _unmergeDetailVM.IsUserPanelVisible);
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
            Assert.IsNotNull(_unmergeDetailVM.IsUserPanelVisible);
            Assert.AreEqual(Visibility.Collapsed, _unmergeDetailVM.IsUserPanelVisible);
        }

        /// <summary>
        /// Tests the user text.
        /// </summary>
        [TestMethod]
        public void Test_UserText()
        {
            //Arrange
            _unmergeDetailVM.Users = null;
            //Assert
            Assert.IsNotNull(_unmergeDetailVM.UserText);
            Assert.AreEqual(NONE, _unmergeDetailVM.UserText);
        }

        /// <summary>
        /// Tests the search command can execute.
        /// </summary>
        [TestMethod]
        public void Test_SearchCommand_CanExecute()
        {
            //Act
            bool result = _unmergeDetailVM.SearchCommand.CanExecute(null);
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
            bool result = _unmergeDetailVM.RowSelectionCommand.CanExecute(null);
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
            bool result = _unmergeDetailVM.ExportCommand.CanExecute(null);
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
            bool result = _unmergeDetailVM.CloseCommand.CanExecute(null);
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
            _unmergeDetailVM.StartDateFilter = DateTime.Now;
            _unimergeWebService.Setup(x => x.GetMergeSessionHistory(It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<string>(), It.IsAny<DateTimeOffset?>(), It.IsAny<DateTimeOffset?>(), It.IsAny<DataTable>(), It.IsAny<int>(), out totalRecords, It.IsAny<long>(), It.IsAny<long>())).Returns(new List<MergeEnquiryHistory> { new MergeEnquiryHistory { MassMergeId = 10, Status = TEST, UserName ="oladmin" } });
            _unmergeDetailVM.Users = new ObservableCollection<CheckedListVM>();
            CheckedListVM users = new CheckedListVM("oladmin");
            _unmergeDetailVM.Users.Add(users);
            App.CurrentUserId = "oladmin";
            //Act
            _unmergeDetailVM.SearchCommand.Execute(null);
            //Assert
            Assert.IsNotNull(_unmergeDetailVM.MergeHistoryRecords);
        }

        /// <summary>
        /// Tests the exceute search when start date has value.
        /// </summary>
        [TestMethod]
        public void Test_Exceute_Search__HasValue()
        {
            //Arrange
            _unmergeDetailVM.StartDateFilter = DateTime.Now.AddHours(-1);
            _unmergeDetailVM.EndDateFilter = DateTime.Now.AddDays(1);
            _unmergeDetailVM.SelectedEndDate = DateTime.Now.ToString();
            _unmergeDetailVM.SelectedEndDate = DateTimeOffset.Now.ToString();
            _unimergeWebService.Setup(x => x.GetMergeSessionHistory(It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<string>(), It.IsAny<DateTimeOffset?>(), It.IsAny<DateTimeOffset?>(), It.IsAny<DataTable>(), It.IsAny<int>(), out totalRecords, It.IsAny<long>(), It.IsAny<long>())).Returns(new List<MergeEnquiryHistory> { new MergeEnquiryHistory { MassMergeId = 10, Status = TEST, UserName = "oladmin" } });
            _unmergeDetailVM.Users = new ObservableCollection<CheckedListVM>();
            CheckedListVM users = new CheckedListVM("oladmin");
            users.IsChecked = true;
            _unmergeDetailVM.Users.Add(users);
            App.CurrentUserId = "oladmin";
            //Act
            _unmergeDetailVM.SearchCommand.Execute(null);
            //Assert
            Assert.IsNotNull(_unmergeDetailVM.MergeHistoryRecords);
        }

        /// <summary>
        /// Tests the exceute search when get merge session history throws error.
        /// </summary>
        [TestMethod]
        public void Test_Exceute_Search_WhenGetMergeSessionHistory_ThrowsError()
        {
            //Arrange
            _unmergeDetailVM.StartDateFilter = DateTime.Now;
            _unimergeWebService.Setup(x => x.GetMergeSessionHistory(It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<string>(), It.IsAny<DateTimeOffset?>(), It.IsAny<DateTimeOffset?>(), It.IsAny<DataTable>(), It.IsAny<int>(), out totalRecords, It.IsAny<long>(), It.IsAny<long>())).Throws(new Exception { });
            //Act
            _unmergeDetailVM.SearchCommand.Execute(null);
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
            _unmergeDetailVM.StartDateFilter = DateTime.Now;
            _unimergeWebService.Setup(x => x.GetMergeSessionHistory(It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<string>(), It.IsAny<DateTimeOffset?>(), It.IsAny<DateTimeOffset?>(), It.IsAny<DataTable>(), It.IsAny<int>(), out totalRecords, It.IsAny<long>(), It.IsAny<long>())).Throws(new Exception { });
            _unimergeWebService.Setup(x => x.ErrorLog(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Throws(new Exception { });

            try
            {
                //Act
                _unmergeDetailVM.SearchCommand.Execute(null);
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
            _unmergeDetailVM.StartDateFilter = DateTime.Now;
            _unimergeWebService.Setup(x => x.GetMergeSessionHistory(It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<long?>(), It.IsAny<string>(), It.IsAny<DateTimeOffset?>(), It.IsAny<DateTimeOffset?>(), It.IsAny<DataTable>(), It.IsAny<int>(), out totalRecords, It.IsAny<long>(), It.IsAny<long>())).Throws(new Exception { });
            _loggingManagerWrapper.Setup(x => x.WriteError(It.IsAny<object>())).Throws(new Exception { });

            try
            {
                //Act
                _unmergeDetailVM.SearchCommand.Execute(null);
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
            _unmergeDetailVM.CloseCommand.Execute(null);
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
            _unmergeDetailVM.CloseCommand.Execute(null);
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
            _unmergeDetailVM.RowSelectionCommand.Execute(param);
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
            _unmergeDetailVM.RowSelectionCommand.Execute(param);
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
            _loggingManagerWrapper = null;
            _unimergeWebService = null;
            _mergeUtilityWrapper = null;
        }
        #endregion
    }
}

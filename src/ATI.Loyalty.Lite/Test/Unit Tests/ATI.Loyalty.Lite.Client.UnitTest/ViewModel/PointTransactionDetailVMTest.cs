using System;
using System.Windows.Input;
using ATI.Loyalty.Lite.Client.Interfaces;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.ViewModel;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Prism.Commands;

namespace SideCar.Client.UnitTest.ViewModel
{
    /// <summary>
    /// Unit Test Class for PointTransactionDetailVM
    /// </summary>
    [TestClass]
    public class PointTransactionDetailVMTest
    {
        private static Mock<IPointTransactionDetailView> _viewDetail;
        private static Mock<ICommand> _unloadCommand;
        private static Mock<ICommand> _closeViewCommand;
        private static Mock<Action<LogLevel, string, string, string, int>> _logAction;
        private static PointTransactionDetailVM _targetToTest;


        /// <summary>
        /// Points the transaction detail vm test class initializer.
        /// </summary>
        /// <param name="ctx">The CTX.</param>
        [ClassInitialize]
        public static void PointTransactionDetailVMTestClassInitializer(TestContext ctx)
        {
            _viewDetail = new Mock<IPointTransactionDetailView>();
            _unloadCommand = new Mock<ICommand>();
            _closeViewCommand = new Mock<ICommand>();
            _logAction = new Mock<Action<LogLevel, string, string, string, int>>();
        }

        /// <summary>
        /// Tests the view model initialization initialized correctly.
        /// </summary>
        [TestMethod]
        public void Test_ViewModelInitialization_InitializedCorrectly()
        {
            // Act
            _targetToTest = new PointTransactionDetailVM(_viewDetail.Object, _unloadCommand.Object, _closeViewCommand.Object, _logAction.Object);

            // Assert
            Assert.IsNotNull(_targetToTest);
            Assert.AreEqual(_viewDetail.Object, _targetToTest.MyView);
            _viewDetail.VerifySet(x => x.DataContext = _targetToTest, Times.Once);
        }

        /// <summary>
        /// Tests the unload command when argument is null and no error executed correctly.
        /// </summary>
        [TestMethod]
        public void Test_UnloadCommand_WhenArgIsNullAndNoError_ExecutedCorrectly()
        {
            // Arrange
            _targetToTest = new PointTransactionDetailVM(_viewDetail.Object, null, _closeViewCommand.Object, _logAction.Object);

            // Act
            _targetToTest.UnloadViewCommand.Execute();

            // Assert
            _logAction.Verify(x => x(LogLevel.INFO, "uctlPointTransactionDetail.xaml unloaded.", It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>()), Times.Once);
        }

        /// <summary>
        /// Tests the unload command when argument is null and with error executed correctly.
        /// </summary>
        [TestMethod]
        public void Test_UnloadCommand_WhenArgIsNullAndWithError_ExecutedCorrectly()
        {
            // Arrange
            Mock<Action<LogLevel, string, string, string, int>> customelogAction = new Mock<Action<LogLevel, string, string, string, int>>();
            Exception myException = new Exception();
            customelogAction.Setup(x => x(LogLevel.INFO, "uctlPointTransactionDetail.xaml unloaded.", It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>())).Throws(myException);
            _targetToTest = new PointTransactionDetailVM(_viewDetail.Object, null, _closeViewCommand.Object, customelogAction.Object);

            // Act
            _targetToTest.UnloadViewCommand.Execute();

            // Assert
            customelogAction.Verify(x => x(LogLevel.ERROR, It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>()), Times.Once);
        }

        /// <summary>
        /// Tests the unload command when argument is n ot null executed correctly.
        /// </summary>
        [TestMethod]
        public void Test_UnloadCommand_WhenArgIsNOtNull_ExecutedCorrectly()
        {
            // Arrange
            bool commandInvoked = false;
            Action myAction = delegate () { commandInvoked = true; };
            ICommand unloadCommand = new DelegateCommand(myAction);
            _targetToTest = new PointTransactionDetailVM(_viewDetail.Object, unloadCommand, _closeViewCommand.Object, _logAction.Object);

            // Act
            _targetToTest.UnloadViewCommand.Execute();

            // Assert
            Assert.IsTrue(commandInvoked);
        }

        /// <summary>
        /// Tests the close view command when argument is null executed correctly.
        /// </summary>
        [TestMethod]
        public void Test_CloseViewCommand_WhenArgIsNull_ExecutedCorrectly()
        {
            // Arrange
            _targetToTest = new PointTransactionDetailVM(_viewDetail.Object, _unloadCommand.Object, null, _logAction.Object);

            // Act
            _targetToTest.CloseViewCommand.Execute();

            // Assert
            Assert.IsFalse(_targetToTest.ViewVisible);
        }

        /// <summary>
        /// Tests the close view command when argument is n ot null executed correctly.
        /// </summary>
        [TestMethod]
        public void Test_CloseViewCommand_WhenArgIsNOtNull_ExecutedCorrectly()
        {
            // Arrange
            bool commandInvoked = false;
            Action myAction = delegate () { commandInvoked = true; };
            ICommand closeViewCommand = new DelegateCommand(myAction);
            _targetToTest = new PointTransactionDetailVM(_viewDetail.Object, _unloadCommand.Object, closeViewCommand, _logAction.Object);

            // Act
            _targetToTest.CloseViewCommand.Execute();

            // Assert
            Assert.IsTrue(commandInvoked);
        }
    }
}

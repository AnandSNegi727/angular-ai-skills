using System.Data;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using BUSINESS.Interfaces;
using ATI.Loyalty.WebApp.Business;

namespace WebApp.UnitTest.Manager
{
    /// <summary>
    /// Unit tests for PrintCardManager - GET methods only
    /// </summary>
    [TestClass]
    public class PrintCardManagerTest
    {
        #region Private Variables

        private Mock<IPrintCardDAL> _printCardDAL;
        private PrintCardManager _printCardManager;

        #endregion

        #region Test Initialize

        [TestInitialize]
        public void Initialize()
        {
            _printCardDAL = new Mock<IPrintCardDAL>();
            _printCardManager = new PrintCardManager(_printCardDAL.Object);
        }

        #endregion

        #region Test CleanUp

        [TestCleanup]
        public void Cleanup()
        {
            _printCardDAL = null;
            _printCardManager = null;
        }

        #endregion

        #region GET Methods Tests

        [TestMethod]
        public void GetPrintcardDetails_WhenCalled_ReturnsDataSetFromDAL()
        {
            //Arrange
            long playerId = 12345;
            var expected = new DataSet();
            expected.Tables.Add(new DataTable("PrintDetails"));
            _printCardDAL.Setup(x => x.GetPrintcardDetails(playerId)).Returns(expected);

            //Act
            var result = _printCardManager.GetPrintcardDetails(playerId);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Tables.Count);
            _printCardDAL.Verify(x => x.GetPrintcardDetails(playerId), Times.Once);
        }

        [TestMethod]
        public void GetPrintTemplateFormate_WhenCalled_ReturnsDataSetFromDAL()
        {
            //Arrange
            long formId = 100;
            var expected = new DataSet();
            expected.Tables.Add(new DataTable("Template"));
            _printCardDAL.Setup(x => x.GetPrintTemplateFormate(formId)).Returns(expected);

            //Act
            var result = _printCardManager.GetPrintTemplateFormate(formId);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Tables.Count);
            _printCardDAL.Verify(x => x.GetPrintTemplateFormate(formId), Times.Once);
        }

        [TestMethod]
        public void GetCardSuffix_WhenCalled_ReturnsDataSetFromDAL()
        {
            //Arrange
            long playerId = 12345;
            var expected = new DataSet();
            expected.Tables.Add(new DataTable("CardSuffix"));
            _printCardDAL.Setup(x => x.GetCardSuffix(playerId)).Returns(expected);

            //Act
            var result = _printCardManager.GetCardSuffix(playerId);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Tables.Count);
            _printCardDAL.Verify(x => x.GetCardSuffix(playerId), Times.Once);
        }

        [TestMethod]
        public void CheckPlayerDailyPrintLimit_WhenCalled_ReturnsIntFromDAL()
        {
            //Arrange
            long playerId = 12345;
            long propertyId = 1;
            bool isReIssue = false;
            int expected = 5;
            _printCardDAL.Setup(x => x.CheckPlayerDailyPrintLimit(playerId, propertyId, isReIssue)).Returns(expected);

            //Act
            var result = _printCardManager.CheckPlayerDailyPrintLimit(playerId, propertyId, isReIssue);

            //Assert
            Assert.AreEqual(expected, result);
            _printCardDAL.Verify(x => x.CheckPlayerDailyPrintLimit(playerId, propertyId, isReIssue), Times.Once);
        }

        [TestMethod]
        public void GetSystemMessages_WhenCalled_ReturnsStringFromDAL()
        {
            //Arrange
            long messageConfigId = 10;
            string expected = "Test System Message";
            _printCardDAL.Setup(x => x.GetSystemMessages(messageConfigId)).Returns(expected);

            //Act
            var result = _printCardManager.GetSystemMessages(messageConfigId);

            //Assert
            Assert.AreEqual(expected, result);
            _printCardDAL.Verify(x => x.GetSystemMessages(messageConfigId), Times.Once);
        }

        [TestMethod]
        public void PrintCardCount_WhenCalled_ReturnsIntFromDAL()
        {
            //Arrange
            long playerId = 12345;
            int expected = 3;
            _printCardDAL.Setup(x => x.PrintCardCount(playerId)).Returns(expected);

            //Act
            var result = _printCardManager.PrintCardCount(playerId);

            //Assert
            Assert.AreEqual(expected, result);
            _printCardDAL.Verify(x => x.PrintCardCount(playerId), Times.Once);
        }

        [TestMethod]
        public void GetCardTrackData_WhenCalled_ReturnsDataSetFromDAL()
        {
            //Arrange
            long propertyId = 1;
            long playerId = 12345;
            bool isReissue = true;
            var expected = new DataSet();
            expected.Tables.Add(new DataTable("TrackData"));
            _printCardDAL.Setup(x => x.GetCardTrackData(propertyId, playerId, isReissue)).Returns(expected);

            //Act
            var result = _printCardManager.GetCardTrackData(propertyId, playerId, isReissue);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Tables.Count);
            _printCardDAL.Verify(x => x.GetCardTrackData(propertyId, playerId, isReissue), Times.Once);
        }

        #endregion
    }
}


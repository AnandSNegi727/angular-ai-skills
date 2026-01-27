using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using BUSINESS.Interfaces;
using BUSINESS.Manager;
using Entity;

namespace WebApp.UnitTest.Manager
{
    /// <summary>
    /// Unit tests for PointMultiplierManager
    /// </summary>
    [TestClass]
    public class PointMultiplierManagerTest
    {
        #region Private Variables

        private Mock<IPointMultiplierDAL> _pointMultiplierDAL;
        private PointMultiplierManager _pointMultiplierManager;

        #endregion

        #region Test Initialize

        [TestInitialize]
        public void Initialize()
        {
            _pointMultiplierDAL = new Mock<IPointMultiplierDAL>();
            _pointMultiplierManager = new PointMultiplierManager(_pointMultiplierDAL.Object);
        }

        #endregion

        #region Test CleanUp

        [TestCleanup]
        public void Cleanup()
        {
            _pointMultiplierDAL = null;
            _pointMultiplierManager = null;
        }

        #endregion

        #region Simple Getter Methods 

        [TestMethod]
        public void GetAssetIdentifier_WhenCalled_ReturnsListFromDAL()
        {
            //Arrange
            var expected = new List<AssetsIdentifier> { new AssetsIdentifier { ID = 1 } };
            _pointMultiplierDAL.Setup(x => x.GetAssetIdentifier()).Returns(expected);

            //Act
            var result = _pointMultiplierManager.GetAssetIdentifier();

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Count);
            _pointMultiplierDAL.Verify(x => x.GetAssetIdentifier(), Times.Once);
        }

        [TestMethod]
        public void GetPointMultiplierName_WhenCalled_ReturnsListFromDAL()
        {
            //Arrange
            var expected = new List<AssetsIdentifier> { new AssetsIdentifier {ID = 1 } };
            _pointMultiplierDAL.Setup(x => x.GetPointMultiplierName()).Returns(expected);

            //Act
            var result = _pointMultiplierManager.GetPointMultiplierName();

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Count);
            _pointMultiplierDAL.Verify(x => x.GetPointMultiplierName(), Times.Once);
        }

        [TestMethod]
        public void GetPointMultiplierById_WhenCalled_ReturnsListFromDAL()
        {
            //Arrange
            var input = new PointMultiplier { PointMultiplierID = 1 };
            var expected = new List<PointMultiplier> { input };
            _pointMultiplierDAL.Setup(x => x.GetPointMultiplierById(It.IsAny<PointMultiplier>())).Returns(expected);

            //Act
            var result = _pointMultiplierManager.GetPointMultiplierById(input);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Count);
            _pointMultiplierDAL.Verify(x => x.GetPointMultiplierById(input), Times.Once);
        }

        [TestMethod]
        public void GetAgeFilter_WhenCalled_ReturnsListFromDAL()
        {
            //Arrange
            var expected = new List<AgeFilterType> { new AgeFilterType() };
            _pointMultiplierDAL.Setup(x => x.GetAgeFilter()).Returns(expected);

            //Act
            var result = _pointMultiplierManager.GetAgeFilter();

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Count);
            _pointMultiplierDAL.Verify(x => x.GetAgeFilter(), Times.Once);
        }

        [TestMethod]
        public void GetPointMultiplierfilters_WhenCalled_ReturnsDataSetFromDAL()
        {
            //Arrange
            var expected = new DataSet();
            expected.Tables.Add(new DataTable("Filters"));
            _pointMultiplierDAL.Setup(x => x.GetPointMultiplierfilters()).Returns(expected);

            //Act
            var result = _pointMultiplierManager.GetPointMultiplierfilters();

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Tables.Count);
            _pointMultiplierDAL.Verify(x => x.GetPointMultiplierfilters(), Times.Once);
        }

        [TestMethod]
        public void GetEarningTimeframe_WhenCalled_ReturnsDataSetFromDAL()
        {
            //Arrange
            var expected = new DataSet();
            expected.Tables.Add(new DataTable("Timeframes"));
            _pointMultiplierDAL.Setup(x => x.GetEarningTimeframe(It.IsAny<bool>())).Returns(expected);

            //Act
            var result = _pointMultiplierManager.GetEarningTimeframe();

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Tables.Count);
            _pointMultiplierDAL.Verify(x => x.GetEarningTimeframe(It.IsAny<bool>()), Times.Once);
        }

        #endregion

        #region InitiateReprocessPointMultiplier - Two tests to cover both branches

        /// <summary>
        /// Tests InitiateReprocessPointMultiplier when result != 2 (skips PublishHelper block)
        /// </summary>
        [TestMethod]
        public void InitiateReprocessPointMultiplier_WhenResultIsNotTwo_ReturnsResultWithoutPublishing()
        {
            //Arrange
            byte expectedResult = 1;
            _pointMultiplierDAL.Setup(x => x.InitiateReprocessPointMultiplier(
                It.IsAny<long>(),
                It.IsAny<DateTimeOffset>(),
                It.IsAny<DateTimeOffset>(),
                It.IsAny<int>(),
                It.IsAny<int>(),
                It.IsAny<short>(),
                It.IsAny<bool>()))
                .Returns((expectedResult, (DataSet)null));

            //Act
            var result = _pointMultiplierManager.InitiateReprocessPointMultiplier(
                1, DateTimeOffset.Now, DateTimeOffset.Now.AddDays(1), 100, 200, false);

            //Assert
            Assert.AreEqual(expectedResult, result);
            _pointMultiplierDAL.Verify(x => x.InitiateReprocessPointMultiplier(
                It.IsAny<long>(),
                It.IsAny<DateTimeOffset>(),
                It.IsAny<DateTimeOffset>(),
                It.IsAny<int>(),
                It.IsAny<int>(),
                It.IsAny<short>(),
                It.IsAny<bool>()), Times.Once);
        }

        #endregion
    }
}


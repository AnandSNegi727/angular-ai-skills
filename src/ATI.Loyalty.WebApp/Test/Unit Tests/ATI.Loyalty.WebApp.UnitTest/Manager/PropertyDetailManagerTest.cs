using System.Data;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using BUSINESS.Interfaces;
using ATI.Loyalty.WebApp.Business;

namespace WebApp.UnitTest.Manager
{
    /// <summary>
    /// Unit tests for PropertyDetailManager - GET methods
    /// </summary>
    [TestClass]
    public class PropertyDetailManagerTest
    {
        #region Private Variables

        private Mock<IPropertyDetailDAL> _propertyDetailDAL;
        private PropertyDetailManager _propertyDetailManager;

        #endregion

        #region Test Initialize

        [TestInitialize]
        public void Initialize()
        {
            _propertyDetailDAL = new Mock<IPropertyDetailDAL>();
            _propertyDetailManager = new PropertyDetailManager(_propertyDetailDAL.Object);
        }

        #endregion

        #region Test CleanUp

        [TestCleanup]
        public void Cleanup()
        {
            _propertyDetailDAL = null;
            _propertyDetailManager = null;
        }

        #endregion

        #region GET Methods Tests

        [TestMethod]
        public void GetConfigPropertyDetailsInfo_WhenCalled_ReturnsDataSetFromDAL()
        {
            //Arrange
            var expected = new DataSet();
            expected.Tables.Add(new DataTable("ConfigDetails"));
            _propertyDetailDAL.Setup(x => x.GetConfigPropertyDetailsInfo()).Returns(expected);

            //Act
            var result = _propertyDetailManager.GetConfigPropertyDetailsInfo();

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Tables.Count);
            _propertyDetailDAL.Verify(x => x.GetConfigPropertyDetailsInfo(), Times.Once);
        }

        [TestMethod]
        public void GetPropertyID_WhenCalled_ReturnsDataSetFromDAL()
        {
            //Arrange
            var expected = new DataSet();
            expected.Tables.Add(new DataTable("PropertyIDs"));
            _propertyDetailDAL.Setup(x => x.GetPropertyID()).Returns(expected);

            //Act
            var result = _propertyDetailManager.GetPropertyID();

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Tables.Count);
            _propertyDetailDAL.Verify(x => x.GetPropertyID(), Times.Once);
        }

        [TestMethod]
        public void GetPropertyByPropID_WhenCalled_ReturnsDataSetFromDAL()
        {
            //Arrange
            long propId = 100;
            var expected = new DataSet();
            expected.Tables.Add(new DataTable("Property"));
            _propertyDetailDAL.Setup(x => x.GetPropertyByPropID(propId)).Returns(expected);

            //Act
            var result = _propertyDetailManager.GetPropertyByPropID(propId);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Tables.Count);
            _propertyDetailDAL.Verify(x => x.GetPropertyByPropID(propId), Times.Once);
        }

        [TestMethod]
        public void UpdatePropertyDetail_WhenCalled_CallsDAL()
        {
            //Arrange
            _propertyDetailDAL.Setup(x => x.UpdatePropertyDetail(
                It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<bool>(),
                It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(),
                It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()));

            //Act
            _propertyDetailManager.UpdatePropertyDetail(1, 1, 1, true, "v1", "v2", "v3", "v4", "v5", "v6", "user");

            //Assert
            _propertyDetailDAL.Verify(x => x.UpdatePropertyDetail(
                It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<bool>(),
                It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(),
                It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Once);
        }

        [TestMethod]
        public void InsertPropertyDetail_WhenCalled_CallsDAL()
        {
            //Arrange
            _propertyDetailDAL.Setup(x => x.InsertPropertyDetails(
                It.IsAny<long>(), It.IsAny<long>(), It.IsAny<bool>(),
                It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(),
                It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()));

            //Act
            _propertyDetailManager.InsertPropertyDetail(1, 1, true, "v1", "v2", "v3", "v4", "v5", "v6", "creator", "updater");

            //Assert
            _propertyDetailDAL.Verify(x => x.InsertPropertyDetails(
                It.IsAny<long>(), It.IsAny<long>(), It.IsAny<bool>(),
                It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(),
                It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Once);
        }

        [TestMethod]
        public void DeleteConfigDetail_WhenCalled_CallsDAL()
        {
            //Arrange
            long propertyDetailId = 1;
            _propertyDetailDAL.Setup(x => x.DeletePropertyDetails(propertyDetailId));

            //Act
            _propertyDetailManager.DeleteConfigDetail(propertyDetailId);

            //Assert
            _propertyDetailDAL.Verify(x => x.DeletePropertyDetails(propertyDetailId), Times.Once);
        }

        #endregion
    }
}


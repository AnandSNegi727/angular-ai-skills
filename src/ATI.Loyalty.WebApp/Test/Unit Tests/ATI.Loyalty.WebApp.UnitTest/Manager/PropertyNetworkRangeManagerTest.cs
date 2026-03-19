using System.Collections.Generic;
using System.Data;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using BUSINESS.Interfaces;
using BUSINESS.Manager;
using ATI.Loyalty.Common.Shared.BusinessObjects.NetworkSubnet;

namespace WebApp.UnitTest.Manager
{
    /// <summary>
    /// Unit tests for PropertyNetworkRangeManager - GET methods
    /// </summary>
    [TestClass]
    public class PropertyNetworkRangeManagerTest
    {
        #region Private Variables

        private Mock<IPropertyNetworkRangeDAL> _propertyNetworkRangeDAL;
        private PropertyNetworkRangeManager _propertyNetworkRangeManager;

        #endregion

        #region Test Initialize

        [TestInitialize]
        public void Initialize()
        {
            _propertyNetworkRangeDAL = new Mock<IPropertyNetworkRangeDAL>();
            _propertyNetworkRangeManager = new PropertyNetworkRangeManager(_propertyNetworkRangeDAL.Object);
        }

        #endregion

        #region Test CleanUp

        [TestCleanup]
        public void Cleanup()
        {
            _propertyNetworkRangeDAL = null;
            _propertyNetworkRangeManager = null;
        }

        #endregion

        #region GET Methods Tests

        [TestMethod]
        public void PropertyNetworkSubnetConfig_GET_WhenCalled_ReturnsListFromDAL()
        {
            //Arrange
            long propertyId = 1;
            bool visibility = true;
            var expected = new List<PropertyNetworkSubnetConfig> 
            { 
                new PropertyNetworkSubnetConfig { PropertyID = propertyId } 
            };
            _propertyNetworkRangeDAL.Setup(x => x.PropertyNetworkSubnetConfig_GET(propertyId, visibility)).Returns(expected);

            //Act
            var result = _propertyNetworkRangeManager.PropertyNetworkSubnetConfig_GET(propertyId, visibility);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Count);
            _propertyNetworkRangeDAL.Verify(x => x.PropertyNetworkSubnetConfig_GET(propertyId, visibility), Times.Once);
        }

        [TestMethod]
        public void GetAllProperty_WhenCalled_ReturnsDataSetFromDAL()
        {
            //Arrange
            string name = "TestProperty";
            string propList = "1,2,3";
            var expected = new DataSet();
            expected.Tables.Add(new DataTable("Properties"));
            _propertyNetworkRangeDAL.Setup(x => x.GetAllPropertyByName(name, propList)).Returns(expected);

            //Act
            var result = _propertyNetworkRangeManager.GetAllProperty(name, propList);

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Tables.Count);
            _propertyNetworkRangeDAL.Verify(x => x.GetAllPropertyByName(name, propList), Times.Once);
        }

        #endregion
    }
}


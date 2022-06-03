using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.Serialization;
using BUSINESS.Interfaces;
using BUSINESS.Manager;
using Entity;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.BUSINESS;
using ATI.Loyalty.WebApp.Entity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace WebApp.UnitTest.Manager
{
    [TestClass]
    public class PropertyGroupManagerTest
    {
        #region Private Variables
        private PropertyGroupManager _propertyGroupManager = null;
        private Mock<IPropertyGroupDal> _propertyGroupDal = null;
        #endregion

        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _propertyGroupDal = new Mock<IPropertyGroupDal>();
            _propertyGroupManager = new PropertyGroupManager(_propertyGroupDal.Object);
        }
        #endregion

        #region Test CleanUp
        /// <summary>
        /// Cleanups this instance.
        /// </summary>
        [TestCleanup]
        public void Cleanup()
        {
            _propertyGroupDal = null;
            _propertyGroupManager = null;
        }
        #endregion

        [TestMethod]
        public void GetSortedPropertiesForOffer_Success()
        {
            //Act
            var actual = _propertyGroupManager.GetSortedPropertiesForOffer(1);
            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual.Count >= 0);
        }

        [TestMethod]
        public void GetPropertyGroups_Success()
        {
            //Act
            var actual = _propertyGroupManager.GetPropertyGroups(new PropertyGroup(), true);
            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual.Count >= 0);
        }
    }
}

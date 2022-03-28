using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using BUSINESS.Manager;
using BUSINESS.Interfaces;
using Moq;
using System.Data;
using System.Collections.Generic;
using Entity;

namespace WebApp.UnitTest.Manager
{
    [TestClass]
    public class PeriodicAwardsManagerTest
    {
        #region Private Variables

        private PeriodicAwardsManager _periodicAwardsManager = null;

        #endregion

        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _periodicAwardsManager = new PeriodicAwardsManager();
        }

        #endregion

        #region Test CleanUp
        /// <summary>
        /// Cleanups this instance.
        /// </summary>
        [TestCleanup]
        public void Cleanup()
        {
            _periodicAwardsManager = null;
        }
        #endregion

        [TestMethod]
        public void GetPeriodicAwardTimeframe_When_Valid_Data()
        {
            //Act
            var actual = _periodicAwardsManager.GetPeriodicAwardTimeframe();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual.Tables.Count >= 0);
        }

        [TestMethod]
        public void GetPeriodicAwardType_When_Valid_Data()
        {
            //Act
            var actual = _periodicAwardsManager.GetPeriodicAwardType();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual.Tables.Count >= 0);
        }

        [TestMethod]
        public void GetPeriodicGroups_When_Valid_Data()
        {
            //Act
            var actual = _periodicAwardsManager.GetPeriodicGroups();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual.Count >= 0);
        }

        [TestMethod]
        public void GetPeriodicAwardBlackout_When_Valid_Data()
        {
            //Act
            var actual = _periodicAwardsManager.GetPeriodicAwardBlackout(new PeriodicAwardBlackout());

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual.Tables.Count >= 0);
        }
    }
}

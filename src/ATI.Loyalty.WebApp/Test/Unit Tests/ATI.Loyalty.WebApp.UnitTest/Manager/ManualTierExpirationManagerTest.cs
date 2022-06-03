using System;
using System.Collections.Generic;
using System.Data;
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
    public class ManualTierExpirationManagerTest
    {
        #region Private Variables
        private ManualTierExpirationManager _manualTierExpirationManager = null;
        private Mock<IManualTierExpirationDAL> _manualTierExpirationDAL = null;
        #endregion

        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _manualTierExpirationDAL = new Mock<IManualTierExpirationDAL>();
            _manualTierExpirationManager = new ManualTierExpirationManager(_manualTierExpirationDAL.Object);
        }
        #endregion

        #region Test CleanUp
        /// <summary>
        /// Cleanups this instance.
        /// </summary>
        [TestCleanup]
        public void Cleanup()
        {
            _manualTierExpirationDAL = null;
            _manualTierExpirationManager = null;
        }
        #endregion

        [TestMethod]
        public void TierExpirationBatchInsert_Success()
        {
            //set
            _manualTierExpirationDAL.Setup(w => w.TierExpirationBatchInsert("Test")).Returns(new long());
            //Act
            long actual = _manualTierExpirationManager.TierExpirationBatchInsert("Test");
            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual >= 0);
        }

        [TestMethod]
        public void LastRunningErrorStatus_Success()
        {
            //set
            _manualTierExpirationDAL.Setup(w => w.LastRunningErrorStatus()).Returns(new bool());
            //Act
            bool actual = _manualTierExpirationManager.LastRunningErrorStatus();
            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual);
        }

        [TestMethod]
        public void LastRunningBatchId_Success()
        {
            //set
            _manualTierExpirationDAL.Setup(w => w.LastRunningBatchID()).Returns(new long());
            //Act
            long actual = _manualTierExpirationManager.LastRunningBatchId();
            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual >= 0);
        }

        [TestMethod]
        public void GetManualTierExpiratinConfigValue_Success()
        {
            //set
            _manualTierExpirationDAL.Setup(w => w.GetManualTierExpiratinConfigValue()).Returns(new DataSet());
            //Act
            DataSet actual = _manualTierExpirationManager.GetManualTierExpiratinConfigValue();
            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual.Tables.Count >= 0);
        }

        [TestMethod]
        public void GetTierExpirationDetail_ByBatchID_Success()
        {
            //set
            _manualTierExpirationDAL.Setup(w => w.GetTierExpirationDetail_ByBatchID(1)).Returns(new DataSet());
            //Act
            DataSet actual = _manualTierExpirationManager.GetTierExpirationDetail_ByBatchID(1);
            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual.Tables.Count >= 0);
        }

        [TestMethod]
        public void CheckTierExpiration_Success()
        {
            //set
            _manualTierExpirationDAL.Setup(w => w.CheckTierExpiration()).Returns(new bool());
            //Act
            bool actual = _manualTierExpirationManager.CheckTierExpiration();
            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual);
        }
    }
}

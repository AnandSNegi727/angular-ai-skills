using System;
using System.Collections.Generic;
using System.Data;
using BUSINESS.Interfaces;
using BUSINESS.Manager;
using Entity;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace WebApp.UnitTest.Manager
{
    [TestClass]
    public class ExclusionUserAlertsManagerTest
    {
        #region Constants
        private const long ONE = 1;
        private const long ZERO = 0;
        private const string SQL_EXCEPTION = "SQL Exception";
        private const string EXCEPTION_SOURCE = "Moq";
        private const string EXCEPTION_TYPE = "System.Exception";
        #endregion

        #region Private Variables
        private ExclusionUserAlertsManager _eExclusionUserAlertsManager = null;
        #endregion

        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _eExclusionUserAlertsManager = new ExclusionUserAlertsManager();
        }
        #endregion

        #region Test CleanUp
        /// <summary>
        /// Cleanups this instance.
        /// </summary>
        [TestCleanup]
        public void Cleanup()
        {
            _eExclusionUserAlertsManager = null;
        }
        #endregion

        [TestMethod]
        public void GetExclusionUserAlerts_Success()
        {
            //Act
            List<ExclusionUserAlertsEntity> actual = _eExclusionUserAlertsManager.GetExclusionUserAlerts(new ExclusionUserAlertsEntity() { Active = true, UserExclusionAlertsID = 1, Name = "Test" });
            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual.Count >= 0);
        }

        [TestMethod]
        public void GetAllListExclusionPlans_Success()
        {
            //Act
            DataSet actual = _eExclusionUserAlertsManager.GetAllListExclusionPlans(true);
            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual.Tables.Count >= 0);
        }

        [TestMethod]
        public void GetExclusionUserAlertsSideList_Success()
        {
            //Act
            List<ExclusionUserAlertsEntity> actual = _eExclusionUserAlertsManager.GetExclusionUserAlertsSideList(new ExclusionUserAlertsEntity() { Name = "Test", UserExclusionAlertsID = 1 });
            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual.Count >= 0);
        }
    }
}

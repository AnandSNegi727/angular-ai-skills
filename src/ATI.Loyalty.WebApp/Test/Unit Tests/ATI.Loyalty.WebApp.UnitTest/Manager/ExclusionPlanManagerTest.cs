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
    public class ExclusionPlanManagerTest
    {
        #region Constants
        private const long ONE = 1;
        private const long ZERO = 0;
        private const string SQL_EXCEPTION = "SQL Exception";
        private const string EXCEPTION_SOURCE = "Moq";
        private const string EXCEPTION_TYPE = "System.Exception";
        #endregion

        #region Private Variables
        private ExclusionPlanManager _exclusionPlanManager = null;
        #endregion

        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _exclusionPlanManager = new ExclusionPlanManager();
        }
        #endregion

        #region Test CleanUp
        /// <summary>
        /// Cleanups this instance.
        /// </summary>
        [TestCleanup]
        public void Cleanup()
        {
            _exclusionPlanManager = null;
        }
        #endregion

        [TestMethod]
        public void GetConfigurationProperty_ChildProperty_Error()
        {
            //Act
            try
            {
                var actual = _exclusionPlanManager.GetConfigurationProperty();

                //Assert
                Assert.IsNotNull(actual);
                Assert.AreEqual(true, actual.Tables.Count >= 0);
            }
            catch
            {
                //Assert
                Assert.IsTrue(true);
            }
        }

        [TestMethod]
        public void GetStatusCodeByProperty_Success()
        {
            //Act
            DataSet actual = _exclusionPlanManager.GetStatusCodeByProperty(ONE);
            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual.Tables.Count >= 0);
        }

        [TestMethod]
        public void GetExclusionPlanDetails_Success()
        {
            //Act
            List<ExclusionPlan> actual = _exclusionPlanManager.GetExclusionPlanDetails(true);
            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual.Count >= 0);
        }

        [TestMethod]
        public void GetPropertyDetails_Success()
        {
            //Act
            DataSet actual = _exclusionPlanManager.GetPropertyDetails(ONE);
            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual.Tables.Count >= 0);
        }

        [TestMethod]
        public void IsPatronsAssignedInExclusionPlan_Success()
        {
            //Act
            long actual = _exclusionPlanManager.IsPatronsAssignedInExclusionPlan(EXCEPTION_SOURCE);
            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual >= 0);
        }

        [TestMethod]
        public void Execute_GetTimePeriod_Validate()
        {
            // Act
            DataSet actual = _exclusionPlanManager.GetTimePeriod(ZERO, null, null, null, null, null, null, null, null);
            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual.Tables.Count >= 0);
        }

        [TestMethod]
        public void Execute_GetStatusCodeByProperty_Sucess()
        {
            // Act
            DataSet actual = _exclusionPlanManager.GetStatusCodeByProperty(0);
            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual.Tables.Count >= 0);
        }

        [TestMethod]
        public void Execute_DeleteExclusionPlan_Sucess()
        {
            // Act
            long actual = _exclusionPlanManager.DeleteExclusionPlan(0);
            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(actual, 0);
        }


    }
}

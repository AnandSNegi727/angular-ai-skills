using BUSINESS.Interfaces;
using BUSINESS.Manager;
using ATI.Loyalty.Common.Data;
using ATI.Loyalty.WebApp.Business;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;

namespace WebApp.UnitTest.Manager
{
    [TestClass]
    public class EnrollmentManagerTest
    {
        #region Private Variables
        private EnrollmentManager _enrollmentManager = null;

        #endregion

        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _enrollmentManager = new EnrollmentManager();
        }
        #endregion

        #region Test CleanUp
        /// <summary>
        /// Cleanups this instance.
        /// </summary>
        [TestCleanup]
        public void Cleanup()
        {
            _enrollmentManager = null;
        }
        #endregion

        [TestMethod]
        public void Execute_GetDuplicateAccount_Validate()
        {
            //Act
            DataSet ds = _enrollmentManager.GetDuplicateAccount("a", "a", new DateTime(), "M", "a", "a", "a","1","23");
            //Assert
            Assert.IsNotNull(ds);
            Assert.AreEqual(0, ds.Tables.Count);
        }

        [TestMethod]
        public void Execute_AddPlayerDominantProperty_Validate()
        {
            //Act
            long lg = _enrollmentManager.AddPlayerDominantProperty(1, 1, "a", new DateTime(), "a", new DateTime());
            //Assert
            Assert.IsNotNull(lg);
            Assert.AreEqual(0, lg);
        }
    }
}

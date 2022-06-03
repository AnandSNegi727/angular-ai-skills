using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using ATI.Loyalty.Common.Data;
using Moq;
using ATI.Loyalty.WebApp.Business;
using System.Data;
using ATI.Loyalty.Common.Shared.Entity;
using System.Collections.Generic;
using static ATI.Loyalty.Common.Shared.CoreCommonEnums;

namespace WebApp.UnitTest.Manager
{
    [TestClass]
    public class ErrorLoggerManagerTest
    {
        #region Variables
        private ErrorLoggerManager _errorLoggerManager = null;
        #endregion

        #region Test Initialize
        /// <summary>
        /// Tests the initialize.
        /// </summary>
        [TestInitialize]
        public void TestInitialize()
        {
            _errorLoggerManager = new ErrorLoggerManager();
        }
        #endregion

        #region Test Cleanup
        /// <summary>
        /// Tests the clean up.
        /// </summary>
        [TestCleanup]
        public void TestCleanUp()
        {
            _errorLoggerManager = null;
        }
        #endregion

        /// <summary>
        /// Gets the transaction type name reward.
        /// </summary>
        [TestMethod]
        public void TestErrorLog_Validate()
        {
            //Act
            try
            {
                _errorLoggerManager.ErrorLog("Test", "UTs", "Test");
                Assert.IsTrue(true);
            }
            catch
            {
                Assert.IsFalse(true);
            }           
        }
    }
}

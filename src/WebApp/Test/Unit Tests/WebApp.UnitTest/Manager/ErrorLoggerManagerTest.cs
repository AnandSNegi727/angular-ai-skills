using HA.HALo.WebApp.Business;
using Microsoft.VisualStudio.TestTools.UnitTesting;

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

using Microsoft.VisualStudio.TestTools.UnitTesting;
using OasisLoyalty.UniMergeService.Shared.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OasisLoyalty.UniMergeService.UnitTest.Entities_Test
{
    /// <summary>
    /// 
    /// </summary>
    [TestClass]
    public class ExternamPlayerFlagTest
    {
        #region Constants
        /// <summary>
        /// The test
        /// </summary>
        private const string TEST = "Test";
        #endregion

        #region Private Variables
        /// <summary>
        /// The external player flag
        /// </summary>
        private ExternalPlayerFlag _externalPlayerFlag;
        #endregion

        #region Test Initialise
        /// <summary>
        /// Tests the initialise.
        /// </summary>
        [TestInitialize]
        public void TestInitialise()
        {
            _externalPlayerFlag = new ExternalPlayerFlag();
        }
        #endregion  

        #region Test Methods

        /// <summary>
        /// Tests the external flag.
        /// </summary>
        [TestMethod]
        public void TestExternalFlag()
        {
            _externalPlayerFlag.ExternalFlag = TEST;
            Assert.AreEqual(_externalPlayerFlag.ExternalFlag, TEST);
        }

        /// <summary>
        /// Tests the external flag type.
        /// </summary>
        [TestMethod]
        public void TestExternalFlagType()
        {
            _externalPlayerFlag.ExternalFlagType = TEST;
            Assert.AreEqual(_externalPlayerFlag.ExternalFlagType, TEST);
        }

        /// <summary>
        /// Tests the external flag value.
        /// </summary>
        [TestMethod]
        public void TestExternalFlagValue()
        {
            _externalPlayerFlag.ExternalFlagValue = TEST;
            Assert.AreEqual(_externalPlayerFlag.ExternalFlagValue, TEST);
        }

        #endregion

        #region Test Cleanup
        /// <summary>
        /// Tests the cleanup.
        /// </summary>
        [TestCleanup]
        public void TestCleanup()
        {
            _externalPlayerFlag = null;
        }
        #endregion
    }
}

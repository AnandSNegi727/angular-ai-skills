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
    public class InquiryStatusTest
    {
        #region Constants
        /// <summary>
        /// The test
        /// </summary>
        private const string TEST = "Test";
        #endregion

        #region Private Variables
        /// <summary>
        /// The inquiry status
        /// </summary>
        private InquiryStatus _inquiryStatus;
        #endregion

        #region Test Initialise
        /// <summary>
        /// Tests the initialise.
        /// </summary>
        [TestInitialize]
        public void TestInitialise()
        {
            _inquiryStatus = new InquiryStatus();
        }
        #endregion  

        #region Test Methods

        /// <summary>
        /// Tests the long status.
        /// </summary>
        [TestMethod]
        public void TestLongStatus()
        {
            _inquiryStatus.LongStatus = TEST;
            Assert.AreEqual(_inquiryStatus.LongStatus, TEST);
        }

        /// <summary>
        /// Tests the property id.
        /// </summary>
        [TestMethod]
        public void TestPropertyID()
        {
            _inquiryStatus.PropertyID = 1;
            Assert.AreEqual(_inquiryStatus.PropertyID, 1);
        }

        /// <summary>
        /// Tests the status.
        /// </summary>
        [TestMethod]
        public void TestStatus()
        {
            _inquiryStatus.Status = TEST;
            Assert.AreEqual(_inquiryStatus.Status, TEST);
        }

        /// <summary>
        /// Tests the trans identifier.
        /// </summary>
        [TestMethod]
        public void TestTransID()
        {
            _inquiryStatus.TransID = 10;
            Assert.AreEqual(_inquiryStatus.TransID, 10);
        }

        #endregion

        #region Test Cleanup
        /// <summary>
        /// Tests the cleanup.
        /// </summary>
        [TestCleanup]
        public void TestCleanup()
        {
            _inquiryStatus = null;
        }
        #endregion
    }
}

using Microsoft.VisualStudio.TestTools.UnitTesting;
using OasisLoyalty.UniMergeService.Shared.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/// <summary>
/// 
/// </summary>
namespace OasisLoyalty.UniMergeService.UnitTest.Entities_Test
{
    [TestClass]
    public class MergeHistoryTest
    {
        #region Constants
        /// <summary>
        /// The test
        /// </summary>
        private const string TEST = "Test";
        #endregion

        #region Private Variables
        /// <summary>
        /// The merge history
        /// </summary>
        private MergeHistory _mergeHistory;
        #endregion

        #region Test Initialise
        /// <summary>
        /// Tests the initialise.
        /// </summary>
        [TestInitialize]
        public void TestInitialise()
        {
            _mergeHistory = new MergeHistory();
        }
        #endregion  

        #region Test Methods

        /// <summary>
        /// Tests the merge enquiry session id.
        /// </summary>
        [TestMethod]
        public void TestMergeEnquirySessionID()
        {
            _mergeHistory.MergeEnquirySessionId = 10;
            Assert.AreEqual(_mergeHistory.MergeEnquirySessionId, 10);
        }
        #endregion

        #region Test Cleanup
        /// <summary>
        /// Tests the cleanup.
        /// </summary>
        [TestCleanup]
        public void TestCleanup()
        {
            _mergeHistory = null;
        }
        #endregion
    }
}

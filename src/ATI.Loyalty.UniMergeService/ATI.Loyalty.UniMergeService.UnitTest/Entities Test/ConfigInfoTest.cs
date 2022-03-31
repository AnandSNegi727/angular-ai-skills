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
    public class ConfigInfoTest
    {
        #region Constants
        /// <summary>
        /// The test tier
        /// </summary>
        private const string TEST_TIER = "Test Tier";
        /// <summary>
        /// The test
        /// </summary>
        private const string TEST = "Test";
        #endregion

        #region Private Variables
        /// <summary>
        /// The configuration information
        /// </summary>
        private ConfigInfo _configInfo;
        #endregion

        #region Test Initialise
        /// <summary>
        /// Tests the initialise.
        /// </summary>
        [TestInitialize]
        public void TestInitialise()
        {
            _configInfo = new ConfigInfo();
        }
        #endregion  

        #region Test Methods

        /// <summary>
        /// Tests the universe merge only.
        /// </summary>
        [TestMethod]
        public void TestUniverseMergeOnly()
        {
            //Arrange
            _configInfo.UniversalMergeOnly = true;
            //Assert
            Assert.AreEqual(_configInfo.UniversalMergeOnly, true);
        }

        /// <summary>
        /// Tests the merge screen expire time.
        /// </summary>
        [TestMethod]
        public void TestMergeScreenExpireTime()
        {
            _configInfo.MergeScreenExpireTime = 10;
            Assert.AreEqual(_configInfo.MergeScreenExpireTime, 10);
        }

        /// <summary>
        /// Tests the duration of the merge inquiry.
        /// </summary>
        [TestMethod]
        public void TestMergeInquiryDuration()
        {
            _configInfo.MergeInquiryDuration = 10;
            Assert.AreEqual(_configInfo.MergeInquiryDuration, 10);
        }

        /// <summary>
        /// Tests the display name of the tier.
        /// </summary>
        [TestMethod]
        public void TestTierDisplayName()
        {
            _configInfo.TierDisplayName = TEST_TIER;
            Assert.AreEqual(_configInfo.TierDisplayName, TEST_TIER);
        }

        /// <summary>
        /// Tests the nine digit player identifier.
        /// </summary>
        [TestMethod]
        public void TestNineDigitPlayerId()
        {
            _configInfo.AccountDigitConversion = true;
            Assert.AreEqual(_configInfo.AccountDigitConversion, true);
        }

        /// <summary>
        /// Tests the victim player not found.
        /// </summary>
        [TestMethod]
        public void TestVictimPlayerNotFound()
        {
            _configInfo.VictimPlayerNotFound = TEST;
            Assert.AreEqual(_configInfo.VictimPlayerNotFound, TEST);
        }

        /// <summary>
        /// Tests the survivor player not found.
        /// </summary>
        [TestMethod]
        public void TestSurvivorPlayerNotFound()
        {
            _configInfo.SurvivorPlayerNotFound = TEST;
            Assert.AreEqual(_configInfo.SurvivorPlayerNotFound, TEST);
        }

        /// <summary>
        /// Tests the maximum manual retry count.
        /// </summary>
        [TestMethod]
        public void TestMaximumManualRetryCount()
        {
            _configInfo.MaximumManualRetryCount = 10;
            Assert.AreEqual(_configInfo.MaximumManualRetryCount, 10);
        }
        #endregion

        #region Test Cleanup
        /// <summary>
        /// Tests the cleanup.
        /// </summary>
        [TestCleanup]
        public void TestCleanup()
        {
            _configInfo = null;
        }
        #endregion
    }
}

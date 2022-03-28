using Microsoft.VisualStudio.TestTools.UnitTesting;
using OasisLoyalty.UniMergeService.Shared.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace OasisLoyalty.UniMergeService.UnitTest.Entities_Test
{
    /// <summary>
    /// 
    /// </summary>
    [TestClass]
    public class DisplayNamesTest
    {
        #region Constants
        /// <summary>
        /// The test
        /// </summary>
        private const string TEST = "Test";       
        #endregion

        #region Private Variables
        /// <summary>
        /// The display names
        /// </summary>
        private DisplayNames _displayNames;
        #endregion

        #region Test Initialise
        /// <summary>
        /// Tests the initialise.
        /// </summary>
        [TestInitialize]
        public void TestInitialise()
        {
            _displayNames = new DisplayNames();
        }
        #endregion  

        #region Test Methods

        /// <summary>
        /// Tests the cashback points.
        /// </summary>
        [TestMethod]
        public void TestCashbackPoints()
        {
            _displayNames.CashbackPoints = TEST;
            Assert.AreEqual(_displayNames.CashbackPoints, TEST);
        }

        /// <summary>
        /// Tests the choice credits.
        /// </summary>
        [TestMethod]
        public void TestChoiceCredits()
        {
            _displayNames.ChoiceCredits = TEST;
            Assert.AreEqual(_displayNames.ChoiceCredits, TEST);
        }

        /// <summary>
        /// Tests the comps.
        /// </summary>
        [TestMethod]
        public void TestComps()
        {
            _displayNames.Comps = TEST;
            Assert.AreEqual(_displayNames.Comps, TEST);
        }

        /// <summary>
        /// Tests the inventory cash.
        /// </summary>
        [TestMethod]
        public void TestInventoryCash()
        {
            _displayNames.InventoryCash = TEST;
            Assert.AreEqual(_displayNames.InventoryCash, TEST);
        }

        /// <summary>
        /// Tests the deferred cashback.
        /// </summary>
        [TestMethod]
        public void TestDeferredCashback()
        {
            _displayNames.DeferredCashback = TEST;
            Assert.AreEqual(_displayNames.DeferredCashback, TEST);
        }

        /// <summary>
        /// Tests the promo.
        /// </summary>
        [TestMethod]
        public void TestPromo()
        {
            _displayNames.Promo = TEST;
            Assert.AreEqual(_displayNames.Promo, TEST);
        }

        /// <summary>
        /// Tests the tier.
        /// </summary>
        [TestMethod]
        public void TestTier()
        {
            _displayNames.Tier = TEST;
            Assert.AreEqual(_displayNames.Tier, TEST);
        }

        /// <summary>
        /// Tests the tier points.
        /// </summary>
        [TestMethod]
        public void TestTierPoints()
        {
            _displayNames.TierPoints = TEST;
            Assert.AreEqual(_displayNames.TierPoints, TEST);
        }

        [TestMethod]
        public void TestShowPromo()
		{
            _displayNames.ShowPromo = true;
            Assert.AreEqual(_displayNames.ShowPromo, true);
        }

        [TestMethod]
        public void TestShowInventoryCash()
        {
            _displayNames.ShowInventoryCash = true;
            Assert.AreEqual(_displayNames.ShowInventoryCash, true);
        }
        #endregion

        #region Test Cleanup
        /// <summary>
        /// Tests the cleanup.
        /// </summary>
        [TestCleanup]
        public void TestCleanup()
        {
            _displayNames = null;
        }
        #endregion
    }
}

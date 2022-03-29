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
    public class MergePromoDetailTest
    {
        #region Constants
        /// <summary>
        /// The test
        /// </summary>
        private const string TEST = "Test";
        #endregion

        #region Private Variables
        /// <summary>
        /// The merge Promo Detail
        /// </summary>
        private MergePromoDetail _mergePromoDetail;
        #endregion

        #region Test Initialise
        /// <summary>
        /// Tests the initialise.
        /// </summary>
        [TestInitialize]
        public void TestInitialise()
        {
            _mergePromoDetail = new MergePromoDetail();
        }
        #endregion  

        #region Test Methods

        /// <summary>
        /// Tests the Award ID.
        /// </summary>
        [TestMethod]
        public void TestAwardID()
        {
            //Arrange
            _mergePromoDetail.AwardId = 10;
            //Assert
            Assert.AreEqual(_mergePromoDetail.AwardId, 10);
        }

        /// <summary>
        /// Tests the merge balance.
        /// </summary>
        [TestMethod]
        public void TestBalance()
        {
            _mergePromoDetail.Balance = 10;
            Assert.AreEqual(_mergePromoDetail.Balance, 10);
        }

        /// <summary>
        /// Tests the bucket balance id.
        /// </summary>
        [TestMethod]
        public void TestBucketBalanceID()
        {
            _mergePromoDetail.BucketBalanceId = 10;
            Assert.AreEqual(_mergePromoDetail.BucketBalanceId, 10);
        }

        /// <summary>
        /// Tests the bucket ID.
        /// </summary>
        [TestMethod]
        public void TestBucketID()
        {
            _mergePromoDetail.BucketId = 10;
            Assert.AreEqual(_mergePromoDetail.BucketId, 10);
        }

        /// <summary>
        /// Tests the expiration UTC Date time.
        /// </summary>
        [TestMethod]
        public void TestExpirationUTCDateTime()
        {
            _mergePromoDetail.ExpirationUTCDateTime = DateTime.MinValue;
            Assert.AreEqual(_mergePromoDetail.ExpirationUTCDateTime, DateTime.MinValue);
        }

        /// <summary>
        /// Tests the gaming date.
        /// </summary>
        [TestMethod]
        public void TestGamingDate()
        {
            _mergePromoDetail.GamingDate = DateTime.MinValue;
            Assert.AreEqual(_mergePromoDetail.GamingDate, DateTime.MinValue);
        }

        /// <summary>
        /// Tests the Last Transaction date time.
        /// </summary>
        [TestMethod]
        public void TestTransactionDateTime()
        {
            _mergePromoDetail.LastTransactionDateTime = DateTime.MinValue;
            Assert.AreEqual(_mergePromoDetail.LastTransactionDateTime, DateTime.MinValue);
        }

        /// <summary>
        /// Tests the location.
        /// </summary>
        [TestMethod]
        public void TestLocation()
        {
            _mergePromoDetail.Location = TEST;
            Assert.AreEqual(_mergePromoDetail.Location, TEST);
        }

        /// <summary>
        /// Tests the machine identifier.
        /// </summary>
        [TestMethod]
        public void TestMachineID()
        {
            _mergePromoDetail.MachineId = 10;
            Assert.AreEqual(_mergePromoDetail.MachineId, 10);
        }

        /// <summary>
        /// Tests the machine number.
        /// </summary>
        [TestMethod]
        public void TestMachineNumber()
        {
            _mergePromoDetail.MachineNumber = TEST;
            Assert.AreEqual(_mergePromoDetail.MachineNumber, TEST);
        }

        /// <summary>
        /// Tests the new survivor sauron.
        /// </summary>
        [TestMethod]
        public void TestNewSurvivorSauron()
        {
            _mergePromoDetail.NewSurvivorSauron = new byte[1];
            Assert.IsNotNull(_mergePromoDetail.NewSurvivorSauron);
        }

        /// <summary>
        /// Tests the new victim souron.
        /// </summary>
        [TestMethod]
        public void TestNewVictimSouron()
        {
            _mergePromoDetail.NewVictimSouron = new byte[1];
            Assert.IsNotNull(_mergePromoDetail.NewVictimSouron);
        }

        /// <summary>
        /// Tests the no of hours to expire.
        /// </summary>
        [TestMethod]
        public void TestNoOfHoursToExpire()
        {
            _mergePromoDetail.NoOfHoursToExpire = 10;
            Assert.AreEqual(_mergePromoDetail.NoOfHoursToExpire, 10);
        }

        /// <summary>
        /// Tests the offer identifier.
        /// </summary>
        [TestMethod]
        public void TestOfferID()
        {
            _mergePromoDetail.OfferId = 10;
            Assert.AreEqual(_mergePromoDetail.OfferId, 10);
        }

        /// <summary>
        /// Tests the property group identifier.
        /// </summary>
        [TestMethod]
        public void TestPropertyGroupID()
        {
            _mergePromoDetail.PropertyGroupId = 10;
            Assert.AreEqual(_mergePromoDetail.PropertyGroupId, 10);
        }

        /// <summary>
        /// Tests the property identifier.
        /// </summary>
        [TestMethod]
        public void TestPropertyID()
        {
            _mergePromoDetail.PropertyId = 10;
            Assert.AreEqual(_mergePromoDetail.PropertyId, 10);
        }

        /// <summary>
        /// Tests the set expiration date.
        /// </summary>
        [TestMethod]
        public void TestSetExpirationDate()
        {
            _mergePromoDetail.SetExpirationDate = true;
            Assert.AreEqual(_mergePromoDetail.SetExpirationDate, true);
        }

        /// <summary>
        /// Tests the source transaction identifier.
        /// </summary>
        [TestMethod]
        public void TestSourceTransactionID()
        {
            _mergePromoDetail.SourceTransactionId = 10;
            Assert.AreEqual(_mergePromoDetail.SourceTransactionId, 10);
        }

        /// <summary>
        /// Tests the survivor bucket balance.
        /// </summary>
        [TestMethod]
        public void TestSurvivorBucketBalance()
        {
            _mergePromoDetail.SurvivorBucketBalance = 10;
            Assert.AreEqual(_mergePromoDetail.SurvivorBucketBalance, 10);
        }

        /// <summary>
        /// Tests the survivor new sauron.
        /// </summary>
        [TestMethod]
        public void TestSurvivorNewSauron()
        {
            _mergePromoDetail.SurvivorNewSauron = new byte[1];
            Assert.IsNotNull(_mergePromoDetail.SurvivorNewSauron);
        }

        /// <summary>
        /// Tests the survivor player identifier.
        /// </summary>
        [TestMethod]
        public void TestSurvivorPlayerID()
        {
            _mergePromoDetail.SurvivorPlayerId = 10;
            Assert.AreEqual(_mergePromoDetail.SurvivorPlayerId, 10);
        }

        /// <summary>
        /// Tests the survivor running balance.
        /// </summary>
        [TestMethod]
        public void TestSurvivorRunningBalance()
        {
            _mergePromoDetail.SurvivorRunningBalance = 10;
            Assert.AreEqual(_mergePromoDetail.SurvivorRunningBalance, 10);
        }

        /// <summary>
        /// Tests the survivor salt.
        /// </summary>
        [TestMethod]
        public void TestSurvivorSalt()
        {
            _mergePromoDetail.SurvivorSalt = 10;
            Assert.AreEqual(_mergePromoDetail.SurvivorSalt, 10);
        }

        /// <summary>
        /// Tests the survivor sauron.
        /// </summary>
        [TestMethod]
        public void TestSurvivorSauron()
        {
            _mergePromoDetail.SurvivorSauron = new byte[1];
            Assert.IsNotNull(_mergePromoDetail.SurvivorSauron);
        }

        /// <summary>
        /// Tests the tour identifier.
        /// </summary>
        [TestMethod]
        public void TestTourID()
        {
            _mergePromoDetail.TourId = 10;
            Assert.AreEqual(_mergePromoDetail.TourId, 10);
        }

        /// <summary>
        /// Tests the type of the transaction.
        /// </summary>
        [TestMethod]
        public void TestTransactionType()
        {
            _mergePromoDetail.TransactionType = 10;
            Assert.AreEqual(_mergePromoDetail.TransactionType, 10);
        }

        /// <summary>
        /// Tests the trans employee.
        /// </summary>
        [TestMethod]
        public void TestTransEmployee()
        {
            _mergePromoDetail.TransEmployee = TEST;
            Assert.AreEqual(_mergePromoDetail.TransEmployee, TEST);
        }

        /// <summary>
        /// Tests the victim bucket balance.
        /// </summary>
        [TestMethod]
        public void TestVictimBucketBalance()
        {
            _mergePromoDetail.VictimBucketBalance = 10;
            Assert.AreEqual(_mergePromoDetail.VictimBucketBalance, 10);
        }

        /// <summary>
        /// Tests the victim player identifier.
        /// </summary>
        [TestMethod]
        public void TestVictimPlayerID()
        {
            _mergePromoDetail.VictimPlayerId = 10;
            Assert.AreEqual(_mergePromoDetail.VictimPlayerId, 10);
        }

        /// <summary>
        /// Tests the victim salt.
        /// </summary>
        [TestMethod]
        public void TestVictimSalt()
        {
            _mergePromoDetail.VictimSalt = 10;
            Assert.AreEqual(_mergePromoDetail.VictimSalt, 10);
        }

        /// <summary>
        /// Tests the victim souron.
        /// </summary>
        [TestMethod]
        public void TestVictimSouron()
        {
            _mergePromoDetail.VictimSouron = new byte[1];
            Assert.IsNotNull(_mergePromoDetail.VictimSouron);
        }

        #endregion

        #region Test Cleanup
        /// <summary>
        /// Tests the cleanup.
        /// </summary>
        [TestCleanup]
        public void TestCleanup()
        {
            _mergePromoDetail = null;
        }
        #endregion
    }
}

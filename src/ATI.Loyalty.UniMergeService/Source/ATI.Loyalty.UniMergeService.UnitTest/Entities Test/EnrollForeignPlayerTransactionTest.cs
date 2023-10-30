using ATI.Loyalty.Common.Shared.BusinessObjects.Transaction;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using ATI.Loyalty.UniMergeService.Shared.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OasisLoyalty.UniMergeService.UnitTest.Entities_Test
{
    [TestClass]
    public class EnrollForeignPlayerTransactionTest
    {
        #region Constants
        /// <summary>
        /// The test
        /// </summary>
        private const string TEST = "Test";
        #endregion

        #region Private Variables
        /// <summary>
        /// The enroll foreign player transaction
        /// </summary>
        private EnrollForeignPlayerTransaction _enrollForeignPlayerTransaction;
        #endregion

        #region Test Initialise
        /// <summary>
        /// Tests the initialise.
        /// </summary>
        [TestInitialize]
        public void TestInitialise()
        {
            _enrollForeignPlayerTransaction = new EnrollForeignPlayerTransaction();
        }
        #endregion  

        #region Test Methods

        /// <summary>
        /// Tests the enroll source.
        /// </summary>
        [TestMethod]
        public void TestEnrollSource()
        {
            //Arrange
            _enrollForeignPlayerTransaction.EnrollSource = TEST;
            //Assert
            Assert.AreEqual(_enrollForeignPlayerTransaction.EnrollSource, TEST);
        }

        /// <summary>
        /// Tests the enroll source data.
        /// </summary>
        [TestMethod]
        public void TestEnrollSourceDate()
        {
            //Arrange
            _enrollForeignPlayerTransaction.EnrollSourceDate = DateTime.MinValue;
            //Assert
            Assert.AreEqual(_enrollForeignPlayerTransaction.EnrollSourceDate, DateTime.MinValue);
        }

        /// <summary>
        /// Tests the gaming date.
        /// </summary>
        [TestMethod]
        public void TestGamingDate()
        {
            //Arrange
            _enrollForeignPlayerTransaction.GamingDateTime = DateTime.MinValue;
            //Assert
            Assert.AreEqual(_enrollForeignPlayerTransaction.GamingDateTime, DateTime.MinValue);
        }

        /// <summary>
        /// Tests the include addresses.
        /// </summary>
        [TestMethod]
        public void TestIncludeAddresses()
        {
            //Arrange
            _enrollForeignPlayerTransaction.IncludeAddresses = true;
            //Assert
            Assert.AreEqual(_enrollForeignPlayerTransaction.IncludeAddresses, true);
        }

        /// <summary>
        /// Tests the include clubs.
        /// </summary>
        [TestMethod]
        public void TestIncludeClubs()
        {
            //Arrange
            _enrollForeignPlayerTransaction.IncludeClubs = true;
            //Assert
            Assert.AreEqual(_enrollForeignPlayerTransaction.IncludeClubs, true);
        }

        [TestMethod]
        public void TestIncludeEmails()
        {
            //Arrange
            _enrollForeignPlayerTransaction.IncludeEmails = true;
            //Assert
            Assert.AreEqual(_enrollForeignPlayerTransaction.IncludeEmails, true);
        }

        [TestMethod]
        public void TestIncludeIdents()
        {
            //Arrange
            _enrollForeignPlayerTransaction.IncludeIdents = true;
            //Assert
            Assert.AreEqual(_enrollForeignPlayerTransaction.IncludeIdents, true);
        }

        [TestMethod]
        public void TestIncludePhones()
        {
            //Arrange
            _enrollForeignPlayerTransaction.IncludePhones = true;
            //Assert
            Assert.AreEqual(_enrollForeignPlayerTransaction.IncludePhones, true);
        }
      

        [TestMethod]
        public void TestIncludePin()
        {
            //Arrange
            _enrollForeignPlayerTransaction.IncludePin = true;
            //Assert
            Assert.AreEqual(_enrollForeignPlayerTransaction.IncludePin, true);
        }

        [TestMethod]
        public void TestIncludeProfile()
        {
            //Arrange
            _enrollForeignPlayerTransaction.IncludeProfile = true;
            //Assert
            Assert.AreEqual(_enrollForeignPlayerTransaction.IncludeProfile, true);
        }

        [TestMethod]
        public void TestIncludeRelations()
        {
            //Arrange
            _enrollForeignPlayerTransaction.IncludeRelations = true;
            //Assert
            Assert.AreEqual(_enrollForeignPlayerTransaction.IncludeRelations, true);
        }

        [TestMethod]
        public void TestIncludeStops()
        {
            //Arrange
            _enrollForeignPlayerTransaction.IncludeStops = true;
            //Assert
            Assert.AreEqual(_enrollForeignPlayerTransaction.IncludeStops, true);
        }

        [TestMethod]
        public void TestPlayerID()
        {
            //Arrange
            _enrollForeignPlayerTransaction.PlayerID = 10;
            //Assert
            Assert.AreEqual(_enrollForeignPlayerTransaction.PlayerID, 10);
        }

        [TestMethod]
        public void TestPropertyID()
        {
            //Arrange
            _enrollForeignPlayerTransaction.PropertyID = 10;
            //Assert
            Assert.AreEqual(_enrollForeignPlayerTransaction.PropertyID, 10);
        }

        [TestMethod]
        public void TestPropertyIDCode()
        {
            //Arrange
            _enrollForeignPlayerTransaction.PropertyIDCode = TEST;
            //Assert
            Assert.AreEqual(_enrollForeignPlayerTransaction.PropertyIDCode, TEST);
        }

        [TestMethod]
        public void TestReferenceMessageID()
        {
            //Arange
            _enrollForeignPlayerTransaction.ReferenceMessageId = TEST;
            //Assert
            Assert.AreEqual(_enrollForeignPlayerTransaction.ReferenceMessageId, TEST);
        }

        [TestMethod]
        public void TestTransactionType()
        {
            //Arrange
            _enrollForeignPlayerTransaction.TransactionType = TransactionType.AddHost;
            //Assert
            Assert.AreEqual(_enrollForeignPlayerTransaction.TransactionType, TransactionType.AddHost);
        }

        [TestMethod]
        public void TestTransDateTime()
        {
            //Arrange
            _enrollForeignPlayerTransaction.TransDateTime = DateTime.MinValue;
            //Assert
            Assert.AreEqual(_enrollForeignPlayerTransaction.TransDateTime, DateTime.MinValue);
        }

        [TestMethod]
        public void TestTransStation()
        {
            //Arrange
            _enrollForeignPlayerTransaction.TransStation = TEST;
            //Assert
            Assert.AreEqual(_enrollForeignPlayerTransaction.TransStation, TEST);
        }

        [TestMethod]
        public void TestUnivPlayerID()
        {
            //Arrange
            _enrollForeignPlayerTransaction.UnivPlayerID = TEST;
            //Assert
            Assert.AreEqual(_enrollForeignPlayerTransaction.UnivPlayerID, TEST);
        }

        #endregion

        #region Test Cleanup
        /// <summary>
        /// Tests the cleanup.
        /// </summary>
        [TestCleanup]
        public void TestCleanup()
        {
            _enrollForeignPlayerTransaction = null;
        }
        #endregion
    }
}

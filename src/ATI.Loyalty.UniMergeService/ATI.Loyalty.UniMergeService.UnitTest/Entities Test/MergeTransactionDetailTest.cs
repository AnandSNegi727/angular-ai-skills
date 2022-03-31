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
    public class MergeTransactionDetailTest
    {
        #region Constants
        /// <summary>
        /// The test
        /// </summary>
        private const string TEST = "Test";
        #endregion

        #region Private Variables
        /// <summary>
        /// The merge transaction detail
        /// </summary>
        private MergeTransactionDetail _mergeTransactionDetail;
        #endregion

        #region Test Initialise
        /// <summary>
        /// Tests the initialise.
        /// </summary>
        [TestInitialize]
        public void TestInitialise()
        {
            _mergeTransactionDetail = new MergeTransactionDetail();
        }
        #endregion  

        #region Test Methods

        /// <summary>
        /// Tests the action.
        /// </summary>
        [TestMethod]
        public void TestAction()
        {
            //Arrange
            _mergeTransactionDetail.Action = TEST;
            //Assert
            Assert.AreEqual(_mergeTransactionDetail.Action, TEST);
        }

        /// <summary>
        /// Tests the last updated time.
        /// </summary>
        [TestMethod]
        public void TestLastUpdatedDateTime()
        {
            _mergeTransactionDetail.LastUpdatedDateTime = DateTime.MinValue;
            Assert.AreEqual(_mergeTransactionDetail.LastUpdatedDateTime, DateTime.MinValue);
        }

        /// <summary>
        /// Tests the long status.
        /// </summary>
        [TestMethod]
        public void TestLongStatus()
        {
            _mergeTransactionDetail.LongStatus = TEST;
            Assert.AreEqual(_mergeTransactionDetail.LongStatus, TEST);
        }

        /// <summary>
        /// Tests the manual retry count.
        /// </summary>
        [TestMethod]
        public void TestManualRetryCount()
        {
            _mergeTransactionDetail.ManualRetryCount = 0;
            Assert.AreEqual(_mergeTransactionDetail.ManualRetryCount, 0);
        }

        /// <summary>
        /// Tests the merge Action ID.
        /// </summary>
        [TestMethod]
        public void TestMergeActionID()
        {
            _mergeTransactionDetail.MergeActionId = 10;
            Assert.AreEqual(_mergeTransactionDetail.MergeActionId, 10);
        }

        /// <summary>
        /// Tests the merge Detail ID.
        /// </summary>
        [TestMethod]
        public void TestMergeDetailID()
        {
            _mergeTransactionDetail.MergeDetailID = 10;
            Assert.AreEqual(_mergeTransactionDetail.MergeDetailID, 10);
        }

        /// <summary>
        /// Tests the mergeEnquirySessionID.
        /// </summary>
        [TestMethod]
        public void TestMergeEnquirySessionID()
        {
            _mergeTransactionDetail.MergeEnquirySessionId = 10;
            Assert.AreEqual(_mergeTransactionDetail.MergeEnquirySessionId, 10);
        }

        /// <summary>
        /// Tests the outbound transaction id.
        /// </summary>
        [TestMethod]
        public void TestOutboundTransactionID()
        {
            _mergeTransactionDetail.OutboundTransactionId = 10;
            Assert.AreEqual(_mergeTransactionDetail.OutboundTransactionId, 10);
        }

        /// <summary>
        /// Tests the property identifier.
        /// </summary>
        [TestMethod]
        public void TestPropertyID()
        {
            _mergeTransactionDetail.PropertyId = 10;
            Assert.AreEqual(_mergeTransactionDetail.PropertyId, 10);
        }

        /// <summary>
        /// Tests the reason comment.
        /// </summary>
        [TestMethod]
        public void TestReasonComment()
        {
            _mergeTransactionDetail.ReasonComment = TEST;
            Assert.AreEqual(_mergeTransactionDetail.ReasonComment, TEST);
        }

        /// <summary>
        /// Tests the reference entity.
        /// </summary>
        [TestMethod]
        public void TestReferenceEntity()
        {
            _mergeTransactionDetail.ReferenceEntity = TEST;
            Assert.AreEqual(_mergeTransactionDetail.ReferenceEntity, TEST);
        }

        /// <summary>
        /// Tests the reference identifier.
        /// </summary>
        [TestMethod]
        public void TestReferenceID()
        {
            _mergeTransactionDetail.ReferenceID = 10;
            Assert.AreEqual(_mergeTransactionDetail.ReferenceID, 10);
        }

        /// <summary>
        /// Tests the row status.
        /// </summary>
        [TestMethod]
        public void TestRowStatus()
        {
            _mergeTransactionDetail.RowStatus = TEST;
            Assert.AreEqual(_mergeTransactionDetail.RowStatus, TEST);
        }

        /// <summary>
        /// Tests the status.
        /// </summary>
        [TestMethod]
        public void TestStatus()
        {
            _mergeTransactionDetail.Status = TEST;
            Assert.AreEqual(_mergeTransactionDetail.Status, TEST);
        }

        /// <summary>
        /// Tests the survivor player identifier.
        /// </summary>
        [TestMethod]
        public void TestSurvivorPlayerID()
        {
            _mergeTransactionDetail.SurvivorPlayerId = 10;
            Assert.AreEqual(_mergeTransactionDetail.SurvivorPlayerId, 10);
        }

        /// <summary>
        /// Tests the transaction date time.
        /// </summary>
        [TestMethod]
        public void TestTransactionDateTime()
        {
            _mergeTransactionDetail.TransactionDateTime = DateTimeOffset.MinValue;
            Assert.AreEqual(_mergeTransactionDetail.TransactionDateTime, DateTimeOffset.MinValue);
        }

        /// <summary>
        /// Tests the victim player identifier.
        /// </summary>
        [TestMethod]
        public void TestVictimPlayerID()
        {
            _mergeTransactionDetail.VictimPlayerId = 10;
            Assert.AreEqual(_mergeTransactionDetail.VictimPlayerId, 10);
        }
        #endregion

        #region Test Cleanup
        /// <summary>
        /// Tests the cleanup.
        /// </summary>
        [TestCleanup]
        public void TestCleanup()
        {
            _mergeTransactionDetail = null;
        }
        #endregion
    }
}

using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using BUSINESS.Interfaces;
using Entity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace WebApp.UnitTest.Manager
{
    [TestClass]
    public class EventBlockManagerTest
    {
        #region Constants
        private const long ONE = 1;
        private const long ZERO = 0;
        private const string SQL_EXCEPTION = "SQL Exception";
        private const string EXCEPTION_SOURCE = "Moq";
        private const string EXCEPTION_TYPE = "System.Exception";
        #endregion

        #region Private Variables
        private Mock<IEventBlockDal> _eventBlockDal = null;
        private EventBlockManager _eventBlockManager = null;
        #endregion

        #region Test Initialize
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _eventBlockDal = new Mock<IEventBlockDal>();
            _eventBlockManager = new EventBlockManager(_eventBlockDal.Object);
        }
        #endregion

        #region Test CleanUp
        /// <summary>
        /// Cleanups this instance.
        /// </summary>
        [TestCleanup]
        public void Cleanup()
        {
            _eventBlockDal = null;
            _eventBlockManager = null;
        }
        #endregion

        #region Test Methods
        /// <summary>
        /// Gets the event block details success.
        /// </summary>
        [TestMethod]
        public void GetEventBlockDetails_Success()
        {
            //Arrange
            _eventBlockDal.Setup(x => x.GetEventBlockDetails(It.IsAny<long>())).Returns(new List<EventBlockDetail>() { new EventBlockDetail() { } });

            //Act
            var actual = _eventBlockManager.GetEventBlockDetails(ONE);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
        }

        /// <summary>
        /// Gets the event block details error.
        /// </summary>
        [TestMethod]
        public void GetEventBlockDetails_Error()
        {
            //Arrange
            _eventBlockDal.Setup(x => x.GetEventBlockDetails(It.IsAny<long>())).Throws(new Exception(SQL_EXCEPTION));

            List<EventBlockDetail> actual = null;
            try
            {
                //Act
                actual = _eventBlockManager.GetEventBlockDetails(ONE);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, actual);
                Assert.AreEqual(EXCEPTION_SOURCE, ex.Source);
                Assert.AreEqual(EXCEPTION_TYPE, ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Determines whether [is block allocation seat available success].
        /// </summary>
        [TestMethod]
        public void IsBlockAllocationSeatAvailable_Success()
        {
            //Arrange
            _eventBlockDal.Setup(x => x.IsBlockAllocationSeatAvailable(It.IsAny<int>(), It.IsAny<long>(), It.IsAny<SqlConnection>(), It.IsAny<SqlTransaction>())).Returns(true);

            //Act
            var actual = _eventBlockManager.IsBlockAllocationSeatAvailable(Convert.ToInt16(ONE), ONE);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Determines whether [is block allocation seat available error].
        /// </summary>
        [TestMethod]
        public void IsBlockAllocationSeatAvailable_Error()
        {
            //Arrange
            _eventBlockDal.Setup(x => x.IsBlockAllocationSeatAvailable(It.IsAny<int>(), It.IsAny<long>(), It.IsAny<SqlConnection>(), It.IsAny<SqlTransaction>())).Throws(new Exception(SQL_EXCEPTION));

            bool actual = false;
            try
            {
                //Act
                actual = _eventBlockManager.IsBlockAllocationSeatAvailable(Convert.ToInt16(ONE),ONE);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(false, actual);
                Assert.AreEqual(EXCEPTION_SOURCE, ex.Source);
                Assert.AreEqual(EXCEPTION_TYPE, ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Updates the event block success.
        /// </summary>
        [TestMethod]
        public void UpdateEventBlock_Success()
        {
            //Arrange
            _eventBlockDal.Setup(x => x.UpdateEventBlock(It.IsAny<EventBlockDetail>())).Returns(ONE);

            //Act
            var actual = _eventBlockManager.UpdateEventBlock(new EventBlockDetail());

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ONE, actual);
        }

        /// <summary>
        /// Updates the event block error.
        /// </summary>
        [TestMethod]
        public void UpdateEventBlock_Error()
        {
            //Arrange
            _eventBlockDal.Setup(x => x.UpdateEventBlock(It.IsAny<EventBlockDetail>())).Throws(new Exception(SQL_EXCEPTION));

            long actual = 0;
            try
            {
                //Act
                actual = _eventBlockManager.UpdateEventBlock(new EventBlockDetail());
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(ZERO, actual);
                Assert.AreEqual(EXCEPTION_SOURCE, ex.Source);
                Assert.AreEqual(EXCEPTION_TYPE, ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Updates the wait list status success.
        /// </summary>
        [TestMethod]
        public void UpdateWaitListStatus_Success()
        {
            //Arrange
            _eventBlockDal.Setup(x => x.UpdateWaitListStatus(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<List<long>>(), It.IsAny<string>(), It.IsAny<long?>(), It.IsAny<List<int>>(), It.IsAny<SqlConnection>(), It.IsAny<SqlTransaction>())).Returns(ONE);

            //Act
            var actual = _eventBlockManager.UpdateWaitListStatus(ONE, ONE, new List<long>(), string.Empty);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ONE, actual);
        }

        /// <summary>
        /// Updates the wait list status error.
        /// </summary>
        [TestMethod]
        public void UpdateWaitListStatus_Error()
        {
            //Arrange
            _eventBlockDal.Setup(x => x.UpdateWaitListStatus(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<List<long>>(), It.IsAny<string>(), It.IsAny<long?>(), It.IsAny<List<int>>(), It.IsAny<SqlConnection>(), It.IsAny<SqlTransaction>())).Throws(new Exception(SQL_EXCEPTION));

            decimal actual = 0;
            try
            {
                //Act
                actual = _eventBlockManager.UpdateWaitListStatus(ONE, ONE, new List<long>(), string.Empty);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(ZERO, actual);
                Assert.AreEqual(EXCEPTION_SOURCE, ex.Source);
                Assert.AreEqual(EXCEPTION_TYPE, ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Gets the event block detail success.
        /// </summary>
        [TestMethod]
        public void GetEventBlockDetail_Success()
        {
            //Arrange
            _eventBlockDal.Setup(x => x.GetEventBlockDetail(It.IsAny<long>(), It.IsAny<SqlConnection>(), It.IsAny<SqlTransaction>())).Returns(new List<EventBlockDetail>() { new EventBlockDetail() { Active = true} });

            //Act
            var actual = _eventBlockManager.GetEventBlockDetail(ONE);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ONE, actual.Count);
        }

        /// <summary>
        /// Gets the event block detail error.
        /// </summary>
        [TestMethod]
        public void GetEventBlockDetail_Error()
        {
            //Arrange
            _eventBlockDal.Setup(x => x.GetEventBlockDetail(It.IsAny<long>(), It.IsAny<SqlConnection>(), It.IsAny<SqlTransaction>())).Throws(new Exception(SQL_EXCEPTION));

            List<EventBlockDetail> actual = null;
            try
            {
                //Act
                actual = _eventBlockManager.GetEventBlockDetail(ONE);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, actual);
                Assert.AreEqual(EXCEPTION_SOURCE, ex.Source);
                Assert.AreEqual(EXCEPTION_TYPE, ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Gets the event blocks player list search success.
        /// </summary>
        [TestMethod]
        public void GetEventBlocksPlayerListSearch_Success()
        {
            //Arrange
            _eventBlockDal.Setup(x => x.GetEventBlocksPlayerListSearch(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>())).Returns(new List<EventScheduleWaitList>() { new EventScheduleWaitList() { PlayerID = ONE } });

            //Act
            var actual = _eventBlockManager.GetEventBlocksPlayerListSearch(ONE,ONE);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ONE, actual.Count);
        }

        /// <summary>
        /// Gets the event blocks player list search error.
        /// </summary>
        [TestMethod]
        public void GetEventBlocksPlayerListSearch_Error()
        {
            //Arrange
            _eventBlockDal.Setup(x => x.GetEventBlocksPlayerListSearch(It.IsAny<long>(), It.IsAny<long>(),, It.IsAny<string>())).Throws(new Exception(SQL_EXCEPTION));

            List<EventScheduleWaitList> actual = null;
            try
            {
                //Act
                actual = _eventBlockManager.GetEventBlocksPlayerListSearch(ONE,ONE);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, actual);
                Assert.AreEqual(EXCEPTION_SOURCE, ex.Source);
                Assert.AreEqual(EXCEPTION_TYPE, ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Gets the event blocks success.
        /// </summary>
        [TestMethod]
        public void GetEventBlocks_Success()
        {
            //Arrange
            _eventBlockDal.Setup(x => x.GetEventBlocks(It.IsAny<long>(), It.IsAny<string>())).Returns(new List<EventBlocks>() { new EventBlocks() { } });

            //Act
            var actual = _eventBlockManager.GetEventBlocks(ONE, "");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
        }

        /// <summary>
        /// Gets the event blocks error.
        /// </summary>
        [TestMethod]
        public void GetEventBlocks_Error()
        {
            //Arrange
            _eventBlockDal.Setup(x => x.GetEventBlocks(It.IsAny<long>(), It.IsAny<string>())).Throws(new Exception(SQL_EXCEPTION));

            List<EventBlocks> actual = null;
            try
            {
                //Act
                actual = _eventBlockManager.GetEventBlocks(ONE,"");
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, actual);
                Assert.AreEqual(EXCEPTION_SOURCE, ex.Source);
                Assert.AreEqual(EXCEPTION_TYPE, ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Gets the event schedule success.
        /// </summary>
        [TestMethod]
        public void GetEventSchedule_Success()
        {
            //Arrange
            _eventBlockDal.Setup(x => x.GetEventSchedule(It.IsAny<long>(), It.IsAny<string>())).Returns(new List<EventSchedules>() { new EventSchedules() { } });

            //Act
            var actual = _eventBlockManager.GetEventSchedule(ONE, "");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
        }

        /// <summary>
        /// Gets the event schedule error.
        /// </summary>
        [TestMethod]
        public void GetEventSchedule_Error()
        {
            //Arrange
            _eventBlockDal.Setup(x => x.GetEventSchedule(It.IsAny<long>(), It.IsAny<string>())).Throws(new Exception(SQL_EXCEPTION));

            List<EventSchedules> actual = null;
            try
            {
                //Act
                actual = _eventBlockManager.GetEventSchedule(ONE, "");
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, actual);
                Assert.AreEqual(EXCEPTION_SOURCE, ex.Source);
                Assert.AreEqual(EXCEPTION_TYPE, ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Gets the event schedule by event success.
        /// </summary>
        [TestMethod]
        public void GetEventScheduleByEvent_Success()
        {
            //Arrange
            _eventBlockDal.Setup(x => x.GetEventScheduleByEvent(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>())).Returns(new List<EventSchedules>() { new EventSchedules() { } });

            //Act
            var actual = _eventBlockManager.GetEventScheduleByEvent(ONE, ONE, ONE);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
        }

        /// <summary>
        /// Gets the event schedule by event error.
        /// </summary>
        [TestMethod]
        public void GetEventScheduleByEvent_Error()
        {
            //Arrange
            _eventBlockDal.Setup(x => x.GetEventScheduleByEvent(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>())).Throws(new Exception(SQL_EXCEPTION));

            List<EventSchedules> actual = null;
            try
            {
                //Act
                actual = _eventBlockManager.GetEventScheduleByEvent(ONE, ONE, ONE);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, actual);
                Assert.AreEqual(EXCEPTION_SOURCE, ex.Source);
                Assert.AreEqual(EXCEPTION_TYPE, ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Gets the guest list success.
        /// </summary>
        [TestMethod]
        public void GetGuestList_Success()
        {
            //Arrange
            _eventBlockDal.Setup(x => x.GetGuestList(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>())).Returns(new List<GuestList>() { new GuestList() { } });

            //Act
            var actual = _eventBlockManager.GetGuestList(ONE, ONE, ONE);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
        }

        /// <summary>
        /// Gets the guest list by event error.
        /// </summary>
        [TestMethod]
        public void GetGuestList_Error()
        {
            //Arrange
            _eventBlockDal.Setup(x => x.GetGuestList(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>())).Throws(new Exception(SQL_EXCEPTION));

            List<GuestList> actual = null;
            try
            {
                //Act
                actual = _eventBlockManager.GetGuestList(ONE, ONE, ONE);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, actual);
                Assert.AreEqual(EXCEPTION_SOURCE, ex.Source);
                Assert.AreEqual(EXCEPTION_TYPE, ex.GetType().ToString());
            }
        }
        
        /// <summary>
        /// Gets the event shedule block list success.
        /// </summary>
        [TestMethod]
        public void GetEventSheduleBlock_Success()
        {
            //Arrange
            _eventBlockDal.Setup(x => x.GetEventSheduleBlock(It.IsAny<long>())).Returns(new List<EventSheduleBlock>() { new EventSheduleBlock() { } });

            //Act
            var actual = _eventBlockManager.GetEventSheduleBlock(ONE);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
        }

        /// <summary>
        /// Gets the event shedule block list error.
        /// </summary>
        [TestMethod]
        public void GetEventSheduleBlock_Error()
        {
            //Arrange
            _eventBlockDal.Setup(x => x.GetEventSheduleBlock(It.IsAny<long>())).Throws(new Exception(SQL_EXCEPTION));

            List<EventSheduleBlock> actual = null;
            try
            {
                //Act
                actual = _eventBlockManager.GetEventSheduleBlock(ONE);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, actual);
                Assert.AreEqual(EXCEPTION_SOURCE, ex.Source);
                Assert.AreEqual(EXCEPTION_TYPE, ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Gets the block allocation status list success.
        /// </summary>
        [TestMethod]
        public void GetBlockAllocationStatus_Success()
        {
            //Arrange
            _eventBlockDal.Setup(x => x.GetBlockAllocationStatus()).Returns(new List<BlockAllocationStatus>() { new BlockAllocationStatus() { } });

            //Act
            var actual = _eventBlockManager.GetBlockAllocationStatus();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
        }

        /// <summary>
        /// Gets the block allocation status  list error.
        /// </summary>
        [TestMethod]
        public void GetBlockAllocationStatus_Error()
        {
            //Arrange
            _eventBlockDal.Setup(x => x.GetBlockAllocationStatus()).Throws(new Exception(SQL_EXCEPTION));

            List<BlockAllocationStatus> actual = null;
            try
            {
                //Act
                actual = _eventBlockManager.GetBlockAllocationStatus();
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, actual);
                Assert.AreEqual(EXCEPTION_SOURCE, ex.Source);
                Assert.AreEqual(EXCEPTION_TYPE, ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Gets the block allocation status list success.
        /// </summary>
        [TestMethod]
        public void GetTourDetail_Success()
        {
            //Arrange
            _eventBlockDal.Setup(x => x.GetTourDetail(It.IsAny<long>())).Returns(new Tour() { ID = 1});

            //Act
            var actual = _eventBlockManager.GetTourDetail(ONE);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.ID);
        }

        /// <summary>
        /// Gets the block allocation status list error.
        /// </summary>
        [TestMethod]
        public void GetTourDetail_Error()
        {
            //Arrange
            _eventBlockDal.Setup(x => x.GetTourDetail(It.IsAny<long>())).Throws(new Exception(SQL_EXCEPTION));

            Tour actual = null;
            try
            {
                //Act
                actual = _eventBlockManager.GetTourDetail(ONE);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, actual);
                Assert.AreEqual(EXCEPTION_SOURCE, ex.Source);
                Assert.AreEqual(EXCEPTION_TYPE, ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Insert block allocation by tourid success.
        /// </summary>
        [TestMethod]
        public void InsertBlockAllocationByTourID_Success()
        {
            //Arrange
            _eventBlockDal.Setup(x => x.InsertBlockAllocationByTourID(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>())).Returns(ONE);

            //Act
            var actual = _eventBlockManager.InsertBlockAllocationByTourID(ONE, ONE, string.Empty);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual);
        }

        /// <summary>
        /// Insert block allocation by tourid error.
        /// </summary>
        [TestMethod]
        public void InsertBlockAllocationByTourID_Error()
        {
            //Arrange
            _eventBlockDal.Setup(x => x.InsertBlockAllocationByTourID(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>())).Throws(new Exception(SQL_EXCEPTION));

            long actual = 0;
            try
            {
                //Act
                actual = _eventBlockManager.InsertBlockAllocationByTourID(ONE, ONE, string.Empty);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(ZERO, actual);
                Assert.AreEqual(EXCEPTION_SOURCE, ex.Source);
                Assert.AreEqual(EXCEPTION_TYPE, ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Insert block allocation success.
        /// </summary>
        [TestMethod]
        public void InsertBlockAllocation_Success()
        {
            //Arrange
            _eventBlockDal.Setup(x => x.InsertBlockAllocation(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<long>())).Returns(ONE);

            //Act
            var actual = _eventBlockManager.InsertBlockAllocation(ONE, ONE, ONE, 1, string.Empty, ONE);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual);
        }

        /// <summary>
        /// Insert block allocation error.
        /// </summary>
        [TestMethod]
        public void InsertBlockAllocation_Error()
        {
            //Arrange
            _eventBlockDal.Setup(x => x.InsertBlockAllocation(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<long>())).Throws(new Exception(SQL_EXCEPTION));

            long actual = 0;
            try
            {
                //Act
                actual = _eventBlockManager.InsertBlockAllocation(ONE, ONE, ONE, 1, string.Empty, ONE);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(ZERO, actual);
                Assert.AreEqual(EXCEPTION_SOURCE, ex.Source);
                Assert.AreEqual(EXCEPTION_TYPE, ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Update block allocation success.
        /// </summary>
        [TestMethod]
        public void UpdateBlockAllocation_Success()
        {
            //Arrange
            _eventBlockDal.Setup(x => x.UpdateBlockAllocation(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<long?>())).Returns(ONE);

            //Act
            var actual = _eventBlockManager.UpdateBlockAllocation(ONE, ONE, 1, string.Empty);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual);
        }

        /// <summary>
        /// Update block allocation error.
        /// </summary>
        [TestMethod]
        public void UpdateBlockAllocation_Error()
        {
            //Arrange
            _eventBlockDal.Setup(x => x.UpdateBlockAllocation(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<long?>())).Throws(new Exception(SQL_EXCEPTION));

            decimal actual = 0;
            try
            {
                //Act
                actual = _eventBlockManager.UpdateBlockAllocation(ONE, ONE, 1, string.Empty);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(ZERO, actual);
                Assert.AreEqual(EXCEPTION_SOURCE, ex.Source);
                Assert.AreEqual(EXCEPTION_TYPE, ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Delete block allocation success.
        /// </summary>
        [TestMethod]
        public void DeleteBlockAllocationGuest_Success()
        {
            //Arrange
            _eventBlockDal.Setup(x => x.DeleteBlockAllocationGuest(It.IsAny<long>())).Returns(ONE);

            //Act
            var actual = _eventBlockManager.DeleteBlockAllocationGuest(ONE);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual);
        }

        /// <summary>
        /// Delete block allocation error.
        /// </summary>
        [TestMethod]
        public void DeleteBlockAllocationGuest_Error()
        {
            //Arrange
            _eventBlockDal.Setup(x => x.DeleteBlockAllocationGuest(It.IsAny<long>())).Throws(new Exception(SQL_EXCEPTION));

            long actual = 0;
            try
            {
                //Act
                actual = _eventBlockManager.DeleteBlockAllocationGuest(ONE);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(ZERO, actual);
                Assert.AreEqual(EXCEPTION_SOURCE, ex.Source);
                Assert.AreEqual(EXCEPTION_TYPE, ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Insert Block Allocation Guest success.
        /// </summary>
        [TestMethod]
        public void InsertBlockAllocationGuest_Success()
        {
            //Arrange
            _eventBlockDal.Setup(x => x.InsertBlockAllocationGuest(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>())).Returns(ONE);

            //Act
            var actual = _eventBlockManager.InsertBlockAllocationGuest(ONE, ONE, string.Empty);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual);
        }

        /// <summary>
        /// Insert Block Allocation Guest error.
        /// </summary>
        [TestMethod]
        public void InsertBlockAllocationGuest_Error()
        {
            //Arrange
            _eventBlockDal.Setup(x => x.InsertBlockAllocationGuest(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<string>())).Throws(new Exception(SQL_EXCEPTION));

            long actual = 0;
            try
            {
                //Act
                actual = _eventBlockManager.InsertBlockAllocationGuest(ONE, ONE, string.Empty);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(ZERO, actual);
                Assert.AreEqual(EXCEPTION_SOURCE, ex.Source);
                Assert.AreEqual(EXCEPTION_TYPE, ex.GetType().ToString());
            }
        }


        /// <summary>
        /// Get Event Block Count success.
        /// </summary>
        [TestMethod]
        public void GetEventBlockCount_Success()
        {
            //Arrange
            _eventBlockDal.Setup(x => x.GetEventBlockCount(It.IsAny<long>())).Returns(new EventBlockCount() { EventBlockLimit = 1 });

            //Act
            var actual = _eventBlockManager.GetEventBlockCount(ONE);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ONE, actual.EventBlockLimit);
        }

        /// <summary>
        /// Gets the block allocation status list error.
        /// </summary>
        [TestMethod]
        public void GetEventBlockCount_Error()
        {
            //Arrange
            _eventBlockDal.Setup(x => x.GetEventBlockCount(It.IsAny<long>())).Throws(new Exception(SQL_EXCEPTION));

            EventBlockCount actual = null;
            try
            {
                //Act
                actual = _eventBlockManager.GetEventBlockCount(ONE);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, actual);
                Assert.AreEqual(EXCEPTION_SOURCE, ex.Source);
                Assert.AreEqual(EXCEPTION_TYPE, ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Gets the event shedule block list success.
        /// </summary>
        [TestMethod]
        public void GetEventBlocksWaitList_Success()
        {
            //Arrange
            _eventBlockDal.Setup(x => x.GetEventBlocksWaitList(It.IsAny<long>())).Returns(new List<EventScheduleWaitList>() { new EventScheduleWaitList() { } });

            //Act
            var actual = _eventBlockManager.GetEventBlocksWaitList(ONE);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
        }

        /// <summary>
        /// Gets the event shedule block list error.
        /// </summary>
        [TestMethod]
        public void GetEventBlocksWaitList_Error()
        {
            //Arrange
            _eventBlockDal.Setup(x => x.GetEventBlocksWaitList(It.IsAny<long>())).Throws(new Exception(SQL_EXCEPTION));

            List<EventScheduleWaitList> actual = null;
            try
            {
                //Act
                actual = _eventBlockManager.GetEventBlocksWaitList(ONE);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, actual);
                Assert.AreEqual(EXCEPTION_SOURCE, ex.Source);
                Assert.AreEqual(EXCEPTION_TYPE, ex.GetType().ToString());
            }
        }

        /// <summary>
        /// Get Event Blocks Player List success.
        /// </summary>
        [TestMethod]
        public void GetEventBlocksPlayerList_Success()
        {
            //Arrange
            _eventBlockDal.Setup(x => x.GetEventBlocksPlayerList(It.IsAny<long>(), It.IsAny<long>(),It.IsAny<string>())).Returns(new List<EventScheduleWaitList>() { new EventScheduleWaitList() { } });

            //Act
            var actual = _eventBlockManager.GetEventBlocksPlayerList(ONE,ONE);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
        }

        /// <summary>
        /// Gets the event shedule block list error.
        /// </summary>
        [TestMethod]
        public void GetEventBlocksPlayerList_Error()
        {
            //Arrange
            _eventBlockDal.Setup(x => x.GetEventBlocksPlayerList(It.IsAny<long>(), It.IsAny<long>(),It.IsAny<string>())).Throws(new Exception(SQL_EXCEPTION));

            List<EventScheduleWaitList> actual = null;
            try
            {
                //Act
                actual = _eventBlockManager.GetEventBlocksPlayerList(ONE,ONE);
            }
            catch (Exception ex)
            {
                //Assert
                Assert.AreEqual(null, actual);
                Assert.AreEqual(EXCEPTION_SOURCE, ex.Source);
                Assert.AreEqual(EXCEPTION_TYPE, ex.GetType().ToString());
            }
        }

        #endregion
    }
}

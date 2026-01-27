using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using BUSINESS.DAL;
using BUSINESS.Interfaces;
using Entity;
using ATI.Loyalty.WebApp.Entity;
using System.Data.SqlClient;

namespace ATI.Loyalty.WebApp.Business
{
    public class EventBlockManager
    {
        #region Variable Declaration
        private readonly IEventBlockDal _eventBlockDal;
        #endregion

        #region Constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="EventBlockManager"/> class.
        /// </summary>
        public EventBlockManager()
        {
            _eventBlockDal = new EventBlockDAL();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="EventBlockManager"/> class.
        /// </summary>
        /// <param name="eventBlockDal">The event block dal.</param>
        public EventBlockManager(IEventBlockDal eventBlockDal)
        {
            _eventBlockDal = eventBlockDal;
        }
        #endregion

        #region EventBlocks

        /// <summary>
        /// Gets the event blocks.
        /// </summary>
        /// <param name="playerid">The playerid.</param>
        /// <param name="statusList">The status list.</param>
        /// <returns></returns>
        public List<EventBlocks> GetEventBlocks(long playerid, string statusList)
        {
            List<EventBlocks> objList = new List<EventBlocks>();
            objList = _eventBlockDal.GetEventBlocks(playerid, statusList);
            return objList;
        }
        /// <summary>
        /// Gets the event schedule.
        /// </summary>
        /// <param name="playerid">The playerid.</param>
        /// <param name="ADUserGroup">The ad user group.</param>
        /// <returns></returns>
        public List<EventSchedules> GetEventSchedule(long playerid, String ADUserGroup)
        {
            List<EventSchedules> objList = new List<EventSchedules>();
            objList = _eventBlockDal.GetEventSchedule(playerid, ADUserGroup);
            return objList;
        }
        /// <summary>
        /// Gets the event schedule by event.
        /// </summary>
        /// <param name="playerid">The playerid.</param>
        /// <param name="eventid">The eventid.</param>
        /// <param name="BlockAllocationID">The block allocation identifier.</param>
        /// <returns></returns>
        public List<EventSchedules> GetEventScheduleByEvent(long playerid, long eventid, long BlockAllocationID)
        {
            List<EventSchedules> objList = new List<EventSchedules>();
            objList = _eventBlockDal.GetEventScheduleByEvent(playerid, eventid, BlockAllocationID);
            return objList;
        }
        /// <summary>
        /// Gets the guest list.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="blockAllocationId">The block allocation identifier.</param>
        /// <returns></returns>
        public List<GuestList> GetGuestList(long playerID, long eventId, long blockAllocationId)
        {
            List<GuestList> objList = new List<GuestList>();
            objList = _eventBlockDal.GetGuestList(playerID, eventId, blockAllocationId);
            return objList;
        }

        /// <summary>
        /// Gets the event shedule block.
        /// </summary>
        /// <param name="eventId">The event identifier.</param>
        /// <returns></returns>
        public List<EventSheduleBlock> GetEventSheduleBlock(long eventId)
        {
            List<EventSheduleBlock> objList = new List<EventSheduleBlock>();
            objList = _eventBlockDal.GetEventSheduleBlock(eventId);
            return objList;
        }


        /// <summary>
        /// Gets the block allocation status.
        /// </summary>
        /// <returns></returns>
        public List<BlockAllocationStatus> GetBlockAllocationStatus()
        {
            List<BlockAllocationStatus> objList = new List<BlockAllocationStatus>();
            objList = _eventBlockDal.GetBlockAllocationStatus();
            return objList;
        }

        /// <summary>
        /// Gets the tour detail.
        /// </summary>
        /// <param name="tourID">The tour identifier.</param>
        /// <returns></returns>
        public Tour GetTourDetail(long tourID)
        {
            Tour objTour = new Tour();
            objTour = _eventBlockDal.GetTourDetail(tourID);
            return objTour;
        }

        /// <summary>
        /// Inserts the block allocation by tour identifier.
        /// </summary>
        /// <param name="tourID">The tour identifier.</param>
        /// <param name="EventScheduleBlockID">The event schedule block identifier.</param>
        /// <param name="CreatedBy">The created by.</param>
        /// <returns></returns>
        public long InsertBlockAllocationByTourID(long tourID, long EventScheduleBlockID, string CreatedBy)
        {
            return _eventBlockDal.InsertBlockAllocationByTourID(tourID, EventScheduleBlockID, CreatedBy);
        }

        /// <summary>
        /// Inserts the block allocation.
        /// </summary>
        /// <param name="playerid">The playerid.</param>
        /// <param name="EventScheduleBlockID">The event schedule block identifier.</param>
        /// <param name="allocationStatusID">The allocation status identifier.</param>
        /// <param name="allocationCount">The allocation count.</param>
        /// <param name="CreatedBy">The created by.</param>
        /// <param name="defaultPropertyID">The default property identifier.</param>
        /// <returns></returns>
        public long InsertBlockAllocation(long playerid, long EventScheduleBlockID, long allocationStatusID, int allocationCount, string CreatedBy, long defaultPropertyID)
        {
            return _eventBlockDal.InsertBlockAllocation(playerid, EventScheduleBlockID, allocationStatusID, allocationCount, CreatedBy, defaultPropertyID);
        }

        /// <summary>
        /// Updates the block allocation.
        /// </summary>
        /// <param name="BlockallocationID">The blockallocation identifier.</param>
        /// <param name="allocationStatusID">The allocation status identifier.</param>
        /// <param name="allocationCount">The allocation count.</param>
        /// <param name="UpdatedBy">The updated by.</param>
        /// <returns></returns>
        public decimal UpdateBlockAllocation(long BlockallocationID, long allocationStatusID, int allocationCount, string UpdatedBy, long? transactionId = null)
        {
            return _eventBlockDal.UpdateBlockAllocation(BlockallocationID, allocationStatusID, allocationCount, UpdatedBy, transactionId);
        }

        /// <summary>
        /// Deletes the block allocation guest.
        /// </summary>
        /// <param name="BlockallocationID">The blockallocation identifier.</param>
        /// <returns></returns>
        public long DeleteBlockAllocationGuest(long BlockallocationID)
        {
            return _eventBlockDal.DeleteBlockAllocationGuest(BlockallocationID);
        }

        /// <summary>
        /// Inserts the block allocation guest.
        /// </summary>
        /// <param name="playeid">The playeid.</param>
        /// <param name="BlockallocationID">The blockallocation identifier.</param>
        /// <param name="CreatedBy">The created by.</param>
        /// <returns></returns>
        public long InsertBlockAllocationGuest(long playeid, long BlockallocationID, string CreatedBy)
        {
            return _eventBlockDal.InsertBlockAllocationGuest(playeid, BlockallocationID, CreatedBy);
        }

        /// <summary>
        /// Gets the event block count.
        /// </summary>
        /// <param name="eventScheduleBlockID">The event schedule block identifier.</param>
        /// <returns></returns>
        public EventBlockCount GetEventBlockCount(long eventScheduleBlockID)
        {
            var objList = new EventBlockCount();
            objList = _eventBlockDal.GetEventBlockCount(eventScheduleBlockID);
            return objList;
        }

        /// <summary>
        /// Gets the event blocks wait list.
        /// </summary>
        /// <param name="eventScheduleBlockId">The event schedule block identifier.</param>
        /// <returns></returns>
        public List<EventScheduleWaitList> GetEventBlocksWaitList(long eventScheduleBlockId)
        {
            var objList = new List<EventScheduleWaitList>();
            objList = _eventBlockDal.GetEventBlocksWaitList(eventScheduleBlockId);
            return objList;
        }
        /// <summary>
        /// Gets the event blocks player list search.
        /// </summary>
        /// <param name="eventScheduleBlockId">The event schedule block identifier.</param>
        /// <param name="Searchtext">The searchtext.</param>
        /// <returns></returns>
        public List<EventScheduleWaitList> GetEventBlocksPlayerListSearch(long eventScheduleBlockId, long propertyId, String Searchtext = "")
        {
            List<EventScheduleWaitList> objList = new List<EventScheduleWaitList>();
            objList = _eventBlockDal.GetEventBlocksPlayerListSearch(eventScheduleBlockId, propertyId, Searchtext);
            return objList;
        }


        /// <summary>
        /// Gets the event blocks player list.
        /// </summary>
        /// <param name="eventScheduleBlockId">The event schedule block identifier.</param>
        /// <param name="Searchtext">The searchtext.</param>
        /// <returns></returns>
        public List<EventScheduleWaitList> GetEventBlocksPlayerList(long eventScheduleBlockId, long propertyId, String Searchtext = "")
        {
            var objList = new List<EventScheduleWaitList>();
            objList = _eventBlockDal.GetEventBlocksPlayerList(eventScheduleBlockId, propertyId,Searchtext);
            return objList;
        }
        /// <summary>
        /// Gets the event block detail.
        /// </summary>
        /// <param name="eventScheduleBlockId"></param>
        /// <param name="sqlConnectionObj"></param>
        /// <param name="sqlTransaction"></param>
        /// <returns></returns>
        public List<EventBlockDetail> GetEventBlockDetail(long eventScheduleBlockId, SqlConnection sqlConnectionObj = null, SqlTransaction sqlTransaction = null)
        {
            _ = new List<EventBlockDetail>();
            List<EventBlockDetail> objList = _eventBlockDal.GetEventBlockDetail(eventScheduleBlockId, sqlConnectionObj: sqlConnectionObj, sqlTransaction: sqlTransaction);
            return objList;
        }

        public List<EventBlockDetailsEntity> GetEventBlockDetailsByBlockIds(List<long> blockscheduleIds)
        {
            _ = new List<EventBlockDetailsEntity>();
            List<EventBlockDetailsEntity> objList = _eventBlockDal.GetEventBlockDetailsByBlockIds(blockscheduleIds);
            return objList;
        }

        /// <summary>
        /// Updates the event block.
        /// </summary>
        /// <param name="objEventblock">The object eventblock.</param>
        /// <returns></returns>
        public long UpdateEventBlock(EventBlockDetail objEventblock)
        {
            long result = _eventBlockDal.UpdateEventBlock(objEventblock);
            return result;
        }

        /// <summary>
        /// Updates the wait list status.
        /// </summary>
        /// <param name="eventScheduleId"></param>
        /// <param name="AllocationStatusID"></param>
        /// <param name="PlayerIDs"></param>
        /// <param name="UpdatedBy"></param>
        /// <param name="transactionId"></param>
        /// <param name="groupMasterIds"></param>
        /// <param name="sqlConnectionObj"></param>
        /// <param name="sqlTransaction"></param>
        /// <returns></returns>
        public decimal UpdateWaitListStatus(long eventScheduleId, long AllocationStatusID, List<long> PlayerIDs, string UpdatedBy, long? transactionId = null, List<int> groupMasterIds = null, SqlConnection sqlConnectionObj = null, SqlTransaction sqlTransaction = null)
        {
            return _eventBlockDal.UpdateWaitListStatus(eventScheduleId, AllocationStatusID, PlayerIDs, UpdatedBy, transactionId, groupMasterIds : groupMasterIds, sqlConnectionObj: sqlConnectionObj, sqlTransaction:sqlTransaction);
        }

        /// <summary>
        /// Determines whether [is block allocation seat available] [the specified request count].
        /// </summary>
        /// <param name="RequestCount"></param>
        /// <param name="eventScheduleBlockId"></param>
        /// <param name="sqlConnectionObj"></param>
        /// <param name="sqlTransaction"></param>
        /// <returns></returns>
        public bool IsBlockAllocationSeatAvailable(int RequestCount, long eventScheduleBlockId, SqlConnection sqlConnectionObj = null, SqlTransaction sqlTransaction = null)
        {
            return _eventBlockDal.IsBlockAllocationSeatAvailable(RequestCount, eventScheduleBlockId, sqlConnectionObj: sqlConnectionObj, sqlTransaction:sqlTransaction);
        }

        /// <summary>
        /// Gets the event block details.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns></returns>
        public List<EventBlockDetail> GetEventBlockDetails(long playerId)
        {
            List<EventBlockDetail> eventBlockDetail = null;
            eventBlockDetail = _eventBlockDal.GetEventBlockDetails(playerId);
            foreach (var item in eventBlockDetail.Where(w => w.ReservationEndDateTime == DateTime.MinValue))
            {
                item.ReservationEndDateTime = item.ScheduleEndTime;
                item.ReservationStartDateTime = item.ScheduleStartTime;
            }
            return eventBlockDetail;
        }
        #endregion
    }
}

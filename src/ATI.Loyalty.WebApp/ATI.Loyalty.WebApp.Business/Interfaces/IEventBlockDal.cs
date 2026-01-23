using ATI.Loyalty.WebApp.Entity;
using Entity;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace BUSINESS.Interfaces
{
    public interface IEventBlockDal
    {
        /// <summary>
        /// Gets the event block details.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns></returns>
        List<EventBlockDetail> GetEventBlockDetails(long playerId);
        /// <summary>
        /// Gets the event blocks player list search.
        /// </summary>
        /// <param name="eventScheduleBlockId">The event schedule block identifier.</param>
        /// <param name="Searchtext">The searchtext.</param>
        /// <returns></returns>
        List<EventScheduleWaitList> GetEventBlocksPlayerListSearch(long eventScheduleBlockId, long propertyId, String Searchtext = "");

        List<EventBlockDetailsEntity> GetEventBlockDetailsByBlockIds(List<long> scheduleBlockIds);
        /// <summary>
        /// Gets the event block detail.
        /// </summary>
        /// <param name="eventScheduleBlockId"></param>
        /// <param name="sqlConnectionObj"></param>
        /// <param name="sqlTransaction"></param>
        /// <returns></returns>
        List<EventBlockDetail> GetEventBlockDetail(long eventScheduleBlockId, SqlConnection sqlConnectionObj = null, SqlTransaction sqlTransaction = null);
        /// <summary>
        /// Updates the event block.
        /// </summary>
        /// <param name="objEventblock">The object eventblock.</param>
        /// <returns></returns>
        long UpdateEventBlock(EventBlockDetail objEventblock);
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
        decimal UpdateWaitListStatus(long eventScheduleId, long AllocationStatusID, List<long> PlayerIDs, string UpdatedBy, long? transactionId = null, List<int> groupMasterIds = null, SqlConnection sqlConnectionObj = null, SqlTransaction sqlTransaction = null);
        /// <summary>
        /// Determines whether [is block allocation seat available] [the specified request count].
        /// </summary>
        /// <param name="RequestCount"></param>
        /// <param name="eventScheduleBlockId"></param>
        /// <param name="sqlConnectionObj"></param>
        /// <param name="sqlTransaction"></param>
        /// <returns></returns>
        bool IsBlockAllocationSeatAvailable(int RequestCount, long eventScheduleBlockId, SqlConnection sqlConnectionObj = null, SqlTransaction sqlTransaction = null);

        /// <summary>
        /// Get event blocks for player
        /// </summary>
        /// <param name="playerid"></param>
        /// <param name="statusList"></param>
        /// <returns></returns>
        List<EventBlocks> GetEventBlocks(long playerid, string statusList);

        /// <summary>
        /// Get event schedule for player
        /// </summary>
        /// <param name="playerid"></param>
        /// <param name="ADUserGroup"></param>
        /// <returns></returns>
        List<EventSchedules> GetEventSchedule(long playerid, String ADUserGroup);

        /// <summary>
        /// Get event schedule by event
        /// </summary>
        /// <param name="playerid"></param>
        /// <param name="eventid"></param>
        /// <param name="BlockAllocationID"></param>
        /// <returns></returns>
        List<EventSchedules> GetEventScheduleByEvent(long playerid, long eventid, long BlockAllocationID);

        /// <summary>
        /// Get guest list
        /// </summary>
        /// <param name="playerID"></param>
        /// <param name="eventId"></param>
        /// <param name="blockAllocationId"></param>
        /// <returns></returns>
        List<GuestList> GetGuestList(long playerID, long eventId, long blockAllocationId);

        /// <summary>
        /// Get event shedule block
        /// </summary>
        /// <param name="eventId"></param>
        /// <returns></returns>
        List<EventSheduleBlock> GetEventSheduleBlock(long eventId);

        /// <summary>
        /// Get block allocation status
        /// </summary>
        /// <returns></returns>
        List<BlockAllocationStatus> GetBlockAllocationStatus();

        /// <summary>
        /// Get tour detail
        /// </summary>
        /// <param name="TourID"></param>
        /// <returns></returns>
        Tour GetTourDetail(long TourID);

        /// <summary>
        /// Inserts the block allocation by tour identifier.
        /// </summary>
        /// <param name="tourID">The tour identifier.</param>
        /// <param name="EventScheduleBlockID">The event schedule block identifier.</param>
        /// <param name="CreatedBy">The created by.</param>
        /// <returns></returns>
        long InsertBlockAllocationByTourID(long tourID, long EventScheduleBlockID, string CreatedBy);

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
        long InsertBlockAllocation(long playerid, long EventScheduleBlockID, long allocationStatusID, int allocationCount, string CreatedBy, long defaultPropertyID);

        /// <summary>
        /// Updates the block allocation.
        /// </summary>
        /// <param name="BlockallocationID">The blockallocation identifier.</param>
        /// <param name="allocationStatusID">The allocation status identifier.</param>
        /// <param name="allocationCount">The allocation count.</param>
        /// <param name="UpdatedBy">The updated by.</param>
        /// <returns></returns>
        decimal UpdateBlockAllocation(long BlockallocationID, long allocationStatusID, int allocationCount, string UpdatedBy, long? transactionId = null);

        /// <summary>
        /// Deletes the block allocation guest.
        /// </summary>
        /// <param name="BlockallocationID">The blockallocation identifier.</param>
        /// <returns></returns>
        long DeleteBlockAllocationGuest(long BlockallocationID);

        /// <summary>
        /// Insert Block Allocation Guest
        /// </summary>
        /// <param name="playeid"></param>
        /// <param name="BlockallocationID"></param>
        /// <param name="CreatedBy"></param>
        /// <returns></returns>
        long InsertBlockAllocationGuest(long playeid, long BlockallocationID, string CreatedBy);

        /// <summary>
        /// Get Event Block Count
        /// </summary>
        /// <param name="eventScheduleBlockId"></param>
        /// <returns></returns>
        EventBlockCount GetEventBlockCount(long eventScheduleBlockId);

        /// <summary>
        /// Get Event Blocks Wait List
        /// </summary>
        /// <param name="eventScheduleBlockId"></param>
        /// <returns></returns>
        List<EventScheduleWaitList> GetEventBlocksWaitList(long eventScheduleBlockId);

        /// <summary>
        /// Get Event Blocks Player List
        /// </summary>
        /// <param name="eventScheduleBlockId"></param>
        /// <param name="Searchtext"></param>
        /// <returns></returns>
        List<EventScheduleWaitList> GetEventBlocksPlayerList(long eventScheduleBlockId, long propertyId,String Searchtext = "");
    }
}

using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utitlity;
using BUSINESS.Interfaces;
using Entity;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Transactions;
using System.Web.Configuration;

namespace BUSINESS.DAL
{
    public class EventBlockDAL : IEventBlockDal
    {
        #region " Public static methods" 

        /// <summary>
        /// Get event blocks for player
        /// </summary>
        /// <param name="playerid"></param>
        /// <param name="statusList"></param>
        /// <returns></returns>
        public List<EventBlocks> GetEventBlocks(long playerid, string statusList)
        {
            List<EventBlocks> objList = new List<EventBlocks>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("EVT.USP_UC_PL_BlockAllocation_Get");
            db.AddInParameter(dbCommand, "@PlayerId", DbType.Int64, playerid);
            db.AddInParameter(dbCommand, "@statusList", DbType.String, statusList);
            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    #region Generate List

                    while (reader.Read())
                    {
                        EventBlocks data = new EventBlocks
                        {

                            EventID = DataParser.GetSafeLong(reader, "EventID", 0),
                            BlockAllocationID = DataParser.GetSafeLong(reader, "BlockAllocationID", 0),
                            BucketViewID = reader["BucketViewID"] as short ?,
                            PropertyId = DataParser.GetSafeLong(reader, "PropertyID", 0),
                            EventName = DataParser.GetSafeString(reader, "EventName", string.Empty),
                            EventBlockName = DataParser.GetSafeString(reader, "BlockName", string.Empty),
                            StartDate = DataParser.GetNullableDateTime(reader, "StartDate", DateTime.MinValue)
                        };

                        DateTime dt = DataParser.GetSafeDateTime(reader, "StartDate", DateTime.MinValue);
                        data.StartTime = (dt == DateTime.MinValue ? "" : dt.ToString("hh:mm tt"));
                        data.Status = DataParser.GetSafeString(reader, "AllocationStatus", string.Empty);
                        data.Type = DataParser.GetSafeString(reader, "EventType", string.Empty);
                        objList.Add(data);
                    }
                    #endregion

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetEventBlocks", "EventBlockDAL", ex.Message);
            }
            return objList;
        }

        /// <summary>
        /// Get event schedule for player
        /// </summary>
        /// <param name="playerid"></param>
        /// <param name="adUserGroup"></param>
        /// <returns></returns>
        public List<EventSchedules> GetEventSchedule(long playerid, String adUserGroup)
        {
            List<EventSchedules> objList = new List<EventSchedules>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("EVT.USP_UC_PL_Event_GetNotAssignedByPlayer");
            db.AddInParameter(dbCommand, "@PlayerId", DbType.Int64, playerid);
            db.AddInParameter(dbCommand, "@UserGroupList", DbType.String, adUserGroup);
            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    #region Generate List

                    while (reader.Read())
                    {
                        EventSchedules data = new EventSchedules();
                        data.EventScheduleId = DataParser.GetSafeLong(reader, "EventID", 0);
                        data.Name = DataParser.GetSafeString(reader, "Name", string.Empty);
                        data.StartDateTime = DataParser.GetSafeDateTime(reader, "StartDateTime", DateTime.MinValue);
                        data.EndDateTime = DataParser.GetSafeDateTime(reader, "EndDateTime", DateTime.MinValue);
                        data.EventType = DataParser.GetSafeString(reader, "EventType", string.Empty);
                        data.Property = DataParser.GetSafeString(reader, "Property", string.Empty);
                        data.Code = DataParser.GetSafeString(reader, "Code", string.Empty);
                        data.Status = DataParser.GetSafeString(reader, "EventStatus", string.Empty);
                        objList.Add(data);
                    }
                    #endregion
                    reader.NextResult();

                    while (reader.Read())
                    {
                        var data = new EventSheduleBlock();
                        data.EventID = DataParser.GetSafeLong(reader, "EventID", 0);
                        data.EventScheduleBlockID = DataParser.GetSafeLong(reader, "EventScheduleBlockID", 0);
                        data.BlockName = DataParser.GetSafeString(reader, "BlockName", string.Empty);
                        data.BlockCode = DataParser.GetSafeString(reader, "BlockCode", string.Empty);
                        data.MaxAllowedPerPlayer = DataParser.GetSafeInt(reader, "MaxAllowedPerPlayer", 0);
                        if (objList.Exists(x => x.EventScheduleId == data.EventID))
                        {
                            var SheduleBlock = objList.First(x => x.EventScheduleId == data.EventID);
                            if (SheduleBlock.Transactions == null)
                                SheduleBlock.Transactions = new List<EventSheduleBlock>();
                            SheduleBlock.Transactions.Add(data);
                        }
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetEventSchedule", "EventBlockDAL", ex.Message);
            }
            return objList;
        }

        /// <summary>
        /// Get event schedule by event
        /// </summary>
        /// <param name="playerid"></param>
        /// <param name="eventid"></param>
        /// <param name="blockAllocationID"></param>
        /// <returns></returns>
        public List<EventSchedules> GetEventScheduleByEvent(long playerid, long eventid, long blockAllocationID)
        {
            List<EventSchedules> objList = new List<EventSchedules>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("EVT.USP_UC_PL_Event_GetDetail");
            db.AddInParameter(dbCommand, "@PlayerId", DbType.Int64, playerid);
            db.AddInParameter(dbCommand, "@EventID", DbType.Int64, eventid);
            db.AddInParameter(dbCommand, "@BlockAllocationID", DbType.Int64, blockAllocationID);
            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    #region Generate List

                    while (reader.Read())
                    {
                        EventSchedules data = new EventSchedules
                        {
                            EventScheduleId = DataParser.GetSafeLong(reader, "EventID", 0),
                            Name = DataParser.GetSafeString(reader, "Name", string.Empty),
                            StartDateTime = DataParser.GetSafeDateTime(reader, "StartDateTime", DateTime.MinValue),
                            EndDateTime = DataParser.GetSafeDateTime(reader, "EndDateTime", DateTime.MinValue),
                            EventType = DataParser.GetSafeString(reader, "EventType", string.Empty),
                            Property = DataParser.GetSafeString(reader, "Property", string.Empty),
                            Code = DataParser.GetSafeString(reader, "Code", string.Empty),
                            Status = DataParser.GetSafeString(reader, "EventStatus", string.Empty)
                        };
                        objList.Add(data);
                    }
                    reader.NextResult();

                    while (reader.Read())
                    {
                        var data = new EventSheduleBlock
                        {
                            EventID = DataParser.GetSafeLong(reader, "EventID", 0),
                            TransactionId = DataParser.GetSafeLong(reader, "TransactionID", 0),
                            BlockName = DataParser.GetSafeString(reader, "BlockName", string.Empty),
                            BlockCode = DataParser.GetSafeString(reader, "BlockCode", string.Empty),
                            MaxAllowedPerPlayer = DataParser.GetSafeInt(reader, "MaxAllowedPerPlayer", 0),
                            AllocationCount = DataParser.GetSafeInt(reader, "AllocationCount", 0),
                            AllocationStatusID = DataParser.GetSafeLong(reader, "AllocationStatusID", 0),
                            Status = DataParser.GetSafeString(reader, "AllocationStatus", string.Empty),
                            EventScheduleBlockID = DataParser.GetSafeLong(reader, "EventScheduleBlockID", 0)
                        };
                        if (objList.Exists(x => x.EventScheduleId == data.EventID))
                        {
                            var SheduleBlock = objList.First(x => x.EventScheduleId == data.EventID);
                            if (SheduleBlock.Transactions == null)
                                SheduleBlock.Transactions = new List<EventSheduleBlock>();
                            SheduleBlock.Transactions.Add(data);
                        }
                    }
                    #endregion

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetEventScheduleByEvent", "EventBlockDAL", ex.Message);
            }
            return objList;
        }

        /// <summary>
        /// Get guest list
        /// </summary>
        /// <param name="playerID"></param>
        /// <param name="eventId"></param>
        /// <param name="blockAllocationId"></param>
        /// <returns></returns>
        public List<GuestList> GetGuestList(long playerID, long eventId, long blockAllocationId)
        {
            List<GuestList> objList = new List<GuestList>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("EVT.USP_UC_PL_BlockAllocationGuest_Get");
            db.AddInParameter(dbCommand, "@PlayerId", DbType.Int64, playerID);
            db.AddInParameter(dbCommand, "@EventID", DbType.Int64, eventId);
            db.AddInParameter(dbCommand, "@BlockAllocationID", DbType.Int64, blockAllocationId);
            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    #region Generate List

                    while (reader.Read())
                    {
                        GuestList data = new GuestList();
                        data.PlayerName = DataParser.GetSafeString(reader, "PlayerName", string.Empty);
                        data.UniversalPlayerID = DataParser.GetSafeString(reader, "UPlayerID", string.Empty);
                        data.PlayerID = DataParser.GetSafeLong(reader, "PlayerID", 0);
                        objList.Add(data);
                    }
                    #endregion

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetGuestList", "EventBlockDAL", ex.Message);
            }
            return objList;
        }

        /// <summary>
        /// Get event shedule block
        /// </summary>
        /// <param name="eventId"></param>
        /// <returns></returns>
        public List<EventSheduleBlock> GetEventSheduleBlock(long eventId)
        {
            List<EventSheduleBlock> objList = new List<EventSheduleBlock>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("EVT.USP_UC_PL_EventSheduleBlock_Get");
            db.AddInParameter(dbCommand, "@EventID", DbType.Int64, eventId);
            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    #region Generate List

                    while (reader.Read())
                    {
                        EventSheduleBlock data = new EventSheduleBlock();
                        data.EventScheduleBlockID = reader.GetInt64(reader.GetOrdinal("EventScheduleBlockID"));
                        data.BlockName = reader.GetString(reader.GetOrdinal("BlockName"));
                        data.BlockCode = reader.GetString(reader.GetOrdinal("BlockCode"));
                        data.MaxAllowedPerPlayer = DataParser.GetSafeInt(reader, "MaxAllowedPerPlayer", 0);
                        data.AllocationStatus = GetBlockAllocationStatus();
                        objList.Add(data);
                    }
                    #endregion

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetEventSheduleBlock", "EventBlockDAL", ex.Message);
            }
            return objList;
        }

        /// <summary>
        /// Get block allocation status
        /// </summary>
        /// <returns></returns>
        public List<BlockAllocationStatus> GetBlockAllocationStatus()
        {
            List<BlockAllocationStatus> objList = new List<BlockAllocationStatus>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("EVT.UC_X_AllocationStatus_GetALL");
            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    #region Generate List

                    while (reader.Read())
                    {
                        BlockAllocationStatus data = new BlockAllocationStatus();
                        data.AllocationStatusID = reader.GetInt64(reader.GetOrdinal("AllocationStatusID"));
                        data.AllocationStatus = reader.GetString(reader.GetOrdinal("AllocationStatus"));
                        objList.Add(data);
                    }
                    #endregion

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetBlockAllocationStatus", "EventBlockDAL", ex.Message);
            }
            return objList;
        }

        /// <summary>
        /// Get tour detail
        /// </summary>
        /// <param name="tourID"></param>
        /// <returns></returns>
        public Tour GetTourDetail(long tourID)
        {
            Tour objTour = new Tour();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("[EVT].[USP_UC_X_CheckTourMenifest]");
            db.AddInParameter(dbCommand, "@TourID", DbType.Int64, tourID);
            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    #region Generate List

                    while (reader.Read())
                    {
                        Tour data = new Tour();
                        data.TourID = reader.GetInt64(reader.GetOrdinal("TourID"));
                        data.ScheduleName = reader.GetString(reader.GetOrdinal("TourScheduleName"));
                        objTour = data;
                    }
                    #endregion
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetTourDetail", "EventBlockDAL", ex.Message);
            }
            return objTour;
        }

        /// <summary>
        /// Inserts the block allocation by tour identifier.
        /// </summary>
        /// <param name="tourID">The tour identifier.</param>
        /// <param name="eventScheduleBlockID">The event schedule block identifier.</param>
        /// <param name="createdBy">The created by.</param>
        /// <returns></returns>
        public long InsertBlockAllocationByTourID(long tourID, long eventScheduleBlockID, string createdBy)
        {
            long id = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    DbCommand dbCommand = db.GetStoredProcCommand("[EVT].[UC_PL_BlockAllocation_Insert_ByTourID]");
                    db.AddInParameter(dbCommand, "@TourID", DbType.Int64, tourID);
                    db.AddInParameter(dbCommand, "@EventScheduleBlockID", DbType.Int64, eventScheduleBlockID);
                    db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, createdBy);
                    id = Convert.ToInt64(db.ExecuteNonQuery(dbCommand));
                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertBlockAllocationByTourID", "EventBlockDAL", ex.Message);
            }
            return id;
        }

        /// <summary>
        /// Inserts the block allocation.
        /// </summary>
        /// <param name="playerId">The playerid.</param>
        /// <param name="eventScheduleBlockID">The event schedule block identifier.</param>
        /// <param name="allocationStatusID">The allocation status identifier.</param>
        /// <param name="allocationCount">The allocation count.</param>
        /// <param name="createdBy">The created by.</param>
        /// <param name="defaultPropertyID">The default property identifier.</param>
        /// <returns></returns>
        public long InsertBlockAllocation(long playerId, long eventScheduleBlockID, long allocationStatusID, int allocationCount, string createdBy, long defaultPropertyID)
        {
            long id = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);

            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    DbCommand dbCommand = db.GetStoredProcCommand("EVT.UC_PL_BlockAllocation_Insert");
                    db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerId);
                    db.AddInParameter(dbCommand, "@EventScheduleBlockID", DbType.Int64, eventScheduleBlockID);
                    db.AddInParameter(dbCommand, "@AllocationStatusID", DbType.Int64, allocationStatusID);
                    db.AddInParameter(dbCommand, "@AllocationCount", DbType.Int16, allocationCount);
                    db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, createdBy);                  
                    object result = db.ExecuteScalar(dbCommand);
                    if (result != null)
                        id = Convert.ToInt64(result);
                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertBlockAllocation", "EventBlockDAL", ex.Message);
            }
            return id;
        }

        public decimal UpdateBlockAllocation(long blockallocationID, long allocationStatusID, int allocationCount, string updatedBy, long? transactionId = null)
        {
            decimal pickedUpAmount = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);

            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    DbCommand dbCommand = db.GetStoredProcCommand("EVT.usp_UCPLBlockAllocation_upd");
                    db.AddInParameter(dbCommand, "@TransactionID ", DbType.Int64, transactionId);
                    db.AddInParameter(dbCommand, "@BlockAllocationID", DbType.Int64, blockallocationID);
                    db.AddInParameter(dbCommand, "@AllocationStatusID", DbType.Int64, allocationStatusID);
                    db.AddInParameter(dbCommand, "@AllocationCount", DbType.Int16, allocationCount);
                    db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, updatedBy);
                    string amountVal = db.ExecuteScalar(dbCommand).ToString();
                    pickedUpAmount = (allocationStatusID.Equals(2) || !string.IsNullOrEmpty(amountVal)) ? Math.Round(Convert.ToDecimal(amountVal), 3) : 0;
                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateBlockAllocation", "EventBlockDAL", ex.Message);
            }
            return pickedUpAmount;
        }

        /// <summary>
        /// Insert Block Allocation Guest
        /// </summary>
        /// <param name="playeid"></param>
        /// <param name="blockallocationID"></param>
        /// <param name="CreatedBy"></param>
        /// <returns></returns>
        public long InsertBlockAllocationGuest(long playeid, long blockallocationID, string createdBy)
        {
            long id = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    DbCommand dbCommand = db.GetStoredProcCommand("EVT.UC_PL_BlockAllocationGuest_Insert");
                    db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playeid);
                    db.AddInParameter(dbCommand, "@BlockAllocationID", DbType.Int64, blockallocationID);
                    db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, createdBy);
                    id = Convert.ToInt64(db.ExecuteNonQuery(dbCommand));
                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertBlockAllocationGuest", "EventBlockDAL", ex.Message);
            }
            return id;
        }

        /// <summary>
        /// Deletes the block allocation guest.
        /// </summary>
        /// <param name="blockallocationID">The blockallocation identifier.</param>
        /// <returns></returns>
        public long DeleteBlockAllocationGuest(long blockallocationID)
        {
            long id = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);

            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    DbCommand dbCommand = db.GetStoredProcCommand("EVT.UC_PL_BlockAllocationGuest_Delete");
                    db.AddInParameter(dbCommand, "@BlockAllocationID", DbType.Int64, blockallocationID);
                    id = Convert.ToInt64(db.ExecuteNonQuery(dbCommand));
                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("DeleteBlockAllocationGuest", "EventBlockDAL", ex.Message);
            }
            return id;
        }

        /// <summary>
        /// Get Event Block Count
        /// </summary>
        /// <param name="eventScheduleBlockId"></param>
        /// <returns></returns>
        public EventBlockCount GetEventBlockCount(long eventScheduleBlockId)
        {
            EventBlockCount objList = new EventBlockCount();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("EVT.USP_UC_X_EventBlockCount_Get");
            db.AddInParameter(dbCommand, "@EventScheduleBlockID", DbType.Int64, eventScheduleBlockId);
            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    #region Generate List

                    while (reader.Read())
                    {
                        EventBlockCount data = new EventBlockCount();
                        data.BlockAllocated = reader.GetInt32(reader.GetOrdinal("BlockAllocated"));
                        data.EventBlockLimit = reader.GetInt32(reader.GetOrdinal("EventBlockLimit"));
                        data.PickedUp = reader.GetInt32(reader.GetOrdinal("PickedUp"));
                        objList = data;
                    }
                    #endregion
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetEventBlockCount", "EventBlockDAL", ex.Message);
            }
            return objList;
        }

        /// <summary>
        /// Get Event Blocks Wait List
        /// </summary>
        /// <param name="eventScheduleBlockId"></param>
        /// <returns></returns>
        public List<EventScheduleWaitList> GetEventBlocksWaitList(long eventScheduleBlockId)
        {
            List<EventScheduleWaitList> objList = new List<EventScheduleWaitList>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("EVT.USP_UC_X_GetBlockAllocationWaitingList");
            db.AddInParameter(dbCommand, "@EventScheduleBlockID", DbType.Int64, eventScheduleBlockId);
            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    #region Generate List

                    while (reader.Read())
                    {
                        EventScheduleWaitList data = new EventScheduleWaitList
                        {
                            BlockAllocationID = DataParser.GetSafeLong(reader, "BlockAllocationID", 0),
                            Name = DataParser.GetSafeString(reader, "Name", string.Empty),
                            PlayerID = DataParser.GetSafeLong(reader, "PlayerID", 0),
                            UniversalPlayerID = DataParser.GetSafeString(reader, "UniversalPlayerID", string.Empty),
                            TierName = DataParser.GetSafeString(reader, "TierName", string.Empty),
                            AllocationStatus = DataParser.GetSafeString(reader, "AllocationStatus", string.Empty),
                            DateWaitList = DataParser.GetSafeString(reader, "DateWaitList", string.Empty),
                            Check = false
                        };
                        objList.Add(data);
                    }
                    #endregion

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetEventBlocksWaitList", "EventBlockDAL", ex.Message);
            }
            return objList;
        }

        /// <summary>
        /// Get Event Blocks Player List
        /// </summary>
        /// <param name="eventScheduleBlockId"></param>
        /// <param name="Searchtext"></param>
        /// <returns></returns>
        public List<EventScheduleWaitList> GetEventBlocksPlayerList(long eventScheduleBlockId, long propertyId, String Searchtext = "")
        {
            List<EventScheduleWaitList> objList = new List<EventScheduleWaitList>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("EVT.USP_UC_X_GetBlockAllocationPlayerList");
            db.AddInParameter(dbCommand, "@EventScheduleBlockID", DbType.Int64, eventScheduleBlockId);
            db.AddInParameter(dbCommand, "@PropertyId", DbType.Int64, propertyId);
            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {                   
                    #region Generate List

                    while (reader.Read())
                    {
                        EventScheduleWaitList data = new EventScheduleWaitList
                        {
                            BlockAllocationID = DataParser.GetSafeLong(reader, "BlockAllocationID", 0),
                            TransactionId = DataParser.GetSafeLong(reader, "TransactionID", 0),
                            Name = string.Concat($"{DataParser.GetSafeString(reader, "FirstName", string.Empty)}", " ", $"{DataParser.GetSafeString(reader, "LastName", string.Empty)}"),
                            PlayerID = DataParser.GetSafeLong(reader, "PlayerID", 0),
                            UniversalPlayerID = DataParser.GetSafeString(reader, "UniversalPlayerID", string.Empty),
                            TierName = DataParser.GetSafeString(reader, "TierName", string.Empty),
                            AllocationStatus = DataParser.GetSafeString(reader, "AllocationStatus", string.Empty),
                            City = DataParser.GetSafeString(reader, "City", string.Empty),
                            State = DataParser.GetSafeString(reader, "StateCodeDesc", string.Empty),
                            PhoneNumber = DataParser.GetSafeString(reader, "PhoneNumber", string.Empty),
                            Check = false,
                            GroupName = DataParser.GetSafeString(reader, "GroupName", string.Empty),
                            PlayerStatus= DataParser.GetSafeString(reader, "PlayerStatus", string.Empty)
                        };
                        objList.Add(data);                     
                    }
                    #endregion

                    reader.Close();
                }

                if (!objList.IsNullOrEmpty())
                {
                    objList = objList.OrderByDescending(x => x.BlockAllocationID).ToList<EventScheduleWaitList>();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetEventBlocksWaitList", "EventBlockDAL", ex.ToString());
            }
            return objList;
        }


        #endregion

        #region " Public methods"

        /// <summary>
        /// Gets the event blocks player list search.
        /// </summary>
        /// <param name="eventScheduleBlockId">The event schedule block identifier.</param>
        /// <param name="Searchtext">The searchtext.</param>
        /// <returns></returns>
        public List<EventScheduleWaitList> GetEventBlocksPlayerListSearch(long eventScheduleBlockId, long propertyId,String searchtext = "")
        {
            List<EventScheduleWaitList> objList = new List<EventScheduleWaitList>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("EVT.USP_UC_X_GetBlockAllocationPlayerList_Search");
            db.AddInParameter(dbCommand, "@EventScheduleBlockID", DbType.Int64, eventScheduleBlockId);
            db.AddInParameter(dbCommand, "@SearchTest", DbType.String, searchtext); 
            db.AddInParameter(dbCommand, "@PropertyId", DbType.Int64, propertyId);

            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    #region Generate List

                    while (reader.Read())
                    {
                        EventScheduleWaitList data = new EventScheduleWaitList
                        {
                            BlockAllocationID = DataParser.GetSafeLong(reader, "BlockAllocationID", 0),
                            Name = DataParser.GetSafeString(reader, "FirstName", string.Empty) + " " + DataParser.GetSafeString(reader, "LastName", string.Empty),
                            PlayerID = DataParser.GetSafeLong(reader, "PlayerID", 0),
                            UniversalPlayerID = DataParser.GetSafeString(reader, "UniversalPlayerID", string.Empty),
                            TierName = DataParser.GetSafeString(reader, "TierName", string.Empty),
                            DateWaitList = DataParser.GetSafeString(reader, "DateWaitList", string.Empty),
                            AllocationStatus = DataParser.GetSafeString(reader, "AllocationStatus", string.Empty),
                            City = DataParser.GetSafeString(reader, "City", string.Empty),
                            State = DataParser.GetSafeString(reader, "StateCodeDesc", string.Empty),
                            PhoneNumber = DataParser.GetSafeString(reader, "PhoneNumber", string.Empty),
                            GroupName = DataParser.GetSafeString(reader, "GroupName", string.Empty),
                            PlayerStatus= DataParser.GetSafeString(reader, "PlayerStatus", string.Empty),
                            Check = false,
                        };
                        objList.Add(data);
                    }
                    #endregion

                    reader.Close();
                }

                if (!objList.IsNullOrEmpty())
                {
                    objList = objList.OrderBy(x => x.BlockAllocationID).Reverse().ToList<EventScheduleWaitList>();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetEventBlocksWaitList", "EventBlockDAL", ex.ToString());
            }
            return objList;
        }

        public List<EventBlockDetailsEntity> GetEventBlockDetailsByBlockIds(List<long> scheduleBlockIds)
        {
            List<EventBlockDetailsEntity> blockDetails = new List<EventBlockDetailsEntity>();
            string strConnectionString = WebConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ConnectionString;
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    using (var objSqlCon = new SqlConnection(strConnectionString))
                    {
                        SqlCommand sqlCommand = new SqlCommand("EVT.usp_UC_X_ScheduleBlock_sel", objSqlCon, null);
                        sqlCommand.CommandType = CommandType.StoredProcedure;
                        DataTable tvpBlockScheduleIds = new DataTable();
                        tvpBlockScheduleIds.Columns.Add("EventBlockScheduleID", typeof(long));
                        foreach (var id in scheduleBlockIds)
                        {
                            tvpBlockScheduleIds.Rows.Add(id);
                        }
                        SqlParameter tvpPlayerParam = sqlCommand.Parameters.AddWithValue("@tEventScheduleBlockID", tvpBlockScheduleIds);
                        tvpPlayerParam.SqlDbType = SqlDbType.Structured;

                        if (objSqlCon.State != ConnectionState.Open)
                            objSqlCon.Open();
                        using (var reader = sqlCommand.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                EventBlockDetailsEntity data = new EventBlockDetailsEntity
                                {
                                    ScheduleBlockName = DataParser.GetSafeString(reader, "BlockName", String.Empty),
                                    MasterEventName = DataParser.GetSafeString(reader, "MasterEventName", String.Empty),
                                    ScheduleEventName = DataParser.GetSafeString(reader, "EventName", String.Empty),
                                    EventScheduleBlockID = DataParser.GetSafeLong(reader, "EventScheduleBlockID", 0),
                                };
                                blockDetails.Add(data);
                            }
                        }
                        scope.Complete();
                    }
                }
            }
            catch(Exception ex)
            {
                LoggingManager.WriteError(ex.ToString(), "GetEventBlockDetailsByBlockIds");
            }

            return blockDetails;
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
            List<EventBlockDetail> objList = new List<EventBlockDetail>();
            string strConnectionString = WebConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ConnectionString;
            if (sqlConnectionObj == null)
            {
                using (var objSqlCon = new SqlConnection(strConnectionString))
                {
                    GetEventBlockDetailExecute(eventScheduleBlockId, objList, objSqlCon, sqlTransaction);
                }
            }
            else
            {
                this.GetEventBlockDetailExecute(eventScheduleBlockId, objList, sqlConnectionObj, sqlTransaction);
            }

            return objList;
        }

        private void GetEventBlockDetailExecute(long eventScheduleBlockId, List<EventBlockDetail> objList, SqlConnection objSqlCon, SqlTransaction sqlTransaction)
        {
            SqlCommand sqlCommand = new SqlCommand("EVT.usp_UC_X_EventScheduleBlock_sel", objSqlCon, sqlTransaction);
            sqlCommand.CommandType = CommandType.StoredProcedure;
            sqlCommand.Parameters.AddWithValue("@EventScheduleBlockID", eventScheduleBlockId);
            if (objSqlCon.State != ConnectionState.Open)
                objSqlCon.Open();
            try
            {
                using (var reader = sqlCommand.ExecuteReader())
                {
                    #region Generate List

                    while (reader.Read())
                    {
                        EventBlockDetail data = new EventBlockDetail
                        {
                            EventScheduleBlockID = DataParser.GetSafeLong(reader, "EventScheduleBlockID", 0),
                            EventScheduleID = DataParser.GetSafeLong(reader, "EventScheduleID", 0),
                            EventId = DataParser.GetSafeLong(reader, "EventId", 0),
                            EventName = DataParser.GetSafeString(reader, "EventName", string.Empty),
                            EventCode = DataParser.GetSafeString(reader, "EventCode", string.Empty),
                            ScheduleStartTime = DataParser.GetSafeDateTime(reader, "ScheduleStartTime", DateTime.MinValue),
                            ScheduleEndTime = DataParser.GetSafeDateTime(reader, "ScheduleEndTime", DateTime.MinValue),
                            BlockName = DataParser.GetSafeString(reader, "BlockName", string.Empty),
                            BlockCode = DataParser.GetSafeString(reader, "BlockCode", string.Empty),
                            BlockCount = DataParser.GetSafeInt(reader, "BlockCount", 0),
                            BlockOverageType = DataParser.GetSafeInt(reader, "BlockOverageType", 0),
                            BlockOverage = DataParser.GetSafeInt(reader, "BlockOverage", 0),
                            BlockOverageCalcCount = DataParser.GetSafeInt(reader, "BlockOverageCalcCount", 0),
                            MaxAllowedPerPlayer = DataParser.GetSafeInt(reader, "MaxAllowedPerPlayer", 0),
                            OfferName = DataParser.GetSafeString(reader, "OfferName", string.Empty),
                            BlockValue = DataParser.GetSafeDecimal(reader, "BlockValue", 0),
                            CostToPlayer = DataParser.GetSafeDecimal(reader, "CostToPlayer", 0),
                            BucketViewID = (int)DataParser.GetSafeInt16(reader, "BucketViewID", 0),
                            TierID = DataParser.GetSafeLong(reader, "TierID", 0),
                            NotificationEmailAddress = DataParser.GetSafeString(reader, "NotificationEmailAddress", string.Empty),
                            NotifyAvailableCount = DataParser.GetSafeInt(reader, "NotifyAvailableCount", 0),
                            ReservationStartDateTime = DataParser.GetSafeDateTime(reader, "ReservationStartDateTime", DateTime.MinValue),
                            ReservationEndDateTime = DataParser.GetSafeDateTime(reader, "ReservationEndDateTime", DateTime.MinValue),
                            HotelRoomType = DataParser.GetSafeString(reader, "HotelRoomType", string.Empty),
                            EventTypeID = DataParser.GetSafeLong(reader, "EventTypeID", 0),
                            Available = DataParser.GetSafeInt(reader, "Available", 0),
                            RSVP = DataParser.GetSafeInt(reader, "RSVP", 0).ToString(),
                            PickedUp = DataParser.GetSafeInt(reader, "PickedUp", 0).ToString(),
                            NoShow = DataParser.GetSafeInt(reader, "NoShow", 0).ToString(),
                            Cancelled = DataParser.GetSafeInt(reader, "Cancelled", 0).ToString(),
                            WaitListed = DataParser.GetSafeInt(reader, "WaitListed", 0).ToString(),
                            Active = DataParser.GetSafeBool(reader, "Active", false),
                            OfferlevelID = DataParser.GetSafeLong(reader, "OfferlevelID", 0),
                            OfferID = DataParser.GetSafeLong(reader, "OfferID", 0)
                        };

                        objList.Add(data);
                    }
                    #endregion

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex.ToString());
            }
        }

        /// <summary>
        /// Updates the event block.
        /// </summary>
        /// <param name="objEventblock">The object eventblock.</param>
        /// <returns></returns>
        public long UpdateEventBlock(EventBlockDetail objEventblock)
        {
            long result = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("[EVT].[USP_UC_X_EventScheduleBlock_Upd]");
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    db.AddInParameter(dbCommand, "@EventScheduleBlockID", DbType.String, objEventblock.EventScheduleBlockID);
                    if (objEventblock.EventScheduleID > 0)
                        db.AddInParameter(dbCommand, "@EventScheduleID", DbType.Int64, objEventblock.EventScheduleID);
                    db.AddInParameter(dbCommand, "@BlockName", DbType.String, objEventblock.BlockName);
                    db.AddInParameter(dbCommand, "@BlockCount", DbType.Int32, objEventblock.BlockCount);
                    db.AddInParameter(dbCommand, "@BlockCode", DbType.Int32, objEventblock.BlockCode);
                    db.AddInParameter(dbCommand, "@BlockOverage", DbType.Int32, objEventblock.BlockOverage);
                    db.AddInParameter(dbCommand, "@BlockOverageType", DbType.Int32, objEventblock.BlockOverageType);

                    db.AddInParameter(dbCommand, "@ReservationStartDateTime", DbType.DateTime, objEventblock.ReservationStartDateTime);
                    db.AddInParameter(dbCommand, "@ReservationEndDateTime", DbType.DateTime, objEventblock.ReservationEndDateTime);
                    db.AddInParameter(dbCommand, "@MaxAllowedPerPlayer", DbType.Int32, objEventblock.MaxAllowedPerPlayer);
                    db.AddInParameter(dbCommand, "@BlockValue", DbType.Decimal, objEventblock.BlockValue);
                    db.AddInParameter(dbCommand, "@CostToPlayer", DbType.Decimal, objEventblock.CostToPlayer);
                    db.AddInParameter(dbCommand, "@BucketViewID", DbType.Int64, objEventblock.BucketViewID);
                    db.AddInParameter(dbCommand, "@NotificationEmailAddress", DbType.String, objEventblock.NotificationEmailAddress);
                    db.AddInParameter(dbCommand, "@NotifyAvailableCount", DbType.Int32, objEventblock.NotifyAvailableCount);

                    db.AddInParameter(dbCommand, "@OfferID", DbType.Int64, objEventblock.OfferName);
                    db.AddInParameter(dbCommand, "@TierID", DbType.Int64, objEventblock.TierID);
                    db.AddInParameter(dbCommand, "@HotelRoomType", DbType.String, objEventblock.HotelRoomType);
                    db.AddInParameter(dbCommand, "@Active", DbType.Boolean, objEventblock.Active);
                    db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, objEventblock.UpdatedBy);

                    result = db.ExecuteNonQuery(dbCommand);
                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateEventBlock", "EventBlockDAL", ex.Message);
                return 0;
            }
            return result;
        }

        /// <summary>
        /// Updates the wait list status.
        /// </summary>
        /// <param name="eventScheduleId"></param>
        /// <param name="allocationStatusID"></param>
        /// <param name="playerIDs"></param>
        /// <param name="updatedBy"></param>
        /// <param name="transactionId"></param>
        /// <param name="groupMasterIds"></param>
        /// <param name="sqlConnectionObj"></param>
        /// <param name="sqlTransaction"></param>
        /// <returns></returns>
        public decimal UpdateWaitListStatus(long eventScheduleId, long allocationStatusID, List<long> playerIDs, string updatedBy, long? transactionId = null, List<int> groupMasterIds = null, SqlConnection sqlConnectionObj = null, SqlTransaction sqlTransaction = null)
        {
            if (groupMasterIds == null)
            {
                groupMasterIds = new List<int>();
            }

            decimal pickedUpAmount = 0;
            string strConnectionString = WebConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ConnectionString;
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    if (sqlConnectionObj == null)
                    {
                        using (var objSqlCon = new SqlConnection(strConnectionString))
                        {
                            pickedUpAmount = this.UpdateWaitListStatusExecute(eventScheduleId, allocationStatusID, playerIDs, updatedBy, transactionId, groupMasterIds, scope, objSqlCon, sqlTransaction);
                        }
                    }
                    else
                    {
                        pickedUpAmount = this.UpdateWaitListStatusExecute(eventScheduleId, allocationStatusID, playerIDs, updatedBy, transactionId, groupMasterIds, scope, sqlConnectionObj, sqlTransaction);
                    }

                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }
            return pickedUpAmount;
        }

        private decimal UpdateWaitListStatusExecute(long eventScheduleId, long allocationStatusID, List<long> playerIDs, string updatedBy, long? transactionId, List<int> groupMasterIds, TransactionScope scope, SqlConnection objSqlCon, SqlTransaction sqlTransaction)
        {
            decimal pickedUpAmount;
            SqlCommand sqlCommand = new SqlCommand("EVT.usp_UCPLBlockAllocationStatusChange_Sel", objSqlCon, sqlTransaction);
            sqlCommand.CommandType = CommandType.StoredProcedure;
            sqlCommand.Parameters.AddWithValue("@TransactionID", transactionId);
            sqlCommand.Parameters.AddWithValue("@EventScheduleBlockID", eventScheduleId);
            sqlCommand.Parameters.AddWithValue("@AllocationStatusID", allocationStatusID);
            sqlCommand.Parameters.AddWithValue("@UpdatedBy", updatedBy);

            DataTable tvpPlayerDatatable = new DataTable();
            tvpPlayerDatatable.Columns.Add("PlayerID", typeof(long));
            foreach (var id in playerIDs)
            {
                tvpPlayerDatatable.Rows.Add(id);
            }
            SqlParameter tvpPlayerParam = sqlCommand.Parameters.AddWithValue("@PlayerIDs", tvpPlayerDatatable);
            tvpPlayerParam.SqlDbType = SqlDbType.Structured;


            DataTable tvpGroupDatatable = new DataTable();
            tvpGroupDatatable.Columns.Add("GroupMasterID", typeof(int));
            foreach (var id in groupMasterIds)
            {
                tvpGroupDatatable.Rows.Add(id);
            }
            SqlParameter tvpGroupParam = sqlCommand.Parameters.AddWithValue("@GroupMasterIDs", tvpGroupDatatable);
            tvpGroupParam.SqlDbType = SqlDbType.Structured;

            if (objSqlCon.State != ConnectionState.Open)
                objSqlCon.Open();
            string amountVal = sqlCommand.ExecuteScalar().ToString();
            pickedUpAmount = (allocationStatusID.Equals(2) || !string.IsNullOrEmpty(amountVal)) ? Math.Round(Convert.ToDecimal(amountVal), 3) : 0;
            scope.Complete();
            return pickedUpAmount;
        }

        /// <summary>
        /// Determines whether [is block allocation seat available] [the specified request count].
        /// </summary>
        /// <param name="requestCount"></param>
        /// <param name="eventScheduleBlockId"></param>
        /// <param name="sqlConnectionObj"></param>
        /// <param name="sqlTransaction"></param>
        /// <returns></returns>
        public bool IsBlockAllocationSeatAvailable(int requestCount, long eventScheduleBlockId, SqlConnection sqlConnectionObj = null, SqlTransaction sqlTransaction = null)
        {
            bool result = false;
            string strConnectionString = WebConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ConnectionString;
            if (sqlConnectionObj == null)
            {
                using (var objSqlCon = new SqlConnection(strConnectionString))
                {
                    result = this.IsBlockAllocationSeatAvailableExecute(requestCount, eventScheduleBlockId, result, objSqlCon, sqlTransaction);
                }
            }
            else
            {
                result = this.IsBlockAllocationSeatAvailableExecute(requestCount, eventScheduleBlockId, result, sqlConnectionObj, sqlTransaction);
            }
            return result;
        }

        private bool IsBlockAllocationSeatAvailableExecute(int requestCount, long eventScheduleBlockId, bool result, SqlConnection objSqlCon, SqlTransaction sqlTransaction)
        {
            try
            {
                SqlCommand sqlCommand = new SqlCommand("[EVT].[USP_UC_PL_BlockAllocation_IsSeatAvailable]", objSqlCon, sqlTransaction);
                sqlCommand.CommandType = CommandType.StoredProcedure;
                sqlCommand.Parameters.AddWithValue("@RequestCount", requestCount);
                sqlCommand.Parameters.AddWithValue("@EventScheduleBlockID", eventScheduleBlockId);

                if (objSqlCon.State != ConnectionState.Open)
                    objSqlCon.Open();
                result = (bool)sqlCommand.ExecuteScalar();
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex.ToString());
            }

            return result;
        }

        /// <summary>
        /// Gets the event block details.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns></returns>
        public List<EventBlockDetail> GetEventBlockDetails(long playerId)
        {
            List<EventBlockDetail> eventBlockDetails = new List<EventBlockDetail>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);

            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("EVT.usp_UC_PL_PlayerEventBlock_Get");
                db.AddInParameter(dbCommand, "@PlayerId", DbType.Int64, playerId);
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    #region Generate List

                    while (reader.Read())
                    {
                        EventBlockDetail data = new EventBlockDetail
                        {
                            EventScheduleBlockID = DataParser.GetSafeLong(reader, "EventScheduleBlockID", 0),
                            EventScheduleID = DataParser.GetSafeLong(reader, "EventScheduleID", 0),
                            EventId = DataParser.GetSafeLong(reader, "EventId", 0),
                            EventName = DataParser.GetSafeString(reader, "EventName", string.Empty),
                            BucketViewID = (int)DataParser.GetSafeInt16(reader, "BucketViewID", 0),
                            BlockName = DataParser.GetSafeString(reader, "BlockName", string.Empty),
                            ScheduleStartTime = DataParser.GetSafeDateTime(reader, "ScheduleStartTime", DateTime.MinValue),
                            ScheduleEndTime = DataParser.GetSafeDateTime(reader, "ScheduleEndTime", DateTime.MinValue),
                            ReservationStartDateTime = DataParser.GetSafeDateTime(reader, "ReservationStartDateTime", DateTime.MinValue),
                            ReservationEndDateTime = DataParser.GetSafeDateTime(reader, "ReservationEndDateTime", DateTime.MinValue),
                            Status = (AllocationStatus)DataParser.GetSafeLong(reader, "AllocationStatusID", 0),
                            BlockAllocationID = DataParser.GetSafeLong(reader, "BlockAllocationID", 0),
                            AllocationCount = DataParser.GetSafeInt(reader, "AllocationCount", 0),
                            MaxAllowedPerPlayer = DataParser.GetSafeInt(reader, "MaxAllowedPerPlayer", 0)
                        };
                        eventBlockDetails.Add(data);
                    }
                    #endregion

                    reader.Close();
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
            return eventBlockDetails;
        }
        #endregion
    }
}
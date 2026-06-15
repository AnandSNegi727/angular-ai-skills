using System;
using System.Collections.Generic;

namespace Entity
{
    [Serializable]
    public class EventBlocks
    {
        public long EventID { get; set; }
        public string EventName { get; set; }
        public string EventBlockName { get; set; }
        public string Type { get; set; }
        public DateTime? StartDate { get; set; }
        public string StartTime { get; set; }
        public string Status { get; set; }
        public long BlockAllocationID { get; set; }
        public int ? BucketViewID { get; set; }
        public long PropertyId { get; set; }
    }

    [Serializable]
    public class EventSchedules
    {
        public long EventScheduleId { get; set; }

        public string Name { get; set; }
        public DateTime StartDateTime { get; set; }
        public DateTime EndDateTime { get; set; }
        public string EventType { get; set; }
        public string Property { get; set; }
        public string Code { get; set; }
        public string Status { get; set; }
        public long EventID { get; set; }
        public long? DateID { get; set; }
        public long? ScheduleStatusID { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string BCode { get; set; }
        public List<EventSheduleBlock> Transactions { get; set; }
    }

    [Serializable]
    public class EventSheduleBlock
    {
        public long EventID { get; set; }

        public long TransactionId { get; set; }

        public int AllocationCount { get; set; }
        public long EventScheduleBlockID { get; set; }
        public string BlockName { get; set; }
        public string BlockCode { get; set; }
        public int MaxAllowedPerPlayer { get; set; }
        public string Status { get; set; }
        public long AllocationStatusID { get; set; }
        public List<BlockAllocationStatus> AllocationStatus { get; set; }
               
        public long EventScheduleID { get; set; }        
        public int BlockCount { get; set; }
        public int? BlockOverageType { get; set; }
        public int BlockOverage { get; set; }
        public int BlockOverageCalcCount { get; set; }       
        public long OfferID { get; set; }
        public decimal BlockValue { get; set; }
        public decimal CostToPlayer { get; set; }
        public long? BucketViewID { get; set; }
        public long? TierID { get; set; }
        public string NotificationEmailAddress { get; set; }
        public int NotifyAvailableCount { get; set; }
        public DateTime? ReservationStartDateTime { get; set; }
        public DateTime? ReservationEndDateTime { get; set; }
        public string HotelRoomType { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
        public bool Active { get; set; }
    }

    [Serializable]
    public class BlockAllocationStatus
    {
        public long AllocationStatusID { get; set; }
        public string AllocationStatus { get; set; }
    }

    [Serializable]
    public class GuestList
    {
        public long PlayerID { get; set; }
        public string UniversalPlayerID { get; set; }
        public string PlayerName { get; set; }
    }

    [Serializable]
    public class EventBlockCount
    {
        public int EventBlockLimit { get; set; }
        public int BlockAllocated { get; set; }        
        public int PickedUp { get; set; }        
    }

    [Serializable]
    public class EventScheduleOneTime
    {
        public long EventScheduleID { get; set; } 
        public string MasterEventCode { get; set; } 
        public string MasterEventName {get;set;}
        public string EventName {get;set;}
        public string EventCode { get; set; }
        public long EventId { get; set; }
        
        public long? EventTypeID {get;set;}
        public long OfferID {get;set;}
        public long OfferLevelID { get; set; }
        public string OfferName {get;set;}
        public bool Active {get;set;}
        public long? PropertyID {get;set;}
        public string HostName {get;set;}
        public string Description {get;set;}
        public DateTime StartDateTime {get;set;}
        public string StartTime { get; set; }
        public DateTime EndDateTime {get;set;}
        public string EndTime { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public long MasterEventID { get; set; }

        public long EventScheduleBlockID { get; set; }
        public string BlockName { get; set; }
        public int BlockCount { get; set; }
        public int Available { get; set; }
        public int RSVP { get; set; }
        public int PickedUp { get; set; }
        public int NoShow { get; set; }
        public int Cancelled { get; set; }
        public int WaitList { get; set; }
        public int OverAge { get; set; }
        public bool FieldVisibility { get; set; }


    }

    [Serializable]
    public class BlockAllocation
    {
        public long ID { get; set; }
        public long BlockAllocationID { get; set; }
        public long PlayerID { get; set; }
        public long EventScheduleBlockID { get; set; }
        public bool Blacklist { get; set; }
        public string UniversalPlayerID { get; set; }
        public long? AllocationCount { get; set; }
        public long? AllocationStatusID { get; set; }
        public DateTime? AllocationDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public int? GroupMasterID { get; set; }
    }

    [Serializable]
    public class EventScheduleWaitList
    {
        public long BlockAllocationID { get; set; }

        public long TransactionId { get; set; }
        public long PlayerID { get; set; }
        public string UniversalPlayerID { get; set; }
        public long EventScheduleBlockID { get; set; }
        public string Name { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string PhoneNumber { get; set; }
        public string TierName { get; set; }
        public string DateWaitList { get; set; }
        public string AllocationStatus { get; set; }
    
        public string GroupName { get; set; }

        public string PlayerStatus { get; set; } 
        public bool Check { get; set; }
    }

    [Serializable]
    public class EventBlockDetail
    {
        public long BlockAllocationID { get; set; }
        public long EventScheduleBlockID { get; set; }
        public long EventScheduleID { get; set; }
        public string EventName { get; set; }
        public string EventCode { get; set; }
        public DateTime ScheduleStartTime { get; set; }
        public DateTime ScheduleEndTime { get; set; }
        public string BlockName { get; set; }
        public string BlockCode { get; set; }
        public int BlockCount { get; set; }
        public int BlockOverageType { get; set; }
        public int BlockOverage { get; set; }
        public int BlockOverageCalcCount { get; set; }
        public int MaxAllowedPerPlayer { get; set; }
        public string OfferName { get; set; }
        public decimal BlockValue { get; set; }
        public decimal CostToPlayer { get; set; }
        public int BucketViewID { get; set; }
        public long TierID { get; set; }
        public string NotificationEmailAddress { get; set; }
        public int NotifyAvailableCount { get; set; }
        public DateTime? ReservationStartDateTime { get; set; }
        public DateTime? ReservationEndDateTime { get; set; }
        public string HotelRoomType { get; set; }
        public long EventTypeID { get; set; }
        public long OfferlevelID { get; set; }
        public long OfferID { get; set; }
        public int Available { get; set; }
        public string RSVP { get; set; }
        public string PickedUp { get; set; }
        public string NoShow { get; set; }
        public string Cancelled { get; set; }
        public string WaitListed { get; set; }
        public bool Active { get; set; }
        public long EventId { get; set; }
        public int AllocationCount { get; set; }
        public AllocationStatus Status { get; set; }
        public string UpdatedBy { get; set; }
    }

    public enum AllocationStatus
    {
        RSVP = 1,
        PickedUp = 2,
        NoShow = 3,
        Cancelled = 4,
        Waitlist = 5,
        Invited = 6,
        Accepted = 7,
        Declined = 8
    }
}

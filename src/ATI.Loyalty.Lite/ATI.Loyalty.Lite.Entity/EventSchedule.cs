using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.Lite.Entity
{
    public class EventSchedule
    {
        public long EventScheduleId { get; set; }
        public string Name { get; set; }
        public DateTime StartDateTime { get; set; }
        public DateTime EndDateTime { get; set; }
        public string EventType { get; set; }
        public string Property { get; set; }
        public string Code { get; set; }
        public string Status { get; set; }
        public List<EventSheduleBlock> Transactions { get; set; }
    }

    public class EventSheduleBlock
    {
        /// <summary>
        /// Gets or sets the event identifier.
        /// </summary>
        /// <value>
        /// The event identifier.
        /// </value>
        public long EventID { get; set; }
        /// <summary>
        /// Gets or sets the name of the event.
        /// </summary>
        /// <value>
        /// The name of the event.
        /// </value>
        public string EventName { get; set; }
        /// <summary>
        /// Gets or sets the block allocation identifier.
        /// </summary>
        /// <value>
        /// The block allocation identifier.
        /// </value>
        public long BlockAllocationID { get; set; }
        /// <summary>
        /// Gets or sets the allocation count.
        /// </summary>
        /// <value>
        /// The allocation count.
        /// </value>
        public int AllocationCount { get; set; }

        /// <summary>
        /// Gets or sets the available.
        /// </summary>
        /// <value>
        /// The available.
        /// </value>
        public int Available { get; set; }
        /// <summary>
        /// Gets or sets the event schedule identifier.
        /// </summary>
        /// <value>
        /// The event schedule identifier.
        /// </value>
        public long EventScheduleId { get; set; }
        /// <summary>
        /// Gets or sets the event schedule block identifier.
        /// </summary>
        /// <value>
        /// The event schedule block identifier.
        /// </value>
        public long EventScheduleBlockID { get; set; }
        /// <summary>
        /// Gets or sets the name of the block.
        /// </summary>
        /// <value>
        /// The name of the block.
        /// </value>
        public string BlockName { get; set; }

        public long TransactionId { get; set; }

        /// <summary>
        /// Gets or sets the block code.
        /// </summary>
        /// <value>
        /// The block code.
        /// </value>
        public string BlockCode { get; set; }
        /// <summary>
        /// Gets or sets the maximum allowed per player.
        /// </summary>
        /// <value>
        /// The maximum allowed per player.
        /// </value>
        public int? MaxAllowedPerPlayer { get; set; }
        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }
        /// <summary>
        /// Gets or sets the allocation status identifier.
        /// </summary>
        /// <value>
        /// The allocation status identifier.
        /// </value>
        public long AllocationStatusID { get; set; }
        /// <summary>
        /// Gets or sets the reservation start date time.
        /// </summary>
        /// <value>
        /// The reservation start date time.
        /// </value>
        public DateTime? ReservationStartDateTime { get; set; }
        /// <summary>
        /// Gets or sets the reservation end date time.
        /// </summary>
        /// <value>
        /// The reservation end date time.
        /// </value>
        public DateTime? ReservationEndDateTime { get; set; }

        /// <summary>
        /// Gets or sets the schedule start date time.
        /// </summary>
        /// <value>
        /// The schedule start date time.
        /// </value>
        public DateTime? ScheduleStartDateTime { get; set; }
        /// <summary>
        /// Gets or sets the schedule end date time.
        /// </summary>
        /// <value>
        /// The schedule end date time.
        /// </value>
        public DateTime? ScheduleEndDateTime { get; set; }
        /// <summary>
        /// Gets or sets the allocation status.
        /// </summary>
        /// <value>
        /// The allocation status.
        /// </value>
        public List<BlockAllocationStatus> AllocationStatus { get; set; }
        /// <summary>
        /// Gets or sets the updated by.
        /// </summary>
        /// <value>
        /// The updated by.
        /// </value>
        public string UpdatedBy { get; set; }
        /// <summary>
        /// Gets or sets the property identifier.
        /// </summary>
        /// <value>
        /// The property identifier.
        /// </value>
        public long PropertyId { get; set; }

        public int BucketViewID { get; set; }
        public long? OfferId { get; set; }
    }

    public class BlockAllocationStatus
    {
        public long AllocationStatusID { get; set; }
        public string AllocationStatus { get; set; }
    }

    public class GuestList
    {
        public string UniversalPlayerID { get; set; }
        public string PlayerName { get; set; }
    }

    public class EventBlockCount
    {
        public int EventBlockLimit { get; set; }
        public int BlockAllocated { get; set; }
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

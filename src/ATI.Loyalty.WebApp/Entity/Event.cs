using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Entity
{
    public class Event
    {
        public string MasterEventName { get; set; }
        public long? EventID { get; set; }
        public long? EventMasterID { get; set; }
        public string EventName { get; set; }
        public string EventDesc { get; set; }
        public string EventCode { get; set; }
        public long? EventTypeID { get; set; }
        public bool? Active { get; set; }
        public long? PropertyID { get; set; }
        public string HostName { get; set; }
        public long? OfferID { get; set; }
        public bool? IsSpecificDate { get; set; }
        public DateTime? StartDateTime { get; set; }
        public DateTime? EndDateTime { get; set; }
        public bool? IsWeekly { get; set; }
        public bool? Monday { get; set; }
        public bool? Tuesday { get; set; }
        public bool? Wednesday { get; set; }
        public bool? Thursday { get; set; }
        public bool? Friday { get; set; }
        public bool? Saturday { get; set; }
        public bool? Sunday { get; set; }
        public bool? IsMonthly { get; set; }
        public int DayOfMonth { get; set; }
        public bool? IsYearly { get; set; }
        public int? YearlyMonth { get; set; }
        public int? YearlyDay { get; set; }
        public DateTime? RecurranceStartDate { get; set; }
        public DateTime? RecurranceEndDate { get; set; }
        public int? RecurranceOccurances { get; set; }
        public string RecurranceStartTime { get; set; }
        public string RecurranceEndTime { get; set; }
        public int? RecurranceNumberOfNights { get; set; }
        public bool? AddInterval { get; set; }
        public string BlockName { get; set; }
        public int? BlockMinutes { get; set; }
        public int? BlockOccurances { get; set; }
        public int? BlockCount { get; set; }
        public char BlockOverageType { get; set; }
        public int? BlockOverageValue { get; set; }
        public long? BlockOfferID { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
        public List<EventSchedules> EventSchedules { get; set; }
        public string OfferName { get; set; }
        public int RecurranceType { get; set; }
        public long OfferlevelID { get; set; }
        public long EventOfferID { get; set; }
        public string BlockCode { get; set; }

        public bool IsScheduleChanged { get; set; }
    }
}

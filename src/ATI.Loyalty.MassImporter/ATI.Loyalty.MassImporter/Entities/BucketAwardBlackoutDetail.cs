using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.BulkUpdateUtility.Entities
{
    public class BucketAwardBlackoutDetail
    {
        public long RunID { get; set; }
        public string BlackOutName { get; set; }
        public string BucketAwardTypeName { get; set; }
        public int ScheduleType { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public TimeSpan? MondayStart { get; set; }
        public TimeSpan? MondayEnd { get; set; }
        public TimeSpan? TuesdayStart { get; set; }
        public TimeSpan? TuesdayEnd { get; set; }
        public TimeSpan? WednesdayStart { get; set; }
        public TimeSpan? WednesdayEnd { get; set; }
        public TimeSpan? ThursdayStart { get; set; }
        public TimeSpan? ThursdayEnd { get; set; }
        public TimeSpan? FridayStart { get; set; }
        public TimeSpan? FridayEnd { get; set; }
        public TimeSpan? SaturdayStart { get; set; }
        public TimeSpan? SaturdayEnd { get; set; }
        public TimeSpan? SundayStart { get; set; }
        public TimeSpan? SundayEnd { get; set; }
        public bool MondayEnabled { get; set; }
        public bool TuesdayEnabled { get; set; }
        public bool WednesdayEnabled { get; set; }
        public bool ThursdayEnabled { get; set; }
        public bool FridayEnabled { get; set; }
        public bool SaturdayEnabled { get; set; }
        public bool SundayEnabled { get; set; }
        public bool MondayAllDay { get; set; }
        public bool TuesdayAllDay { get; set; }
        public bool WednesdayAllDay { get; set; }
        public bool ThursdayAllDay { get; set; }
        public bool FridayAllDay { get; set; }
        public bool SaturdayAllDay { get; set; }
        public bool SundayAllDay { get; set; }
        public char ProcessStatus { get; set; }
        public string Comments { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreateDate { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.Lite.Entity
{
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
        public int BucketViewId { get; set; }
    }
}
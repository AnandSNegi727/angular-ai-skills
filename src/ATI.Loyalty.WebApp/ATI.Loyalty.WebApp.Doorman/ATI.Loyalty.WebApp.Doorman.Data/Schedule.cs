using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.Doorman.Data
{
    public class ScheduleObject
    {
        public long ScheduleID { set; get; }
        public long DoormanID { set; get; }
        public string Name { set; get; }
        public string Description { set; get; }
        public decimal OffPeakPrice { set; get; }
        public decimal PeakPrice { set; get; }
        public bool Monday { set; get; }
        public bool Tuesday { set; get; }
        public bool Wednesday { set; get; }
        public bool Thursday { set; get; }
        public bool Friday { set; get; }
        public bool Saturday { set; get; }
        public bool Sunday { set; get; }
        public string CreatedBy { set; get; }
        public DateTime CreatedDate { set; get; }
        public string UpdatedBy { set; get; }
        public DateTime UpdatedDate { set; get; }
        public bool Active { set; get; }
        public Int16 BucketViewID { set; get; }
        
    }
    public class ScheduleHistObject
    {
        public long ScheduleHistID { set; get; }
        public long DoormanID { set; get; }
        public string Name { set; get; }
        public string Description { set; get; }
        public decimal OffPeakPrice { set; get; }
        public decimal PeakPrice { set; get; }
        public bool Monday { set; get; }
        public bool Tuesday { set; get; }
        public bool Wednesday { set; get; }
        public bool Thursday { set; get; }
        public bool Friday { set; get; }
        public bool Saturday { set; get; }
        public bool Sunday { set; get; }
        public string CreatedBy { set; get; }
        public DateTime CreatedDate { set; get; }
        public string UpdatedBy { set; get; }
        public DateTime UpdatedDate { set; get; }
        public bool Active { set; get; }
    }
    public class OverrideScheduleObject
    {
        public long OverrideScheduleID { set; get; }
        public long DoormanID { set; get; }
        public string Name { set; get; }
        public string Description { set; get; }
        public decimal Price { set; get; }
        public DateTime StartTime { set; get; }
        public DateTime EndTime { set; get; }
        public string CreatedBy { set; get; }
        public DateTime CreatedDate { set; get; }
        public string UpdatedBy { set; get; }
        public DateTime UpdatedDate { set; get; }
        public bool Active { set; get; }
    }
    public class OverrideScheduleHistObject
    {
        public long OverrideScheduleHistID { set; get; }
        public long DoormanID { set; get; }
        public string Name { set; get; }
        public string Description { set; get; }
        public decimal Price { set; get; }
        public DateTime StartTime { set; get; }
        public DateTime EndTime { set; get; }
        public string CreatedBy { set; get; }
        public DateTime CreatedDate { set; get; }
        public string UpdatedBy { set; get; }
        public DateTime UpdatedDate { set; get; }
        public bool Active { set; get; }
    }
}

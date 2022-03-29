using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Entity
{
    public class BucketAwardBlackoutDetails
    {
        public long BlackoutDateID { set; get; }
        public string BlackoutName { get; set; }
        public long BucketAwardTypeID { get; set; }
        public long ScheduleType { set; get; }
        public DateTime? StartDate { set; get; }
        public DateTime? EndDate { set; get; }
        public DateTime? MondayStart { set; get; }
        public DateTime? MondayEnd { set; get; }
        public DateTime? TuesdayStart { set; get; }
        public DateTime? TuesdayEnd { set; get; }
        public DateTime? WednesdayStart { set; get; }
        public DateTime? WednesdayEnd { set; get; }
        public DateTime? ThursdayStart { set; get; }
        public DateTime? ThursdayEnd { set; get; }
        public DateTime? FridayStart { set; get; }
        public DateTime? FridayEnd { set; get; }
        public DateTime? SaturdayStart { set; get; }
        public DateTime? SaturdayEnd { set; get; }
        public DateTime? SundayStart { set; get; }
        public DateTime? SundayEnd { set; get; }
        public bool? MondayEnabled { set; get; }
        public bool? TuesdayEnabled { set; get; }
        public bool? WednesdayEnabled { set; get; }
        public bool? ThursdayEnabled { set; get; }
        public bool? FridayEnabled { set; get; }
        public bool? SaturdayEnabled { set; get; }
        public bool? SundayEnabled { set; get; }
        public bool? MondayAllday { set; get; }
        public bool? TuesdayAllDay { set; get; }
        public bool? WednesdayAllDay { set; get; }
        public bool? ThursdayAllDay { set; get; }
        public bool? FridayAllDay { set; get; }
        public bool? SaturdayAllDay { set; get; }
        public bool? SundayAllDay { set; get; }
        public string Active { set; get; }
        public string CreatedBy { set; get; }
        public DateTime? CreatedDate { set; get; }
        public string UpdatedBy { set; get; }
        public DateTime? UpdatedDate { set; get; }
    }

    public class BucketDetail
    {
        public long BucketID { get; set; }
        public long BucketTypeID { get; set; } 
        public string BucketType { get; set; }  
        public string BucketTypeDesc { get; set; }  
        public bool Active { get; set; }
        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public decimal MaxBalance { get; set; }  
        public decimal DailyEarningCap { get; set; }
        public bool Primary { get; set; } 
        public decimal MaxDailyRedemption { get; set; }
        public decimal MaxSingleTransRedemption { get; set; }
        public bool RedemptionByProperty { get; set; }  
        public bool EarnByProperty { get; set; }
    }
}

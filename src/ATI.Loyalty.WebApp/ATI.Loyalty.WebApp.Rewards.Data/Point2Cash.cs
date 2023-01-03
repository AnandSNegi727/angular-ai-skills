using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.Rewards.Data
{
    public class PointToCashTier
    {
        public long ID { set; get; }
        public string TierName { set; get; }
        public long TierID { set; get; }
        public decimal Basis { set; get; }
        public decimal Factor { set; get; }
        public decimal MinRedemptionTransValue { set; get; }
        public decimal MaxRedemptionTransValue { set; get; }
        public decimal MaxDailyRedemptionValue { set; get; }
        public bool Active { set; get; }
        public string UpdatedBy { set; get; }
    }

    public class PointToCashFixedSchedule
    {
        public long ID { set; get; }
        public DateTime? FromDate { set; get; }
        public DateTime ToDate { set; get; }
        public bool Active { set; get; }
        public string UpdatedBy { set; get; }
    }

    public class PointToCashRelativeSchedule
    {
        public long ID { set; get; }
        public int Expire { set; get; }
        public long ExpirePeriodTypeID { set; get; }
        public bool Active { set; get; }
        public string UpdatedBy { set; get; }
    }

    public class PointToCash
    {
        public long ID { set; get; }
        public long PointToCashScheduleTypeID { set; get; }
        public bool Active { set; get; }
        public string UpdatedBy { set; get; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.Rewards.Data.Prize
{
    public enum ExpirationType { None = 0, Fixed = 1, Rolling = 2, Until = 3, Relative = 4 }
    public class PrizeObject
    {
        public long PrizeID { set; get; }
        public string Name { set; get; }
        public string Description { set; get; }
        public long PrizeTypeID { set; get; }
        public string Disclaimer { set; get; }
        public string PrizeCode { set; get; }
        public bool Active { set; get; }
        public ExpirationType ExpirationTypeID { set; get; }
        public int Quantity { set; get; }
        public decimal Value { set; get; }
        public string CreatedBy { set; get; }
        public DateTime CreatedDate { set; get; }
        public string UpdatedBy { set; get; }
        public DateTime UpdatedDate { set; get; }

        public FixedExpirationDetail FixedExpirationDetail { set; get; }
        public UntilExpirationDetail UntilExpirationDetail { set; get; }
        public RollingExpirationDetail RollingExpirationDetail { set; get; }
        public RelativeExpirationDetail RelativeExpirationDetail { set; get; }
    }

    public class PrizeType
    {
        public long PrizeTypeID { set; get; }
        public string Name { set; get; }
        public string Description { set; get; }
        public bool Active { set; get; }
        public string CreatedBy { set; get; }
        public DateTime CreatedDate { set; get; }
        public string UpdatedBy { set; get; }
        public DateTime UpdatedDate { set; get; }
    }

    public class RelativeExpirationDetail
    {
        public long PrizeID { set; get; }
        public int FromValue { set; get; }
        public long FromPeriod { set; get; }
        public int ToValue { set; get; }
        public long ToPeriod { set; get; }
        public DateTime FromEndTime { set; get; }
        public DateTime ToEndTime { set; get; }
        public bool Active { set; get; }
        public string CreatedBy { set; get; }
        public DateTime CreatedDate { set; get; }
        public string UpdatedBy { set; get; }
        public DateTime UpdatedDate { set; get; }
    }
    public class RelativeExpirationPeriodType
    {
        public long ID { set; get; }
        public string Name { set; get; }
        public bool Active { set; get; }
        public string CreatedBy { set; get; }
        public DateTime CreatedDate { set; get; }
        public string UpdatedBy { set; get; }
        public DateTime UpdatedDate { set; get; }
    }

    public class RollingExpirationDetail
    {
        public long PrizeID { set; get; }
        public int RollingValue { set; get; }
        public long RollingPeriodType { set; get; }
        public long RollingStartType { set; get; }
        public DateTime RollingEndTime { set; get; }
        public bool Active { set; get; }
        public string CreatedBy { set; get; }
        public DateTime CreatedDate { set; get; }
        public string UpdatedBy { set; get; }
        public DateTime UpdatedDate { set; get; }
    }
    public class RollingExpirationPeriodType
    {
        public long ID { set; get; }
        public string Name { set; get; }
        public bool Active { set; get; }
        public string CreatedBy { set; get; }
        public DateTime CreatedDate { set; get; }
        public string UpdatedBy { set; get; }
        public DateTime UpdatedDate { set; get; }
    }

    public class UntilExpirationDetail
    {
        public long PrizeID { set; get; }
        public long FromStartType { set; get; }
        public DateTime UntilDate { set; get; }
        public bool Active { set; get; }
        public string CreatedBy { set; get; }
        public DateTime CreatedDate { set; get; }
        public string UpdatedBy { set; get; }
        public DateTime UpdatedDate { set; get; }
    }
    public class ExpirationStartType
    {
        public long ID { set; get; }
        public string Name { set; get; }
        public bool Active { set; get; }
        public string CreatedBy { set; get; }
        public DateTime CreatedDate { set; get; }
        public string UpdatedBy { set; get; }
        public DateTime UpdatedDate { set; get; }
    }

    public class FixedExpirationDetail
    {
        public long PrizeID { set; get; }
        public DateTime From { set; get; }
        public DateTime To { set; get; }
        public bool Active { set; get; }
        public string CreatedBy { set; get; }
        public DateTime CreatedDate { set; get; }
        public string UpdatedBy { set; get; }
        public DateTime UpdatedDate { set; get; }
    }
    public class PrizeExpirationType
    {
        public long ID { set; get; }
        public string Name { set; get; }
        public bool Active { set; get; }
        public string CreatedBy { set; get; }
        public DateTime CreatedDate { set; get; }
        public string UpdatedBy { set; get; }
        public DateTime UpdatedDate { set; get; }
    }

}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.Doorman.Data
{

    public enum ImpressFrequencyPeriodTypeID { Relative = 1, Fixed = 2 }
    public enum ImpressFrequencyTypeID { Daily = 1, Weekly = 2, Monthly = 3, Quarterly = 4, Yearly = 5 }



    public class BucketTypeObject
    {
        public long BucketTypeID { set; get; }
        public string BucketTypeName { set; get; }
        public string BucketTypeDescription { set; get; }
        public string BucketDisplayName { set; get; }
        public bool Active { set; get; }
        public long BucketID { set; get; }
        public string BucketType { set; get; }
        public string BucketTypeDesc { set; get; }
    }

    public class ImpressFrequencyPeriodType
    {
        public long ID { set; get; }
        public string Name { set; get; }
    }
    public class ImpressFrequencyType
    {
        public long ID { set; get; }
        public string Name { set; get; }
    }
    public class AdjustBaseEarningsAdjustmentType
    {
        public long ID { set; get; }
        public string Name { set; get; }
    }
    public class AdjustBaseEarningsPeriodType
    {
        public long ID { set; get; }
        public string Name { set; get; }
    }
    public class BaseEarningsMonthlyDayType
    {
        public long ID { set; get; }
        public string Name { set; get; }
    }
    public class BaseEarningsMonthlyOrderType
    {
        public long ID { set; get; }
        public string Name { set; get; }
    }
    public class ManageCarryoverMethodType
    {
        public long ID { set; get; }
        public string Name { set; get; }
    }



    public class BaseEarningsConfig
    {
        public string Description { set; get; }
        public long ID { set; get; }
        public long PropertyID { set; get; }
        public long TierID { set; get; }
        public long BucketTypeID { set; get; }
        public ImpressFrequencyPeriodTypeID ImpressFrequencyPeriodTypeID { set; get; }
        public ImpressFrequencyTypeID? ImpressFrequencyTypeID { set; get; }
        public decimal BaseEarnings { set; get; }
        public bool Active { set; get; }
        public string UpdatedBy { set; get; }

        public BaseEarningsFixedConfig BaseEarningsFixedConfig { set; get; }
        public BaseEarningsRelativeDailyConfig BaseEarningsRelativeDailyConfig { set; get; }
        public BaseEarningsRelativeWeeklyConfig BaseEarningsRelativeWeeklyConfig { set; get; }
        public BaseEarningsRelativeMonthlyConfig BaseEarningsRelativeMonthlyConfig { set; get; }
    }
    public class BaseEarningsFixedConfig
    {
        public long ID { set; get; }
        public long BaseEarningID { set; get; }
        public DateTime ImpressDateTime { set; get; }
        public bool Active { set; get; }
        public string UpdatedBy { set; get; }
    }
    public class BaseEarningsRelativeDailyConfig
    {
        public long ID { set; get; }
        public long BaseEarningConfigID { set; get; }
        public long PeriodCount { set; get; }
        public TimeSpan PeriodTime { set; get; }
        public bool Active { set; get; }
        public string UpdatedBy { set; get; }
    }
    public class BaseEarningsRelativeWeeklyConfig
    {
        public long ID { set; get; }
        public long BaseEarningConfigID { set; get; }
        public long PeriodCount { set; get; }
        public TimeSpan RunTime { set; get; }
        public bool Monday { set; get; }
        public bool Tuesday { set; get; }
        public bool Wednesday { set; get; }
        public bool Thursday { set; get; }
        public bool Friday { set; get; }
        public bool Saturday { set; get; }
        public bool Sunday { set; get; }
        public bool Active { set; get; }
        public string UpdatedBy { set; get; }
    }
    public class BaseEarningsRelativeMonthlyConfig
    {
        public long ID { set; get; }
        public long BaseEarningConfigID { set; get; }
        public long PeriodCount { set; get; }
        public TimeSpan RunTime { set; get; }
        public bool EachSelected { set; get; }
        public long EachdayNumber { set; get; }
        public long? EveryOrderTypeID { set; get; }
        public long? EveryDayTypeID { set; get; }
        public bool Active { set; get; }
        public string UpdatedBy { set; get; }
    }


    public class AdjustBaseEarningsConfig
    {
        public string Description { set; get; }
        public long ID { set; get; }
        public long PropertyID { set; get; }
        public long TierID { set; get; }
        public long UPStatusPointThreshold { set; get; }
        public long UPStatusPointPeriodCount { set; get; }
        public long UPStatusPointPeriodType { set; get; }
        public long UPChoiceCreditThreshold { set; get; }
        public long UPChoiceCreditPeriodCount { set; get; }
        public long UPChoiceCreditPeriodType { set; get; }
        public long UPAdjustmentTypeID { set; get; }
        public long UPAdjustmentAmount { set; get; }
        public bool UPCrossTierValidity { set; get; }
        public long OPStatusPointThreshold { set; get; }
        public long OPStatusPointPeriodCount { set; get; }
        public long OPStatusPointPeriodType { set; get; }
        public long OPAdjustmentTypeID { set; get; }
        public long OPAdjustmentAmount { set; get; }
        public bool OPCrossTierValidity { set; get; }
        public bool Active { set; get; }
        public string UpdatedBy { set; get; }
    }

    public class ManageCarryoverConfig
    {
        public string Description { set; get; }
        public long ID { set; get; }
        public long PropertyID { set; get; }
        public long TierID { set; get; }
        public long CarryoverMethodID { set; get; }
        public long CarryoverMethodValue { set; get; }
        public bool Active { set; get; }
        public string UpdatedBy { set; get; }
    }


}

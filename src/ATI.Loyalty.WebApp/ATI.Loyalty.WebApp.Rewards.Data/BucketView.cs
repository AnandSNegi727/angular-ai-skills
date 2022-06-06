using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.Rewards.Data
{
    public class BucketView
    {
        public long ID { set; get; }
        public long BucketTypeID { set; get; }
        public string Name { set; get; }
        public string XMLName { set; get; }
        public bool AllowExceptionViews { set; get; }
        public bool AllowAwards { set; get; }
        public bool AllowPlayPlus { get; set; }
        public bool AllowPromoBucket { set; get; }
        public bool AllowBonusBucket { get; set; }
        public bool Active { set; get; }
        public string CreatedBy { set; get; }
        public string UpdatedBy { set; get; }
        public bool AllowRewards { get; set; }
    }

    public class BucketViewTier
    {
        public long ID { set; get; }
        public string TierName { set; get; }
        public long BucketViewID { set; get; }
        public long TierID { set; get; }
        public decimal Basis { set; get; }
        public decimal Factor { set; get; }
        public decimal MinRedemptionTransValue { set; get; }
        public decimal MaxRedemptionTransValue { set; get; }
        public decimal MaxDailyRedemptionValue { set; get; }
        public bool Active { set; get; }
        public string CreatedBy { set; get; }
        public string UpdatedBy { set; get; }
    }

    public class BucketViewExceptionTier : BucketViewTier
    {
        public long BucketViewExceptionID { set; get; }
    }

    public class BucketViewException
    {
        public long ID { set; get; }
        public long BucketViewID { set; get; }
        public string Name { set; get; }
        public string Description { set; get; }
        public long ScheduleType { set; get; }
        public bool ScheduleActive { set; get; }
        public bool Active { set; get; }
        public string CreatedBy { set; get; }
        public string UpdatedBy { set; get; }
        public bool LocationActive { get; set; }
        public bool PropertyActive { get; set; }
        public bool AllowEmptySourceID { get; set; }
    }

    public enum BucketViewExceptionScheduleType
    {
        Fixed = 1
    }

    public class BucketViewExceptionFixedSchedule
    {
        public long ID { get; set; }
        public long BucketViewExceptionID { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public TimeSpan MondayStart { get; set; }
        public TimeSpan MondayEnd { get; set; }
        public TimeSpan TuesdayStart { get; set; }
        public TimeSpan TuesdayEnd { get; set; }
        public TimeSpan WednesdayStart { get; set; }
        public TimeSpan WednesdayEnd { get; set; }
        public TimeSpan ThursdayStart { get; set; }
        public TimeSpan ThursdayEnd { get; set; }
        public TimeSpan FridayStart { get; set; }
        public TimeSpan FridayEnd { get; set; }
        public TimeSpan SaturdayStart { get; set; }
        public TimeSpan SaturdayEnd { get; set; }
        public TimeSpan SundayStart { get; set; }
        public TimeSpan SundayEnd { get; set; }
        public bool Active { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }

        public bool MondayActive { get; set; }
        public bool TuesdayActive { get; set; }
        public bool WednesdayActive { get; set; }
        public bool ThursdayActive { get; set; }
        public bool FridayActive { get; set; }
        public bool SaturdayActive { get; set; }
        public bool SundayActive { get; set; }
    }

    public class BucketViewExceptionLocationType
    {
        public long ID { get; set; }
        public string Name { get; set; }
        public long PropertyID { get; set; }
    }

    public class BucketViewExceptionLocation : BucketViewExceptionLocationType
    {
        public long BucketViewExceptionID { get; set; }
        public long BucketViewExceptionLocationTypeID
        {
            get { return this.ID; }
            set { this.ID = value; }
        }
    }

    public class BucketViewExceptionPropertyType
    {
        public long ID { get; set; }
        public string Name { get; set; }
        public long PropertyID { get; set; }
    }

    public class BucketViewExceptionProperty : BucketViewExceptionPropertyType
    {
        public long BucketViewExceptionID { get; set; }
        public long BucketViewExceptionPropertyTypeID
        {
            get { return this.ID; }
            set { this.ID = value; }
        }
    }
}

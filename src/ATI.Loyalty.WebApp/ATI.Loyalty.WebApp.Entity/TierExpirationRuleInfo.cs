using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.WebApp.Entity
{
    public class TierExpirationRuleInfo
    {
        long ln_TierRuleId;
        public long TierExpirationRuleID
        {
        get{ return ln_TierRuleId;
        }
            set{
                ln_TierRuleId = value;
            }
        }
        public string ExpirationRuleName
        {
            get;
            set;
        }
        public string ExpirationRuleDesc
        {
            get;
            set;
        }
        public long ExpireMethodID
        {
            get;
            set;
        }
        public long RangeTimePeriodID
        {
            get;
            set;
        }
        public int RangeTimePeriodValue
        {
            get;
            set;
        }
        public long FrequencyTimePeriodID
        {
            get;
            set;
        }
        public int FrequencyTimePeriodValue
        {
            get;
            set;
        }
        public long ScheduleTimePeriodID
        {
            get;
            set;
        }
        public int ScheduleTimePeriodValue
        {
            get;
            set;
        }
        public int ScheduleStartTime
        {
            get;
            set;
        }
        public string ScheduleTimePeriodName 
        {
            get;
            set;
        }
        bool SkipMon = false, SkipTue = false, SkipWed = false, SkipThu = false, SkipFri = false;
        bool SkipSat = false, SkipSun = false;

        public bool SkipMonday
        { get { return SkipMon; } set { SkipMon = value; } }

        public bool SkipTuesday
        { get { return SkipTue; } set { SkipTue = value; } }

        public bool SkipWednesday
        { get { return SkipWed; } set { SkipWed = value; } }

        public bool SkipThursday
        { get { return SkipThu; } set { SkipThu = value; } }

        public bool SkipFriday
        { get { return SkipFri; } set { SkipFri = value; } }

        public bool SkipSaturday
        { get { return SkipSat; } set { SkipSat = value; } }

        public bool SkipSunday
        { get { return SkipSun; } set { SkipSun = value; } }

        bool Inactivity = false;
        public bool PlayerInactivity
        { get { return Inactivity; } set { Inactivity = value; } }

        public long PlayerInactivityPeriodID
        {
            get;
            set;
        }
        public int PlayerInactivityPeriodValue
        {
            get;
            set;
        }
        public bool Active
        {
            get;
            set;
        }
        public DateTime CreatedDate
        {
            get;
            set;
        }
        public string CreatedBy
        {
            get;
            set;
        }
        public DateTime UpdatedDate
        {
            get;
            set;
        }
        public string UpdatedBy
        {
            get;
            set;
        }
        bool ScheduleB = false, ScheduleM = false, ScheduleE = false;
        public bool ExBeginning
        {
            get { return ScheduleB; }
            set { ScheduleB = value; }
        }
        public bool ExMiddle
        {
            get { return ScheduleM; }
            set { ScheduleM = value; }
        }
        public bool ExEnd
        {
            get { return ScheduleE; }
            set { ScheduleE = value; }
        }
        public DateTime ScheduleStartDate
        {
            get;
            set;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Entity
{
    public class GiftedTierExpirationRuleEntity
    {
        public short GiftedTierExpirationRuleID { get; set; }
        public string GiftedTierExpirationRuleName { get; set; }
        public long TimePeriodID { get; set; }
        public TimeSpan ScheduleTime { get; set; }
        public short Frequency { get; set; }
        public string Value { get; set; }
        public bool IsActive { get; set; }
        public DateTimeOffset InsertedDTO { get; set; }
        public int InsertedBy { get; set; }
        public DateTimeOffset UpdatedDTO { get; set; }
        public int UpdatedBy { get; set; }
        public long MenuID { get; set; }
    }
}

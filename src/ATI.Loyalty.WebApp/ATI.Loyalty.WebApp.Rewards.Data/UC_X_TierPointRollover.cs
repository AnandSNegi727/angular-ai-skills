using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.Rewards.Data
{
    public class UC_X_TierPointRollover
    {
        public long ID { set; get; }
        public long TierID { set; get; }
        public decimal TierPointTreshold { set; get; }
        public decimal RolloverCap { set; get; }
        public bool Active { set; get; }
        public string UpdatedBy { set; get; }
    }
}

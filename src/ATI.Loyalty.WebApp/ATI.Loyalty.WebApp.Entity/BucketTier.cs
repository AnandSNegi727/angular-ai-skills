using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.WebApp.Entity
{
    [Serializable]
    public class BucketTier
    {
        public long BucketTierId { get; set; }
        public long TierId { get; set; }
        public long BucketId { get; set; }
        public string TierName { get; set; }
        public decimal DailyEarningCap { get; set; }
        public decimal MaximumBalance { get; set; }
        public decimal MaximumDailyRedemption { get; set; }
        public decimal MaximumSingleTransRedemption { get; set; }
        public decimal TierBasedEarningLimit { get; set; }
        public bool Active { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
    }
}

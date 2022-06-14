using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.Lite.Entity
{
    /// <summary>
    /// To store the Buckets AwardBalance such as Comps and CashbackPoints
    /// </summary>
    public class BucketAwardBalance
    {
        /// <summary>
        /// Comps
        /// </summary>
        public decimal Comps { get; set; }
        /// <summary>
        /// CashbackPoints
        /// </summary>
        public decimal CashbackPoints { get; set; }
        /// <summary>
        /// BucketAwardsBalance
        /// </summary>
        public decimal BucketAwardsBalance { get; set; }
    }
}

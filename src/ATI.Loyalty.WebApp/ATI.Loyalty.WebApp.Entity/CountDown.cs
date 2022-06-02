using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.WebApp.Entity
{
    public class CountDown
    {
        public long ID { set; get; }
        public string Name { set; get; }
        public string Description { set; get; }
        public decimal PointAward { set; get; }
        public decimal CoinCount { set; get; }
        public decimal? Denom { set; get; }
        public decimal? SubGameDenom { set; get; }
        public long? TierID { set; get; }
        public string GameType { set; get; }
        public string SubGameType { set; get; }
        public long? PropertyID { set; get; }
        public long SortOrder { set; get; }
        public bool Active { set; get; }
        public string UpdatedBy { set; get; }
        public long? BucketViewId { set; get; }
    }
}

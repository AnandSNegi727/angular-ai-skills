using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.WebApp.Entity
{
    public class CompTierLimit
    {
        public long ID { set; get; }

        public string TierName { set; get; }

        public long TierID { set; get; }

        public Decimal? DailyLimit { set; get; }

        public bool IsTierLimit { set; get; }

        public string CreatedBy { set; get; }

        public string UpdatedBy { set; get; }

        public bool Active { set; get; }

    }


    public class CompOutletLimit
    {
        public long ID { set; get; }

        public long OutletID { set; get; }

        public string OutletName { set; get; }

        public long OldCompOutletID { set; get; }

        public long NewCompOutletID { set; get; }

        public long PropertyID { set; get; }

        public bool IsOutletLimit { set; get; }

        public bool Active { set; get; }

        public string CreatedBy { set; get; }

        public string UpdatedBy { set; get; }

        public long? FormId { set; get; }

        public long TierID { set; get; }

        public Decimal? DailyOutTierLimit { set; get; }

        public int TotalOutletCount { get; set; }
    }

    public class CompItemLimit
    {
        public long ID { set; get; }

        public long CompItemID { set; get; }

        public string CompItemName { set; get; }

        public long OldCompItemID { set; get; }

        public long NewCompItemID { set; get; }

        public bool IsCompItemLimit { set; get; }

        public bool Active { set; get; }

        public string CreatedBy { set; get; }

        public string UpdatedBy { set; get; }

        public long? FormId { set; get; }

        public long TierID { set; get; }

        public Decimal? DailyCompItemLimit { set; get; }

        public int TotalCompItemCount { get; set; }
    }
}

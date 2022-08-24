using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATI.Loyalty.WebApp.Entity.Trips
{
    [Serializable]
    public class SingleTripHistory
    {
        public long TripNumber { get; set; }
        public long PropertyID { get; set; }
        public string Property { get; set; }
        public string PropertyCode { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public int DaysPlayed { get; set; }
        public string TheoWin { get; set; }
        public string ActualWin { get; set; }
        public string TripStatus { get; set; }
        public string TripType { get; set; }
        public decimal BucketAwardsRedeemed { get; set; }
        public string PromoAdjusted { get; set; }
        public string PromoBalanceUsed { get; set; }
        public string TierPointEarn { get; set; }
        public string OffersRedeemed { get; set; }
        public bool IsPromoAdjustedNegtve { get; set; }
        public bool IsPromoBlncdUsdNegtve { get; set; }
        public bool IsTierPntErnNegtve { get; set; }
        public bool IsOfferRedmdNegtve { get; set; }
    }

}

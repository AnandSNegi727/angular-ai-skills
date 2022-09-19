using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ATI.Loyalty.Models.BO.Config.TripConfiguration.LTDTripHistory;


namespace ATI.Loyalty.WebApp.Entity.Trips
{
    [Serializable]
    public class LifeToDateTripHistory
    {
        public int TotalTrips { get; set; }
        public int TotalProperties { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public int DaysPlayed { get; set; }
        public string TheoWin { get; set; }
        public string ActualWin { get; set; }
        public string Profitability { get; set; }
        public string ProfitabilityToolTip { get; set; }
        public string PromoAdjusted { get; set; }
        public string PromoBalanceUsed { get; set; }
        public string TierPoints { get; set; }

        public List<BucketViewDetail> TripBucketViewDetails { get; set; }

        public LifeToDateTripHistory()
        {
            TripBucketViewDetails = new List<BucketViewDetail>();
        }
    }
}

using Ati.Buckets.Models.BO.TripConfiguration.TripSummaryView;
using System;

namespace ATI.Loyalty.WebApp.Entity
{
    public class CacheTripSummaryViewConfig
    {
        public DateTime CachedTime { get; set; }
        public TripSummaryView TripSummaryView { get; set; }
    }
}

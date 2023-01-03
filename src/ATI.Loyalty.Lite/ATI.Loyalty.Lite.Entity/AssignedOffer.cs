using System;

namespace ATI.Loyalty.Lite.Entity
{
    public class AssignedOffer
    {
        public bool AutoRedeem { get; set; }

        public string PlayerName { get; set; }

        public string UniversalPlayerID { get; set; }

        public string OfferName { get; set; }

        public DateTime? AvailableStartDate { get; set; }

        public string ResponseMessage { get; set; }

        public bool PartialRedeem { get; set; }

        public long PlayerOfferID { get; set; }

        public decimal OfferValue { get; set; }

        public long OfferMasterId { get; set; }

        public string OfferType { get; set; }
    }
}

using System;

namespace Entity
{
    public class OfferDisclaimer
    {
        public long OfferDisclaimerId { get; set; }
        public string OfferDisclaimerName { get; set; }
        public long OfferTypeId { get; set; }
        public long OfferSubTypeId { get; set; }
        public string OfferSubType { get; set; }
        public string OfferDisclaimerText { get; set; }
        public string PropertyGroupIds { get; set; }
        public string PropertyIds { get; set; }
        public bool? Active { get; set; }
        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
        public string UpdatedBy { get; set; }
    }
}

using System;

namespace ATI.Loyalty.OfferImport.Entities
{
    public class OfferBlackout
    {
        public long Id { get; set; }

        public long? RunId { get; set; }

        public long? TransactionId { get; set; }

        public long OfferMasterId { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? StartTime { get; set; }

        public DateTime? EndDate { get; set; }

        public DateTime? EndTime { get; set; }

        public bool? Active { get; set; }

        public string CreatedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string UpdatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }

        public char ProcessStatus { get; set; }

        public string AssociatedOffers { get; set; }

        public DateTime? ProcessStatusDate { get; set; }

        public string Comments { get; set; }

        public string BlackoutName { get; set; }

        public string BlackoutType { get; set; }

        public string Status { get; set; }

        public int RowNo { get; set; }
    }
}

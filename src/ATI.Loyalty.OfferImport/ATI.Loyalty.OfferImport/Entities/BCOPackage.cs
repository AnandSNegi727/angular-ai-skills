using System;

namespace ATI.Loyalty.OfferImport.Entities
{
    public class BcoPackage
    {
        public long Id { get; set; }

        public long? RunId { get; set; }

        public long? TransactionId { get; set; }

        public long? ExternalPackageId { get; set; }

        public long CampaignId { get; set; }

        public string Name { get; set; }

        public long? BcoPackageId { get; set; }

        public string Description { get; set; }

        public string Disclaimer { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public DateTime? DisplayStartDate { get; set; }

        public DateTime? DisplayEndDate { get; set; }

        public string FriendlyDate { get; set; }

        public string AssociatedCampaigns { get; set; }

        public string ProcessStatus { get; set; }

        public DateTime? ProcessStatusDate { get; set; }

        public string Comments { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string CreatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }

        public string UpdatedBy { get; set; }

        public bool? Active { get; set; }
    }
}

using System;

namespace ATI.Loyalty.OfferImport.Entities
{
    public class Campaign
    {
        public long RunId { get; set; }
        public char ProcessStatus { get; set; }
        public DateTime ProcessStatusDate { get; set; }
        public long? CampaignID { get; set; }
        public string CampaignCode { get; set; }
        public string CampaignName { get; set; }
        public string CampaignStatus { get; set; }
        public string ProgramType { get; set; }
        public string ProgramSubType { get; set; }
        public DateTime CampaignStartDate { get; set; }
        public DateTime CampaignEndDate { get; set; }
        public long? VisibleBeforeDays { get; set; }
        public string ReminderType { get; set; }
        public string DistributionChannel { get; set; }
        public Double? BudgetAllocated { get; set; }
        public Double? EstimatedRevenue { get; set; }
        public Double? OverheadPerDay { get; set; }
        public Double? PrintPerPiece { get; set; }
        public Double? PostagePerPiece { get; set; }
        public decimal? GamingTaxRate { get; set; }
        public Double? MiscellaneousCosts { get; set; }
        public string Notes { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int RowNo { get; set; }
    }

}

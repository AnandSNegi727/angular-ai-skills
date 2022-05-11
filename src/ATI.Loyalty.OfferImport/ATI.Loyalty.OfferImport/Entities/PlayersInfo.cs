using System;

namespace ATI.Loyalty.OfferImport.Entities
{
   public class PlayersInfo
    {
        public int Id { get; set; }

        public long? RunId { get; set; }

        public string ProcessStatus { get; set; }

        public DateTime? ProcessStatusDate { get; set; }

        public long? TransactionId { get; set; }

        public string Comments { get; set; }

        public string Segment { get; set; }

        public string CasinoNumber { get; set; }

        public string CreatedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string UpdatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }

        public string Campaign { get; set; }
        public long? CampaignID { get; set; }
        public int RowNo { get; set; }
        public long PropertyID { get; set; }
    }
}

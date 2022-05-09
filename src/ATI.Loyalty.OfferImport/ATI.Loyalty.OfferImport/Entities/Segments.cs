using System;

namespace ATI.Loyalty.OfferImport.Entities
{
    public class Segments
    {
        public long RunId { get; set; }
        public char ProcessStatus { get; set; }
        public DateTime ProcessStatusDate { get; set; }
        public string SegmentName { get; set; }
        public string AssociatedCampaign { get; set; }
        public char Active { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public int RowNo { get; set; }
    }
}

using System;
using System.Net.Sockets;

namespace ATI.Loyalty.BulkUpdateUtility.Entities
{
    public class BucketAwardType
    {
        public long RunId { get; set; }
        public string Name { get; set; }
        public string BucketView { get; set; }
        public string CorpProp { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal Amount { get; set; }
        public string ProcessStatus { get; set; }
        public DateTime ProcessStatusDate { get; set; }
        public string Comments { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsKiosk { get; set; }
        public bool IsPrivate { get; set; }
    }
}

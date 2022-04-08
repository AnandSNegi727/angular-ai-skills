using Dapper.Plumbing;
using System;

namespace Ati.BulkUpdateUtility.Entities
{
    public class BucketAdjustment
    {
        public long RunId { get; set; }
        public string UniversalPlayerId { get; set; }
        public double AdjustedAmount { get; set; }
        public DateTime TransactionDate { get; set; }
        [Column("PropertyID")]
        public string CorpProp { get; set; }
        public string ProcessStatus { get; set; }
        public DateTime ProcessStatusDate { get; set; }
        public string Comments { get; set; }
        public string BucketView { get; set; }
        public string Bucket { get; set; }
        public bool IsFreePlay { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public bool? IsUniversal { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; } 
    }
}

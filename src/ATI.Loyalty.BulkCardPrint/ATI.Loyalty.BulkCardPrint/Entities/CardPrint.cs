using System;

namespace BulkCardPrintCardPrint.Entities
{
    public class CardPrint
    {
        public long CardBatchRunId { get; set; }
        public long CardPrintId { get; set; }
        public long PlayerId { get; set; }
        public long PropertyId { get; set; }
        public string PropertyName { get; set; }
        public string BatchName { get; set; }
        public int PrintQty { get; set; }
        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public long CardBatchId { get; set; }
        public DateTime LastPrintDate { get; set; }
        public long LastPrintBatchId { get; set; }
        public bool IsReprint { get; set; }
        public bool IsReissue { get; set; }
        public long OriginalCardPrintId { get; set; }
        public string IssuedUniversalPlayerId { get; set; }
        public bool IsSelected { get; set; }
    }
}

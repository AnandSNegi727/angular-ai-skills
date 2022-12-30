namespace BulkCardPrintCardPrint.Entities
{
    public class CardBatch
    {
        public long CardBatchID { get; set; }
        public long CardBatchRunID { get; set; }
        public int CardCount { get; set; }
        public int CardsPrinted { get; set; }
        public string PrinterName { get; set; }
        public string Status { get; set; }
        public bool Reprint { get; set; }
    }
}

using System;

namespace BulkCardPrintCardPrint.Entities
{
    public class CardBatchRun
    {
        public long CardBatchRunId { get; set; }
        public long PropertyId { get; set; }
        public string PropertyName { get; set; }
        public int CardCount { get; set; }
        public int? CardsPrinted { get; set; }
        public int? LastCardIdPrinted { get; set; }
        public int? LastCardIdInRun { get; set; }
        public string Status { get; set; }
        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public long? TierId { get; set; }
        public long? EmbosserId { get; set; }
        public int? SpoolCount { get; set; }
        public string BatchName { get; set; }
        public string TempFirstName { get; set; }
        public string TempLastName { get; set; }
        public string TempAddress { get; set; }
        public string TempCity { get; set; }
        public string TempState { get; set; }
        public string TempZipCode { get; set; }
        public DateTime? TempDOB { get; set; }

        public string FormatttedDob
        {
            get { return Convert.ToDateTime(TempDOB).ToShortDateString(); }            
        }
    }
}

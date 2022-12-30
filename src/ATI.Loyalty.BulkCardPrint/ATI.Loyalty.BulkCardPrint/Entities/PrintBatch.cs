using System;
using BulkCardPrintCardPrint.Utility;
using BulkCardPrintCardPrint.Enum;

namespace BulkCardPrintCardPrint.Entities
{
    public class PrintBatch
    {
        //Batch Info        
        public long BatchId { get; set; }
                
        public string BatchName { get; set; }
      
        public int NumberOfCards { get; set; }
        
        public long PropertyId { get; set; }

        //Temporary Account Info        
        public ConfigInfo ConfigInfo { get; set; }
        
        public long PlayerId { get; set; }

        //Batch State        
        public int NumberComplete { get; set; }

        public double Progress { get { return ((double)NumberComplete / (double)NumberOfCards) * 100.0; } } //Progress in percent 0-100.0

        public bool IsReprint { get; set; }
        public bool IsNewBatch { get; set; }
        
        public BatchStage BatchStage { get; set; }
        public string BatchStageName { get { return System.Enum.GetName(typeof(BatchStage), BatchStage); } }

        public TimeSpan TimeRemaining { get; set; }

        public string PrintTemplate { get; set; }
    }
}


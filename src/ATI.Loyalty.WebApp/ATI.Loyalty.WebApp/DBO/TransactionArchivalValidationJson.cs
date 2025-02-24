using System;

namespace ATI.Loyalty.WebApp.DBO
{
    public class TransactionArchivalValidationJson
    {
        public int TransactionalArchivalDays { get; set; }
        public string TimePeriodName { get; set; }
        public string ArchivalDeletionBatchRunningStatus { get; set; }
        public short InactivityPeriod { get; set; }
        public long DeletionBatchSize { get; set; }
        public long EligibleUsageBatchSize { get; set; }
        public string ExcludedStartTime { get; set; }
        public string ExcludedEndTime { get; set; }

    }
}
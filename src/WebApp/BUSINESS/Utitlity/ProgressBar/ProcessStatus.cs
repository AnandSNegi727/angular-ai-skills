using System;

namespace BUSINESS.Utitlity.ProgressBar
{
    public class ProcessStatus
    {
        public DateTime StartTime { get; set; }

        public DateTime EndTime { get; set; }

        public int TotalCount { get; set; }

        public int ProcessedCount { get; set; } = 0;
    }
}
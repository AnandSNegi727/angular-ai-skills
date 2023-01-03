using System;

namespace ATI.Loyalty.OfferImport.Entities
{
    public class OnboardingRun
    {
        public long RunId { get; set; }

        public string StrRunId { get;set;}

        public string FileName { get; set; }

        public long UpdateType { get; set; }

        public bool Active { get; set; }

        public bool UploadStatus { get; set; }

        public bool ProcessStatus { get; set; }

        public bool PushStatus { get; set; }
    }

    public class Progress
    {
        public int TotalCount { get; set; }        
        public int OpenCount { get; set; }
        public int ProcessedCount { get; set; }        
        public int ErrorCount { get; set; }
    }
}

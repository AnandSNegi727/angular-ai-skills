using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ATI.Loyalty.BulkUpdateUtility.Entities
{
    public class OnboardingRun
    {
        public long RunID { get; set; }

        public string FileName { get; set; }

        public long UpdateType { get; set; }

        public bool Active { get; set; }
         
        public bool UploadStatus { get; set; }

        public bool ProcessStatus { get; set; }

        public bool PushStatus { get; set; }
    }
}

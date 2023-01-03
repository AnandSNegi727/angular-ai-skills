using System;
using System.Collections.Generic;

namespace ATI.Loyalty.BulkUpdateUtility.Interfaces
{
    public interface IUploader
    {
        void BeginUpload(string fileName);
        void ShowOldUpdate(long runId, string fileName);

        event EventHandler RunCreated;
        event ProgressEventHandler ProgressUpdate;
        event EventHandler UploadComplete;
        event EventHandler UploadError;

        long RunID { get; }
        string ErrorString { get; }

        List<long> UploadIdList { get; }
        int SkippedCounts { get; set; }
    }
}

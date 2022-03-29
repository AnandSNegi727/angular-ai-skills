using System;
using System.Collections.Generic;

namespace HALo.BulkUpdateUtility.Interfaces
{
    public interface IHALoProcessor
    {
        void BeginProcess(long runId, List<long> uploadIdList, UpdateTypes uploadType, bool isNewBatch, bool isReprocess, bool isRetransmit);

        event ProgressEventHandler ProgressUpdate;
        event EventHandler ProcessComplete;
        event EventHandler ProcessError;
        event UpdateEventHandler RecordUpdate;

        long RunID { get; }
        string ErrorString { get; }
        UpdateTypes UploadType { get; set; }
        int SkippedCounts { get; set; }
        bool IsNewBatch { get; set; }
        bool IsReProcess { get; set; }
        bool IsReTransmit { get; set; }
    }
}

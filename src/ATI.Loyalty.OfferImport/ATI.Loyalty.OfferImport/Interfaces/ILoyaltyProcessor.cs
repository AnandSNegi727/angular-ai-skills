using ATI.Loyalty.OfferImport.Entities;
using System;
using System.Collections.Generic;

namespace ATI.Loyalty.OfferImport.Interfaces
{
    public interface ILoyaltyProcessor
    {
        void BeginProcess(long runId, List<long> uploadIdList, string uploadType);

        event ProgressEventHandler ProgressUpdate;
        event EventHandler ProcessComplete;
        event EventHandler ProcessError;
        event UpdateEventHandler RecordUpdate;

        long RunId { get; }
        string ErrorString { get; }
        string UploadType { get; set; }
    }
}

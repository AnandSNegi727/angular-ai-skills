using OfferUploadUtility.Entities;
using System;
using System.Collections.Generic;

namespace OfferUploadUtility.Interfaces
{
    public interface IHALoProcessor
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

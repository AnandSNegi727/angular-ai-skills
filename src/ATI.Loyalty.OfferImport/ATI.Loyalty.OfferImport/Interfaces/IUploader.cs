using System;
using System.Collections.Generic;
using System.Data;

namespace ATI.Loyalty.OfferImport.Interfaces
{
    public interface IUploader
    {
        void ValidateUpload(DataTable dt);
        void BeginUpload(DataTable dt);
        void ShowOldUpdate(long runId, DataTable dt);

        event EventHandler RunCreated;
        event ProgressEventHandler ProgressUpdate;
        event EventHandler UploadComplete;
        event EventHandler UploadError;

        string ErrorString { get; }

        List<long> UploadIdList { get; }
    }
}

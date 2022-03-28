using System;
using System.Web;

namespace BUSINESS.Utitlity.ProgressBar
{
    public interface IProgressBar
    {

        void UploadFileContent(Guid guid, int contentLength);
        
        Int64 StartProcess(Guid guid, string filePath, string fileName = "");

        void StartReProcess(Guid guid, long uploadId,string source, long propertyId, string user, string authorizerId, bool dapOverride = false);

        ProcessStatus GetProcessPercentage(Guid guid);

        void ProcessComplete(Guid guid);
    }
}
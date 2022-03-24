using System;
using System.Collections.Generic;
using System.Threading;
using BUSINESS.DAL;
using Entity;

namespace BUSINESS.Utitlity.ProgressBar
{
    public class ProgressBar : IProgressBar
    {
        readonly UploadAssignmentDAL _uploadAssignmentDal = new UploadAssignmentDAL();

        public void UploadFileContent(Guid guid, int contentLength)
        {
            ProcessManager.Process_Start<ProcessStatus>(guid, contentLength);

            for (int i = 0; i < contentLength; ++i)
            {
                Thread.Sleep(50);
                ProcessManager.Process_Update<ProcessStatus>(guid);
            }
        }

        public long StartProcess(Guid guid, string filePath, string fileName = "")
        {
            long uploadId = _uploadAssignmentDal.InsertHostFileUpload(filePath, fileName);
            return uploadId;
        }

        public void StartReProcess(Guid guid, long uploadId, string source, long propertyId, string user,
            string authorizerId,
            bool dapOverride = false)
        {
            _uploadAssignmentDal.InitializeHostFileUploadReprocess(uploadId);
            List<HostFileUploadEntity> list = _uploadAssignmentDal.GetHostFileUploadById(uploadId);

            int totalCount = (int)(Math.Floor(Convert.ToDecimal(list[0].TotalRecords / 1000))) + 1;
            ProcessManager.Process_Start<ProcessStatus>(guid, totalCount);

            for (int i = 0; i < totalCount; ++i)
            {
                Thread.Sleep(50);
               
                do
                {                   
                    _uploadAssignmentDal.HostFileUploadProcess(uploadId, 1000,source, propertyId, user, authorizerId, dapOverride);
                } while (_uploadAssignmentDal.GetInCompleteHostFileUploadDetail(uploadId) != 0);
                ProcessManager.Process_Update<ProcessStatus>(guid);
            }
        }

        public ProcessStatus GetProcessPercentage(Guid guid)
        {
            var processStatus = ProcessManager.GetPercentage<ProcessStatus>(guid);
            return processStatus;
        }

        public void ProcessComplete(Guid guid)
        {
            ProcessManager.Process_Complete(guid);
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ATI.Loyalty.WebApp.Business;
using BUSINESS.DAL;
using Entity;

namespace BUSINESS.Utitlity.ProgressBar
{
    public class ProgressBar : IProgressBar
    {
        public const string HostUploadRecordsCount = "HostUploadRecordsCount";
        readonly UploadAssignmentDAL _uploadAssignmentDal = new UploadAssignmentDAL();
        readonly ConfigDetailsManager _configDetailsManager = new ConfigDetailsManager();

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
            var batchSize = _configDetailsManager.GetBatchSize(HostUploadRecordsCount);
            int totalCount = (int)(Math.Floor(Convert.ToDecimal(list[0].TotalRecords / batchSize))) + 1;
            ProcessManager.Process_Start<ProcessStatus>(guid, totalCount);

            Task.Run(async () =>
            {
                for (int i = 0; i < totalCount; ++i)
                {
                    await Task.Run(()=> _uploadAssignmentDal.HostFileUploadProcess(uploadId, batchSize, source, propertyId, user, authorizerId, dapOverride));
                    ProcessManager.Process_Update<ProcessStatus>(guid);
                }
            });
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
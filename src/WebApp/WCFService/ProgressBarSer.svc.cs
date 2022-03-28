using System;
using System.Collections.Generic;
using System.Threading;
using BUSINESS.DAL;
using Entity;
using ProcessStatus = WCFService.Model.ProcessStatus;

namespace WCFService
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="WCFService.IProgressBarSer" />
    public class ProgressBarSer : IProgressBarSer
    {
        /// <summary>
        /// The upload assignment dal
        /// </summary>
        readonly UploadAssignmentDAL _uploadAssignmentDAL = new UploadAssignmentDAL();

        /// <summary>
        /// Uploadfiles the content.
        /// </summary>
        /// <param name="guid">The unique identifier.</param>
        /// <param name="ContentLength">Length of the content.</param>
        public void UploadfileContent(Guid guid, int ContentLength)
        {
            ProcessManager.Process_Start<ProcessStatus>(guid, ContentLength);

            for (int i = 0; i < ContentLength; ++i)
            {
                Thread.Sleep(50);
                ProcessManager.Process_Update<ProcessStatus>(guid);
            }
        }

        /// <summary>
        /// Starts the re process.
        /// </summary>
        /// <param name="guid">The unique identifier.</param>
        /// <param name="UploadId">The upload identifier.</param>
        /// <param name="source">The source.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="user">The user.</param>
        /// <param name="authorizerid">The authorizerid.</param>
        public void StartReProcess(Guid guid, Int64 UploadId,string source, long propertyId, string user,string authorizerid, bool dapOverride = false)
        {
            _uploadAssignmentDAL.InitializeHostFileUploadReprocess(UploadId);
            List<HostFileUploadEntity> list = _uploadAssignmentDAL.GetHostFileUploadById(UploadId);

            int totalCount = (int)(Math.Floor(Convert.ToDecimal(list[0].TotalRecords / 1000))) + 1;
            ProcessManager.Process_Start<ProcessStatus>(guid, totalCount);

            for (int i = 0; i < totalCount; ++i)
            {
                Thread.Sleep(50);
               
                do
                {                   
                    _uploadAssignmentDAL.HostFileUploadProcess(UploadId, 1000,source, propertyId, user,authorizerid, dapOverride);
                } while (_uploadAssignmentDAL.GetInCompleteHostFileUploadDetail(UploadId) != 0);
                ProcessManager.Process_Update<ProcessStatus>(guid);
            }
        }

        /// <summary>
        /// Starts the process.
        /// </summary>
        /// <param name="guid">The unique identifier.</param>
        /// <param name="filePath">The file path.</param>
        /// <param name="fileName">Name of the file.</param>
        /// <returns></returns>
        public Int64 StartProcess(Guid guid, string filePath, string fileName = "")
        {
            Int64 UploadID = _uploadAssignmentDAL.InsertHostFileUpload(filePath, fileName);
            return UploadID;
        }

        /// <summary>
        /// Gets the process precentage.
        /// </summary>
        /// <param name="guid">The unique identifier.</param>
        /// <returns></returns>
        public ProcessStatus GetProcessPrecentage(Guid guid)
        {
            ProcessStatus processStatus = ProcessManager.GetPercentage<ProcessStatus>(guid);
            return processStatus;
        }

        /// <summary>
        /// Processes the complete.
        /// </summary>
        /// <param name="guid">The unique identifier.</param>
        public void ProcessComplete(Guid guid)
        {
            ProcessManager.Process_Complete(guid);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public static class ProcessManager
    {
        /// <summary>
        /// The system lock
        /// </summary>
        private static object sysLock = new object();

        /// <summary>
        /// The process list
        /// </summary>
        private static Dictionary<Guid, ProcessStatus> ProcessList = new Dictionary<Guid, ProcessStatus>();

        /// <summary>
        /// Gets the percentage.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="guid">The unique identifier.</param>
        /// <returns></returns>
        public static T GetPercentage<T>(Guid guid) where T : ProcessStatus
        {
            T temp = null;
            if (ProcessList.ContainsKey(guid))
            {
                temp = (T)ProcessList[guid];
            }
            return temp;
        }

        /// <summary>
        /// Processes the start.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="guid">The unique identifier.</param>
        /// <param name="totalCount">The total count.</param>
        public static void Process_Start<T>(Guid guid, int totalCount) where T : ProcessStatus
        {
            T processStatus = Activator.CreateInstance<T>();
            lock (sysLock)
            {
                if (ProcessList.ContainsKey(guid))
                {
                    ProcessList.Remove(guid);
                }
                processStatus.StartTime = DateTime.Now;
                processStatus.TotalCount = totalCount;
                ProcessList[guid] = processStatus;
            }
        }

        /// <summary>
        /// Processes the update.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="guid">The unique identifier.</param>
        /// <param name="action">The action.</param>
        public static void Process_Update<T>(Guid guid, Action<T> action = null) where T : ProcessStatus
        {
            lock (sysLock)
            {
                if (ProcessList.ContainsKey(guid))
                {
                    ((T)ProcessList[guid]).ProcessedCount++;
                    if (action != null)
                    {
                        action(((T)ProcessList[guid]));
                    }
                }
            }
        }

        /// <summary>
        /// Processes the complete.
        /// </summary>
        /// <param name="guid">The unique identifier.</param>
        public static void Process_Complete(Guid guid)
        {
            lock (sysLock)
            {
                if (ProcessList.ContainsKey(guid))
                {
                    ProcessList.Remove(guid);
                }
            }
        }
    }
}

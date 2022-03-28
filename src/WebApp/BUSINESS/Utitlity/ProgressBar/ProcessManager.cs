using System;
using System.Collections.Generic;

namespace BUSINESS.Utitlity.ProgressBar
{
    public static class ProcessManager
    {
        private static object sysLock = new object();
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
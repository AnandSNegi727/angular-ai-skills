using System;
using System.Reflection;
using System.Threading;
using System.Timers;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.BulkUpdateUtility.DAL;
using ATI.Loyalty.BulkUpdateUtility.Interfaces;
using MassImporter = ATI.Loyalty.MassImporter;

namespace ATI.Loyalty.BulkUpdateUtility.CMSProcessor
{
    class CMSProcessor
    {
        public void BeginProcess(long runId, string updateType)
        {
            RunID = runId;
            UpdateType = updateType;
            //Mark Initial Progress Update
            UpdateProgress(0, 0, 0, 0, 0);

            StartTimer();
        }

        public event ProgressEventHandler ProgressUpdate;
        public event EventHandler ProcessComplete;
        public event EventHandler ProcessError;

        public long RunID { get; set; }

        public string UpdateType { get; set; }
        public string ErrorString { get; set; }

        protected void RaiseProgressUpdate(object sender, ProgressEventArgs args)
        {
            if (ProgressUpdate != null)
            {
                ProgressUpdate(sender, args);
            }
        }

        protected void UpdateProgress(int itemsOpen, int itemsProcessed, int itemsTransmitted, int itemsError, int totalItems)
        {
            ProgressEventArgs progress = new ProgressEventArgs();
            progress.TotalCount = totalItems;
            progress.OpenCount = itemsOpen;
            progress.ProcessedCount = itemsProcessed;
            progress.TransmittedCount = itemsTransmitted;
            progress.ErrorCount = itemsError;
            RaiseProgressUpdate(this, progress);
        }

        protected void RaiseProcessComplete(object sender, EventArgs args)
        {
            if (ProcessComplete != null)
            {
                StopTimer();
                ProcessComplete(sender, args);
            }
        }

        protected void RaiseProcessError(object sender, EventArgs args)
        {
            if (ProcessError != null)
            {
                StopTimer();
                ProcessError(sender, args);
            }
        }

        private void PollCMSProgress()
        {
            if (_complete)
            {
                StopTimer();
                return;
            }

            int openCount = 0;
            int processedCount = 0;
            int transmittedCount = 0;
            int errorCount = 0;
            int totalCount = 0;

            //bool result = PollProgress(out progress);
            bool result = BulkUpdateDAL.GetBatchOutboundProgress(RunID, out openCount, out processedCount, out transmittedCount, out errorCount, out totalCount);
            if (!result)
            {
                LoggingManager.WriteWarning($"In {MethodBase.GetCurrentMethod().Name} method for Batch ID: {RunID}, Sleeping for 1 second as couldn't fetch CMS Progress status.");
                Thread.Sleep(1000);
                return;
            }

            UpdateProgress(openCount, processedCount, transmittedCount, errorCount, totalCount);

            //If total Error and Processed count is equal total then all open items have been handled at some point.
            if (processedCount + errorCount >= totalCount && !_complete)
            {
                _complete = true;
                RaiseProcessComplete(this, new EventArgs());
            }
        }

        void pollTimer_Elapsed(object sender, ElapsedEventArgs e)
        {
            PollCMSProgress();
        }

        void StartTimer()
        {
            StopTimer();
            if (_pollTimer == null)
            {
                var settings = new MassImporter.Properties.Settings();
                _pollTimer = new System.Timers.Timer(settings.ProgressPollTimer);
                _pollTimer.AutoReset = true;
                _pollTimer.Elapsed += new ElapsedEventHandler(pollTimer_Elapsed);

                _pollTimer.Start();
            }
        }

        void StopTimer()
        {
            if (_pollTimer != null)
            {
                _pollTimer.Stop();
                _pollTimer.Elapsed -= pollTimer_Elapsed;
                _pollTimer.Dispose();
                _pollTimer = null;
            }
        }

        private bool _complete = false;
        private static System.Timers.Timer _pollTimer = null;
    }
}

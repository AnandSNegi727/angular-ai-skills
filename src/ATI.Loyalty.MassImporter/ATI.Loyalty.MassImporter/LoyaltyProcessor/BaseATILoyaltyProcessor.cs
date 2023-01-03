using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Timers;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.BulkUpdateUtility.Interfaces;
using MassImporter = ATI.Loyalty.MassImporter;

namespace ATI.Loyalty.BulkUpdateUtility.ATILoyaltyProcessor
{
    public abstract class BaseATILoyaltyProcessor : IATILoyaltyProcessor
    {
        List<long> _uploadIdList = null;
        int _index = 0;
        public int SkippedCounts { get; set; }
        public bool IsNewBatch { get; set; }
        public bool IsReProcess { get; set; }
        public bool IsReTransmit { get; set; }

        public void BeginProcess(long runId, List<long> uploadIdList, UpdateTypes uploadType, bool isNewBatch, bool isReprocess,bool isRetransmit )
        {
            _uploadIdList = uploadIdList;
            RunID = runId;
            UploadType = uploadType;
            IsNewBatch = isNewBatch;
            IsReProcess = isReprocess;
            IsReTransmit = isRetransmit;
            _index = 0;
            _complete = false;

            if (uploadType == UpdateTypes.AwardType
                || uploadType == UpdateTypes.PlayerAward
                || uploadType == UpdateTypes.BucketAdjustment
                || uploadType == UpdateTypes.Tier
                || uploadType == UpdateTypes.PlayerComps
                || uploadType == UpdateTypes.BucketAwardBlackout
                || uploadType == UpdateTypes.BucketAwardExcludedTimePeriod)
            {
                _processThread = new Thread(() => ProcessATILoyalty(RunID));
            }
            else
            {
                _processThread = new Thread(ProcessATILoyalty);
            }
            //Start Thread and Polling Timer
            _processThread.Start();

            //Mark Initial Progress Update
            UpdateProgress(0, 0, 0, _uploadIdList.Count, 0, 0, 0);

            //since now we process below update types in bulk and update the status at the end. 
            //Thus poll progress makes no sense thus skipping poll.
            if (!(uploadType == UpdateTypes.AwardType
                || uploadType == UpdateTypes.PlayerAward
                || uploadType == UpdateTypes.BucketAdjustment
                || uploadType == UpdateTypes.Tier
                || uploadType == UpdateTypes.PlayerComps
                || uploadType == UpdateTypes.BucketAwardBlackout
                || uploadType == UpdateTypes.BucketAwardExcludedTimePeriod))
            {
                StartTimer();
            }
        }

        public event ProgressEventHandler ProgressUpdate;
        public event EventHandler ProcessComplete;
        public event EventHandler ProcessError;
        public event UpdateEventHandler RecordUpdate;

        public long RunID { get; set; }
        public string ErrorString { get; set; }
        public UpdateTypes UploadType { get; set; }

        protected abstract bool UpdateRecord(long recordId);
        protected abstract bool PollProgress(out ProgressEventArgs progress);

        protected void RaiseProgressUpdate(object sender, ProgressEventArgs args)
        {
            if (ProgressUpdate != null)
            {
                ProgressUpdate(sender, args);
            }
        }

        protected void UpdateProgress(int itemsOpen, int itemsProcessed, int itemsError, int totalItems, int transmittedItems, int errorInPropertyItems, int validatedItems)
        {
            ProgressEventArgs progress = new ProgressEventArgs();
            progress.TotalCount = totalItems;
            progress.OpenCount = itemsOpen;
            progress.ProcessedCount = itemsProcessed;
            progress.ErrorCount = itemsError;
            progress.ErrorInPropertyCount = errorInPropertyItems;
            progress.TransmittedCount = transmittedItems;
            progress.ValidatedCount = validatedItems;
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

        protected void RaiseRecordUpdate(object sender, UpdateEventArgs args)
        {
            if (RecordUpdate != null)
            {
                RecordUpdate(sender, args);
            }
        }

        /// <summary>Processes the ATI Loyalty.</summary>
        private void ProcessATILoyalty()
        {
            while (_index < _uploadIdList.Count)
            {
                bool result = UpdateRecord(_uploadIdList[_index]);
                if (!result)
                {
                    ErrorString = "Error Processing Record - " + _uploadIdList[_index];
                    RaiseProcessError(this, new EventArgs());
                    return;
                }
                _index++;
                RaiseRecordUpdate(this, new UpdateEventArgs() { ProcessedCount = _index - SkippedCounts, TotalCount = _uploadIdList.Count() });
            }

            //If end is reached stop the timer.
            if (!_complete)
            {
                StopTimer();

                //Force Timer Update.
                PollATILoyaltyProgress();

                if (!_complete)
                {
                    //Continue to run until all items finished.
                    StartTimer();
                }
            }
        }

        /// <summary>
        /// Processes the ATI Loyalty.
        /// </summary>
        /// <param name="runId">The run identifier.</param>
        private void ProcessATILoyalty(long runId)
        {
            bool result = UpdateRecord(runId);
            if (!result)
            {
                //ErrorString = "Error Processing Records" + _uploadIdList[_index];
                ErrorString = "Error Processing Records of BatchId - " + runId;
                RaiseProcessError(this, new EventArgs());
                return;
            }
            RaiseRecordUpdate(this, new UpdateEventArgs() { ProcessedCount = _uploadIdList.Count(), TotalCount = _uploadIdList.Count() });

            //If end is reached stop the timer.
            if (!_complete)
            {
                StopTimer();

                //Force Timer Update.
                PollATILoyaltyProgress();

                if (!_complete)
                {
                    //Continue to run until all items finished.
                    StartTimer();
                }
            }
        }

        /// <summary>Polls the ha lo progress.</summary>
        private void PollATILoyaltyProgress()
        {
            if (_complete)
            {
                StopTimer();
                return;
            }

            ProgressEventArgs progress = null;

            bool result = PollProgress(out progress);
            UpdateProgress(progress.OpenCount, progress.ProcessedCount, progress.ErrorCount, progress.TotalCount, progress.TransmittedCount, progress.ErrorInPropertyCount, progress.ValidatedCount);
            if (!result)
            {
                LoggingManager.WriteWarning($"In {MethodBase.GetCurrentMethod().Name} method for Batch ID: {this.RunID}, Sleeping for 1 second as couldn't fetch Loyalty Progress status.");
                Thread.Sleep(1000);
                return;
            }
            if (!this.IsNewBatch || IsReProcess)
            {
                this.SkippedCounts = progress.SkippedCount;
            }

            if (UploadType == UpdateTypes.Email || UploadType == UpdateTypes.Tier || UploadType == UpdateTypes.Phone || UploadType == UpdateTypes.NCOA)
            {
                if (!this.IsNewBatch && !IsReProcess && !IsReTransmit)
                {
                    _complete = true;
                    RaiseProcessComplete(this, new EventArgs());
                }
                else if(progress.ErrorCount + SkippedCounts + progress.ErrorInPropertyCount + progress.ProcessedCount >= progress.TotalCount && !_complete)
                {
                    _complete = true;
                    RaiseProcessComplete(this, new EventArgs());
                }				
            }
            else
            {

                if (progress.ProcessedCount + progress.ErrorCount + SkippedCounts >= progress.TotalCount && !_complete)
                {
                    _complete = true;
                    RaiseProcessComplete(this, new EventArgs());
                }
            }
            //If total Error and Processed count is equal total then all open items have been handled at some point.

        }

        /// <summary>
        /// Handles the Elapsed event of the pollTimer control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ElapsedEventArgs"/> instance containing the event data.</param>
        void pollTimer_Elapsed(object sender, ElapsedEventArgs e)
        {
            PollATILoyaltyProgress();
        }

        void StartTimer()
        {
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
        private Thread _processThread = null;
        private static System.Timers.Timer _pollTimer = null;
    }
}

using ATI.Loyalty.OfferImport.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Timers;

namespace ATI.Loyalty.OfferImport.LoyaltyProcessor
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="ATI.Loyalty.OfferImport.Interfaces.ILoyaltyProcessor" />
    public abstract class BaseLoyaltyProcessor : ILoyaltyProcessor
    {
        /// <summary>
        /// The upload identifier list
        /// </summary>
        List<long> _uploadIdList = null;
        /// <summary>
        /// The index
        /// </summary>
        int _index = 0;

        /// <summary>
        /// Begins the process.
        /// </summary>
        /// <param name="runId">The run identifier.</param>
        /// <param name="uploadIdList">The upload identifier list.</param>
        /// <param name="uploadType">Type of the upload.</param>
        public void BeginProcess(long runId, List<long> uploadIdList, string uploadType)
        {
            _uploadIdList = uploadIdList;
            RunId = runId;
            UploadType = uploadType;

            _index = 0;
            _complete = false;

            _processThread = new Thread(ProcessLoyalty);
            //Start Thread and Polling Timer
            _processThread.Start();

            //Mark Initial Progress Update
            UpdateProgress(0, 0, 0, _uploadIdList.Count);

            StartTimer();
        }

        /// <summary>
        /// Occurs when [progress update].
        /// </summary>
        public event ProgressEventHandler ProgressUpdate;
        /// <summary>
        /// Occurs when [process complete].
        /// </summary>
        public event EventHandler ProcessComplete;
        /// <summary>
        /// Occurs when [process error].
        /// </summary>
        public event EventHandler ProcessError;
        /// <summary>
        /// Occurs when [record update].
        /// </summary>
        public event UpdateEventHandler RecordUpdate;

        /// <summary>
        /// Gets or sets the run identifier.
        /// </summary>
        /// <value>
        /// The run identifier.
        /// </value>
        public long RunId { get; set; }
        /// <summary>
        /// Gets or sets the error string.
        /// </summary>
        /// <value>
        /// The error string.
        /// </value>
        public string ErrorString { get; set; }
        /// <summary>
        /// Gets or sets the type of the upload.
        /// </summary>
        /// <value>
        /// The type of the upload.
        /// </value>
        public string UploadType { get; set; }

        /// <summary>
        /// Updates the record.
        /// </summary>
        /// <param name="recordId">The record identifier.</param>
        /// <returns></returns>
        protected abstract bool UpdateRecord(long recordId);
        /// <summary>
        /// Polls the progress.
        /// </summary>
        /// <param name="progress">The <see cref="ProgressEventArgs"/> instance containing the event data.</param>
        /// <returns></returns>
        protected abstract bool PollProgress(out ProgressEventArgs progress);

        /// <summary>
        /// Raises the progress update.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="args">The <see cref="ProgressEventArgs"/> instance containing the event data.</param>
        protected void RaiseProgressUpdate(object sender, ProgressEventArgs args)
        {
            if (ProgressUpdate != null)
            {
                ProgressUpdate(sender, args);
            }
        }

        /// <summary>
        /// Updates the progress.
        /// </summary>
        /// <param name="itemsOpen">The items open.</param>
        /// <param name="itemsProcessed">The items processed.</param>
        /// <param name="itemsError">The items error.</param>
        /// <param name="totalItems">The total items.</param>
        protected void UpdateProgress(int itemsOpen, int itemsProcessed, int itemsError, int totalItems)
        {
            ProgressEventArgs progress = new ProgressEventArgs();
            progress.TotalCount = totalItems;
            progress.OpenCount = itemsOpen;
            progress.ProcessedCount = itemsProcessed;
            progress.ErrorCount = itemsError;
            RaiseProgressUpdate(this, progress);
        }

        /// <summary>
        /// Raises the process complete.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="args">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void RaiseProcessComplete(object sender, EventArgs args)
        {
            if (ProcessComplete != null)
            {
                StopTimer();
                ProcessComplete(sender, args);
            }
        }

        /// <summary>
        /// Raises the process error.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="args">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void RaiseProcessError(object sender, EventArgs args)
        {
            if (ProcessError != null)
            {
                StopTimer();
                ProcessError(sender, args);
            }
        }

        /// <summary>
        /// Raises the record update.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="args">The <see cref="UpdateEventArgs"/> instance containing the event data.</param>
        protected void RaiseRecordUpdate(object sender, UpdateEventArgs args)
        {
            if (RecordUpdate != null)
            {
                RecordUpdate(sender, args);
            }
        }

        /// <summary>
        /// Processes the loyalty.
        /// </summary>
        private void ProcessLoyalty()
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
                RaiseRecordUpdate(this, new UpdateEventArgs() { ProcessedCount = _index, TotalCount = _uploadIdList.Count() });
            }

            //If end is reached stop the timer.
            if (!_complete)
            {
                StopTimer();

                //Force Timer Update.
                PollLoyaltyProgress();

                if (!_complete)
                {
                    //Continue to run until all items finished.
                    StartTimer();
                }
            }
        }

        /// <summary>
        /// Polls the loyalty progress.
        /// </summary>
        private void PollLoyaltyProgress()
        {
            if (_complete)
            {
                StopTimer();
                return;
            }

            ProgressEventArgs progress = null;

            bool result = PollProgress(out progress);
            if (!result)
            {
                _complete = true;
                ErrorString = "Error Polling Progress";
                RaiseProcessError(this, new EventArgs());
                return;
            }

            UpdateProgress(progress.OpenCount, progress.ProcessedCount, progress.ErrorCount, progress.TotalCount);

            //If total Error and Processed count is equal total then all open items have been handled at some point.
            if (progress.ProcessedCount + progress.ErrorCount >= progress.TotalCount && !_complete)
            {
                _complete = true;
                RaiseProcessComplete(this, new EventArgs());
            }
        }

        /// <summary>
        /// Handles the Elapsed event of the pollTimer control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ElapsedEventArgs"/> instance containing the event data.</param>
        void pollTimer_Elapsed(object sender, ElapsedEventArgs e)
        {
            PollLoyaltyProgress();
        }

        /// <summary>
        /// Starts the timer.
        /// </summary>
        void StartTimer()
        {

                var settings = new Properties.Settings();
                //TODO:
                //_pollTimer = new System.Timers.Timer(settings.ProgressPollTimer);
                _pollTimer.AutoReset = true;
                _pollTimer.Elapsed += new ElapsedEventHandler(pollTimer_Elapsed);

                _pollTimer.Start();

        }

        /// <summary>
        /// Stops the timer.
        /// </summary>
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

        /// <summary>
        /// The complete
        /// </summary>
        private bool _complete = false;
        /// <summary>
        /// The process thread
        /// </summary>
        private Thread _processThread = null;
        /// <summary>
        /// The poll timer
        /// </summary>
        private static System.Timers.Timer _pollTimer = null;
    }
}

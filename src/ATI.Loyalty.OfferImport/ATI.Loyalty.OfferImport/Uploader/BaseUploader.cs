using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Threading;
using Microsoft.Practices.EnterpriseLibrary.Data;
using ATI.Loyalty.OfferImport.DAL;
using ATI.Loyalty.OfferImport.Interfaces;
using ATI.Loyalty.OfferImport.Resources;

namespace ATI.Loyalty.OfferImport.Uploader
{
	/// <summary>
	/// 
	/// </summary>
	/// <seealso cref="ATI.Loyalty.OfferImport.Interfaces.IUploader" />
	public abstract class BaseUploader : IUploader
    {
        /// <summary>
        /// The connection string
        /// </summary>
        private string _connectionString = string.Empty;
        /// <summary>
        /// The dt excel data
        /// </summary>
        protected DataTable DtExcelData = new DataTable();

        /// <summary>
        /// Validates the upload.
        /// </summary>
        /// <param name="dt">The dt.</param>
        public abstract void ValidateUpload(DataTable dt);
        /// <summary>
        /// Validates the upload.
        /// </summary>
        /// <param name="dt">The dt.</param>
        /// <param name="updateType">Type of the update.</param>
        /// <param name="threadStart">The thread start.</param>
        protected void ValidateUpload(DataTable dt, string updateType, ThreadStart threadStart)
        {
             try
            {
                DtExcelData = dt;
                _updateType = updateType;
                _threadStart = threadStart;
                _processThread = new Thread(ProxyThreadStart);
                _processThread.Start();
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("ValidateUpload", "ATI.Loyalty.OfferImport.BaseUploader", ex.Message);
            }
            
        }

        /// <summary>
        /// Begins the upload.
        /// </summary>
        /// <param name="dt">The dt.</param>
        public abstract void BeginUpload(DataTable dt);
        /// <summary>
        /// Begins the upload.
        /// </summary>
        /// <param name="dt">The dt.</param>
        /// <param name="updateType">Type of the update.</param>
        /// <param name="threadStart">The thread start.</param>
        protected void BeginUpload(DataTable dt, string updateType, ThreadStart threadStart)
        {
            try
            {
                DtExcelData = dt;
                _updateType = updateType;
                _threadStart = threadStart;
                _processThread = new Thread(ProxyThreadStart);
                _processThread.Start();
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("BeginUpload", "ATI.Loyalty.OfferImport.BaseUploader", ex.Message);
            }
        }

        /// <summary>
        /// Shows the old update.
        /// </summary>
        /// <param name="runId">The run identifier.</param>
        /// <param name="dt">The dt.</param>
        public abstract void ShowOldUpdate(long runId, DataTable dt);
        /// <summary>
        /// Shows the old update.
        /// </summary>
        /// <param name="runId">The run identifier.</param>
        /// <param name="dt">The dt.</param>
        /// <param name="updateType">Type of the update.</param>
        protected void ShowOldUpdate(long runId, DataTable dt, string updateType)
        {
            try
            {
                App.RunId = runId;
                _updateType = updateType;
                _processThread = new Thread(ProxyThreadStartforOldRecord);
                _processThread.Start();
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("ShowOldUpdate", "ATI.Loyalty.OfferImport.BaseUploader", ex.Message);
            }
        }

        /// <summary>
        /// Occurs when [run created].
        /// </summary>
        public event EventHandler RunCreated;
        /// <summary>
        /// Occurs when [progress update].
        /// </summary>
        public event ProgressEventHandler ProgressUpdate;
        /// <summary>
        /// Occurs when [upload complete].
        /// </summary>
        public event EventHandler UploadComplete;
        /// <summary>
        /// Occurs when [upload error].
        /// </summary>
        public event EventHandler UploadError;

        /// <summary>
        /// Gets or sets the error string.
        /// </summary>
        /// <value>
        /// The error string.
        /// </value>
        public string ErrorString { get; set; }

        /// <summary>
        /// Gets the upload identifier list.
        /// </summary>
        /// <value>
        /// The upload identifier list.
        /// </value>
        public List<long> UploadIdList { get { return _uploadIdList; } }

        /// <summary>
        /// Gets or sets the file lines.
        /// </summary>
        /// <value>
        /// The file lines.
        /// </value>
        protected string[] FileLines { get; set; }

        /// <summary>
        /// Raises the run created.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="args">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void RaiseRunCreated(object sender, EventArgs args)
        {
            try
            {
                if (RunCreated != null)
                {
                    RunCreated(sender, args);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("RaiseRunCreated", "ATI.Loyalty.OfferImport.BaseUploader", ex.Message);
            }
        }

        /// <summary>
        /// Raises the progress update.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="args">The <see cref="ProgressEventArgs"/> instance containing the event data.</param>
        protected void RaiseProgressUpdate(object sender, ProgressEventArgs args)
        {
            try
            {
                if (ProgressUpdate != null)
                {
                    ProgressUpdate(sender, args);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("RaiseProgressUpdate", "ATI.Loyalty.OfferImport.BaseUploader", ex.Message);
            }
        }

        /// <summary>
        /// Updates the progress.
        /// </summary>
        /// <param name="itemsComplete">The items complete.</param>
        protected void UpdateProgress(int itemsComplete)
        {
            try
            {
                var progress = new ProgressEventArgs { TotalCount = App.TotalCount, UploadCount = itemsComplete };
                RaiseProgressUpdate(this, progress);
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("UpdateProgress", "ATI.Loyalty.OfferImport.BaseUploader", ex.Message);
            }
        }

        /// <summary>
        /// Raises the upload complete.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="args">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void RaiseUploadComplete(object sender, EventArgs args)
        {
            try
            {
                if (UploadComplete != null)
                {
                    UploadComplete(sender, args);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("RaiseUploadComplete", "ATI.Loyalty.OfferImport.BaseUploader", ex.Message);
            }
        }

        /// <summary>
        /// Raises the upload error.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="args">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void RaiseUploadError(object sender, EventArgs args)
        {
            try
            {
                if (UploadError != null)
                {
                    UploadError(sender, args);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("RaiseUploadError", "ATI.Loyalty.OfferImport.BaseUploader", ex.Message);
            }
        }

        /// <summary>
        /// Gets the sheet data.
        /// </summary>
        /// <param name="sheetname">The sheetname.</param>
        /// <returns></returns>
        private DataTable GetSheetData(string sheetname)
        {
            var dt = new DataTable();
            try
            {
                Database db = new GenericDatabase(_connectionString, DbProviderFactories.GetFactory("System.Data.OleDb"));
                DbCommand command = db.GetSqlStringCommand("SELECT * FROM [" + sheetname + "$]");
                DataSet dsSegment = db.ExecuteDataSet(command);
                dt = dsSegment.Tables[0];
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("GetSheetData", "ATI.Loyalty.OfferImport.BaseUploader", ex.Message);
                this.ErrorString = Resource.ErrorReadingFile;
                RaiseUploadError(this, new EventArgs());
            }
            return dt;
        }

        /// <summary>
        /// Proxies the thread start.
        /// </summary>
        private void ProxyThreadStart()
        {
            try
            {
                RaiseRunCreated(this, new EventArgs());
                if (_threadStart != null)
                {
                    _threadStart();
                }
                if (UploadComplete != null)
                {
                    RaiseUploadComplete(this, new EventArgs());
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("ProxyThreadStart", "ATI.Loyalty.OfferImport.BaseUploader", ex.Message);
            }
        }

        /// <summary>
        /// Proxies the thread startfor old record.
        /// </summary>
        private void ProxyThreadStartforOldRecord()
        {
            try
            {
                RaiseRunCreated(this, new EventArgs());

                // TODO:
                //int recordCount = BulkUpdateDAL.UploadedRecordCount(RunID, _updateTypeId);

                //Initial Progress Upate for 0 items.
                if (ProgressUpdate != null)
                {
                    ProgressEventArgs progress = new ProgressEventArgs();
                    //progress.TotalCount = recordCount;
                    //progress.UploadCount = recordCount;
                    ProgressUpdate(this, progress);
                }

                if (UploadComplete != null)
                {
                    RaiseUploadComplete(this, new EventArgs());
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("ProxyThreadStartforOldRecord", "ATI.Loyalty.OfferImport.BaseUploader", ex.Message);
            }
        }

        /// <summary>
        /// The update type
        /// </summary>
        private string _updateType = string.Empty;
        /// <summary>
        /// The thread start
        /// </summary>
        private ThreadStart _threadStart = null;
        /// <summary>
        /// The process thread
        /// </summary>
        private Thread _processThread = null;
        /// <summary>
        /// The upload identifier list
        /// </summary>
        private readonly List<long> _uploadIdList = new List<long>();

        
    }
}

using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using System.Threading;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.BulkUpdateUtility.DAL;
using ATI.Loyalty.BulkUpdateUtility.Interfaces;

namespace ATI.Loyalty.BulkUpdateUtility.Uploader
{
    public abstract class BaseUploader : IUploader
    {
        private const string XLSEXTENSION = ".XLS";
        private const string XLSXEXTENSION = ".XLSX";
        private const string MESSAGENODATA = "No data available in uploaded file";
        private volatile int _skippedCounts;
        private static object safeLock = new object();
        public abstract void BeginUpload(string fileName);
        public int SkippedCounts 
        {
            get
            {
                return _skippedCounts;
            }
            set
            {
                _skippedCounts = value;
            }
        }

        protected void BeginUpload(string fileName, UpdateTypes updateType, ThreadStart threadStart)
        {
            SkippedCounts = 0;
            _fileName = fileName;
            _updateTypeId = (long)updateType;
            _threadStart = threadStart;
            _processThread = new Thread(ProxyThreadStart);
            _processThread.Start();
        }

        public abstract void ShowOldUpdate(long runId, string fileName);
        protected void ShowOldUpdate(long runId, string fileName, UpdateTypes updateType)
        {
            RunID = runId;
            _fileName = fileName;
            _updateTypeId = (long)updateType;
            _processThread = new Thread(ProxyThreadStartforOldRecord);
            _processThread.Start();
        }

        public event EventHandler RunCreated;
        public event ProgressEventHandler ProgressUpdate;
        public event EventHandler UploadComplete;
        public event EventHandler UploadError;

        public long RunID { get; set; }
        public string ErrorString { get; set; }

        public List<long> UploadIdList { get { return _uploadIdList; } }

        protected string[] FileLines { get; set; }
        protected string FileType { get; set; }
        protected void RaiseRunCreated(object sender, EventArgs args)
        {
            if (RunCreated != null)
            {
                RunCreated(sender, args);
            }
        }

        protected void RaiseProgressUpdate(object sender, ProgressEventArgs args)
        {
            if (ProgressUpdate != null)
            {
                ProgressUpdate(sender, args);
            }
        }

        protected void UpdateProgress(int itemsComplete)
        {
            ProgressEventArgs progress = new ProgressEventArgs();
            progress.TotalCount = FileLines.Length;
            progress.UploadCount = itemsComplete;
            RaiseProgressUpdate(this, progress);
        }

        protected void RaiseUploadComplete(object sender, EventArgs args)
        {
            if (UploadComplete != null)
            {
                UploadComplete(sender, args);
            }
        }

        protected void RaiseUploadError(object sender, EventArgs args)
        {
            if (UploadError != null)
            {
                UploadError(sender, args);
            }
        }

        protected int HandleSkips(int index, string error)
        {
            SkippedCounts++;
            LoggingManager.WriteError($"Batch ID: {this.RunID}, {error}");
            UpdateProgress(index - SkippedCounts + 1);
            return ++index;
        }

        protected void HandleSkips(ref int index, string error)
        {
            lock (safeLock)
            {
                Interlocked.Increment(ref _skippedCounts);
                LoggingManager.WriteError($"Batch ID: {this.RunID}, {error}");
                UpdateProgress(index - SkippedCounts + 1);
                Interlocked.Increment(ref index);
            }
        }

        private void ProxyThreadStart()
        {
            //Read File Contents
            try
            {
                var fileInfo = new FileInfo(_fileName);
                string fileExtension = (fileInfo != null) ? fileInfo.Extension.ToUpper() : "";
                FileType = fileExtension.Replace(".", "");
                if (fileExtension.Equals(XLSEXTENSION) || fileExtension.Equals(XLSXEXTENSION))
                {
                    var uploadedDataSet = ExcelAsDataSet(_fileName);
                    if (uploadedDataSet.Tables != null && uploadedDataSet.Tables.Count > 0 && uploadedDataSet.Tables[0].Rows.Count > 0)
                        FileLines = DataTableToStringArray(uploadedDataSet.Tables[0]);
                }
                else
                {
                    FileLines = File.ReadAllLines(_fileName);
                }
                if (FileLines == null || FileLines.Length == 0)
                {
                    this.ErrorString = MESSAGENODATA;
                    RaiseUploadError(this, new EventArgs());
                    return;
                }
            }
            catch (Exception)
            {
                //Error reading file.
                this.ErrorString = "Error reading file";
                RaiseUploadError(this, new EventArgs());
                return;
            }

            //Create RUN
            try
            {
                RunID = BulkUpdateDAL.CreateRun(_fileName, _updateTypeId, App.CurrentUserID, App.UserDefaultPropId);

                if (RunID <= 0)
                {
                    this.ErrorString = "Error Creating Run";
                    RaiseUploadError(this, new EventArgs());
                    return;
                }
            }
            catch (Exception)
            {
                this.ErrorString = "Error Creating Run";
                RaiseUploadError(this, new EventArgs());
            }

            RaiseRunCreated(this, new EventArgs());

            //Initial Progress Upate for 0 items.
            if (ProgressUpdate != null)
            {
                ProgressEventArgs progress = new ProgressEventArgs();
                progress.TotalCount = FileLines.Length;
                progress.UploadCount = 0;
                ProgressUpdate(this, progress);
            }

            if (_threadStart != null)
            {
                _threadStart();
            }
        }

        private void ProxyThreadStartforOldRecord()
        {
            RaiseRunCreated(this, new EventArgs());

            int recordCount = BulkUpdateDAL.UploadedRecordCount(RunID, _updateTypeId);

            //Initial Progress Upate for 0 items.
            if (ProgressUpdate != null)
            {
                ProgressEventArgs progress = new ProgressEventArgs();
                progress.TotalCount = recordCount;
                progress.UploadCount = recordCount;
                ProgressUpdate(this, progress);
            }

            if (UploadComplete != null)
            {
                RaiseUploadComplete(this, new EventArgs());
            }
        }

        private DataSet ExcelAsDataSet(string _fileName)
        {
            Excel.IExcelDataReader excelReader = null;
            if (_fileName.ToLower().EndsWith(".xls"))
            {
                FileStream stream = File.Open(_fileName, FileMode.Open, FileAccess.Read);
                //1. Reading from a binary Excel file ('97-2003 format; *.xls)
                excelReader = Excel.ExcelReaderFactory.CreateBinaryReader(stream);
            }
            else if (_fileName.ToLower().EndsWith(".xlsx"))
            {
                FileStream stream = File.Open(_fileName, FileMode.Open, FileAccess.Read);
                //2. Reading from a OpenXml Excel file (2007 format; *.xlsx)
                excelReader = Excel.ExcelReaderFactory.CreateOpenXmlReader(stream);
            }
            DataSet result = null;

            if (excelReader != null)
            {
                excelReader.IsFirstRowAsColumnNames = true;
                result = excelReader.AsDataSet();
            }

            if (result != null)
            {
                foreach (DataTable table in result.Tables)
                {
                    foreach (DataRow row in table.Rows)
                    {
                        if (string.IsNullOrEmpty(row.ItemArray[0].ToString()))
                        {
                            row.Delete();
                        }
                    }
                }

                for (int i = 0; i < result.Tables.Count; i++)
                {
                    result.Tables[i].AcceptChanges();
                }
            }
            return result;
        }

        private string[] DataTableToStringArray(DataTable dt)
        {
            string[] result = new string[dt.Rows.Count];
            int columnCount = dt.Columns.Count;

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                var sbSingleRow = new StringBuilder();
                for (int j = 0; j < columnCount; j++)
                {
                    sbSingleRow.Append(dt.Rows[i][j].ToString() + ",");
                }

                if (sbSingleRow.Length > 0)
                    result[i] = Convert.ToString(sbSingleRow.Remove(sbSingleRow.Length - 1, 1));
            }
            return result;
        }

        private string _fileName = null;
        private long _updateTypeId = 0;
        private ThreadStart _threadStart = null;
        private Thread _processThread = null;
        private List<long> _uploadIdList = new List<long>();
    }
}

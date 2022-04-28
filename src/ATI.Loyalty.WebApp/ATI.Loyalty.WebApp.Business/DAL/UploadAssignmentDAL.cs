#region Namespaces
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;
using System.IO;
using System.Web;
using System.Web.Configuration;
using Entity;
using HA.HALo.WebApp.Utitlity;
using Microsoft.Practices.EnterpriseLibrary.Data;
using HA.Flex.DAL;
using ATI.Loyalty.Common.Shared;
#endregion Namespaces
namespace BUSINESS.DAL
{
    public class UploadAssignmentDAL
    {
        #region Variables, Properties & Objects
        readonly Database _db;
        readonly LogDAL _logger;
        #endregion

        #region Constructor
        /// <summary>
        ///     Initializes a new instance of this class.
        /// </summary>
        public UploadAssignmentDAL()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            _db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            _logger = new LogDAL();
        }
        #endregion

        #region Get Data Operations
        public List<HostFileUploadEntity> GetHostFileUpload()
        {
            var list = new List<HostFileUploadEntity>();
            DbCommand dbCommand = _db.GetStoredProcCommand("usp_UC_H_HostFileUpload_GetAll");
            try
            {
                using (IDataReader reader = _db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new HostFileUploadEntity
                        {
                            ID = reader.GetInt64(reader.GetOrdinal("ID")),
                            Date = DataParser.GetSafeDateTime(reader, "Date", DateTime.Now),
                            Failed = DataParser.GetSafeLong(reader, "Failed", 0),
                            Filename = DataParser.GetSafeString(reader, "Filename", string.Empty),
                            LastProcessDate = DataParser.GetSafeDateTime(reader, "LastProcessDate", DateTime.Now),
                            Processed = DataParser.GetSafeLong(reader, "Processed", 0),
                            Status = DataParser.GetSafeString(reader, "Status", string.Empty),
                            TotalRecords = DataParser.GetSafeLong(reader, "TotalRecords", 0),
                            Unprocessed = DataParser.GetSafeLong(reader, "Unprocessed", 0),
                            BatchName = DataParser.GetSafeString(reader, "Filename", string.Empty) + "(" + Convert.ToString(reader.GetInt64(reader.GetOrdinal("ID"))) + ")"
                        };
                        list.Add(data);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                _logger.InsertLog("UploadAssignmentDAL", "GetHostFileUploadById", ex);
            }

            return list;
        }

        public List<HostFileUploadEntity> GetHostFileUploadById(Int64 UploadAssignmentId)
        {
            var list = new List<HostFileUploadEntity>();
            DbCommand dbCommand = _db.GetStoredProcCommand("usp_UC_H_HostFileUpload_GetByKey");
            _db.AddInParameter(dbCommand, "@ID", DbType.Int64, UploadAssignmentId);
            try
            {
                using (IDataReader reader = _db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new HostFileUploadEntity
                        {
                            ID = reader.GetInt64(reader.GetOrdinal("ID")),
                            Date = DataParser.GetSafeDateTime(reader, "Date", DateTime.Now),
                            Failed = DataParser.GetSafeLong(reader, "Failed", 0),
                            Filename = DataParser.GetSafeString(reader, "Filename", string.Empty),
                            LastProcessDate = DataParser.GetSafeDateTime(reader, "LastProcessDate", DateTime.Now),
                            Processed = DataParser.GetSafeLong(reader, "Processed", 0),
                            Status = DataParser.GetSafeString(reader, "Status", string.Empty),
                            TotalRecords = DataParser.GetSafeLong(reader, "TotalRecords", 0),
                            Unprocessed = DataParser.GetSafeLong(reader, "Unprocessed", 0),
                            BatchName = DataParser.GetSafeString(reader, "Filename", string.Empty) + "(" + Convert.ToString(reader.GetInt64(reader.GetOrdinal("ID"))) + ")"
                        };
                        list.Add(data);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                _logger.InsertLog("UploadAssignmentDAL", "GetHostFileUploadById", ex);
            }

            return list;
        }        

        #endregion

        #region Insert
        public long InsertHostFileUpload(string filePath, string fileName)
        {
            long saved = 0;
            DbCommand dbCommand = _db.GetStoredProcCommand("usp_UC_H_HostFileUpload_Insert");
            _db.AddInParameter(dbCommand, "@Filename", DbType.AnsiString, fileName);
            try
            {
                var obj = _db.ExecuteScalar(dbCommand);

                if (obj != null)
                {
                    saved = (long)obj;
                    InsertHostFileUploadInBulk(filePath, saved);
                    UpdateHostFileUploadCount(saved);
                }
            }
            catch (Exception ex)
            {
                _logger.InsertLog("UploadAssignmentDAL", "InsertHostFileUpload", ex);
                saved = 0;
            }
            return saved;
        }

        public long UpdateHostFileUploadCount(Int64 HostFileUploadID)
        {
            long saved = 0;
            DbCommand dbCommand = _db.GetStoredProcCommand("usp_UC_H_HostFileUpload_Update");
            _db.AddInParameter(dbCommand, "@ID", DbType.Int64, HostFileUploadID);
            try
            {
                var obj = _db.ExecuteScalar(dbCommand);

                if (obj != null)
                {
                    saved = (long)obj;
                }
            }
            catch (Exception ex)
            {
                _logger.InsertLog("UploadAssignmentDAL", "UpdateHostFileUploadCount", ex);
                saved = 0;
            }
            return saved;
        }

        public long InitializeHostFileUploadReprocess(Int64 HostFileUploadID)
        {
            long saved = 0;
            DbCommand dbCommand = _db.GetStoredProcCommand("usp_UC_H_HostFileUpload_Reprocess_Initialize");
            _db.AddInParameter(dbCommand, "@HostFileUploadID", DbType.Int64, HostFileUploadID);
            try
            {
                var obj = _db.ExecuteScalar(dbCommand);

                if (obj != null)
                {
                    saved = (long)obj;                                                
                }
            }
            catch (Exception ex)
            {
                _logger.InsertLog("UploadAssignmentDAL", "InitializeHostFileUploadReprocess", ex);
                saved = 0;
            }
            return saved;
        }

        #endregion

        #region Process CSV
        /// <summary>
        /// Get CSV Data to DataTable With No column name
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        private DataTable CsvToDataTableNoHeader(string filePath, Int64 HostFileUploadID)
        {          
            var csvDataTable = new DataTable();
            try
            {
                String[] csvData = File.ReadAllLines(filePath);
                if (csvData.Length == 0)
                {
                    throw new Exception("CSV File Appears to be Empty");
                }

                String[] headings = csvData[0].Split(',');

                const int index = 0;
                csvDataTable.Columns.Add("HostFileUploadID", typeof(long));                
                csvDataTable.Columns.Add("Status", typeof(string));
                csvDataTable.Columns.Add("Comments", typeof(string));
                
                csvDataTable.Columns.Add("UniversalPlayerID", typeof(string));
                csvDataTable.Columns.Add("HostID", typeof(long));
                csvDataTable.Columns.Add("Assignability", typeof(bool));
                csvDataTable.Columns.Add("PlayerTypeID", typeof(long));
                csvDataTable.Columns.Add("CorpProp", typeof(string));
                csvDataTable.Columns.Add("HostStatus", typeof(string));

                const int ignoreColumnFromBegin = 3;
                for (int i = index; i < csvData.Length; i++)
                {
                    DataRow row = csvDataTable.NewRow();
                    for (int j = 0; j < headings.Length; j++)
                    {
                        if (csvDataTable.Columns[j + ignoreColumnFromBegin].DataType == (typeof(bool)))
                            row[j + ignoreColumnFromBegin] = Convert.ToBoolean(Convert.ToInt32(csvData[i].Split(',')[j]));
                        else if (csvDataTable.Columns[j + ignoreColumnFromBegin].DataType == (typeof(long)))
                            row[j + ignoreColumnFromBegin] = Convert.ToInt64(csvData[i].Split(',')[j]);
                        else
                            row[j + ignoreColumnFromBegin] = csvData[i].Split(',')[j];
                    }
                    row[0] = HostFileUploadID;                   
                    row[1] = "O";
                    row[2] = string.Empty;                   
                    csvDataTable.Rows.Add(row);
                }
                csvDataTable.AcceptChanges();
                //return the CSV DataTable
                File.Delete(filePath);
            }
            catch (Exception ex)
            {
                _logger.InsertLog("UploadAssignmentDAL", "CsvToDataTable", ex);
            }
            return csvDataTable;
        }

        private static void OnSqlRowsCopied(
        object sender, SqlRowsCopiedEventArgs e)
        {
            //BatchUpload info = (BatchUpload)HttpContext.Current.Session["BatchUpload"];
            //info.UploadedLength = Convert.ToInt64(e.RowsCopied);
            //info.IsReady = true;
            //HttpContext.Current.Session["BatchUpload"] = info;
        }
        /// <summary>
        /// Bulk Upload Host Assignment to Database from CSV
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        private bool InsertHostFileUploadInBulk(string filePath, Int64 HostFileUploadID)
        {
            string strConnectionString = WebConfigurationManager.ConnectionStrings[GlobalConstants.HALOCoreCnnString].ConnectionString;
            using (var objSqlCon = new SqlConnection(strConnectionString))
            {
                try
                {
                    var lstBatchUploads = CsvToDataTableNoHeader(filePath, HostFileUploadID);                    
                    using (var objBulkCopy = new SqlBulkCopy(objSqlCon.ConnectionString))
                    {                       
                        objBulkCopy.BatchSize = 10000;
                        objBulkCopy.DestinationTableName = "UC_H_HostFileUploadDetail";
                        objBulkCopy.ColumnMappings.Add("HostFileUploadID", "HostFileUploadID");
                        objBulkCopy.ColumnMappings.Add("UniversalPlayerID", "UniversalPlayerID");
                        objBulkCopy.ColumnMappings.Add("HostID", "HostID");
                        objBulkCopy.ColumnMappings.Add("Assignability", "DoNotReassign");
                        objBulkCopy.ColumnMappings.Add("PlayerTypeID", "PlayerType");
                        objBulkCopy.ColumnMappings.Add("CorpProp", "CorpProp");
                        objBulkCopy.ColumnMappings.Add("Status", "Status");
                        objBulkCopy.ColumnMappings.Add("Comments", "Comments");
                        objBulkCopy.ColumnMappings.Add("HostStatus", "HostStatus"); 
                        objBulkCopy.WriteToServer(lstBatchUploads);
                        return true;
                    }
                }
                catch (Exception ex)
                {
                    _logger.InsertLog("UploadAssignmentDAL", "InsertHostFileUploadInBulk", ex);
                    return false;
                }
                finally
                {
                    objSqlCon.Close();
                }
            }
        }
        #endregion

        #region Process Records
        public long HostFileUploadProcess(Int64 HostFileUploadID, Int64 BatchSize,string source, long propertyId, string userId,string authorizerid, bool dapOverride = false)
        {
            long saved = 0;
            DbCommand dbCommand = _db.GetStoredProcCommand("usp_UC_H_HostFileUpload_Process");
            _db.AddInParameter(dbCommand, "@HostFileUploadID", DbType.AnsiString, HostFileUploadID);
            _db.AddInParameter(dbCommand, "@BatchSize", DbType.AnsiString, BatchSize);
            _db.AddInParameter(dbCommand, "@Source", DbType.AnsiString, source);
            _db.AddInParameter(dbCommand, "@SourcePropertyID", DbType.Int64, propertyId);
            _db.AddInParameter(dbCommand, "@UserID", DbType.AnsiString, userId);
            _db.AddInParameter(dbCommand, "@AuthorizerID", DbType.AnsiString, authorizerid);
            _db.AddInParameter(dbCommand, "@IsDapOverride", DbType.Boolean, dapOverride);
            try
            {
                var obj = _db.ExecuteScalar(dbCommand);
                if (obj != null)
                {
                    saved = (long)obj;
                }
            }
            catch (Exception ex)
            {
                _logger.InsertLog("UploadAssignmentDAL", "InsertHostFileUpload", ex);
                saved = 0;
            }
            return saved;
        }

        public long GetInCompleteHostFileUploadDetail(Int64 HostFileUploadID)
        {
            long saved = 0;
            DbCommand dbCommand = _db.GetStoredProcCommand("usp_UC_H_HostFileUploadDetail_GetInComplete");
            _db.AddInParameter(dbCommand, "@HostFileUploadID", DbType.Int64, HostFileUploadID);
            try
            {
                var obj = _db.ExecuteScalar(dbCommand);
                if (obj != null)
                {
                    saved = (long)obj;
                }
            }
            catch (Exception ex)
            {
                _logger.InsertLog("UploadAssignmentDAL", "GetInCompleteHostFileUploadDetail", ex);
                saved = 0;
            }
            return saved;
        }
        #endregion
    }
}

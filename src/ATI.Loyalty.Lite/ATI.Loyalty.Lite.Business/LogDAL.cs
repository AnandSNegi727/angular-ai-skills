using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using ATI.Loyalty.Lite.Entity;
using Microsoft.Practices.EnterpriseLibrary.Data;

namespace ATI.Loyalty.Lite.Business
{
    public enum LogType
    {
        Info,
        Trace,
        Warning,
        Error
    }

    public class LogDAL
    {
        private Database _dataBaseConnection;

        public Database DataBaseConnection
        {
            get
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                _dataBaseConnection = factory.Create(Constants.SIDECAR_DATABASE_CONNECTION_KEY);
                return _dataBaseConnection;
            }
        }

        public void InsertLog(LogType logType, string module, string method, string message)
        {
            string logHeader = null;

            switch (logType)
            {
                case LogType.Info:
                    logHeader = "Info";
                    break;
                case LogType.Trace:
                    logHeader = "Trace";
                    break;
                case LogType.Warning:
                    logHeader = "Warning";
                    break;
                case LogType.Error:
                    logHeader = "Error";
                    break;
            }

            string logMessage = String.Format("{0}: ({1} : {2}) '{3}'", logHeader, module, method, message);

            try
            {
                var cmd = DataBaseConnection.GetStoredProcCommand("usp_UC_L_ApplicationLog_Insert");
                DataBaseConnection.AddInParameter(cmd, "@TransactionDate", DbType.DateTime, DateTime.Now);
                DataBaseConnection.AddInParameter(cmd, "@LogMessage", DbType.String, logMessage);
                DataBaseConnection.AddInParameter(cmd, "@LogType", DbType.String, logHeader);

                using (IDataReader reader = DataBaseConnection.ExecuteReader(cmd))
                {
                    while (reader.Read())
                    { }
                }
            }
            catch (Exception)
            { }
        }

        public void InsertLog(string module, string method, Exception ex)
        {
            InsertLog(module, method, ex, null);
        }

        public void InsertLog(string module, string method, Exception ex, string message)
        {
            string logHeader = "Error";

            string exMessage = String.Format("{0} Exception {1} : {2}", message, ex.ToString(), ex.Message);
            string logMessage = String.Format("{0}: ({1} : {2}) '{3}'", logHeader, module, method, exMessage);

            try
            {
                var cmd = DataBaseConnection.GetStoredProcCommand("usp_UC_L_ApplicationLog_Insert");
                DataBaseConnection.AddInParameter(cmd, "@TransactionDate", DbType.DateTime, DateTime.Now);
                DataBaseConnection.AddInParameter(cmd, "@LogMessage", DbType.String, logMessage);
                DataBaseConnection.AddInParameter(cmd, "@LogType", DbType.String, logHeader);

                using (IDataReader reader = DataBaseConnection.ExecuteReader(cmd))
                {
                    while (reader.Read())
                    { }
                }
            }
            catch (Exception)
            { }
        }
    }
}
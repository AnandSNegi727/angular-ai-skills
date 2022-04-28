using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Configuration;

using Microsoft.Practices.EnterpriseLibrary.Data;
using ATI.Loyalty.Common.Shared;

namespace HA.Flex.DAL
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
        Database db;

        public LogDAL()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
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
                var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_L_ApplicationLog_Insert);
                db.AddInParameter(cmd, "@TransactionDate", DbType.DateTime, DateTime.Now);
                db.AddInParameter(cmd, "@LogMessage", DbType.String, logMessage);
                db.AddInParameter(cmd, "@LogType", DbType.String, logHeader);

                using (IDataReader reader = db.ExecuteReader(cmd))
                {
                    while (reader.Read())
                    { }
                }
            }
            catch (Exception)
            {}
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
                var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_L_ApplicationLog_Insert);
                db.AddInParameter(cmd, "@TransactionDate", DbType.DateTime, DateTime.Now);
                db.AddInParameter(cmd, "@LogMessage", DbType.String, logMessage);
                db.AddInParameter(cmd, "@LogType", DbType.String, logHeader);

                using (IDataReader reader = db.ExecuteReader(cmd))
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

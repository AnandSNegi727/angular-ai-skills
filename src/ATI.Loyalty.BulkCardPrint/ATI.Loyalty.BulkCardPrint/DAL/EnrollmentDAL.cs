using BatchEnrollCardPrint.Common;
using BatchEnrollCardPrint.DAL;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATI.Loyalty.BulkCardPrint.DAL
{
    public class EnrollmentDAL
    {
        public static DataSet usp_UC_PL_ProcessMessageToOutBoundStage(long? MessageID = null, long? PropertyID = null, long? PlayerID = null, int? PlayerMod = null, long? OutboundTransactionTypeID = null, DateTime? TransactionDateTime = null, string TransactionXML = null, string OutboundQueue = null, long? ParentTransactionID = null, DateTime? CreatedDate = null, string CreatedBy = null, DateTime? UpdatedDate = null, string UpdatedBy = null, string SyncCall = null, int? PropertyMod = null, long? runId = null, long? updateType = null, long? massUpdateId = null)
        {
            var ds = new DataSet();
            Database db = DatabaseFactory.CreateDatabase(Constants.HaLoCoreDb);
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_ProcessMessageToOutBoundStage");
                db.AddInParameter(dbCommand, "@MessageID", DbType.Int64, MessageID);
                db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, PropertyID);
                db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, PlayerID);
                db.AddInParameter(dbCommand, "@PlayerMod", DbType.Int32, PlayerMod);
                db.AddInParameter(dbCommand, "@OutboundTransactionTypeID", DbType.Int64, OutboundTransactionTypeID);
                db.AddInParameter(dbCommand, "@TransactionDateTime", DbType.DateTime, TransactionDateTime);
                db.AddInParameter(dbCommand, "@TransactionXML", DbType.String, TransactionXML);
                db.AddInParameter(dbCommand, "@OutboundQueue", DbType.AnsiString, OutboundQueue);
                db.AddInParameter(dbCommand, "@ParentTransactionID", DbType.Int64, ParentTransactionID);
                db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, CreatedDate);
                db.AddInParameter(dbCommand, "@CreatedBy", DbType.AnsiString, CreatedBy);
                db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, UpdatedDate);
                db.AddInParameter(dbCommand, "@UpdatedBy", DbType.AnsiString, UpdatedBy);
                db.AddInParameter(dbCommand, "@SyncCall", DbType.AnsiStringFixedLength, SyncCall);
                db.AddInParameter(dbCommand, "@PropertyMod", DbType.Int32, PropertyMod);
                db.AddInParameter(dbCommand, "@RunID", DbType.Int64, runId);
                db.AddInParameter(dbCommand, "@UpdateType", DbType.Int64, updateType);
                db.AddInParameter(dbCommand, "@MassUpdateID", DbType.Int64, massUpdateId);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("usp_UC_PL_ProcessMessageToOutBoundStage", "EnrollmentDAL", ex.Message);
            }
            return ds;
        }



    }
}

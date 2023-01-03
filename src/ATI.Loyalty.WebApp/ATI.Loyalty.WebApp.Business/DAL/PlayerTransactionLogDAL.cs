using Entity;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Utitlity;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;

namespace BUSINESS.DAL
{
    /// <summary>
    /// To Get The Player Transaction Log
    /// </summary>
    class PlayerTransactionLogDAL
    {
        public static List<PlayerTransactionLogs> GetTransactionLog(long playerid, long? TranID)
        {
            List<PlayerTransactionLogs> objList = new List<PlayerTransactionLogs>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_PL_TransactionLog_GetByPlayer");
            db.AddInParameter(dbCommand, "@PlayerId", DbType.Int64, playerid);
            db.AddInParameter(dbCommand, "@TranID", DbType.Int64, TranID);
            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    #region Generate List

                    while (reader.Read())
                    {
                        PlayerTransactionLogs data = new PlayerTransactionLogs();
                        data.UserTransactionLogId = DataParser.GetSafeLong(reader, "ID", 0);
                        data.TransactionDate = DataParser.GetSafeDateTime(reader, "TransactionDate", DateTime.MinValue);
                        data.Transaction = DataParser.GetSafeString(reader, "Transaction", string.Empty);
                        data.UserId = DataParser.GetSafeString(reader, "UserId", string.Empty);                        
                        data.PropertyName = DataParser.GetSafeString(reader, "PropertyName", string.Empty);
                        data.HasChild = DataParser.GetSafeBool(reader, "HasChild", false);

                        if (data.HasChild)
                        {
                            List<PlayerTransactionLogDetails> objUserTransList = new List<PlayerTransactionLogDetails>();
                            objUserTransList.Add(new PlayerTransactionLogDetails());
                            data.Transactions = objUserTransList;
                        }
                        objList.Add(data);
                    }
                    #endregion
                    reader.NextResult();

                    while (reader.Read())
                    {
                        var data = new PlayerTransactionLogDetails();
                        data.From = DataParser.GetSafeString(reader, "From", string.Empty);
                        data.To = DataParser.GetSafeString(reader, "To", string.Empty);
                        data.ApprovedBy = DataParser.GetSafeString(reader, "ApprovedBy", string.Empty);
                        data.UserTransactionLogId = DataParser.GetSafeLong(reader, "UserTransactionLogID", 0);

                        if (objList.Exists(x => x.UserTransactionLogId == data.UserTransactionLogId))
                        {
                            var logdetails = objList.First(x => x.UserTransactionLogId == data.UserTransactionLogId);
                            if (logdetails.Transactions == null)
                                logdetails.Transactions = new List<PlayerTransactionLogDetails>();
                            logdetails.Transactions.RemoveAt(0);
                            logdetails.Transactions.Add(data);
                        }
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetTransactionLog", "PlayerTransactionLogDAL", ex.Message);
            }
            return objList;
        }
    }
}
using Entity;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Common.Shared;
using HA.HALo.WebApp.Business;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;

namespace BUSINESS.DAL
{
    public class UserTransactionLogDAL
    {
        public static List<UserTransactionLogs> GetTransactionLog(string userId, string CorpPropCode, DateTime? fromDate, DateTime? toDate, long? TranID)
        {
            List<UserTransactionLogs> objList = new List<UserTransactionLogs>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_PL_TransactionLog_GetByUser");

            dbCommand.CommandTimeout = 300;
            if (!string.IsNullOrEmpty(userId)) db.AddInParameter(dbCommand, "@UserID", DbType.String, userId);
            if (!string.IsNullOrEmpty(CorpPropCode)) db.AddInParameter(dbCommand, "@PropertyID", DbType.String, CorpPropCode);
            if (fromDate.HasValue) db.AddInParameter(dbCommand, "@FromDate", DbType.Date, fromDate);
            if (toDate.HasValue) db.AddInParameter(dbCommand, "@ToDate", DbType.Date, toDate);
            db.AddInParameter(dbCommand, "@TranID", DbType.Int64, TranID);
            try
            {
                db.ExecuteNonQuery(dbCommand);
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        UserTransactionLogs data = new UserTransactionLogs();
                        data.UserTransactionLogId = DataParser.GetSafeLong(reader, "ID", 0);
                        data.TransactionDate = DataParser.GetSafeDateTime(reader, "TransactionDate", DateTime.MinValue);
                        data.PlayerID = (DataParser.GetSafeString(reader, "PlayerID", string.Empty)).Trim();
                        data.Transaction = DataParser.GetSafeString(reader, "Transaction", string.Empty);
                        data.UserId = DataParser.GetSafeString(reader, "UserId", string.Empty);
                        data.PropertyName = DataParser.GetSafeString(reader, "PropertyName", string.Empty);
                        data.HasChild = DataParser.GetSafeBool(reader, "HasChild", false);
                        if (data.HasChild)
                        {
                            List<UserTransactionLogDetails> objUserTransList = new List<UserTransactionLogDetails>();
                            objUserTransList.Add(new UserTransactionLogDetails());
                            data.Transactions = objUserTransList;
                        }

                        objList.Add(data);
                    }
                    reader.NextResult();
                    // Get the second resultset containing the detail rows
                    
                        while (reader.Read())
                        {
                            var data = new UserTransactionLogDetails();
                            data.From = DataParser.GetSafeString(reader, "From", string.Empty);
                            data.To = DataParser.GetSafeString(reader, "To", string.Empty);
                            data.ApprovedBy = DataParser.GetSafeString(reader, "ApprovedBy", string.Empty);

                            var logdetails = objList.First();
                            if (logdetails.Transactions == null)
                                logdetails.Transactions = new List<UserTransactionLogDetails>();

                            logdetails.Transactions.RemoveAt(0);
                            logdetails.Transactions.Add(data);
                        }                    

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetTransactionLog", "UserTransactionLogDAL", ex.Message);
            }
            return objList;
        }

        public static List<string> GetUserIds()
        {
            List<string> objList = new List<string>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_X_UserTransactionLog_GetUserID");

            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        objList.Add(DataParser.GetSafeString(reader, "UserId", string.Empty));
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetUsersId", "UserTransactionLogDAL", ex.Message);
            }
            return objList;
        }

        public static DataSet GetUsers()
        {
            DataSet ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_UserLogin_Sel");
            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds;
        }
    }
}

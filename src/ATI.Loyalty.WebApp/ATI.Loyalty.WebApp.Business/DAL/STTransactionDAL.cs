using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Practices.EnterpriseLibrary.Data;
using ATI.Loyalty.WebApp.Entity;
using System.Data;
using ATI.Loyalty.Rewards.DAL.Utilities;
using ATI.Loyalty.Common.Shared;

namespace ATI.Loyalty.WebApp.Business
{
    public class STTransactionDAL
    {
        Database db;

        public STTransactionDAL()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
        }

        public long TransactionInsert(STTransaction one)
        {
            var cmd = db.GetStoredProcCommand(DBSP.USP_UC_ST_Transaction_Insert);
            if (one.MessageID != 0) db.AddInParameter(cmd, "@MessageID", DbType.Int64, one.MessageID);
            if (one.PropertyID != 0) db.AddInParameter(cmd, "@PropertyID", DbType.Int64, one.PropertyID);
            if (one.PlayerID != 0) db.AddInParameter(cmd, "@PlayerID", DbType.Int64, one.PlayerID);
            db.AddInParameter(cmd, "@PlayerMod", DbType.Int32, one.PlayerMod);
            db.AddInParameter(cmd, "@TransactionDateTime", DbType.DateTime, DateTime.Now);
            db.AddInParameter(cmd, "@GameDateTime", DbType.DateTime, DateTime.Now);
            db.AddInParameter(cmd, "@MessageVersion", DbType.String, one.MessageVersion);
            db.AddInParameter(cmd, "@TransactionType", DbType.String, one.TransactionType);
            db.AddInParameter(cmd, "@CreatedBy", DbType.String, one.CreatedBy);
            db.AddInParameter(cmd, "@CreatedDate", DbType.DateTime, DateTime.Now);
            db.AddInParameter(cmd, "@UniversalPlayerID", DbType.String, one.UniversalPlayerID);
            db.AddInParameter(cmd, "@PropertyCode", DbType.String, one.PropertyCode);
            db.AddInParameter(cmd, "@Priority", DbType.Int32, one.Priority);

            long result = 0;

            try
            {
                using (IDataReader reader = db.ExecuteReader(cmd))
                {
                    while (reader.Read())
                    {
                        result = SafeDataUtil.SafeInt(reader["Result"]);
                    }
                }
            }
            catch (Exception)
            {
            }
            return result;
        }
        public long TransactionControlInsert(STTransactionControl one)
        {
            var cmd = db.GetStoredProcCommand(DBSP.USP_uc_st_transactioncontrol_insert);

            db.AddInParameter(cmd, "@TransactionID", DbType.Int64, one.TransactionID);
            db.AddInParameter(cmd, "@RowStatus", DbType.String, one.RowStatus);
            db.AddInParameter(cmd, "@TransactionDateTime", DbType.DateTime, one.TransactionDateTime);
            db.AddInParameter(cmd, "@StartedDateTime", DbType.DateTime, one.StartedDateTime);

            long result = 0;

            try
            {
                using (IDataReader reader = db.ExecuteReader(cmd))
                {
                    while (reader.Read())
                    {
                        result = SafeDataUtil.SafeInt(reader["Result"]);
                    }
                }
            }
            catch (Exception)
            {
            }
            return result;
        }
        public long GetNewSequenceNumber()
        {
            var cmd = db.GetStoredProcCommand(DBSP.USP_UC_X_GetNewSequenceNumber);

            long result = 0;

            try
            {
                using (IDataReader reader = db.ExecuteReader(cmd))
                {
                    while (reader.Read())
                    {
                        result = SafeDataUtil.SafeLong(reader["NewSeqValue"]);
                    }
                }
            }
            catch (Exception)
            {
            }
            return result;
        }
        public string GetPropertyCode(long propertyID)
        {
            var cmd = db.GetStoredProcCommand(DBSP.USP_UC_X_GetPropertyByID);
            db.AddInParameter(cmd, "@PropertyID", DbType.Int64, propertyID);

            string result = "";

            try
            {
                using (IDataReader reader = db.ExecuteReader(cmd))
                {
                    while (reader.Read())
                    {
                        result = SafeDataUtil.SafeString(reader["CorpProp"]);
                    }
                }
            }
            catch (Exception)
            {
            }
            return result;
        }
        public int GetPriorityForTransaction(string transactionType)
        {
            var cmd = db.GetStoredProcCommand(DBSP.USP_UC_X_InboundTransactionType_GetFirst);
            db.AddInParameter(cmd, "@TransactionType", DbType.String, transactionType);

            int result = 0;

            try
            {
                using (IDataReader reader = db.ExecuteReader(cmd))
                {
                    while (reader.Read())
                    {
                        result = SafeDataUtil.SafeInt(reader["Priority"]);
                    }
                }
            }
            catch (Exception)
            {
            }
            return result;
        }

        public List<TierResetStatus> GetTierResetStatus(string ADGroupList)
        {
            var cmd = db.GetStoredProcCommand(DBSP.USP_UC_ST_TierReset_GetStatus);

            List<TierResetStatus> result = new List<TierResetStatus>();
            db.AddInParameter(cmd, "@ADGroupList", DbType.String, ADGroupList);

            try
            {
                using (IDataReader reader = db.ExecuteReader(cmd))
                {
                    while (reader.Read())
                    {
                        TierResetStatus one = new TierResetStatus();
                        one.PropertyID = SafeDataUtil.SafeLong(reader["PropertyID"]);
                        one.PropertyName = SafeDataUtil.SafeString(reader["PropertyName"]);
                        one.CreatedBy = SafeDataUtil.SafeString(reader["CreatedBy"]);
                        one.UpdatedBy = SafeDataUtil.SafeString(reader["UpdatedBy"]);
                        one.StatusName = SafeDataUtil.SafeString(reader["StatusName"]);
                        if (reader["LastPollTime"] != DBNull.Value) one.LastPollTime = Convert.ToDateTime(reader["LastPollTime"]);
                        if (reader["StartTime"] != DBNull.Value) one.StartTime = Convert.ToDateTime(reader["StartTime"]);
                        if (reader["LastTierReset"] != DBNull.Value) one.LastTierReset = Convert.ToDateTime(reader["LastTierReset"]);
                        one.CreatedDate = SafeDataUtil.SafeDateTime(reader["CreatedDate"]);
                        one.UpdatedDate = reader["UpdatedDate"] != DBNull.Value ?  SafeDataUtil.SafeDateTime(reader["UpdatedDate"]) : (DateTime?)null;
                        one.Status = SafeDataUtil.SafeInt(reader["Status"]);
                        result.Add(one);
                    }
                }
            }
            catch (Exception)
            {
            }
            return result;
        }
    }
}
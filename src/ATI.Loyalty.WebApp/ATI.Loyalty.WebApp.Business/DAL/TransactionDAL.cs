using System;
using System.Collections.Generic;
using ATI.Loyalty.Rewards.DAL;
using Microsoft.Practices.EnterpriseLibrary.Data;
using Entity;
using System.Data.Common;
using System.Data;
using ATI.Loyalty.WebApp.Utitlity;
using ATI.Loyalty.Common.Shared;

namespace BUSINESS.DAL
{
    public class TransactionDAL
    {
        Database db;
        LogDAL logger = null;

        public TransactionDAL()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            logger = new LogDAL();
        }

        public List<InboundTransaction> GetInboundTransactionList(long? InboundTransactionID)
        {
            List<InboundTransaction> list = new List<InboundTransaction>();

            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_InboundTransactionTypeGet");
            db.AddInParameter(dbCommand, "@InboundTransactionTypeID", DbType.Int64, InboundTransactionID);

            try
            {
                using (IDataReader reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new InboundTransaction();
                        data.ID = reader.GetInt64(reader.GetOrdinal("InboundTransactionTypeID"));
                        data.Name = DataParser.GetSafeString(reader, "TransactionType", "");
                        data.Priority = DataParser.GetSafeInt(reader, "Priority", 1);
                        list.Add(data);
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("TransactionDAL", "GetInboundTransactionList", ex);
            }

            return list;
        }

        public long UpdateInboundTransaction(long InboundTransactionTypeID, string TransactionType, int Priority)
        {
            long numSaved = -1;

            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_InboundTransactionTypeUpdate");
            db.AddInParameter(dbCommand, "@InboundTransactionTypeID", DbType.Int64, InboundTransactionTypeID);
            db.AddInParameter(dbCommand, "@TransactionType", DbType.String, TransactionType);
            db.AddInParameter(dbCommand, "@Priority", DbType.Int32, Priority);

            try
            {
                using (IDataReader reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        numSaved = reader.GetInt64(reader.GetOrdinal("RESULT"));
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("TransactionDAL", "UpdateInboundTransaction", ex);
                numSaved = -1;
            }

            return numSaved;
        }

        public List<OutboundTransaction> GetOutboundTransactionList(long? OutboundTransactionID)
        {
            List<OutboundTransaction> list = new List<OutboundTransaction>();

            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_OutboundTransactionTypeGet");
            db.AddInParameter(dbCommand, "@OutboundTransactionTypeID", DbType.Int64, OutboundTransactionID);

            try
            {
                using (IDataReader reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new OutboundTransaction();
                        data.ID = reader.GetInt64(reader.GetOrdinal("OutboundTransactionTypeID"));
                        data.Name = DataParser.GetSafeString(reader, "TransactionTypeName", "");
                        data.TimeToLive = DataParser.GetSafeInt(reader, "TimeToLive", 1);
                        data.Active = DataParser.GetSafeBool(reader, "Active", false);
                        list.Add(data);
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("TransactionDAL", "GetOutboundTransactionList", ex);
            }

            return list;
        }

        public long UpdateOutboundTransaction(long OutboundTransactionTypeID, string TransactionTypeName, int TimeToLive)
        {
            long numSaved = -1;

            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_OutboundTransactionTypeUpdate");
            db.AddInParameter(dbCommand, "@OutboundTransactionTypeID", DbType.Int64, OutboundTransactionTypeID);
            db.AddInParameter(dbCommand, "@TransactionTypeName", DbType.String, TransactionTypeName);
            db.AddInParameter(dbCommand, "@TimeToLive", DbType.Int32, TimeToLive);

            try
            {
                using (IDataReader reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        numSaved = reader.GetInt64(reader.GetOrdinal("RESULT"));
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("TransactionDAL", "UpdateOutboundTransaction", ex);
                numSaved = -1;
            }

            return numSaved;
        }


        public (long,decimal) GetTransactionToVoid(long? GroupTransactionID, long? EBTransactionID)
        {
            long transactionId = -1;
            decimal amount = 0;
            DbCommand dbCommand = db.GetStoredProcCommand("[Groups].[usp_GroupTransactionToVoid_sel]");

            db.AddInParameter(dbCommand, "@GroupTransactionID", DbType.Int64, GroupTransactionID);
            db.AddInParameter(dbCommand, "@EBTransactionID", DbType.String, EBTransactionID);
            try
            {
                using (IDataReader reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        transactionId = reader.GetInt64(reader.GetOrdinal("TransactionID"));
                        amount = reader.GetDecimal(reader.GetOrdinal("Amount"));
                    }

                    reader.Close();
                }

            }
            catch (Exception ex)
            {
                logger.InsertLog("TransactionDAL", "GetTransactionToVoid", ex);

                transactionId = -1;
            }

            return (transactionId,amount);
        }
    }
}
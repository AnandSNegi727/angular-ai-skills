using BUSINESS.Config;
using BUSINESS.DAL.Interface;
using BUSINESS.ExtendedBucketModels;
using ATI.Loyalty.WebApp.Business;
using Serilog;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace BUSINESS.DAL
{
    public class TransactionTypeDal : ITransactionTypeDal
    {
        private readonly ILogger _logger;

        public TransactionTypeDal(ILogger logger)
        {
            _logger = logger;
        }

        public TransactionTypeDal() { }

        public string GetDateTimeOffSet()
        {
            string dateTimeOffSet = string.Empty;
            try
            {
                _logger?.Information("GetDateTimeOffSet executing...");

                using (SqlConnection connection = new SqlConnection(ConnectionString.LoyaltyConnectionString))
                {
                    using (SqlCommand sqlCommand = new SqlCommand { CommandText = "dbo.usp_DBServerOffset_sel", CommandType = CommandType.StoredProcedure, Connection = connection })
                    {
                        if (sqlCommand.Connection.State != ConnectionState.Open)
                        {
                            sqlCommand.Connection.Open();
                        }
                        object offset = sqlCommand.ExecuteScalar();
                        dateTimeOffSet = offset.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
            return dateTimeOffSet;
        }

        public List<TransactionTypes> GetTransactionTypes(bool IsEarning = false)
        {
            List<TransactionTypes> types = new List<TransactionTypes>();
            IDataReader reader = null;
            _logger?.Information("GetTransactionTypes executing...");

            using (SqlConnection connection = new SqlConnection(ConnectionString.LoyaltyConnectionString))
            {
                using (SqlCommand sqlCommand = new SqlCommand { CommandText = "dbo.usp_TransactionTypes_sel", CommandType = CommandType.StoredProcedure, Connection = connection })
                {
                    if (sqlCommand.Connection.State != ConnectionState.Open)
                    {
                        sqlCommand.Connection.Open();
                    }
                    reader = sqlCommand.ExecuteReader();

                    using (reader)
                    {
                        while (reader.Read())
                        {
                            TransactionTypes type = new TransactionTypes();
                            type.TransactionTypeID = Convert.ToInt32(reader["TransactionTypeID"]);
                            type.Name = (reader["Name"] == DBNull.Value) ? string.Empty : Convert.ToString(reader["Name"]);
                            type.Description = (reader["Description"] == DBNull.Value) ? string.Empty : Convert.ToString(reader["Description"]);
                            type.LedgerType = Convert.ToChar(reader["LedgerType"]);
                            types.Add(type);
                        }
                    }
                }
            }

            if (IsEarning)
            {
                types = types?.FindAll(x => x.Name.ToUpper() == "EARNING" || x.Name.ToUpper() == "ADJUSTMENT");
            }
            return types;
        }

        public List<TransactionTypes> GetTransactionInitiators()
        {
            List<TransactionTypes> lstTransactionType = new List<TransactionTypes>();
            IDataReader reader = null;
            _logger?.Information("GetTransactionInitiators executing...");

            using (SqlConnection connection = new SqlConnection(ConnectionString.LoyaltyConnectionString))
            {
                using (SqlCommand sqlCommand = new SqlCommand { CommandText = "dbo.usp_TransactionInitiators_sel", CommandType = CommandType.StoredProcedure, Connection = connection })
                {
                   // sqlCommand.Parameters.Add(new SqlParameter { ParameterName = "@IsVisible", DbType = DbType.Boolean, SqlValue = true });
                    if (sqlCommand.Connection.State != ConnectionState.Open)
                    {
                        sqlCommand.Connection.Open();
                    }
                    reader = sqlCommand.ExecuteReader();

                    using (reader)
                    {
                        while (reader.Read())
                        {
                            TransactionTypes type = new TransactionTypes();
                            type.TransactionTypeID = Convert.ToInt32(reader["TransactionInitiatorID"]);
                            type.Name = (reader["Name"] == DBNull.Value) ? string.Empty : Convert.ToString(reader["Name"]);
                            type.Description = (reader["Description"] == DBNull.Value) ? string.Empty : Convert.ToString(reader["Description"]);
                            type.IsVisible = (reader["IsVisible"] == DBNull.Value) ? false : Convert.ToBoolean(reader["IsVisible"]);
                            lstTransactionType.Add(type);
                        }
                    }
                }
            }
            return lstTransactionType;
        }


        public List<TransactionTypes> GetPatronBalanceReportTransactions(bool IsEarning = false)
        {
            List<TransactionTypes> types = new List<TransactionTypes>();
            IDataReader reader = null;
            _logger?.Information("GetTransactionTypes executing...");

            using (SqlConnection connection = new SqlConnection(ConnectionString.LoyaltyConnectionString))
            {
                using (SqlCommand sqlCommand = new SqlCommand { CommandText = "dbo.usp_PatronBalanceReportTransactionSource_sel", CommandType = CommandType.StoredProcedure, Connection = connection })
                {
                    if (sqlCommand.Connection.State != ConnectionState.Open)
                    {
                        sqlCommand.Connection.Open();
                    }
                    reader = sqlCommand.ExecuteReader();

                    using (reader)
                    {
                        while (reader.Read())
                        {
                            TransactionTypes type = new TransactionTypes();
                            type.TransactionTypeID = Convert.ToInt32(reader["TransactionSourceID"]);
                            type.Name = (reader["TransactionSourceName"] == DBNull.Value) ? string.Empty : Convert.ToString(reader["TransactionSourceName"]);
                            types.Add(type);
                        }
                    }
                }
            }
            return types;
        }
    }
}


using Ati.Buckets.Models.TVParameters;
using Entity;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.Rewards.DAL.Utilities;
using ATI.Loyalty.Common.Shared;
using Microsoft.Practices.EnterpriseLibrary.Data;
using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Configuration;

namespace BUSINESS.DAL
{
    public class DeliveryPlayerEnrollmentDAL : IDeliveryPlayerEnrollmentDAL
    {
        readonly Database _db;
        readonly LogDAL _logger;


        public DeliveryPlayerEnrollmentDAL()
        {
          DatabaseProviderFactory factory = new DatabaseProviderFactory();
          _db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
           _logger = new LogDAL();
        }
        public long GetUserTransactionLogTypeId(string userTransactionLogType)
        {
            long userTransactionLogTypeId = 0;
            try
            {
                DbCommand dbCommand = _db.GetStoredProcCommand("dbo.usp_UserTransactionLogType_sel");
                List<UserLogTransactionType> userLogTransactionTypes = new List<UserLogTransactionType>();
                using (var reader = _db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        UserLogTransactionType userLogTransactionType = new UserLogTransactionType();
                        userLogTransactionType.ID = SafeDataUtil.SafeLong(reader["ID"]);
                        userLogTransactionType.Name = SafeDataUtil.SafeString(reader["Name"]);
                        userLogTransactionTypes.Add(userLogTransactionType);
                    }

                    if(userLogTransactionTypes != null && userLogTransactionTypes.Any())
                    {
                        userTransactionLogTypeId = userLogTransactionTypes.Where(x => x.Name == userTransactionLogType).FirstOrDefault().ID;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.InsertLog("DeliveryPlayerEnrollmentDAL", "GetUserTransactionLogTypeId", ex);
                throw;
            }
            return userTransactionLogTypeId;
        }

        public void AddUserPlayerTransactionLog(long userTransactionTypeId, long propertyId, int weekNo, IEnumerable<UserTransactionLogDetail> userTransactionLogDetail, string userId)
        {
                try
                {
                    string strConnectionString = WebConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ConnectionString;

                    using (var objSqlCon = new SqlConnection(strConnectionString))
                    {
                        SqlCommand sqlCommand = new SqlCommand("dbo.usp_UC_X_UserTransactionLog_Insert", objSqlCon);
                        sqlCommand.CommandType = CommandType.StoredProcedure;
                        SqlParameter tvpParam = sqlCommand.Parameters.AddWithValue("@UserTransactionLogDetail", CreateSqlDataRecords(userTransactionLogDetail));
                        tvpParam.SqlDbType = SqlDbType.Structured;

                        sqlCommand.Parameters.AddWithValue("@WeekNo", weekNo);
                        sqlCommand.Parameters.AddWithValue("@PropertyID", propertyId);
                        sqlCommand.Parameters.AddWithValue("@UserID", userId);
                        sqlCommand.Parameters.AddWithValue("@UserTransactionTypeID", userTransactionTypeId);

                        if (objSqlCon.State != ConnectionState.Open)
                            objSqlCon.Open();
                        sqlCommand.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                    _logger.InsertLog("DeliveryPlayerEnrollmentDAL", "AddUserPlayerTransactionLog", ex);

                }
        }


        private static IEnumerable<SqlDataRecord> CreateSqlDataRecords(IEnumerable<UserTransactionLogDetail> userTransactionLogDetails)
        {
            var sqlMetaData = new[]
           {
                new SqlMetaData("LogDetailID", SqlDbType.BigInt, true,false, System.Data.SqlClient.SortOrder.Unspecified, -1),
                new SqlMetaData("FieldName", SqlDbType.VarChar, SqlMetaData.Max),
                new SqlMetaData("From", SqlDbType.VarChar, SqlMetaData.Max),
                new SqlMetaData("To", SqlDbType.VarChar, SqlMetaData.Max),
                new SqlMetaData("PlayerID", SqlDbType.BigInt),
            };

            foreach (var value in userTransactionLogDetails ?? Enumerable.Empty<UserTransactionLogDetail>())
            {
                var record = new SqlDataRecord(sqlMetaData);
                record.SetInt64(0, value.LogDetailId);
                record.SetString(1, value.FieldName);
                record.SetString(2, value.From);
                record.SetString(3, value.To);
                record.SetInt64(4, value.PlayerId);
                yield return record;
            }
        }
    }
}
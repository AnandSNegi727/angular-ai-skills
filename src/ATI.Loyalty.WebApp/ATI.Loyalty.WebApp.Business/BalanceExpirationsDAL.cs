using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using System.Web.Configuration;
using Ati.Buckets.Models.BO;
using BUSINESS.DAL;
using BUSINESS.Interfaces;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Business;
using Microsoft.Practices.EnterpriseLibrary.Data;


namespace BUSINESS
{
    public class BalanceExpirationsDAL : IBalanceExpirationDAL
    {
        private readonly LogDAL _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="BalanceExpirationsDAL"/> class.
        /// </summary>
        public BalanceExpirationsDAL()
        {

            _logger = new LogDAL();
        }
        /// <summary>
        /// Save and upadate balance expiration exceptions
        /// </summary>
        /// <param name="balanceExpirations">Balance expiration exceptions details</param>
        /// <returns>result, save or update</returns>
        public int ApplyExceptions(BalanceExpiration balanceExpirations)
        {
            using (TransactionScope scope = new TransactionScope())
            {
                try
                {
                    string strConnectionString = WebConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ConnectionString;

                    using (var objSqlCon = new SqlConnection(strConnectionString))
                    {
                        SqlCommand sqlCommand = new SqlCommand("dbo.usp_BalanceExpirationExceptions_mrg", objSqlCon);
                        sqlCommand.CommandType = CommandType.StoredProcedure;
                        sqlCommand.Parameters.AddWithValue("@PlayerID", balanceExpirations.PlayerId);
                        sqlCommand.Parameters.AddWithValue("@PropertyID", balanceExpirations.PropertyId);
                        sqlCommand.Parameters.AddWithValue("@UserId", balanceExpirations.UserId);
                        sqlCommand.Parameters.AddWithValue("@InterfaceID", balanceExpirations.InterFaceId);

                        DataTable tvpDatatable = new DataTable();
                        tvpDatatable.Columns.Add("BucketViewID", typeof(short));
                        if (balanceExpirations.BucketViewIds!=null && balanceExpirations.BucketViewIds.Count > 0)
                        {                            
                            foreach (var bucket in balanceExpirations.BucketViewIds)
                            {
                                tvpDatatable.Rows.Add(bucket);
                            }
                        }
                        SqlParameter tvpParam = sqlCommand.Parameters.AddWithValue("@ExceptionBucketViews", tvpDatatable);
                        tvpParam.SqlDbType = SqlDbType.Structured;

                        if (objSqlCon.State != ConnectionState.Open)
                            objSqlCon.Open();
                        sqlCommand.ExecuteNonQuery();
                        scope.Complete();
                        return 1;
                    }
                }
                catch (Exception ex)
                {
                    ErrorLoggerDAL.ErrorLog("ApplyExceptions", this.GetType().Name, ex.Message);
                    scope.Complete();
                    return 0;
                }
            }

        }
        /// <summary>
        /// Gets the balance expiration exceptions by playerId.
        /// </summary>
        /// <param name="PlayerId">PlayerId.</param>
        /// <returns>reader</returns>
        public IDataReader GetExceptions(long PlayerId)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_BalanceExpirationExceptions_sel");
            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, PlayerId);
            try
            {
                return db.ExecuteReader(dbCommand);
            }
            catch (Exception ex)
            {
                _logger.InsertLog("GetExceptions", this.GetType().Name, ex);
                throw ex;
            }
        }
    }

}
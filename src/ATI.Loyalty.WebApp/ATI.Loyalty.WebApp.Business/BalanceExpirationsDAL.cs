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
    public class BalanceExpirationsDal : IBalanceExpirationDAL
    {
        private readonly LogDAL _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="BalanceExpirationsDal"/> class.
        /// </summary>
        public BalanceExpirationsDal()
        {

            _logger = new LogDAL();
        }
        /// <summary>
        /// Save and upadate balance expiration exceptions
        /// </summary>
        /// <param name="balanceExpiration">Balance expiration exceptions details</param>
        /// <returns>result, save or update</returns>
        public int ApplyExceptions(BalanceExpiration balanceExpiration)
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
                        sqlCommand.Parameters.AddWithValue("@PlayerID", balanceExpiration.PlayerId);
                        sqlCommand.Parameters.AddWithValue("@PropertyID", balanceExpiration.PropertyId);
                        sqlCommand.Parameters.AddWithValue("@UserId", balanceExpiration.UserId);
                        sqlCommand.Parameters.AddWithValue("@InterfaceID", balanceExpiration.InterFaceId);

                        DataTable tvpDatatable = new DataTable();
                        tvpDatatable.Columns.Add("BucketViewID", typeof(short));
                        if (balanceExpiration.BucketViewIds!=null && balanceExpiration.BucketViewIds.Count > 0)
                        {                            
                            foreach (var bucket in balanceExpiration.BucketViewIds)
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
                throw;
            }
        }
    }

}
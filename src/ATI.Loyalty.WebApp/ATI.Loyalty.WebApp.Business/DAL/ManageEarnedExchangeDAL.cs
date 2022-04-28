using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Entity;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data.Common;
using System.Data;
using HA.HALo.WebApp.Business;
using HA.HALo.WebApp.Utitlity;
using ATI.Loyalty.Common.Shared;
using System.Data.SqlClient;
using HA.Flex.DAL;

namespace BUSINESS.DAL
{
    public class ManageEarnedExchangeDAL
    {

        private readonly Database _db;
        private readonly LogDAL _logger;

        public ManageEarnedExchangeDAL()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            _db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            _logger = new LogDAL();
        }


        #region GetAllManageEarning

        public static List<ManageEarnedExchangeEntity> GetAllManageEarning()
        {
            var listOverflowEarning = new List<ManageEarnedExchangeEntity>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("Usp_UCXBucketConversion_sel");
            using (IDataReader reader = db.ExecuteReader(dbCommand))
            {
                while (reader.Read())
                {
                    var data = new ManageEarnedExchangeEntity();
                    data.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                    data.Name = DataParser.GetSafeString(reader, "Name", String.Empty);
                    data.Description = DataParser.GetSafeString(reader, "Description", string.Empty);
                    data.PropertyID = DataParser.GetSafeLong(reader, "PropertyID", 0);
                    data.FromBucketViewID = DataParser.GetSafeShort(reader, "FromBucketViewID", 0);
                    data.ToBucketViewID = DataParser.GetSafeShort(reader, "ToBucketViewID", 0);
                    data.Ratio = DataParser.GetSafeDecimal(reader, "Ratio", 0);
                    data.Active = DataParser.GetSafeBool(reader, "Active", false);

                    listOverflowEarning.Add(data);
                }
            }
            return listOverflowEarning;
        }

        #endregion

        #region Insert and Update Earning exchange
        public long SaveManageEarnedExchange(ManageEarnedExchangeEntity manageEarned)
        {
            long saved = 0;
            using (SqlConnection con = new SqlConnection(_db.ConnectionString))
            {
                SqlTransaction transaction;
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }
                transaction = con.BeginTransaction();
                try
                {
                    using (SqlCommand cmd = new SqlCommand("dbo.usp_UCXBucketConversion_Mrg", con, transaction))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;                        
                        cmd.Parameters.AddWithValue("@Name", manageEarned.Name);
                        cmd.Parameters.AddWithValue("@Description", manageEarned.Description);
                        if (manageEarned.PropertyID == null)
                        {
                            cmd.Parameters.AddWithValue("@PropertyID", DBNull.Value);
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@PropertyID", manageEarned.PropertyID);
                        } 
                        cmd.Parameters.AddWithValue("@FromBucketViewID", manageEarned.FromBucketViewID);
                        cmd.Parameters.AddWithValue("@ToBucketViewID", manageEarned.ToBucketViewID);
                        cmd.Parameters.AddWithValue("@Ratio", manageEarned.Ratio);
                        cmd.Parameters.AddWithValue("@Active", manageEarned.Active);
                        cmd.Parameters.AddWithValue("@UserID", manageEarned.UserId);
                        cmd.Parameters.AddWithValue("@MenuID", manageEarned.MenueId);                       

                        if (manageEarned.ID == 0)
                        {
                            SqlParameter BucketConversionID = new SqlParameter("@BucketConversionID", manageEarned.ID);
                            cmd.Parameters.Add(BucketConversionID);
                            BucketConversionID.Direction = ParameterDirection.Output;                           
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@BucketConversionID", manageEarned.ID);
                        }
                        cmd.ExecuteNonQuery();
                        var  obj = Convert.ToInt64(cmd.Parameters["@BucketConversionID"].Value);
                        if (!obj.Equals(null))
                        {
                            saved = (long)obj;                            
                            transaction.Commit();                            
                        }
                    }
                }
                catch (SqlException sqlException)
                {
                    if (sqlException.Number.Equals(90015))
                    {
                        return -100;
                    }
                    return 0;
                }
                catch (Exception ex)
                {
                    ErrorLoggerDAL.ErrorLog("InsertManageEarnedExchange", "ManageEarnedExchangeDAL", ex.Message);
                    transaction.Rollback();
                }
            }
                return saved;
            }
            #endregion

        }

    }
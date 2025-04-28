using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.Rewards.Data;
using ATI.Loyalty.WebApp.Business;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Reflection;

namespace BUSINESS.DAL
{
    public class ManageBaseReinvestmentDal
    {
        private readonly Database _db;
        private readonly LogDAL _logger;

        public ManageBaseReinvestmentDal()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            _db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            _logger = new LogDAL();
        }

        public List<LookupInfo> GetRatingTypeList()
        {
            List<LookupInfo> list = new List<LookupInfo>();

            DbCommand dbCommand = _db.GetStoredProcCommand("dbo.USP_UC_X_RatingType_Get");
            _db.AddInParameter(dbCommand, "@EarningRuleID", DbType.Int64, 0);

            try
            {
                using (var reader = _db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new LookupInfo();

                        data.ID = reader.GetInt64(reader.GetOrdinal("RatingTypeID"));
                        data.Name = reader.GetString(reader.GetOrdinal("RatingType"));

                        list.Add(data);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
                throw ex;
            }

            return list;
        }

        public List<LookupInfo> GetPropertyList()
        {
            List<LookupInfo> propertyList = new List<LookupInfo>();

            DbCommand dbCommand = _db.GetStoredProcCommand("dbo.USP_UC_X_Property_GetActive");

            try
            {
                using (var reader = _db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new LookupInfo();

                        data.ID = reader.GetInt64(reader.GetOrdinal("PropertyID"));
                        data.Name = reader.GetString(reader.GetOrdinal("PropertyName"));

                        propertyList.Add(data);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
                throw ex;
            }

            return propertyList;
        }

        public List<LookupInfo> GetAccrualBasisTypeList()
        {
            List<LookupInfo> list = new List<LookupInfo>();

            DbCommand dbCommand = _db.GetStoredProcCommand("RewardRule.usp_UC_X_AccrualBasisType_Get");
            _db.AddInParameter(dbCommand, "@ID", DbType.Int64, DBNull.Value);

            try
            {
                using (var reader = _db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new LookupInfo();

                        data.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                        data.Name = reader.GetString(reader.GetOrdinal("Name"));

                        list.Add(data);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
                throw ex;
            }

            return list;
        }

        public List<TheoWinRange> GetTheoWinRangeList(long? ID)
        {
            List<TheoWinRange> list = new List<TheoWinRange>();

            DbCommand dbCommand = _db.GetStoredProcCommand("RewardRule.usp_UC_X_TheoWinRange_Get");
            _db.AddInParameter(dbCommand, "@ID", DbType.Int64, ID);

            try
            {
                using (var reader = _db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new TheoWinRange();
                        data.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                        data.Name = reader.GetString(reader.GetOrdinal("Name"));
                        data.FromValue = reader.GetDecimal(reader.GetOrdinal("FromValue"));
                        data.ToValue = reader.GetDecimal(reader.GetOrdinal("ToValue"));
                        data.AndGreater = reader.GetBoolean(reader.GetOrdinal("AndGreater"));
                        data.Active = reader.GetBoolean(reader.GetOrdinal("Active"));
                        list.Add(data);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
                throw ex;
            }

            return list;
        }

        public List<BaseReinvestmentMatrix> GetBaseReinvestmentMatrixList(long? ID)
        {
            List<BaseReinvestmentMatrix> brmList = new List<BaseReinvestmentMatrix>();

            DbCommand dbCommand = _db.GetStoredProcCommand("RewardRule.usp_UC_X_BaseReinvestmentMatrix_Get");
            _db.AddInParameter(dbCommand, "@ID", DbType.Int64, ID);

            try
            {
                using (var reader = _db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new BaseReinvestmentMatrix();

                        data.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                        data.BaseReinvestmentID = reader.GetInt64(reader.GetOrdinal("BaseReinvestmentID"));
                        data.TheoWinRangeID = reader.GetInt64(reader.GetOrdinal("TheoWinRangeID"));
                        data.TierID = reader.GetInt64(reader.GetOrdinal("TierID"));
                        data.ReinvestmentValue = reader.GetDecimal(reader.GetOrdinal("ReinvestmentValue"));
                        data.Active = reader.GetBoolean(reader.GetOrdinal("Active"));

                        data.ColName = reader.GetString(reader.GetOrdinal("ColName"));
                        data.RowName = reader.GetString(reader.GetOrdinal("RowName"));
                        brmList.Add(data);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
                throw ex;
            }

            return brmList;
        }

        public DataSet GetBaseReinvestmentGameCodeList(bool isAll, long? BaseTypeId = null)
        {
            var ds = new DataSet();
            DbCommand dbCommand;
            try
            {
                if (isAll)
                {
                    dbCommand = _db.GetStoredProcCommand("RewardRule.USP_UC_X_GameCode_GetActive");
                }
                else
                {
                    dbCommand = _db.GetStoredProcCommand("RewardRule.usp_UCXBaseReinvestmentGameCode_sel");
                    _db.AddInParameter(dbCommand, "@BaseReinvestmentID", DbType.Int64, BaseTypeId);
                }
                ds = _db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
                throw ex;
            }
            return ds;
        }

        public DataSet GetAllManageBaseConfiguration(long? BaseTypeId = null)
        {
            var ds = new DataSet();
            try
            {
                DbCommand dbCommand = _db.GetStoredProcCommand("RewardRule.usp_UCXBaseReinvestment_sel");
                _db.AddInParameter(dbCommand, "@ID", DbType.Int64, BaseTypeId);
                ds = _db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
                throw ex;
            }
            return ds;

        }

        public long ManageConfiguration_InsAndUpdate(BaseReinvestment baseReinvestment, DataTable gameCodes, Int32 userId, out string baseReinvestId)
        {
            SqlConnection con = new SqlConnection(_db.ConnectionString);
            SqlTransaction transaction;
            baseReinvestId = string.Empty;
            long saved = 0;
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            transaction = con.BeginTransaction();
            try
            {
                using (SqlCommand cmd = new SqlCommand("RewardRule.usp_UCXBaseReinvestment_mrg", con, transaction))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlParameter parameter = new SqlParameter("@ID", SqlDbType.BigInt, 250)
                    {
                        Direction = ParameterDirection.InputOutput
                    };
                    if (baseReinvestment.ID.Equals(-1))
                    {
                        parameter.Value = DBNull.Value;
                    }
                    else
                    {
                        parameter.Value = baseReinvestment.ID;
                    }
                    cmd.Parameters.Add(parameter);
                    cmd.Parameters.AddWithValue("@Name", baseReinvestment.Name);
                    cmd.Parameters.AddWithValue("@FromDate", baseReinvestment.FromDate);
                    cmd.Parameters.AddWithValue("@ToDate", baseReinvestment.ToDate);
                    cmd.Parameters.AddWithValue("@RatingTypeID", baseReinvestment.RatingTypeID);
                    cmd.Parameters.AddWithValue("@AccrualBucketID", baseReinvestment.AccrualBucketID);
                    cmd.Parameters.AddWithValue("@AccrualBasisTypeID", baseReinvestment.AccrualBasisTypeID);
                    cmd.Parameters.AddWithValue("@Trips", baseReinvestment.Trips);
                    cmd.Parameters.AddWithValue("@Months", baseReinvestment.Months);
                    cmd.Parameters.AddWithValue("@Active", baseReinvestment.Active);
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    cmd.Parameters.AddWithValue("@PropertyID", baseReinvestment.PropertyID);
                    cmd.Parameters.AddWithValue("@GameCodes", gameCodes);


                    var obj = cmd.ExecuteNonQuery();

                    if (!obj.Equals(null))
                    {
                        transaction.Commit();
                        saved = (long)obj;
                        baseReinvestId = Convert.ToString(cmd.Parameters["@ID"].Value);
                    }
                }
            }
            catch (Exception ex)
            {
                if(ex.Message.ToString().Contains("Cannot insert duplicate key row in object 'FLX.UC_X_BaseReinvestment'"))
                {
                    saved = -100;
                }
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
                transaction.Rollback();
                con.Close();
            }
            return saved;
        }

        public long ManageMatrix_InsAndUpdate(long baseReinvestmentId, DataTable matrixDtble, Int32 userId)
        {
            SqlConnection con = new SqlConnection(_db.ConnectionString);
            SqlTransaction transaction;
            long saved = 0;
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            transaction = con.BeginTransaction();
            try
            {
                using (SqlCommand cmd = new SqlCommand("RewardRule.usp_UCXBaseReinvestmentMatrix_mrg", con, transaction))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@BaseReinvestmentID", baseReinvestmentId);
                    cmd.Parameters.AddWithValue("@BaseReinvestmentMatrix", matrixDtble);
                    cmd.Parameters.AddWithValue("@UserID", userId);
                    var obj = cmd.ExecuteNonQuery();

                    if (!obj.Equals(null))
                    {
                        transaction.Commit();
                        saved = (long)obj;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
                transaction.Rollback();
                con.Close();
            }
            return saved;
        }
    }
}
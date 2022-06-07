using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Practices.EnterpriseLibrary.Data;
using ATI.Loyalty.Rewards.Data;
using ATI.Loyalty.Doorman.Data;
using System.Data.Common;
using System.Data;
using ATI.Loyalty.Rewards.DAL.Utilities;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Rewards.DAL;

namespace ATI.Loyalty.Rewards.DAL
{
    public class PointToCashDAL
    {
        Database db;
        LogDAL logger = null;

        public const string ID = "ID";
        public const string NAME = "Name";
        public const string ACTIVE = "Active";
        public const string UPDATED_BY = "UpdatedBy";
        public const string SCHEDULETYPE_ID = "PointToCashScheduleTypeID";
        public const string TIER_ID = "TierID";
        public const string FACTOR = "Factor";
        public const string MIN_REDEMPTION_TRANS_VALUE = "MinRedemptionTransValue";
        public const string MAX_REDEMPTION_TRANS_VALUE = "MaxRedemptionTransValue";
        public const string MAX_DAILY_REDEMPTION_VALUE = "MaxDailyRedemptionValue";
        public const string DESCRIPTION = "Description";
        public const string BASIS = "Basis";

        public PointToCashDAL()
        {
            logger = new LogDAL();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
        }
        public List<LookupInfo> GetPointToCashScheduleTypeLookup()
        {
            List<LookupInfo> list = new List<LookupInfo>();
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_PointToCashScheduleType_Get");
            
            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new LookupInfo();
                        data.ID = reader.GetInt64(reader.GetOrdinal(ID));
                        data.Name = reader.GetString(reader.GetOrdinal(NAME));
                        list.Add(data);
                    }
                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("PointToCashDAL", "GetPointToCashScheduleTypeLookup", ex);
            }

            return list;
        }
        public List<LookupInfo> GetPointToCashExpirePeriodTypeLookup()
        {
            List<LookupInfo> list = new List<LookupInfo>();
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_PointToCashExpirePeriodType_Get");
            
            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new LookupInfo();
                        data.ID = reader.GetInt64(reader.GetOrdinal(ID));
                        data.Name = reader.GetString(reader.GetOrdinal(NAME));
                        list.Add(data);
                    }
                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("PointToCashDAL", "GetPointToCashExpirePeriodTypeLookup", ex);
            }

            return list;
        }

        #region PointToCashFixedSchedule
        public PointToCashFixedSchedule GetPointToCashFixedSchedule()
        {
            PointToCashFixedSchedule data = new PointToCashFixedSchedule();
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_PointToCashFixedSchedule_Get");
            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    if (reader.Read())
                    {
                        data.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                        data.FromDate = SafeDataUtil.SafeNullableDateTime(reader["FromDate"]);
                        data.ToDate = SafeDataUtil.SafeDateTime(reader["ToDate"]);
                        data.Active = reader.GetBoolean(reader.GetOrdinal(ACTIVE));
                    }
                    else
                    {
                        data.ID = -1;
                        data.Active = true;
                    }
                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("PointToCashDAL", "GetPointToCashFixedSchedule", ex);
            }
            return data;
        }
        public PointToCashFixedSchedule updatePointToCashFixedSchedule(PointToCashFixedSchedule one, DbTransaction transaction = null)
        {
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_PointToCashFixedSchedule_Update");
            db.AddInParameter(dbCommand, "@FromDate", DbType.DateTime, one.FromDate);
            db.AddInParameter(dbCommand, "@ToDate", DbType.DateTime, one.ToDate);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, one.UpdatedBy);

            try
            {
                if (transaction == null)
                {

                    using (IDataReader reader = db.ExecuteReader(dbCommand))
                    {
                        while (reader.Read())
                        {
                            one.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                        }
                    }
                }
                else
                {
                    using (IDataReader reader = db.ExecuteReader(dbCommand, transaction))
                    {
                        while (reader.Read())
                        {
                            one.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("PointToCashFixedScheduleDAL", "updatePointToCashFixedSchedule", ex);
            }

            return one;
        }
        public PointToCashFixedSchedule insertPointToCashFixedSchedule(PointToCashFixedSchedule one, DbTransaction transaction = null)
        {
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_PointToCashFixedSchedule_Insert");
            db.AddInParameter(dbCommand, "@FromDate", DbType.DateTime, one.FromDate);
            db.AddInParameter(dbCommand, "@ToDate", DbType.DateTime, one.ToDate);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, one.Active);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, one.UpdatedBy);
            try
            {
                if (transaction == null)
                {

                    using (IDataReader reader = db.ExecuteReader(dbCommand))
                    {
                        while (reader.Read())
                        {
                            one.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                        }
                    }
                }
                else
                {
                    using (IDataReader reader = db.ExecuteReader(dbCommand, transaction))
                    {
                        while (reader.Read())
                        {
                            one.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("PointToCashFixedScheduleDAL", "insertPointToCashFixedSchedule", ex);
            }
            return one;
        }
        public bool deletePointToCashFixedSchedule(PointToCashFixedSchedule one, DbTransaction transaction = null)
        {
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_PointToCashFixedSchedule_Delete");
            db.AddInParameter(dbCommand, "@ID", DbType.Int64, one.ID);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, one.UpdatedBy);
            try
            {
                if (transaction == null)
                {
                    db.ExecuteNonQuery(dbCommand);
                }
                else
                {
                    db.ExecuteNonQuery(dbCommand, transaction);
                }
                return true;
            }
            catch (Exception ex)
            {
                logger.InsertLog("PointToCashFixedScheduleDAL", "deletePointToCashFixedSchedule", ex);
            }

            return false;
        }
        #endregion

        #region PointToCashRelativeSchedule
        public PointToCashRelativeSchedule GetPointToCashRelativeSchedule()
        {
            PointToCashRelativeSchedule data = new PointToCashRelativeSchedule();
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_PointToCashRelativeSchedule_Get");
            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    if (reader.Read())
                    {
                        data.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                        data.Expire = SafeDataUtil.SafeInt(reader["Expire"]);
                        data.ExpirePeriodTypeID = SafeDataUtil.SafeLong(reader["ExpirePeriodTypeID"]);
                        data.Active = reader.GetBoolean(reader.GetOrdinal(ACTIVE));
                    }
                    else
                    {
                        data.ID = -1;
                        data.Active = true;
                    }
                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("PointToCashDAL", "GetPointToCashRelativeSchedule", ex);
            }
            return data;
        }
        public PointToCashRelativeSchedule updatePointToCashRelativeSchedule(PointToCashRelativeSchedule one, DbTransaction transaction = null)
        {
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_PointToCashRelativeSchedule_Update");
            db.AddInParameter(dbCommand, "@Expire", DbType.Int32, one.Expire);
            db.AddInParameter(dbCommand, "@ExpirePeriodTypeID", DbType.Int64, one.ExpirePeriodTypeID);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, one.UpdatedBy);

            try
            {
                if (transaction == null)
                {

                    using (IDataReader reader = db.ExecuteReader(dbCommand))
                    {
                        while (reader.Read())
                        {
                            one.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                        }
                    }
                }
                else
                {
                    using (IDataReader reader = db.ExecuteReader(dbCommand, transaction))
                    {
                        while (reader.Read())
                        {
                            one.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("PointToCashRelativeScheduleDAL", "updatePointToCashRelativeSchedule", ex);
            }

            return one;
        }
        public PointToCashRelativeSchedule insertPointToCashRelativeSchedule(PointToCashRelativeSchedule one, DbTransaction transaction = null)
        {
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_PointToCashRelativeSchedule_Insert");
            db.AddInParameter(dbCommand, "@Expire", DbType.Int32, one.Expire);
            db.AddInParameter(dbCommand, "@ExpirePeriodTypeID", DbType.Int64, one.ExpirePeriodTypeID);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, one.Active);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, one.UpdatedBy);
            try
            {
                if (transaction == null)
                {

                    using (IDataReader reader = db.ExecuteReader(dbCommand))
                    {
                        while (reader.Read())
                        {
                            one.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                        }
                    }
                }
                else
                {
                    using (IDataReader reader = db.ExecuteReader(dbCommand, transaction))
                    {
                        while (reader.Read())
                        {
                            one.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("PointToCashRelativeScheduleDAL", "insertPointToCashRelativeSchedule", ex);
            }
            return one;
        }
        public bool deletePointToCashRelativeSchedule(PointToCashRelativeSchedule one, DbTransaction transaction = null)
        {
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_PointToCashRelativeSchedule_Delete");
            db.AddInParameter(dbCommand, "@ID", DbType.Int64, one.ID);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, one.UpdatedBy);
            try
            {
                if (transaction == null)
                {
                    db.ExecuteNonQuery(dbCommand);
                }
                else
                {
                    db.ExecuteNonQuery(dbCommand, transaction);
                }
                return true;
            }
            catch (Exception ex)
            {
                logger.InsertLog("PointToCashRelativeScheduleDAL", "deletePointToCashRelativeSchedule", ex);
            }

            return false;
        }
        #endregion

        #region PointToCash
        public PointToCash GetPointToCash()
        {
            PointToCash data = new PointToCash();
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_PointToCash_Get");
            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    if (reader.Read())
                    {
                        data.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                        data.PointToCashScheduleTypeID = reader.GetInt64(reader.GetOrdinal(SCHEDULETYPE_ID));
                        data.Active = reader.GetBoolean(reader.GetOrdinal(ACTIVE));
                    }
                    else
                    {
                        data.ID = -1;
                        data.Active = true;
                    }
                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("PointToCashDAL", "GetPointToCashList", ex);
            }
            return data;
        }
        private PointToCash updatePointToCash(PointToCash one, DbTransaction transaction = null)
        {
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_PointToCash_Update");
            db.AddInParameter(dbCommand, "@PointToCashScheduleTypeID", DbType.Int64, one.PointToCashScheduleTypeID);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, one.UpdatedBy);

            try
            {
                if (transaction == null)
                {

                    using (IDataReader reader = db.ExecuteReader(dbCommand))
                    {
                        while (reader.Read())
                        {
                            one.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                        }
                    }
                }
                else
                {
                    using (IDataReader reader = db.ExecuteReader(dbCommand, transaction))
                    {
                        while (reader.Read())
                        {
                            one.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                        }
                    }
                }                
            }
            catch (Exception ex)
            {
                logger.InsertLog("PointToCashDAL", "updatePointToCash", ex);
            }

            return one;
        }
        private PointToCash insertPointToCash(PointToCash one, DbTransaction transaction = null)
        {
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_PointToCash_Insert");
            db.AddInParameter(dbCommand, "@PointToCashScheduleTypeID", DbType.Int64, one.PointToCashScheduleTypeID);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, one.Active);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, one.UpdatedBy);
            try
            {
                if (transaction == null)
                {

                    using (IDataReader reader = db.ExecuteReader(dbCommand))
                    {
                        while (reader.Read())
                        {
                            one.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                        }
                    }
                }
                else
                {
                    using (IDataReader reader = db.ExecuteReader(dbCommand, transaction))
                    {
                        while (reader.Read())
                        {
                            one.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("PointToCashDAL", "insertPointToCash", ex);
            }
            return one;
        }

        public PointToCash SavePointToCash(ref PointToCash one, ref PointToCashFixedSchedule fixedSched, ref PointToCashRelativeSchedule relativeSched)
        {
            DbConnection dbConn = null;
            DbTransaction dbTransaction = null;

            PointToCash data = null;

            try
            {
                dbConn = db.CreateConnection();
                dbConn.Open();

                dbTransaction = dbConn.BeginTransaction();

                data = updatePointToCash(one, dbTransaction);
                if (fixedSched != null)
                {
                    fixedSched = updatePointToCashFixedSchedule(fixedSched, dbTransaction);
                }

                if (relativeSched != null)
                {
                    relativeSched = updatePointToCashRelativeSchedule(relativeSched, dbTransaction);
                }

                dbTransaction.Commit();
            }
            catch (Exception ex)
            {
                if (dbTransaction != null)
                {
                    dbTransaction.Rollback();
                }

                logger.InsertLog("PointToCashDAL", "SavePointToCash", ex);

                return null;
            }
            finally
            {
                if (dbTransaction != null)
                {
                    dbTransaction.Dispose();
                }

                if (dbConn != null)
                {
                    dbConn.Dispose();
                }
            }

            return data;
        }
        #endregion

        //public bool SavePointToCash(PointToCash PointToCash, List<PointToCashTier> tierList)
        //{
        //    DbConnection connection = null;
        //    DbTransaction transaction = null;

        //    try
        //    {
        //        using (connection = db.CreateConnection())
        //        {
        //            connection.Open();

        //            transaction = connection.BeginTransaction();

        //            var retPointToCash = SavePointToCash(PointToCash, transaction);
        //            if (retPointToCash == null || retPointToCash.ID == -1)
        //            {
        //                throw new Exception("Error saving Bucket View");
        //            }

        //            foreach (var tier in tierList)
        //            {
        //                tier.PointToCashID = retPointToCash.ID;
        //            }

        //            if (!SavePointToCashTierList(tierList, transaction))
        //            {
        //                throw new Exception("Error saving Bucket View Tier List");
        //            }

        //            transaction.Commit();

        //            PointToCash.ID = retPointToCash.ID;
        //            PointToCash.Active = retPointToCash.Active;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        logger.InsertLog("PointToCashDAL", "SavePointToCash", ex);

        //        if (transaction != null)
        //        {
        //            transaction.Rollback();
        //        }

        //        return false;
        //    }
        //    finally
        //    {
        //        if (transaction != null)
        //        {
        //            transaction.Dispose();
        //        }

        //        if (connection != null)
        //        {
        //            connection.Dispose();
        //        }
        //    }

        //    return true;
        //}

        #region PointToCashTier
        public List<PointToCashTier>  GetPointToCashTierList()
        {
            List<PointToCashTier> list = new List<PointToCashTier>();
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_PointToCashTier_GetForAllTier");

            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new PointToCashTier();
                        data.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                        data.TierID = reader.GetInt64(reader.GetOrdinal(TIER_ID));
                        data.TierName = SafeDataUtil.SafeString(reader["TierName"]);
                        data.Basis = reader.GetDecimal(reader.GetOrdinal(BASIS));
                        data.Factor = reader.GetDecimal(reader.GetOrdinal(FACTOR));
                        data.MinRedemptionTransValue = reader.GetDecimal(reader.GetOrdinal(MIN_REDEMPTION_TRANS_VALUE));
                        data.MaxRedemptionTransValue = reader.GetDecimal(reader.GetOrdinal(MAX_REDEMPTION_TRANS_VALUE));
                        data.MaxDailyRedemptionValue = reader.GetDecimal(reader.GetOrdinal(MAX_DAILY_REDEMPTION_VALUE));
                        data.Active = reader.GetBoolean(reader.GetOrdinal(ACTIVE));
                        list.Add(data);
                    }
                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("PointToCashDAL", "GetPointToCashTierList", ex);
            }

            return list;
        }

        private PointToCashTier updatePointToCashTier(PointToCashTier one, DbTransaction transaction = null)
        {
            PointToCashTier uPointToCashTier = new PointToCashTier();

            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_PointToCashTier_Update");
            db.AddInParameter(dbCommand, "@ID", DbType.Int64, one.ID);
            db.AddInParameter(dbCommand, "@TierID", DbType.Int64, one.TierID);
            db.AddInParameter(dbCommand, "@Basis", DbType.Decimal, one.Basis);
            db.AddInParameter(dbCommand, "@Factor", DbType.Decimal, one.Factor);
            db.AddInParameter(dbCommand, "@MinRedemptionTransValue", DbType.Decimal, one.MinRedemptionTransValue);
            db.AddInParameter(dbCommand, "@MaxRedemptionTransValue", DbType.Decimal, one.MaxRedemptionTransValue);
            db.AddInParameter(dbCommand, "@MaxDailyRedemptionValue", DbType.Decimal, one.MaxDailyRedemptionValue);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, one.Active);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, one.UpdatedBy);

            try
            {
                if (transaction == null)
                {

                    using (IDataReader reader = db.ExecuteReader(dbCommand))
                    {
                        while (reader.Read())
                        {
                            uPointToCashTier.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                            uPointToCashTier.TierID = reader.GetInt64(reader.GetOrdinal(TIER_ID));
                            uPointToCashTier.Basis = reader.GetDecimal(reader.GetOrdinal(BASIS));
                            uPointToCashTier.Factor = reader.GetDecimal(reader.GetOrdinal(FACTOR));
                            uPointToCashTier.MinRedemptionTransValue = reader.GetDecimal(reader.GetOrdinal(MIN_REDEMPTION_TRANS_VALUE));
                            uPointToCashTier.MaxRedemptionTransValue = reader.GetDecimal(reader.GetOrdinal(MAX_REDEMPTION_TRANS_VALUE));
                            uPointToCashTier.MaxDailyRedemptionValue = reader.GetDecimal(reader.GetOrdinal(MAX_DAILY_REDEMPTION_VALUE));
                            uPointToCashTier.Active = reader.GetBoolean(reader.GetOrdinal(ACTIVE));
                        }
                    }
                }
                else
                {
                    using (IDataReader reader = db.ExecuteReader(dbCommand, transaction))
                    {
                        while (reader.Read())
                        {
                            uPointToCashTier.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                            uPointToCashTier.TierID = reader.GetInt64(reader.GetOrdinal(TIER_ID));
                            uPointToCashTier.Basis = reader.GetDecimal(reader.GetOrdinal(BASIS));
                            uPointToCashTier.Factor = reader.GetDecimal(reader.GetOrdinal(FACTOR));
                            uPointToCashTier.MinRedemptionTransValue = reader.GetDecimal(reader.GetOrdinal(MIN_REDEMPTION_TRANS_VALUE));
                            uPointToCashTier.MaxRedemptionTransValue = reader.GetDecimal(reader.GetOrdinal(MAX_REDEMPTION_TRANS_VALUE));
                            uPointToCashTier.MaxDailyRedemptionValue = reader.GetDecimal(reader.GetOrdinal(MAX_DAILY_REDEMPTION_VALUE));
                            uPointToCashTier.Active = reader.GetBoolean(reader.GetOrdinal(ACTIVE));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("PointToCashDAL", "updatePointToCashTier", ex);
            }


            return uPointToCashTier;
        }

        private PointToCashTier insertPointToCashTier(PointToCashTier one, DbTransaction transaction = null)
        {
            PointToCashTier iPointToCashTier = new PointToCashTier();

            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_PointToCashTier_Insert");
            db.AddInParameter(dbCommand, "@TierID", DbType.Int64, one.TierID);
            db.AddInParameter(dbCommand, "@Basis", DbType.Decimal, one.Basis);
            db.AddInParameter(dbCommand, "@Factor", DbType.Decimal, one.Factor);
            db.AddInParameter(dbCommand, "@MinRedemptionTransValue", DbType.Decimal, one.MinRedemptionTransValue);
            db.AddInParameter(dbCommand, "@MaxRedemptionTransValue", DbType.Decimal, one.MaxRedemptionTransValue);
            db.AddInParameter(dbCommand, "@MaxDailyRedemptionValue", DbType.Decimal, one.MaxDailyRedemptionValue);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, one.Active);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, one.UpdatedBy);

            try
            {
                if (transaction == null)
                {

                    using (IDataReader reader = db.ExecuteReader(dbCommand))
                    {
                        while (reader.Read())
                        {
                            iPointToCashTier.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                            iPointToCashTier.TierID = reader.GetInt64(reader.GetOrdinal(TIER_ID));
                            iPointToCashTier.Basis = reader.GetDecimal(reader.GetOrdinal(BASIS));
                            iPointToCashTier.Factor = reader.GetDecimal(reader.GetOrdinal(FACTOR));
                            iPointToCashTier.MinRedemptionTransValue = reader.GetDecimal(reader.GetOrdinal(MIN_REDEMPTION_TRANS_VALUE));
                            iPointToCashTier.MaxRedemptionTransValue = reader.GetDecimal(reader.GetOrdinal(MAX_REDEMPTION_TRANS_VALUE));
                            iPointToCashTier.MaxDailyRedemptionValue = reader.GetDecimal(reader.GetOrdinal(MAX_DAILY_REDEMPTION_VALUE));
                            iPointToCashTier.Active = reader.GetBoolean(reader.GetOrdinal(ACTIVE));
                        }
                    }
                }
                else
                {
                    using (IDataReader reader = db.ExecuteReader(dbCommand, transaction))
                    {
                        while (reader.Read())
                        {
                            iPointToCashTier.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                            iPointToCashTier.TierID = reader.GetInt64(reader.GetOrdinal(TIER_ID));
                            iPointToCashTier.Basis = reader.GetDecimal(reader.GetOrdinal(BASIS));
                            iPointToCashTier.Factor = reader.GetDecimal(reader.GetOrdinal(FACTOR));
                            iPointToCashTier.MinRedemptionTransValue = reader.GetDecimal(reader.GetOrdinal(MIN_REDEMPTION_TRANS_VALUE));
                            iPointToCashTier.MaxRedemptionTransValue = reader.GetDecimal(reader.GetOrdinal(MAX_REDEMPTION_TRANS_VALUE));
                            iPointToCashTier.MaxDailyRedemptionValue = reader.GetDecimal(reader.GetOrdinal(MAX_DAILY_REDEMPTION_VALUE));
                            iPointToCashTier.Active = reader.GetBoolean(reader.GetOrdinal(ACTIVE));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("PointToCashDAL", "insertPointToCashTier", ex);
            }

            return iPointToCashTier;
        }

        public bool SavePointToCashTierList(List<PointToCashTier> list, DbTransaction transaction = null)
        {
            foreach (PointToCashTier bvt in list)
            {
                if (bvt.ID != -1)
                {
                    updatePointToCashTier(bvt, transaction);
                }
                else
                {
                    insertPointToCashTier(bvt, transaction);
                }
            }

            return true;
        }
        #endregion



    }
}
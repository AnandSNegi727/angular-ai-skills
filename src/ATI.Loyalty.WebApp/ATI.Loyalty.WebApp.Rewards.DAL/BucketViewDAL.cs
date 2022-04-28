using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Practices.EnterpriseLibrary.Data;
using HA.Flex.Data;
using HA.Lounge.Data;
using System.Data.Common;
using System.Data;
using HA.Flex.DAL.Utilities;
using ATI.Loyalty.Common.Shared;

namespace HA.Flex.DAL
{
    public class BucketViewDAL
    {
        Database db;
        LogDAL logger = null;

        public const string BUCKET_TYPE_ID = "BucketTypeID";
        public const string BUCKET_TYPE_NAME = "BucketTypeName";
        public const string BUCKET_DISPLAY_NAME = "BucketDisplayName";
        public const string NAME = "Name";
        public const string XML_NAME = "XMLName";
        public const string ALLOW_EXCEPTION_VIEWS = "AllowExceptionViews";
        public const string ALLOW_AWARDS = "AllowAwards";
        public const string ACTIVE = "Active";
        public const string UPDATED_BY = "UpdatedBy";
        public const string BUCKET_VIEW_ID = "BucketViewID";
        public const string TIER_ID = "TierID";
        public const string FACTOR = "Factor";
        public const string MIN_REDEMPTION_TRANS_VALUE = "MinRedemptionTransValue";
        public const string MAX_REDEMPTION_TRANS_VALUE = "MaxRedemptionTransValue";
        public const string MAX_DAILY_REDEMPTION_VALUE = "MaxDailyRedemptionValue";
        public const string DESCRIPTION = "Description";
        public const string SCHEDULE_ACTIVE = "ScheduleActive";
        public const string SCHEDULE_TYPE = "ScheduleType";
        public const string BUCKET_VIEW_EXCEPTION_ID = "BucketViewExceptionID";
        public const string BASIS = "Basis";
        public const string ALLOW_PLAY_PLUS = "AllowPlayPlus";
        public const string ALLOW_REWARDS = "AllowRewards";
        public const string ALLOW_PROMOBUCKET = "AllowPromoBucket";
        public const string ALLOW_BONUSBUCKET = "AllowBonusBucket";

        public BucketViewDAL()
        {
            logger = new LogDAL();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
        }

        public List<BucketViewException>  GetBucketViewExceptionList(long? BucketViewExceptionID, long? BucketViewID)
        {
            List<BucketViewException> list = new List<BucketViewException>();
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_BucketViewException_Get");
            db.AddInParameter(dbCommand, "@ID", DbType.Int64, BucketViewExceptionID);
            db.AddInParameter(dbCommand, "@BucketViewID", DbType.Int64, BucketViewID);

            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new BucketViewException();
                        data.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                        data.BucketViewID = reader.GetInt64(reader.GetOrdinal(BUCKET_VIEW_ID));
                        data.Name = reader.GetString(reader.GetOrdinal(NAME));
                        data.Description = reader.GetString(reader.GetOrdinal(DESCRIPTION));
                        data.Active = reader.GetBoolean(reader.GetOrdinal(ACTIVE));
                        data.ScheduleActive = reader.GetBoolean(reader.GetOrdinal(SCHEDULE_ACTIVE));
                        data.ScheduleType = reader.GetInt64(reader.GetOrdinal(SCHEDULE_TYPE));
                        data.LocationActive = reader.GetBoolean(reader.GetOrdinal("LocationActive"));
                        data.PropertyActive = Utilities.SafeDataUtil.SafeBool(reader["PropertyActive"]);
                        data.AllowEmptySourceID = Utilities.SafeDataUtil.SafeBool(reader["AllowEmptySourceID"]);
                        list.Add(data);
                    }
                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("BucketViewDAL", "GetBucketViewExceptionList", ex);
            }

            return list;
        }

        private BucketViewException updateBucketViewException(BucketViewException one, DbTransaction transaction = null)
        {
            BucketViewException uBucketViewException = new BucketViewException();

            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_BucketViewException_Update");
            db.AddInParameter(dbCommand, "@ID", DbType.Int64, one.ID);
            db.AddInParameter(dbCommand, "@BucketViewID", DbType.Int64, one.BucketViewID);
            db.AddInParameter(dbCommand, "@Name", DbType.String, one.Name);
            db.AddInParameter(dbCommand, "@Description", DbType.String, one.Description);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, one.Active);
            db.AddInParameter(dbCommand, "@ScheduleActive", DbType.Boolean, one.ScheduleActive);
            db.AddInParameter(dbCommand, "@ScheduleType", DbType.Int64, one.ScheduleType);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, one.UpdatedBy);
            db.AddInParameter(dbCommand, "@LocationActive", DbType.Boolean, one.LocationActive);
            db.AddInParameter(dbCommand, "@PropertyActive", DbType.Boolean, one.PropertyActive);
            db.AddInParameter(dbCommand, "@AllowEmptySourceID", DbType.Boolean, one.AllowEmptySourceID);

            try
            {
                if (transaction == null)
                {

                    using (IDataReader reader = db.ExecuteReader(dbCommand))
                    {
                        while (reader.Read())
                        {
                            uBucketViewException.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                            uBucketViewException.BucketViewID = reader.GetInt64(reader.GetOrdinal(BUCKET_VIEW_ID));
                            uBucketViewException.Name = reader.GetString(reader.GetOrdinal(NAME));
                            uBucketViewException.Description = reader.GetString(reader.GetOrdinal(DESCRIPTION));
                            uBucketViewException.Active = reader.GetBoolean(reader.GetOrdinal(ACTIVE));
                            uBucketViewException.ScheduleActive = reader.GetBoolean(reader.GetOrdinal(SCHEDULE_ACTIVE));
                            uBucketViewException.ScheduleType = reader.GetInt64(reader.GetOrdinal(SCHEDULE_TYPE));
                        }
                    }
                }
                else
                {
                    using (IDataReader reader = db.ExecuteReader(dbCommand, transaction))
                    {
                        while (reader.Read())
                        {
                            uBucketViewException.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                            uBucketViewException.BucketViewID = reader.GetInt64(reader.GetOrdinal(BUCKET_VIEW_ID));
                            uBucketViewException.Name = reader.GetString(reader.GetOrdinal(NAME));
                            uBucketViewException.Description = reader.GetString(reader.GetOrdinal(DESCRIPTION));
                            uBucketViewException.Active = reader.GetBoolean(reader.GetOrdinal(ACTIVE));
                            uBucketViewException.ScheduleActive = reader.GetBoolean(reader.GetOrdinal(SCHEDULE_ACTIVE));
                            uBucketViewException.ScheduleType = reader.GetInt64(reader.GetOrdinal(SCHEDULE_TYPE));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("BucketViewDAL", "updateBucketViewException", ex);
            }


            return uBucketViewException;
        }

        private BucketViewException insertBucketViewException(BucketViewException one, DbTransaction transaction = null)
        {
            BucketViewException iBucketViewException = new BucketViewException();

            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_BucketViewException_Insert");
            db.AddInParameter(dbCommand, "@BucketViewID", DbType.Int64, one.BucketViewID);
            db.AddInParameter(dbCommand, "@Name", DbType.String, one.Name);
            db.AddInParameter(dbCommand, "@Description", DbType.String, one.Description);
            db.AddInParameter(dbCommand, "@ScheduleType", DbType.Int64, one.ScheduleType);
            db.AddInParameter(dbCommand, "@ScheduleActive", DbType.Boolean, one.ScheduleActive);
            db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, one.CreatedBy);
            db.AddInParameter(dbCommand, "@LocationActive", DbType.Boolean, one.LocationActive);
            db.AddInParameter(dbCommand, "@PropertyActive", DbType.Boolean, one.PropertyActive);
            db.AddInParameter(dbCommand, "@AllowEmptySourceID", DbType.Boolean, one.AllowEmptySourceID);
            try
            {
                if (transaction == null)
                {

                    using (IDataReader reader = db.ExecuteReader(dbCommand))
                    {
                        while (reader.Read())
                        {
                            iBucketViewException.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                            iBucketViewException.BucketViewID = reader.GetInt64(reader.GetOrdinal(BUCKET_VIEW_ID));
                            iBucketViewException.Name = reader.GetString(reader.GetOrdinal(NAME));
                            iBucketViewException.Description = reader.GetString(reader.GetOrdinal(DESCRIPTION));
                            iBucketViewException.Active = reader.GetBoolean(reader.GetOrdinal(ACTIVE));
                            iBucketViewException.ScheduleActive = reader.GetBoolean(reader.GetOrdinal(SCHEDULE_ACTIVE));
                            iBucketViewException.ScheduleType = reader.GetInt64(reader.GetOrdinal(SCHEDULE_TYPE));
                        }
                    }
                }
                else
                {
                    using (IDataReader reader = db.ExecuteReader(dbCommand, transaction))
                    {
                        while (reader.Read())
                        {
                            iBucketViewException.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                            iBucketViewException.BucketViewID = reader.GetInt64(reader.GetOrdinal(BUCKET_VIEW_ID));
                            iBucketViewException.Name = reader.GetString(reader.GetOrdinal(NAME));
                            iBucketViewException.Description = reader.GetString(reader.GetOrdinal(DESCRIPTION));
                            iBucketViewException.Active = reader.GetBoolean(reader.GetOrdinal(ACTIVE));
                            iBucketViewException.ScheduleActive = reader.GetBoolean(reader.GetOrdinal(SCHEDULE_ACTIVE));
                            iBucketViewException.ScheduleType = reader.GetInt64(reader.GetOrdinal(SCHEDULE_TYPE));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("BucketViewDAL", "insertBucketViewException", ex);
            }

            return iBucketViewException;
        }

        public BucketViewException SaveBucketViewException (BucketViewException one, DbTransaction transaction = null)
        {
            BucketViewException bve = new BucketViewException();

            if (one.ID != -1)
            {
                bve = updateBucketViewException(one, transaction);
            }
            else
            {
                bve = insertBucketViewException(one, transaction);
            }

            return bve;
        }

        public bool SaveBucketViewException(BucketViewException bucketViewExc, List<BucketViewExceptionTier> bucketViewExcTierList, BucketViewExceptionFixedSchedule fixedSchedule, List<BucketViewExceptionLocationType> addedLocations, List<BucketViewExceptionLocationType> removedLocations, List<BucketViewExceptionPropertyType> addedPropertys, List<BucketViewExceptionPropertyType> removedPropertys)
        {
            DbConnection dbConnection = null;
            DbTransaction transaction = null;

            try
            {
                using (dbConnection = db.CreateConnection())
                {
                    dbConnection.Open();

                    transaction = dbConnection.BeginTransaction();

                    var retBucketViewExc = SaveBucketViewException(bucketViewExc, transaction);
                    if (retBucketViewExc == null || retBucketViewExc.ID == -1)
                    {
                        throw new Exception("Error saving Bucket View Exception");
                    }

                    foreach (var tier in bucketViewExcTierList)
                    {
                        tier.BucketViewExceptionID = retBucketViewExc.ID;
                    }

                    bool result = SaveBucketViewExceptionTierList(bucketViewExcTierList, transaction);
                    if (!result)
                    {
                        throw new Exception("Error saving Bucket View Exception Tiers");
                    }

                    if (fixedSchedule != null)
                    {
                        fixedSchedule.BucketViewExceptionID = retBucketViewExc.ID;
                        var retFixedSchedule = SaveBucketViewExceptionFixedSchedule(fixedSchedule, transaction);
                        if (retFixedSchedule == null || retFixedSchedule.ID == -1)
                        {
                            throw new Exception("Error saving Bucket View Exception Fixed Schedule");
                        }

                        fixedSchedule.ID = retFixedSchedule.ID;
                    }

                    if (addedLocations != null)
                    {
                        foreach (var loc in addedLocations)
                        {
                            result = SaveBucketViewExceptionLocation(new BucketViewExceptionLocation()
                            {
                                ID = loc.ID,
                                Name = loc.Name,
                                PropertyID = loc.PropertyID,
                                BucketViewExceptionID = retBucketViewExc.ID,
                                BucketViewExceptionLocationTypeID = loc.ID
                            });

                            if (!result)
                            {
                                throw new Exception("Failed to save Bucket View Exception Location");
                            }
                        }
                    }

                    if (removedLocations != null && bucketViewExc.ID != -1) //If this is an insert, skip.
                    {
                        foreach (var loc in removedLocations)
                        {
                            result = DeleteBucketViewExceptionLocation(new BucketViewExceptionLocation()
                            {
                                ID = loc.ID,
                                Name = loc.Name,
                                PropertyID = loc.PropertyID,
                                BucketViewExceptionID = bucketViewExc.ID,
                                BucketViewExceptionLocationTypeID = loc.ID
                            });

                            if (!result)
                            {
                                throw new Exception("Failed to delete Bucket View Exception Location");
                            }
                        }
                    }

                    if (addedPropertys != null)
                    {
                        foreach (var loc in addedPropertys)
                        {
                            result = SaveBucketViewExceptionProperty(new BucketViewExceptionProperty()
                            {
                                ID = loc.ID,
                                Name = loc.Name,
                                PropertyID = loc.PropertyID,
                                BucketViewExceptionID = retBucketViewExc.ID,
                                BucketViewExceptionPropertyTypeID = loc.ID
                            });

                            if (!result)
                            {
                                throw new Exception("Failed to save Bucket View Exception Property");
                            }
                        }
                    }

                    if (removedPropertys != null && bucketViewExc.ID != -1) //If this is an insert, skip.
                    {
                        foreach (var loc in removedPropertys)
                        {
                            result = DeleteBucketViewExceptionProperty(new BucketViewExceptionProperty()
                            {
                                ID = loc.ID,
                                Name = loc.Name,
                                PropertyID = loc.PropertyID,
                                BucketViewExceptionID = bucketViewExc.ID,
                                BucketViewExceptionPropertyTypeID = loc.ID
                            });

                            if (!result)
                            {
                                throw new Exception("Failed to delete Bucket View Exception Property");
                            }
                        }
                    } 
                    
                    transaction.Commit();

                    bucketViewExc.ID = retBucketViewExc.ID;
                    bucketViewExc.Active = retBucketViewExc.Active;
                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("BucketViewDAL", "SaveBucketViewException", ex);

                if (transaction != null)
                {
                    transaction.Rollback();
                }

                return false;
            }
            finally
            {
                if (transaction != null)
                {
                    transaction.Dispose();
                }

                if (dbConnection != null)
                {
                    dbConnection.Dispose();
                }
            }

            return true;
        }

        public List<BucketViewExceptionTier>  GetBucketViewExceptionTierList(long BucketViewExceptionID)
        {
            List<BucketViewExceptionTier> list = new List<BucketViewExceptionTier>();

            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_BucketViewExceptionTier_Get");
            db.AddInParameter(dbCommand, "@BucketViewExceptionID", DbType.Int64, BucketViewExceptionID);

            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new BucketViewExceptionTier();
                        data.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                        data.BucketViewExceptionID = reader.GetInt64(reader.GetOrdinal(BUCKET_VIEW_EXCEPTION_ID));
                        data.TierID = reader.GetInt64(reader.GetOrdinal(TIER_ID));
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
                logger.InsertLog("BucketViewDAL", "GetBucketViewExceptionTierList", ex);
            }

            return list;
        }

        private BucketViewExceptionTier insertBucketViewExceptionTier(BucketViewExceptionTier one, DbTransaction transaction = null)
        {
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_BucketViewExceptionTier_Insert");
            db.AddInParameter(dbCommand, "@BucketViewExceptionID", DbType.Int64, one.BucketViewExceptionID);
            db.AddInParameter(dbCommand, "@TierID", DbType.Int64, one.TierID);
            db.AddInParameter(dbCommand, "@Basis", DbType.Decimal, one.Basis);
            db.AddInParameter(dbCommand, "@Factor", DbType.Decimal, one.Factor);
            db.AddInParameter(dbCommand, "@MinRedemptionTransValue", DbType.Decimal, one.MinRedemptionTransValue);
            db.AddInParameter(dbCommand, "@MaxRedemptionTransValue", DbType.Decimal, one.MaxRedemptionTransValue);
            db.AddInParameter(dbCommand, "@MaxDailyRedemptionValue", DbType.Decimal, one.MaxDailyRedemptionValue);
            db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, one.CreatedBy);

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
                logger.InsertLog("BucketViewDAL", "insertBucketViewExceptionTier", ex);
            }

            return one;
        }

        private BucketViewExceptionTier updateBucketViewExceptionTier(BucketViewExceptionTier one, DbTransaction transaction = null)
        {
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_BucketViewExceptionTier_Update");
            db.AddInParameter(dbCommand, "@ID", DbType.Int64, one.ID);
            db.AddInParameter(dbCommand, "@BucketViewExceptionID", DbType.Int64, one.BucketViewExceptionID);
            db.AddInParameter(dbCommand, "@TierID", DbType.Int64, one.TierID);
            db.AddInParameter(dbCommand, "@Basis", DbType.Decimal, one.Basis);
            db.AddInParameter(dbCommand, "@Factor", DbType.Decimal, one.Factor);
            db.AddInParameter(dbCommand, "@MinRedemptionTransValue", DbType.Decimal, one.MinRedemptionTransValue);
            db.AddInParameter(dbCommand, "@MaxRedemptionTransValue", DbType.Decimal, one.MaxRedemptionTransValue);
            db.AddInParameter(dbCommand, "@MaxDailyRedemptionValue", DbType.Decimal, one.MaxDailyRedemptionValue);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, one.Active);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, one.CreatedBy);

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
                logger.InsertLog("BucketViewDAL", "updateBucketViewExceptionTier", ex);
            }

            return one;
        }



        public bool SaveBucketViewExceptionTierList(List<BucketViewExceptionTier> list, DbTransaction transaction = null)
        {
            foreach (BucketViewExceptionTier bvet in list)
            {

                if (bvet.ID != -1)
                {
                    updateBucketViewExceptionTier(bvet, transaction);
                }
                else
                {
                    insertBucketViewExceptionTier(bvet, transaction);
                }

            }

            return true;
        }

        public List<LookupInfo> GetBucketViewExceptionScheduleTypes(long? BucketViewExceptionScheduleTypeID)
        {
            List<LookupInfo> list = new List<LookupInfo>();

            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_BucketViewExceptionScheduleType_Get");
            db.AddInParameter(dbCommand, "@ID", DbType.Int64, BucketViewExceptionScheduleTypeID);

            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var data = new LookupInfo();
                        data.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                        data.Name = reader.GetString(reader.GetOrdinal(NAME));
                        list.Add(data);
                    }
                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("BucketViewDAL", "GetBucketViewExceptionScheduleTypes", ex);
            }
            return list;
        }



        public BucketViewExceptionFixedSchedule GetBucketViewExceptionFixedSchedule(long bucketViewExceptionID)
        {
            BucketViewExceptionFixedSchedule schedule = null;

            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_BucketViewExceptionFixedSchedule_Get");
            db.AddInParameter(dbCommand, "@BucketViewExceptionID", DbType.Int64, bucketViewExceptionID);

            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        schedule = new BucketViewExceptionFixedSchedule();
                        schedule.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                        schedule.BucketViewExceptionID = reader.GetInt64(reader.GetOrdinal(BUCKET_VIEW_EXCEPTION_ID));
                        schedule.FromDate = SafeDataUtil.SafeDateTime(reader["FromDate"]);
                        schedule.ToDate = SafeDataUtil.SafeDateTime(reader["ToDate"]);
                        schedule.MondayStart = SafeDataUtil.SafeTime(reader["MondayStart"]);
                        schedule.MondayEnd = SafeDataUtil.SafeTime(reader["MondayEnd"]);
                        schedule.TuesdayStart = SafeDataUtil.SafeTime(reader["TuesdayStart"]);
                        schedule.TuesdayEnd = SafeDataUtil.SafeTime(reader["TuesdayEnd"]);
                        schedule.WednesdayStart = SafeDataUtil.SafeTime(reader["WednesdayStart"]);
                        schedule.WednesdayEnd = SafeDataUtil.SafeTime(reader["WednesdayEnd"]);
                        schedule.ThursdayStart = SafeDataUtil.SafeTime(reader["ThursdayStart"]);
                        schedule.ThursdayEnd = SafeDataUtil.SafeTime(reader["ThursdayEnd"]);
                        schedule.FridayStart = SafeDataUtil.SafeTime(reader["FridayStart"]);
                        schedule.FridayEnd = SafeDataUtil.SafeTime(reader["FridayEnd"]);
                        schedule.SaturdayStart = SafeDataUtil.SafeTime(reader["SaturdayStart"]);
                        schedule.SaturdayEnd = SafeDataUtil.SafeTime(reader["SaturdayEnd"]);
                        schedule.SundayStart = SafeDataUtil.SafeTime(reader["SundayStart"]);
                        schedule.SundayEnd = SafeDataUtil.SafeTime(reader["SundayEnd"]);
                        schedule.Active = reader.GetBoolean(reader.GetOrdinal(ACTIVE));
                        schedule.MondayActive = SafeDataUtil.SafeBool(reader["MondayActive"]);
                        schedule.TuesdayActive = SafeDataUtil.SafeBool(reader["TuesdayActive"]);
                        schedule.WednesdayActive = SafeDataUtil.SafeBool(reader["WednesdayActive"]);
                        schedule.ThursdayActive = SafeDataUtil.SafeBool(reader["ThursdayActive"]);
                        schedule.FridayActive = SafeDataUtil.SafeBool(reader["FridayActive"]);
                        schedule.SaturdayActive = SafeDataUtil.SafeBool(reader["SaturdayActive"]);
                        schedule.SundayActive = SafeDataUtil.SafeBool(reader["SundayActive"]);
                    }
                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("BucketViewDAL", "GetBucketViewExceptionFixedSchedule", ex);
            }

            return schedule;
        }

        private BucketViewExceptionFixedSchedule InsertBucketViewExceptionFixedSchedule(BucketViewExceptionFixedSchedule schedule, DbTransaction transaction = null)
        {
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_BucketViewExceptionFixedSchedule_Insert");
            db.AddInParameter(dbCommand, "@BucketViewExceptionID", DbType.Int64, schedule.BucketViewExceptionID);
            db.AddInParameter(dbCommand, "@FromDate", DbType.DateTime, schedule.FromDate);
            db.AddInParameter(dbCommand, "@ToDate", DbType.DateTime, schedule.ToDate);
            db.AddInParameter(dbCommand, "@MondayStart", DbType.DateTime, DateTime.Now.Date.Add(schedule.MondayStart));
            db.AddInParameter(dbCommand, "@MondayEnd", DbType.DateTime, DateTime.Now.Date.Add(schedule.MondayEnd));
            db.AddInParameter(dbCommand, "@TuesdayStart", DbType.DateTime, DateTime.Now.Date.Add(schedule.TuesdayStart));
            db.AddInParameter(dbCommand, "@TuesdayEnd", DbType.DateTime, DateTime.Now.Date.Add(schedule.TuesdayEnd));
            db.AddInParameter(dbCommand, "@WednesdayStart", DbType.DateTime, DateTime.Now.Date.Add(schedule.WednesdayStart));
            db.AddInParameter(dbCommand, "@WednesdayEnd", DbType.DateTime, DateTime.Now.Date.Add(schedule.WednesdayEnd));
            db.AddInParameter(dbCommand, "@ThursdayStart", DbType.DateTime, DateTime.Now.Date.Add(schedule.ThursdayStart));
            db.AddInParameter(dbCommand, "@ThursdayEnd", DbType.DateTime, DateTime.Now.Date.Add(schedule.ThursdayEnd));
            db.AddInParameter(dbCommand, "@FridayStart", DbType.DateTime, DateTime.Now.Date.Add(schedule.FridayStart));
            db.AddInParameter(dbCommand, "@FridayEnd", DbType.DateTime, DateTime.Now.Date.Add(schedule.FridayEnd));
            db.AddInParameter(dbCommand, "@SaturdayStart", DbType.DateTime, DateTime.Now.Date.Add(schedule.SaturdayStart));
            db.AddInParameter(dbCommand, "@SaturdayEnd", DbType.DateTime, DateTime.Now.Date.Add(schedule.SaturdayEnd));
            db.AddInParameter(dbCommand, "@SundayStart", DbType.DateTime, DateTime.Now.Date.Add(schedule.SundayStart));
            db.AddInParameter(dbCommand, "@SundayEnd", DbType.DateTime, DateTime.Now.Date.Add(schedule.SundayEnd));
            db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, schedule.CreatedBy);
            db.AddInParameter(dbCommand, "@MondayActive", DbType.Boolean, schedule.MondayActive);
            db.AddInParameter(dbCommand, "@TuesdayActive", DbType.Boolean, schedule.TuesdayActive);
            db.AddInParameter(dbCommand, "@WednesdayActive", DbType.Boolean, schedule.WednesdayActive);
            db.AddInParameter(dbCommand, "@ThursdayActive", DbType.Boolean, schedule.ThursdayActive);
            db.AddInParameter(dbCommand, "@FridayActive", DbType.Boolean, schedule.FridayActive);
            db.AddInParameter(dbCommand, "@SaturdayActive", DbType.Boolean, schedule.SaturdayActive);
            db.AddInParameter(dbCommand, "@SundayActive", DbType.Boolean, schedule.SundayActive);

            try
            {
                if (transaction == null)
                {

                    using (IDataReader reader = db.ExecuteReader(dbCommand))
                    {
                        while (reader.Read())
                        {
                            //Read in assigned ID
                            schedule.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                        }
                    }
                }
                else
                {
                    using (IDataReader reader = db.ExecuteReader(dbCommand, transaction))
                    {
                        while (reader.Read())
                        {
                            //Read in assigned ID
                            schedule.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("BucketViewDAL", "InsertBucketViewExceptionFixedSchedule", ex);
                schedule = null;
            }

            return schedule;
        }

        private BucketViewExceptionFixedSchedule UpdateBucketViewExceptionFixedSchedule(BucketViewExceptionFixedSchedule schedule, DbTransaction transaction = null)
        {
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_BucketViewExceptionFixedSchedule_Update");
            db.AddInParameter(dbCommand, "@ID", DbType.Int64, schedule.ID);
            db.AddInParameter(dbCommand, "@BucketViewExceptionID", DbType.Int64, schedule.BucketViewExceptionID);
            db.AddInParameter(dbCommand, "@FromDate", DbType.DateTime, schedule.FromDate);
            db.AddInParameter(dbCommand, "@ToDate", DbType.DateTime, schedule.ToDate);
            db.AddInParameter(dbCommand, "@MondayStart", DbType.DateTime, DateTime.Now.Date.Add(schedule.MondayStart));
            db.AddInParameter(dbCommand, "@MondayEnd", DbType.DateTime, DateTime.Now.Date.Add(schedule.MondayEnd));
            db.AddInParameter(dbCommand, "@TuesdayStart", DbType.DateTime, DateTime.Now.Date.Add(schedule.TuesdayStart));
            db.AddInParameter(dbCommand, "@TuesdayEnd", DbType.DateTime, DateTime.Now.Date.Add(schedule.TuesdayEnd));
            db.AddInParameter(dbCommand, "@WednesdayStart", DbType.DateTime, DateTime.Now.Date.Add(schedule.WednesdayStart));
            db.AddInParameter(dbCommand, "@WednesdayEnd", DbType.DateTime, DateTime.Now.Date.Add(schedule.WednesdayEnd));
            db.AddInParameter(dbCommand, "@ThursdayStart", DbType.DateTime, DateTime.Now.Date.Add(schedule.ThursdayStart));
            db.AddInParameter(dbCommand, "@ThursdayEnd", DbType.DateTime, DateTime.Now.Date.Add(schedule.ThursdayEnd));
            db.AddInParameter(dbCommand, "@FridayStart", DbType.DateTime, DateTime.Now.Date.Add(schedule.FridayStart));
            db.AddInParameter(dbCommand, "@FridayEnd", DbType.DateTime, DateTime.Now.Date.Add(schedule.FridayEnd));
            db.AddInParameter(dbCommand, "@SaturdayStart", DbType.DateTime, DateTime.Now.Date.Add(schedule.SaturdayStart));
            db.AddInParameter(dbCommand, "@SaturdayEnd", DbType.DateTime, DateTime.Now.Date.Add(schedule.SaturdayEnd));
            db.AddInParameter(dbCommand, "@SundayStart", DbType.DateTime, DateTime.Now.Date.Add(schedule.SundayStart));
            db.AddInParameter(dbCommand, "@SundayEnd", DbType.DateTime, DateTime.Now.Date.Add(schedule.SundayEnd));
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, schedule.UpdatedBy);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, schedule.Active);
            db.AddInParameter(dbCommand, "@MondayActive", DbType.Boolean, schedule.MondayActive);
            db.AddInParameter(dbCommand, "@TuesdayActive", DbType.Boolean, schedule.TuesdayActive);
            db.AddInParameter(dbCommand, "@WednesdayActive", DbType.Boolean, schedule.WednesdayActive);
            db.AddInParameter(dbCommand, "@ThursdayActive", DbType.Boolean, schedule.ThursdayActive);
            db.AddInParameter(dbCommand, "@FridayActive", DbType.Boolean, schedule.FridayActive);
            db.AddInParameter(dbCommand, "@SaturdayActive", DbType.Boolean, schedule.SaturdayActive);
            db.AddInParameter(dbCommand, "@SundayActive", DbType.Boolean, schedule.SundayActive);

            try
            {
                if (transaction == null)
                {

                    using (IDataReader reader = db.ExecuteReader(dbCommand))
                    {
                        while (reader.Read())
                        {
                            //Read in assigned ID
                            schedule.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                        }
                    }
                }
                else
                {
                    using (IDataReader reader = db.ExecuteReader(dbCommand, transaction))
                    {
                        while (reader.Read())
                        {
                            //Read in assigned ID
                            schedule.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("BucketViewDAL", "UpdateBucketViewExceptionFixedSchedule", ex);
                schedule = null;
            }

            return schedule;
        }

        public BucketViewExceptionFixedSchedule SaveBucketViewExceptionFixedSchedule(BucketViewExceptionFixedSchedule schedule, DbTransaction transaction = null)
        {
            if (schedule.ID == -1)
            {
                schedule = InsertBucketViewExceptionFixedSchedule(schedule, transaction);
            }
            else
            {
                schedule = UpdateBucketViewExceptionFixedSchedule(schedule, transaction);
            }

            return schedule;
        }

        public List<BucketViewExceptionLocationType> GetBucketViewExceptionLocationTypeList()
        {
            List<BucketViewExceptionLocationType> list = new List<BucketViewExceptionLocationType>();

            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_BucketViewExceptionLocationType_Get");
            
            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        BucketViewExceptionLocationType data = new BucketViewExceptionLocationType();

                        data.ID = SafeDataUtil.SafeLong(reader["ID"]);
                        data.Name = SafeDataUtil.SafeString(reader["Name"]);
                        data.PropertyID = SafeDataUtil.SafeLong(reader["PropertyID"]);

                        list.Add(data);
                    }
                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("BucketViewDAL", "GetBucketViewExceptionLocationTypeList", ex);
                list.Clear();
            }

            return list;
        }

        public List<BucketViewExceptionLocation> GetBucketViewExceptionLocationList(long bucketViewExceptionID)
        {
            List<BucketViewExceptionLocation> list = new List<BucketViewExceptionLocation>();

            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_BucketViewExceptionLocation_Get");
            db.AddInParameter(dbCommand, "@BucketViewExceptionID", DbType.Int64, bucketViewExceptionID);

            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        BucketViewExceptionLocation data = new BucketViewExceptionLocation();

                        data.BucketViewExceptionID = SafeDataUtil.SafeLong(reader["BucketViewExceptionID"]);
                        data.BucketViewExceptionLocationTypeID = SafeDataUtil.SafeLong(reader["BucketViewExceptionLocationTypeID"]);
                        data.Name = SafeDataUtil.SafeString(reader["Name"]);
                        data.PropertyID = SafeDataUtil.SafeLong(reader["PropertyID"]);

                        list.Add(data);
                    }
                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("BucketViewDAL", "GetBucketViewExceptionLocationList", ex);
                list.Clear();
            }

            return list;
        }

        public bool SaveBucketViewExceptionLocation(BucketViewExceptionLocation location)
        {
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_BucketViewExceptionLocation_Insert");
            db.AddInParameter(dbCommand, "@BucketviewExceptionLocationTypeID", DbType.Int64, location.BucketViewExceptionLocationTypeID);
            db.AddInParameter(dbCommand, "@BucketViewExceptionID", DbType.Int64, location.BucketViewExceptionID);

            bool result = false;

            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        result = true;
                    }
                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("BucketViewDAL", "SaveBucketViewExceptionLocation", ex);
            }

            return result;
        }

        public bool DeleteBucketViewExceptionLocation(BucketViewExceptionLocation location)
        {
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_BucketViewExceptionLocation_Delete");
            db.AddInParameter(dbCommand, "@BucketviewExceptionLocationTypeID", DbType.Int64, location.BucketViewExceptionLocationTypeID);
            db.AddInParameter(dbCommand, "@BucketViewExceptionID", DbType.Int64, location.BucketViewExceptionID);

            bool result = false;

            try
            {
                var rowsAffected = db.ExecuteNonQuery(dbCommand);

                result = rowsAffected > 0;
            }
            catch (Exception ex)
            {
                logger.InsertLog("BucketViewDAL", "DeleteBucketViewExceptionLocation", ex);
            }

            return result;
        }

        //public List<BucketViewExceptionPropertyType> GetBucketViewExceptionPropertyTypeList()
        //{
        //    List<BucketViewExceptionPropertyType> list = new List<BucketViewExceptionPropertyType>();

        //    DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_BucketViewExceptionPropertyType_Get");

        //    try
        //    {
        //        var reader = db.ExecuteReader(dbCommand);

        //        while (reader.Read())
        //        {
        //            BucketViewExceptionPropertyType data = new BucketViewExceptionPropertyType();

        //            data.ID = SafeDataUtil.SafeLong(reader["ID"]);
        //            data.Name = SafeDataUtil.SafeString(reader["Name"]);
        //            data.PropertyID = SafeDataUtil.SafeLong(reader["PropertyID"]);

        //            list.Add(data);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        logger.InsertLog("BucketViewDAL", "GetBucketViewExceptionPropertyTypeList", ex);
        //        list.Clear();
        //    }

        //    return list;
        //}

        public List<BucketViewExceptionProperty> GetBucketViewExceptionPropertyList(long bucketViewExceptionID)
        {
            List<BucketViewExceptionProperty> list = new List<BucketViewExceptionProperty>();

            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_BucketViewExceptionProperty_Get");
            db.AddInParameter(dbCommand, "@BucketViewExceptionID", DbType.Int64, bucketViewExceptionID);

            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        BucketViewExceptionProperty data = new BucketViewExceptionProperty();

                        data.BucketViewExceptionID = SafeDataUtil.SafeLong(reader["BucketViewExceptionID"]);
                        data.BucketViewExceptionPropertyTypeID = SafeDataUtil.SafeLong(reader["BucketViewExceptionPropertyTypeID"]);
                        data.Name = SafeDataUtil.SafeString(reader["Name"]);
                        data.PropertyID = SafeDataUtil.SafeLong(reader["PropertyID"]);

                        list.Add(data);
                    }
                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("BucketViewDAL", "GetBucketViewExceptionPropertyList", ex);
                list.Clear();
            }

            return list;
        }

        public bool SaveBucketViewExceptionProperty(BucketViewExceptionProperty Property)
        {
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_BucketViewExceptionProperty_Insert");
            db.AddInParameter(dbCommand, "@BucketviewExceptionPropertyTypeID", DbType.Int64, Property.BucketViewExceptionPropertyTypeID);
            db.AddInParameter(dbCommand, "@BucketViewExceptionID", DbType.Int64, Property.BucketViewExceptionID);

            bool result = false;

            try
            {
                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        result = true;
                    }
                }
            }
            catch (Exception ex)
            {
                logger.InsertLog("BucketViewDAL", "SaveBucketViewExceptionProperty", ex);
            }

            return result;
        }

        public bool DeleteBucketViewExceptionProperty(BucketViewExceptionProperty Property)
        {
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_X_BucketViewExceptionProperty_Delete");
            db.AddInParameter(dbCommand, "@BucketviewExceptionPropertyTypeID", DbType.Int64, Property.BucketViewExceptionPropertyTypeID);
            db.AddInParameter(dbCommand, "@BucketViewExceptionID", DbType.Int64, Property.BucketViewExceptionID);

            bool result = false;

            try
            {
                var rowsAffected = db.ExecuteNonQuery(dbCommand);

                result = rowsAffected > 0;
            }
            catch (Exception ex)
            {
                logger.InsertLog("BucketViewDAL", "DeleteBucketViewExceptionProperty", ex);
            }

            return result;
        }
    }
}

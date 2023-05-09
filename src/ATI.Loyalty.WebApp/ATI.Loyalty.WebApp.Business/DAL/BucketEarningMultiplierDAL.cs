using BUSINESS.DAL.Interface;
using ATI.Loyalty.Common.Shared.Helpers;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using ConnectionString = BUSINESS.Config.ConnectionString;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Common.Shared;
using Microsoft.Practices.EnterpriseLibrary.Data;
using ATI.Loyalty.WebApp.Entity;

namespace BUSINESS.DAL
{
    public class BucketEarningMultiplierDAL : IBucketEarningMultiplierDAL
    {
        #region Procs

        private const string UspUcPlMultipliersMrg = "FLX.usp_UCXPointMultiplier_mrg";
        private const string UspUcXPointMultipliersSel = "FLX.usp_UCXPointMultiplier_sel";
        private const string UspUcXPointMultiplierScheduleGet = "FLX.USP_UC_X_PointMultiplierSchedule_Get";
        private const string UspUcXPointPointMultiplierScheduleInsert = "FLX.usp_UCXPointMultiplierSchedule_mrg";

        #endregion Procs

        public long AddOrUpdateMultiplier(BucketEarningMultiplier bucketEarningMultiplier)
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString.LoyaltyConnectionString))
            {
                using (SqlCommand command = new SqlCommand { CommandText = UspUcPlMultipliersMrg, CommandType = CommandType.StoredProcedure, Connection = connection })
                {
                    if (bucketEarningMultiplier.ID > 0)
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@PointMultiplierID", Value = bucketEarningMultiplier.ID, SqlDbType = SqlDbType.BigInt, Direction = ParameterDirection.InputOutput });
                    }
                    else
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@PointMultiplierID", Value = DBNull.Value, SqlDbType = SqlDbType.BigInt, Direction = ParameterDirection.InputOutput });
                    }
                    command.Parameters.Add(new SqlParameter { ParameterName = "@Name", Value = bucketEarningMultiplier.Name, SqlDbType = SqlDbType.VarChar });
                    command.Parameters.Add(new SqlParameter { ParameterName = "@BaseBucketViewID", Value = bucketEarningMultiplier.BaseBucketViewID, SqlDbType = SqlDbType.SmallInt });
                    command.Parameters.Add(new SqlParameter { ParameterName = "@TargetBucketViewID", Value = bucketEarningMultiplier.TargetBucketViewID, SqlDbType = SqlDbType.SmallInt });
                    command.Parameters.Add(new SqlParameter { ParameterName = "@Multiplier", Value = bucketEarningMultiplier.Multiplier, SqlDbType = SqlDbType.Int });
                    command.Parameters.Add(new SqlParameter { ParameterName = "@MaxEarningLimit", Value = bucketEarningMultiplier.MaxBaseEarning, SqlDbType = SqlDbType.Decimal });
                    command.Parameters.Add(new SqlParameter { ParameterName = "@PointMultiplierStatusID", Value = bucketEarningMultiplier.StatusID, SqlDbType = SqlDbType.BigInt });
                    command.Parameters.Add(new SqlParameter { ParameterName = "@IsTierFilterEnabled", Value = bucketEarningMultiplier.IsTierFilterEnabled, SqlDbType = SqlDbType.Bit });
                    command.Parameters.Add(new SqlParameter { ParameterName = "@IsAssetFilterEnabled", Value = bucketEarningMultiplier.IsAssetFilterEnabled, SqlDbType = SqlDbType.Bit });
                    command.Parameters.Add(new SqlParameter { ParameterName = "@IsGameFilterEnabled", Value = bucketEarningMultiplier.IsGameFilterEnabled, SqlDbType = SqlDbType.Bit });
                    command.Parameters.Add(new SqlParameter { ParameterName = "@IsUserGroupFilterEnabled", Value = bucketEarningMultiplier.IsUserGroupFilterEnabled, SqlDbType = SqlDbType.Bit });                    
                    command.Parameters.Add(new SqlParameter { ParameterName = "@PointMultiplierTiers", Value = bucketEarningMultiplier.bucketEarningMultiplierTiers.ToDataTable(), SqlDbType = SqlDbType.Structured, TypeName = "FLX.tPointMultiplierTiers" });
                    
                    if (string.IsNullOrEmpty(bucketEarningMultiplier.GameFilterText))
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@GameFilterText", Value = DBNull.Value, SqlDbType = SqlDbType.VarChar });
                    }
                    else
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@GameFilterText", Value = bucketEarningMultiplier.GameFilterText, SqlDbType = SqlDbType.VarChar });
                    }
                    if (string.IsNullOrEmpty(bucketEarningMultiplier.UserGroupID))
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@UserGroupID", Value = DBNull.Value, SqlDbType = SqlDbType.VarChar });
                    }
                    else
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@UserGroupID", Value = bucketEarningMultiplier.UserGroupID, SqlDbType = SqlDbType.VarChar });
                    }
                    if (bucketEarningMultiplier.AssetGroupID > 0)
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@AssetGroupID", Value = bucketEarningMultiplier.AssetGroupID, SqlDbType = SqlDbType.BigInt });
                    }
                    else
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@AssetGroupID", Value = DBNull.Value, SqlDbType = SqlDbType.BigInt });
                    }
                    if (bucketEarningMultiplier.IsAssetGroupIncluded == null)
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@IsAssetGroupIncluded", Value = DBNull.Value, SqlDbType = SqlDbType.Bit });
                    } 
                    else
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@IsAssetGroupIncluded", Value = bucketEarningMultiplier.IsAssetGroupIncluded, SqlDbType = SqlDbType.Bit });
                    }
                    if (bucketEarningMultiplier.TimeFrameID > 0)
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@TimeFrameID", Value = bucketEarningMultiplier.TimeFrameID, SqlDbType = SqlDbType.BigInt });
                    }
                    else
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@TimeFrameID", Value = DBNull.Value, SqlDbType = SqlDbType.BigInt });
                    }
                    if (bucketEarningMultiplier.GenderID > 0)
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@GenderID", Value = bucketEarningMultiplier.GenderID, SqlDbType = SqlDbType.BigInt });
                    }
                    else
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@GenderID", Value = DBNull.Value, SqlDbType = SqlDbType.BigInt });
                    }
                    if (bucketEarningMultiplier.AgeFilterTypeID > 0)
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@AgeFilterTypeID", Value = bucketEarningMultiplier.AgeFilterTypeID, SqlDbType = SqlDbType.TinyInt });
                    }
                    else
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@AgeFilterTypeID", Value = DBNull.Value, SqlDbType = SqlDbType.TinyInt });
                    }
                    if (bucketEarningMultiplier.FromAge > 0)
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@FromAge", Value = bucketEarningMultiplier.FromAge, SqlDbType = SqlDbType.TinyInt });
                    }
                    else
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@FromAge", Value = DBNull.Value, SqlDbType = SqlDbType.TinyInt });
                    }

                    if (bucketEarningMultiplier.ToAge > 0)
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@ToAge", Value = bucketEarningMultiplier.ToAge, SqlDbType = SqlDbType.TinyInt });
                    }
                    else
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@ToAge", Value = DBNull.Value, SqlDbType = SqlDbType.TinyInt });
                    }
                    command.Parameters.Add(new SqlParameter { ParameterName = "@UserID", Value = bucketEarningMultiplier.UserID, SqlDbType = SqlDbType.BigInt });
                    command.Parameters.Add(new SqlParameter { ParameterName = "@MenuID", Value = bucketEarningMultiplier.MenuID, SqlDbType = SqlDbType.BigInt });

                    if (command.Connection.State != ConnectionState.Open)
                    {
                        command.Connection.Open();
                    }

                    using (SqlTransaction sqlTran = connection.BeginTransaction())
                    {
                        command.Transaction = sqlTran;
                        command.ExecuteNonQuery();
                        sqlTran.Commit();
                    }

                    long result = (long)command.Parameters["@PointMultiplierID"].Value;
                    return result;
                }
            }
        }

        public bool AddOrUpdateSchedule(BucketEarningMultiplierSchedule schedule)
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString.LoyaltyConnectionString))
            {
                using (SqlCommand command = new SqlCommand { CommandText = UspUcXPointPointMultiplierScheduleInsert, CommandType = CommandType.StoredProcedure, Connection = connection })
                {
                    command.Parameters.Add(new SqlParameter { ParameterName = "@PointMultiplierID", Value = schedule.MultiplierID, SqlDbType = SqlDbType.BigInt });
                    command.Parameters.Add(new SqlParameter { ParameterName = "@UserID", Value = schedule.UserID, SqlDbType = SqlDbType.Int });
                    if (schedule.MenuID > 0)
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@MenuID", Value = schedule.MenuID, SqlDbType = SqlDbType.BigInt });
                    }
                    else
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@MenuID", Value = DBNull.Value, SqlDbType = SqlDbType.BigInt });
                    }
                    command.Parameters.Add(new SqlParameter { ParameterName = "@IsSchedulebyday", Value = schedule.ScheduleByDay, SqlDbType = SqlDbType.Bit });
                  
                    if (schedule.StartDate != null)
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@StartDate", Value = schedule.StartDate, SqlDbType = SqlDbType.Date });
                    }
                    else
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@StartDate", Value = DBNull.Value, SqlDbType = SqlDbType.Date });
                    }
                    if (schedule.StartTime != null)
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@StartTime", Value = schedule.StartTime, SqlDbType = SqlDbType.Time });
                    }
                    else
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@StartTime", Value = DBNull.Value, SqlDbType = SqlDbType.Time });
                    }
                    if (schedule.EndDate != null)
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@EndDate", Value = schedule.EndDate, SqlDbType = SqlDbType.Date });
                    }
                    else
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@EndDate", Value = DBNull.Value, SqlDbType = SqlDbType.Date });
                    }
                    if (schedule.EndTime != null)
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@EndTime", Value = schedule.EndTime, SqlDbType = SqlDbType.Time });
                    }
                    else
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@EndTime", Value = DBNull.Value, SqlDbType = SqlDbType.Time });
                    }
                    //Monday
                    if (schedule.IsMonday != null)
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@IsMonday", Value = schedule.IsMonday, SqlDbType = SqlDbType.Bit });
                    }
                    else
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@IsMonday", Value = DBNull.Value, SqlDbType = SqlDbType.Bit });
                    }
                    if (schedule.MonAllDay != null)
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@MonAllDay", Value = schedule.MonAllDay, SqlDbType = SqlDbType.Bit });
                    }
                    else
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@MonAllDay", Value = DBNull.Value, SqlDbType = SqlDbType.Bit });
                    }
                    if (schedule.MonStartTime != null)
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@MonStartTime", Value = schedule.MonStartTime, SqlDbType = SqlDbType.Time });
                    }
                    else
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@MonStartTime", Value = DBNull.Value, SqlDbType = SqlDbType.Time });
                    }
                    if (schedule.MonEndTime != null)
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@MonEndTime", Value = schedule.MonEndTime, SqlDbType = SqlDbType.Time });
                    }
                    else
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@MonEndTime", Value = DBNull.Value, SqlDbType = SqlDbType.Time });
                    }
                    //Tuesday
                    if (schedule.IsTuesday != null)
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@IsTuesday", Value = schedule.IsTuesday, SqlDbType = SqlDbType.Bit });
                    }
                    else
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@IsTuesday", Value = DBNull.Value, SqlDbType = SqlDbType.Bit });
                    }
                    if (schedule.TueAllDay != null)
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@TueAllDay", Value = schedule.TueAllDay, SqlDbType = SqlDbType.Bit });
                    }
                    else
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@TueAllDay", Value = DBNull.Value, SqlDbType = SqlDbType.Bit });
                    }
                    if (schedule.TueStartTime != null)
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@TueStartTime", Value = schedule.TueStartTime, SqlDbType = SqlDbType.Time });
                    }
                    else
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@TueStartTime", Value = DBNull.Value, SqlDbType = SqlDbType.Time });
                    }
                    if (schedule.TueEndTime != null)
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@TueEndTime", Value = schedule.TueEndTime, SqlDbType = SqlDbType.Time });
                    }
                    else
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@TueEndTime", Value = DBNull.Value, SqlDbType = SqlDbType.Time });
                    }
                    //Wednesday
                    if (schedule.IsWednesday != null)
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@IsWednesday", Value = schedule.IsWednesday, SqlDbType = SqlDbType.Bit });
                    }
                    else
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@IsWednesday", Value = DBNull.Value, SqlDbType = SqlDbType.Bit });
                    }
                    if (schedule.WedAllDay != null)
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@WedAllDay", Value = schedule.WedAllDay, SqlDbType = SqlDbType.Bit });
                    }
                    else
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@WedAllDay", Value = DBNull.Value, SqlDbType = SqlDbType.Bit });
                    }
                    if (schedule.WedStartTime != null)
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@WedStartTime", Value = schedule.WedStartTime, SqlDbType = SqlDbType.Time });
                    }
                    else
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@WedStartTime", Value = DBNull.Value, SqlDbType = SqlDbType.Time });
                    }
                    if (schedule.WedEndTime != null)
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@WedEndTime", Value = schedule.WedEndTime, SqlDbType = SqlDbType.Time });
                    }
                    else
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@WedEndTime", Value = DBNull.Value, SqlDbType = SqlDbType.Time });
                    }
                    //Thursday
                    if (schedule.IsThursday != null)
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@IsThursday", Value = schedule.IsThursday, SqlDbType = SqlDbType.Bit });
                    }
                    else
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@IsThursday", Value = DBNull.Value, SqlDbType = SqlDbType.Bit });
                    }
                    if (schedule.ThuAllDay != null)
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@ThuAllDay", Value = schedule.ThuAllDay, SqlDbType = SqlDbType.Bit });
                    }
                    else
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@ThuAllDay", Value = DBNull.Value, SqlDbType = SqlDbType.Bit });
                    }
                    if (schedule.ThuStartTime != null)
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@ThuStartTime", Value = schedule.ThuStartTime, SqlDbType = SqlDbType.Time });
                    }
                    else
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@ThuStartTime", Value = DBNull.Value, SqlDbType = SqlDbType.Time });
                    }
                    if (schedule.ThuEndTime != null)
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@ThuEndTime", Value = schedule.ThuEndTime, SqlDbType = SqlDbType.Time });
                    }
                    else
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@ThuEndTime", Value = DBNull.Value, SqlDbType = SqlDbType.Time });
                    }
                    //Friday
                    if (schedule.IsFriday != null)
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@IsFriday", Value = schedule.IsFriday, SqlDbType = SqlDbType.Bit });
                    }
                    else
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@IsFriday", Value = DBNull.Value, SqlDbType = SqlDbType.Bit });
                    }
                    if (schedule.FriAllDay != null)
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@FriAllDay", Value = schedule.FriAllDay, SqlDbType = SqlDbType.Bit });
                    }
                    else
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@FriAllDay", Value = DBNull.Value, SqlDbType = SqlDbType.Bit });
                    }
                    if (schedule.FriStartTime != null)
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@FriStartTime", Value = schedule.FriStartTime, SqlDbType = SqlDbType.Time });
                    }
                    else
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@FriStartTime", Value = DBNull.Value, SqlDbType = SqlDbType.Time });
                    }
                    if (schedule.FriEndTime != null)
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@FriEndTime", Value = schedule.FriEndTime, SqlDbType = SqlDbType.Time });
                    }
                    else
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@FriEndTime", Value = DBNull.Value, SqlDbType = SqlDbType.Time });
                    }
                    //Saturday
                    if (schedule.IsSaturday != null)
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@IsSaturday", Value = schedule.IsSaturday, SqlDbType = SqlDbType.Bit });
                    }
                    else
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@IsSaturday", Value = DBNull.Value, SqlDbType = SqlDbType.Bit });
                    }
                    if (schedule.SatAllDay != null)
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@SatAllDay", Value = schedule.SatAllDay, SqlDbType = SqlDbType.Bit });
                    }
                    else
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@SatAllDay", Value = DBNull.Value, SqlDbType = SqlDbType.Bit });
                    }
                    if (schedule.SatStartTime != null)
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@SatStartTime", Value = schedule.SatStartTime, SqlDbType = SqlDbType.Time });
                    }
                    else
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@SatStartTime", Value = DBNull.Value, SqlDbType = SqlDbType.Time });
                    }
                    if (schedule.SatEndTime != null)
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@SatEndTime", Value = schedule.SatEndTime, SqlDbType = SqlDbType.Time });
                    }
                    else
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@SatEndTime", Value = DBNull.Value, SqlDbType = SqlDbType.Time });
                    }
                    //Sunday
                    if (schedule.IsSunday != null)
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@IsSunday", Value = schedule.IsSunday, SqlDbType = SqlDbType.Bit });
                    }
                    else
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@IsSunday", Value = DBNull.Value, SqlDbType = SqlDbType.Bit });
                    }
                    if (schedule.SunAllDay != null)
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@SunAllDay", Value = schedule.SunAllDay, SqlDbType = SqlDbType.Bit });
                    }
                    else
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@SunAllDay", Value = DBNull.Value, SqlDbType = SqlDbType.Bit });
                    }
                    if (schedule.SunStartTime != null)
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@SunStartTime", Value = schedule.SunStartTime, SqlDbType = SqlDbType.Time });
                    }
                    else
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@SunStartTime", Value = DBNull.Value, SqlDbType = SqlDbType.Time });
                    }
                    if (schedule.SunEndTime != null)
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@SunEndTime", Value = schedule.SunEndTime, SqlDbType = SqlDbType.Time });
                    }
                    else
                    {
                        command.Parameters.Add(new SqlParameter { ParameterName = "@SunEndTime", Value = DBNull.Value, SqlDbType = SqlDbType.Time });
                    }

                    if (command.Connection.State != ConnectionState.Open)
                    {
                        command.Connection.Open();
                    }

                    using (SqlTransaction sqlTran = connection.BeginTransaction())
                    {
                        command.Transaction = sqlTran;
                        command.ExecuteNonQuery();
                        sqlTran.Commit();
                    }
                }
                return true;
            }
        }

        public List<BucketEarningMultiplier> GetAllMultipliers(long? multiplierID = null)
        {
            List<BucketEarningMultiplier> bucketEarningMultipliers = new List<BucketEarningMultiplier>();
            List<MultiplierMappedTier> multiplierTiers = new List<MultiplierMappedTier>();
            SqlDataReader reader = null;

            using (SqlConnection connection = new SqlConnection(ConnectionString.LoyaltyConnectionString))
            {              
                

                    using (SqlCommand command = new SqlCommand { CommandText = UspUcXPointMultipliersSel, CommandType = CommandType.StoredProcedure, Connection = connection })
                    {
                        if (multiplierID != null)
                        {
                            command.Parameters.Add(new SqlParameter { ParameterName = "@PointMultiplierID", Value = multiplierID, SqlDbType = SqlDbType.BigInt });
                        }

                        if (command.Connection.State != ConnectionState.Open)
                        {
                            command.Connection.Open();
                        }

                        reader = command.ExecuteReader();

                        while (reader.HasRows)
                        {
                            while (reader.Read())                            
                            {
                                BucketEarningMultiplier multiplier = new BucketEarningMultiplier();
                                multiplier.ID = Convert.ToInt64(reader["PointMultiplierID"]);
                                multiplier.Name = (reader["Name"] == DBNull.Value) ? string.Empty : Convert.ToString(reader["Name"]);
                                multiplier.Multiplier = Convert.ToInt32(reader["Multiplier"]);
                                multiplier.MaxBaseEarning = Convert.ToDecimal(reader["MaxEarningLimit"]);
                                if (reader["BaseBucketViewID"] != DBNull.Value)
                                {
                                    multiplier.BaseBucketViewID = Convert.ToInt32(reader["BaseBucketViewID"]);
                                }
                                if (reader["TargetBucketViewID"] != DBNull.Value)
                                {
                                    multiplier.TargetBucketViewID = Convert.ToInt32(reader["TargetBucketViewID"]);
                                }
                                if (reader["PointMultiplierStatusID"] != DBNull.Value)
                                {
                                    multiplier.StatusID = Convert.ToInt64(reader["PointMultiplierStatusID"]);
                                }
                                if (reader["TimeFrameID"] != DBNull.Value)
                                {
                                    multiplier.TimeFrameID = Convert.ToInt64(reader["TimeFrameID"]);
                                }
                                if (reader["IsTierFilterEnabled"] != DBNull.Value)
                                {
                                    multiplier.IsTierFilterEnabled = Convert.ToBoolean(reader["IsTierFilterEnabled"]);
                                }
                                if (reader["IsAssetFilterEnabled"] != DBNull.Value)
                                {
                                    multiplier.IsAssetFilterEnabled = Convert.ToBoolean(reader["IsAssetFilterEnabled"]);
                                }
                                if (reader["IsAssetFilterEnabled"] != DBNull.Value)
                                {
                                    multiplier.IsGameFilterEnabled = Convert.ToBoolean(reader["IsGameFilterEnabled"]);
                                }
                                multiplier.GameFilterText = (reader["GameFilterText"] == DBNull.Value) ? string.Empty : Convert.ToString(reader["GameFilterText"]);
                                if (reader["IsAssetFilterEnabled"] != DBNull.Value)
                                {
                                    multiplier.IsUserGroupFilterEnabled = Convert.ToBoolean(reader["IsUserGroupFilterEnabled"]);
                                }
                                multiplier.UserGroupID = (reader["UserGroupID"] == DBNull.Value) ? string.Empty : Convert.ToString(reader["UserGroupID"]);
                                if (reader["AssetGroupID"] != DBNull.Value)
                                {
                                    multiplier.AssetGroupID = Convert.ToInt64(reader["AssetGroupID"]);
                                }
                                if (reader["IsAssetGroupIncluded"] != DBNull.Value)
                                {
                                    multiplier.IsAssetGroupIncluded = Convert.ToBoolean(reader["IsAssetGroupIncluded"]);
                                }
                                if (reader["GenderID"] != DBNull.Value)
                                {
                                    multiplier.GenderID = Convert.ToInt64(reader["GenderID"]);
                                }
                                if (reader["AgeFilterTypeID"] != DBNull.Value)
                                {
                                    multiplier.AgeFilterTypeID = Convert.ToByte(reader["AgeFilterTypeID"]);
                                }
                                if (reader["FromAge"] != DBNull.Value)
                                {
                                    multiplier.FromAge = Convert.ToByte(reader["FromAge"]);
                                }
                                if (reader["ToAge"] != DBNull.Value)
                                {
                                    multiplier.ToAge = Convert.ToByte(reader["ToAge"]);
                                }
                                bucketEarningMultipliers.Add(multiplier);
                            }

                        reader.NextResult();

                            while (reader.Read())
                            {
                                MultiplierMappedTier multiplierTier = new MultiplierMappedTier();
                                multiplierTier.TierID = Convert.ToInt64(reader["TierID"]);
                                multiplierTier.MaxTierEarning = Convert.ToInt32(reader["MultiplierLimit"]);
                                multiplierTier.Active = Convert.ToBoolean(reader["Active"]);
                                long multiplierId = Convert.ToInt64(reader["PointMultiplierID"]);

                                multiplierTiers.Add(new MultiplierMappedTier
                                {
                                    MultiplierID = multiplierId,
                                    TierID = multiplierTier.TierID,
                                    Active = multiplierTier.Active,
                                    MaxTierEarning = multiplierTier.MaxTierEarning
                                });
                            }
                        }

                        if (multiplierTiers.Any())
                        {
                            bucketEarningMultipliers.ForEach(item =>
                            {
                                List<BucketEarningMultiplierTier> list = new List<BucketEarningMultiplierTier>();
                                var tiers = multiplierTiers.FindAll(x => x.MultiplierID == item.ID);
                                tiers?.ForEach(tier =>
                                {
                                    list.Add(new BucketEarningMultiplierTier { TierID = tier.TierID, MaxTierEarning = tier.MaxTierEarning, Active = tier.Active });
                                });
                                item.bucketEarningMultiplierTiers = list;
                            });
                        }
                    }                

                return bucketEarningMultipliers;
            }
        }


        public BucketEarningMultiplierSchedule GetMultiplierSchedule(Int64 pointMultiplierId)
        {

            SqlDataReader reader = null;
            BucketEarningMultiplierSchedule bucketEarningMultiplierSchedule = new BucketEarningMultiplierSchedule();
            using (SqlConnection connection = new SqlConnection(ConnectionString.LoyaltyConnectionString))
            {
                using (SqlCommand command = new SqlCommand { CommandText = UspUcXPointMultiplierScheduleGet, CommandType = CommandType.StoredProcedure, Connection = connection })
                {
                    command.Parameters.Add(new SqlParameter { ParameterName = "@PointMultiplierID", Value = pointMultiplierId, SqlDbType = SqlDbType.BigInt });

                    if (command.Connection.State != ConnectionState.Open)
                    {
                        command.Connection.Open();
                    }

                    reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        if (reader["PointMultiplierScheduleID"] != DBNull.Value)
                        {
                            bucketEarningMultiplierSchedule.ScheduleId = Convert.ToInt64(reader["PointMultiplierScheduleID"]);
                        }

                        if (reader["PointMultiplierID"] != DBNull.Value)
                        {
                            bucketEarningMultiplierSchedule.MultiplierID = Convert.ToInt64(reader["PointMultiplierID"]);
                        }

                        if (reader["StartDate"] != DBNull.Value)
                        {
                            bucketEarningMultiplierSchedule.StartDate = Convert.ToDateTime(reader["StartDate"]);
                        }

                        if (reader["StartTime"] != DBNull.Value)
                        {
                            bucketEarningMultiplierSchedule.StartTime = TimeSpan.Parse(reader["StartTime"].ToString());
                        }

                        if (reader["EndDate"] != DBNull.Value)
                        {
                            bucketEarningMultiplierSchedule.EndDate = Convert.ToDateTime(reader["EndDate"]);
                        }

                        if (reader["EndTime"] != DBNull.Value)
                        {
                            bucketEarningMultiplierSchedule.EndTime = TimeSpan.Parse(reader["EndTime"].ToString());
                        }

                        if (reader["MonStartTime"] != DBNull.Value)
                        {
                            bucketEarningMultiplierSchedule.MonStartTime = TimeSpan.Parse(reader["MonStartTime"].ToString());
                        }

                        if (reader["MonEndTime"] != DBNull.Value)
                        {
                            bucketEarningMultiplierSchedule.MonEndTime = TimeSpan.Parse(reader["MonEndTime"].ToString());

                        }

                        if (reader["MonAllDay"] != DBNull.Value)
                        {
                            bucketEarningMultiplierSchedule.MonAllDay = Convert.ToBoolean(reader["MonAllDay"]);
                        }

                        if (reader["TueStartTime"] != DBNull.Value)
                        {
                            bucketEarningMultiplierSchedule.TueStartTime = TimeSpan.Parse(reader["TueStartTime"].ToString());
                        }

                        if (reader["TueEndTime"] != DBNull.Value)
                        {
                            bucketEarningMultiplierSchedule.TueEndTime = TimeSpan.Parse(reader["TueEndTime"].ToString());
                        }

                        if (reader["TueAllDay"] != DBNull.Value)
                        {
                            bucketEarningMultiplierSchedule.TueAllDay = Convert.ToBoolean(reader["TueAllDay"]);
                        }

                        if (reader["WedStartTime"] != DBNull.Value)
                        {
                            bucketEarningMultiplierSchedule.WedStartTime = TimeSpan.Parse(reader["WedStartTime"].ToString());
                        }

                        if (reader["WedEndTime"] != DBNull.Value)
                        {
                            bucketEarningMultiplierSchedule.WedEndTime = TimeSpan.Parse(reader["WedEndTime"].ToString());
                        }
                        if (reader["WedAllDay"] != DBNull.Value)
                        {
                            bucketEarningMultiplierSchedule.WedAllDay = Convert.ToBoolean(reader["WedAllDay"]);
                        }

                        if (reader["ThuStartTime"] != DBNull.Value)
                        {
                            bucketEarningMultiplierSchedule.ThuStartTime = TimeSpan.Parse(reader["ThuStartTime"].ToString());
                        }
                        if (reader["ThuEndTime"] != DBNull.Value)
                        {
                            bucketEarningMultiplierSchedule.ThuEndTime = TimeSpan.Parse(reader["ThuEndTime"].ToString());
                        }

                        if (reader["ThuAllDay"] != DBNull.Value)
                        {
                            bucketEarningMultiplierSchedule.ThuAllDay = Convert.ToBoolean(reader["ThuAllDay"]);
                        }

                        if (reader["FriStartTime"] != DBNull.Value)
                        {
                            bucketEarningMultiplierSchedule.FriStartTime = TimeSpan.Parse(reader["FriStartTime"].ToString());
                        }

                        if (reader["FriEndTime"] != DBNull.Value)
                        {
                            bucketEarningMultiplierSchedule.FriEndTime = TimeSpan.Parse(reader["FriEndTime"].ToString());
                        }

                        if (reader["FriAllDay"] != DBNull.Value)
                        {
                            bucketEarningMultiplierSchedule.FriAllDay = Convert.ToBoolean(reader["FriAllDay"]);
                        }

                        if (reader["SatStartTime"] != DBNull.Value)
                        {
                            bucketEarningMultiplierSchedule.SatStartTime = TimeSpan.Parse(reader["SatStartTime"].ToString());
                        }

                        if (reader["SatEndTime"] != DBNull.Value)
                        {
                            bucketEarningMultiplierSchedule.SatEndTime = TimeSpan.Parse(reader["SatEndTime"].ToString());
                        }

                        if (reader["SatAllDay"] != DBNull.Value)
                        {
                            bucketEarningMultiplierSchedule.SatAllDay = Convert.ToBoolean(reader["SatAllDay"]);
                        }
                        if (reader["SunStartTime"] != DBNull.Value)
                        {
                            bucketEarningMultiplierSchedule.SunStartTime = TimeSpan.Parse(reader["SunStartTime"].ToString());
                        }
                        if (reader["SunEndTime"] != DBNull.Value)
                        {
                            bucketEarningMultiplierSchedule.SunEndTime = TimeSpan.Parse(reader["SunEndTime"].ToString());
                        }
                        if (reader["SunAllDay"] != DBNull.Value)
                        {
                            bucketEarningMultiplierSchedule.SunAllDay = Convert.ToBoolean(reader["SunAllDay"]);
                        }
                        if (reader["IsSchedulebyday"] != DBNull.Value)
                        {
                            bucketEarningMultiplierSchedule.ScheduleByDay = Convert.ToBoolean(reader["IsSchedulebyday"]);
                        }
                        if (reader["IsMonday"] != DBNull.Value)
                        {
                            bucketEarningMultiplierSchedule.IsMonday = Convert.ToBoolean(reader["IsMonday"]);
                        }

                        if (reader["IsTuesday"] != DBNull.Value)
                        {
                            bucketEarningMultiplierSchedule.IsTuesday = Convert.ToBoolean(reader["IsTuesday"]);
                        }
                        if (reader["IsWednesday"] != DBNull.Value)
                        {
                            bucketEarningMultiplierSchedule.IsWednesday = Convert.ToBoolean(reader["IsWednesday"]);
                        }
                        if (reader["IsThursday"] != DBNull.Value)
                        {
                            bucketEarningMultiplierSchedule.IsThursday = Convert.ToBoolean(reader["IsThursday"]);
                        }
                        if (reader["IsFriday"] != DBNull.Value)
                        {
                            bucketEarningMultiplierSchedule.IsFriday = Convert.ToBoolean(reader["IsFriday"]);
                        }
                        if (reader["IsSaturday"] != DBNull.Value)
                        {
                            bucketEarningMultiplierSchedule.IsSaturday = Convert.ToBoolean(reader["IsSaturday"]);
                        }
                        if (reader["IsSunday"] != DBNull.Value)
                        {
                            bucketEarningMultiplierSchedule.IsSunday = Convert.ToBoolean(reader["IsSunday"]);
                        }
                    }

                }

            }
            return bucketEarningMultiplierSchedule;
        }
        //public List<GroupModel > GetMultiplierGroups(long multiplierId)
        //{
        //    List<GroupModel> groups = new List<GroupModel>();
        //    DatabaseProviderFactory factory = new DatabaseProviderFactory();
        //    var db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
        //    var dbCommand = db.GetStoredProcCommand("[Groups].[usp_PlayerGroupPeriodicMultiplier_sel]");

        //    {
        //        db.AddInParameter(dbCommand, "@MultiplierID", DbType.Int64, multiplierId);

        //        using (var resultSet = db.ExecuteDataSet(dbCommand))
        //        {

        //            if (resultSet.HasData(0))
        //            {
        //                foreach (DataRow row in resultSet.Tables[0].Rows)
        //                {
        //                    groups.Add(new GroupModel { GroupMasterID= DBUtil.Parse<int>(row["GroupMasterID"], 0),
        //                        GroupName= DBUtil.Parse<string>(row["GroupName"],string.Empty ),Active=true});

        //                }
        //            }
        //        }
        //    }

        //    return groups;
        //}

    }
}

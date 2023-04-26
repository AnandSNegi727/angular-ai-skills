using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ATI.Loyalty.Doorman.Common.Interfaces;
using ATI.Loyalty.Doorman.Data;
using System.Data;
using Microsoft.Practices.EnterpriseLibrary.Data;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.Rewards.DAL.Utilities;
using System.Data.SqlClient;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Entity;
using BoGroup = ATI.Loyalty.Models.BO.Group;
namespace ATI.Loyalty.Doorman.DAL
{
    public class DoormanDAL
    {
        private IDbConnect _conn;
        public DoormanDAL(IDbConnectFactory conn)
        {
            _conn = conn.Create();
        }

        #region Location & Doorman
        public List<LocationObject> GetLocationList(string ADGroupNames)
        {
            List<LocationObject> list = new List<LocationObject>();

            if (!_conn.IsConnected && !_conn.Connect())
                return null;

            try
            {
                IDbCommand cmd = _conn.CreateProcedure("USP_UC_X_ADGroupPropXref_Get");
                cmd.Parameters.Add(_conn.NewParameter("ADGroupIds", DbType.String, null));
                cmd.Parameters.Add(_conn.NewParameter("ADGroupNames", DbType.String, ADGroupNames));

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var data = new LocationObject();
                        data.PropertyID = reader.GetInt64(reader.GetOrdinal("PropertyID"));
                        //data.Active = reader.GetBoolean(reader.GetOrdinal("Active"));
                        data.DefaultFlag = reader.GetBoolean(reader.GetOrdinal("DefaultFlag"));
                        data.PropertyName = reader.GetString(reader.GetOrdinal("PropertyName"));
                        list.Add(data);
                    }
                    reader.Close();
                }
            }
            catch (Exception)
            {
            }

            return list;
        }
        public List<DoormanObject> GetDoormanList(long? Id, long? PropertyID)
        {
            List<DoormanObject> list = new List<DoormanObject>();

            if (!_conn.IsConnected && !_conn.Connect())
                return null;

            try
            {
                IDbCommand cmd = _conn.CreateProcedure("LNG.usp_UC_X_Lounge_Get");
                cmd.Parameters.Add(_conn.NewParameter("LoungeID", DbType.Int64, Id));
                cmd.Parameters.Add(_conn.NewParameter("PropertyID", DbType.Int64, PropertyID));

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var data = new DoormanObject();
                        data.ID = SafeDataUtil.SafeLong(reader["ID"]);
                        data.Name = SafeDataUtil.SafeString(reader["LoungeID"]);
                        data.Description = SafeDataUtil.SafeString(reader["Description"]);
                        data.NonGamingCompPrice = SafeDataUtil.SafeDecimal(reader["NonGamingCompPrice"]);
                        data.RevenueCenter = SafeDataUtil.SafeString(reader["RevenueCenter"]);
                        data.OutletID = SafeDataUtil.SafeLong(reader["OutletID"]);
                        data.AccessType = SafeDataUtil.SafeString(reader["AccessType"]);
                        list.Add(data);
                    }
                    reader.Close();
                }
            }
            catch (Exception)
            {
            }

            return list;
        }
        public List<Outlet> GetOutletListActive(long? ID, long? PropertyID)
        {
            List<Outlet> list = new List<Outlet>();

            list = GetOutletList(ID, PropertyID, true);

            return list;
        }
        public List<Outlet> GetOutletList(long? ID, long? PropertyID, bool Active)
        {
            List<Outlet> list = new List<Outlet>();

            if (!_conn.IsConnected && !_conn.Connect())
                return null;

            try
            {
                IDbCommand cmd = _conn.CreateProcedure("dbo.usp_UC_X_Outlet_GetAll");
                cmd.Parameters.Add(_conn.NewParameter("OutletID", DbType.Int64, ID));
                cmd.Parameters.Add(_conn.NewParameter("PropertyID", DbType.Int64, PropertyID));
                cmd.Parameters.Add(_conn.NewParameter("Active", DbType.Boolean, Active));

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var data = new Outlet();
                        data.OutletID = SafeDataUtil.SafeLong(reader["OutletID"]);
                        data.OutletName = SafeDataUtil.SafeString(reader["OutletName"]);
                        data.Active = SafeDataUtil.SafeBool(reader["Active"]);
                        list.Add(data);
                    }
                    reader.Close();
                }
            }
            catch (Exception)
            {
            }

            return list;

        }
        public bool InsUpdDelDoorman(DoormanObject one)
        {

            int rows = -1;
            var data = new ScheduleObject();

            if (!_conn.IsConnected && !_conn.Connect())
                return false;

            try
            {
                IDbCommand cmd;
                if (one.ID == 0)
                {
                    cmd = _conn.CreateProcedure("LNG.usp_UC_X_Lounge_Insert");
                    cmd.Parameters.Add(_conn.NewParameter("CreatedBy", DbType.String, one.UpdatedBy));
                }
                else
                {
                    cmd = _conn.CreateProcedure("LNG.usp_UC_X_Lounge_Update");
                    cmd.Parameters.Add(_conn.NewParameter("LoungeID", DbType.Int64, one.ID));
                    cmd.Parameters.Add(_conn.NewParameter("UpdatedBy", DbType.String, one.UpdatedBy));
                }
                cmd.Parameters.Add(_conn.NewParameter("Active", DbType.Boolean, one.Active));
                if (one.Active)
                {
                    if (one.Name!=null) cmd.Parameters.Add(_conn.NewParameter("LoungeID", DbType.String, one.Name));
                    if (one.Description!=null) cmd.Parameters.Add(_conn.NewParameter("Description", DbType.String, one.Description));
                    cmd.Parameters.Add(_conn.NewParameter("NonGamingCompPrice", DbType.Double, one.NonGamingCompPrice));
                    if (one.RevenueCenter!=null) cmd.Parameters.Add(_conn.NewParameter("RevenueCenter", DbType.String, one.RevenueCenter));
                    if (one.PropertyID!=0) cmd.Parameters.Add(_conn.NewParameter("PropertyID", DbType.Int64, one.PropertyID));
                    if (one.OutletID!=0) cmd.Parameters.Add(_conn.NewParameter("OutletID", DbType.Int64, one.OutletID));
                    if (one.AccessType!=null) cmd.Parameters.Add(_conn.NewParameter("AccessType", DbType.String, one.AccessType));

                }

                rows = cmd.ExecuteNonQuery();

            }
            catch (Exception)
            {
            }

            return rows > 0;
        }
        #endregion

        #region Schedule & Override Schedule
        public List<ScheduleObject> GetDoormanSchedule(long? ScheduleID, long? doormanId)
        {
            List<ScheduleObject> list = new List<ScheduleObject>();
            if (!_conn.IsConnected && !_conn.Connect())
                return null;

            try
            {
                IDbCommand cmd = _conn.CreateProcedure("LNG.usp_UC_X_LoungeSchedule_Get");
                cmd.Parameters.Add(_conn.NewParameter("ID", DbType.Int64, ScheduleID));
                cmd.Parameters.Add(_conn.NewParameter("LoungeID", DbType.Int64, doormanId));

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var data = new ScheduleObject();
                        data.ScheduleID = reader.GetInt64(reader.GetOrdinal("ID"));
                        data.DoormanID = reader.GetInt64(reader.GetOrdinal("LoungeID"));
                        data.Active = reader.GetBoolean(reader.GetOrdinal("Active"));
                        data.Name = reader.GetString(reader.GetOrdinal("LoungeID"));
                        data.Description = reader.GetString(reader.GetOrdinal("Description"));
                        data.PeakPrice = reader.GetDecimal(reader.GetOrdinal("PeakPrice"));
                        data.OffPeakPrice = reader.GetDecimal(reader.GetOrdinal("OffPeakPrice"));
                        data.Monday = reader.GetBoolean(reader.GetOrdinal("Monday"));
                        data.Tuesday = reader.GetBoolean(reader.GetOrdinal("Tuesday"));
                        data.Wednesday = reader.GetBoolean(reader.GetOrdinal("Wednesday"));
                        data.Thursday = reader.GetBoolean(reader.GetOrdinal("Thursday"));
                        data.Friday = reader.GetBoolean(reader.GetOrdinal("Friday"));
                        data.Saturday = reader.GetBoolean(reader.GetOrdinal("Saturday"));
                        data.Sunday = reader.GetBoolean(reader.GetOrdinal("Sunday"));
                        if (!reader.IsDBNull(reader.GetOrdinal("BucketViewID")))
                            data.BucketViewID = reader.GetInt16(reader.GetOrdinal("BucketViewID"));
                        list.Add(data);
                    }
                    reader.Close();
                }
            }
            catch (Exception)
            {
            }

            return list;
        }
        public List<OverrideScheduleObject> GetDoormanOverrideSchedule(long? OverrideScheduleID, long? doormanId)
        {
            List<OverrideScheduleObject> list = new List<OverrideScheduleObject>();

            if (!_conn.IsConnected && !_conn.Connect())
                return null;

            try
            {
                IDbCommand cmd = _conn.CreateProcedure("LNG.usp_UC_X_LoungeOverrideSchedule_Get");
                cmd.Parameters.Add(_conn.NewParameter("ID", DbType.Int64, OverrideScheduleID));
                cmd.Parameters.Add(_conn.NewParameter("LoungeID", DbType.Int64, doormanId));

                using(var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var data = new OverrideScheduleObject();
                        data.OverrideScheduleID = reader.GetInt64(reader.GetOrdinal("ID"));
                        data.DoormanID = reader.GetInt64(reader.GetOrdinal("LoungeID"));
                        data.Active = reader.GetBoolean(reader.GetOrdinal("Active"));
                        data.Name = reader.GetString(reader.GetOrdinal("LoungeID"));
                        data.Description = reader.GetString(reader.GetOrdinal("Description"));
                        data.Price = reader.GetDecimal(reader.GetOrdinal("Price"));
                        data.StartTime = reader.GetDateTime(reader.GetOrdinal("StartTime"));
                        data.EndTime = reader.GetDateTime(reader.GetOrdinal("EndTime"));
                        list.Add(data);
                    }
                    reader.Close();
                }
            }
            catch (Exception)
            {
            }

            return list;
        }
        public ScheduleObject InsUpdDoormanSchedule(ScheduleObject one)
        {
            long Id = 0;
            string spName = string.Empty;
            var data = new ScheduleObject();
            try
            {             
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                var  db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);                
               
                if (one.ScheduleID == 0)               
                    spName = "LNG.usp_UC_X_LoungeSchedule_Insert";                
                else
                    spName = "LNG.usp_UC_X_LoungeSchedule_Update";                

                using (SqlConnection con = new SqlConnection(db.ConnectionString))
                {
                    SqlTransaction transaction;
                    if (con.State == ConnectionState.Closed)
                    {
                        con.Open();
                    }
                    transaction = con.BeginTransaction();
                    using (SqlCommand cmd = new SqlCommand(spName, con, transaction))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        if (one.ScheduleID == 0)
                        {
                            SqlParameter ID = new SqlParameter("@ID", SqlDbType.BigInt)
                            {
                                Direction = ParameterDirection.Output
                            };
                            cmd.Parameters.Add(ID);
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@ID", one.ScheduleID);                          
                        }
                        cmd.Parameters.AddWithValue("@LoungeID", one.DoormanID);
                        cmd.Parameters.AddWithValue("@LoungeID", one.Name);
                        cmd.Parameters.AddWithValue("@Description", one.Description);
                        cmd.Parameters.AddWithValue("@OffPeakPrice", one.OffPeakPrice);
                        cmd.Parameters.AddWithValue("@PeakPrice", one.PeakPrice);
                        cmd.Parameters.AddWithValue("@Monday", one.Monday);
                        cmd.Parameters.AddWithValue("@Tuesday", one.Tuesday);
                        cmd.Parameters.AddWithValue("@Wednesday", one.Wednesday);
                        cmd.Parameters.AddWithValue("@Thursday", one.Thursday);
                        cmd.Parameters.AddWithValue("@Friday", one.Friday);
                        cmd.Parameters.AddWithValue("@Saturday", one.Saturday);
                        cmd.Parameters.AddWithValue("@Sunday", one.Sunday);
                        cmd.Parameters.AddWithValue("@Active", one.Active);
                        cmd.Parameters.AddWithValue("@UpdatedBy", one.UpdatedBy);
                        cmd.Parameters.AddWithValue("@BucketViewID", one.BucketViewID);
                        cmd.ExecuteNonQuery();
                        transaction.Commit();
                        Id = Convert.ToInt64(cmd.Parameters["@ID"].Value);
                    }
                }

                using (SqlConnection con = new SqlConnection(db.ConnectionString))
                {
                    SqlTransaction transaction;
                    if (con.State == ConnectionState.Closed)
                    {
                        con.Open();
                    }
                    transaction = con.BeginTransaction();
                    using (SqlCommand cmd = new SqlCommand("LNG.usp_UC_X_LoungeSchedule_Get", con, transaction))
                    {
                        if (one.ScheduleID == 0)
                        {                           
                            cmd.Parameters.AddWithValue("@ID", Id);
                            cmd.Parameters.AddWithValue("@LoungeID", DBNull.Value);
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@ID", one.ScheduleID);
                            cmd.Parameters.AddWithValue("@LoungeID", DBNull.Value);
                        }

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                data.ScheduleID = reader.GetInt64(reader.GetOrdinal("ID"));
                                data.DoormanID = reader.GetInt64(reader.GetOrdinal("LoungeID"));
                                data.Active = reader.GetBoolean(reader.GetOrdinal("Active"));
                                data.Name = reader.GetString(reader.GetOrdinal("LoungeID"));
                                data.Description = reader.GetString(reader.GetOrdinal("Description"));
                                data.PeakPrice = reader.GetDecimal(reader.GetOrdinal("PeakPrice"));
                                data.OffPeakPrice = reader.GetDecimal(reader.GetOrdinal("OffPeakPrice"));
                                data.Monday = reader.GetBoolean(reader.GetOrdinal("Monday"));
                                data.Tuesday = reader.GetBoolean(reader.GetOrdinal("Tuesday"));
                                data.Wednesday = reader.GetBoolean(reader.GetOrdinal("Wednesday"));
                                data.Thursday = reader.GetBoolean(reader.GetOrdinal("Thursday"));
                                data.Friday = reader.GetBoolean(reader.GetOrdinal("Friday"));
                                data.Saturday = reader.GetBoolean(reader.GetOrdinal("Saturday"));
                                data.Sunday = reader.GetBoolean(reader.GetOrdinal("Sunday"));
                            }
                            reader.Close();
                        }                       
                    }
                    transaction.Commit();
                }               
            }
            catch (Exception)
            {
            }
            return data;
        }
        public OverrideScheduleObject InsUpdDoormanOverrideSchedule(OverrideScheduleObject one)
        {

            var data = new OverrideScheduleObject();

            if (!_conn.IsConnected && !_conn.Connect())
                return null;

            try
            {
                IDbCommand cmd;
                if (one.OverrideScheduleID == 0)
                {
                    cmd = _conn.CreateProcedure("LNG.usp_UC_X_LoungeOverrideSchedule_Insert");
                }
                else
                {
                    cmd = _conn.CreateProcedure("LNG.usp_UC_X_LoungeOverrideSchedule_Update");
                    cmd.Parameters.Add(_conn.NewParameter("ID", DbType.Int64, one.OverrideScheduleID));
                }
                cmd.Parameters.Add(_conn.NewParameter("LoungeID", DbType.Int64, one.DoormanID));
                cmd.Parameters.Add(_conn.NewParameter("LoungeID", DbType.String, one.Name));
                cmd.Parameters.Add(_conn.NewParameter("Description", DbType.String, one.Description));
                cmd.Parameters.Add(_conn.NewParameter("Price", DbType.Decimal, one.Price));
                cmd.Parameters.Add(_conn.NewParameter("@StartTime", DbType.DateTime, one.StartTime));
                cmd.Parameters.Add(_conn.NewParameter("@EndTime", DbType.DateTime, one.EndTime));
                cmd.Parameters.Add(_conn.NewParameter("Active", DbType.Boolean, one.Active));
                cmd.Parameters.Add(_conn.NewParameter("UpdatedBy", DbType.String, one.UpdatedBy));

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        data.OverrideScheduleID = reader.GetInt64(reader.GetOrdinal("ID"));
                        data.DoormanID = reader.GetInt64(reader.GetOrdinal("LoungeID"));
                        data.Active = reader.GetBoolean(reader.GetOrdinal("Active"));
                        data.Name = reader.GetString(reader.GetOrdinal("LoungeID"));
                        data.Description = reader.GetString(reader.GetOrdinal("Description"));
                        data.Price = reader.GetDecimal(reader.GetOrdinal("Price"));
                        data.StartTime = reader.GetDateTime(reader.GetOrdinal("StartTime"));
                        data.EndTime = reader.GetDateTime(reader.GetOrdinal("EndTime"));
                    }
                    reader.Close();
                }
            }
            catch (Exception)
            {
            }

            return data;
        }
        public bool DelDoormanOverrideSchedule(OverrideScheduleObject one)
        {
            int rows = -1;
            if (!_conn.IsConnected && !_conn.Connect())
                return false;
            try
            {
                IDbCommand cmd = _conn.CreateProcedure("LNG.usp_UC_X_LoungeOverrideSchedule_Delete");
                cmd.Parameters.Add(_conn.NewParameter("ID", DbType.Int64, one.OverrideScheduleID));
                cmd.Parameters.Add(_conn.NewParameter("UpdatedBy", DbType.String, one.UpdatedBy));
                rows = cmd.ExecuteNonQuery();
            }
            catch (Exception)
            {
            }
            return rows > 0;
        }
        #endregion

        #region Rule & Override Rule
        public long InsUpdDoormanTierRule(UC_X_DoormanTierRule one)
        {

            long rt = 0;

            if (!_conn.IsConnected && !_conn.Connect())
                return rt;

            try
            {
                IDbCommand cmd;
                if (one.ID == 0)
                {
                    cmd = _conn.CreateProcedure("LNG.usp_UC_X_LoungeTierRule_Insert");
                }
                else
                {
                    cmd = _conn.CreateProcedure("LNG.usp_UC_X_LoungeTierRule_Update");
                    cmd.Parameters.Add(_conn.NewParameter("ID", DbType.Int64, one.ID));
                }
                cmd.Parameters.Add(_conn.NewParameter("LoungeID", DbType.Int64, one.DoormanID));
                cmd.Parameters.Add(_conn.NewParameter("TierID", DbType.Int64, one.TierID));
                cmd.Parameters.Add(_conn.NewParameter("EarnedPoints", DbType.Decimal, one.EarnedPoints));
                cmd.Parameters.Add(_conn.NewParameter("EarnedTripsCount", DbType.Int32, one.EarnedTripsCount));
                cmd.Parameters.Add(_conn.NewParameter("LostAmount", DbType.Decimal, one.LostAmount));
                cmd.Parameters.Add(_conn.NewParameter("LostInDays", DbType.Int32, one.LostInDays));
                cmd.Parameters.Add(_conn.NewParameter("DisplayPointsForTrips", DbType.Int32, one.DisplayPointsForTrips));
                cmd.Parameters.Add(_conn.NewParameter("Active", DbType.Boolean, one.Active));
                cmd.Parameters.Add(_conn.NewParameter("UpdatedBy", DbType.String, one.UpdatedBy));

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read()) rt = SafeDataUtil.SafeLong(reader[0]);
                    reader.Close();
                }
            }
            catch (Exception)
            {
            }

            return rt;
        }
        public long InsUpdDoormanOverrideTierRule(UC_X_DoormanOverrideTierRule one)
        {

            long rt = 0;

            if (!_conn.IsConnected && !_conn.Connect())
                return rt;

            try
            {
                IDbCommand cmd;
                if (one.ID == 0)
                {
                    cmd = _conn.CreateProcedure("LNG.usp_UC_X_LoungeOverrideTierRule_Insert");
                }
                else
                {
                    cmd = _conn.CreateProcedure("LNG.usp_UC_X_LoungeOverrideTierRule_Update");
                    cmd.Parameters.Add(_conn.NewParameter("ID", DbType.Int64, one.ID));
                }
                cmd.Parameters.Add(_conn.NewParameter("LoungeID", DbType.Int64, one.DoormanID));
                cmd.Parameters.Add(_conn.NewParameter("TierID", DbType.Int64, one.TierID));
                cmd.Parameters.Add(_conn.NewParameter("LoungeID", DbType.String, one.Name));
                cmd.Parameters.Add(_conn.NewParameter("Description", DbType.String, one.Description));
                cmd.Parameters.Add(_conn.NewParameter("@StartTime", DbType.DateTime, one.StartTime));
                cmd.Parameters.Add(_conn.NewParameter("@EndTime", DbType.DateTime, one.EndTime));
                cmd.Parameters.Add(_conn.NewParameter("EarnedPoints", DbType.Decimal, one.EarnedPoints));
                cmd.Parameters.Add(_conn.NewParameter("EarnedTripsCount", DbType.Int32, one.EarnedTripsCount));
                cmd.Parameters.Add(_conn.NewParameter("LostAmount", DbType.Decimal, one.LostAmount));
                cmd.Parameters.Add(_conn.NewParameter("LostInDays", DbType.Int32, one.LostInDays));
                cmd.Parameters.Add(_conn.NewParameter("DisplayPointsForTrips", DbType.Int32, one.DisplayPointsForTrips));
                cmd.Parameters.Add(_conn.NewParameter("Active", DbType.Boolean, one.Active));
                cmd.Parameters.Add(_conn.NewParameter("UpdatedBy", DbType.String, one.UpdatedBy));
                cmd.Parameters.Add(_conn.NewParameter("CompanionsPerDay", DbType.Int32, one.CompanionsPerDay));

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read()) rt = SafeDataUtil.SafeLong(reader[0]);
                    reader.Close();
                }
            }
            catch (Exception)
            {
            }

            return rt;
        }

        public List<UC_X_DoormanTierRule> GetDoormanTierRule(long? TierID, long? doormanId)
        {
            List<UC_X_DoormanTierRule> list = new List<UC_X_DoormanTierRule>();

            if (!_conn.IsConnected && !_conn.Connect())
                return null;

            try
            {
                IDbCommand cmd = _conn.CreateProcedure("LNG.usp_UC_X_LoungeTierRule_GetAll");
                cmd.Parameters.Add(_conn.NewParameter("TierID", DbType.Int64, TierID));
                cmd.Parameters.Add(_conn.NewParameter("LoungeID", DbType.Int64, doormanId));
                cmd.Parameters.Add(_conn.NewParameter("Active", DbType.Boolean, true));

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var data = new UC_X_DoormanTierRule();
                        data.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                        data.DoormanID = reader.GetInt64(reader.GetOrdinal("LoungeID"));
                        data.Active = reader.GetBoolean(reader.GetOrdinal("Active"));
                        data.TierID = SafeDataUtil.SafeLong(reader["TierID"]);
                        data.EarnedPoints = SafeDataUtil.SafeDecimal(reader["EarnedPoints"]);
                        data.EarnedTripsCount = SafeDataUtil.SafeInt(reader["EarnedTripsCount"]);
                        data.LostAmount = SafeDataUtil.SafeDecimal(reader["LostAmount"]);
                        data.LostInDays = SafeDataUtil.SafeInt(reader["LostInDays"]);
                        data.DisplayPointsForTrips = SafeDataUtil.SafeInt(reader["DisplayPointsForTrips"]);
                        list.Add(data);
                    }
                    reader.Close();
                }
            }
            catch (Exception)
            {
            }

            return list;
        }
        public List<UC_X_DoormanOverrideTierRule> GetDoormanOverrideTierRule(long? TierID, long? doormanId, long? ID=null)
        {
            List<UC_X_DoormanOverrideTierRule> list = new List<UC_X_DoormanOverrideTierRule>();

            if (!_conn.IsConnected && !_conn.Connect())
                return null;

            try
            {
                IDbCommand cmd = _conn.CreateProcedure("LNG.usp_UC_X_LoungeOverrideTierRule_GetAll");
                if (ID == null)
                {
                    if (TierID!=null) cmd.Parameters.Add(_conn.NewParameter("TierID", DbType.Int64, TierID));
                    if (doormanId!=null) cmd.Parameters.Add(_conn.NewParameter("LoungeID", DbType.Int64, doormanId));
                }
                else
                {
                    cmd.Parameters.Add(_conn.NewParameter("ID", DbType.Int64, ID));
                }
                cmd.Parameters.Add(_conn.NewParameter("Active", DbType.Boolean, true));

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var data = new UC_X_DoormanOverrideTierRule();
                        data.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                        data.DoormanID = reader.GetInt64(reader.GetOrdinal("LoungeID"));
                        data.Active = reader.GetBoolean(reader.GetOrdinal("Active"));
                        data.Name = SafeDataUtil.SafeString(reader["LoungeID"]);
                        data.Description = SafeDataUtil.SafeString(reader["Description"]);
                        data.StartTime = SafeDataUtil.SafeDateTime(reader["StartTime"]);
                        data.EndTime = SafeDataUtil.SafeDateTime(reader["EndTime"]);
                        data.TierID = SafeDataUtil.SafeLong(reader["TierID"]);
                        data.EarnedPoints = SafeDataUtil.SafeDecimal(reader["EarnedPoints"]);
                        data.EarnedTripsCount = SafeDataUtil.SafeInt(reader["EarnedTripsCount"]);
                        data.LostAmount = SafeDataUtil.SafeDecimal(reader["LostAmount"]);
                        data.LostInDays = SafeDataUtil.SafeInt(reader["LostInDays"]);
                        data.DisplayPointsForTrips = SafeDataUtil.SafeInt(reader["DisplayPointsForTrips"]);
                        data.CompanionsPerDay = SafeDataUtil.SafeInt(reader["CompanionsPerDay"]);
                        list.Add(data);
                    }
                    reader.Close();
                }
            }
            catch (Exception)
            {
            }

            return list;
        }
        public bool DelDoormanOverrideTierRule(UC_X_DoormanOverrideTierRule one)
        {
            int rows = -1;
            if (!_conn.IsConnected && !_conn.Connect())
                return false;
            try
            {
                IDbCommand cmd = _conn.CreateProcedure("LNG.usp_UC_X_LoungeOverrideTierRule_Delete");
                cmd.Parameters.Add(_conn.NewParameter("ID", DbType.Int64, one.ID));
                cmd.Parameters.Add(_conn.NewParameter("UpdatedBy", DbType.String, one.UpdatedBy));
                rows = cmd.ExecuteNonQuery();
            }
            catch (Exception)
            {
            }
            return rows > 0;
        }

        #endregion

        public bool AddDoorman(long playerId, DoormanObject obj)
        {
            int rows = -1;

            if (!_conn.IsConnected && !_conn.Connect())
                return false;

            try
            {
                IDbCommand cmd = _conn.CreateProcedure("usp_UC_X_Lounge_Insert");
                cmd.Parameters.Add(_conn.NewParameter("LoungeID", DbType.String, obj.Name));
                cmd.Parameters.Add(_conn.NewParameter("Description", DbType.String, obj.Description));
                cmd.Parameters.Add(_conn.NewParameter("Active", DbType.Boolean, obj.Active));
                cmd.Parameters.Add(_conn.NewParameter("NonGamingCompPrice", DbType.Double, obj.NonGamingCompPrice));
                cmd.Parameters.Add(_conn.NewParameter("RevenueCenter", DbType.String, obj.RevenueCenter));
                cmd.Parameters.Add(_conn.NewParameter("CreatedBy", DbType.String, obj.CreatedBy));

                rows = cmd.ExecuteNonQuery();
            }
            catch (Exception)
            {

            }

            return rows > 0;
        }

        #region Doorman Tier

        public List<DoormanTier> GetDoormanTier(long? ID, long? TierId, long? PropertyID, long? doormanID)
        {
            List<DoormanTier> list = new List<DoormanTier>();
            if (!_conn.IsConnected && !_conn.Connect())
                return null;

            try
            {
                IDbCommand cmd = _conn.CreateProcedure("LNG.usp_UC_PL_LoungeTier_Get");
                cmd.Parameters.Add(_conn.NewParameter("ID", DbType.Int64, ID));
                cmd.Parameters.Add(_conn.NewParameter("TierID", DbType.Int64, TierId));
                cmd.Parameters.Add(_conn.NewParameter("PropertyID", DbType.Int64, PropertyID));
                cmd.Parameters.Add(_conn.NewParameter("LoungeID", DbType.Int64, doormanID));

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var data = new DoormanTier();
                        data.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                        data.PropertyID = reader.GetInt64(reader.GetOrdinal("PropertyID"));
                        data.DoormanID = reader.GetInt64(reader.GetOrdinal("LoungeID"));
                        data.TierID = reader.GetInt64(reader.GetOrdinal("TierID"));
                        data.FreeEntry = reader.GetBoolean(reader.GetOrdinal("FreeEntry"));
                        data.EntriesPerDay = reader.GetInt32(reader.GetOrdinal("EntriesPerDay"));
                        data.CompanionsPerDay = SafeDataUtil.SafeInt(reader["CompanionsPerDay"]);
                        data.UpdatedBy = reader.GetValue(reader.GetOrdinal("UpdatedBy")).ToString();
                        list.Add(data);
                    }
                    reader.Close();
                }
            }
            catch (Exception)
            {
            }

            return list;
        }
        public bool UpdDoormanTier(DoormanTier one)
        {

            if (!_conn.IsConnected && !_conn.Connect())
                return false;

            try
            {
                IDbCommand cmd;
                bool rt = false;
                cmd = _conn.CreateProcedure("LNG.usp_UC_PL_LoungeTier_Update");
                cmd.Parameters.Add(_conn.NewParameter("PropertyID", DbType.Int64, one.PropertyID));
                cmd.Parameters.Add(_conn.NewParameter("LoungeID", DbType.Int64, one.DoormanID));
                cmd.Parameters.Add(_conn.NewParameter("TierID", DbType.Int64, one.TierID));
                cmd.Parameters.Add(_conn.NewParameter("UpdatedBy", DbType.String, one.UpdatedBy));
                cmd.Parameters.Add(_conn.NewParameter("FreeEntry", DbType.Boolean, one.FreeEntry));
                cmd.Parameters.Add(_conn.NewParameter("EntriesPerDay", DbType.Int32, one.EntriesPerDay));
                cmd.Parameters.Add(_conn.NewParameter("CompanionsPerDay", DbType.Int32, one.CompanionsPerDay));
               
                using (var reader = cmd.ExecuteReader())
                {
                     rt = reader.Read();
                }
                return rt;
            }
            catch (Exception)
            {
            }

            return false;
        }

        #endregion

    }


    public class DoormanListDAL
    {
        private const string LoungeID = "@LoungeID";
        private const string PropertyID = "@PropertyID";
        private const string ID = "ID";
        private const string ListBasedAccess = "ListBasedAccess";
        private const string FreeEntryWithListAccess = "FreeEntryWithListAccess";
        private const string GroupNames = "GroupNames";
        private const string GroupMasterIDs = "GroupMasterIDs";
        private const string GroupBenefitIDs = "GroupBenefitIDs";
        private const string BenefitID = "BenefitID";
        private const string OtherBenefitTypeID = "OtherBenefitTypeID";
        private const string GroupBenefitID = "GroupBenefitID";
        private const string GroupMultiplier = "GroupMultiplier";
        private const string GroupMasterID = "GroupMasterID";
        private const string OtherBenefitTypeIDs = "@OtherBenefitTypeIDs";
        private const string IsMultiGroupAllowed = "@IsMultiGroupAllowed";
        private const string UserId = "@UserId";
        private const string Param_GroupMasterID = "@GroupMasterID";
        private const string BenefitDateTime = "@BenefitDateTime";
        Database db;

        public DoormanListDAL()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
        }

        public long FindPlayerID(string universalPlayerID)
        {
            long result = 0;
            try
            {
                var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_AV_FindPlayerID);
                db.AddInParameter(cmd, "@UniversalPlayerID", DbType.String, universalPlayerID);

                using (var reader = db.ExecuteReader(cmd))
                {
                    while (reader.Read())
                    {
                        result = SafeDataUtil.SafeLong(reader["PlayerID"]);
                    }
                }
            }
            catch (Exception)
            {
                //RSTD: Exception
            }

            return result;
        }
        #region Patron Lists

        public void BeginDoormanInvitedPatronsRun(DoormanPatronsRun run)
        {
            try
            {
                var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_PL_InvitedPatronsRun_Insert);

                db.AddInParameter(cmd, "@LoungeID", DbType.Int64, run.DoormanID);
                db.AddInParameter(cmd, "@ListFile", DbType.String, run.ListFile);
                db.AddInParameter(cmd, "@User", DbType.String, run.User);

                using (var reader = db.ExecuteReader(cmd))
                {
                    while (reader.Read())
                    {
                        run.ID = SafeDataUtil.SafeLong(reader["RunID"]);
                        run.RunDate = SafeDataUtil.SafeDateTime(reader["RunDate"]);
                    }
                }
            }
            catch (Exception ex)
            {
                //RSTD: Exception

                throw ex;
            }
        }

        public void AddDoormanInvitedPatron(long InvitedPatronRunID, long doormanID, DoormanPatrons invitedPatron)
        {
            try
            {
                string sproc = null;

                if (InvitedPatronRunID != 0)
                {
                    sproc = DBCommands.usp_UC_PL_InvitedPatronsUnsaved_Insert;
                }
                else
                {
                    sproc = DBCommands.usp_UC_PL_InvitedPatrons_Insert;
                }

                var cmd = db.GetStoredProcCommand(sproc);

                db.AddInParameter(cmd, "@LoungeID", DbType.Int64, doormanID);
                db.AddInParameter(cmd, "@UniversalPlayerID", DbType.String, invitedPatron.UniversalPlayerID);
                db.AddInParameter(cmd, "@RunID", DbType.Int64, InvitedPatronRunID);
                db.AddInParameter(cmd, "@BlackListed", DbType.Boolean, invitedPatron.BlackListed);

                using (var reader = db.ExecuteReader(cmd))
                {
                    while (reader.Read())
                    {
                        invitedPatron.ID = SafeDataUtil.SafeLong(reader["InviteID"]);
                        invitedPatron.InvitedDate = SafeDataUtil.SafeDateTime(reader["InviteDate"]);
                    }
                }
            }
            catch (Exception ex)
            {
                //RSTD: Exception

                throw ex;
            }
        }

        public bool CompleteDoormanInvitedPatronsRun(long InvitedPatronRunID)
        {
            int result = -1;

            try
            {
                var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_PL_InvitedPatrons_CommitRun);

                db.AddInParameter(cmd, "@RunID", DbType.Int64, InvitedPatronRunID);

                using (var reader = db.ExecuteReader(cmd))
                {
                    while (reader.Read())
                    {
                        result = SafeDataUtil.SafeInt(reader["Result"]);
                    }
                }
            }
            catch (Exception ex)
            {
                //RSTD: Exception

                throw ex;
            }

            if (result == 1)
            {
                return true;
            }

            return false;
        }

        public bool ClearDoormanInvitedPatrons(long doormanID)
        {
            int result = -1;

            try
            {
                var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_PL_InvitedPatrons_ClearList);

                db.AddInParameter(cmd, "@LoungeID", DbType.Int64, doormanID);

                using (var reader = db.ExecuteReader(cmd))
                {
                    while (reader.Read())
                    {
                        result = SafeDataUtil.SafeInt(reader["Result"]);
                    }
                }
            }
            catch (Exception ex)
            {
                //RSTD: Exception

                throw ex;
            }

            if (result == 1)
            {
                return true;
            }

            return false;
        }



        public List<DoormanPatrons> GetAchieverInvitedPatronsUnsaved(long? RunID, long? doormanID)
        {
            List<DoormanPatrons> result = null;

            try
            {
                var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_PL_InvitedPatronsUnsaved_Get);

                db.AddInParameter(cmd, "@RunID", DbType.Int64, RunID);
                db.AddInParameter(cmd, "@LoungeID", DbType.Int64, doormanID);

                result = new List<DoormanPatrons>();

                using (var reader = db.ExecuteReader(cmd))
                {
                    while (reader.Read())
                    {
                        var data = new DoormanPatrons();

                        //data.PlayerID = SafeDataUtil.SafeLong(reader["PlayerID"]);
                        data.BlackListed = SafeDataUtil.SafeBool(reader["BlackListed"]);

                        result.Add(data);
                    }
                }
            }
            catch (Exception)
            {
                //RSTD: Exception
            }

            return result;
        }

        public List<DoormanPatrons> GetAchieverInvitedPatrons(long? RunID, long? doormanID)
        {
            List<DoormanPatrons> result = null;

            try
            {
                var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_PL_InvitedPatrons_Get);

                db.AddInParameter(cmd, "@RunID", DbType.Int64, RunID);
                db.AddInParameter(cmd, "@LoungeID", DbType.Int64, doormanID);

                result = new List<DoormanPatrons>();

                using (var reader = db.ExecuteReader(cmd))
                {
                    while (reader.Read())
                    {
                        var data = new DoormanPatrons();

                        //data.PlayerID = SafeDataUtil.SafeLong(reader["PlayerID"]);
                        data.BlackListed = SafeDataUtil.SafeBool(reader["BlackListed"]);

                        result.Add(data);
                    }
                }
            }
            catch (Exception)
            {
                //RSTD: Exception
            }

            return result;
        }

        public List<DoormanPatronsRun> GetAchieverInvitedPatronsRun(long doormanID)
        {
            List<DoormanPatronsRun> result = null;

            try
            {
                var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_PL_InvitedPatronsRun_Get);

                db.AddInParameter(cmd, "@LoungeID", DbType.Int64, doormanID);

                result = new List<DoormanPatronsRun>();

                using (var reader = db.ExecuteReader(cmd))
                {
                    while (reader.Read())
                    {
                        var data = new DoormanPatronsRun();

                        data.ID = SafeDataUtil.SafeLong(reader["RunID"]);

                        result.Add(data);
                    }
                }
            }
            catch (Exception)
            {
                //RSTD: Exception
            }

            return result;
        }

        //public long ListInvitedPlayersCount(string universalPlayerId, long achieverId)
        //{
        //    long result = 0;

        //    try
        //    {
        //        var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_PL_InvitedPatrons_ListPatronInvitedEventsCount);

        //        db.AddInParameter(cmd, "@UniversalPlayerID", DbType.String, universalPlayerId);
        //        db.AddInParameter(cmd, "@AchieverID", DbType.Int64, achieverId);

        //        result = 0;

        //        using (var reader = db.ExecuteReader(cmd))
        //        {
        //            while (reader.Read())
        //            {
        //                result = SafeDataUtil.SafeLong(reader["Count"]);
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        //RSTD: Exception
        //    }

        //    return result;
        //}

        public List<PlayerDoormanPatrons> ListPlayerInvitedEvents(string universalPlayerId, long doormanId, long pageSize, long pageIndex)
        {
            List<PlayerDoormanPatrons> result = null;

            try
            {
                var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_PL_InvitedPatrons_ListPatronForPlayer);

                db.AddInParameter(cmd, "@UniversalPlayerID", DbType.String, universalPlayerId);
                db.AddInParameter(cmd, "@LoungeID", DbType.Int64, doormanId);
                db.AddInParameter(cmd, "@PageSize", DbType.Int64, pageSize);
                db.AddInParameter(cmd, "@PageIndex", DbType.Int64, pageIndex);

                result = new List<PlayerDoormanPatrons>();

                using (var reader = db.ExecuteReader(cmd))
                {
                    while (reader.Read())
                    {
                        var data = new PlayerDoormanPatrons();

                        data.UniversalPlayerID = SafeDataUtil.SafeString(reader["UniversalPlayerID"]);
                        data.RunID = SafeDataUtil.SafeLong(reader["RunID"]);
                        data.BlackListed = SafeDataUtil.SafeBool(reader["BlackListed"]);

                        result.Add(data);
                    }
                }
            }
            catch (Exception)
            {
                //RSTD: Exception
            }

            return result;
        }

        public long ListInvitedPlayersCount(long doormanId, bool blackListed)
        {
            long result = 0;

            try
            {
                var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_PL_InvitedPatrons_ListPatronsForDoormanCount);

                db.AddInParameter(cmd, "@LoungeID", DbType.Int64, doormanId);
                db.AddInParameter(cmd, "@BlackListed", DbType.Boolean, blackListed);

                result = 0;

                using (var reader = db.ExecuteReader(cmd))
                {
                    while (reader.Read())
                    {
                        result = SafeDataUtil.SafeLong(reader["Count"]);
                    }
                }
            }
            catch (Exception)
            {
                //RSTD: Exception
            }

            return result;
        }

        public List<PlayerDoormanPatrons> ListInvitedPlayers(long doormanId, bool blackListed, long pageSize, long pageIndex)
        {
            List<PlayerDoormanPatrons> result = null;

            try
            {
                var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_PL_InvitedPatrons_ListPatronsForDoorman);

                db.AddInParameter(cmd, "@LoungeID", DbType.Int64, doormanId);
                db.AddInParameter(cmd, "@BlackListed", DbType.Boolean, blackListed);
                db.AddInParameter(cmd, "@PageSize", DbType.Int64, pageSize);
                db.AddInParameter(cmd, "@PageIndex", DbType.Int64, pageIndex);

                result = new List<PlayerDoormanPatrons>();

                using (var reader = db.ExecuteReader(cmd))
                {
                    while (reader.Read())
                    {
                        var data = new PlayerDoormanPatrons();

                        data.UniversalPlayerID = SafeDataUtil.SafeString(reader["UniversalPlayerID"]);
                        data.RunID = SafeDataUtil.SafeLong(reader["RunID"]);
                        data.BlackListed = SafeDataUtil.SafeBool(reader["BlackListed"]);

                        result.Add(data);
                    }
                }
            }
            catch (Exception)
            {
                //RSTD: Exception
            }

            return result;
        }


        public List<PlayerDoormanPatrons> GetInvitedPlayers(int startRows, int maxRows, long doormanID, Boolean Blacklist)
        {
            if (doormanID == 0)
                return new List<PlayerDoormanPatrons>();
            else
                return ListInvitedPlayers(doormanID, Blacklist, maxRows, startRows / maxRows + 1);
        }
        public int GetInvitedPlayersCount(long doormanID, Boolean blacklist)
        {
            if (doormanID == 0)
                return 0;
            else
                return (int)ListInvitedPlayersCount(doormanID, blacklist);
        }

        #endregion 

        #region Doorman Access
        public DoormanAccess GetDoormanAccess(long doormanID, long? selectedProperty)
        {
            DoormanAccess result = null;

            try
            {
                var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_X_DoormanAccess_Get);

                db.AddInParameter(cmd, LoungeID, DbType.Int64, doormanID);
                if (selectedProperty.HasValue)
                {
                    db.AddInParameter(cmd, PropertyID, DbType.Int64, doormanID);
                }
                result = new DoormanAccess();

                using (var reader = db.ExecuteReader(cmd))
                {
                    if (reader.Read())
                    {
                        result.ID = SafeDataUtil.SafeLong(reader[ID]);
                        result.ListBasedAccess = SafeDataUtil.SafeBool(reader[ListBasedAccess]);
                        result.FreeEntryWithListAccess = SafeDataUtil.SafeBool(reader[FreeEntryWithListAccess]);
                        var groupNames = SafeDataUtil.SafeString(reader[GroupNames]);
                        var groupMasterIDs = SafeDataUtil.SafeString(reader[GroupMasterIDs]);
                        var groupBenefitIDs = SafeDataUtil.SafeString(reader[GroupBenefitIDs]);
                        result.GroupModels = GetGroupModels(groupNames, groupMasterIDs, groupBenefitIDs);
                    }
                }
            }
            catch (Exception)
            {
                //RSTD: Exception
            }

            return result;
        }

        private List<GroupModel> GetGroupModels(string groupNames, string groupMasterIDs, string groupBenefitIDs)
        {
            var groupModels = new List<GroupModel>();
            if (string.IsNullOrEmpty(groupNames) || string.IsNullOrEmpty(groupMasterIDs))
            {
                return groupModels;
            }
            var groupNamesList = groupNames.Split(',').Where(x => !string.IsNullOrEmpty(x)).ToList();
            var groupMasterIDsList = groupMasterIDs.Split(',').Where(x => !string.IsNullOrEmpty(x)).Select(x => Convert.ToInt32(x)).ToList();
            var groupBenefitIDsList = groupBenefitIDs.Split(',').Where(x => !string.IsNullOrEmpty(x)).Select(x => Convert.ToInt32(x)).ToList();
            if (groupNamesList.Count() != groupMasterIDsList.Count())
            {
                return groupModels;
            }
            Enumerable.Range(0, groupNamesList.Count()).ToList().ForEach(i => {
                var grpModel = new GroupModel()
                {
                    GroupName = groupNamesList[i],
                    GroupMasterID = groupMasterIDsList[i],
                    GroupBenefitID = groupBenefitIDsList[i],
                    Active = true
                };
                groupModels.Add(grpModel);
            });
            return groupModels;
        }

        public void UpdateDoormanAccess(DoormanAccess one)
        {
            try
            {
                var cmd = db.GetStoredProcCommand(DBCommands.usp_UC_X_DoormanAccess_Update);

                db.AddInParameter(cmd, "@LoungeID", DbType.Int64, one.ID);
                db.AddInParameter(cmd, "@UpdatedBy", DbType.String, one.UpdatedBy);
                db.AddInParameter(cmd, "@FreeEntryWithListAccess", DbType.Boolean, one.FreeEntryWithListAccess);
                db.AddInParameter(cmd, "@ListBasedAccess", DbType.Boolean, one.ListBasedAccess);
                db.ExecuteNonQuery(cmd);
            }
            catch (Exception ex)
            {
                //RSTD: Exception

                throw ex;
            }
        }

        public void UpdateDoormanGroups(BoGroup.GroupOptionBenefitRequest groupOptionBenefitRequest, List<GroupModel> groupModels, int userId)
        {
            try
            {
                var tOtherBenefitTypeID = new DataTable();
                tOtherBenefitTypeID.Columns.Add(BenefitID, typeof(int));
                tOtherBenefitTypeID.Columns.Add(OtherBenefitTypeID, typeof(long));
                tOtherBenefitTypeID.Columns.Add(GroupBenefitID, typeof(int));
                tOtherBenefitTypeID.Columns.Add(GroupMultiplier, typeof(decimal));
                foreach(var groupBenefit in groupOptionBenefitRequest.GroupBenefits)
                {
                    var tOtherBenefitTypeIdRow = tOtherBenefitTypeID.NewRow();
                    tOtherBenefitTypeIdRow[BenefitID] = groupBenefit.BenefitID;
                    tOtherBenefitTypeIdRow[OtherBenefitTypeID] = groupBenefit.OtherBenefitTypeID;
                    tOtherBenefitTypeIdRow[GroupBenefitID] = groupBenefit.GroupBenefitID;
                    tOtherBenefitTypeID.Rows.Add(tOtherBenefitTypeIdRow);
                }
                var tGroupMasterID = new DataTable();
                tGroupMasterID.Columns.Add(GroupMasterID, typeof(int));
                foreach (var groupModel in groupModels)
                {
                    var tGroupMasterIDRow = tGroupMasterID.NewRow();
                    tGroupMasterIDRow[GroupMasterID] = groupModel.GroupMasterID;
                    tGroupMasterID.Rows.Add(tGroupMasterIDRow);
                }
                using (SqlConnection con = new SqlConnection(db.ConnectionString))
                {
                    SqlTransaction transaction;
                    if (con.State == ConnectionState.Closed)
                    {
                        con.Open();
                    }
                    transaction = con.BeginTransaction();
                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.CommandText = DBCommands.usp_GroupOtherBenefits_mrg;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Connection = con;
                        cmd.Transaction = transaction;
                        cmd.Parameters.AddWithValue(Param_GroupMasterID, tGroupMasterID);
                        cmd.Parameters.AddWithValue(OtherBenefitTypeIDs, tOtherBenefitTypeID);
                        cmd.Parameters.Add(new SqlParameter(IsMultiGroupAllowed, 1));
                        cmd.Parameters.Add(new SqlParameter(UserId, userId));
                        cmd.Parameters.Add(new SqlParameter(BenefitDateTime, groupOptionBenefitRequest.BenefitDateTime));
                        cmd.ExecuteNonQuery();
                        transaction.Commit();
                    }
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #endregion

    }
}
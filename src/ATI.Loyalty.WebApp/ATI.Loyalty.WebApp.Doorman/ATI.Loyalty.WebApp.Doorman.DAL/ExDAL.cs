using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ATI.Loyalty.Doorman.Common.Interfaces;
using ATI.Loyalty.Doorman.Data;
using System.Data;

namespace ATI.Loyalty.Doorman.DAL
{
    public class ExDAL
    {
        private IDbConnect _conn;
        public ExDAL(IDbConnectFactory conn)
        {
            _conn = conn.Create();
        }

        #region Exchange Property and Tiers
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
        public List<TierObject> GetTierList()
        {
            List<TierObject> list = new List<TierObject>();

            if (!_conn.IsConnected && !_conn.Connect())
                return null;

            try
            {
                IDbCommand cmd = _conn.CreateProcedure("USP_UC_X_Tier_Get");

                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    var data = new TierObject();
                    data.TierID = reader.GetInt64(reader.GetOrdinal("TierID"));
                    //data.Active = reader.GetBoolean(reader.GetOrdinal("Active"));
                    data.TierThreshold = reader.GetDecimal(reader.GetOrdinal("TierThreshold"));
                    data.TierName = reader.GetString(reader.GetOrdinal("TierName"));
                    list.Add(data);
                }
                reader.Close();
            }
            catch (Exception)
            {
            }

            return list;
        }

        public List<TierObject> GetTierListManageCarryoverUnconfigured(long PropertyID)
        {
            List<TierObject> list = new List<TierObject>();

            if (!_conn.IsConnected && !_conn.Connect())
                return null;

            try
            {
                IDbCommand cmd = _conn.CreateProcedure("EXC.usp_UC_X_ManageCarryoverUnconfiguredTiers_Get");
                cmd.Parameters.Add(_conn.NewParameter("PropertyID", DbType.Int64, PropertyID));

                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    var data = new TierObject();
                    data.TierID = reader.GetInt64(reader.GetOrdinal("TierID"));
                    data.TierName = reader.GetString(reader.GetOrdinal("TierName"));
                    list.Add(data);
                }
                reader.Close();
            }
            catch (Exception)
            {
            }

            return list;
        }
     
        public List<TierObject> GetTierListAdjustBaseEarningsConfigUnconfigured(long PropertyID)
        {
            List<TierObject> list = new List<TierObject>();

            if (!_conn.IsConnected && !_conn.Connect())
                return null;

            try
            {
                IDbCommand cmd = _conn.CreateProcedure("EXC.usp_UC_X_adjustbaseearningsconfigUnconfiguredTiers_Get ");
                cmd.Parameters.Add(_conn.NewParameter("PropertyID", DbType.Int64, PropertyID));

                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    var data = new TierObject();
                    data.TierID = reader.GetInt64(reader.GetOrdinal("TierID"));
                    data.TierName = reader.GetString(reader.GetOrdinal("TierName"));
                    list.Add(data);
                }
                reader.Close();
            }
            catch (Exception)
            {
            }

            return list;
        }
        #endregion

        #region Exchange Lookup
        public List<ImpressFrequencyType> GetImpressFrequencyTypeList()
        {
            List<ImpressFrequencyType> list = new List<ImpressFrequencyType>();

            if (!_conn.IsConnected && !_conn.Connect())
                return null;

            try
            {
                IDbCommand cmd = _conn.CreateProcedure("exc.USP_UC_X_ImpressFrequencyType_Get");

                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    var data = new ImpressFrequencyType();
                    data.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                    data.Name = reader.GetString(reader.GetOrdinal("FrequencyType"));
                    list.Add(data);
                }
                reader.Close();
            }
            catch (Exception)
            {
            }

            return list;
        }
        public List<ImpressFrequencyPeriodType> GetImpressFrequencyPeriodTypeList()
        {
            List<ImpressFrequencyPeriodType> list = new List<ImpressFrequencyPeriodType>();

            if (!_conn.IsConnected && !_conn.Connect())
                return null;

            try
            {
                IDbCommand cmd = _conn.CreateProcedure("exc.USP_UC_X_ImpressFrequencyPeriodType_Get");

                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    var data = new ImpressFrequencyPeriodType();
                    data.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                    data.Name = reader.GetString(reader.GetOrdinal("PeriodType"));
                    list.Add(data);
                }
                reader.Close();
            }
            catch (Exception)
            {
            }

            return list;
        }
        public List<AdjustBaseEarningsAdjustmentType> GetAdjustBaseEarningsAdjustmentTypeList()
        {
            List<AdjustBaseEarningsAdjustmentType> list = new List<AdjustBaseEarningsAdjustmentType>();

            if (!_conn.IsConnected && !_conn.Connect())
                return null;

            try
            {
                IDbCommand cmd = _conn.CreateProcedure("exc.USP_UC_X_AdjustBaseEarningsAdjustmentType_Get");

                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    var data = new AdjustBaseEarningsAdjustmentType();
                    data.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                    data.Name = reader.GetString(reader.GetOrdinal("AdjustmentType"));
                    list.Add(data);
                }
                reader.Close();
            }
            catch (Exception)
            {
            }

            return list;
        }
        public List<AdjustBaseEarningsPeriodType> GetAdjustBaseEarningsPeriodTypeList()
        {
            List<AdjustBaseEarningsPeriodType> list = new List<AdjustBaseEarningsPeriodType>();

            if (!_conn.IsConnected && !_conn.Connect())
                return null;

            try
            {
                IDbCommand cmd = _conn.CreateProcedure("exc.USP_UC_X_AdjustBaseEarningsPeriodType_Get");

                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    var data = new AdjustBaseEarningsPeriodType();
                    data.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                    data.Name = reader.GetString(reader.GetOrdinal("PeriodType"));
                    list.Add(data);
                }
                reader.Close();
            }
            catch (Exception)
            {
            }

            return list;
        }
        public List<BaseEarningsMonthlyDayType> GetBaseEarningsMonthlyDayTypeList()
        {
            List<BaseEarningsMonthlyDayType> list = new List<BaseEarningsMonthlyDayType>();

            if (!_conn.IsConnected && !_conn.Connect())
                return null;

            try
            {
                IDbCommand cmd = _conn.CreateProcedure("exc.USP_UC_X_BaseEarningsMonthlyDayType_Get");

                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    var data = new BaseEarningsMonthlyDayType();
                    data.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                    data.Name = reader.GetString(reader.GetOrdinal("DayType"));
                    list.Add(data);
                }
                reader.Close();
            }
            catch (Exception)
            {
            }

            return list;
        }
        public List<BaseEarningsMonthlyOrderType> GetBaseEarningsMonthlyOrderTypeList()
        {
            List<BaseEarningsMonthlyOrderType> list = new List<BaseEarningsMonthlyOrderType>();

            if (!_conn.IsConnected && !_conn.Connect())
                return null;

            try
            {
                IDbCommand cmd = _conn.CreateProcedure("exc.USP_UC_X_BaseEarningsMonthlyOrderType_Get");

                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    var data = new BaseEarningsMonthlyOrderType();
                    data.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                    data.Name = reader.GetString(reader.GetOrdinal("OrderType"));
                    list.Add(data);
                }
                reader.Close();
            }
            catch (Exception)
            {
            }

            return list;
        }
        public List<ManageCarryoverMethodType> GetManageCarryoverMethodTypeList()
        {
            List<ManageCarryoverMethodType> list = new List<ManageCarryoverMethodType>();

            if (!_conn.IsConnected && !_conn.Connect())
                return null;

            try
            {
                IDbCommand cmd = _conn.CreateProcedure("exc.USP_UC_X_ManageCarryoverMethodType_Get");

                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    var data = new ManageCarryoverMethodType();
                    data.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                    data.Name = reader.GetString(reader.GetOrdinal("MethodType"));
                    list.Add(data);
                }
                reader.Close();
            }
            catch (Exception)
            {
            }

            return list;
        }
        #endregion


        #region BaseEarningsFixed
        public BaseEarningsFixedConfig GetBaseEarningsFixedConfig(long ID)
        {
            BaseEarningsFixedConfig data = new BaseEarningsFixedConfig();

            if (!_conn.IsConnected && !_conn.Connect())
                return null;

            try
            {
                IDbCommand cmd = _conn.CreateProcedure("[exc].[usp_UC_X_BaseEarningsFixedConfig_Get]");
                cmd.Parameters.Add(_conn.NewParameter("BaseEarningID", DbType.Int64, ID));

                var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    data.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                    data.BaseEarningID = reader.GetInt64(reader.GetOrdinal("BaseEarningID"));
                    data.ImpressDateTime = reader.GetDateTime(reader.GetOrdinal("ImpressDateTime"));
                    reader.Close();
                }
                else
                {
                    reader.Close();
                    data.BaseEarningID = ID;
                    data.ImpressDateTime = DateTime.Now;
                }
            }
            catch (Exception)
            {
            }

            return data;
        }
        public BaseEarningsFixedConfig UpdBaseEarningsFixedConfig(BaseEarningsFixedConfig one)
        {
            BaseEarningsFixedConfig data = new BaseEarningsFixedConfig();

            if (!_conn.IsConnected && !_conn.Connect())
                return null;

            try
            {
                IDbCommand cmd = _conn.CreateProcedure("[exc].[usp_UC_X_BaseEarningsFixedConfig_Update]");
                cmd.Parameters.Add(_conn.NewParameter("ID", DbType.Int64, one.ID));
                cmd.Parameters.Add(_conn.NewParameter("BaseEarningID", DbType.Int64, one.BaseEarningID));
                cmd.Parameters.Add(_conn.NewParameter("ImpressDateTime", DbType.DateTime, one.ImpressDateTime));
                cmd.Parameters.Add(_conn.NewParameter("Active", DbType.Boolean, one.Active));
                cmd.Parameters.Add(_conn.NewParameter("UpdatedBy", DbType.String, one.UpdatedBy));

                var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    data.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                    data.BaseEarningID = reader.GetInt64(reader.GetOrdinal("BaseEarningID"));
                    data.ImpressDateTime = reader.GetDateTime(reader.GetOrdinal("ImpressDateTime"));
                    reader.Close();
                }
                else
                {
                    reader.Close();
                    data = InsBaseEarningsFixedConfig(one);
                }
            }
            catch (Exception)
            {
            }

            return data;
        }
        public BaseEarningsFixedConfig InsBaseEarningsFixedConfig(BaseEarningsFixedConfig one)
        {
            BaseEarningsFixedConfig data = new BaseEarningsFixedConfig();

            if (!_conn.IsConnected && !_conn.Connect())
                return null;

            try
            {
                IDbCommand cmd = _conn.CreateProcedure("[exc].[usp_UC_X_BaseEarningsFixedConfig_Insert]");
                cmd.Parameters.Add(_conn.NewParameter("BaseEarningID", DbType.Int64, one.BaseEarningID));
                cmd.Parameters.Add(_conn.NewParameter("ImpressDateTime", DbType.DateTime, one.ImpressDateTime));
                cmd.Parameters.Add(_conn.NewParameter("Active", DbType.Boolean, one.Active));
                cmd.Parameters.Add(_conn.NewParameter("UpdatedBy", DbType.String, one.UpdatedBy));

                var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    data.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                    data.BaseEarningID = reader.GetInt64(reader.GetOrdinal("BaseEarningID"));
                    data.ImpressDateTime = reader.GetDateTime(reader.GetOrdinal("ImpressDateTime"));
                    reader.Close();
                }
                else
                {
                    reader.Close();
                    data = null;
                }
            }
            catch (Exception)
            {
            }

            return data;
        }
        public void DelBaseEarningsFixedConfig(long ID, string UpdatedBy)
        {
            BaseEarningsFixedConfig data = new BaseEarningsFixedConfig();

            if (!_conn.IsConnected && !_conn.Connect())
                return;
            try
            {
                IDbCommand cmd = _conn.CreateProcedure("[exc].[usp_UC_X_BaseEarningsFixedConfig_Delete]");
                cmd.Parameters.Add(_conn.NewParameter("BaseEarningID", DbType.Int64, ID));
                cmd.Parameters.Add(_conn.NewParameter("UpdatedBy", DbType.String, UpdatedBy));

                cmd.ExecuteNonQuery();
            }
            catch (Exception)
            {
            }
        }
        #endregion

        #region BaseEarningsRelativeDaily
        public BaseEarningsRelativeDailyConfig GetBaseEarningsRelativeDailyConfig(long ID)
        {
            BaseEarningsRelativeDailyConfig data = new BaseEarningsRelativeDailyConfig();

            if (!_conn.IsConnected && !_conn.Connect())
                return null;

            try
            {
                IDbCommand cmd = _conn.CreateProcedure("[exc].[usp_UC_X_BaseEarningsRelativeDailyConfig_Get]");
                cmd.Parameters.Add(_conn.NewParameter("BaseEarningConfigID", DbType.Int64, ID));

                var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    data.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                    data.BaseEarningConfigID = reader.GetInt64(reader.GetOrdinal("BaseEarningConfigID"));
                    data.PeriodCount = reader.GetInt64(reader.GetOrdinal("PeriodCount"));
                    data.PeriodTime = (TimeSpan)reader[reader.GetOrdinal("PeriodTime")];
                    reader.Close();
                }
                else
                {
                    reader.Close();
                    data.BaseEarningConfigID = ID;
                    data.PeriodCount = 1;
                    data.PeriodTime = new TimeSpan(0,0,0);
                }
            }
            catch (Exception)
            {
            }

            return data;
        }
        public BaseEarningsRelativeDailyConfig UpdBaseEarningsRelativeDailyConfig(BaseEarningsRelativeDailyConfig one)
        {
            BaseEarningsRelativeDailyConfig data = new BaseEarningsRelativeDailyConfig();

            if (!_conn.IsConnected && !_conn.Connect())
                return null;

            try
            {
                IDbCommand cmd = _conn.CreateProcedure("[exc].[usp_UC_X_BaseEarningsRelativeDailyConfig_Update]");
                cmd.Parameters.Add(_conn.NewParameter("ID", DbType.Int64, one.ID));
                cmd.Parameters.Add(_conn.NewParameter("BaseEarningConfigID", DbType.Int64, one.BaseEarningConfigID));
                cmd.Parameters.Add(_conn.NewParameter("PeriodCount", DbType.Int64, one.PeriodCount));
                cmd.Parameters.Add(_conn.NewParameter("PeriodTime", DbType.DateTime, one.PeriodTime));
                cmd.Parameters.Add(_conn.NewParameter("Active", DbType.Boolean, one.Active));
                cmd.Parameters.Add(_conn.NewParameter("UpdatedBy", DbType.String, one.UpdatedBy));

                var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    data.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                    data.BaseEarningConfigID = reader.GetInt64(reader.GetOrdinal("BaseEarningConfigID"));
                    data.PeriodCount = reader.GetInt64(reader.GetOrdinal("PeriodCount"));
                    data.PeriodTime = (TimeSpan)reader[reader.GetOrdinal("PeriodTime")];
                    reader.Close();
                }
                else
                {
                    reader.Close();
                    data = InsBaseEarningsRelativeDailyConfig(one);
                }
            }
            catch (Exception)
            {
            }

            return data;
        }
        public BaseEarningsRelativeDailyConfig InsBaseEarningsRelativeDailyConfig(BaseEarningsRelativeDailyConfig one)
        {
            BaseEarningsRelativeDailyConfig data = new BaseEarningsRelativeDailyConfig();

            if (!_conn.IsConnected && !_conn.Connect())
                return null;

            try
            {
                IDbCommand cmd = _conn.CreateProcedure("[exc].[usp_UC_X_BaseEarningsRelativeDailyConfig_Insert]");
                cmd.Parameters.Add(_conn.NewParameter("BaseEarningConfigID", DbType.Int64, one.BaseEarningConfigID));
                cmd.Parameters.Add(_conn.NewParameter("PeriodCount", DbType.Int64, one.PeriodCount));
                cmd.Parameters.Add(_conn.NewParameter("PeriodTime", DbType.DateTime, one.PeriodTime));
                cmd.Parameters.Add(_conn.NewParameter("Active", DbType.Boolean, one.Active));
                cmd.Parameters.Add(_conn.NewParameter("UpdatedBy", DbType.String, one.UpdatedBy));

                var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    data.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                    data.BaseEarningConfigID = reader.GetInt64(reader.GetOrdinal("BaseEarningConfigID"));
                    data.PeriodCount = reader.GetInt64(reader.GetOrdinal("PeriodCount"));
                    data.PeriodTime = (TimeSpan)reader[reader.GetOrdinal("PeriodTime")];
                    reader.Close();
                }
                else
                {
                    reader.Close();
                    data = null;
                }
            }
            catch (Exception)
            {
            }

            return data;
        }
        public void DelBaseEarningsRelativeDailyConfig(long ID, string UpdatedBy)
        {
            BaseEarningsRelativeDailyConfig data = new BaseEarningsRelativeDailyConfig();

            if (!_conn.IsConnected && !_conn.Connect())
                return;
            try
            {
                IDbCommand cmd = _conn.CreateProcedure("[exc].[usp_UC_X_BaseEarningsRelativeDailyConfig_Delete]");
                cmd.Parameters.Add(_conn.NewParameter("BaseEarningConfigID", DbType.Int64, ID));
                cmd.Parameters.Add(_conn.NewParameter("UpdatedBy", DbType.String, UpdatedBy));

                cmd.ExecuteNonQuery();
            }
            catch (Exception)
            {
            }
        }
        #endregion

        #region BaseEarningsRelativeWeekly
        public BaseEarningsRelativeWeeklyConfig GetBaseEarningsRelativeWeeklyConfig(long ID)
        {
            BaseEarningsRelativeWeeklyConfig data = new BaseEarningsRelativeWeeklyConfig();

            if (!_conn.IsConnected && !_conn.Connect())
                return null;

            try
            {
                IDbCommand cmd = _conn.CreateProcedure("[exc].[usp_UC_X_BaseEarningsRelativeWeeklyConfig_Get]");
                cmd.Parameters.Add(_conn.NewParameter("BaseEarningConfigID", DbType.Int64, ID));

                var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    data.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                    data.BaseEarningConfigID = reader.GetInt64(reader.GetOrdinal("BaseEarningConfigID"));
                    data.PeriodCount = reader.GetInt64(reader.GetOrdinal("PeriodCount"));
                    data.RunTime = (TimeSpan)reader[reader.GetOrdinal("RunTime")];
                    data.Monday = reader.GetBoolean(reader.GetOrdinal("Monday"));
                    data.Tuesday = reader.GetBoolean(reader.GetOrdinal("Tuesday"));
                    data.Wednesday = reader.GetBoolean(reader.GetOrdinal("Wednesday"));
                    data.Thursday = reader.GetBoolean(reader.GetOrdinal("Thursday"));
                    data.Friday = reader.GetBoolean(reader.GetOrdinal("Friday"));
                    data.Saturday = reader.GetBoolean(reader.GetOrdinal("Saturday"));
                    data.Sunday = reader.GetBoolean(reader.GetOrdinal("Sunday"));
                    reader.Close();
                }
                else
                {
                    reader.Close();
                    data.BaseEarningConfigID = ID;
                    data.PeriodCount = 1;
                    data.RunTime = new TimeSpan(0, 0, 0);
                }
            }
            catch (Exception)
            {
            }

            return data;
        }
        public BaseEarningsRelativeWeeklyConfig UpdBaseEarningsRelativeWeeklyConfig(BaseEarningsRelativeWeeklyConfig one)
        {
            BaseEarningsRelativeWeeklyConfig data = new BaseEarningsRelativeWeeklyConfig();

            if (!_conn.IsConnected && !_conn.Connect())
                return null;

            try
            {
                IDbCommand cmd = _conn.CreateProcedure("[exc].[usp_UC_X_BaseEarningsRelativeWeeklyConfig_Update]");
                cmd.Parameters.Add(_conn.NewParameter("ID", DbType.Int64, one.ID));
                cmd.Parameters.Add(_conn.NewParameter("BaseEarningConfigID", DbType.Int64, one.BaseEarningConfigID));
                cmd.Parameters.Add(_conn.NewParameter("PeriodCount", DbType.Int64, one.PeriodCount));
                cmd.Parameters.Add(_conn.NewParameter("RunTime", DbType.DateTime, one.RunTime));
                cmd.Parameters.Add(_conn.NewParameter("Monday", DbType.Boolean, one.Monday));
                cmd.Parameters.Add(_conn.NewParameter("Tuesday", DbType.Boolean, one.Tuesday));
                cmd.Parameters.Add(_conn.NewParameter("Wednesday", DbType.Boolean, one.Wednesday));
                cmd.Parameters.Add(_conn.NewParameter("Thursday", DbType.Boolean, one.Thursday));
                cmd.Parameters.Add(_conn.NewParameter("Friday", DbType.Boolean, one.Friday));
                cmd.Parameters.Add(_conn.NewParameter("Saturday", DbType.Boolean, one.Saturday));
                cmd.Parameters.Add(_conn.NewParameter("Sunday", DbType.Boolean, one.Sunday));
                cmd.Parameters.Add(_conn.NewParameter("Active", DbType.Boolean, one.Active));
                cmd.Parameters.Add(_conn.NewParameter("UpdatedBy", DbType.String, one.UpdatedBy));

                var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    data.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                    data.BaseEarningConfigID = reader.GetInt64(reader.GetOrdinal("BaseEarningConfigID"));
                    data.PeriodCount = reader.GetInt64(reader.GetOrdinal("PeriodCount"));
                    data.RunTime = (TimeSpan)reader[reader.GetOrdinal("PeriodTime")];
                    data.Monday = reader.GetBoolean(reader.GetOrdinal("Monday"));
                    data.Tuesday = reader.GetBoolean(reader.GetOrdinal("Tuesday"));
                    data.Wednesday = reader.GetBoolean(reader.GetOrdinal("Wednesday"));
                    data.Thursday = reader.GetBoolean(reader.GetOrdinal("Thursday"));
                    data.Friday = reader.GetBoolean(reader.GetOrdinal("Friday"));
                    data.Saturday = reader.GetBoolean(reader.GetOrdinal("Saturday"));
                    data.Sunday = reader.GetBoolean(reader.GetOrdinal("Sunday")); 
                    reader.Close();
                }
                else
                {
                    reader.Close();
                    data = InsBaseEarningsRelativeWeeklyConfig(one);
                }
            }
            catch (Exception)
            {
            }

            return data;
        }
        public BaseEarningsRelativeWeeklyConfig InsBaseEarningsRelativeWeeklyConfig(BaseEarningsRelativeWeeklyConfig one)
        {
            BaseEarningsRelativeWeeklyConfig data = new BaseEarningsRelativeWeeklyConfig();

            if (!_conn.IsConnected && !_conn.Connect())
                return null;

            try
            {
                IDbCommand cmd = _conn.CreateProcedure("[exc].[usp_UC_X_BaseEarningsRelativeWeeklyConfig_Insert]");
                cmd.Parameters.Add(_conn.NewParameter("BaseEarningConfigID", DbType.Int64, one.BaseEarningConfigID));
                cmd.Parameters.Add(_conn.NewParameter("PeriodCount", DbType.Int64, one.PeriodCount));
                cmd.Parameters.Add(_conn.NewParameter("RunTime", DbType.DateTime, one.RunTime));
                cmd.Parameters.Add(_conn.NewParameter("Monday", DbType.Boolean, one.Monday));
                cmd.Parameters.Add(_conn.NewParameter("Tuesday", DbType.Boolean, one.Tuesday));
                cmd.Parameters.Add(_conn.NewParameter("Wednesday", DbType.Boolean, one.Wednesday));
                cmd.Parameters.Add(_conn.NewParameter("Thursday", DbType.Boolean, one.Thursday));
                cmd.Parameters.Add(_conn.NewParameter("Friday", DbType.Boolean, one.Friday));
                cmd.Parameters.Add(_conn.NewParameter("Saturday", DbType.Boolean, one.Saturday));
                cmd.Parameters.Add(_conn.NewParameter("Sunday", DbType.Boolean, one.Sunday));
                cmd.Parameters.Add(_conn.NewParameter("Active", DbType.Boolean, one.Active));
                cmd.Parameters.Add(_conn.NewParameter("UpdatedBy", DbType.String, one.UpdatedBy));

                var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    data.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                    data.BaseEarningConfigID = reader.GetInt64(reader.GetOrdinal("BaseEarningConfigID"));
                    data.PeriodCount = reader.GetInt64(reader.GetOrdinal("PeriodCount"));
                    data.RunTime = (TimeSpan)reader[reader.GetOrdinal("PeriodTime")];
                    data.Monday = reader.GetBoolean(reader.GetOrdinal("Monday"));
                    data.Tuesday = reader.GetBoolean(reader.GetOrdinal("Tuesday"));
                    data.Wednesday = reader.GetBoolean(reader.GetOrdinal("Wednesday"));
                    data.Thursday = reader.GetBoolean(reader.GetOrdinal("Thursday"));
                    data.Friday = reader.GetBoolean(reader.GetOrdinal("Friday"));
                    data.Saturday = reader.GetBoolean(reader.GetOrdinal("Saturday"));
                    data.Sunday = reader.GetBoolean(reader.GetOrdinal("Sunday")); 
                    reader.Close();
                }
                else
                {
                    reader.Close();
                    data = null;
                }
            }
            catch (Exception)
            {
            }

            return data;
        }
        public void DelBaseEarningsRelativeWeeklyConfig(long ID, string UpdatedBy)
        {
            BaseEarningsRelativeWeeklyConfig data = new BaseEarningsRelativeWeeklyConfig();

            if (!_conn.IsConnected && !_conn.Connect())
                return;
            try
            {
                IDbCommand cmd = _conn.CreateProcedure("[exc].[usp_UC_X_BaseEarningsRelativeWeeklyConfig_Delete]");
                cmd.Parameters.Add(_conn.NewParameter("BaseEarningConfigID", DbType.Int64, ID));
                cmd.Parameters.Add(_conn.NewParameter("UpdatedBy", DbType.String, UpdatedBy));

                cmd.ExecuteNonQuery();
            }
            catch (Exception)
            {
            }
        }
        #endregion

        #region BaseEarningsRelativeMonthly
        public BaseEarningsRelativeMonthlyConfig GetBaseEarningsRelativeMonthlyConfig(long ID)
        {
            BaseEarningsRelativeMonthlyConfig data = new BaseEarningsRelativeMonthlyConfig();

            if (!_conn.IsConnected && !_conn.Connect())
                return null;

            try
            {
                IDbCommand cmd = _conn.CreateProcedure("[exc].[usp_UC_X_BaseEarningsRelativeMonthlyConfig_Get]");
                cmd.Parameters.Add(_conn.NewParameter("BaseEarningConfigID", DbType.Int64, ID));

                var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    data.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                    data.BaseEarningConfigID = reader.GetInt64(reader.GetOrdinal("BaseEarningConfigID"));
                    data.PeriodCount = reader.GetInt64(reader.GetOrdinal("PeriodCount"));
                    data.RunTime = (TimeSpan)reader[reader.GetOrdinal("RunTime")];
                    data.EachSelected = reader.GetBoolean(reader.GetOrdinal("EachSelected"));
                    data.EachdayNumber = reader.GetInt64(reader.GetOrdinal("EachdayNumber"));
                    if (!data.EachSelected)
                    {
                        data.EveryDayTypeID = reader.GetInt64(reader.GetOrdinal("EveryDayTypeID"));
                        data.EveryOrderTypeID = reader.GetInt64(reader.GetOrdinal("EveryOrderTypeID"));
                    }
                    reader.Close();
                }
                else
                {
                    reader.Close();
                    data.BaseEarningConfigID = ID;
                    data.PeriodCount = 1;
                    data.RunTime = new TimeSpan(0, 0, 0);
                }
            }
            catch (Exception)
            {
            }

            return data;
        }
        public BaseEarningsRelativeMonthlyConfig UpdBaseEarningsRelativeMonthlyConfig(BaseEarningsRelativeMonthlyConfig one)
        {
            BaseEarningsRelativeMonthlyConfig data = new BaseEarningsRelativeMonthlyConfig();

            if (!_conn.IsConnected && !_conn.Connect())
                return null;

            try
            {
                IDbCommand cmd = _conn.CreateProcedure("[exc].[usp_UC_X_BaseEarningsRelativeMonthlyConfig_Update]");
                cmd.Parameters.Add(_conn.NewParameter("ID", DbType.Int64, one.ID));
                cmd.Parameters.Add(_conn.NewParameter("BaseEarningConfigID", DbType.Int64, one.BaseEarningConfigID));
                cmd.Parameters.Add(_conn.NewParameter("PeriodCount", DbType.Int64, one.PeriodCount));
                cmd.Parameters.Add(_conn.NewParameter("RunTime", DbType.DateTime, one.RunTime));
                cmd.Parameters.Add(_conn.NewParameter("EachdayNumber", DbType.Int64, one.EachdayNumber));
                cmd.Parameters.Add(_conn.NewParameter("EachSelected", DbType.Boolean, one.EachSelected));
                if (!one.EachSelected)
                {
                    cmd.Parameters.Add(_conn.NewParameter("EveryDayTypeID", DbType.Int64, one.EveryDayTypeID));
                    cmd.Parameters.Add(_conn.NewParameter("EveryOrderTypeID", DbType.Int64, one.EveryOrderTypeID));
                }
                cmd.Parameters.Add(_conn.NewParameter("Active", DbType.Boolean, one.Active));
                cmd.Parameters.Add(_conn.NewParameter("UpdatedBy", DbType.String, one.UpdatedBy));

                var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    data.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                    data.BaseEarningConfigID = reader.GetInt64(reader.GetOrdinal("BaseEarningConfigID"));
                    data.PeriodCount = reader.GetInt64(reader.GetOrdinal("PeriodCount"));
                    data.RunTime = (TimeSpan)reader[reader.GetOrdinal("RunTime")];
                    data.EachdayNumber = reader.GetInt64(reader.GetOrdinal("EachdayNumber"));
                    data.EachSelected = reader.GetBoolean(reader.GetOrdinal("EachSelected"));
                    if (!data.EachSelected)
                    {
                        data.EveryDayTypeID = reader.GetInt64(reader.GetOrdinal("EveryDayTypeID"));
                        data.EveryOrderTypeID = reader.GetInt64(reader.GetOrdinal("EveryOrderTypeID"));
                    } 
                    reader.Close();
                }
                else
                {
                    reader.Close();
                    data = InsBaseEarningsRelativeMonthlyConfig(one);
                }
            }
            catch (Exception)
            {
            }

            return data;
        }
        public BaseEarningsRelativeMonthlyConfig InsBaseEarningsRelativeMonthlyConfig(BaseEarningsRelativeMonthlyConfig one)
        {
            BaseEarningsRelativeMonthlyConfig data = new BaseEarningsRelativeMonthlyConfig();

            if (!_conn.IsConnected && !_conn.Connect())
                return null;

            try
            {
                IDbCommand cmd = _conn.CreateProcedure("[exc].[usp_UC_X_BaseEarningsRelativeMonthlyConfig_Insert]");
                cmd.Parameters.Add(_conn.NewParameter("BaseEarningConfigID", DbType.Int64, one.BaseEarningConfigID));
                cmd.Parameters.Add(_conn.NewParameter("PeriodCount", DbType.Int64, one.PeriodCount));
                cmd.Parameters.Add(_conn.NewParameter("RunTime", DbType.DateTime, one.RunTime));
                cmd.Parameters.Add(_conn.NewParameter("EachdayNumber", DbType.Int64, one.EachdayNumber));
                cmd.Parameters.Add(_conn.NewParameter("EachSelected", DbType.Boolean, one.EachSelected));
                if (!one.EachSelected)
                {
                    cmd.Parameters.Add(_conn.NewParameter("EveryDayTypeID", DbType.Int64, one.EveryDayTypeID));
                    cmd.Parameters.Add(_conn.NewParameter("EveryOrderTypeID", DbType.Int64, one.EveryOrderTypeID));
                }
                cmd.Parameters.Add(_conn.NewParameter("Active", DbType.Boolean, one.Active));
                cmd.Parameters.Add(_conn.NewParameter("UpdatedBy", DbType.String, one.UpdatedBy));

                var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    data.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                    data.BaseEarningConfigID = reader.GetInt64(reader.GetOrdinal("BaseEarningConfigID"));
                    data.PeriodCount = reader.GetInt64(reader.GetOrdinal("PeriodCount"));
                    data.RunTime = (TimeSpan)reader[reader.GetOrdinal("PeriodTime")];
                    data.EachdayNumber = reader.GetInt64(reader.GetOrdinal("EachdayNumber"));
                    data.EachSelected = reader.GetBoolean(reader.GetOrdinal("EachSelected"));
                    if (!data.EachSelected)
                    {
                        data.EveryDayTypeID = reader.GetInt64(reader.GetOrdinal("EveryDayTypeID"));
                        data.EveryOrderTypeID = reader.GetInt64(reader.GetOrdinal("EveryOrderTypeID"));
                    } 
                    reader.Close();
                }
                else
                {
                    reader.Close();
                    data = null;
                }
            }
            catch (Exception)
            {
            }

            return data;
        }
        public void DelBaseEarningsRelativeMonthlyConfig(long ID, string UpdatedBy)
        {
            BaseEarningsRelativeMonthlyConfig data = new BaseEarningsRelativeMonthlyConfig();

            if (!_conn.IsConnected && !_conn.Connect())
                return;
            try
            {
                IDbCommand cmd = _conn.CreateProcedure("[exc].[usp_UC_X_BaseEarningsRelativeMonthlyConfig_Delete]");
                cmd.Parameters.Add(_conn.NewParameter("BaseEarningConfigID", DbType.Int64, ID));
                cmd.Parameters.Add(_conn.NewParameter("UpdatedBy", DbType.String, UpdatedBy));

                cmd.ExecuteNonQuery();
            }
            catch (Exception)
            {
            }
        }
        #endregion

        #region AdjustBaseEarnings
        public List<AdjustBaseEarningsConfig> GetAdjustBaseEarningsConfigList(long PropertyID)
        {
            List<AdjustBaseEarningsConfig> list = new List<AdjustBaseEarningsConfig>();
            if (!_conn.IsConnected && !_conn.Connect())
                return null;

            try
            {
                IDbCommand cmd = _conn.CreateProcedure("[exc].[usp_UC_X_AdjustBaseEarningsConfig_Get]");
                cmd.Parameters.Add(_conn.NewParameter("PropertyID", DbType.Int64, PropertyID));

                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    AdjustBaseEarningsConfig data = new AdjustBaseEarningsConfig();
                    data.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                    data.Description = reader.GetString(reader.GetOrdinal("Description"));
                    data.PropertyID = reader.GetInt64(reader.GetOrdinal("PropertyID"));
                    data.TierID = reader.GetInt64(reader.GetOrdinal("TierID"));

                    data.UPStatusPointThreshold = reader.GetInt64(reader.GetOrdinal("UPStatusPointThreshold"));
                    data.UPStatusPointPeriodCount = reader.GetInt64(reader.GetOrdinal("UPStatusPointPeriodCount"));
                    data.UPStatusPointPeriodType = reader.GetInt64(reader.GetOrdinal("UPStatusPointPeriodType"));

                    data.UPChoiceCreditThreshold = reader.GetInt64(reader.GetOrdinal("UPChoiceCreditThreshold"));
                    data.UPChoiceCreditPeriodCount = reader.GetInt64(reader.GetOrdinal("UPChoiceCreditPeriodCount"));
                    data.UPChoiceCreditPeriodType = reader.GetInt64(reader.GetOrdinal("UPChoiceCreditPeriodType"));

                    data.UPAdjustmentTypeID = reader.GetInt64(reader.GetOrdinal("UPAdjustmentTypeID"));
                    data.UPAdjustmentAmount = reader.GetInt64(reader.GetOrdinal("UPAdjustmentAmount"));
                    data.UPCrossTierValidity = reader.GetBoolean(reader.GetOrdinal("UPCrossTierValidity"));

                    data.OPStatusPointThreshold = reader.GetInt64(reader.GetOrdinal("OPStatusPointThreshold"));
                    data.OPStatusPointPeriodCount = reader.GetInt64(reader.GetOrdinal("OPStatusPointPeriodCount"));
                    data.OPStatusPointPeriodType = reader.GetInt64(reader.GetOrdinal("OPStatusPointPeriodType"));

                    data.OPAdjustmentTypeID = reader.GetInt64(reader.GetOrdinal("OPAdjustmentTypeID"));
                    data.OPAdjustmentAmount = reader.GetInt64(reader.GetOrdinal("OPAdjustmentAmount"));
                    data.OPCrossTierValidity = reader.GetBoolean(reader.GetOrdinal("OPCrossTierValidity"));

                    data.Active = reader.GetBoolean(reader.GetOrdinal("Active"));
                    list.Add(data);
                }
                reader.Close();

            }
            catch (Exception)
            {
            }

            return list;
        }
        public AdjustBaseEarningsConfig GetAdjustBaseEarningsConfig(long PropertyID, long TierID)
        {
            AdjustBaseEarningsConfig data = new AdjustBaseEarningsConfig();

            if (!_conn.IsConnected && !_conn.Connect())
                return null;

            try
            {
                IDbCommand cmd = _conn.CreateProcedure("[exc].[usp_UC_X_AdjustBaseEarningsConfig_Get]");
                cmd.Parameters.Add(_conn.NewParameter("PropertyID", DbType.Int64, PropertyID));
                cmd.Parameters.Add(_conn.NewParameter("TierID", DbType.Int64, TierID));

                var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    data.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                    data.Description = reader.GetString(reader.GetOrdinal("Description"));
                    data.PropertyID = reader.GetInt64(reader.GetOrdinal("PropertyID"));
                    data.TierID = reader.GetInt64(reader.GetOrdinal("TierID"));

                    data.UPStatusPointThreshold = reader.GetInt64(reader.GetOrdinal("UPStatusPointThreshold"));
                    data.UPStatusPointPeriodCount = reader.GetInt64(reader.GetOrdinal("UPStatusPointPeriodCount"));
                    data.UPStatusPointPeriodType = reader.GetInt64(reader.GetOrdinal("UPStatusPointPeriodType"));

                    data.UPChoiceCreditThreshold = reader.GetInt64(reader.GetOrdinal("UPChoiceCreditThreshold"));
                    data.UPChoiceCreditPeriodCount = reader.GetInt64(reader.GetOrdinal("UPChoiceCreditPeriodCount"));
                    data.UPChoiceCreditPeriodType = reader.GetInt64(reader.GetOrdinal("UPChoiceCreditPeriodType"));

                    data.UPAdjustmentTypeID = reader.GetInt64(reader.GetOrdinal("UPAdjustmentTypeID"));
                    data.UPAdjustmentAmount = reader.GetInt64(reader.GetOrdinal("UPAdjustmentAmount"));
                    data.UPCrossTierValidity = reader.GetBoolean(reader.GetOrdinal("UPCrossTierValidity"));

                    data.OPStatusPointThreshold = reader.GetInt64(reader.GetOrdinal("OPStatusPointThreshold"));
                    data.OPStatusPointPeriodCount = reader.GetInt64(reader.GetOrdinal("OPStatusPointPeriodCount"));
                    data.OPStatusPointPeriodType = reader.GetInt64(reader.GetOrdinal("OPStatusPointPeriodType"));

                    data.OPAdjustmentTypeID = reader.GetInt64(reader.GetOrdinal("OPAdjustmentTypeID"));
                    data.OPAdjustmentAmount = reader.GetInt64(reader.GetOrdinal("OPAdjustmentAmount"));
                    data.OPCrossTierValidity = reader.GetBoolean(reader.GetOrdinal("OPCrossTierValidity"));

                    data.Active = reader.GetBoolean(reader.GetOrdinal("Active"));
                    reader.Close();
                }
                else
                {
                    reader.Close();
                    data.ID = 0;
                    data.PropertyID = PropertyID;
                    data.TierID = TierID;
                }

            }
            catch (Exception)
            {
            }

            return data;
        }
        public AdjustBaseEarningsConfig UpdAdjustBaseEarningsConfig(AdjustBaseEarningsConfig one)
        {
            AdjustBaseEarningsConfig data = new AdjustBaseEarningsConfig();

            if (!_conn.IsConnected && !_conn.Connect())
                return null;

            try
            {
                IDbCommand cmd = _conn.CreateProcedure("[exc].[usp_UC_X_AdjustBaseEarningsConfig_Update]");
                cmd.Parameters.Add(_conn.NewParameter("Description", DbType.String, one.Description));
                cmd.Parameters.Add(_conn.NewParameter("PropertyID", DbType.Int64, one.PropertyID));
                cmd.Parameters.Add(_conn.NewParameter("TierID", DbType.Int64, one.TierID));
                cmd.Parameters.Add(_conn.NewParameter("UPStatusPointThreshold", DbType.Int64, one.UPStatusPointThreshold));
                cmd.Parameters.Add(_conn.NewParameter("UPStatusPointPeriodCount", DbType.Int64, one.UPStatusPointPeriodCount));
                cmd.Parameters.Add(_conn.NewParameter("UPStatusPointPeriodType", DbType.Int64, one.UPStatusPointPeriodType));

                cmd.Parameters.Add(_conn.NewParameter("UPChoiceCreditThreshold", DbType.Int64, one.UPChoiceCreditThreshold));
                cmd.Parameters.Add(_conn.NewParameter("UPChoiceCreditPeriodCount", DbType.Int64, one.UPChoiceCreditPeriodCount));
                cmd.Parameters.Add(_conn.NewParameter("UPChoiceCreditPeriodType", DbType.Int64, one.UPChoiceCreditPeriodType));

                cmd.Parameters.Add(_conn.NewParameter("UPAdjustmentTypeID", DbType.Int64, one.UPAdjustmentTypeID));
                cmd.Parameters.Add(_conn.NewParameter("UPAdjustmentAmount", DbType.Int64, one.UPAdjustmentAmount));
                cmd.Parameters.Add(_conn.NewParameter("UPCrossTierValidity", DbType.Boolean, one.UPCrossTierValidity));

                cmd.Parameters.Add(_conn.NewParameter("OPStatusPointThreshold", DbType.Int64, one.OPStatusPointThreshold));
                cmd.Parameters.Add(_conn.NewParameter("OPStatusPointPeriodCount", DbType.Int64, one.OPStatusPointPeriodCount));
                cmd.Parameters.Add(_conn.NewParameter("OPStatusPointPeriodType", DbType.Int64, one.OPStatusPointPeriodType));

                cmd.Parameters.Add(_conn.NewParameter("OPAdjustmentTypeID", DbType.Int64, one.OPAdjustmentTypeID));
                cmd.Parameters.Add(_conn.NewParameter("OPAdjustmentAmount", DbType.Int64, one.OPAdjustmentAmount));
                cmd.Parameters.Add(_conn.NewParameter("OPCrossTierValidity", DbType.Boolean, one.OPCrossTierValidity));
                
                cmd.Parameters.Add(_conn.NewParameter("Active", DbType.Boolean, one.Active));
                cmd.Parameters.Add(_conn.NewParameter("UpdatedBy", DbType.String, one.UpdatedBy));

                var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    data.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                    data.Description = reader.GetString(reader.GetOrdinal("Description"));
                    data.PropertyID = reader.GetInt64(reader.GetOrdinal("PropertyID"));
                    data.TierID = reader.GetInt64(reader.GetOrdinal("TierID"));

                    data.UPStatusPointThreshold = reader.GetInt64(reader.GetOrdinal("UPStatusPointThreshold"));
                    data.UPStatusPointPeriodCount = reader.GetInt64(reader.GetOrdinal("UPStatusPointPeriodCount"));
                    data.UPStatusPointPeriodType = reader.GetInt64(reader.GetOrdinal("UPStatusPointPeriodType"));

                    data.UPChoiceCreditThreshold = reader.GetInt64(reader.GetOrdinal("UPChoiceCreditThreshold"));
                    data.UPChoiceCreditPeriodCount = reader.GetInt64(reader.GetOrdinal("UPChoiceCreditPeriodCount"));
                    data.UPChoiceCreditPeriodType = reader.GetInt64(reader.GetOrdinal("UPChoiceCreditPeriodType"));

                    data.UPAdjustmentTypeID = reader.GetInt64(reader.GetOrdinal("UPAdjustmentTypeID"));
                    data.UPAdjustmentAmount = reader.GetInt64(reader.GetOrdinal("UPAdjustmentAmount"));
                    data.UPCrossTierValidity = reader.GetBoolean(reader.GetOrdinal("UPCrossTierValidity"));

                    data.OPStatusPointThreshold = reader.GetInt64(reader.GetOrdinal("OPStatusPointThreshold"));
                    data.OPStatusPointPeriodCount = reader.GetInt64(reader.GetOrdinal("OPStatusPointPeriodCount"));
                    data.OPStatusPointPeriodType = reader.GetInt64(reader.GetOrdinal("OPStatusPointPeriodType"));

                    data.OPAdjustmentTypeID = reader.GetInt64(reader.GetOrdinal("OPAdjustmentTypeID"));
                    data.OPAdjustmentAmount = reader.GetInt64(reader.GetOrdinal("OPAdjustmentAmount"));
                    data.OPCrossTierValidity = reader.GetBoolean(reader.GetOrdinal("OPCrossTierValidity"));
                    data.Active = reader.GetBoolean(reader.GetOrdinal("Active"));
                    reader.Close();
                }
                else
                {
                    reader.Close();
                    data = InsAdjustBaseEarningsConfig(one);
                }

            }
            catch (Exception)
            {
            }

            return data;
        }
        public AdjustBaseEarningsConfig InsAdjustBaseEarningsConfig(AdjustBaseEarningsConfig one)
        {
            AdjustBaseEarningsConfig data = new AdjustBaseEarningsConfig();

            if (!_conn.IsConnected && !_conn.Connect())
                return null;

            try
            {
                IDbCommand cmd = _conn.CreateProcedure("[exc].[usp_UC_X_AdjustBaseEarningsConfig_Insert]");
                cmd.Parameters.Add(_conn.NewParameter("Description", DbType.String, one.Description));
                cmd.Parameters.Add(_conn.NewParameter("PropertyID", DbType.Int64, one.PropertyID));
                cmd.Parameters.Add(_conn.NewParameter("TierID", DbType.Int64, one.TierID));
                cmd.Parameters.Add(_conn.NewParameter("UPStatusPointThreshold", DbType.Int64, one.UPStatusPointThreshold));
                cmd.Parameters.Add(_conn.NewParameter("UPStatusPointPeriodCount", DbType.Int64, one.UPStatusPointPeriodCount));
                cmd.Parameters.Add(_conn.NewParameter("UPStatusPointPeriodType", DbType.Int64, one.UPStatusPointPeriodType));

                cmd.Parameters.Add(_conn.NewParameter("UPChoiceCreditThreshold", DbType.Int64, one.UPChoiceCreditThreshold));
                cmd.Parameters.Add(_conn.NewParameter("UPChoiceCreditPeriodCount", DbType.Int64, one.UPChoiceCreditPeriodCount));
                cmd.Parameters.Add(_conn.NewParameter("UPChoiceCreditPeriodType", DbType.Int64, one.UPChoiceCreditPeriodType));

                cmd.Parameters.Add(_conn.NewParameter("UPAdjustmentTypeID", DbType.Int64, one.UPAdjustmentTypeID));
                cmd.Parameters.Add(_conn.NewParameter("UPAdjustmentAmount", DbType.Int64, one.UPAdjustmentAmount));
                cmd.Parameters.Add(_conn.NewParameter("UPCrossTierValidity", DbType.Boolean, one.UPCrossTierValidity));

                cmd.Parameters.Add(_conn.NewParameter("OPStatusPointThreshold", DbType.Int64, one.OPStatusPointThreshold));
                cmd.Parameters.Add(_conn.NewParameter("OPStatusPointPeriodCount", DbType.Int64, one.OPStatusPointPeriodCount));
                cmd.Parameters.Add(_conn.NewParameter("OPStatusPointPeriodType", DbType.Int64, one.OPStatusPointPeriodType));

                cmd.Parameters.Add(_conn.NewParameter("OPAdjustmentTypeID", DbType.Int64, one.OPAdjustmentTypeID));
                cmd.Parameters.Add(_conn.NewParameter("OPAdjustmentAmount", DbType.Int64, one.OPAdjustmentAmount));
                cmd.Parameters.Add(_conn.NewParameter("OPCrossTierValidity", DbType.Boolean, one.OPCrossTierValidity));
                
                cmd.Parameters.Add(_conn.NewParameter("Active", DbType.Boolean, one.Active));
                cmd.Parameters.Add(_conn.NewParameter("UpdatedBy", DbType.String, one.UpdatedBy));

                var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    data.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                    data.Description = reader.GetString(reader.GetOrdinal("Description"));
                    data.PropertyID = reader.GetInt64(reader.GetOrdinal("PropertyID"));
                    data.TierID = reader.GetInt64(reader.GetOrdinal("TierID"));

                    data.UPStatusPointThreshold = reader.GetInt64(reader.GetOrdinal("UPStatusPointThreshold"));
                    data.UPStatusPointPeriodCount = reader.GetInt64(reader.GetOrdinal("UPStatusPointPeriodCount"));
                    data.UPStatusPointPeriodType = reader.GetInt64(reader.GetOrdinal("UPStatusPointPeriodType"));

                    data.UPChoiceCreditThreshold = reader.GetInt64(reader.GetOrdinal("UPChoiceCreditThreshold"));
                    data.UPChoiceCreditPeriodCount = reader.GetInt64(reader.GetOrdinal("UPChoiceCreditPeriodCount"));
                    data.UPChoiceCreditPeriodType = reader.GetInt64(reader.GetOrdinal("UPChoiceCreditPeriodType"));

                    data.UPAdjustmentTypeID = reader.GetInt64(reader.GetOrdinal("UPAdjustmentTypeID"));
                    data.UPAdjustmentAmount = reader.GetInt64(reader.GetOrdinal("UPAdjustmentAmount"));
                    data.UPCrossTierValidity = reader.GetBoolean(reader.GetOrdinal("UPCrossTierValidity"));

                    data.OPStatusPointThreshold = reader.GetInt64(reader.GetOrdinal("OPStatusPointThreshold"));
                    data.OPStatusPointPeriodCount = reader.GetInt64(reader.GetOrdinal("OPStatusPointPeriodCount"));
                    data.OPStatusPointPeriodType = reader.GetInt64(reader.GetOrdinal("OPStatusPointPeriodType"));

                    data.OPAdjustmentTypeID = reader.GetInt64(reader.GetOrdinal("OPAdjustmentTypeID"));
                    data.OPAdjustmentAmount = reader.GetInt64(reader.GetOrdinal("OPAdjustmentAmount"));
                    data.OPCrossTierValidity = reader.GetBoolean(reader.GetOrdinal("OPCrossTierValidity"));
                    data.Active = reader.GetBoolean(reader.GetOrdinal("Active"));
                    reader.Close();
                }
                else
                {
                    reader.Close();
                    return null;
                }
            }
            catch (Exception)
            {
            }

            return data;
        }
        public void DelAdjustBaseEarningsConfig(long PropertyID, long TierID, string UpdatedBy)
        {
            if (!_conn.IsConnected && !_conn.Connect())
                return;
            try
            {
                IDbCommand cmd = _conn.CreateProcedure("[exc].[usp_UC_X_AdjustBaseEarningsConfig_Delete]");
                cmd.Parameters.Add(_conn.NewParameter("PropertyID", DbType.Int64, PropertyID));
                cmd.Parameters.Add(_conn.NewParameter("TierID", DbType.Int64, TierID));
                cmd.Parameters.Add(_conn.NewParameter("UpdatedBy", DbType.String, UpdatedBy));

                cmd.ExecuteNonQuery();
            }
            catch (Exception)
            {
            }
        }
        #endregion

        #region ManageCarryover
        public List<ManageCarryoverConfig> GetManageCarryoverConfigList(long PropertyID)
        {
            List<ManageCarryoverConfig> list = new List<ManageCarryoverConfig>();
            
            if (!_conn.IsConnected && !_conn.Connect())
                return null;

            try
            {
                IDbCommand cmd = _conn.CreateProcedure("[exc].[usp_UC_X_ManageCarryoverConfig_Get]");
                cmd.Parameters.Add(_conn.NewParameter("PropertyID", DbType.Int64, PropertyID));

                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    ManageCarryoverConfig data = new ManageCarryoverConfig();
                    data.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                    data.Description = reader.GetString(reader.GetOrdinal("Description"));
                    data.PropertyID = reader.GetInt64(reader.GetOrdinal("PropertyID"));
                    data.TierID = reader.GetInt64(reader.GetOrdinal("TierID"));
                    data.CarryoverMethodID = reader.GetInt64(reader.GetOrdinal("CarryoverMethodID"));
                    data.CarryoverMethodValue = reader.GetInt64(reader.GetOrdinal("CarryoverMethodValue"));
                    data.Active = reader.GetBoolean(reader.GetOrdinal("Active"));
                    list.Add(data);
                }
                reader.Close();
            }
            catch (Exception)
            {
            }

            return list;
        }
        public ManageCarryoverConfig GetManageCarryoverConfig(long PropertyID, long TierID)
        {
            ManageCarryoverConfig data = new ManageCarryoverConfig();

            if (!_conn.IsConnected && !_conn.Connect())
                return null;

            try
            {
                IDbCommand cmd = _conn.CreateProcedure("[exc].[usp_UC_X_ManageCarryoverConfig_Get]");
                cmd.Parameters.Add(_conn.NewParameter("PropertyID", DbType.Int64, PropertyID));
                cmd.Parameters.Add(_conn.NewParameter("TierID", DbType.Int64, TierID));

                var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    data.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                    data.Description = reader.GetString(reader.GetOrdinal("Description"));
                    data.PropertyID = reader.GetInt64(reader.GetOrdinal("PropertyID"));
                    data.TierID = reader.GetInt64(reader.GetOrdinal("TierID"));
                    data.CarryoverMethodID = reader.GetInt64(reader.GetOrdinal("CarryoverMethodID"));
                    data.CarryoverMethodValue = reader.GetInt64(reader.GetOrdinal("CarryoverMethodValue"));
                    data.Active = reader.GetBoolean(reader.GetOrdinal("Active"));
                    reader.Close();
                }
                else
                {
                    reader.Close();
                    data.ID = 0;
                    data.PropertyID = PropertyID;
                    data.TierID = TierID;
                }

            }
            catch (Exception)
            {
            }

            return data;
        }
        public ManageCarryoverConfig UpdManageCarryoverConfig(ManageCarryoverConfig one)
        {
            ManageCarryoverConfig data = new ManageCarryoverConfig();

            if (!_conn.IsConnected && !_conn.Connect())
                return null;

            try
            {
                IDbCommand cmd = _conn.CreateProcedure("[exc].[usp_UC_X_ManageCarryoverConfig_Update]");
                cmd.Parameters.Add(_conn.NewParameter("Description", DbType.String, one.Description));
                cmd.Parameters.Add(_conn.NewParameter("PropertyID", DbType.Int64, one.PropertyID));
                cmd.Parameters.Add(_conn.NewParameter("TierID", DbType.Int64, one.TierID));
                cmd.Parameters.Add(_conn.NewParameter("CarryoverMethodID", DbType.Int64, one.CarryoverMethodID));
                cmd.Parameters.Add(_conn.NewParameter("CarryoverMethodValue", DbType.Int64, one.CarryoverMethodValue));
                cmd.Parameters.Add(_conn.NewParameter("Active", DbType.Boolean, one.Active));
                cmd.Parameters.Add(_conn.NewParameter("UpdatedBy", DbType.String, one.UpdatedBy));

                var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    data.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                    data.Description = reader.GetString(reader.GetOrdinal("Description"));
                    data.PropertyID = reader.GetInt64(reader.GetOrdinal("PropertyID"));
                    data.TierID = reader.GetInt64(reader.GetOrdinal("TierID"));
                    data.CarryoverMethodID = reader.GetInt64(reader.GetOrdinal("CarryoverMethodID"));
                    data.CarryoverMethodValue = reader.GetInt64(reader.GetOrdinal("CarryoverMethodValue"));
                    data.Active = reader.GetBoolean(reader.GetOrdinal("Active"));
                    reader.Close();
                }
                else
                {
                    reader.Close();
                    data = InsManageCarryoverConfig(one);
                }

            }
            catch (Exception)
            {
            }

            return data;
        }
        public ManageCarryoverConfig InsManageCarryoverConfig(ManageCarryoverConfig one)
        {
            ManageCarryoverConfig data = new ManageCarryoverConfig();

            if (!_conn.IsConnected && !_conn.Connect())
                return null;

            try
            {
                IDbCommand cmd = _conn.CreateProcedure("[exc].[usp_UC_X_ManageCarryoverConfig_Insert]");
                cmd.Parameters.Add(_conn.NewParameter("Description", DbType.String, one.Description));
                cmd.Parameters.Add(_conn.NewParameter("PropertyID", DbType.Int64, one.PropertyID));
                cmd.Parameters.Add(_conn.NewParameter("TierID", DbType.Int64, one.TierID));
                cmd.Parameters.Add(_conn.NewParameter("CarryoverMethodID", DbType.Int64, one.CarryoverMethodID));
                cmd.Parameters.Add(_conn.NewParameter("CarryoverMethodValue", DbType.Int64, one.CarryoverMethodValue));
                cmd.Parameters.Add(_conn.NewParameter("Active", DbType.Boolean, one.Active));
                cmd.Parameters.Add(_conn.NewParameter("UpdatedBy", DbType.String, one.UpdatedBy));

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        data.ID = reader.GetInt64(reader.GetOrdinal("ID"));
                        data.Description = reader.GetString(reader.GetOrdinal("Description"));
                        data.PropertyID = reader.GetInt64(reader.GetOrdinal("PropertyID"));
                        data.TierID = reader.GetInt64(reader.GetOrdinal("TierID"));
                        data.CarryoverMethodID = reader.GetInt64(reader.GetOrdinal("CarryoverMethodID"));
                        data.CarryoverMethodValue = reader.GetInt64(reader.GetOrdinal("CarryoverMethodValue"));
                        data.Active = reader.GetBoolean(reader.GetOrdinal("Active"));
                        reader.Close();
                    }
                    else
                    {
                        reader.Close();
                        return null;
                    }
                }
            }
            catch (Exception)
            {
            }

            return data;
        }
        public void DelManageCarryoverConfig(long PropertyID, long TierID, string UpdatedBy)
        {
            if (!_conn.IsConnected && !_conn.Connect())
                return;
            try
            {
                IDbCommand cmd = _conn.CreateProcedure("[exc].[usp_UC_X_ManageCarryoverConfig_Delete]");
                cmd.Parameters.Add(_conn.NewParameter("PropertyID", DbType.Int64, PropertyID));
                cmd.Parameters.Add(_conn.NewParameter("TierID", DbType.Int64, TierID));
                cmd.Parameters.Add(_conn.NewParameter("UpdatedBy", DbType.String, UpdatedBy));

                cmd.ExecuteNonQuery();
            }
            catch (Exception)
            {
            }
        }
        #endregion

    }
}

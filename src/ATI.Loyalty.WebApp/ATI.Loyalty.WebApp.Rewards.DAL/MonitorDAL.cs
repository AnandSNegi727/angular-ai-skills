using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data;
using ATI.Loyalty.Common.Utilities;
using ATI.Loyalty.Common.Shared;

namespace HA.Flex.DAL
{
    public class ServiceInfo
    {
        public string Server { set; get; }
        public string Service { set; get; }
        public int MinThread { set; get; }
        public int MaxThread { set; get; }
        public bool UpStatus { set; get; }
        public int LastRoundTrip { set; get; }
        public DateTime LastCommunication { set; get; }
    }
    public class HealthInfo
    {
        public string PropertyName { set; get; }
        public long PropertyID { set; get; }
        public bool UpStatus { set; get; }
        public int LastRoundTrip { set; get; }
        public bool LastRoundTripIsLess { set; get; }
        public DateTime LastRoundTripTimeStamp { set; get; }
    }
    public class TrendlineInfo
    {
        public double X { set; get; }
        public decimal Y { set; get; }
        public DateTime StatsDateTime { set; get; }
        public decimal BaseY { set; get; }
    }

    [Serializable]
    public class LookupInfo
    {
        public long ID { set; get; }
        public string Name { set; get; }
        public string DisplayName { set; get; }
        public bool Active { get; set; }
    }
    public class BucketViewData
    {
        public string Name { set; get; }
        public string Value { set; get; }
    }
    public class MonitorDAL
    {
        Database db;

        public MonitorDAL()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
        }
        public List<ServiceInfo> GetServiceInfos(string dummy)
        {
            List<ServiceInfo> list = null;
            try
            {
                var cmd = db.GetStoredProcCommand("USP_UC_X_ServiceMonitor");

                list = new List<ServiceInfo>();

                using (var reader = db.ExecuteReader(cmd))
                {
                    while (reader.Read())
                    {
                        var data = new ServiceInfo();
                        ReadServiceInfo(reader, data);
                        list.Add(data);
                    }
                }
            }
            catch (Exception)
            {
                //RSTD: Exception
            }
            return list;
        }
        public List<HealthInfo> GetHealthInfos(long viewtypeid, string dummy)
        {
            List<HealthInfo> list = null;
            try
            {
                var cmd = db.GetStoredProcCommand("UC_X_HealthMonitorView_GetViewData");
                db.AddInParameter(cmd, "@ViewID", DbType.Int64, viewtypeid);

                list = new List<HealthInfo>();

                using (var reader = db.ExecuteReader(cmd))
                {
                    while (reader.Read())
                    {
                        var data = new HealthInfo();
                        ReadHealthInfo(reader, data);
                        list.Add(data);
                    }
                }
            }
            catch (Exception)
            {
                //RSTD: Exception
            }
            return list;
        }
        public List<TrendlineInfo> GetTrendlineInfos(long viewtypeid, long propertyid)
        {
            List<TrendlineInfo> list = null;
            DateTime minDateTime = DateTime.MaxValue;
            decimal baseY = GetHealthViewBaseLine();
            try
            {
                var cmd = db.GetStoredProcCommand("UC_X_HealthMonitorBaselineView_GetViewData");
                db.AddInParameter(cmd, "@healthMonitorTrendlineView", DbType.Int64, viewtypeid);
                db.AddInParameter(cmd, "@PropertyID", DbType.Int64, propertyid);

                list = new List<TrendlineInfo>();

                using (var reader = db.ExecuteReader(cmd))
                {
                    while (reader.Read())
                    {
                        var data = new TrendlineInfo();
                        data.StatsDateTime = Convert.ToDateTime(reader["StatsDateTime"]);
                        data.Y = Convert.ToDecimal(reader["RoundTripTime"]);
                        data.BaseY = baseY;
                        if (data.StatsDateTime < minDateTime) minDateTime = data.StatsDateTime;
                        data.X = (data.StatsDateTime - minDateTime).TotalDays;
                        list.Add(data);
                    }
                }
            }
            catch (Exception)
            {
                //RSTD: Exception
            }
            return list;
        }
        public List<LookupInfo> GetHealthViewLookups()
        {
            List<LookupInfo> list = null;
            try
            {
                var cmd = db.GetStoredProcCommand("UC_X_HealthMonitorView_GET");

                list = new List<LookupInfo>();

                using (var reader = db.ExecuteReader(cmd))
                {
                    while (reader.Read())
                    {
                        var data = new LookupInfo();
                        data.ID = Convert.ToInt64(reader["ID"]);
                        data.Name = Convert.ToString(reader["ViewName"]);
                        list.Add(data);
                    }
                }
            }
            catch (Exception)
            {
                //RSTD: Exception
            }
            return list;
        }
        public List<LookupInfo> GetHealthViewTrendlineLookups()
        {
            List<LookupInfo> list = null;
            try
            {
                var cmd = db.GetStoredProcCommand("UC_X_HealthMonitorTrendlineView_GET");

                list = new List<LookupInfo>();

                using (var reader = db.ExecuteReader(cmd))
                {
                    while (reader.Read())
                    {
                        var data = new LookupInfo();
                        data.ID = Convert.ToInt64(reader["ID"]);
                        data.Name = Convert.ToString(reader["Name"]);
                        list.Add(data);
                    }
                }
            }
            catch (Exception)
            {
                //RSTD: Exception
            }
            return list;
        }
        public decimal GetHealthViewBaseLine()
        {
            decimal one = 100m;
            try
            {
                var cmd = db.GetStoredProcCommand("USP_UC_X_Config_Get");
                db.AddInParameter(cmd, "@ConfigCode", DbType.String, "ROUNDTRIP_BASELINE");

                using (var reader = db.ExecuteReader(cmd))
                {
                    if (reader.Read())
                    {
                        one = Convert.ToDecimal(reader["ConfigValue1"]);
                    }
                }
            }
            catch (Exception)
            {
                //RSTD: Exception
            }
            return one;
        }
        public int GetHealthViewRefreshTime()
        {
            int one = 1000;
            try
            {
                var cmd = db.GetStoredProcCommand("USP_UC_X_Config_Get");
                db.AddInParameter(cmd, "@ConfigCode", DbType.String, "SYSTEM_HEALTH_MONITOR_REFRESH");

                using (var reader = db.ExecuteReader(cmd))
                {
                    if (reader.Read())
                    {
                        one = Convert.ToInt32(reader["ConfigValue1"]);
                    }
                }
            }
            catch (Exception)
            {
                //RSTD: Exception
            }
            return one;
        }
        private void ReadHealthInfo(IDataReader reader, HealthInfo data)
        {
            SafeData sd = new SafeData();
            data.PropertyName = sd.SafeString(reader["PropertyName"]);
            data.PropertyID = sd.SafeInt(reader["PropertyID"], 0);
            data.LastRoundTrip = sd.SafeInt(reader["LastRoundTrip"], 0);
            data.LastRoundTripIsLess = sd.SafeBool(reader["LastRoundTripIsLess"], false);
            data.LastRoundTripTimeStamp = Convert.ToDateTime(reader["LastRoundTripTimeStamp"]);
            data.UpStatus = sd.SafeBool(reader["UpStatus"], false);
        }
        private void ReadServiceInfo(IDataReader reader, ServiceInfo data)
        {
            SafeData sd = new SafeData();
            data.Server = sd.SafeString(reader["ServerName"]);
            data.Service = sd.SafeString(reader["ServiceName"]);
            data.MinThread = sd.SafeInt(reader["MinThread"], 0);
            data.MaxThread = sd.SafeInt(reader["MaxThread"], 0);
            data.LastRoundTrip = sd.SafeInt(reader["LastRoundTrip"], 0);
            data.LastCommunication = Convert.ToDateTime(reader["LastCommunication"]);
            data.UpStatus = sd.SafeBool(reader["UpStatus"], false);
        }


    }
}

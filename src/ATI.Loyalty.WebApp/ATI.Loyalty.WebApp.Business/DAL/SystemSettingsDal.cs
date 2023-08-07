using Ati.Buckets.Models.BO.BucketStore;
using BUSINESS.Config;
using BUSINESS.DAL.Interface;
using Serilog;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace BUSINESS.DAL
{
	public class SystemSettingsDal : ISystemSettingsDal
	{
		private readonly ILogger _logger;

		public SystemSettingsDal(ILogger logger)
		{
			_logger = logger;
		}

		public IList<SystemSettings> GetSystemSettings(string key = null)
		{
			var systemSettings = CacheHelper.CacheManager.Get<IList<SystemSettings>>("SystemSettings");
			if (systemSettings != null)
			{
				return systemSettings;
			}

			systemSettings = new List<SystemSettings>();
			IDataReader reader = null;
			_logger.Information("GetSystemSettings executing...");

			using (SqlConnection connection = new SqlConnection(ConnectionString.LoyaltyConnectionString))
			{
				using (SqlCommand sqlCommand = new SqlCommand { CommandText = "dbo.usp_SystemSettings_sel", CommandType = CommandType.StoredProcedure, Connection = connection })
				{
					sqlCommand.Parameters.Add(new SqlParameter
					{
						ParameterName = "@SettingKey",
						DbType = DbType.String,
						Direction = ParameterDirection.Input,
						Value = (key == null) ? (object)DBNull.Value : key
					});

					if (sqlCommand.Connection.State != ConnectionState.Open)
					{
						sqlCommand.Connection.Open();
					}
					reader = sqlCommand.ExecuteReader();

					using (reader)
					{
						while (reader.Read())
						{
							SystemSettings systemSetting = new SystemSettings();
							systemSetting.SettingKey = (reader["SettingKey"] == DBNull.Value) ? string.Empty : Convert.ToString(reader["SettingKey"]);
							systemSetting.Value = (reader["Value"] == DBNull.Value) ? string.Empty : Convert.ToString(reader["Value"]);
							systemSettings.Add(systemSetting);
						}
					}
				}
			}

			CacheHelper.CacheManager.Set<IList<SystemSettings>>("SystemSettings", systemSettings);

			return systemSettings;
		}
	}
}
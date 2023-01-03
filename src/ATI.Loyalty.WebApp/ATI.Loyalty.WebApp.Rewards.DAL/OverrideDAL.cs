using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Rewards.DAL.Interfaces;
using ATI.Loyalty.Rewards.DAL.Utilities;
using ATI.Loyalty.Rewards.Data;
using ATI.Loyalty.WebApp.Entity;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Transactions;


namespace ATI.Loyalty.Rewards.DAL
{
    /// <summary>
    /// IOverride DAL
    /// </summary>
    /// <seealso cref="ATI.Loyalty.Rewards.DAL.Interfaces.IOverrideDAL" />
    public class OverrideDAL : IOverrideDAL
	{
		#region Private Variables
		private Database _db;
		private LogDAL _logger = null;

		// PROCS NAME
		private const string USP_UC_X_OVERRIDE_REASON_MRG = "dbo.usp_UCXOverrideReason_mrg";
		private const string  USP_UC_X_OVERRIDEREASON_SEL= "usp_UCXOverrideReason_sel";
		private const string USP_UC_X_OVERRIDETYPE_GET = "usp_UC_X_OverrideType_Get";
		private const string USP_UC_X_OVERRIDETYPE_UPDATE = "dbo.usp_UC_X_OverrideType_Update";
		#endregion

		#region Constructor
		/// <summary>
		/// Initializes a new instance of the <see cref="OverrideDAL"/> class.
		/// </summary>
		public OverrideDAL()
		{
			DatabaseProviderFactory factory = new DatabaseProviderFactory();
			_db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
			_logger = new LogDAL();
		}

		public long AddOrUpdateOverrideTypeReason(List<OverrideReasonDetail> overrideReasonDetails, long userId, long menuId)
		{
			long result = 0;
			try
			{
				using (TransactionScope scope = new TransactionScope())
				{
					using (DbCommand dbCommand = _db.GetStoredProcCommand(USP_UC_X_OVERRIDE_REASON_MRG))
					{
						PopulateOverrideReasonCommand(overrideReasonDetails, dbCommand);
						_db.AddInParameter(dbCommand, "@UserID", DbType.Int64, userId);
						_db.AddInParameter(dbCommand, "@MenuID", DbType.Int64, menuId);
						result = _db.ExecuteNonQuery(dbCommand);
						scope.Complete();
						return result;
					}
				}
			}
			catch (Exception ex)
			{
				_logger.InsertLog("PrizeRedemptionDAL", "UpdateFulFilledStatus", ex);
				throw;
			}
		}

		public List<OverrideReasonDetail> GetOverrideReasonList(long OverrideTypeID)
		{
			List<OverrideReasonDetail> list = new List<OverrideReasonDetail>();

			DbCommand dbCommand = _db.GetStoredProcCommand(USP_UC_X_OVERRIDEREASON_SEL);
			_db.AddInParameter(dbCommand, "@OverrideTypeId", DbType.Int64, OverrideTypeID);

			try
			{
				var reader = _db.ExecuteReader(dbCommand);

				while (reader.Read())
				{
					var data = new OverrideReasonDetail();
					data.OverrideTypeId = reader.GetInt64(reader.GetOrdinal("OverrideTypeId"));
					data.ID = reader.GetInt64(reader.GetOrdinal("ID"));
					data.OverrideReason = SafeDataUtil.SafeString(reader["OverrideReason"]);
					data.Active = SafeDataUtil.SafeBool(reader["Active"]);
					data.SortOrder = SafeDataUtil.SafeInt(reader["SortOrder"]);					
					list.Add(data);
				}
				reader.Close();
			}
			catch (Exception ex)
			{
				_logger.InsertLog("OverrideDAL", "GetUC_X_OverrideTypeList", ex);
			}

			return list;
		}
		#endregion

		#region IOverrideDAL Methods
		/// <summary>
		/// Gets the uc x override type list.
		/// </summary>
		/// <param name="OverrideTypeID">The override type identifier.</param>
		/// <returns></returns>
		public List<UC_X_OverrideType> GetUC_X_OverrideTypeList(long? OverrideTypeID)
		{
			List<UC_X_OverrideType> list = new List<UC_X_OverrideType>();

			DbCommand dbCommand = _db.GetStoredProcCommand(USP_UC_X_OVERRIDETYPE_GET);
			if (OverrideTypeID != null) _db.AddInParameter(dbCommand, "@OverrideTypeID", DbType.Int64, OverrideTypeID);

			try
			{
				var reader = _db.ExecuteReader(dbCommand);

				while (reader.Read())
				{
					var data = new UC_X_OverrideType();
					data.OverrideTypeId = reader.GetInt64(reader.GetOrdinal("OverrideTypeId"));
					data.OverrideType = SafeDataUtil.SafeString(reader["OverrideType"]);
					data.OverrideTypeDesc = SafeDataUtil.SafeString(reader["OverrideTypeDesc"]);
					data.UpdatedBy = SafeDataUtil.SafeString(reader["UpdatedBy"]);
					data.RequirePassword = SafeDataUtil.SafeBool(reader["RequirePassword"]);
					data.RequireComment = SafeDataUtil.SafeBool(reader["RequireComment"]);
					data.RequireReason = SafeDataUtil.SafeBool(reader["RequireReason"]);
					data.ShowPassword = SafeDataUtil.SafeBool(reader["ShowPassword"]);
					data.ShowComment = SafeDataUtil.SafeBool(reader["ShowComment"]);
					data.ShowReason = SafeDataUtil.SafeBool(reader["ShowReason"]);
					data.Active = SafeDataUtil.SafeBool(reader["Active"]);
					data.ShowPlayerPIN = SafeDataUtil.SafeBool(reader["ShowPlayerPIN"]);
					data.RequirePlayerPIN = SafeDataUtil.SafeBool(reader["RequirePlayerPIN"]);
					data.IsVisibleSecondaryUserAuthorization = SafeDataUtil.SafeBool(reader["IsVisibleSecondaryUserAuthorization"]);
					data.IsActiveSecondaryUserAuthorization = SafeDataUtil.SafeBool(reader["IsActiveSecondaryUserAuthorization"]);
					list.Add(data);
				}

				reader.Close();
			}
			catch (Exception ex)
			{
				_logger.InsertLog("OverrideDAL", "GetUC_X_OverrideTypeList", ex);
			}

			return list;
		}

		/// <summary>
		/// Updates the type of the uc x override.
		/// </summary>
		/// <param name="OverrideTypeId">The override type identifier.</param>
		/// <param name="UpdatedBy">The updated by.</param>
		/// <param name="Active">The active.</param>
		/// <param name="OverrideType">Type of the override.</param>
		/// <param name="OverrideTypeDesc">The override type desc.</param>
		/// <param name="ShowPassword">The show password.</param>
		/// <param name="RequirePassword">The require password.</param>
		/// <param name="ShowReason">The show reason.</param>
		/// <param name="RequireReason">The require reason.</param>
		/// <param name="ShowComment">The show comment.</param>
		/// <param name="RequireComment">The require comment.</param>
		/// <param name="ShowPlayerPIN">The show player pin.</param>
		/// <param name="RequirePlayerPIN">The require player pin.</param>
		/// <returns></returns>
		public long UpdateUC_X_OverrideType(long OverrideTypeId, string UpdatedBy = null, bool? Active = null, string OverrideType = null,
			string OverrideTypeDesc = null, bool? ShowPassword = null, bool? RequirePassword = null, bool? ShowReason = null,
			bool? RequireReason = null, bool? ShowComment = null, bool? RequireComment = null, bool? ShowPlayerPIN = null, bool? RequirePlayerPIN = null, bool? IsActiveSecondaryUserAuthorization = null)
		{
			long savedID = 0;

			DbCommand dbCommand = _db.GetStoredProcCommand(USP_UC_X_OVERRIDETYPE_UPDATE);
			_db.AddInParameter(dbCommand, "OverrideTypeId", DbType.Int64, OverrideTypeId);
			_db.AddInParameter(dbCommand, "UpdatedBy", DbType.AnsiString, UpdatedBy);
			_db.AddInParameter(dbCommand, "Active", DbType.Boolean, Active);
			_db.AddInParameter(dbCommand, "OverrideType", DbType.AnsiString, OverrideType);
			_db.AddInParameter(dbCommand, "OverrideTypeDesc", DbType.AnsiString, OverrideTypeDesc);
			_db.AddInParameter(dbCommand, "ShowPassword", DbType.Boolean, ShowPassword);
			_db.AddInParameter(dbCommand, "RequirePassword", DbType.Boolean, RequirePassword);
			_db.AddInParameter(dbCommand, "ShowReason", DbType.Boolean, ShowReason);
			_db.AddInParameter(dbCommand, "RequireReason", DbType.Boolean, RequireReason);
			_db.AddInParameter(dbCommand, "ShowComment", DbType.Boolean, ShowComment);
			_db.AddInParameter(dbCommand, "RequireComment", DbType.Boolean, RequireComment);
			_db.AddInParameter(dbCommand, "ShowPlayerPIN", DbType.Boolean, ShowPlayerPIN);
			_db.AddInParameter(dbCommand, "RequirePlayerPIN", DbType.Boolean, RequirePlayerPIN);
			_db.AddInParameter(dbCommand, "IsActiveSecondaryUserAuthorization", DbType.Boolean, IsActiveSecondaryUserAuthorization);

			try
			{
				var reader = _db.ExecuteReader(dbCommand);

				while (reader.Read())
				{
					savedID = reader.GetInt64(reader.GetOrdinal("RESULT"));
				}

				reader.Close();
			}
			catch (Exception ex)
			{
				_logger.InsertLog("OverrideDAL", "UpdateUC_X_OverrideType", ex);
				savedID = 0;
			}

			return savedID;
		}


		private void PopulateOverrideReasonCommand(List<OverrideReasonDetail> overrideReasonDetails, System.Data.Common.DbCommand dbCommand)
		{
			Microsoft.Practices.EnterpriseLibrary.Data.Sql.SqlDatabase database = new Microsoft.Practices.EnterpriseLibrary.Data.Sql.SqlDatabase(_db.ConnectionString);
			database.AddInParameter(dbCommand, "@OverrideReasons", SqlDbType.Structured, CreateTVPOverrideReasons(overrideReasonDetails));
		}
		private DataTable CreateTVPOverrideReasons(List<OverrideReasonDetail> overrideReasonDetails)
		{

			DataTable dtoverrideReasonDetails = new DataTable();
			dtoverrideReasonDetails.Columns.Add("OverrideReasonID", typeof(long));
			dtoverrideReasonDetails.Columns.Add("OverrideTypeId", typeof(long));
			dtoverrideReasonDetails.Columns.Add("OverrideReason", typeof(string));
			dtoverrideReasonDetails.Columns.Add("Active", typeof(bool));
			dtoverrideReasonDetails.Columns.Add("SortOrder", typeof(short));
			

			foreach (var val in overrideReasonDetails)
			{
				DataRow dr = dtoverrideReasonDetails.NewRow();
				dr["OverrideReasonID"] = val.ID;
				dr["OverrideTypeId"] = val.OverrideTypeId;
				dr["OverrideReason"] = val.OverrideReason;
				dr["Active"] = val.Active;
				dr["SortOrder"] = val.SortOrder;				
				dtoverrideReasonDetails.Rows.Add(dr);
			}
			return dtoverrideReasonDetails;

		}
		#endregion
	}
}

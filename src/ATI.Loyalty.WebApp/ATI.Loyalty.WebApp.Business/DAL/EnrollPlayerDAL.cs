using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data.Common;
using HA.HALo.WebApp.Entity;
using HA.HALo.WebApp.Utitlity;
using ATI.Loyalty.Common.Shared;

namespace HA.HALo.WebApp.Business
{
	public class EnrollPlayerDAL
	{
		#region Get Calls

		public static string GetNextUniveralPlayerID()
		{
			DataSet ds = new DataSet();
			DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
			DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_GetNextUniveralPlayerID");

			try
			{
				ds = db.ExecuteDataSet(dbCommand);
				if (ds.Tables[0].Rows.Count > 0)
				{
					return ds.Tables[0].Rows[0][0].ToString();
				}
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog("GetNextUniveralPlayerID", "EnrollPlayerDAL", ex.Message);
			}

			return "";
		}

		public static List<Suffix> GetSuffixList(long propertyId)
		{
			List<Suffix> objSuffixList = new List<Suffix>();
			DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
			DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_Suffix_GetAll");

			db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, propertyId);
			db.AddInParameter(dbCommand, "@Active", DbType.Boolean, true);
			try
			{
				using (IDataReader dataReader = db.ExecuteReader(dbCommand))
				{
					objSuffixList = ReadSuffixInfo(dataReader);
				}
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog("GetSuffixList", "EnrollPlayerDAL", ex.Message);
			}

			return objSuffixList;
		}

		public static List<TypeInfo> GetProperty(string strIds)
		{
			List<TypeInfo> lstProperty = new List<TypeInfo>();
			DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
			DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_Property_Get");
			db.AddInParameter(dbCommand, "@Global", DbType.Boolean, false);
			db.AddInParameter(dbCommand, "@PropertyList", DbType.AnsiString, strIds);

			try
			{
				using (IDataReader dataReader = db.ExecuteReader(dbCommand))
				{
					lstProperty = ReadProperty(dataReader);
				}
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog("GetProperty", "CompDAL", ex.Message);
			}

			return lstProperty;
		}

		private static List<TypeInfo> ReadProperty(IDataReader dataReader)
		{
			List<TypeInfo> lstProperty = new List<TypeInfo>();
			try
			{
				if (dataReader != null)
				{
					while (dataReader.Read())
					{
						TypeInfo objTypeInfo = new TypeInfo();
						objTypeInfo.TypeID = DataParser.GetSafeLong(dataReader, "PropertyID", 0);
						objTypeInfo.TypeName = DataParser.GetSafeString(dataReader, "PropertyName", string.Empty);
						objTypeInfo.TypeDesc = DataParser.GetSafeString(dataReader, "PropertyDesc", string.Empty);
						lstProperty.Add(objTypeInfo);
					}
				}
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog("ReadProperty", "CompDAL", ex.Message);
			}
			return lstProperty;
		}

		public static DataSet GetTitleList(long propertyId)
		{
			DataSet dsSysnc = new DataSet();
			DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
			DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_Title_Get");

			db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, propertyId);
			try
			{
				dsSysnc = db.ExecuteDataSet(dbCommand);
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog("GetTitleList", "PlayerDAL", ex.Message);
			}

			return dsSysnc;
		}

		public static DataSet GetStateCodeList(long? countryCodeId = null)
		{
			DataSet dsSysnc = new DataSet();
			DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
			DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_StateCode_GetAll");
			db.AddInParameter(dbCommand, "@Active", DbType.Boolean, true);
			db.AddInParameter(dbCommand, "@CountryCodeId", DbType.Int64, countryCodeId);
			try
			{
				dsSysnc = db.ExecuteDataSet(dbCommand);
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog("GetStateCodeList", "PlayerDAL", ex.Message);
			}

			return dsSysnc;
		}

		public static DataSet GetPhoneTypeList(long propertyId)
		{
			DataSet dsSysnc = new DataSet();
			DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
			DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_PhoneType_GetAll");
			db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, propertyId);
			try
			{
				dsSysnc = db.ExecuteDataSet(dbCommand);
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog("GetPhoneTypeList", "PlayerDAL", ex.Message);
			}

			return dsSysnc;
		}

		public static DataSet GetEmailTypeList(long propertyId)
		{
			DataSet dsSysnc = new DataSet();
			DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
			DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_EmailType_GetAll");
			db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, propertyId);
			try
			{
				dsSysnc = db.ExecuteDataSet(dbCommand);
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog("GetEmailTypeList", "PlayerDAL", ex.Message);
			}

			return dsSysnc;
		}

		public static DataSet GetIdentificationTypeList(long propertyId)
		{
			DataSet dsSysnc = new DataSet();
			DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
			DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_IdentificationType_GetAll");
			db.AddInParameter(dbCommand, "@Active", DbType.Boolean, true);
			db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, propertyId);
			try
			{
				dsSysnc = db.ExecuteDataSet(dbCommand);
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog("GetIdentificationTypeList", "PlayerDAL", ex.Message);
			}

			return dsSysnc;
		}

		public static DataSet GetOptInTypeList()
		{
			DataSet dsSysnc = new DataSet();
			DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
			DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_OptinType_GetAll");
			try
			{
				dsSysnc = db.ExecuteDataSet(dbCommand);
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog("GetOptInTypeList", "PlayerDAL", ex.Message);
			}

			return dsSysnc;
		}

		public static DataSet GetTierList()
		{
			DataSet dsSysnc = new DataSet();
			DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
			DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_Tier_GetAll");
			db.AddInParameter(dbCommand, "@Active", DbType.Boolean, true);
			try
			{
				dsSysnc = db.ExecuteDataSet(dbCommand);
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog("GetOptInTypeList", "PlayerDAL", ex.Message);
			}

			return dsSysnc;
		}

		private static List<Suffix> ReadSuffixInfo(IDataReader dataReader)
		{
			List<Suffix> lstSuffix = new List<Suffix>();
			try
			{
				if (dataReader != null)
				{
					while (dataReader.Read())
					{
						Suffix objSuffix = new Suffix();
						objSuffix.SuffixID = DataParser.GetSafeLong(dataReader, "SuffixID", 0);
						objSuffix.PropertyID = DataParser.GetSafeLong(dataReader, "PropertyID", 0);
						objSuffix.SuffixMasterID = DataParser.GetSafeLong(dataReader, "SuffixMasterID", 0);
						objSuffix.SuffixName = DataParser.GetSafeString(dataReader, "Suffix", string.Empty);
						objSuffix.SuffixDesc = DataParser.GetSafeString(dataReader, "SuffixDesc", string.Empty);
						objSuffix.Active = DataParser.GetSafeBool(dataReader, "Active", false);
						objSuffix.CreatedBy = DataParser.GetSafeString(dataReader, "CreatedBy", string.Empty);
						objSuffix.CreatedDate = DataParser.GetSafeDateTime(dataReader, "CreatedDate", DateTime.Now);
						objSuffix.UpdatedBy = DataParser.GetSafeString(dataReader, "UpdatedBy", string.Empty);
						objSuffix.UpdatedDate = DataParser.GetSafeDateTime(dataReader, "UpdatedDate", DateTime.Now);
						lstSuffix.Add(objSuffix);
					}
				}
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog("ReadSuffixMasterInfo", "EnrollPlayerDAL", ex.Message);
			}
			return lstSuffix;
		}

		#endregion Get Calls

		#region Staging Insert

		public static long PlayerTierInsUpd(PlayerTier tier)
		{
			long tierId = 0;
			DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
			DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_ST_Tier_InsUpd");
			db.AddInParameter(dbCommand, "@ID", DbType.Int64, tier.ID);
			db.AddInParameter(dbCommand, "@State", DbType.String, tier.Status);
			db.AddInParameter(dbCommand, "@Source", DbType.String, tier.Source);
			db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, tier.PlayerId);
			db.AddInParameter(dbCommand, "@TierID", DbType.Int64, tier.TierID);
			db.AddInParameter(dbCommand, "@EarnedDate", DbType.DateTime, tier.EarnedDate);
			if (tier.ExpirationDate != DateTime.MinValue)
			{
				db.AddInParameter(dbCommand, "@ExpirationDate", DbType.DateTime, tier.ExpirationDate);
			}
			db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, tier.CreatedBy);
			db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, tier.CreatedDate);
			try
			{
				tierId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog("PlayerTierInsUpd", "EnrollPlayerDAL", ex.Message);
			}
			return tierId;
		}

		public static long PlayerPinInsUpd(EnrollPlayerPin pin)
		{
			long pinId = 0;
			DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
			DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_ST_PlayerPin_InsUpd");
			db.AddInParameter(dbCommand, "@ID", DbType.Int64, pin.ID);
			db.AddInParameter(dbCommand, "@State", DbType.String, pin.Status);
			db.AddInParameter(dbCommand, "@Source", DbType.String, pin.Source);
			db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, pin.PlayerId);
			db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, pin.PropertyID);
			db.AddInParameter(dbCommand, "@PlayerPin", DbType.String, pin.PlayerPIN);
			db.AddInParameter(dbCommand, "@PinActive", DbType.Boolean, pin.PINActive);
			db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, pin.CreatedBy);
			db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, pin.CreatedDate);
			try
			{
				pinId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog("PlayerPinInsUpd", "EnrollPlayerDAL", ex.Message);
			}
			return pinId;
		}

		public static long PlayerDiscreetInsUpd(PlayerInfo playerInfo)
		{
			long discId = 0;
			DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
			DbCommand dbCommand;
			if (playerInfo.IsDiscreet)
			{
				dbCommand = db.GetStoredProcCommand("usp_UC_ST_Discreet_InsUpd");
				db.AddInParameter(dbCommand, "@State", DbType.String, playerInfo.Status);
				db.AddInParameter(dbCommand, "@Source", DbType.String, playerInfo.Source);
				db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerInfo.PlayerId);
				db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, playerInfo.CreatedBy);
				db.AddInParameter(dbCommand, "@DateAdded", DbType.DateTime, playerInfo.CreatedDate);
			}
			else
			{
				dbCommand = db.GetStoredProcCommand("usp_UC_PL_Discreet_Delete");
				db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerInfo.PlayerId);
			}
			try
			{
				discId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog("PlayerDiscreetInsUpd", "EnrollPlayerDAL", ex.Message);
			}
			return discId;
		}

		public static long PlayerLanguageInsUpd(PlayerLanguage language)
		{
			long languageId = 0;
			DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
			DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_ST_Language_InsUpd");
			db.AddInParameter(dbCommand, "@ID", DbType.Int64, language.ID);
			db.AddInParameter(dbCommand, "@State", DbType.String, language.Status);
			db.AddInParameter(dbCommand, "@Source", DbType.String, language.Source);
			db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, language.PlayerId);
			db.AddInParameter(dbCommand, "@LanguageID", DbType.Int64, language.LanguageId);
			db.AddInParameter(dbCommand, "@MultipleLanguageID", DbType.AnsiString, language.MultipleLanguageId);
			db.AddInParameter(dbCommand, "@Active", DbType.Boolean, language.Active);
			db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, language.CreatedBy);
			db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, language.CreatedDate);
			try
			{
				languageId = Convert.ToInt64(db.ExecuteScalar(dbCommand));
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog("PlayerLanguageInsUpd", "EnrollPlayerDAL", ex.Message);
			}
			return languageId;
		}

		public static long PlayerLinkInsUpd(PlayerLink playerLink)
		{
			long Id = 0;
			DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
			DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_ST_PlayerLink_InsUpd");
			db.AddInParameter(dbCommand, "@ID", DbType.Int64, playerLink.ID);
			db.AddInParameter(dbCommand, "@State", DbType.String, playerLink.Status);
			db.AddInParameter(dbCommand, "@Source", DbType.String, playerLink.Source);
			db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerLink.PlayerID);
			db.AddInParameter(dbCommand, "@LinkedPlayerID", DbType.Int64, playerLink.LinkedPlayerID);
			db.AddInParameter(dbCommand, "@LinkTypeID", DbType.Int64, playerLink.LinkTypeID);
			db.AddInParameter(dbCommand, "@Active", DbType.Boolean, playerLink.Active);
			db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, playerLink.CreatedBy);
			db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, playerLink.CreatedDate);
			try
			{
				Id = Convert.ToInt64(db.ExecuteScalar(dbCommand));
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog("PlayerLinkInsUpd", "EnrollPlayerDAL", ex.Message);
			}
			return Id;
		}

		public static long PlayerPhysicalDesInsUpd(PlayerPhysicalDesc playerPhysical)
		{
			long Id = 0;
			DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
			DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_ST_PlayerPhysicalDesc_InsUpd");
			db.AddInParameter(dbCommand, "@ID", DbType.Int64, playerPhysical.ID);
			db.AddInParameter(dbCommand, "@State", DbType.AnsiString, playerPhysical.Status);
			db.AddInParameter(dbCommand, "@Source", DbType.AnsiString, playerPhysical.Source);
			db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerPhysical.PlayerID);
			db.AddInParameter(dbCommand, "@GenderType", DbType.AnsiString, playerPhysical.GenderType);
			db.AddInParameter(dbCommand, "@CreatedBy", DbType.AnsiString, playerPhysical.CreatedBy);
			db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, playerPhysical.CreatedDate);
			try
			{
				Id = Convert.ToInt64(db.ExecuteScalar(dbCommand));
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog("PlayerPhysicalDesInsUpd", "EnrollPlayerDAL", ex.Message);
			}
			return Id;
		}

		#endregion Staging Insert

		#region Insert

		/// <summary>
		/// Adds the player dominant property.
		/// </summary>
		/// <param name="PlayerID">The player identifier.</param>
		/// <param name="DominantProperty">The dominant property.</param>
		/// <param name="CreatedBy">The created by.</param>
		/// <param name="CreatedDate">The created date.</param>
		/// <param name="UpdatedBy">The updated by.</param>
		/// <param name="UpdatedDate">The updated date.</param>
		/// <returns></returns>
		public long AddPlayerDominantProperty(long? PlayerID = null, long? DominantProperty = null, string CreatedBy = null, DateTime? CreatedDate = null, string UpdatedBy = null, DateTime? UpdatedDate = null)
		{
			long domPropID = 0;
			DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
			DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_UC_PL_DomProp_Insert");
			db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, PlayerID);
			db.AddInParameter(dbCommand, "@DominantProperty", DbType.Int64, DominantProperty);
			db.AddInParameter(dbCommand, "@CreatedBy", DbType.AnsiString, CreatedBy);
			db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, CreatedDate);
			db.AddInParameter(dbCommand, "@UpdatedBy", DbType.AnsiString, UpdatedBy);
			db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, UpdatedDate);
			try
			{
				domPropID = Convert.ToInt64(db.ExecuteScalar(dbCommand));
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog("AddDominantProperty", "EnrollPlayerDAL", ex.Message); ;
			}
			return domPropID;
		}

		#endregion Insert

		#region Insert

		public static bool IsTypeAllowed(long playerId, long editId, long tabTypeId, string tabName, bool isStaging)
		{
			bool isValid = false;
			DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
			DbCommand dbCommand = db.GetStoredProcCommand("usp_pl_InformationValidateIdTypes");
			db.AddInParameter(dbCommand, "@PlayerId", DbType.Int64, playerId);
			db.AddInParameter(dbCommand, "@EditId", DbType.Int64, editId);
			db.AddInParameter(dbCommand, "@TabTypeId", DbType.Int64, tabTypeId);
			db.AddInParameter(dbCommand, "@TabName", DbType.String, tabName);
			db.AddInParameter(dbCommand, "@IsStaging", DbType.Boolean, isStaging);
			try
			{
				isValid = Convert.ToBoolean(db.ExecuteScalar(dbCommand));
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog("IsTypeAllowed", "EnrollPlayerDAL", ex.Message);
			}
			return isValid;
		}

		#endregion Insert

		#region Check Is Primary Exist

		public static bool IsPrimaryExist(long playerId, long editId, string tabName, bool isStaging)
		{
			bool isValid = false;
			DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
			DbCommand dbCommand = db.GetStoredProcCommand("usp_pl_IsPrimaryExist");
			db.AddInParameter(dbCommand, "@PlayerId", DbType.Int64, playerId);
			db.AddInParameter(dbCommand, "@EditId", DbType.Int64, editId);
			db.AddInParameter(dbCommand, "@TabName", DbType.String, tabName);
			db.AddInParameter(dbCommand, "@IsStaging", DbType.Boolean, isStaging);
			try
			{
				isValid = Convert.ToBoolean(db.ExecuteScalar(dbCommand));
			}
			catch (Exception ex)
			{
				ErrorLoggerDAL.ErrorLog("IsPrimaryExist", "EnrollPlayerDAL", ex.Message);
			}
			return isValid;
		}

		#endregion Check Is Primary Exist
	}
}
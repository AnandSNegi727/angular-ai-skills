using GiftPointsRedemptionClient.Common;
using GiftPointsRedemptionClient.Entities;
using GiftPointsRedemptionClient.Logging;
using ATI.Loyalty.Common.Authentication;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GlobalConstants= ATI.Loyalty.Common.Shared.GlobalConstants;

namespace GiftPointsRedemptionClient.DAL
{
    public class PlayerPinDAL
    {
        static readonly Database db = InitializeDatabase();
        private static Database InitializeDatabase()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            return factory.Create(GlobalConstants.OasisLoyaltyDB);
        }
        public static List<TypeInfo> GetType(string str_TransactionType)
        {
            List<TypeInfo> lstTypeInfo = new List<TypeInfo>();
          
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_InboundTransactionType_GetAll");
            if (str_TransactionType != "")
                db.AddInParameter(dbCommand, "@TransactionType", DbType.String, str_TransactionType);
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    lstTypeInfo = ReadTransactionTypeInfo(dataReader);
                }
            }
            catch (Exception ex)
            {
                LoggingManager.LogEvent(LogLevel.Error, ex.ToString());
            }

            return lstTypeInfo;
        }

        private static List<TypeInfo> ReadTransactionTypeInfo(IDataReader dataReader)
        {
            List<TypeInfo> lstTypeInfo = new List<TypeInfo>();
            try
            {
                if (dataReader != null)
                {
                    while (dataReader.Read())
                    {
                        TypeInfo objTypeInfo = new TypeInfo();
                        objTypeInfo.TypeName = DataParser.GetSafeString(dataReader, "TransactionType", string.Empty);
                        objTypeInfo.Value = DataParser.GetSafeInt(dataReader, "Priority", 0);
                        lstTypeInfo.Add(objTypeInfo);
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.LogEvent(LogLevel.Error, ex.ToString());
            }
            return lstTypeInfo;
        }

        public static List<TypeInfo> GetUniversePropCode(bool IsUniverse)
        {
            List<TypeInfo> lstTypeInfo = new List<TypeInfo>();          
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_Host_GetAll");
            db.AddInParameter(dbCommand, "@IsUniverse", DbType.Boolean, IsUniverse);
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    lstTypeInfo = ReadUniversePropCode(dataReader);
                }
            }
            catch (Exception ex)
            {
                LoggingManager.LogEvent(LogLevel.Error, ex.ToString());
            }

            return lstTypeInfo;
        }


        private static List<TypeInfo> ReadUniversePropCode(IDataReader dataReader)
        {
            List<TypeInfo> lstTypeInfo = new List<TypeInfo>();
            try
            {
                if (dataReader != null)
                {
                    while (dataReader.Read())
                    {
                        TypeInfo objTypeInfo = new TypeInfo();
                        objTypeInfo.TypeName = DataParser.GetSafeString(dataReader, "HostName", string.Empty);
                        objTypeInfo.ln_Value = DataParser.GetSafeLong(dataReader, "PropertyID", 0);
                        lstTypeInfo.Add(objTypeInfo);
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.LogEvent(LogLevel.Error, ex.ToString());
            }
            return lstTypeInfo;
        }
        public static DataSet GetPropertyByPropID(long lnPropId)
        {
            DataSet dsProperty = new DataSet();           
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_Property_GetByKey");
            if (lnPropId != 0)
            {
                db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, lnPropId);
            }

            try
            {
                dsProperty = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                LoggingManager.LogEvent(LogLevel.Error, ex.ToString());
            }

            return dsProperty;

        }

        public static DataSet TransactionInsert(long ln_MessageID, long ln_PropertyID, long ln_PlayerID,
          int int_PlayerMod, string str_MessageVersion, string str_TransactionType,
          string str_CreatedBy, string str_UniversalPlayerID, string str_PropertyCode, int int_Priority)
        {
            DataSet ds = new DataSet();           
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_ST_Transaction_Insert");
            if (ln_MessageID != 0)
                db.AddInParameter(dbCommand, "@MessageID", DbType.Int64, ln_MessageID);
            if (ln_PropertyID != 0)
                db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, ln_PropertyID);
            if (ln_PlayerID != 0)
                db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, ln_PlayerID);
            db.AddInParameter(dbCommand, "@PlayerMod", DbType.Int32, int_PlayerMod);

            db.AddInParameter(dbCommand, "@TransactionDateTime", DbType.DateTime, DateTime.Now);
            db.AddInParameter(dbCommand, "@GameDateTime", DbType.DateTime, DateTime.Now);
            if (str_MessageVersion != "")
                db.AddInParameter(dbCommand, "@MessageVersion", DbType.String, str_MessageVersion);
            if (str_TransactionType != "")
                db.AddInParameter(dbCommand, "@TransactionType", DbType.String, str_TransactionType);
            if (str_CreatedBy != "")
                db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, str_CreatedBy);
            db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, DateTime.Now);
            if (str_UniversalPlayerID != "")
                db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.String, str_UniversalPlayerID);
            if (str_PropertyCode != "")
                db.AddInParameter(dbCommand, "@PropertyCode", DbType.String, str_PropertyCode);
            db.AddInParameter(dbCommand, "@Priority", DbType.Int32, int_Priority);
            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                LoggingManager.LogEvent(LogLevel.Error, ex.ToString());
            }
            return ds;
        }

        public static void UpdateBadPinCount(long pinID, string universalPlayerID, string updatedBy, int badPinCount, long propertyID, string source, string userID)
        {
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.usp_BadPinValidate_upd");

            try
            {
                db.AddInParameter(dbCommand, "@PlayerPINID", DbType.Int64, pinID);
                db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.String, universalPlayerID);
                db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, updatedBy);
                db.AddInParameter(dbCommand, "@BadPinCount", DbType.Int32, badPinCount);
                db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, propertyID);
                db.AddInParameter(dbCommand, "@Source", DbType.String, source);
                db.AddInParameter(dbCommand, "@UserID", DbType.String, userID);
                db.ExecuteScalar(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("UpdateBadPinCount", "GiftPointsRedemptionClient.PlayerDAL", ex.Message);
            }
        }
    }
}
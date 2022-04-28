using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data.Common;
using HA.HALo.WebApp.Entity;
using HA.HALo.WebApp.Utitlity;
namespace HA.HALo.WebApp.Business
{
    public class PlayerPinDAL
    {
        public static DataSet PlayerPINInsert(long ln_PlayerID, long ln_PropertyID, string str_PlayerPIN,
            bool bl_PINActive, DateTime dt_TransDateTime, string str_TransStation, string str_TransEmployee, DateTime dt_GamingDateTime,
            string str_CreatedBy, DateTime dt_CreatedDate, string str_UpdatedBy, DateTime dt_UpdatedDate)
        {
            DataSet ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_PlayerPIN_Insert");
            if (ln_PlayerID != 0)
                db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, ln_PlayerID);
            if (ln_PropertyID != 0)
                db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, ln_PropertyID);
            if (str_PlayerPIN != "")
                db.AddInParameter(dbCommand, "@PlayerPIN", DbType.String, str_PlayerPIN);

            db.AddInParameter(dbCommand, "@PINActive", DbType.Boolean, bl_PINActive);
            if (dt_TransDateTime != DateTime.MinValue)
                db.AddInParameter(dbCommand, "@TransDateTime", DbType.DateTime, dt_TransDateTime);
            if (str_TransStation != "")
                db.AddInParameter(dbCommand, "@TransStation", DbType.String, str_TransStation);
            if (str_TransEmployee != "")
                db.AddInParameter(dbCommand, "@TransEmployee", DbType.String, str_TransEmployee);
            if (dt_GamingDateTime != DateTime.MinValue)
                db.AddInParameter(dbCommand, "@GamingDateTime", DbType.DateTime, dt_GamingDateTime);
            if (str_CreatedBy != "")
                db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, str_CreatedBy);
            db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, DateTime.Now);
            if (str_UpdatedBy != "")
                db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, str_UpdatedBy);
            db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, DateTime.Now);
            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("PlayerPINInsert", "PlayerPinDAL", ex.Message);
            }
            return ds;
        }

        public static DataSet PlayerPINUpdate(long ln_PlayerPINID, long ln_PlayerID, long ln_PropertyID, string str_PlayerPIN,
            bool bl_PINActive, DateTime dt_TransDateTime, string str_TransStation, string str_TransEmployee, DateTime dt_GamingDateTime,
            string str_CreatedBy, DateTime dt_CreatedDate, string str_UpdatedBy, DateTime dt_UpdatedDate)
        {
            DataSet ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_PlayerPIN_Update");
            db.AddInParameter(dbCommand, "@PlayerPINID", DbType.Int64, ln_PlayerPINID);
            if (ln_PlayerID != 0)
                db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, ln_PlayerID);
            if (ln_PropertyID != 0)
                db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, ln_PropertyID);
            if (str_PlayerPIN != "")
                db.AddInParameter(dbCommand, "@PlayerPIN", DbType.String, str_PlayerPIN);

            db.AddInParameter(dbCommand, "@PINActive", DbType.Boolean, bl_PINActive);
            if (dt_TransDateTime != DateTime.MinValue)
                db.AddInParameter(dbCommand, "@TransDateTime", DbType.DateTime, dt_TransDateTime);
            if (str_TransStation != "")
                db.AddInParameter(dbCommand, "@TransStation", DbType.String, str_TransStation);
            if (str_TransEmployee != "")
                db.AddInParameter(dbCommand, "@TransEmployee", DbType.String, str_TransEmployee);
            if (dt_GamingDateTime != DateTime.MinValue)
                db.AddInParameter(dbCommand, "@GamingDateTime", DbType.DateTime, dt_GamingDateTime);
            if (str_CreatedBy != "")
                db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, str_CreatedBy);
            db.AddInParameter(dbCommand, "@CreatedDate", DbType.DateTime, DateTime.Now);
            if (str_UpdatedBy != "")
                db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, str_UpdatedBy);
            db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, DateTime.Now);
            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("PlayerPINUpdate", "PlayerPinDAL", ex.Message);
            }
            return ds;
        }

        public static List<PlayerPinInfo> PlayerPINGet(long ln_PlayerID)
        {
            List<PlayerPinInfo> lstPlayerPinInfo = new List<PlayerPinInfo>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_PlayerPIN_GetByKey");
            if (ln_PlayerID != 0)
                db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, ln_PlayerID);
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    lstPlayerPinInfo = ReadPlayerPinInfo(dataReader);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("PlayerPINGet", "PlayerPinDAL", ex.Message);
            }

            return lstPlayerPinInfo;
        }

        private static List<PlayerPinInfo> ReadPlayerPinInfo(IDataReader dataReader)
        {
            List<PlayerPinInfo> lstPlayerPinInfo = new List<PlayerPinInfo>();
            if (dataReader != null)
            {
                while (dataReader.Read())
                {
                    PlayerPinInfo objPlayerPinInfo = new PlayerPinInfo();
                    objPlayerPinInfo.PlayerPINID = DataParser.GetSafeLong(dataReader, "PlayerPINID", 0);
                    objPlayerPinInfo.PlayerID = DataParser.GetSafeLong(dataReader, "PlayerID", 0);
                    objPlayerPinInfo.PlayerPIN = DataParser.GetSafeString(dataReader, "PlayerPIN", string.Empty);
                    objPlayerPinInfo.PropertyID = DataParser.GetSafeLong(dataReader, "PropertyID", 0);
                    lstPlayerPinInfo.Add(objPlayerPinInfo);
                }
            }
            return lstPlayerPinInfo;
        }



        public static DataSet TransactionInsert(long ln_MessageID, long ln_PropertyID, long ln_PlayerID,
            int int_PlayerMod, string str_MessageVersion, string str_TransactionType,
            string str_CreatedBy, string str_UniversalPlayerID, string str_PropertyCode, int int_Priority)
        {
            DataSet ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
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
                ErrorLoggerDAL.ErrorLog("TransactionInsert", "PlayerPinDAL", ex.Message);
            }
            return ds;
        }

        public static DataSet TransactionControlInsert(long ln_TransactionID)
        {
            DataSet ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("usp_uc_st_transactioncontrol_insert");
            if (ln_TransactionID != 0)
                db.AddInParameter(dbCommand, "@TransactionID", DbType.Int64, ln_TransactionID);
            db.AddInParameter(dbCommand, "@RowStatus", DbType.String, "O");
            db.AddInParameter(dbCommand, "@TransactionDateTime", DbType.DateTime, DateTime.Now);
            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("TransactionControlInsert", "PlayerPinDAL", ex.Message);
            }
            return ds;
        }

        public static List<TypeInfo> GetType(string str_TransactionType)
        {
            List<TypeInfo> lstTypeInfo = new List<TypeInfo>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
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
                ErrorLoggerDAL.ErrorLog("GetType", "PlayerPinDAL", ex.Message);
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
                ErrorLoggerDAL.ErrorLog("ReadTransactionTypeInfo", "PlayerPinDAL", ex.Message);
            }
            return lstTypeInfo;
        }


        public static List<TypeInfo> GetUniversePropCode(bool IsUniverse)
        {
            List<TypeInfo> lstTypeInfo = new List<TypeInfo>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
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
                ErrorLoggerDAL.ErrorLog("GetType", "PlayerPinDAL", ex.Message);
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
                ErrorLoggerDAL.ErrorLog("ReadUniversePropCode", "PlayerPinDAL", ex.Message);
            }
            return lstTypeInfo;
        }


        public static DataSet ProcessPINCreateUpdate(string str_PlayerCode, string str_PropertyIDCode, 
            string str_PlayerPIN, string str_CreatedUpdatedBy)
        {
            DataSet ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_ProcessPINCreateUpdate");
            if (str_PlayerCode != "")
                db.AddInParameter(dbCommand, "@PlayerCode", DbType.String, str_PlayerCode);
            if (str_PropertyIDCode != "")
                db.AddInParameter(dbCommand, "@PropertyIDCode", DbType.String, str_PropertyIDCode);
            if (str_PlayerPIN != "")
                db.AddInParameter(dbCommand, "@PlayerPIN", DbType.String, str_PlayerPIN);
            db.AddInParameter(dbCommand, "@PINActive", DbType.Boolean, true);
            db.AddInParameter(dbCommand, "@TransDateTime", DbType.DateTime, DateTime.Now);
            db.AddInParameter(dbCommand, "@GamingDateTime", DbType.DateTime, DateTime.Now);

            if (str_CreatedUpdatedBy != "")
            {
                db.AddInParameter(dbCommand, "@CreatedUpdatedBy", DbType.String, str_CreatedUpdatedBy);
                db.AddInParameter(dbCommand, "@TransEmployee", DbType.String, str_CreatedUpdatedBy);
            }

            db.AddInParameter(dbCommand, "@StartDateTime", DbType.DateTime, DateTime.Now);
            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ProcessPINCreateUpdate", "PlayerPinDAL", ex.Message);
            }
            return ds;
        }

        public static DataSet ProcessPINCreateUpdateUniverse(string str_PlayerCode, string str_PropertyIDCode,
            string str_PlayerPIN, string str_CreatedUpdatedBy, long str_sourcePropertyID, string str_userId, string str_authorizerID)
        {
            DataSet ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_ProcessPINCreateUpdate_Universe");
            if (str_PlayerCode != "")
                db.AddInParameter(dbCommand, "@PlayerCode", DbType.String, str_PlayerCode);
            if (str_PropertyIDCode != "")
                db.AddInParameter(dbCommand, "@PropertyIDCode", DbType.String, str_PropertyIDCode);
            if (str_PlayerPIN != "")
                db.AddInParameter(dbCommand, "@PlayerPIN", DbType.String, str_PlayerPIN);
            db.AddInParameter(dbCommand, "@PINActive", DbType.Boolean, true);
            db.AddInParameter(dbCommand, "@TransDateTime", DbType.DateTime, DateTime.Now);
            db.AddInParameter(dbCommand, "@GamingDateTime", DbType.DateTime, DateTime.Now);

            if (str_CreatedUpdatedBy != "")
            {
                db.AddInParameter(dbCommand, "@CreatedUpdatedBy", DbType.String, str_CreatedUpdatedBy);
                db.AddInParameter(dbCommand, "@TransEmployee", DbType.String, str_CreatedUpdatedBy);
            }

            db.AddInParameter(dbCommand, "@StartDateTime", DbType.DateTime, DateTime.Now);
            db.AddInParameter(dbCommand, "@source", DbType.String, StaticGlobalValues._source);
            db.AddInParameter(dbCommand, "@sourcePropertyID", DbType.Int64, str_sourcePropertyID);
            db.AddInParameter(dbCommand, "@userId", DbType.String, str_userId);
            db.AddInParameter(dbCommand, "@authorizerID", DbType.String, str_authorizerID);
            db.AddInParameter(dbCommand, "@transactionDate", DbType.DateTime, DateTime.Now);
            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ProcessPINCreateUpdate", "PlayerPinDAL", ex.Message);
            }
            return ds;
        }

        public static void UpdateBadPinCount(long pinID, string universalPlayerID, string updatedBy, int badPinCount, long propertyID, string source, string userID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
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
                ErrorLoggerDAL.ErrorLog("UpdateBadPinCount", "PlayerPinDAL", ex.Message);
            }
        }

        public static bool ProcessPINRepeatValidate(long playerID, string playerPIN)
        {
            bool isPlayerPinValid = true;
            DataSet ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("usp_PlayerPINRepeatValidate_sel");

            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerID);
            db.AddInParameter(dbCommand, "@PlayerPIN", DbType.String, playerPIN);
            db.AddOutParameter(dbCommand, "@IsPlayerPinValid", DbType.Boolean, 1);

            try
            {
                db.ExecuteDataSet(dbCommand);
                isPlayerPinValid = Convert.ToBoolean(dbCommand.Parameters["@IsPlayerPinValid"].Value);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ProcessPINRepeatValidate", "PlayerPinDAL", ex.Message);
            }

            return isPlayerPinValid;
        }

    }
}

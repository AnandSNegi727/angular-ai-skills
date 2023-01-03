using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ATI.Loyalty.Lite.Entity;
using System.Data.SqlClient;
using System.Data;
using System.Data.Common;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Threading;
using BUSINESS.SyncPlayer;
using HALo.SideCar.Business;
using System.Transactions;

namespace ATI.Loyalty.Lite.Business
{
    public class PlayerInformationSyncManager
    {
        public static PlayerInfoSyncData GetPlayerInformationSyncData(string universalPlayerID)
        {
            // get player's prop play 
            PlayerInfoSyncData data = new PlayerInfoSyncData();

            try
            {
                ATILoyaltyLiteDataAccess.logEvent(new EventLogInfo { Message = "Received Player Information Sync request for " + universalPlayerID,  MethodName = "GetPlayerInformationSyncData" });

                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_PropPlay_Get");
                db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.String, universalPlayerID);

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var prop = new propertyIdDet();
                        prop.PropertyID = reader.GetInt64(0);
                        prop.PropertyName = reader.GetString(1);

                        data.Properties.Add(prop);
                    }
                    reader.Close();
                }
                ATILoyaltyLiteDataAccess.logEvent(new EventLogInfo { Message = String.Format( "Prop Played count: {0} for player {1}",data.Properties.Count, universalPlayerID), MethodName = "GetPlayerInformationSyncData" });
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.Message;
                objErr.LogType = "PlayerInformationSyncManager.GetPlayerInformationSyncData";
                objErr.SourceType = "HALo.SideCar";

                ATILoyaltyLiteDataAccess.LogError(objErr);
            }

            return data;
        }

        public static DataSet SyncPlayer(string universalPlayerID, List<propertyIdDet> properties)
        {
            DataSet dsForceUpdate = new DataSet();
            try
            {
                ATILoyaltyLiteDataAccess.logEvent(new EventLogInfo { Message = "Syching player " + universalPlayerID,  MethodName = "GetPlayerInformationSyncData" });
                String propList = String.Empty;
                if (properties.Count > 0)
                {
                    foreach(var prop in properties)
                        propList += String.Format("{0},", prop.PropertyID);
                    propList = propList.Substring(0, propList.Length - 1);  // remove last comma

                    DatabaseProviderFactory factory = new DatabaseProviderFactory();
                    Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                    DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_PlayerPropSync");
                    db.AddInParameter(dbCommand, "@UnivPlayerID", DbType.String, universalPlayerID);
                    db.AddInParameter(dbCommand, "@PropertyID", DbType.String, propList);
                    using (TransactionScope scope = new TransactionScope())
                    {
                        dsForceUpdate = db.ExecuteDataSet(dbCommand);
                    }
                        
                }
                ATILoyaltyLiteDataAccess.logEvent(new EventLogInfo { Message = String.Format( "player {0} synched to properties {1}", universalPlayerID, propList), MethodName = "GetPlayerInformationSyncData" });
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.Message;
                objErr.LogType = "PlayerInformationSyncManager.SyncPlayer";
                objErr.SourceType = "HALo.SideCar";
                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return dsForceUpdate;
        }


        public static void SyncPlayerAfterUpdate(long playerId, string universalPlayerId, string transStation, string transEmployee, long propertyId, bool profileChanged, bool addressChanged, bool emailChanged, bool identChanged, bool stopChanged, bool phoneChanged, bool clubChanged,long userId)
        {
            try
            {
                new Thread(() =>
                {
                    try
                    {
                        //Sending 0 propertyID so that it can send the request to own CMS as well
                        SyncPlayerData syncPlayer = new SyncPlayerData(playerId, universalPlayerId, "", transEmployee, 0, profileChanged, addressChanged, emailChanged, identChanged, stopChanged, phoneChanged, clubChanged);
                        syncPlayer.SyncPlayer(userId,universalPlayerId);
                    }
                    catch (Exception ex)
                    {
                        ErrorLogInfo objErr = new ErrorLogInfo();
                        objErr.Active = true;
                        objErr.LogDate = DateTime.Now;
                        objErr.LogMessage = ex.Message;
                        objErr.LogType = "PlayerInformationSyncManager.SyncPlayerAfterUpdate";
                        objErr.SourceType = "HALo.SideCar";

                        ATILoyaltyLiteDataAccess.LogError(objErr);
                    }
                }
                ).Start();
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.Message;
                objErr.LogType = "PlayerInformationSyncManager.SyncPlayerAfterUpdate";
                objErr.SourceType = "HALo.SideCar";

                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
        }

        public static void SyncPlayerPin(string PlayerPin,long DefaultPropId,long playerId, string universalPlayerId, string transStation, string transEmployee, long propertyId, bool profileChanged, bool addressChanged, bool emailChanged, bool identChanged, bool stopChanged, bool phoneChanged, bool clubChanged,long userId)
        {
            try
            {
                new Thread(() =>
                {
                    try
                    {
                        //Sending 0 propertyID so that it can send the request to own CMS as well
                        SyncPlayerData syncPlayer = new SyncPlayerData(playerId, universalPlayerId, "", transEmployee, 0, profileChanged, addressChanged, emailChanged, identChanged, stopChanged, phoneChanged, clubChanged);
                        syncPlayer.SyncPlayerPin(PlayerPin, DefaultPropId, userId, universalPlayerId);
                    }
                    catch (Exception ex)
                    {
                        ErrorLogInfo objErr = new ErrorLogInfo();
                        objErr.Active = true;
                        objErr.LogDate = DateTime.Now;
                        objErr.LogMessage = ex.Message;
                        objErr.LogType = "PlayerInformationSyncManager.SyncPlayerPin";
                        objErr.SourceType = "HALo.SideCar";

                        ATILoyaltyLiteDataAccess.LogError(objErr);
                    }
                }
                ).Start();
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.Message;
                objErr.LogType = "PlayerInformationSyncManager.SyncPlayerPin";
                objErr.SourceType = "HALo.SideCar";

                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
        }

    }
}
using BUSINESS.PlayerArchivalStatusModels;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Interface;
using ATI.Loyalty.WebApp.Business;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System;
using System.Data;
using System.Data.Common;
using System.Reflection;
using System.Transactions;

namespace BUSINESS.DAL
{
    public class PlayerArchivalStatusDAL
    {                    
        private readonly ILoggingManagerWrapper _loggerDebug;

        #region String Constant

        private const string SetPlayerArchives = "SetPlayerArchive";
        private const string UpdateNotArchivePlayers = "UpdateNotArchivePlayer";
        private const string FetchPlayersArchivalStatus = "FetchPlayerArchivalStatus";
        
        #endregion

        #region "Proc Constant "
        private const string UspPlayerArchivingDetailsIns = "usp_PlayerArchivingDetailsMassUpload_ins";
        private const string UspUCPLPlayerFlagTypeInsUpd = "usp_UC_PL_PlayerFlagType_InsUpd";
        private const string UspPlayerLastActivitySel = "usp_PlayerLastActivity_sel";
        private const string uspPlayerArchivingDetailsStopCodeStatusUpd = "usp_PlayerArchivingDetailsStopCodeStatus_upd";
        #endregion

        #region "Proc  variable Constant "      

        private const string OperationType = "@OperationType";
        private const string UserIDS = "@UserID";
        private const string Source = "@source";
        private const string AuthorizerID = "@authorizerID";
        private const string FromStopCodeStatus = "@FromStopCodeStatus";
        private const string PlayerID = "@PlayerID";
        private const string FlagTypeID = "@FlagTypeID";
        private const string Active = "@Active";
        private const string CreatedBy = "@CreatedBy";
        private const string SourcePropertyID = "@sourcePropertyID";
        private const string UsersID = "@userId";
        private const string TransactionDate = "@transactionDate";
        private const string ResultSet = "@ResultSet";
        private const string PlayerArchivalData = "@PlayerArchivalData";
        private const string UniversalPlayerID = "@UniversalPlayerIDs";
        private const string StopCodeStatus = "@StopCodeStatus";
        private const string IsUniverse = "@IsUniverse";
        private const string ArchiveFlag = "@ArchiveFlag";
        private const string PropertyID = "@PropertyID";
        private const string PropertyGamingDate = "@PropertyGamingDate";

        #endregion

        /// <summary>Initializes a new instance of the <see cref="PlayerArchivalStatusDAL" /> class.</summary>
        public PlayerArchivalStatusDAL(ILoggingManagerWrapper logger)
        {
               _loggerDebug = logger;
        }

        /// <summary>Update player archiving details stop status code</summary>       
        /// <param name="playerArchivalData">The Player Archival data.</param>
        /// <param name="operationType">The Operation Type identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="source">The source identifier.</param>
        /// <param name="authorizerId">The authorizer identifier.</param>
        /// <param name="resultSet">The authorizer identifier.</param>
        /// <param name="stopCodeStatus">The stop code status identifier.</param>
        /// <param name="fromStopCodeStatus">The From stop code status identifier.</param>
        /// <param name="isUniverse">universe identifier.</param>
        /// <param name="archiveFlag">The achive flag identifier.</param>
        /// <param name="propertyId">The property identifier.</param>

        public bool UpdatePlayerArchivingDetailsStopStatusCode(DataTable playerArchivalData, string operationType, int userId, string source, string authorizerId, string stopCodeStatus, string fromStopCodeStatus, int isUniverse, int archiveFlag, long propertyId, DataTable propertiesGamingDates = null)
        {
            var updateStatus = false;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            var db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            var database = new Microsoft.Practices.EnterpriseLibrary.Data.Sql.SqlDatabase(db.ConnectionString);
            try
            {
                _loggerDebug.WriteInfo("uspPlayerArchivingDetailsStopCodeStatusUpd.Start" + "UniversalPlayer Id:" + "" + playerArchivalData.Rows[0]["UniversalPlayerID"]);
                using (TransactionScope transScope = new TransactionScope())
                {
                    using (DbCommand dbCommand = db.GetStoredProcCommand(uspPlayerArchivingDetailsStopCodeStatusUpd))
                    {
                        database.AddInParameter(dbCommand, UniversalPlayerID, SqlDbType.Structured, playerArchivalData);
                        database.AddInParameter(dbCommand, StopCodeStatus, DbType.String, stopCodeStatus);
                        database.AddInParameter(dbCommand, FromStopCodeStatus, DbType.String, fromStopCodeStatus);
                        database.AddInParameter(dbCommand, IsUniverse, DbType.Int32, isUniverse);
                        database.AddInParameter(dbCommand, ArchiveFlag, DbType.Int32, archiveFlag);
                        database.AddInParameter(dbCommand, PropertyID, DbType.Int64, propertyId);
                        database.AddInParameter(dbCommand, Source, DbType.String, source);
                        database.AddInParameter(dbCommand, AuthorizerID, DbType.String, authorizerId);
                        database.AddInParameter(dbCommand, UserIDS, DbType.Int32, userId);
                        database.AddInParameter(dbCommand, OperationType, DbType.String, operationType);
                        database.AddInParameter(dbCommand, PropertyGamingDate, SqlDbType.Structured, propertiesGamingDates);
                        var result = database.ExecuteNonQuery(dbCommand);
                        updateStatus = result == -1 ? true : false;
                        transScope.Complete();
                        transScope.Dispose();
                    }
                }
            }

            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, SetPlayerArchives, ex.ToString());
                updateStatus = false;
            }
            _loggerDebug.WriteInfo("uspPlayerArchivingDetailsStopCodeStatusUpd.End" + "UniversalPlayer Id:" + "" + playerArchivalData.Rows[0]["UniversalPlayerID"]);
            return updateStatus;
        }

        /// <summary>Update a player as "Not Archived".</summary>
        /// <param name="PlayerArchive">The Player Archive Data.</param>             
        /// <param name="OperationType">The Operation Type identifier.</param>
        /// <param name="UserID">The user identifier.</param>
        /// <param name="Source">The source identifier.</param>
        /// <param name="AuthorizerID">The authorizer identifier.</param>
        /// <param name="FromStopCodeStatus">The From Stop code status identifier.</param>
        /// <returns></returns>

        public bool UpdateNotArchivePlayer(PlayerUnArchive _unarchiveObj)
        {
            _loggerDebug.WriteInfo("PlayerArchivalStatus.UpdateNotArchivePlayer.Start" + "Player Id:" + "" + _unarchiveObj.PlayerID);
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            Microsoft.Practices.EnterpriseLibrary.Data.Sql.SqlDatabase database = new Microsoft.Practices.EnterpriseLibrary.Data.Sql.SqlDatabase(db.ConnectionString);
            bool updateNotArchiveStatus = false;
            int result = 0;
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    using (DbCommand dbCommand = db.GetStoredProcCommand(UspUCPLPlayerFlagTypeInsUpd))
                    {
                        
                        database.AddInParameter(dbCommand, PlayerID, DbType.Int64, _unarchiveObj.PlayerID);
                        database.AddInParameter(dbCommand, FlagTypeID, DbType.Int32, _unarchiveObj.FlagTypeId);
                        database.AddInParameter(dbCommand, Active, DbType.Int32, _unarchiveObj.Active);
                        database.AddInParameter(dbCommand, CreatedBy, DbType.String, _unarchiveObj.CreatedBy);
                        database.AddInParameter(dbCommand, Source, DbType.String, _unarchiveObj.Source);
                        database.AddInParameter(dbCommand, SourcePropertyID, DbType.Int32, _unarchiveObj.SourcePropertyID);
                        database.AddInParameter(dbCommand, UsersID, DbType.String, _unarchiveObj.UserId);
                        database.AddInParameter(dbCommand, AuthorizerID, DbType.String, _unarchiveObj.AuthorizerID);
                        database.AddInParameter(dbCommand, TransactionDate, DbType.DateTime, _unarchiveObj.TransactionDate);
                        result = database.ExecuteNonQuery(dbCommand);
                        updateNotArchiveStatus = result == -1 ? true : false;
                        scope.Complete();
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, UpdateNotArchivePlayers, ex.ToString());
                updateNotArchiveStatus = false;
            }
            _loggerDebug.WriteInfo("PlayerArchivalStatus.UpdateNotArchivePlayer.End" + "Player Id:" + "" + _unarchiveObj.PlayerID);
            return updateNotArchiveStatus;
        }

        /// <summary>Get player's last activity.</summary>        
        /// <param name="playerId">The Player identifier.</param>
        /// <returns></returns>
        public DataTable FetchPlayerArchivalStatus(long playerId)
        {

            _loggerDebug.WriteInfo("PlayerArchivalStatus.FetchPlayerArchivalStatus.Start" + "Player Id:" + "" + playerId);
            var dt = new DataTable();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            Microsoft.Practices.EnterpriseLibrary.Data.Sql.SqlDatabase database = new Microsoft.Practices.EnterpriseLibrary.Data.Sql.SqlDatabase(db.ConnectionString);
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand(UspPlayerLastActivitySel);
                db.AddInParameter(dbCommand, PlayerID, DbType.Int64, playerId);
                dt = db.ExecuteDataSet(dbCommand).Tables[0];
               
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, FetchPlayersArchivalStatus, ex.ToString());
                throw ex;
            }
            _loggerDebug.WriteInfo("PlayerArchivalStatus.FetchPlayerArchivalStatus.End" + "Player Id:" + "" + playerId);
            return dt;
        }
        /// <summary>Get player's last activity.</summary>        
        /// <param name="playerId">The Player identifier.</param>
        /// <param name="defaultPropertyID">The User Default Property identifier.</param>
        /// <returns></returns>
        public DataTable FetchPlayerArchivalStatus(long playerId, long defaultPropertyID = 0)
        {

            _loggerDebug.WriteInfo("PlayerArchivalStatus.FetchPlayerArchivalStatus.Start" + "Player Id:" + "" + playerId);
            var dt = new DataTable();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            Microsoft.Practices.EnterpriseLibrary.Data.Sql.SqlDatabase database = new Microsoft.Practices.EnterpriseLibrary.Data.Sql.SqlDatabase(db.ConnectionString);
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand(UspPlayerLastActivitySel);
                db.AddInParameter(dbCommand, PlayerID, DbType.Int64, playerId);
                db.AddInParameter(dbCommand, PropertyID, DbType.Int64, defaultPropertyID);
                dt = db.ExecuteDataSet(dbCommand).Tables[0];

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, FetchPlayersArchivalStatus, ex.ToString());
                throw ex;
            }
            _loggerDebug.WriteInfo("PlayerArchivalStatus.FetchPlayerArchivalStatus.End" + "Player Id:" + "" + playerId);
            return dt;
        }

    }
}
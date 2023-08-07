using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Linq;
using System.Transactions;
using System.Web.Configuration;
using BUSINESS.Interfaces;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utitlity;
using Microsoft.Practices.EnterpriseLibrary.Data;
using ATI.Loyalty.WebApp.Entity.BulkApi;

namespace ATI.Loyalty.WebApp.Business
{
    public class GroupDAL : IGroupDal
    {
        public List<GroupDetail> GetGroups(GroupDetail objEntity)
        {
            var objReturn = new List<GroupDetail>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_Group_Get");
            if (objEntity.Id > 0)
                db.AddInParameter(dbCommand, "@Id", DbType.Int64, objEntity.Id);

            if (!string.IsNullOrEmpty(objEntity.Name))
                db.AddInParameter(dbCommand, "@Name", DbType.String, objEntity.Name);

            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, objEntity.Active);
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    while (dataReader.Read())
                    {
                        var result = new GroupDetail
                        {
                            Id = DataParser.GetSafeLong(dataReader, "ID", 0),
                            GroupDescription = DataParser.GetSafeString(dataReader, "GroupDescription", string.Empty),
                            Name = DataParser.GetSafeString(dataReader, "NAME", string.Empty),
                            FromDate = DataParser.GetSafeDateTime(dataReader, "FromDate", DateTime.MinValue),
                            ToDate = DataParser.GetSafeDateTime(dataReader, "ToDate", DateTime.MinValue),
                            Active = DataParser.GetSafeBool(dataReader, "Active", false),
                            PropertyIds = DataParser.GetSafeString(dataReader, "PropertyIds", string.Empty),
                            CreatedDate = DataParser.GetSafeDateTime(dataReader, "CreatedDate", DateTime.MinValue),
                            CreatedBy = DataParser.GetSafeString(dataReader, "CreatedBy", string.Empty),
                            UpdatedDate = DataParser.GetSafeDateTime(dataReader, "UpdatedDate", DateTime.MinValue),
                            UpdatedBy = DataParser.GetSafeString(dataReader, "UpdatedBy", string.Empty),
                        };
                        objReturn.Add(result);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetGroups", "PlayerGroupDAL", ex.Message);
            }
            return objReturn;
        }

        /// <summary>
        /// Get Player Group 
        /// </summary>
        /// <param name="objEntity"></param>
        /// <returns></returns>
        public static DataSet GetGroupDetails(GroupDetail objEntity)
        {
            DataSet ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_Group_Get");
            if (objEntity.Id > 0)
                db.AddInParameter(dbCommand, "@Id", DbType.Int64, objEntity.Id);

            if (!string.IsNullOrEmpty(objEntity.Name))
                db.AddInParameter(dbCommand, "@Name", DbType.String, objEntity.Name);

            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, objEntity.Active);
            try
            {
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetGroups", "PlayerGroupDAL", ex.Message);
            }
            return ds;
        }

        /// <summary>
        /// Insert Player Group
        /// </summary>
        /// <param name="objEntity">The object entity.</param>
        /// <returns></returns>
        public long InsertGroup(GroupDetail objEntity)
        {
            long saved = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_Group_Insert");
            db.AddInParameter(dbCommand, "@Name", DbType.String, objEntity.Name);
            db.AddInParameter(dbCommand, "@GroupDescription", DbType.String, objEntity.GroupDescription);
            db.AddInParameter(dbCommand, "@FromDate", DbType.DateTime, objEntity.FromDate);
            db.AddInParameter(dbCommand, "@ToDate", DbType.DateTime, objEntity.ToDate);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, objEntity.Active);
            db.AddInParameter(dbCommand, "@PropertyIds", DbType.AnsiString, objEntity.PropertyIds);
            if (objEntity.GroupMultiplier != null)
            {
                db.AddInParameter(dbCommand, "@MultiplierName", DbType.AnsiString, objEntity.GroupMultiplier.Name);
                db.AddInParameter(dbCommand, "@MultiplierDescription", DbType.AnsiString,
                    objEntity.GroupMultiplier.Description);
                db.AddInParameter(dbCommand, "@Basis", DbType.Decimal, objEntity.GroupMultiplier.Basis);
                db.AddInParameter(dbCommand, "@factor", DbType.Decimal, objEntity.GroupMultiplier.Factor);
            }
            db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, objEntity.CreatedBy);
            try
            {
                var obj = db.ExecuteScalar(dbCommand);

                if (obj != null)
                {
                    saved = Convert.ToInt64(obj);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertGroup", "PlayerGroupDAL", ex.Message);
            }
            return saved;
        }

        /// <summary>
        /// Update Player Group
        /// </summary>
        /// <param name="objEntity">The object entity.</param>
        /// <returns></returns>
        public long UpdateGroup(GroupDetail objEntity)
        {
            long saved = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_X_Group_Update");
            db.AddInParameter(dbCommand, "@ID", DbType.Int64, objEntity.Id);
            db.AddInParameter(dbCommand, "@Name", DbType.String, objEntity.Name);
            db.AddInParameter(dbCommand, "@GroupDescription", DbType.String, objEntity.GroupDescription);
            db.AddInParameter(dbCommand, "@FromDate", DbType.DateTime, objEntity.FromDate);
            db.AddInParameter(dbCommand, "@ToDate", DbType.DateTime, objEntity.ToDate);
            db.AddInParameter(dbCommand, "@PropertyIds", DbType.AnsiString, objEntity.PropertyIds);
            if (objEntity.GroupMultiplier != null)
            {
                db.AddInParameter(dbCommand, "@MultiplierName", DbType.AnsiString, objEntity.GroupMultiplier.Name);
                db.AddInParameter(dbCommand, "@MultiplierDescription", DbType.AnsiString,
                    objEntity.GroupMultiplier.Description);
                db.AddInParameter(dbCommand, "@Basis", DbType.Decimal, objEntity.GroupMultiplier.Basis);
                db.AddInParameter(dbCommand, "@factor", DbType.Decimal, objEntity.GroupMultiplier.Factor);
            }
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, objEntity.Active);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, objEntity.UpdatedBy);
            db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, objEntity.UpdatedDate);
            try
            {
                var obj = db.ExecuteScalar(dbCommand);

                if (obj != null)
                {
                    saved = Convert.ToInt64(obj);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateGroup", "PlayerGroupDAL", ex.Message);
            }
            return saved;
        }

        /// <summary>
        /// Determines whether [is group already exists] [the specified name].
        /// </summary>
        /// <param name="Name">The name.</param>
        /// <param name="ID">The identifier.</param>
        /// <returns></returns>
        public DataSet IsGroupAlreadyExists(string Name, long ID)
        {
            DataSet ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_X_Group_IsExistsGroup");
                db.AddInParameter(dbCommand, "@GroupName", DbType.String, Name);
                db.AddInParameter(dbCommand, "@ID", DbType.String, ID);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateGroup", "PlayerGroupDAL", ex.Message);
            }
            return ds;

        }

        /// <summary>
        /// Update Player Group Multiplier
        /// </summary>
        /// <param name="objEntity">The object entity.</param>
        /// <returns></returns>
        public long UpdateGroupMultiplier(GroupMultiplier objEntity)
        {
            long saved = 0;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("OFR.USP_UC_X_Multiplier_Update");
            db.AddInParameter(dbCommand, "@Id", DbType.Int64, objEntity.ID);
            db.AddInParameter(dbCommand, "@Name", DbType.String, objEntity.Name);
            db.AddInParameter(dbCommand, "@Description", DbType.String, objEntity.Description);
            db.AddInParameter(dbCommand, "@Basis", DbType.Decimal, objEntity.Basis);
            db.AddInParameter(dbCommand, "@Factor", DbType.Decimal, objEntity.Factor);
            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, objEntity.Active);
            db.AddInParameter(dbCommand, "@UpdatedBy", DbType.String, objEntity.UpdatesBy);
            db.AddInParameter(dbCommand, "@UpdatedDate", DbType.DateTime, objEntity.UpdatedDate);
            try
            {
                var obj = db.ExecuteScalar(dbCommand);

                if (obj != null)
                {
                    saved = Convert.ToInt64(obj);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateOfferDisclaimer", "PlayerGroupDAL", ex.Message);
            }
            return saved;
        }

        /// <summary>
        /// Update Player Group Multiplier
        /// </summary>
        /// <param name="groupID">The group identifier.</param>
        /// <returns></returns>
        public static GroupMultiplier GetGroupMultiplierDetail(long groupID)
        {
            GroupMultiplier result = null;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("[dbo].[USP_UC_X_Multiplier_Get]");
            db.AddInParameter(dbCommand, "@GroupID", DbType.Int64, groupID);
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    while (dataReader.Read())
                    {
                        result = new GroupMultiplier
                        {
                            Name = DataParser.GetSafeString(dataReader, "Name", string.Empty),
                            Description = DataParser.GetSafeString(dataReader, "Description", string.Empty),
                            Active = DataParser.GetSafeBool(dataReader, "Active", false),
                            Factor = DataParser.GetSafeDecimal(dataReader, "Factor", 0),
                            Basis = DataParser.GetSafeDecimal(dataReader, "Basis", 0),
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("UpdateOfferDisclaimer", "PlayerGroupDAL", ex.Message);
            }
            return result;
        }

        /// <summary>
        /// Get Player ID From UniversalPlayerId
        /// </summary>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <returns></returns>
        public long GetPlayerId(string universalPlayerId)
        {
            long playerId = 0;
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_GetPlayerByUniversalID");
                db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.String, universalPlayerId);
                playerId = (long)db.ExecuteScalar(dbCommand);
                return playerId;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPlayerId", "PlayerGroupDAL", ex.Message);
                return playerId;
            }
        }

        /// <summary>
        /// Inserts the group player.
        /// </summary>
        /// <param name="lstPlayer">The LST player.</param>
        /// <param name="userID">The user identifier.</param>
        /// <returns></returns>
        public static long InsertGroupPlayer(Dictionary<string, PlayerGroupUpload> lstPlayer, string userID)
        {
            long saved;
            int timeout = 1800; // 30 minutes CommandTimeOut as bulkupload might take time.
            string strConnectionString = WebConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ConnectionString;
            using (var objSqlCon = new SqlConnection(strConnectionString))
            {
                try
                {
                    using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, TimeSpan.FromSeconds(timeout)))
                    {
                        using (var bulkCopy = new SqlBulkCopy(strConnectionString, SqlBulkCopyOptions.FireTriggers))
                        {
                            bulkCopy.BatchSize = lstPlayer.Count;
                            bulkCopy.DestinationTableName = "UC_PL_GROUP";
                            bulkCopy.BulkCopyTimeout = timeout;
                            var table = new DataTable();
                            var props =
                                typeof(PlayerGroupUpload).GetProperties().Where(x => x.Name != "ID").ToList();

                            foreach (var playerInfo in props)
                            {
                                bulkCopy.ColumnMappings.Add(playerInfo.Name, playerInfo.Name);
                                table.Columns.Add(playerInfo.Name, Nullable.GetUnderlyingType(playerInfo.PropertyType) ?? playerInfo.PropertyType);
                            }

                            var values = new object[props.Count];
                            foreach (var item in lstPlayer)
                            {
                                for (var i = 0; i < values.Length; i++)
                                {
                                    values[i] = props[i].GetValue(item.Value, null);
                                }

                                table.Rows.Add(values);
                            }

                            bulkCopy.WriteToServer(table);
                            saved = 1;
                        }

                        InsertUserTransactionData(objSqlCon, lstPlayer, userID, timeout);
                        scope.Complete();
                    }

                }
                catch (Exception ex)
                {
                    ErrorLoggerDAL.ErrorLog("InsertPlayerGroup", "PlayerGroupDAL", ex.ToString());
                    return 0;
                }
                finally
                {
                    objSqlCon.Close();
                }
            }
            return saved;
        }

        /// <summary>
        /// Gets the table valued data.
        /// </summary>
        /// <param name="objSqlCon">The object SQL con.</param>
        /// <param name="lstPlayer">The LST player.</param>
        /// <param name="userID">The user identifier.</param>
        private static void InsertUserTransactionData(SqlConnection objSqlCon, Dictionary<string, PlayerGroupUpload> lstPlayer, string userID, int timeout)
        {
            DataTable tvpDatatable = new DataTable();
            tvpDatatable.Columns.Add("PlayerID", typeof(long));
            tvpDatatable.Columns.Add("GroupID", typeof(long));
            foreach (var playerGroupData in lstPlayer)
            {
                tvpDatatable.Rows.Add(playerGroupData.Value.PlayerID, playerGroupData.Value.GroupID);
            }

            SqlCommand sqlCommand = new SqlCommand("dbo.usp_UC_PL_TransactionLogPlayerGroupMapping_ins", objSqlCon);
            sqlCommand.CommandTimeout = timeout;
            sqlCommand.CommandType = CommandType.StoredProcedure;
            SqlParameter tvpParam = sqlCommand.Parameters.AddWithValue("@PL_PlayerGroupMapping", tvpDatatable);
            tvpParam.SqlDbType = SqlDbType.Structured;

            SqlParameter param1 = new SqlParameter();
            param1.ParameterName = "@UserId";
            param1.Value = userID;

            SqlParameter param2 = new SqlParameter();
            param2.ParameterName = "@Source";
            param2.Value = "Oasis Loyalty Webapp";

            sqlCommand.Parameters.Add(param1);
            sqlCommand.Parameters.Add(param2);

            if (objSqlCon.State != ConnectionState.Open)
                objSqlCon.Open();
            sqlCommand.ExecuteNonQuery();
        }

        public static long InsertGroupPlayer(long playerId, long groupId, string createdBy)
        {
            long saved = 0;

            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_PL_PromoGroup_Insert");
            db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerId);
            db.AddInParameter(dbCommand, "@GroupID", DbType.Int64, groupId);
            db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, createdBy);

            try
            {
                db.ExecuteScalar(dbCommand);
                saved = 1;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertGroupPlayer", "PlayerGroupDAL", ex.Message);
            }
            return saved;
        }

        /// <summary>
        /// Gets the player count.
        /// </summary>
        /// <param name="objEntity">The object entity.</param>
        /// <returns></returns>
        public static long GetPlayerCount(GroupDetail objEntity)
        {
            int playerCounts = 0;
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_GROUP_GetCount");
                db.AddInParameter(dbCommand, "@ID", DbType.Int64, objEntity.Id);
                playerCounts = (Int32)db.ExecuteScalar(dbCommand);
                return playerCounts;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPlayerCount", "PlayerGroupDAL", ex.Message);
                return playerCounts;
            }
        }

        /// <summary>
        /// Determines whether [is player exists] [the specified object entity].
        /// </summary>
        /// <param name="objEntity">The object entity.</param>
        /// <returns>
        ///   <c>true</c> if [is player exists] [the specified object entity]; otherwise, <c>false</c>.
        /// </returns>
        public static bool IsPlayerExists(PlayerGroup objEntity)
        {
            bool isExists = false;
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_GROUP_GetCount");
                db.AddInParameter(dbCommand, "@ID", DbType.Int64, objEntity.GroupId);
                db.AddInParameter(dbCommand, "@PlayerId", DbType.Int64, objEntity.PlayerId);
                var playerCounts = (Int32)db.ExecuteScalar(dbCommand);
                if (playerCounts > 0)
                    isExists = true;
                return isExists;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("IsPlayerExists", "PlayerGroupDAL", ex.Message);
                return isExists;
            }
        }

        /// <summary>
        /// Gets the player list status.
        /// </summary>
        /// <param name="objEntity">The object entity.</param>
        /// <returns></returns>
        public static PlayerGroup GetPlayerListStatus(PlayerGroup objEntity)
        {
            var objReturn = new PlayerGroup();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_GROUP_PlayerListStatus");
            if (objEntity.GroupId > 0)
                db.AddInParameter(dbCommand, "@Id", DbType.Int64, objEntity.GroupId);

            if (objEntity.PlayerId > 0)
                db.AddInParameter(dbCommand, "@PlayerId", DbType.String, objEntity.PlayerId);

            db.AddInParameter(dbCommand, "@Active", DbType.Boolean, objEntity.Active);
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    while (dataReader.Read())
                    {
                        objReturn = new PlayerGroup
                        {
                            PlayerName = DataParser.GetSafeString(dataReader, "FullName", string.Empty),
                            UniversalPlayerId = DataParser.GetSafeString(dataReader, "UniversalPlayerId", string.Empty),
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPlayerListStatus", "PlayerGroupDAL", ex.Message);
            }
            return objReturn;
        }

        /// <summary>
        /// Clears the list.
        /// </summary>
        /// <param name="objEntity">The object entity.</param>
        /// <returns></returns>
        public static long ClearList(GroupDetail objEntity)
        {
            long saved = 0;
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_PL_GROUP_Delete");
                db.AddInParameter(dbCommand, "@ID", DbType.Int64, objEntity.Id);
                var obj = db.ExecuteNonQuery(dbCommand);
                saved = Convert.ToInt64(obj);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ClearList", "PlayerGroupDAL", ex.Message);
            }
            return saved;
        }

        /// <summary>
        /// Gets the player list by group.
        /// </summary>
        /// <param name="GroupID">The group identifier.</param>
        /// <returns></returns>
        public static DataSet GetPlayerListByGroup(long GroupID)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            try
            {
                DbCommand dbCommand = db.GetStoredProcCommand("[dbo].[usp_UC_PL_GROUP_GetPlayerListbyGroup]");
                db.AddInParameter(dbCommand, "@ID ", DbType.Int64, GroupID);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPlayerListByGroup", "PlayerGroupDAL", ex.Message);
            }
            return ds;
        }

        public PlayerValid usp_playerValid_sel(long? PlayerId, string UniversalPlayerId)
        {
            PlayerValid playerValid = new PlayerValid();
            try
            {
                var objReturn = new PlayerGroup();
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database database = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                using (DbCommand dbCommand = database.GetStoredProcCommand("dbo.usp_PlayerValid_sel"))
                {
                    SqlParameter parameter = new SqlParameter("@PlayerID", SqlDbType.BigInt, 250)
                    {
                        Direction = ParameterDirection.InputOutput,
                        Value = PlayerId
                    };
                    dbCommand.Parameters.Add(parameter);
                    SqlParameter parameterUniversalId = new SqlParameter("@UniversalPlayerID", SqlDbType.VarChar, 12)
                    {
                        Direction = ParameterDirection.InputOutput
                    };
                    if (!string.IsNullOrEmpty(UniversalPlayerId))
                        parameterUniversalId.Value = UniversalPlayerId;

                    dbCommand.Parameters.Add(parameterUniversalId);
                    database.AddOutParameter(dbCommand, "@DAP", DbType.Boolean, 1);
                    database.AddOutParameter(dbCommand, "@Deceased", DbType.Boolean, 1);
                    database.AddOutParameter(dbCommand, "@Merged", DbType.Boolean, 1);
                    database.AddOutParameter(dbCommand, "@Archived", DbType.Boolean, 1);
                    database.ExecuteNonQuery(dbCommand);

                    if (!(dbCommand.Parameters["@PlayerID"].Value is DBNull))
                    {
                        playerValid.PlayerId = Convert.ToInt64(dbCommand.Parameters["@PlayerID"].Value);
                    }

                    if (!(dbCommand.Parameters["@UniversalPlayerID"].Value is DBNull))
                    {
                        playerValid.UniversalPlayerId = Convert.ToString(dbCommand.Parameters["@UniversalPlayerID"].Value);
                    }

                    if (!(dbCommand.Parameters["@DAP"].Value is DBNull))
                    {
                        playerValid.Dap = Convert.ToBoolean(dbCommand.Parameters["@DAP"].Value);
                    }

                    if (!(dbCommand.Parameters["@Deceased"].Value is DBNull))
                    {
                        playerValid.Deceased = Convert.ToBoolean(dbCommand.Parameters["@Deceased"].Value);
                    }

                    if (!(dbCommand.Parameters["@Merged"].Value is DBNull))
                    {
                        playerValid.Merged = Convert.ToBoolean(dbCommand.Parameters["@Merged"].Value);
                    }

                    if (!(dbCommand.Parameters["@Archived"].Value is DBNull))
                    {
                        playerValid.Archived = Convert.ToBoolean(dbCommand.Parameters["@Archived"].Value);
                    }
                }
                return playerValid;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("usp_playerValid_sel", "PlayerGroupDAL", ex.ToString());
                throw;
            }

        }

        // TODO : Below methods will be moved to Backend API
        public bool InsertBulkReference(Guid bulkId, int groupMasterId, short interfaceId, int userId)
        {
            using (TransactionScope scope = new TransactionScope())
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = db.GetStoredProcCommand("EAPIBLK.usp_GroupPatronUploadDetails_ins");

                db.AddInParameter(dbCommand, "@BulkID", DbType.Guid, bulkId);
                db.AddInParameter(dbCommand, "@GroupMasterID", DbType.Int32, groupMasterId);
                db.AddInParameter(dbCommand, "@InterfaceID", DbType.Int16, interfaceId);
                db.AddInParameter(dbCommand, "@UserID", DbType.Int64, userId);
                try
                {
                    var obj = db.ExecuteNonQuery(dbCommand);
                    scope.Complete();
                    return true;
                }
                catch (Exception ex)
                {
                    ErrorLoggerDAL.ErrorLog("InsertGroup", "PlayerGroupDAL", ex.Message);
                    return false;
                }
            }
        }

        public IEnumerable<BulkOperationResponse> GetBulkOperationDetails(int groupMasterId, int userId)
        {
            List<BulkOperationResponse> operationResponses = new List<BulkOperationResponse>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("EAPIBLK.usp_GroupPatronUploadDetails_sel");
            db.AddInParameter(dbCommand, "@GroupMasterID", DbType.Int32, groupMasterId);
            db.AddInParameter(dbCommand, "@UserID", DbType.Int32, userId);

            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    while (dataReader.Read())
                    {
                        var bulkOperationResponse = new BulkOperationResponse
                        {
                            BulkID = DataParser.GetSafeGuid(dataReader, "BulkID", Guid.Empty),
                            OperationName = DataParser.GetSafeString(dataReader, "OperationName", string.Empty),
                            HttpMethod = DataParser.GetSafeString(dataReader, "HttpMethod", string.Empty),
                            RequestUrl = DataParser.GetSafeString(dataReader, "RequestUrl", string.Empty),
                            RequestHeaders = DataParser.GetSafeString(dataReader, "RequestHeaders", string.Empty),
                            Request = DataParser.GetSafeString(dataReader, "Request", string.Empty),
                            HttpStatus = DataParser.GetSafeInt(dataReader, "HttpStatus", 0),
                            ResponseHeaders = DataParser.GetSafeString(dataReader, "ResponseHeaders", string.Empty),
                            Status = DataParser.GetSafeByte(dataReader, "Status", 0),
                            Response = DataParser.GetSafeString(dataReader, "Response", string.Empty)
                        };
                        operationResponses.Add(bulkOperationResponse);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetBulkReferenceID", "GroupDAL", ex.Message);
            }
            return operationResponses;
        }
    }
}
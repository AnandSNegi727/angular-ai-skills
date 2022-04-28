using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Web.Configuration;
using Entity;
using ATI.Loyalty.Common.Authentication;
using Microsoft.Practices.EnterpriseLibrary.Data;
using HA.Flex.DAL;
using HA.HALo.WebApp.Business;
using ATI.Loyalty.Common.Shared;

namespace BUSINESS.DAL
{
    public class EventPlayerInvitationDAL
    {
        #region Variables, Properties & Objects
        readonly Database _db;
        readonly LogDAL _logger;
        private readonly AwardsPrizeDetailDAL _awardsPrizeDetailDal;
        #endregion

        #region Constructor
        /// <summary>
        /// Creating Database object and Error Logger Object
        /// </summary>
        public EventPlayerInvitationDAL()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            _db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            _logger = new LogDAL();
            _awardsPrizeDetailDal = new AwardsPrizeDetailDAL();
        }
        #endregion

        #region Event Lists

        #region Get Data Operations
        /// <summary>
        /// Get PlayerCount under WhiteList and BlackList for selected Event
        /// </summary>
        /// <param name="eventScheduleBlockID"></param>
        /// <param name="whiteListCount"></param>
        /// <param name="blackListCount"></param>
        public void GetEventListCounts(long eventScheduleBlockID, ref long whiteListCount, ref long blackListCount)
        {
            try
            {
                DbCommand dbCommand = _db.GetStoredProcCommand("[EVT].[usp_UC_X_EventBlockInvited_GetCount]");
                _db.AddInParameter(dbCommand, "@EventScheduleBlockID", DbType.Int64, eventScheduleBlockID);
                _db.AddInParameter(dbCommand, "@Blacklist", DbType.Boolean, true);
                blackListCount = (long)_db.ExecuteScalar(dbCommand);
                dbCommand = _db.GetStoredProcCommand("[EVT].[usp_UC_X_EventBlockInvited_GetCount]");
                _db.AddInParameter(dbCommand, "@EventScheduleBlockID", DbType.Int64, eventScheduleBlockID);
                _db.AddInParameter(dbCommand, "@Blacklist", DbType.Boolean, false);
                whiteListCount = (long)_db.ExecuteScalar(dbCommand);
                
            }
            catch (Exception ex)
            {
                _logger.InsertLog("EventPlayerInvitationDAL", "GetAllInvitations", ex);
            }
        }

        /// <summary>
        /// CheckPlayerCounts
        /// </summary>
        /// <param name="PlayerID"></param>
        /// <returns></returns>
        public long CheckPlayerCounts(string UniversalPlayerID, long EventScheduleBlockID)
        {
            long counts = 0;
            try
            {
                DbCommand dbCommand = _db.GetStoredProcCommand("[EVT].[usp_UC_X_EventBlockInvited_GetCount]");
                _db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.String, UniversalPlayerID);
                _db.AddInParameter(dbCommand, "@EventScheduleBlockID", DbType.Int64, EventScheduleBlockID);
                counts = (long)_db.ExecuteScalar(dbCommand);
                return counts;
            }
            catch (Exception ex)
            {
                _logger.InsertLog("EventPlayerInvitationDAL", "GetAllInvitations", ex);
                return counts;
            }
        }

        /// <summary>
        /// Get PlayerID By UniversalPlayerID
        /// </summary>
        /// <param name="UniversalPlayerID"></param>
        /// <returns></returns>
        public long GetPlayerID(string UniversalPlayerID)
        {
            long PlayerID = 0;
            try
            {
                DbCommand dbCommand = _db.GetStoredProcCommand("usp_UC_GetPlayerByUniversalID");
                _db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.String, UniversalPlayerID);
                PlayerID = (long)_db.ExecuteScalar(dbCommand);
                return PlayerID;
            }
            catch (Exception ex)
            {
                _logger.InsertLog("EventPlayerInvitationDAL", "GetAllInvitations", ex);
                return PlayerID;
            }
        }

        /// <summary>
        /// Get Player Status (Whitelist or BlackList)
        /// </summary>
        /// <param name="EventScheduleBlockID"></param>
        /// <param name="universalPlayerId"></param>
        /// <returns></returns>
        public DataSet GetPlayerListStatus(long EventScheduleBlockID, string universalPlayerId)
        {
            DataSet ds = new DataSet();
            try
            {
                DbCommand dbCommand = _db.GetStoredProcCommand("EVT.[UC_PL_PlayerListStatus]");
                _db.AddInParameter(dbCommand, "@EventScheduleBlockID", DbType.Int64, EventScheduleBlockID);
                _db.AddInParameter(dbCommand, "@universalPlayerId", DbType.AnsiString, universalPlayerId);
                ds = _db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                _logger.InsertLog("EventPlayerInvitationDAL", "GetAllInvitations", ex);
            }
            return ds;
        }
        #endregion

        #region Insert/Update/Delete Operations
        /// <summary>
        /// Insert Event Invitation (WhiteList / BlackList) update
        /// </summary>
        /// <param name="eventInvitations"></param>
        /// <returns></returns>
        public long InsertEventInvitations(Dictionary<string, BlockAllocation> eventInvitations)
        {
            long saved;
            string strConnectionString = WebConfigurationManager.ConnectionStrings[GlobalConstants.HALOCoreCnnString].ConnectionString;
            using (var objSqlCon = new SqlConnection(strConnectionString))
            {
                try
                {
                    using (var bulkCopy = new SqlBulkCopy(strConnectionString, SqlBulkCopyOptions.FireTriggers))
                    {
                        bulkCopy.BatchSize = eventInvitations.Count;
                        bulkCopy.DestinationTableName = "[EVT].[UC_PL_BlockAllocation]";

                        var table = new DataTable();
                        var props =
                            typeof(BlockAllocation).GetProperties().Where(x => x.Name != "ID" && x.Name != "BlockAllocationID").ToList();

                        foreach (var propertyInfo in props)
                        {
                            bulkCopy.ColumnMappings.Add(propertyInfo.Name, propertyInfo.Name);
                            table.Columns.Add(propertyInfo.Name, Nullable.GetUnderlyingType(propertyInfo.PropertyType) ?? propertyInfo.PropertyType);
                        }

                        var values = new object[props.Count];
                        foreach (var item in eventInvitations)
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
                }
                catch (Exception ex)
                {
                    _logger.InsertLog("EventPlayerInvitationDAL", "InsertEventInvitations", ex);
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
        /// Delete Invitation associated with Event
        /// </summary>
        /// <param name="eventID"></param>
        /// <returns></returns>
        public long DeleteAllEventInvitations(long eventBlockID)
        {
            long deleted = 0;
            try
            {
                DbCommand dbCommand = _db.GetStoredProcCommand("[EVT].[usp_UC_X_EventBlockInvited_Delete]");
                _db.AddInParameter(dbCommand, "@EventScheduleBlockID", DbType.Int64, eventBlockID);
                deleted = Convert.ToInt64(_db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                _logger.InsertLog("EventPlayerInvitationDAL", "DeleteAllEventInvitations", ex);
            }

            return deleted;
        }

        #endregion

        #endregion

        /// <summary>
        /// Get Player Info
        /// </summary>
        /// <param name="str_UniversalPlayerID"></param>
        /// <returns></returns>
        public DataSet getPlayerInfo(string str_UniversalPlayerID)
        {
            DataSet dsComp = new DataSet();
            try
            {
                DbCommand dbCommand = _db.GetStoredProcCommand("USP_UC_PL_Player_Get");
                _db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.AnsiString, str_UniversalPlayerID);
                if (str_UniversalPlayerID != "")
                {

                    dsComp = _db.ExecuteDataSet(dbCommand);
                }


            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("getPlayerInfo", "EventPlayerInvitationDAL", ex.Message);
            }

            return dsComp;
        }
    }
}

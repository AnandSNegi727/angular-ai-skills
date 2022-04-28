#region Namespaces
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Configuration;
using Entity;
using ATI.Loyalty.Common.Authentication;
using Microsoft.Practices.EnterpriseLibrary.Data;
using HA.Flex.DAL;
using HA.HALo.WebApp.Entity;
using ATI.Loyalty.Common.Shared;

#endregion Namespaces
namespace BUSINESS.DAL
{
    public class PlayerHostDetailDAL
    {
        #region Variables, Properties & Objects
        readonly Database _db;
        readonly LogDAL _logger;
        #endregion

        #region Constructor
        /// <summary>
        ///     Initializes a new instance of this class.
        /// </summary>
        public PlayerHostDetailDAL()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            _db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            _logger = new LogDAL();
        }
        #endregion

        #region CRUD Operations

        /// <summary>
        /// Get Player Host Information 
        /// </summary>
        /// <param name="universalPlayerID"></param>
        /// <returns></returns>
        public DataSet GetPlayerHostInfo(string universalPlayerID)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                DbCommand dbCommand = _db.GetStoredProcCommand("USP_UC_PL_PlayerHostInfo_Get");
                _db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.AnsiString, universalPlayerID);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                _logger.InsertLog("PlayerHostDetailDAL", "GetPlayerHostInfo", ex);
            }
            return ds;
        }

        /// <summary>
        /// Select a single record from UC_PL_PlayerHost 
        /// </summary>
        /// <param name="playerID"></param>
        /// <returns></returns>
        public DataSet GetPlayerHost(long playerID)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                DbCommand dbCommand = _db.GetStoredProcCommand("USP_UC_PL_PlayerHost_Get");
                _db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerID);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                _logger.InsertLog("PlayerHostDetailDAL", "GetPlayerHost", ex);
            }
            return ds;
        }

        /// <summary>
        /// Different from GetPlayerHost in that this method gets hosts with active locations
        /// </summary>
        /// <param name="playerID"></param>
        /// <returns></returns>
        public DataSet GetPlayerHostByPlayerID(long playerID)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                DbCommand dbCommand = _db.GetStoredProcCommand("USP_UC_PL_PlayerHost_GetByPlayerID");
                _db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerID);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                _logger.InsertLog("PlayerHostDetailDAL", "GetPlayerHostByPlayerID", ex);
            }
            return ds;
        }

        /// <summary>
        /// Get All active Player Type Definition
        /// </summary>
        /// <returns></returns>
        public DataSet GetPlayerTypeDefinition()
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                DbCommand dbCommand = _db.GetStoredProcCommand("usp_UC_X_PlayerTypeDefinition_GetActive");
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                _logger.InsertLog("PlayerHostDetailDAL", "GetPlayerTypeDefinition", ex);
            }
            return ds;
        }

        public long PlayerHost_Insert(long playerId, long playerTypeId, bool doNotReassign, string createdBy)
        {
            long saved = 1;
            DbCommand dbCommand = _db.GetStoredProcCommand("usp_UC_PL_PlayerHost_Insert");
            _db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerId);
            _db.AddInParameter(dbCommand, "@PlayerTypeID", DbType.Int64, playerTypeId);
            _db.AddInParameter(dbCommand, "@DoNotReassign", DbType.AnsiString, doNotReassign);
            _db.AddInParameter(dbCommand, "@CreatedBy", DbType.AnsiString, createdBy);
            try
            {
                saved = (long)_db.ExecuteScalar(dbCommand);
               
            }
            catch (Exception ex)
            {
                _logger.InsertLog("PlayerHostDetailDAL", "PlayerHost_Insert", ex);
                saved = 0;
            }
            return saved;
        }

        public long PlayerHost_Update(long Id, long playerId, long playerTypeId, bool doNotReassign, string updatedBy)
        {
            long updated = 1;
            DbCommand dbCommand = _db.GetStoredProcCommand("usp_UC_PL_PlayerHost_Update");
            _db.AddInParameter(dbCommand, "@ID", DbType.Int64, Id);
            _db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerId);
            _db.AddInParameter(dbCommand, "@PlayerTypeID", DbType.Int64, playerTypeId);
            _db.AddInParameter(dbCommand, "@DoNotReassign", DbType.AnsiString, doNotReassign);
            _db.AddInParameter(dbCommand, "@UpdatedBy", DbType.AnsiString, updatedBy);
            try
            {
                var obj = _db.ExecuteScalar(dbCommand);
            }
            catch (Exception ex)
            {
                _logger.InsertLog("PlayerHostDetailDAL", "PlayerHost_Update", ex);
                updated = 0;
            }
            return updated;
        }

        public long PlayerHostDetail_Insert(long playerHostId, long hostId, long? sourcePropertyID, string userId, string authorizerID)
        {
            long saved = 1;
            DbCommand dbCommand = _db.GetStoredProcCommand("usp_UC_PL_PlayerHostDetail_Insert");
            _db.AddInParameter(dbCommand, "@PlayerHostID", DbType.Int64, playerHostId);
            _db.AddInParameter(dbCommand, "@HostID", DbType.Int64, hostId);
            _db.AddInParameter(dbCommand, "@Active", DbType.AnsiString, true);
            _db.AddInParameter(dbCommand, "@source", DbType.String, StaticGlobalValues._source);
            _db.AddInParameter(dbCommand, "@sourcePropertyID", DbType.Int64, sourcePropertyID);
            _db.AddInParameter(dbCommand, "@userId", DbType.String, userId);
            _db.AddInParameter(dbCommand, "@authorizerID", DbType.String, authorizerID);
            _db.AddInParameter(dbCommand, "@transactionDate", DbType.DateTime, DateTime.Now);
            try
            {
                var obj = long.TryParse(Convert.ToString(_db.ExecuteScalar(dbCommand)), out saved);
            }
            catch (Exception ex)
            {
                _logger.InsertLog("PlayerHostDetailDAL", "PlayerHostDetail_Insert", ex);
                saved = 0;
            }
            return saved;
        }

        public long PlayerHostDetail_Delete(long Id, long? sourcePropertyID, string userId, string authorizerID, long PlayerID)
        {
            long saved = 1;
            DbCommand dbCommand = _db.GetStoredProcCommand("USP_UC_PL_PlayerHostDetail_Delete");
            _db.AddInParameter(dbCommand, "@ID", DbType.Int64, Id);
            _db.AddInParameter(dbCommand, "@source", DbType.String, StaticGlobalValues._source);
            _db.AddInParameter(dbCommand, "@sourcePropertyID", DbType.Int64, sourcePropertyID);
            _db.AddInParameter(dbCommand, "@userId", DbType.String, userId);
            _db.AddInParameter(dbCommand, "@authorizerID", DbType.String, authorizerID);
            _db.AddInParameter(dbCommand, "@transactionDate", DbType.DateTime, DateTime.Now);
            _db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, PlayerID);
            try
            {
                var obj = _db.ExecuteScalar(dbCommand);
                
            }
            catch (Exception ex)
            {
                _logger.InsertLog("PlayerHostDetailDAL", "PlayerHostDetail_Delete", ex);
                saved = 0;
            }
            return saved;
        }

        public DataSet GetPlayerHostUnassigned(long playerID)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                DbCommand dbCommand = _db.GetStoredProcCommand("USP_UC_PL_PlayerHostDetail_GetUnassigned");
                _db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerID);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                _logger.InsertLog("PlayerHostDetailDAL", "GetPlayerHostUnassigned", ex);
            }
            return ds;
        }

        public DataSet GetAllPlayerHostHist(long playerID)
        {
            var ds = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            try
            {
                DbCommand dbCommand = _db.GetStoredProcCommand("USP_UC_PL_PlayerHostDetailHist_GetAll");
                _db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerID);
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                _logger.InsertLog("PlayerHostDetailDAL", "GetAllPlayerHostHist", ex);
            }
            return ds;
        }


        #endregion CRUD Operations

        #region 
        private List<AutoAssign> ReadAutoAssign(IDataReader dataReader)
        {
            List<AutoAssign> lstOutlet = new List<AutoAssign>();
            if (dataReader != null)
            {
                while (dataReader.Read())
                {
                    AutoAssign objOutlet = new AutoAssign();
                    objOutlet.ID = DataParser.GetSafeLong(dataReader, "ID", 0);
                    objOutlet.Name = DataParser.GetSafeString(dataReader, "Name", string.Empty);
                    objOutlet.ID1 = DataParser.GetSafeLong(dataReader, "ID1", 0);
                    lstOutlet.Add(objOutlet);
                }
            }
            return lstOutlet;
        }
        public List<AutoAssign> getAllAutoAssign(long playerid)
        {
            List<AutoAssign> lstOutlet = new List<AutoAssign>();
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("USP_playerhostautoreassignment_List");
            if (playerid != 0)
            {
                db.AddInParameter(dbCommand, "@playerid", DbType.Int64, playerid);
            }
            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    lstOutlet = ReadAutoAssign(dataReader);
                }
            }
            catch (Exception ex)
            {
                _logger.InsertLog("PlayerHostDetailDAL", "getAllAutoAssign", ex);
            }

            return lstOutlet;
        }
        public bool CreateAutoAssign(long playerid, string OutletList, string updatedBy)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory(); 
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB); 
            DbCommand dbCommand = db.GetStoredProcCommand("dbo.USP_UC_pl_playerhostautoreassignment_InsAndUpdate");
            int ret = 0;

            db.AddInParameter(dbCommand, "playerid", DbType.Int64, playerid);
            db.AddInParameter(dbCommand, "OutletList", DbType.String, OutletList);
            db.AddInParameter(dbCommand, "updatedBy", DbType.String, updatedBy);

            try
            {
                ret = db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                string err = ex.Message;
            }

            return (ret > 0);
        }
        #endregion
    }
}

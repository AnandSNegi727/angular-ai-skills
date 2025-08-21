using System;
using System.Data;
using System.Data.Common;
using ATI.Loyalty.Common.Business.Manager.Class;
using GiftPointsRedemptionClient.Common;
using GiftPointsRedemptionClient.Entities;
using ATI.Loyalty.Common.Shared;
using Microsoft.Practices.EnterpriseLibrary.Data;
using ATI.Loyalty.Common.Shared.Enum;

namespace GiftPointsRedemptionClient.DAL
{
    /// <summary>
    /// Player Info Data Access Layer
    /// </summary>
    public class PlayerDal
    {
        /// <summary>
        /// The database
        /// </summary>
        #region Variables, Properties & Objects
        static readonly DatabaseProviderFactory factory = new DatabaseProviderFactory();
        static readonly Database Db = factory.Create(GlobalConstants.OasisLoyaltyDB);
        #endregion

        /// <summary>
        /// Find Player
        /// </summary>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <returns></returns>
        public static PlayerInfo FindPlayer(string universalPlayerId)
        {
            var info = new PlayerInfo();
            try
            {
                DbCommand dbCommand = Db.GetStoredProcCommand("awa.usp_UC_PL_PlayerInfo_Get");
                Db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.AnsiString, universalPlayerId);                
                var ds = Db.ExecuteDataSet(dbCommand);
                if(ds != null && ds.Tables[0]!=null && ds.Tables[0].Rows.Count > 0)
                {
                    info.PlayerId = Convert.ToInt64(ds.Tables[0].Rows[0]["PlayerID"]);
                    info.PlayerName = ds.Tables[0].Rows[0]["PlayerName"].ToString();
                    info.UniversalPlayerId = universalPlayerId;
                    info.IsPlayerExclued = false;
                    info.IsPlayerQualified = IsPlayerEventsQualified(universalPlayerId);
                    info.IsPlayerLoaded = true;
                    info.PropertyID = GetPlayerProperty(info.PlayerId);
                }            
            }
            catch (Exception ex)
            {
                info.IsPlayerLoaded = false;
                ErrorLoggerDal.ErrorLog("FindPlayer", "GiftPointsRedemptionClient.PlayerDAL", ex.Message);
            }
            return info;
        }

        /// <summary>
        /// Is Player Qualified for any event
        /// </summary>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <returns>
        ///   <c>true</c> if [is player events qualified] [the specified universal player identifier]; otherwise, <c>false</c>.
        /// </returns>
        private static bool IsPlayerEventsQualified(string universalPlayerId)
        {
            bool _out = false;
            try
            {
                DbCommand dbCommand = Db.GetStoredProcCommand("awa.usp_UC_PL_GetPlayerEvents");
                Db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.AnsiString, universalPlayerId);
                var ds = Db.ExecuteDataSet(dbCommand);
                if (ds != null && ds.Tables[0].Rows.Count > 0)
                    _out = true;
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("IsPlayerEventsQualified", "GiftPointsRedemptionClient.PlayerDAL", ex.Message);
            }
            return _out;
        }

        /// <summary>
        /// Determines whether [is player dap] [the specified player identifier].
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <param name="errorMessage">The error message.</param>
        /// <returns>
        ///   <c>true</c> if [is player dap] [the specified player identifier]; otherwise, <c>false</c>.
        /// </returns>
        public static bool IsPlayerRestricted(long PlayerID, out string errorMessage )
        {
            bool _IsPlayerRestricted = false;
            ExclusionManager exclusionManager = new ExclusionManager(GlobalConstants.OasisLoyaltyDB);
            var playerRestriction = exclusionManager.GetPlayerRestriction(App.PropertyId, PlayerID, Restrictions.RedeemPrize);
            if (playerRestriction != null)
            {
                _IsPlayerRestricted = playerRestriction.IsRestricted;
            }

            errorMessage = _IsPlayerRestricted ? string.Format(GlobalConstants.CONFIGURABLE_EXCLUSION_MESSAGE, playerRestriction.ExclusionPlan?.ExclusionPlanName) : string.Empty;

            return _IsPlayerRestricted;
        }

        /// <summary>
        /// Determines whether [is player deceased] [the specified player identifier].
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns>
        ///   <c>true</c> if [is player deceased] [the specified player identifier]; otherwise, <c>false</c>.
        /// </returns>
        public static bool IsPlayerDeceased(long PlayerID)
        {
            bool result = false;

            DbCommand dbCommand = Db.GetStoredProcCommand("USP_UC_PL_Player_CheckDeceasedFlag");
            try
            {
                if (PlayerID != 0)
                {
                    Db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, PlayerID);
                    result = Convert.ToBoolean(Db.ExecuteScalar(dbCommand));
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("IsPlayerDeceased", "GiftPointsRedemptionClient", ex.Message);
                return false;
            }

            return result;
        }

        /// <summary>
        /// Determines whether [is player merge victim] [the specified player identifier].
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns>
        ///   <c>true</c> if [is player merge victim] [the specified player identifier]; otherwise, <c>false</c>.
        /// </returns>
        public static bool IsPlayerMergeVictim(long PlayerID)
        {
            bool isVictim = false;

            DbCommand dbCommand = Db.GetStoredProcCommand("dbo.USP_UC_Player_IsVictim");

            try
            {
                Db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, PlayerID);

                isVictim = Convert.ToBoolean(Db.ExecuteScalar(dbCommand));
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("IsPlayerMergeVictim", "GiftPointsRedemptionClient.PlayerDAL", ex.Message);
                return false;
            }

            return isVictim;
        }

        /// <summary>
        /// Determines whether [is player archived] [the specified player identifier].
        /// </summary>
        /// <param name="PlayerID">The player identifier.</param>
        /// <returns>
        ///   <c>true</c> if [is player archived] [the specified player identifier]; otherwise, <c>false</c>.
        /// </returns>
        public static bool IsPlayerArchived(long PlayerID, long defaultPropertyId = 0)
        {
            bool isArchived = false;
            var dt = new DataTable();

            DbCommand dbCommand = Db.GetStoredProcCommand("dbo.usp_PlayerLastActivity_sel");
            try
            {
                Db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, PlayerID);
                Db.AddInParameter(dbCommand, "@PropertyID", DbType.Int64, defaultPropertyId);
                dt = Db.ExecuteDataSet(dbCommand).Tables[0];

                if ((dt?.Rows?.Count ?? 0) > 0)
                {
                    isArchived = string.IsNullOrEmpty(Convert.ToString(dt.Rows[0]["Archived"])) ? false : Convert.ToBoolean(dt.Rows[0]["Archived"].ToString());
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("IsPlayerArchived", "GiftPointsRedemptionClient.PlayerDAL", ex.ToString());
                return false;
            }

            return isArchived;
        }
        /// <summary>
        /// Get Property Id by Player Id
        /// </summary>
        /// <param name="playerID"></param>
        /// <returns></returns>
        public static long GetPlayerProperty(long playerID)
        {
            DataSet dsResult = new DataSet();
            long propertyId = 0;
            DbCommand dbCommand = Db.GetStoredProcCommand("usp_UC_Played_Properties_Universal_Player_ID_Get");
            try
            {
                if (playerID != 0)
                {
                    Db.AddInParameter(dbCommand, "@PlayerID", DbType.Int64, playerID);
                    dsResult = Db.ExecuteDataSet(dbCommand);
                    if (dsResult != null && dsResult.Tables.Count > 0 && dsResult.Tables[0].Rows.Count > 0)
                    {
                        propertyId = Convert.ToInt64(dsResult.Tables[0].Rows[0]["PropertyID"].ToString());
                    }
               }                  
            }
            catch (Exception ex)
            {
                ErrorLoggerDal.ErrorLog("GetPlayerProperty", "GetPlayerProperty", ex.ToString());
               
            }
            return propertyId;
        }
    }
}
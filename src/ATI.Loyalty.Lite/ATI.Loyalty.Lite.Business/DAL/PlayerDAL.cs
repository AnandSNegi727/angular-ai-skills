using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Lite.Business.DAL.Interfaces;
using ATI.Loyalty.Lite.Entity;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Reflection;
using System.Transactions;
using HALo.SideCar.Business;
using System.Collections.Generic;

namespace ATI.Loyalty.Lite.Business.DAL
{
    public class PlayerDAL : IPlayerDAL
    {
        static string _connectionString = ConfigurationManager.ConnectionStrings["HALo.SideCar.Business.Properties.Settings.HALOCOREDEVConnectionString"].ConnectionString;


        #region // Adjust Player Tier

        /// <summary>
        /// Adjusts the player tier.
        /// </summary>
        /// <param name="playerID">The playerID identifier.</param>
        /// <param name="tierID">The tier identifier.</param>
        /// <param name="reasonID">The reason identifier.</param>
        /// <param name="locktypeID">The locktype identifier.</param>
        /// <param name="txtdate">The txtdate.</param>
        /// <param name="strUserName">Name of the string user.</param>
        /// <param name="sourcePropertyID">The source property identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="authorizerID">The authorizer identifier.</param>
        /// <param name="propCode">The property code.</param>
        /// <returns></returns>
        public long AdjustPlayerTier(long playerID, long tierID, long? reasonID, long? locktypeID, DateTime? txtdate, string strUserName, long? sourcePropertyID, string userId, string authorizerID, string propCode = null)
        {
            LogInfo($"Request Received for Adjust Player Tier for playerId - {playerID}", MethodBase.GetCurrentMethod().Name);
            long ret = 1;

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    using (SqlCommand command = new SqlCommand())
                    {
                        command.Connection = conn;
                        command.CommandText = "dbo.usp_TierManualAdjust_mrg";
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddWithValue("@PlayerID", playerID);
                        command.Parameters.AddWithValue("@TierID", tierID);
                        command.Parameters.AddWithValue("@TierLockTypeID", locktypeID);
                        if (reasonID != 0) command.Parameters.AddWithValue("@TierReasonID", reasonID);
                        if (txtdate != null) command.Parameters.AddWithValue("@GiftExpireDate", txtdate);
                        command.Parameters.AddWithValue("@UpdatedDate", DateTime.Now);
                        command.Parameters.AddWithValue("@Source", GlobalConstants.OasisLoyaltyLiteApp);
                        command.Parameters.AddWithValue("@PropertyID", sourcePropertyID);
                        command.Parameters.AddWithValue("@UserName", userId);
                        command.Parameters.Add(new SqlParameter("@returnvalue", SqlDbType.BigInt) { Direction = ParameterDirection.ReturnValue });
                        using (TransactionScope scope = new TransactionScope())
                        {
                            conn.Open();
                            ret = Convert.ToInt64(command.ExecuteScalar());
                            scope.Complete();
                            conn.Close();
                            LogInfo($"Request Completed for Adjust Player Tier for playerId - {playerID}", MethodBase.GetCurrentMethod().Name);
                        }

                    }

                }
            }
            catch (Exception ex)
            {
                ret = -1;
                LogError(ex, ex.Message, $" {MethodBase.GetCurrentMethod().ReflectedType.Name}.{MethodBase.GetCurrentMethod().Name}");

            }
            return ret;
        }

        #endregion


        /// <summary>
        /// Gets the player group participation flags.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <returns></returns>
        public List<PlayerGroupParticipationFlags> GetPlayerGroupParticipationFlags(long playerId, DateTime todayDate, bool active)
        {
            List<PlayerGroupParticipationFlags> lstPlayerGroupFlags = new List<PlayerGroupParticipationFlags>();

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    using (SqlCommand command = new SqlCommand())
                    {
                        command.Parameters.AddWithValue("@PlayerID", playerId);
                        command.Parameters.AddWithValue("@EndDate", todayDate);
                        command.Parameters.AddWithValue("@Active", active);
                        command.Connection = conn;
                        command.Connection.Open();
                        command.CommandText = "Player.usp_GroupMasterByPlayer_sel";
                        command.CommandType = CommandType.StoredProcedure;
                        using (IDataReader dataReader = command.ExecuteReader())
                        {
                            while (dataReader != null && dataReader.Read())
                            {
                                bool result = false;
                                DateTime dateTime = DateTime.MinValue;
                                lstPlayerGroupFlags.Add(
                                    new PlayerGroupParticipationFlags()
                                    {
                                        IsEarner = bool.TryParse(dataReader["IsEarner"].ToString(), out result) ? result : false,
                                        IsRedeemer = bool.TryParse(dataReader["IsRedeemer"].ToString(), out result) ? result : false,
                                        GroupMasterID = int.TryParse(dataReader["GroupMasterID"].ToString(), out int groupMasterId) ? groupMasterId : -1,
                                        GroupName = dataReader["GroupName"]?.ToString(),
                                        GroupTypeName = dataReader["GroupTypeName"]?.ToString(),
                                        EndDate = DateTime.TryParse(dataReader["GroupEndDate"].ToString(), out dateTime) ? dateTime : DateTime.MinValue,
                                        StartDate = DateTime.TryParse(dataReader["GroupStartDate"].ToString(), out dateTime) ? dateTime : DateTime.MinValue,
                                    }
                                 );
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogError(ex, ex.Message, $" {MethodBase.GetCurrentMethod().ReflectedType.Name}.{MethodBase.GetCurrentMethod().Name}");
            }
            return lstPlayerGroupFlags;
        }





        #region  // Logging 

        private static void LogInfo(string message, string methodName)
        {
            ATILoyaltyLiteDataAccess.logEvent(new EventLogInfo
            {
                Message = message,
                MethodName = MethodBase.GetCurrentMethod().Name
            });
        }

        private static void LogError(Exception ex, string message, string logType)
        {
            ErrorLogInfo objErr = new ErrorLogInfo
            {
                Active = true,
                LogDate = DateTime.Now,
                LogMessage = message,
                LogType = logType,
                SourceType = "HALo.SideCar",

            };

            ATILoyaltyLiteDataAccess.LogError(objErr);
        }

        #endregion


    }
}

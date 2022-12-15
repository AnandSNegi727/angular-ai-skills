using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Doorman.Common.Constants;
using ATI.Loyalty.Doorman.Common.Entity;

namespace ATI.Loyalty.Doorman.Client.Model
{
    public class DoormanModel
    {
        /// <summary>
        /// Logins the specified user name.
        /// </summary>
        /// <param name="userName">Name of the user.</param>
        /// <param name="password">The password.</param>
        /// <param name="domain">The domain.</param>
        /// <param name="locationID">The location identifier.</param>
        /// <param name="IpAddress">The ip address.</param> 
        /// <returns></returns>
        public static LoginResponse Login(string userName, string password, string domain, long locationID,string IpAddress = null)
        {
            try
            {
                using (DoormanClient.DoormanServiceClient client = new DoormanClient.DoormanServiceClient())
                {
                    return client.Login(userName, password, domain, locationID,IpAddress);
                }
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Inserts the overriding log.
        /// </summary>
        /// <param name="strIPAddress">The string ip address.</param>
        /// <param name="strComments">The string comments.</param>
        /// <param name="strSupervisorLogin">The string supervisor login.</param>
        /// <param name="strLoginUserName">Name of the string login user.</param>
        /// <param name="strNewValue">The string new value.</param>
        /// <param name="strOriginalValue">The string original value.</param>
        /// <param name="lnPlayerID">The ln player identifier.</param>
        /// <param name="lnPropertyID">The ln property identifier.</param>
        /// <param name="StrCreatedBy">The string created by.</param>
        /// <param name="transactionID">The transaction identifier.</param>
        /// <param name="reasonID">The reason identifier.</param>
        /// <param name="passwordUsed">The password used.</param>
        /// <param name="overrideTypeId">The override type identifier.</param>
        /// <returns></returns>
        public static long InsertOverridingLog(string strIPAddress, string strComments, string strSupervisorLogin, string strLoginUserName, string strNewValue,
        string strOriginalValue, long lnPlayerID, long lnPropertyID, string StrCreatedBy, long transactionID, long? reasonID, long? passwordUsed, long? overrideTypeId)
        {
            try
            {
                using (DoormanClient.DoormanServiceClient client = new DoormanClient.DoormanServiceClient())
                {
                    return client.InsertOverridingLog(strIPAddress, strComments, strSupervisorLogin, strLoginUserName, strNewValue, strOriginalValue, lnPlayerID, lnPropertyID, StrCreatedBy, transactionID, reasonID, passwordUsed, overrideTypeId);
                }
            }
            catch
            {
                return 0;
            }
        }

        /// <summary>
        /// Gets the player information.
        /// </summary>
        /// <param name="playerUniversalID">The player universal identifier.</param>
        /// <param name="doormanId">The Doorman identifier.</param>
        /// <param name="LoggedInUser">The logged in user.</param>
        /// <returns></returns>
        public static PlayerInfoResponse GetPlayerInfo(string playerUniversalID, long doormanId, string LoggedInUser = null)
        {
            try
            {
                using (DoormanClient.DoormanServiceClient client = new DoormanClient.DoormanServiceClient())
                {
                    return client.GetPlayerInfo(playerUniversalID, doormanId, LoggedInUser);
                }
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Gets the guest information.
        /// </summary>
        /// <param name="primaryUID">The primary uid.</param>
        /// <param name="guestUID">The guest uid.</param>
        /// <param name="doormanId">The Doorman identifier.</param>
        /// <returns></returns>
        public static PlayerInfoResponse GetGuestInfo(string primaryUID, string guestUID, long doormanId)
        {
            try
            {
                using (DoormanClient.DoormanServiceClient client = new DoormanClient.DoormanServiceClient())
                {
                    return client.GetGuestInfo(primaryUID, guestUID, doormanId);
                }
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Redeems the Doorman entry.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns></returns>
        public static RedeemResponse RedeemDoormanEntry(RedeemRequest request, AdjustmentRequests adjustmentRequest)
        {
            try
            {
                using (DoormanClient.DoormanServiceClient client = new DoormanClient.DoormanServiceClient())
                {
                    return client.RedeemDoormanEntry(request, adjustmentRequest);
                }
            }
            catch(Exception)
            {
                return null;
            }
        }

        /// <summary>
        /// Gets the universal identifier from legacy.
        /// </summary>
        /// <param name="legacyCardNumber">The legacy card number.</param>
        /// <returns></returns>
        public static string GetUniversalIdFromLegacy(string legacyCardNumber)
        {
            string universalPlayerId = string.Empty;

            try
            {
                string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings[GlobalConstants.OasisLoyaltyDB].ConnectionString;

                int playerId = 0;

                if (!int.TryParse(legacyCardNumber, out playerId))
                {
                    universalPlayerId = string.Empty;
                }
                else if (playerId > 0)
                {
                    using (SqlConnection connect = new SqlConnection(connectionString))
                    {
                        using (SqlCommand command = new SqlCommand("[PATRON].[USP_ExternalIdNameByPlayerId_Sel]", connect))
                        {
                            command.CommandType = CommandType.StoredProcedure;
                            command.Parameters.AddWithValue("@iPlayerID", playerId);
                            connect.Open();

                            SqlDataReader reader = command.ExecuteReader();
                            while (reader.Read())
                            {
                                if (reader.GetString(1).ToUpper().Equals("UNIVERSALCARD"))
                                {
                                    universalPlayerId = reader.GetString(0);
                                    break;
                                }
                            }

                            reader.Close();
                            reader.Dispose();
                        }
                    }
                }
            }
            catch (Exception)
            {
                universalPlayerId = string.Empty;
            }

            return universalPlayerId;
        }

        /// <summary>
        /// Gets the type of the o verride.
        /// </summary>
        /// <param name="overrideTypeId">The override type identifier.</param>
        /// <returns></returns>
        public static OverrideInfo GetOVerrideType(long overrideTypeId)
        {
            try
            {
                using (DoormanClient.DoormanServiceClient client = new DoormanClient.DoormanServiceClient())
                {
                    return client.GetOVerrideType(overrideTypeId);
                }
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Voids the trips.
        /// </summary>
        /// <param name="tripNumbers">The trip numbers.</param>
        /// <param name="overrideInfo">The override information.</param>
        /// <returns></returns>
        public static bool VoidTrips(List<long> tripNumbers, OverrideLogInfo overrideInfo)
        {
            try
            {
                using (DoormanClient.DoormanServiceClient client = new DoormanClient.DoormanServiceClient())
                {
                    client.VoidTrip(tripNumbers.ToArray(), overrideInfo);
                }
            }
            catch
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// Denies the Doorman trip.
        /// </summary>
        /// <param name="doormanId">The Doorman identifier.</param>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="reason">The reason.</param>
        /// <param name="createdBy">The created by.</param>
        /// <returns></returns>
        public static bool DenyDoormanTrip(long? doormanId, long? playerId, string reason, string createdBy)
        {
            bool result = false;
            try
            {
                using (DoormanClient.DoormanServiceClient client = new DoormanClient.DoormanServiceClient())
                {
                    result = client.DenyDoormanTrip(doormanId, playerId, reason, createdBy);
                }
            }
            catch
            {

            }

            return result;
            
        }

        ///// <summary>
        ///// Void the Doorman entry for buckets.
        ///// </summary>
        ///// <param name="request">The request.</param>
        ///// <returns></returns>
        public static bool VoidDoormanEntry(AdjustmentRequests adjustmentRequest, OverrideLogInfo overrideInfo)
        {
            try
            {
                using (DoormanClient.DoormanServiceClient client = new DoormanClient.DoormanServiceClient())
                {
                  return client.VoidDoormanEntry(adjustmentRequest, overrideInfo);
                }
            }
            catch (Exception)
            {
                return false;
            }
           
        }
    }
}

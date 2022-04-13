using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HA.HALo.Lounge.Common.Entity;
using System.Data.SqlClient;
using System.Data;

namespace HA.HALo.Lounge.Client.Model
{
    public class LoungeModel
    {
        public static LoginResponse Login(string userName, string password, string domain, long locationID)
        {
            try
            {
                using (ATI.Loyalty.Doorman.Client.LoungeClient.LoungeServiceClient client = new ATI.Loyalty.Doorman.Client.LoungeClient.LoungeServiceClient())
                {
                    return client.Login(userName, password, domain, locationID);
                }
            }
            catch
            {
                return null;
            }
        }

        public static PlayerInfoResponse GetPlayerInfo(string playerUniversalID, long loungeID)
        {
            try
            {
                using (LoungeClient.LoungeServiceClient client = new LoungeClient.LoungeServiceClient())
                {
                    return client.GetPlayerInfo(playerUniversalID, loungeID);
                }
            }
            catch
            {
                return null;
            }
        }

        public static RedeemResponse RedeemLoungeEntry(RedeemRequest request)
        {
            try
            {
                using (LoungeClient.LoungeServiceClient client = new LoungeClient.LoungeServiceClient())
                {
                    return client.RedeemLoungeEntry(request);
                }
            }
            catch
            {
                return null;
            }
        }

        public static string GetUniversalIdFromLegacy(string legacyCardNumber)
        {
            string universalPlayerId = string.Empty;

            try
            {
                string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["LegacyLookup"].ConnectionString;

                int playerId = 0;

                if (!int.TryParse(legacyCardNumber, out playerId))
                {
                    universalPlayerId = string.Empty;
                }
                else if (playerId > 0)
                {
                    string sqlcheck = "[PATRON].[USP_ExternalIdNameByPlayerId_Sel]";

                    using (SqlConnection connect = new SqlConnection(connectionString))
                    {
                        using (SqlCommand command = new SqlCommand(sqlcheck, connect))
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
    }
}

using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Practices.EnterpriseLibrary.Data;
using BalanceLookupWidgetForms.Entity;
using System.Data.Common;
using System.Data;
using ATI.Loyalty.Lookup.Forms.Properties;

namespace BalanceLookupWidgetForms.DAL
{
    public class ATIDAL
    {
        /// <summary>
        /// The database
        /// </summary>
        public static Database db { get; set; } = null;

        /// <summary>
        /// Initializes the <see cref="ATIDAL"/> class.
        /// </summary>
        static ATIDAL()
        {
            db = InitializeDB();
        }

        private static Database InitializeDB()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            return factory.Create("WinOasisConnection");
        }

        /// <summary>
        /// Usps the external identifier name by player identifier sel.
        /// </summary>
        /// <param name="playerid">The playerid.</param>
        /// <returns></returns>
        public static List<ExternalIDName> usp_ExternalIDNameByPlayerID_sel(int playerid)
        {
            List<ExternalIDName> list = new List<ExternalIDName>();

            DbCommand dbCommand = db.GetStoredProcCommand("[Patron].[usp_ExternalIDNameByPlayerID_sel]");

            db.AddInParameter(dbCommand, "@iPlayerID", System.Data.DbType.Int32, playerid);

            try
            {
                var reader = db.ExecuteReader(dbCommand);

                while (reader.Read())
                {
                    var data = new ExternalIDName
                    {
                        ExternalID = reader.GetString(reader.GetOrdinal("ExternalID")),
                        Name = reader.GetString(reader.GetOrdinal("Name"))
                    };

                    list.Add(data);
                }

                reader.Close();

            }
            catch (Exception)
            {
                throw;
            }

            return list;
        }

        /// <summary>
        /// Usps the player identifier by external identifier sel.
        /// </summary>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        /// <returns></returns>
        public static int usp_PlayerIDByExternalID_sel(string universalPlayerId)
        {
            var settings = new Settings();

            int playerId = 0;

            DbCommand dbCommand = db.GetStoredProcCommand("[Patron].[usp_PlayerIDByExternalID_sel]");

            db.AddInParameter(dbCommand, "@iExternalID", DbType.String, universalPlayerId);
            db.AddInParameter(dbCommand, "@iExternalTypeName", DbType.String, settings.ExternalIDName);
            db.AddOutParameter(dbCommand, "@oPlayerID", DbType.Int32, 4);

            try
            {
                db.ExecuteNonQuery(dbCommand);
                playerId = (int)db.GetParameterValue(dbCommand, "@oPlayerID");
            }
            catch (Exception)
            {
                throw;
            }

            return playerId;
        }
    }
}
using System.Collections.Generic;
using System.Linq;
using Microsoft.Practices.EnterpriseLibrary.Data;
using BalanceLookupWidget.Entity;

namespace BalanceLookupWidget.DAL
{
    public class ATIDAL
    {
        public static Database db { get; set; } = null;

        static ATIDAL()
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            db = factory.Create("WinOasisConnection");
        }

        public static List<ExternalIDName> usp_ExternalIDNameByPlayerID_sel(int playerid)
        {
            IRowMapper<ExternalIDName> rowMapper = MapBuilder<ExternalIDName>.MapAllProperties().Build();
            var list = db.ExecuteSprocAccessor("[Patron].[usp_ExternalIDNameByPlayerID_sel]", rowMapper, playerid).ToList();
            return (List<ExternalIDName>)list;
        }
    }
}
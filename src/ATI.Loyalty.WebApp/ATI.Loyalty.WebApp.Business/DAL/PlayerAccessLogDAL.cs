using BUSINESS.Utitlity;
using ATI.Loyalty.WebApp.Business;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUSINESS.DAL
{
    public class PlayerAccessLogDAL
    {
        #region Variables, Properties & Objects
        private const string XCCnnString = "LoyaltyConnString";
        #endregion

        /// <summary>
        /// Insert Prize Criterias
        /// </summary>
        /// <param name="eventPrizeCriterias"></param>
        public static void InsertPlayerAccessLog(string userName, long userProperty, string universalPlayerID)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(XCCnnString);
            DbCommand dbCommand = null;

            dbCommand = db.GetStoredProcCommand("usp_UC_L_PlayerAccessLog_Insert");
            try
            {
                db.AddInParameter(dbCommand, "@UserName", DbType.String, userName);
                db.AddInParameter(dbCommand, "@UserProperty", DbType.Int64, userProperty);
                db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.String, universalPlayerID);
                db.ExecuteNonQuery(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertPlayerAccessLog", "PlayerAccessLogDAL", ex.Message);
            }
        }
    }
}
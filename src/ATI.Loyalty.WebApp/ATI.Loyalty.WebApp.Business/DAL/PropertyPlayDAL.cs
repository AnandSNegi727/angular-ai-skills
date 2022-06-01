using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.Common;
using Microsoft.Practices.EnterpriseLibrary.Data;
using BUSINESS.Interfaces;

namespace ATI.Loyalty.WebApp.Business
{
    public class PropertyPlayDAL: IPropertyPlayDAL
    {
        #region GetpropertyPlay

        /// <summary>
        /// Gets the property play.
        /// </summary>
        /// <param name="PlayerId">The player identifier.</param>
        /// <returns></returns>
        public DataSet GetPropertyPlay(long PlayerId)
        {
            DataSet dsPropertyPlay = new DataSet();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand Dbcmd = db.GetStoredProcCommand("USP_UC_PL_PropPlay_GetByPlayerId");
            if (PlayerId > 0)
                db.AddInParameter(Dbcmd, "PlayerID", DbType.Int64, PlayerId);
            else
                db.AddInParameter(Dbcmd, "PlayerID", DbType.Int64, DBNull.Value);
            try
            {
                dsPropertyPlay = db.ExecuteDataSet(Dbcmd);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPropertyPlay", "PropertyPlayDAL", ex.Message);
            }
            return dsPropertyPlay;
        }

        /// <summary>
        /// Validates the property configuration.
        /// </summary>
        /// <param name="StrPropertyList">The string property list.</param>
        /// <param name="lnPlayerId">The ln player identifier.</param>
        /// <param name="StrConfigCode">The string configuration code.</param>
        /// <returns></returns>
        public bool ValidatePropertyConfig(string StrPropertyList, long lnPlayerId, string StrConfigCode)
        {
            DataSet dsPropertyPlay = new DataSet();
            bool blFlag = false;
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand Dbcmd = db.GetStoredProcCommand("USP_UC_X_PROPCONFIG_VALIDATE");
            db.AddInParameter(Dbcmd, "PropertyList", DbType.String, StrPropertyList);
            db.AddInParameter(Dbcmd, "PlayerId", DbType.Int64, lnPlayerId);
            db.AddInParameter(Dbcmd, "ConfigCode", DbType.String, StrConfigCode);
            try
            {
                dsPropertyPlay = db.ExecuteDataSet(Dbcmd);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ValidatePropertyConfig", "PropertyPlayDAL", ex.Message);
            }
            blFlag = Convert.ToBoolean(dsPropertyPlay.Tables[0].Rows[0][0]);
            return Convert.ToBoolean(dsPropertyPlay.Tables[0].Rows[0][0]);
        }
        #endregion
    }
}
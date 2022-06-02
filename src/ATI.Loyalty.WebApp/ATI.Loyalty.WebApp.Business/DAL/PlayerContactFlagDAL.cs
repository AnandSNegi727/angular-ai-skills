using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data.Common;
using System.Data;
using ATI.Loyalty.WebApp.Utitlity;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;

namespace BUSINESS.DAL
{
    public class PlayerContactFlagDAL
    {
        public static PlayerContactFlagInfo GetPlayerContactFlags(long playerId)
        {
            PlayerContactFlagInfo lstObjPlayerContactFlagInfo = new PlayerContactFlagInfo();
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_Player_Flags_Get");

            db.AddInParameter(dbCommand, "@PlayerID", DbType.String, playerId);

            try
            {
                using (IDataReader dataReader = db.ExecuteReader(dbCommand))
                {
                    while (dataReader.Read())
                    {
                        lstObjPlayerContactFlagInfo.MailOK = DataParser.GetSafeBool(dataReader, "MailOK", false);
                        lstObjPlayerContactFlagInfo.EmailOK = DataParser.GetSafeBool(dataReader, "EmailOK", false);
                        lstObjPlayerContactFlagInfo.CallOK = DataParser.GetSafeBool(dataReader, "CallOK", false);
                        lstObjPlayerContactFlagInfo.SMSOK = DataParser.GetSafeBool(dataReader, "SMSOK", false);
                        lstObjPlayerContactFlagInfo.SocialOK = DataParser.GetSafeBool(dataReader, "SocialOK", false);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPlayerContactFlags", "PlayerContactFlagDAL", ex.Message);
            }

            return lstObjPlayerContactFlagInfo;
        }
    }
}
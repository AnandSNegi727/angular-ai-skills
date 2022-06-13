using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ATI.Loyalty.Lite.Entity;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data.Common;
using System.Data;
using HALo.SideCar.Business;


namespace ATI.Loyalty.Lite.Business
{
    public class PushEnrollmentManager
    {
        public static PushEnrollmentData GetPushEnrollmentData(string universalPlayerID)
        {
            var data = new PushEnrollmentData();

            try
            {
                ATILoyaltyLiteDataAccess.logEvent(new EventLogInfo { Message = "getting property list for push enrollment data " + universalPlayerID,  MethodName = "GetPushEnrollmentData" });

                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_NotPlayed_Properties");
                db.AddInParameter(dbCommand, "@UniversalPlayerID", DbType.String, universalPlayerID);

                using (var reader = db.ExecuteReader(dbCommand))
                {
                    while (reader.Read())
                    {
                        var prop = new propertyIdDet();

                        prop.PropertyID = reader.GetInt64(0);
                        prop.PropertyName = reader.GetString(1);

                        data.Properties.Add(prop);
                    }
                    reader.Close();
                }
                ATILoyaltyLiteDataAccess.logEvent(new EventLogInfo { Message = String.Format( "player {0} enrollment list; count {1}", universalPlayerID, data.Properties.Count), MethodName = "GetPushEnrollmentData" });
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.Message;
                objErr.LogType = "PushEnrollmentManager.GetPushEnrollmentData";
                objErr.SourceType = "HALo.SideCar";

                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return data;
        }

        public static bool PushEnrollment(string universalPlayerId, propertyIdDet property)
        {
            try
            {
                ATILoyaltyLiteDataAccess.logEvent(new EventLogInfo { Message = "Force enrolling player " + universalPlayerId + " to property " + property.PropertyName,  MethodName = "PushEnrollment" });

                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
                DbCommand dbCommand = db.GetStoredProcCommand("USP_UC_PL_ForceEnrollPlayer");
                db.AddInParameter(dbCommand, "@UnivPlayerID", DbType.String, universalPlayerId);
                db.AddInParameter(dbCommand, "@PropertyID", DbType.Int32, property.PropertyID);

                db.ExecuteScalar(dbCommand);

                ATILoyaltyLiteDataAccess.logEvent(new EventLogInfo { Message = String.Format( "player {0} enrollment sent to property {1}", universalPlayerId, property.PropertyName), MethodName = "PushEnrollment" });
            }
            catch (Exception ex)
            {
                ErrorLogInfo objErr = new ErrorLogInfo();
                objErr.Active = true;
                objErr.LogDate = DateTime.Now;
                objErr.LogMessage = ex.Message;
                objErr.LogType = "PushEnrollmentManager.PushEnrollment";
                objErr.SourceType = "HALo.SideCar";

                ATILoyaltyLiteDataAccess.LogError(objErr);
            }
            return true;
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data.Common;
using ATI.Loyalty.WebApp.Entity;
using System.Data;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Utitlity;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.Common.Shared;

namespace ATI.Loyalty.WebApp.Business
{
    public class FormDAL
    {
       #region GetCompDetails

        public static DataSet GetFormTemplate(long? FormID=null)
        {
            DataSet dsFormTemplate = new DataSet();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);                
                DbCommand dbCommand = db.GetStoredProcCommand("usp_UC_X_Form_Get");
                if (FormID.HasValue)
                {
                    db.AddInParameter(dbCommand, "@FormId", DbType.Int64, FormID.Value);
                }
                dsFormTemplate = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetFormTemplate", "FormDAL", ex.Message);
            }
            return dsFormTemplate;
        }

        public static string DapAuthorizationJs(OverRideType id, bool secodaryAuth)
        {
            try
            {
                OverrideDAL overridedal = new OverrideDAL();
                var one = overridedal.GetUC_X_OverrideTypeList(Convert.ToInt64(id))[0];                
                if (one.ShowComment || one.ShowPassword || one.ShowReason)
                {
                    if (secodaryAuth)
                    {
                        return "parent.NewAuthentication" + string.Format("({0},{1},{2},{3},{4},{5},{6},{7});", one.OverrideTypeId, one.ShowPassword, one.ShowReason, one.ShowComment, one.RequirePassword, one.RequireReason, one.RequireComment, true).ToLower();
                    }
                    else
                    {
                        return "parent.NewAuthentication" + string.Format("({0},{1},{2},{3},{4},{5},{6},{7});", one.OverrideTypeId, one.ShowPassword, one.ShowReason, one.ShowComment, one.RequirePassword, one.RequireReason, one.RequireComment, false).ToLower();
                    }
                    
                }
                else
                {
                    return string.Empty;
                }
            }
            catch { }
            return string.Empty;
        }

        public static string OverrideJS(OverRideType id)
        {
            try
            {
                OverrideDAL overridedal = new OverrideDAL();
                var one = overridedal.GetUC_X_OverrideTypeList(Convert.ToInt64(id))[0];
                if (one.ShowComment || one.ShowPassword || one.ShowReason)
                    return "parent.showSecAuthorizeModalPopup" + string.Format("({0},{1},{2},{3},{4},{5},{6},{7});", one.OverrideTypeId, one.ShowPassword, one.ShowReason, one.ShowComment, one.RequirePassword, one.RequireReason, one.RequireComment, one.IsVisibleSecondaryUserAuthorization ? one.IsActiveSecondaryUserAuthorization : false).ToLower();
                else
                    return string.Empty;
            }
            catch { }
            return string.Empty;
        }

        public static int InsertOverridingLog(string strIPAddress, string strComments, string strSupervisorLogin, string strLoginUserName, string strNewValue,
           string StrOriginalValue, long lnPlayerID, long lnPropertyID, OverRideType lnOverrideTypeId, string StrCreatedBy, long transactionID, long? reasonID, long? passwordUsed)
        {
            DatabaseProviderFactory factory = new DatabaseProviderFactory();
            Database db = factory.Create(ATI.Loyalty.Common.Shared.GlobalConstants.PennDB);
            DbCommand dbCommand = null;

            dbCommand = db.GetStoredProcCommand("UC_L_OverrideLog_Ins");
            try
            {

                db.AddInParameter(dbCommand, "@IPAddress", DbType.String, strIPAddress);
                db.AddInParameter(dbCommand, "@Comments", DbType.String, strComments);
                db.AddInParameter(dbCommand, "@SupervisorLogin", DbType.String, strSupervisorLogin);
                db.AddInParameter(dbCommand, "@LoginUserName", DbType.String, strLoginUserName);
                db.AddInParameter(dbCommand, "@NewValue", DbType.String, strNewValue);
                db.AddInParameter(dbCommand, "@OriginalValue", DbType.String, StrOriginalValue);
                db.AddInParameter(dbCommand, "@PlayerId", DbType.Int64, lnPlayerID);
                db.AddInParameter(dbCommand, "@PropertyId", DbType.Int64, lnPropertyID);
                db.AddInParameter(dbCommand, "@OverrideTypeId", DbType.Int64, Convert.ToInt64(lnOverrideTypeId));
                db.AddInParameter(dbCommand, "@CreatedBy", DbType.String, StrCreatedBy);
                if (transactionID != 0) db.AddInParameter(dbCommand, "@TransactionID", DbType.Int64, transactionID);
                if (reasonID != null || reasonID != 0) db.AddInParameter(dbCommand, "@ReasonID", DbType.Int64, reasonID);
                if (passwordUsed != null) db.AddInParameter(dbCommand, "@PasswordUsed", DbType.Boolean, passwordUsed);
                int iret = 0;
                iret = db.ExecuteNonQuery(dbCommand);
                return iret;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InsertOverridingLog", "FormDAL", ex.Message);
                return 0;
            }
        }

        public static DataSet LNG_USP_UC_X_ReasonCode_Get()
        {
            DataSet ds = new DataSet();
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database db = factory.Create(GlobalConstants.LOYALTYCONNSTRING);
                DbCommand dbCommand = db.GetStoredProcCommand("LNG.USP_UC_X_ReasonCode_Get");
                ds = db.ExecuteDataSet(dbCommand);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("LNG_USP_UC_X_ReasonCode_Get", "FormDAL", ex.Message);
            }
            return ds;
        }

        public static long? longornull(object obj)
        {
            if (obj == null) return null;
            else return Convert.ToInt64(obj);
        }

        #endregion
    }
}
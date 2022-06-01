using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.Common.Shared;

namespace ATI.Loyalty.WebApp
{
    public partial class DapDeleteConfirmation : System.Web.UI.Page
    {
        private SessionInfo _objSessionInfo;
        private int DapDeleteReturnId
        {
            get
            {
                if (Session["DapDeleteReturnId"] != null)
                {
                    return (int)Session["DapDeleteReturnId"];
                }
                else
                {
                    return 0;
                }
            }
            set
            {
                Session["DapDeleteReturnId"] = value;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["str_UniversalPlayerID"] != null)
                {
                    List<PlayerInfo> lstPlayerInfo = new List<PlayerInfo>();
                    lstPlayerInfo = PlayerDAL.getPlayerInfo(Convert.ToString(Session["str_UniversalPlayerID"]));

                    if (lstPlayerInfo.Count > 0)
                    {
                        lblplayerName.Text = lstPlayerInfo[0].MIDDLENAME;
                        lblUnivId.Text = lstPlayerInfo[0].IdentificationValue;
                    }
                }
                if (!IsPostBack)
                    Session["DapDeleteReturnId"] = null;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "DapDeleteConfirmation", ex.Message);
            }
        }

        protected void Page_Unload(object sender, EventArgs e)
        {
            //Session["DapDeleteReturnId"] = null;
        }

        protected void btnOk_Click(object sender, EventArgs e)        {
            try
            {

                DoTierPoint();

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnOk_Click", "DapDeleteConfirmation", ex.Message);
            }
        }
        private void DoTierPoint()
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "PlayerDash", "doTimerDashTierPoint();", true);

        }
        protected void hdnLnkTier_Click(object sender, EventArgs e)
        {
            PlayerFunction func = Session["PlayerFunction"] as PlayerFunction;
            if (func != null && func.PlayerFunctionType == OverRideType.DeleteDAP && func.Authorized && func.PlayerID == Session["PlayerId"] as string)
            {
                DeleteDap();
            }
        }

        private void DeleteDap()
        {
            try
            {
                string connect = ConfigurationManager.ConnectionStrings[GlobalConstants.HALOCoreCnnString].ToString();

                if (Session["PlayerId"] != null)
                {
                    ConfigDetailsManager objConfigDetailsManager = new ConfigDetailsManager();
                    string timeOut = objConfigDetailsManager.GetConfigDetails(StaticGlobalInfo.objConfigInfo.CONNTIMEOUT);
                    if (timeOut == string.Empty)
                    {
                        timeOut = "0";
                    }

                    DisassosciatedPersonsManager ObjDissAssoP = new DisassosciatedPersonsManager();
                    _objSessionInfo = (SessionInfo)Session["UserSessionData"];
                    long? sourcePropertyID = Session["DefaultProp"] != null ? Convert.ToInt64(Session["DefaultProp"]) : (long?)null;
                    DapDeleteReturnId = ObjDissAssoP.DeleteDAPAccount(Convert.ToInt64(Session["PlayerId"]), StaticGlobalInfo.objConfigInfo.DapDeletePropertyId, Convert.ToString(Session["username"]), Convert.ToString(Session["AuthComments"]), Convert.ToInt32(timeOut), connect, sourcePropertyID, _objSessionInfo.LoginName, null);
                    if (DapDeleteReturnId == 1)
                        lblStatus.Text = "Processed Successfully";
                    else
                        lblStatus.Text = "This process did not complete successfully, Please contact IT.";

                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "PlayerDash", "DisplayStatus();", true);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("DeleteDap", "DapDeleteConfirmation", ex.Message);
            }
        }
        protected void btnStatusOk_Click(object sender, ImageClickEventArgs e)
        {
            Session["PlayerFunction"] = null;
            if (DapDeleteReturnId == 1)
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "PlayerDash", "Redirect();", true);
            else
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "PlayerDash", "Cancel();", true);

            Session["DapDeleteReturnId"] = null;
        }


    }
}

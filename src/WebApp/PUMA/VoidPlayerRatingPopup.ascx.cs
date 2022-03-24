using BUSINESS.Manager;
using HA.HALo.WebApp.Business;
using HA.HALo.WebApp.Entity;
using Infragistics.Web.UI.LayoutControls;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HA.HALo.WebApp
{
    public partial class VoidPlayerRatingPopup : System.Web.UI.UserControl
    {
        protected DataRow PlayerRatingRow;
        SessionInfo objGetSessionInfo;
        GroupPermissionInfo objGroupPermission;
        private readonly VoidPlayerRatingManager objVoidPlayerRatingManager = new VoidPlayerRatingManager();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserSessionData"] != null)
            {
                objGetSessionInfo = (SessionInfo)Session["UserSessionData"];
            }

            if (Session["GROUPPERMISSIONS"] != null)
            {
                objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
            }
            if (Session["RatingId"] != null)
            {
                BindData();
            }
        }

        public void BindData()
        {
            
                long RatingId = Convert.ToInt64(Session["RatingId"]);
                DataSet RatingDetails = objVoidPlayerRatingManager.BindRatingDetailsByRatingId(RatingId);
                PlayerRatingRow = RatingDetails.Tables[0].Rows[0];
                ScriptManager.RegisterStartupScript(Page, GetType(), "VoidPlayerRatings", "VoidPlayerPopUp();", true);
            

        }
        protected void btnVoidRating_Click(object sender, EventArgs e)
        {

            if (!objGroupPermission.VPR_ADDVOIDPLAYERRATING)
            {
                const string msg = "User does not have permissions to use this function";
                ScriptManager.RegisterStartupScript(Page, GetType(), "VoidPlayerRatings", "PumaMessage('" + msg + "', 'VoidPlayerRatings');", true);
                return;
            }
            ScriptManager.RegisterStartupScript(Page, GetType(), "VoidPlayerRatings", "CloseVoidPopup();", true);
           
            lblconfirmText.Text = "Are you sure you want to Void Rating?";
            wdgConfiramationPopup.WindowState = DialogWindowState.Normal;
        }

        protected void btnOk_Click(object sender, EventArgs e)
        {
            wdgConfiramationPopup.WindowState = DialogWindowState.Hidden;
            ucOverride.OverrideTypeID = (long)OverRideType.VoidRating;
            if (ucOverride.ShowUI)
            {
                wdgOverride.WindowState = DialogWindowState.Normal;

            }



        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Session["RatingId"] = null;
            ScriptManager.RegisterStartupScript(Page, GetType(), "VoidPlayerRatings", "hideMask();", true);
            wdgConfiramationPopup.WindowState = DialogWindowState.Hidden;
        }

        protected void btnConfirm_Click(object sender, EventArgs e)
        {

        }
        #region Override Pop up

        protected void ucOverride_OnOK(object sender, OverrideEventArgs e)
        {
            try
            {
                long propertyID = 0;
                string propcode = "";
                if (Session["DefaultProp"] != null)
                {
                    PropertyDetailManager propertyDetailManager = new PropertyDetailManager();
                    propertyID = Convert.ToInt64(Session["DefaultProp"]);
                    DataSet ds = propertyDetailManager.GetPropertyByPropID(propertyID);
                    propcode = ds.Tables[0].Rows[0][5].ToString();

                }
                long transactionId = 0;
                long RatingId = Convert.ToInt64(Session["RatingId"]);
                string strUserName = Convert.ToString(objGetSessionInfo.LoginName);
                transactionId = objVoidPlayerRatingManager.VoidRating(RatingId, strUserName);

                objGetSessionInfo = (SessionInfo)Session["UserSessionData"];
                
                string UniversalPlayerId = Convert.ToString(Session["RatingVoidUniversalPlayerId"]);
                long PlayerId = objVoidPlayerRatingManager.GetPlayerID(UniversalPlayerId);
                FormDAL.InsertOverridingLog(Request.UserHostAddress, e.comment, strUserName, strUserName, RatingId.ToString(), "", PlayerId, propertyID, OverRideType.VoidRating, strUserName, transactionId, e.reasonID, e.passEntered);
                wdgOverride.WindowState = DialogWindowState.Hidden;

                Session["RatingId"] = null;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("DoOverrideAction", this.GetType().Name, ex.Message);
            }
        }



        protected void ucOverride_OnCancel(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, GetType(), "VoidPlayerRatings", "hideMask();", true);
            
            ucOverride.OverrideTypeID = (long)OverRideType.VoidRating;
            wdgOverride.WindowState = DialogWindowState.Hidden;
            Session["RatingId"] = null;
        }

        #endregion
    }
}
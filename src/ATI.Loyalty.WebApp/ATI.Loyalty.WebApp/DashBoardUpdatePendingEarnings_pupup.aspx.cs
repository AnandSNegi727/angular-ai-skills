using ATI.Loyalty.WebApp.Business;
using System;
using System.Data;
using System.Web.UI;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.BUSINESS;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Enum;
using ATI.Loyalty.Common.Business.Manager.Interface;
using ATI.Loyalty.Common.Business.Manager.Class;
using ATI.Loyalty.Common.Shared.Entity;
using System.Reflection;

namespace ATI.Loyalty.WebApp
{
    public partial class DashBoardEditPendingEarnings_pupup : System.Web.UI.Page
    {
        #region Variable Declaration
        GroupPermissionInfo _groupPermission;
        IExclusionManager _exclusionManager;
        long _playerId = 0;
        long _propertyId = 0;
        #endregion

        #region Constants
        private const string DEFAULT_PROP = "DefaultProp";
        private const string PLAYER_ID = "PlayerId";
        private const string GROUP_PERMISSIONS = "GROUPPERMISSIONS";
        #endregion

        #region Page Methods
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session[PLAYER_ID] != null)
            {
                _playerId = Convert.ToInt64(Session[PLAYER_ID]);
            }
            if (Session[DEFAULT_PROP] != null)
            {
                _propertyId = Convert.ToInt64(Session[DEFAULT_PROP]);
            }
            if (Session[GROUP_PERMISSIONS] != null)
            {
                _groupPermission = (GroupPermissionInfo)Session[GROUP_PERMISSIONS];
            }
            if (!IsPostBack)
            {
                ddlStatus.Text = string.Empty;
                PlayerFunction func = Session["PlayerFunction"] as PlayerFunction;
                ddlStatus.Text = string.Empty;
                if (func != null && func.PlayerFunctionType == OverRideType.PendingEarnings && func.Authorized &&
                    func.PlayerID == Session["PlayerId"] as string)
                {
                    ddlStatus.SelectedValue = Session["EarningStatus"] as string;
                    HiBucketTypeID.Value = Session["HiBucketTypeID"] as String;
                    HiID.Value = Session["HiID"] as String;
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "PlayerDash",
                        "doTimerDashTierPoint();", true);
                }
                else
                {
                    SessionInfo objSessionInfo = (SessionInfo)Session["UserSessionData"];
                    if (!objSessionInfo.GlobalPrivilege)
                    {

                        lblStatusMessage.Text = "User Not Authorized Due to Player Property Relationship.";

                        Session["flagPop"] = null;
                        Session["AuthAdjust"] = null;
                        Session["linkedplayer"] = null;
                        Session["PlayerFunction"] = null;
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "PlayerDash", "DisplayStatus(" + Convert.ToString(StaticGlobalInfo.objConfigInfo.MSGEXPPERIOD) + ");", true);

                    }
                }
                if (Request.QueryString["BucketTypeId"] != null && Request.QueryString["ID"] != null)
                {
                    HiBucketTypeID.Value = Request.QueryString["BucketTypeId"].ToString();
                    HiID.Value = Request.QueryString["ID"].ToString();
                    hdRatingTypeId.Value = Request.QueryString["RatingTypeId"].ToString();
                    Session["HiID"] = HiID.Value;
                    Session["HiBucketTypeID"] = HiBucketTypeID.Value;
                    fillPendingEarningData();
                }

            }
        }
        /// <summary>
        /// Set Pending Earning detail
        /// </summary>
        public void fillPendingEarningData()
        {
            try
            {
                Int64 BucketTypeID = Convert.ToInt64(HiBucketTypeID.Value);
                Int64 BucketID = Convert.ToInt64(HiID.Value);
                DataSet dsPendingEarning = new DataSet();
                DashBoardTPEarningsManager objDashBoardTPEarningsManager = new DashBoardTPEarningsManager();
                dsPendingEarning = objDashBoardTPEarningsManager.GetPendingEarning(BucketID, BucketTypeID);
                if (dsPendingEarning != null && dsPendingEarning.Tables.Count > 0 && dsPendingEarning.Tables[0].Rows.Count > 0)
                {
                    HiID.Value = Convert.ToString(dsPendingEarning.Tables[0].Rows[0]["ID"]);
                    txtDateTime.Text = Convert.ToDateTime(dsPendingEarning.Tables[0].Rows[0]["EarnedON"]).ToString("MM/dd/yyyy hh:mm tt");
                    txtLocation.Text = Convert.ToString(dsPendingEarning.Tables[0].Rows[0]["PropertyName"]);
                    txtTransactionType.Text = Convert.ToString(dsPendingEarning.Tables[0].Rows[0]["TransactionTypeName"]);
                    txtEarnedOn.Text = Convert.ToDateTime(dsPendingEarning.Tables[0].Rows[0]["EarnedON"]).ToString("MM/dd/yyyy");
                    txtValue.Text = String.Format("{0:0.00}", dsPendingEarning.Tables[0].Rows[0]["Value"]);
                    ddlStatus.SelectedValue = Convert.ToString(dsPendingEarning.Tables[0].Rows[0]["Status"]);
                }
                else
                {
                    // Error Message;
                }
                //TransactionTypeName
            }
            catch
            {
                // Error Message;
            }
        }
        /// <summary>
        /// Authorize Pending Earning Status Change
        /// </summary>
        /// <returns></returns>
        protected void btnStatusOk_Click(object sender, EventArgs e)
        {
            Session["AuthAdjust"] = null;
            Session["linkedplayer"] = null;
            if (Session["PlFunFlag"] != null && Convert.ToBoolean(Session["PlFunFlag"]))
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "PlayerDash", "Success();", true);
                Session["PlayerTierFlag"] = true;
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "PlayerDash", "Cancel();", true);
                Session["PlFunFlag"] = null;
            }

        }
        protected void btnOk_Click(object sender, EventArgs e)
        {
            Session["EarningStatus"] = ddlStatus.SelectedValue;
            long ratingTypeId = Convert.ToInt64(hdRatingTypeId.Value);
            PlayerRestriction playerRestriction = GetPlayerRestriction(_playerId, _propertyId, ratingTypeId, _groupPermission.DAPOVERRIDE);
            if (_groupPermission.VOIDPENDINGEARN == false && ddlStatus.SelectedValue == "V")
            {
                lblStatus.Text = "User Don't have permission to edit status";

            }
            else if (_groupPermission.PROCESSPENDINGEARN == false && ddlStatus.SelectedValue == "P")
            {
                lblStatus.Text = "User Don't have permission to edit status";
            }
            else if (ddlStatus.SelectedValue == "P" && playerRestriction.IsRestricted && playerRestriction.ExclusionPlan != null)
            {
                lblStatus.Text = string.Format(GlobalConstants.CONFIGURABLE_EXCLUSION_MESSAGE, playerRestriction.ExclusionPlan.ExclusionPlanName);
            }
            else if ((_groupPermission.PROCESSPENDINGEARN && ddlStatus.SelectedValue == "P") || (_groupPermission.VOIDPENDINGEARN && ddlStatus.SelectedValue == "V"))
            {
                int flag = AuthorizePlayer();
                if (flag < 0)
                {
                    lblStatus.Text = "This process did not complete successfully, Please contact IT.";

                }
            }
        }
        protected void hdnLnkPlayer_Click(object sender, EventArgs e)
        {
            try
            {
                UpdatePendingEarningStatus();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("hdnLnkPlayer_Click", "LinkPlayer_Popup", ex.Message);
            }
        }
        /// <summary>
        /// Change Status function 
        /// </summary>
        /// <summary>
        ///  Edit Status function call after authorization
        /// </summary>
        protected void Cancel_Click(object sender, EventArgs e)
        {
            //btnCancel.Visible = false;
            Session["flagPop"] = null;
            Session["CurrentAction"] = null;
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "PlayerDash", "Cancel();", true);
        }
        #endregion

        #region Private Methods
        private PlayerRestriction GetPlayerRestriction(long playerId, long propertyId, long ratingTypeId, bool dapOverride)
        {
            Restrictions restriction;
            try
            {
                _exclusionManager = new ExclusionManager(GlobalConstants.HALOCoreCnnString);
                restriction = _exclusionManager.ResolveRestrictionFromRatingTypeId(ratingTypeId);
                return _exclusionManager.GetPlayerRestriction(propertyId, playerId, restriction, DateTime.Now, dapOverride);
            }
            catch(Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
                return new PlayerRestriction() { IsRestricted = false };
            }
        }
        private int AuthorizePlayer()
        {
            DataSet dsfun = new DataSet();

            int ret = 0;

            try
            {
                dsfun.Clear();
                string _GroupList = string.Empty;
                if (Session["ADGroupList"] != null)
                {
                    _GroupList = Convert.ToString(Session["ADGroupList"]);
                }
                GroupPermissionManager objGroupPermissionManager = new GroupPermissionManager();
                GroupPermissionInfo objGroupPermissionInfo = new GroupPermissionInfo();
                objGroupPermissionInfo = objGroupPermissionManager.GetFilteredGroupPermissions(_GroupList, Convert.ToBoolean(Session[GlobalConstants.IsRestrictedPermission]));
                DataSet dtPermission = objGroupPermissionManager.GetFunctionPermissionswithPwdComments(_GroupList);

                if (dtPermission.Tables.Count > 0)
                    if (dtPermission.Tables[0].Rows.Count > 0)
                        Session["Authority"] = dtPermission.Tables[0];


                if (objGroupPermissionInfo.PROCESSPENDINGEARN || objGroupPermissionInfo.VOIDPENDINGEARN)
                {
                    ret = 1;
                    Session["CurrentAction"] = "PendingEarnings";
                    //btnOk.Visible = false;
                    PlayerFunction func = new PlayerFunction() { Authorized = false, FunctionValue1 = "", FunctionValue2 = "", PlayerID = (Session["PlayerId"] as string), PlayerFunctionType = OverRideType.PendingEarnings };
                    string js = FormDAL.OverrideJS(OverRideType.PendingEarnings);
                    if (js != string.Empty)
                    {

                        Session["PlayerFunction"] = func;
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "Timer", js, true);
                    }
                    else
                    {
                        Session["AuthComments"] = null;
                        Session["AuthReason"] = null;
                        Session["AuthPassword"] = null;
                        UpdatePendingEarningStatus();
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("AuthorizePlayer", "LinkPlayer_Popup", ex.Message);
            }
            return ret;
        }
        private void UpdatePendingEarningStatus()
        {

            try
            {
                string status = Session["EarningStatus"] as string;
                if (Session["GROUPPERMISSIONS"] != null)
                {
                    _groupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                }
                if (_groupPermission.VOIDPENDINGEARN == false && status == "V")
                {
                    ddlStatus.Text = "User Don't have permission to edit status";

                }
                else if (_groupPermission.PROCESSPENDINGEARN == false && status == "P")
                {
                    ddlStatus.Text = "User Don't have permission to edit status";
                }
                else if ((_groupPermission.PROCESSPENDINGEARN && status == "P") || (_groupPermission.VOIDPENDINGEARN && status == "V"))
                {
                    EditStatus();

                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("AdjustPlayer", "LinkPlayer_Popup", ex.Message);
            }
            finally
            {

                Session["AuthAdjust"] = null;
                Session["flagPop"] = null;
                Session["CurrentAction"] = null;
                Session["PlayerFunction"] = null;
                //Session["CurrentAction"] = null;

                ScriptManager.RegisterStartupScript(Page, this.GetType(), "PlayerDash", "DisplayStatus(" + Convert.ToString(StaticGlobalInfo.objConfigInfo.MSGEXPPERIOD) + ");", true);

            }
        }
        private void EditStatus()
        {

            SessionInfo objSessionInfo = new SessionInfo();
            objSessionInfo = (SessionInfo)Session["UserSessionData"];
            string strUserName = Convert.ToString(objSessionInfo.LoginName);
            long propertyID = Convert.ToInt64(Session["DefaultProp"]);

            Int64 BucketTypeID = Convert.ToInt64(HiBucketTypeID.Value);
            Int64 BucketID = Convert.ToInt64(HiID.Value);
            DashBoardTPEarningsManager objDashBoardTPEarningsManager = new DashBoardTPEarningsManager();
            int UpdateStatus = objDashBoardTPEarningsManager.UpdatePendingEarningStatus(BucketTypeID, BucketID, Session["EarningStatus"] as string);

            if (UpdateStatus > 0)
            {
                FormDAL.InsertOverridingLog(Request.UserHostAddress, Session["AuthComments"] as string, strUserName, strUserName, "", "", Convert.ToInt64(Session["PlayerId"]), propertyID, OverRideType.Linkplayer, strUserName, UpdateStatus, FormDAL.longornull(Session["AuthReason"]), FormDAL.longornull(Session["AuthPassword"]));
                lblStatusMessage.Text = "Status Update to " + ddlStatus.SelectedItem.Text + " Successfully.";

                //ScriptManager.RegisterStartupScript(Page, this.GetType(), "PlayerDash", "parent.RefreshPendingEarningPage();", true);
                Session["PlFunFlag"] = true;
            }
            else
            {
                lblStatus.Text = "This process did not complete successfully, Please contact IT.";
            }
        }
        #endregion
    }
}
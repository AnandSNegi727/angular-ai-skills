using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.Common.Business.Manager.Class;
using ATI.Loyalty.Common.Business.Manager.Interface;
using BUSINESS;
using BUSINESS.DAL;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.BUSINESS;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Enum;

namespace ATI.Loyalty.WebApp
{
    public partial class LinkPlayer_Popup : BasePage
    {
        #region Variable Declarations
        long playerID = 0;
        PlayerManager objPlayerManager = new PlayerManager();
        readonly PlayerLinkTypeDAL _playerLinkTypeDal = new PlayerLinkTypeDAL();
        IExclusionManager _exclusionManager;
        GroupPermissionInfo objGroupPermissionInfo = new GroupPermissionInfo();
        long _propertyId = 0;
        private const string DEFAULT_PROP = "DefaultProp";
        /// <summary>
        /// The object session information
        /// </summary>
        private SessionInfo objSessionInfo = null;
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["GROUPPERMISSIONS"] != null)
            {
                objGroupPermissionInfo = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
            }
            if (Session[DEFAULT_PROP] != null)
            {
                _propertyId = Convert.ToInt64(Session[DEFAULT_PROP]);
            }
            if (this.ValidatePageOnInitialization("LINKPLAYER", "LINK PLAYER", ref objSessionInfo, ref objGroupPermissionInfo, CommonPopup))
            {
                if (!IsPostBack)
                {
                    try
                    {
                        lblMessage.Text = string.Empty;
                        btnPlayerAdjust.Enabled = false;
                        PlayerFunction func = Session["PlayerFunction"] as PlayerFunction;
                        if (func != null && func.PlayerFunctionType == OverRideType.Linkplayer && func.Authorized && func.PlayerID == Session["PlayerId"] as string)
                        {
                            //ddlLinkedPlayer.SelectedValue = Convert.ToString(Session["linkedplayer"]);
                            //ddlReason.SelectedValue = Convert.ToString(Session["reasonID"]);
                            imgStopTier.Visible = true;
                            btnPlayerAdjust.Visible = false;
                            txtLinkedPlayer.Enabled = false;
                            ScriptManager.RegisterStartupScript(Page, this.GetType(), "PlayerDash", "doTimerDashTierPoint();", true);
                        }
                        else
                        {
                            btnPlayerAdjust.Visible = true;
                            PropertyPlayManager ObjMgr = new PropertyPlayManager();
                            StringBuilder sbPropPlay = (StringBuilder)Session["LoginProperties"];
                            playerID = Convert.ToInt64(Session["PlayerId"]);
                            SessionInfo objSessionInfo = (SessionInfo)Session["UserSessionData"];

                            if (!objSessionInfo.GlobalPrivilege)
                            {
                                if (!ObjMgr.ValidatePropertyConfig(sbPropPlay.ToString(), playerID, "TierPromotion-Demotion"))
                                {
                                    lblStatus.Text = Localize("UnauthorizedUser");
                                    txtLinkedPlayer.Text = "";
                                    Session["flagPop"] = null;
                                    Session["AuthAdjust"] = null;
                                    Session["linkedplayer"] = null;
                                    Session["PlayerFunction"] = null;
                                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "PlayerDash", "DisplayStatus(" + Convert.ToString(StaticGlobalInfo.objConfigInfo.MSGEXPPERIOD) + ");", true);
                                }
                            }
                        }
                        if (Session["PlayerId"] != null)
                        {
                            playerID = Convert.ToInt64(Session["PlayerId"]);
                            BindLinkReason();
                        }

                    }
                    catch (Exception ex)
                    {
                        ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
                    }
                }
            }
            lblMessage.Text = "";
        }

        private void BindLinkReason()
        {
            DataSet ds = new DataSet();
            ddlLinkType.Items.Clear();
            ListItem lsitem;
            try
            {
                List<PlayerLinkType> playerLinkTypes = new List<PlayerLinkType>();
                DataSet dataSet = _playerLinkTypeDal.GetAllPlayerLinkType();
                if (dataSet != null && dataSet.Tables.Count >= 1)
                {
                    playerLinkTypes = ConversionHelper.ConvertDataTableToList<PlayerLinkType>(dataSet.Tables[0]).OrderBy(x=>x.Name).Where(x => x.Active).ToList();
                }

                if (playerLinkTypes != null && playerLinkTypes.Count > 0)
                {
                    foreach (var row in playerLinkTypes)
                    {
                        lsitem = new ListItem();
                        lsitem.Text = row.Name;
                        lsitem.Value = row.ID.ToString();
                        ddlLinkType.Items.Add(lsitem);
                    }

                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }
        private void FindPlayer(string UniversalPlayerID)
        {
            var ds = new DataSet();
            txtPlayerName.Text = "";
            try
            {
                ds = objPlayerManager.LookupLinkedPlayer(UniversalPlayerID);
                if (ds != null)
                {
                    if (ds.Tables.Count > 0)
                    {
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            foreach (DataRow row in ds.Tables[0].Rows)
                            {
                                txtPlayerName.Text = row["DisplayName"].ToString();
                                txtPlayerStatus.Text = row["TierName"].ToString();
                                hidPlayerID.Value = row["PlayerID"].ToString();
                                Session["linkedplayer"] = row["PlayerID"].ToString();
                            }
                        }
                    }
                }
                btnPlayerAdjust.Enabled = (txtPlayerName.Text != "");
                if (txtPlayerName.Text == "")
                {
                    lblMessage.Text = Localize("NoPlayerFound");
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }

        }

        /// <summary>
        /// Adjust Player Tier
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnPlayerAdjust_Click(object sender, EventArgs e)
        {
            try
            {
                long linkedplayerId = Convert.ToInt64(Session["linkedplayer"]);
                Session["linkTypeid"] = ddlLinkType.SelectedValue;
                if (Convert.ToInt64(Session["PlayerId"]) != linkedplayerId)
                {
                    PlayerRestriction playerRestriction = GetPlayerRestriction(linkedplayerId, _propertyId, Restrictions.LinkUnlinkAccounts, objGroupPermissionInfo.DAPOVERRIDE);
                    DataSet ds = PlayerDAL.VerifyPlayerLinking(Convert.ToInt64(Session["PlayerId"]), linkedplayerId, Convert.ToInt64(ddlLinkType.SelectedValue));
                    if (ds != null && !playerRestriction.IsRestricted)
                    {
                        if (Convert.ToBoolean(ds.Tables[0].Rows.Count == 0))
                        {
                            int flag = AuthorizePlayer();
                            if (flag < 0)
                            {
                                lblMessage.Text = Localize("ProcessNotComplete");
                                txtLinkedPlayer.Text = string.Empty;
                            }
                        }
                        else
                        {
                            lblMessage.Text = Localize("RuleVoilation");
                            Session["linkedplayer"] = null;
                            Session["PlayerFunction"] = null;
                            txtLinkedPlayer.Text = string.Empty;
                            txtPlayerName.Text = string.Empty;
                            txtPlayerStatus.Text = string.Empty;
                            btnPlayerAdjust.Enabled = false;
                        }
                    }
                    else if (playerRestriction.IsRestricted && playerRestriction.ExclusionPlan != null)
                    {
                        lblMessage.Text = string.Format(GlobalConstants.CONFIGURABLE_EXCLUSION_MESSAGE, playerRestriction.ExclusionPlan.ExclusionPlanName);
                        Session["linkedplayer"] = null;
                        Session["PlayerFunction"] = null;
                        txtLinkedPlayer.Text = string.Empty;
                        txtPlayerName.Text = string.Empty;
                        txtPlayerStatus.Text = string.Empty;
                        btnPlayerAdjust.Enabled = false;
                    }
                }
                else
                {
                    lblMessage.Text = Localize("Warning_SameAccount");
                    Session["linkedplayer"] = null;
                    Session["PlayerFunction"] = null;
                    txtLinkedPlayer.Text = string.Empty;
                    txtPlayerName.Text = string.Empty;
                    txtPlayerStatus.Text = string.Empty;
                    btnPlayerAdjust.Enabled = false;
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }
        /// <summary>
        /// AuthorizePlayer
        /// </summary>
        /// <returns></returns>
        private int AuthorizePlayer()
        {
            DataSet dsfun = new DataSet();
            string functionName = string.Empty;
            int ret = 0;
            functionName = "LINKPLAYER";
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
                        Session["Authority"] = dtPermission.Tables[0];//.Select("FunctionName in ('TIERPOINTADJUST','GIFTTIER')");

                if (objGroupPermissionInfo.LINKPLAYER)
                {
                    ret = 1;
                    Session["CurrentAction"] = "LinkPlayer";
                    btnPlayerAdjust.Visible = false;
                    PlayerFunction func = new PlayerFunction() { Authorized = false, FunctionValue1 = "", FunctionValue2 = "", PlayerID = (Session["PlayerId"] as string), PlayerFunctionType = OverRideType.Linkplayer };
                    string js = FormDAL.OverrideJS(OverRideType.Linkplayer);
                    if (js != string.Empty)
                    {
                        Session["PlayerFunction"] = func;
                        //ScriptManager.RegisterStartupScript(Page, this.GetType(), "Timer", js, true);
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "Timer", $"parent.showAuthorizationPopup('{(int)OverRideType.Linkplayer}')", true);

                    }
                    else
                    {
                        Session["AuthComments"] = null;
                        Session["AuthReason"] = null;
                        Session["AuthPassword"] = null;
                        AdjustPlayer();
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
            return ret;
        }

        /// <summary>
        /// Player Adjust Link Button Click
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void hdnLnkPlayer_Click(object sender, EventArgs e)
        {
            try
            {
                AdjustPlayer(OverRideType.Linkplayer.ToString());
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }
        /// <summary>
        /// Adjust Player
        /// </summary>
        private void AdjustPlayer(string str_authorizerID = null)
        {
            long linkedplayerID = 0;
            long LinkTypeID = 0;
            long returnValue = 0;
            SessionInfo objSessionInfo = new SessionInfo();

            try
            {
                linkedplayerID = Convert.ToInt64(Session["linkedplayer"]);
                LinkTypeID = Convert.ToInt64(Session["linkTypeid"]);
                objSessionInfo = (SessionInfo)Session["UserSessionData"];
                string strUserName = Convert.ToString(objSessionInfo.LoginName);
                long propertyID = Convert.ToInt64(Session["DefaultProp"]);

                DataSet dsPlayersToForward = objPlayerManager.UpdateLinkedPlayer(Convert.ToInt64(Session["PlayerId"]), linkedplayerID, true, LinkTypeID, strUserName, propertyID, strUserName, strUserName);
                if (dsPlayersToForward != null && dsPlayersToForward.Tables.Count > 0)
                {
                    returnValue = Convert.ToInt64(dsPlayersToForward.Tables[0].Rows[0][0]);
                    if (returnValue > 0)
                    {
                        FormDAL.InsertOverridingLog(Request.UserHostAddress, Session["AuthComments"] as string, strUserName, strUserName, "", "", Convert.ToInt64(Session["PlayerId"]), propertyID, OverRideType.Linkplayer, strUserName, returnValue, FormDAL.longornull(Session["AuthReason"]), FormDAL.longornull(Session["AuthPassword"]));
                        lblStatus.Text = Localize("SuccessMsg");
                        Session["PlFunFlag"] = true;
                        if (dsPlayersToForward.Tables[1] != null && dsPlayersToForward.Tables[1].Rows.Count > 0)
                        {
                            long loginUserId;
                            var loginId = Convert.ToString(HttpContext.Current.Session["LoginUserId"]);
                            long.TryParse(loginId, out loginUserId);
                            DataSet dsNew = new DataSet();
                            dsNew.Tables.Add(dsPlayersToForward.Tables[1].Copy());
                            PublishHelper publishHelper = new PublishHelper();
                            publishHelper.PublishMessageToOutbound(dsNew,string.Empty, loginUserId);
                        }
                    }
                }
                else
                {
                    lblStatus.Text = Localize("ProcessNotComplete");
                }


            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
            finally
            {
                txtLinkedPlayer.Text = "";
                Session["AuthAdjust"] = null;
                Session["flagPop"] = null;
                Session["linkedplayer"] = null;
                Session["reasonID"] = null;
                Session["CurrentAction"] = null;
                Session["PlayerFunction"] = null;
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "PlayerDash", "DisplayStatus(" + Convert.ToString(StaticGlobalInfo.objConfigInfo.MSGEXPPERIOD) + ");", true);

            }

        }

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

        protected void imgStopTier_Click(object sender, EventArgs e)
        {

            imgStopTier.Visible = false;
            btnPlayerAdjust.Visible = true;
            Session["linkedPlayerID"] = null;
            Session["reasonID"] = null;
            Session["flagPop"] = null;
            Session["CurrentAction"] = null;
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "PlayerDash", "dvProgressHide();", true);
        }

        protected void btnLookupPlayer_Click(object sender, ImageClickEventArgs e)
        {
            string externalPlayerID = string.Empty;
            string universalPlayerID = Utitlity.StringModifier.AdjustUniversalPlayerIdLength(txtLinkedPlayer.Text.Trim(), out externalPlayerID);
            FindPlayer(universalPlayerID);
        }

        private PlayerRestriction GetPlayerRestriction(long playerId, long propertyId, Restrictions restriction, bool overrideRestriction)
        {
            _exclusionManager = new ExclusionManager(GlobalConstants.LOYALTYCONNSTRING);
            PlayerRestriction playerRestricted = _exclusionManager.GetPlayerRestriction(propertyId, playerId, restriction, DateTime.Now, overrideRestriction);
            return playerRestricted;
        }
        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }

    }
}

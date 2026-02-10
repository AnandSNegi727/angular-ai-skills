using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.BUSINESS;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.WebApp.Entity;
using BUSINESS;

namespace ATI.Loyalty.WebApp
{
    public partial class UnlinkPlayer_Popup : BasePage
    {
        #region Variables
        long playerID = 0;

        /// <summary>
        /// The object group permission
        /// </summary>
        private GroupPermissionInfo objGroupPermission;

        /// <summary>
        /// The object session information
        /// </summary>
        private SessionInfo objSessionInfo = null;
        #endregion Variables

        PlayerManager objPlayerManager = new PlayerManager();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (this.ValidatePageOnInitialization("UNLINKPLAYER", "UNLINK PLAYER", ref objSessionInfo, ref objGroupPermission, CommonPopup))
            {
                if (!IsPostBack)
                {
                    try
                    {
                        PlayerFunction func = Session["PlayerFunction"] as PlayerFunction;
                        if (func != null && func.PlayerFunctionType == OverRideType.Unlinkplayer && func.Authorized && func.PlayerID == Session["PlayerId"] as string)
                        {
                            //ddlLinkedPlayer.SelectedValue = func.FunctionValue1;
                            imgStopTier.Visible = true;
                            btnPlayerAdjust.Visible = false;
                            ddlLinkedPlayer.Enabled = false;
                            ScriptManager.RegisterStartupScript(Page, this.GetType(), "PlayerDash", "doTimerDashTierPoint();", true);
                        }
                        else
                        {
                            btnPlayerAdjust.Visible = true;
                            PropertyPlayManager ObjMgr = new PropertyPlayManager();
                            StringBuilder sbPropPlay = (StringBuilder)Session["LoginProperties"];
                            playerID = Convert.ToInt64(Session["PlayerId"]);
                            SessionInfo objSessionInfo = (SessionInfo)Session["UserSessionData"];

                            if (objSessionInfo != null && !objSessionInfo.GlobalPrivilege)
                            {
                                if (!ObjMgr.ValidatePropertyConfig(sbPropPlay.ToString(), playerID, "TierPromotion-Demotion"))
                                {
                                    lblStatus.Text = "User Not Authorized Due to Player Property Relationship.";
                                    ddlLinkedPlayer.SelectedIndex = 0;
                                    Session["AuthAdjust"] = null;
                                    Session["PlayerFunction"] = null;
                                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "PlayerDash", "DisplayStatus(" + Convert.ToString(StaticGlobalInfo.objConfigInfo.MSGEXPPERIOD) + ");", true);
                                }
                            }
                        }
                        if (Session["PlayerId"] != null)
                        {
                            playerID = Convert.ToInt64(Session["PlayerId"]);
                            //Session["PlayerId"] = playerID;
                            BindPlayer(playerID);
                            if (func != null && func.FunctionValue1 != null)
                                ddlLinkedPlayer.SelectedValue = func.FunctionValue1;
                        }
                    }
                    catch (Exception ex)
                    {
                        ErrorLoggerDAL.ErrorLog("Page_Load", "UnlinkPlayer_Popup", ex.Message);
                    }
                }
            }
        }
        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }

        private void BindPlayer(long PlayerID)
        {
            DataSet ds = new DataSet();
            ddlLinkedPlayer.Items.Clear();
            ListItem lsitem;
            try
            {
                ds = objPlayerManager.GetLinkedPlayer(PlayerID);
                if (ds != null)
                {
                    if (ds.Tables.Count > 0)
                    {
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            foreach (DataRow row in ds.Tables[0].Rows)
                            {
                                lsitem = new ListItem();
                                lsitem.Text = row["DisplayName"].ToString();
                                lsitem.Value = row["LinkedPlayerID"].ToString();
                                ddlLinkedPlayer.Items.Add(lsitem);
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindPlayer", "UnlinkPlayer_Popup", ex.Message);
            }
            btnPlayerAdjust.Enabled = (ddlLinkedPlayer.Items.Count > 0);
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
                int flag = 0;
                flag = AuthorizePlayer();
                if (flag < 0)
                {
                    //string Msg = "User does not have permissions to use this function";
                    //ScriptManager.RegisterStartupScript(Page, this.GetType(), "Adjust Player Tier", "PumaMessage('" + Msg + "', 'Adjust Player Tier');", true);

                    lblMessage.Text = "This process did not complete successfully, Please contact IT.";

                    ddlLinkedPlayer.SelectedIndex = -1;
                    return;

                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnPlayerAdjust_Click", "UnlinkPlayer_Popup", ex.Message);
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
            functionName = "UNLINKPLAYER";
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

                if (objGroupPermissionInfo.UNLINKPLAYER)
                {
                    ret = 1;
                    Session["CurrentAction"] = "UnlinkPlayer";
                    btnPlayerAdjust.Visible = false;
                    PlayerFunction func = new PlayerFunction() { Authorized = false, FunctionValue1 = ddlLinkedPlayer.SelectedValue, FunctionValue2 = "", PlayerID = Session["PlayerId"] as string, PlayerFunctionType = OverRideType.Unlinkplayer };
                    string js = FormDAL.OverrideJS(OverRideType.Unlinkplayer);
                    if (js != string.Empty)
                    {
                        Session["PlayerFunction"] = func;
                        //ScriptManager.RegisterStartupScript(Page, this.GetType(), "Timer", js, true);
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "Timer", $"parent.showAuthorizationPopup('{(int)OverRideType.Unlinkplayer}')", true);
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
                ErrorLoggerDAL.ErrorLog("AuthorizePlayer", "UnlinkPlayer_Popup", ex.Message);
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
                AdjustPlayer(OverRideType.Unlinkplayer.ToString());
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("hdnLnkPlayer_Click", "UnlinkPlayer_Popup", ex.Message);
            }
        }
        /// <summary>
        /// Adjust Player
        /// </summary>
        private void AdjustPlayer(string str_authorizerID = null)
        {
            //if (hdnPlayer.Value == "0")
            //{
            long linkedplayerID = 0;
            long reasonID = 0;
            long returnValue = 0;
            SessionInfo objSessionInfo = new SessionInfo();

            try
            {
                linkedplayerID = Convert.ToInt64(ddlLinkedPlayer.SelectedValue);
                reasonID = FormDAL.longornull(Session["AuthReason"]) ?? 0;
                objSessionInfo = (SessionInfo)Session["UserSessionData"];
                string strUserName = Convert.ToString(objSessionInfo.LoginName);
                long propertyID = Convert.ToInt64(Session["DefaultProp"]);
                DataSet dsPlayersToForward = objPlayerManager.UpdateLinkedPlayer(Convert.ToInt64(Session["PlayerId"]), linkedplayerID, false, 0, strUserName, propertyID, strUserName, str_authorizerID);
                var bucketInfo = BucketApiHandler.ApiAccess.GetAllExtendedBuckets();
                int pointBucketId = bucketInfo.SingleOrDefault(x => x.IsTierPoints).ID;
                //This need to be removed in future version if required
                objPlayerManager.ProcessTierEvaluation(linkedplayerID, propertyID, pointBucketId, true);              
                if (dsPlayersToForward != null && dsPlayersToForward.Tables.Count > 0)
                {
                    returnValue = Convert.ToInt64(dsPlayersToForward.Tables[0].Rows[0][0]);
                    if (returnValue > 0)
                    {
                        FormDAL.InsertOverridingLog(Request.UserHostAddress, Session["AuthComments"] as string, strUserName, strUserName, "", "", Convert.ToInt64(Session["PlayerId"]), propertyID, OverRideType.Unlinkplayer, strUserName, returnValue, FormDAL.longornull(Session["AuthReason"]), FormDAL.longornull(Session["AuthPassword"]));
                        lblStatus.Text = "Processed Successfully";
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
                    else
                    {
                        lblStatus.Text = "This process did not complete successfully, Please contact IT.";
                    }
                }
                else
                {
                    lblStatus.Text = "This process did not complete successfully, Please contact IT.";
                }


            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("AdjustPlayer", "UnlinkPlayer_Popup", ex.Message);
            }
            finally
            {
                ddlLinkedPlayer.SelectedIndex = 0;
                Session["AuthAdjust"] = null;
                Session["flagPop"] = null;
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
            Session["reasonID"] = null;
            Session["flagPop"] = null;
            Session["CurrentAction"] = null;
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "PlayerDash", "dvProgressHide();", true);
        }

    }
}

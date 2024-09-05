using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.BUSINESS;
using ATI.Loyalty.WebApp.Entity;
using System.Text;
using ATI.Loyalty.Common.Shared;
using System.Web;
using System.Globalization;
using BUSINESS;
using ATI.Loyalty.WebApp.CommonBase;

namespace ATI.Loyalty.WebApp
{
    public partial class AdjustPlayerTier_Popup : BasePage
    {
        #region Private Constants
        private const string FROM_TIER = "FromTier";
        private const string USER_SESSION_DATA = "UserSessionData";
        private const string AUTH_REASON = "AuthReason";
        private const string DEFAULT_PROP = "DefaultProp";
        private const string UNI_PLAYER_ID = "str_UniversalPlayerID";
        private const string PLAYER_FUNCTION = "PlayerFunction";
        private const string FUN_FLAG = "PlFunFlag";
        private const string AUTH_COMMENTS = "AuthComments";
        private const string PLAYER_ID = "PlayerId";
        private const string AUTH_PASSWORD = "AuthPassword";
        private const string PROCESSED_SUCCESSFULLY = "Processed Successfully";
        private const string PROCESS_NOT_COMPLETED = "This process did not complete successfully, Please contact IT.";
        #endregion

        #region Variables
        /// <summary>
        /// The object group permission
        /// </summary>
        private GroupPermissionInfo objGroupPermission;

        /// <summary>
        /// The object session information
        /// </summary>
        private SessionInfo objSessionInfo = null;
        long playerID = 0;
        PlayerManager objPlayerManager = new PlayerManager();
        #endregion Variables

        protected void Page_Load(object sender, EventArgs e)
        {
            if (this.ValidatePageOnInitialization("ADJUSTPLAYERTIER", "ADJUST PLAYER TIER", ref objSessionInfo, ref objGroupPermission, CommonPopup))
            {
                if (!IsPostBack)
                {
                    try
                    {
                        #region Showing Adjust button only on basis of Permission
                        string _GroupList = string.Empty;
                        if (Session["ADGroupList"] != null)
                        {
                            _GroupList = Convert.ToString(Session["ADGroupList"]);
                        }
                        GroupPermissionManager objGroupPermissionManager = new GroupPermissionManager();
                        GroupPermissionInfo objGroupPermissionInfo = new GroupPermissionInfo();
                        objGroupPermissionInfo = objGroupPermissionManager.GetFilteredGroupPermissions(_GroupList, Convert.ToBoolean(Session[GlobalConstants.IsRestrictedPermission]));
                        if (objGroupPermissionInfo.GIFTTIER)
                        {
                            btnPlayerAdjust.Visible = true;
                        }
                        else
                        {
                            btnPlayerAdjust.Visible = false;
                        }
                        #endregion

                        PlayerFunction func = Session["PlayerFunction"] as PlayerFunction;
                        if (func != null && func.PlayerFunctionType == OverRideType.Adjustplayertier && func.Authorized && func.PlayerID == Session["PlayerId"] as string)
                        {
                            ddlTier.SelectedValue = func.FunctionValue1;
                            ddlLockType.SelectedValue = func.FunctionValue2;
                            txtToDayMSK.Text = func.FunctionValue3;
                            ScriptManager.RegisterStartupScript(Page, this.GetType(), "PlayerDash", "doTimerDashTierPoint();", true);
                        }
                        else
                        {
                            PropertyPlayManager ObjMgr = new PropertyPlayManager();
                            StringBuilder sbPropPlay = (StringBuilder)Session["LoginProperties"];
                            playerID = Convert.ToInt64(Session["PlayerId"]);
                            SessionInfo objSessionInfo = (SessionInfo)Session["UserSessionData"];

                            if (!objSessionInfo.GlobalPrivilege)
                            {
                                if (!ObjMgr.ValidatePropertyConfig(sbPropPlay.ToString(), playerID, "TierPromotion-Demotion"))
                                {
                                    lblStatus.Text = "User Not Authorized Due to Player Property Relationship.";
                                    ddlTier.SelectedIndex = 0;
                                    txtToDayMSK.Text = "";
                                    Session["PlayerFunction"] = null;
                                    Session["FromTier"] = null;
                                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "PlayerDash", "DisplayStatus(" + Convert.ToString(StaticGlobalInfo.objConfigInfo.MSGEXPPERIOD) + ");", true);
                                }
                            }
                        }

                        if (Session["PlayerId"] != null)
                        {
                            playerID = Convert.ToInt64(Session["PlayerId"]);
                            BindTier(playerID);
                            BindTierLockType();
                            BindTierGift(playerID);
                            dvLockPanel.Visible = (ddlLockType.SelectedItem.Text == "None") ? false : true;
                        }
                    }
                    catch (Exception ex)
                    {
                        ErrorLoggerDAL.ErrorLog("Page_Load", "AdjustPlayerTier_Popup", ex.Message);
                    }
                }
            }
            CultureInfo CultureInfo = new CultureInfo(HttpContext.Current.Request.UserLanguages[0]);
            hdnDateFormat.Value = CultureInfo?.DateTimeFormat?.ShortDatePattern.Replace('d','D');
        }


        //private void BindTierReason()
        //{
        //    DataSet ds = new DataSet();
        //    ddlReason.Items.Clear();
        //    ListItem lsitem;
        //    try
        //    {
        //        ds = objPlayerManager.GetTierReasonLookup();
        //        if (ds != null)
        //        {
        //            if (ds.Tables.Count > 0)
        //            {
        //                if (ds.Tables[0].Rows.Count > 0)
        //                {
        //                    foreach (DataRow row in ds.Tables[0].Rows)
        //                    {
        //                        lsitem = new ListItem();
        //                        lsitem.Text = row["TierReason"].ToString();
        //                        lsitem.Value = row["ID"].ToString();
        //                        ddlReason.Items.Add(lsitem);
        //                    }
        //                }
        //            }
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLoggerDAL.ErrorLog("BindTierReason", "AdjustPlayerTier_Popup", ex.Message);
        //    }

        //}
        private void BindTierLockType()
        {
            DataSet ds = new DataSet();
            ddlLockType.Items.Clear();
            ListItem lsitem;
            try
            {
                ds = objPlayerManager.GetTierLockTypeLookup();
                if (ds != null)
                {
                    if (ds.Tables.Count > 0)
                    {
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            foreach (DataRow row in ds.Tables[0].Rows)
                            {
                                lsitem = new ListItem();
                                lsitem.Text = row["TierLockType"].ToString();
                                lsitem.Value = row["ID"].ToString();
                                ddlLockType.Items.Add(lsitem);
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindTierReason", "AdjustPlayerTier_Popup", ex.Message);
            }

        }
        private void BindTier(long PlayerID)
        {
            DataSet ds = new DataSet();
            //ddlTier.Items.Clear();
            //ListItem lsitem;
            try
            {
                ddlTier.DataSource = OutletDAL.USP_UC_X_ADGroupMaxTierAdjustment_GetAvailableTiers(Session["ADGroupList"] as string);
                ddlTier.DataTextField = "Name";
                ddlTier.DataValueField = "ID";
                ddlTier.DataBind();

                ds = objPlayerManager.GetAdjustPlayerTierLookup(PlayerID);
                if (ds != null)
                {
                    if (ds.Tables.Count > 0)
                    {
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            foreach (DataRow row in ds.Tables[0].Rows)
                            {
                                //lsitem = new ListItem();
                                //lsitem.Text = row["TierName"].ToString();
                                //lsitem.Value = row["TierID"].ToString();
                                //ddlTier.Items.Add(lsitem);
                                if (row["CurrentTier"].ToString() == "1")
                                {
                                    Session["FromTier"] = row["TierID"].ToString();
                                    ATI.Loyalty.Doorman.Common.Utility.SafeSelectDDL(ddlTier, row["TierID"].ToString());
                                    //ddlTier.SelectedValue = lsitem.Value;
                                }
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindTier", "AdjustPlayerTier_Popup", ex.Message);
            }

        }
        private void BindTierGift(long playerID)
        {
            DataSet ds = new DataSet();
            try
            {
                ds = objPlayerManager.GetFirstTierGift(playerID);
                if (ds != null)
                {
                    if (ds.Tables.Count > 0)
                    {
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            foreach (DataRow row in ds.Tables[0].Rows)
                            {
                                ddlLockType.SelectedValue = row["TierLockTypeID"].ToString();
                                //ddlReason.SelectedValue = row["TierReasonID"].ToString();
                                txtToDayMSK.Text = string.Format("{0:d}", row["GiftExpireDate"]); // ticket #819 #996 string.Format("{0:MM/dd/yyyy}", row["GiftExpireDate"]);

                                hidLockType.Value = row["TierLockTypeID"].ToString();
                                //hidReason.Value = row["TierReasonID"].ToString();
                                hidTier.Value = row["TierID"].ToString();
                                hidExpireDate.Value = string.Format("{0:d}", row["GiftExpireDate"]);
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindTierGift", "AdjustPlayerTier_Popup", ex.Message);
            }

        }


        /// <summary>
        /// Get Tier Details 
        /// </summary>
        private void GetTierDetails(long PlayerID)
        {
            DataSet dsTier = new DataSet();
            ddlTier.Items.Clear();
            ListItem lsitem;
            lsitem = new ListItem();
            lsitem.Text = "-- Select New Tier --";
            lsitem.Value = "0";
            ddlTier.Items.Add(lsitem);

            try
            {


                dsTier = objPlayerManager.GetNonAdjustPlayerTier(PlayerID);

                if (dsTier != null)
                {
                    if (dsTier.Tables.Count > 0)
                    {
                        if (dsTier.Tables[0].Rows.Count > 0)
                        {
                            foreach (DataRow row in dsTier.Tables[0].Rows)
                            {
                                lsitem = new ListItem();
                                lsitem.Text = row["TierName"].ToString();
                                lsitem.Value = row["TierID"].ToString();
                                ddlTier.Items.Add(lsitem);

                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetTierDetails", "AdjustPlayerTier_Popup", ex.Message);
            }

        }

        /// <summary>
        /// Player Adjust Stop button Click
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void imgStopPlayer_Click(object sender, EventArgs e)
        {
            Session["PlayerFunction"] = null;
            Session["CurrentAction"] = null;
            Session["tier"] = "";
            Session["FromTier"] = null;
            Session["AuthAdjust"] = null;
            Session["sdate"] = null;
            EnableDisable(true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "PlayerDash", "dvProgressHide();", true);
            ddlTier.SelectedIndex = 0;
            txtToDayMSK.Text = "";

        }
        /// <summary>
        /// Enable or disable button
        /// </summary>
        /// <param name="activate"></param>
        private void EnableDisable(bool activate)
        {
            if (imgStopPlayer.Visible == true)
            {
                imgStopPlayer.Visible = false;
            }

        }
        /// <summary>
        /// Adjust Player Tier
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnPlayerAdjust_Click(object sender, EventArgs e)
        {
            Session["flagPop"] = 0;

            try
            {
                if (txtToDayMSK.Text == string.Empty && ddlLockType.SelectedItem.Text != "None")
                {
                    string Msg = "Lock Until Date is Mandatory";
                    //ScriptManager.RegisterStartupScript(Page, this.GetType(), "Adjust Player Tier", "PumaMessage('" + Msg + "', 'Adjust Player Tier');", true);
                    lblMessage.Text = Msg;
                    return;
                }
                else
                {
                    DateTime SDate;
                    if (txtToDayMSK.Text != string.Empty && ddlLockType.SelectedItem.Text != "None")
                    {
                        if (DateTime.TryParse(txtToDayMSK.Text, out SDate))
                        {
                            if (DateTime.Compare(SDate, Convert.ToDateTime(DateTime.Now.ToShortDateString())) <= 0)
                            {
                                string Msg = "Lock Until Date must be greater than the Current Date";
                                //ScriptManager.RegisterStartupScript(Page, this.GetType(), "Adjust Player Tier", "PumaMessage('" + Msg + "', 'Adjust Player Tier');", true);
                                lblMessage.Text = Msg;
                                return;
                            }
                        }
                        else
                        {
                            string Msg = "Enter valid Lock Until Date";
                            //ScriptManager.RegisterStartupScript(Page, this.GetType(), "Adjust Player Tier", "PumaMessage('" + Msg + "', 'Adjust Player Tier');", true);
                            lblMessage.Text = Msg;
                            return;
                        }
                    }
                }

                int flag = 0;
                flag = AuthorizePlayer();
                if (flag < 0)
                {
                    //string Msg = "User does not have permissions to use this function";
                    //ScriptManager.RegisterStartupScript(Page, this.GetType(), "Adjust Player Tier", "PumaMessage('" + Msg + "', 'Adjust Player Tier');", true);

                    lblMessage.Text = "This process did not complete successfully, Please contact IT.";

                    ddlTier.SelectedIndex = -1;
                    txtToDayMSK.Text = "";
                    return;

                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnPlayerAdjust_Click", "AdjustPlayerTier_Popup", ex.Message);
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
            functionName = "GIFTTIER";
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

                if (objGroupPermissionInfo.GIFTTIER)
                {
                    ret = 1;
                    PlayerFunction func = new PlayerFunction()
                    {
                        Authorized = false,
                        FunctionValue1 = ddlTier.SelectedValue,
                        FunctionValue2 = ddlLockType.SelectedValue,
                        FunctionValue3 = txtToDayMSK.Text,
                        PlayerID = Session["PlayerId"] as string,
                        PlayerFunctionType = OverRideType.Adjustplayertier
                    };
                    btnPlayerAdjust.Visible = false;
                    string js = FormDAL.OverrideJS(OverRideType.Adjustplayertier);

                    if (js != string.Empty)
                    {
                        //js = $"parent.showSecAuthorizeModalPopup({(int)Entity.OverRideType.Adjustplayertier},true,true,true,true,true,true,false);";
                        Session["PlayerFunction"] = func;
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "Timer", js, true);
                    }
                    else
                    {
                        Session["AuthComments"] = null;
                        Session["AuthReason"] = null;
                        Session["AuthPassword"] = null;
                        Session["PlayerFunction"] = func;
                        AdjustPlayer();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("AuthorizePlayer", "AdjustPlayerTier_Popup", ex.Message);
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
                AdjustPlayer(Convert.ToString(OverRideType.Adjustplayertier));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("hdnLnkPlayer_Click", "AdjustPlayerTier_Popup", ex.Message);
            }
        }
        /// <summary>
        /// Adjust Player
        /// </summary>
        private void AdjustPlayer(string authorizerID = null)
        {
            long tierID = 0;
            long reasonID = 0;
            long locktypeID = 0;
            long transactionid = 0;
            string fromTierID = string.Empty;
            DateTime? txtdate = null;
            SessionInfo objSessionInfo = new SessionInfo();
            try
            {
                if (Session[PLAYER_FUNCTION] != null)
                {
                    PlayerFunction func = Session[PLAYER_FUNCTION] as PlayerFunction;
                    tierID = Convert.ToInt64(func.FunctionValue1);
                    fromTierID = Session[FROM_TIER] != null ? Convert.ToString(Session[FROM_TIER]) : string.Empty;
                    reasonID = FormDAL.longornull(Session[AUTH_REASON]) ?? 0;
                    locktypeID = Convert.ToInt64(func.FunctionValue2);
                    if (!string.IsNullOrEmpty(func.FunctionValue3))
                    {
                        txtdate = Convert.ToDateTime(func.FunctionValue3);
                    }
                }
                else
                {
                    tierID = Convert.ToInt64(ddlTier.SelectedValue);
                    fromTierID = Session[FROM_TIER] != null ? Convert.ToString(Session[FROM_TIER]) : string.Empty;
                    reasonID = FormDAL.longornull(Session[AUTH_REASON]) ?? 0;
                    locktypeID = Convert.ToInt64(ddlLockType.SelectedValue);
                    if (!string.IsNullOrEmpty(txtToDayMSK.Text))
                    {
                        txtdate = Convert.ToDateTime(txtToDayMSK.Text);
                    }
                }
                objSessionInfo = (SessionInfo)Session[USER_SESSION_DATA];
                string strUserName = Convert.ToString(objSessionInfo.LoginName);

                string propcode = "";
                long propertyID = 0;
                if (Session[DEFAULT_PROP] != null)
                {
                    propertyID = Convert.ToInt64(Session[DEFAULT_PROP]);
                }

                PropertyDetailManager _propertyDetailManager = new PropertyDetailManager();
                DataSet ds = _propertyDetailManager.GetPropertyByPropID(propertyID);
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                    propcode = ds.Tables[0].Rows[0][5].ToString();

                DataSet dsPlayersToForward = objPlayerManager.AdjustPlayerTier(Convert.ToInt64(Session[PLAYER_ID]), tierID, reasonID, locktypeID, txtdate, strUserName, propertyID, strUserName, authorizerID, propcode);
                if (dsPlayersToForward != null && dsPlayersToForward.Tables.Count > 0)
                {
                    transactionid = Convert.ToInt64(dsPlayersToForward.Tables[0].Rows[0][0]);
                    if (transactionid > 0)
                    {
                        FormDAL.InsertOverridingLog(Request.UserHostAddress, Session[AUTH_COMMENTS] as string, strUserName, strUserName, tierID.ToString(), fromTierID.ToString(), Convert.ToInt64(Session[PLAYER_ID]), propertyID, OverRideType.Adjustplayertier, strUserName, transactionid, FormDAL.longornull(Session[AUTH_REASON]), FormDAL.longornull(Session[AUTH_PASSWORD]));
                        lblStatus.Text = PROCESSED_SUCCESSFULLY;
                        Session[FUN_FLAG] = true;
                        if (dsPlayersToForward.Tables[1] != null && dsPlayersToForward.Tables[1].Rows.Count > 0)
                        {
                            long loginUserId;
                            var loginId = Convert.ToString(HttpContext.Current.Session["LoginUserId"]);
                            long.TryParse(loginId, out loginUserId);
                            DataSet dsNew = new DataSet();
                            dsNew.Tables.Add(dsPlayersToForward.Tables[1].Copy());
                            PublishHelper publishHelper = new PublishHelper();
                            publishHelper.PublishMessageToOutbound(dsNew, Session["str_UniversalPlayerID"].ToString(), loginUserId);
                        }
                    }
                    else
                    {
                        lblStatus.Text = PROCESS_NOT_COMPLETED;
                    }
                }
                else
                {
                    lblStatus.Text = PROCESS_NOT_COMPLETED;
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = PROCESS_NOT_COMPLETED;
                ErrorLoggerDAL.ErrorLog("AdjustPlayer", "AdjustPlayerTier_Popup", ex.Message);
            }
            finally
            {
                ddlTier.SelectedIndex = 0;
                txtToDayMSK.Text = "";
                Session[FROM_TIER] = null;
                Session[PLAYER_FUNCTION] = null;
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "PlayerDash", "DisplayStatus(" + Convert.ToString(StaticGlobalInfo.objConfigInfo.MSGEXPPERIOD) + ");", true);
            }
        }

        protected void btnStatusOk_Click(object sender, EventArgs e)
        {
            Session["AuthAdjust"] = null;
            Session["tier"] = null;
            Session["FromTier"] = null;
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

        protected void ddlLockType_SelectedIndexChanged(object sender, EventArgs e)
        {
            dvLockPanel.Visible = lockPanel.Visible = ddlLockType.SelectedItem.Text != "None";
            txtToDayMSK.Text = string.Empty;
        }

        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }
    }
}

using System.Data;
using System.Web.UI;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.Rewards.DAL;
using System;
using ATI.Loyalty.WebApp.CommonBase;
using BUSINESS;
using System.Reflection;

namespace ATI.Loyalty.WebApp
{
    public partial class BadProfile_PopUp : BasePage
    {
        #region Constants
        private const string PLAYER_ID = "PlayerId";
        private const string PAGE_LOAD_EVENT = "Page_Load";
        private const string BAD_PROFILE_PAGE = "BadProfile_PopUp";
        private const string DEFAULT_PROPERTY = "DefaultProp";
        private const string BUTTON_SAVE_EVENT = "btnSave_OnClick";
        private const string LOGIN_PAGE = "Login.aspx";
        private const string GROUP_PERMISSION = "GROUPPERMISSIONS";
        private const string USER_SESSION_DATA = "UserSessionData";
        private const string PLAYER_FUNCTION = "PlayerFunction";
        private const string SECONDARY_AUTH_CONFIG_CODE = "SecondaryUserAuthorization";
        private const string FLAG_TYPE_ID = "FlagTypeID";
        private const string FLAG_TYPE_NAME = "FlagTypeName";
        private const string DECEASED = "Deceased";

        private const string YES = "Y";
        private const string CHILD = "Child";
        private const string ZERO = "0";
        private const string ONE = "1";
        private const string TWO = "2";
        #endregion

        #region Variable Declaration
        GroupPermissionInfo objGroupPermission;
        SessionInfo objSessionInfo;
        long playerID = 0;
        PlayerManager objPlayerManager = new PlayerManager();
        PlayerStatusFlagsDAL objPlayerStatusFlagsDAL = new PlayerStatusFlagsDAL();
        PlayerStatusFlags objPlayerStatusFlags = new PlayerStatusFlags();
        AccessControlManager _accessControlManager = new AccessControlManager();
        #endregion

        #region Page Events
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session[USER_SESSION_DATA] == null)
                    Response.Redirect(LOGIN_PAGE);
                if (Session[GROUP_PERMISSION] != null)
                {
                    objGroupPermission = (GroupPermissionInfo)Session[GROUP_PERMISSION];
                    objSessionInfo = (SessionInfo)Session[USER_SESSION_DATA];
                }
                else
                {
                    Response.Redirect(LOGIN_PAGE);
                }
                playerID = Convert.ToInt64(Session[PLAYER_ID]);
                if (!IsPostBack)
                {
                    if (!string.IsNullOrEmpty(Request.QueryString[CHILD]))
                    {
                        if (Request.QueryString[CHILD] == ZERO)
                        {
                            IncompleteProfile.Visible = true;
                            Deceased.Visible = false;
                            DonotContact.Visible = false;
                            BindBadPlayer();
                        }
                        if (Request.QueryString[CHILD] == ONE)
                        {
                            IncompleteProfile.Visible = false;
                            Deceased.Visible = false;
                            DonotContact.Visible = true;
                        }
                        if (Request.QueryString[CHILD] == TWO)
                        {
                            IncompleteProfile.Visible = false;
                            Deceased.Visible = true;
                            DonotContact.Visible = false;

                            PlayerFunction func = Session[PLAYER_FUNCTION] as PlayerFunction;
                            if (func != null && func.PlayerFunctionType == OverRideType.InactiveAccountAuthorization && func.Authorized && func.PlayerID == Session[PLAYER_ID] as string)
                            {
                                if (objGroupPermission.REMOVEDECEASEDFLAG)
                                {
                                    bool deceasedChecked;
                                    long playerFlagId = 0;

                                    Boolean.TryParse(func.FunctionValue2, out deceasedChecked);
                                    Int64.TryParse(func.FunctionValue3, out playerFlagId);
                                    chkDeceased.Visible = true;
                                    chkDeceased.Checked = deceasedChecked;
                                    btnSave.Visible = false;

                                    objPlayerStatusFlags.FlagTypeID = playerFlagId;
                                    objPlayerStatusFlags.Active = deceasedChecked;
                                    objPlayerStatusFlags.PlayerId = Convert.ToInt64(Session[PLAYER_ID].ToString());
                                    objPlayerStatusFlags.CreatedBy = objSessionInfo.LoginName;
                                    objPlayerStatusFlags.userId = objSessionInfo.LoginName;
                                    objPlayerStatusFlags.authorizerID = func.FunctionValue4;
                                    objPlayerStatusFlags.sourcePropertyID = Session[DEFAULT_PROPERTY] != null ? Convert.ToInt64(Session[DEFAULT_PROPERTY]) : (long?)null;
                                    RemoveDeceasedFlag(objPlayerStatusFlags, func.FunctionValue4);
                                }
                            }
                            else
                            {
                                if (objGroupPermission.REMOVEDECEASEDFLAG)
                                {
                                    chkDeceased.Visible = true;
                                }
                                else
                                {
                                    chkDeceased.Visible = false;
                                }
                            }

                        }
                    }

                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(PAGE_LOAD_EVENT, BAD_PROFILE_PAGE, ex.Message);
            }

        }

        private void BindBadPlayer()
        {
            try
            {
                DataSet dsBadProfile = objPlayerManager.PlayerBadProfileDetails(playerID);
                if (dsBadProfile != null && dsBadProfile.Tables.Count > 0)
                {
                    if (Convert.ToBoolean(dsBadProfile.Tables[0].Rows[0]["BadAddress"]))
                    {
                        spnPhysical.Visible = true;
                    }
                    if (Convert.ToBoolean(dsBadProfile.Tables[0].Rows[0]["BadEmail"]))
                    {

                        spnEmail.Visible = true;
                    }
                    if (Convert.ToBoolean(dsBadProfile.Tables[0].Rows[0]["BabPhone"]))
                    {
                        spnTelephone.Visible = true;

                    }
                    if (Convert.ToBoolean(dsBadProfile.Tables[0].Rows[0]["BadSMS"]))
                    {

                        spanSms.Visible = true;
                    }
                    if (Convert.ToBoolean(dsBadProfile.Tables[0].Rows[0]["BadSocial"]))
                    {

                        spnSocial.Visible = true;
                    }
                }
            }
            catch (Exception ex) { ErrorLoggerDAL.ErrorLog("BadProfile_PopUp", "BindBadPlayer", ex.Message); }
        }

        protected void btnOpenContact_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "Timer", "parent.redirectToContcatInfo();", true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "CancelPopup", "CancelPopup();", true);
        }

        protected void btnSave_OnClick(object sender, EventArgs e)
        {
            try
            {
                bool isOverride = false;
                long id = 0;
                DataSet dsStatus = objPlayerStatusFlagsDAL.GetPlayerStatusFlagsList(playerID);
                if (dsStatus.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < dsStatus.Tables[0].Rows.Count; i++)
                    {
                        string Flagname = Convert.ToString(dsStatus.Tables[0].Rows[i][FLAG_TYPE_NAME]);
                        if (Flagname == DECEASED)
                        {
                            id = Convert.ToInt64(dsStatus.Tables[0].Rows[i][FLAG_TYPE_ID]);
                            break;
                        }
                    }
                }
                objPlayerStatusFlags.FlagTypeID = id;
                objPlayerStatusFlags.Active = chkDeceased.Checked;
                objPlayerStatusFlags.PlayerId = Convert.ToInt64(Session[PLAYER_ID].ToString());
                objPlayerStatusFlags.CreatedBy = objSessionInfo.LoginName;
                objPlayerStatusFlags.userId = objSessionInfo.LoginName;
                objPlayerStatusFlags.authorizerID = null;
                objPlayerStatusFlags.sourcePropertyID = Session[DEFAULT_PROPERTY] != null ? Convert.ToInt64(Session[DEFAULT_PROPERTY]) : (long?)null;
                OverrideAction(objPlayerStatusFlags, ref isOverride);
                if (!isOverride)
                {
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "RefreshUrl()", "RefreshUrl();", true);
                }
            }
            catch (Exception ex)
            {
                _accessControlManager.insertPlayerAccessLog(DateTime.Now, Session["str_UniversalPlayerID"].ToString(), objSessionInfo.LoginName, Convert.ToInt64(Session[DEFAULT_PROPERTY]), "Inactive", true, "Failed : LoyaltyWebApp_DeceasedPlayerUnFlagged");
                ErrorLoggerDAL.ErrorLog(BAD_PROFILE_PAGE, BUTTON_SAVE_EVENT, ex.Message);
            }
        }

        protected void OnCheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (chkDeceased.Checked)
                {
                    btnSave.Visible = false;
                }
                else
                {
                    btnSave.Visible = true;
                }
            }
            catch (Exception ex) { ErrorLoggerDAL.ErrorLog("BadProfile_PopUp", "OnCheckedChanged", ex.Message); }
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// Overrides the action.
        /// </summary>
        /// <param name="playerFlags">The player flags.</param>
        private void OverrideAction(PlayerStatusFlags playerFlags, ref bool isOverride)
        {
            long PlayerId = 0;
            if (Session[PLAYER_ID] != null)
            {
                PlayerId = Convert.ToInt64(base.Session[PLAYER_ID]);
            }
            if (PlayerId != 0)
            {
                _accessControlManager.insertPlayerAccessLog(DateTime.Now, Session["str_UniversalPlayerID"].ToString(), objSessionInfo.LoginName, Convert.ToInt64(Session[DEFAULT_PROPERTY]), "Inactive", false, "Initiated : LoyaltyWebApp_DeceasedPlayerUnFlagged");
                string js = FormDAL.OverrideJS(OverRideType.InactiveAccountAuthorization);
                if (js != string.Empty)
                {
                    isOverride = true;
                    var func = new PlayerFunction() { Authorized = false, FunctionValue1 = "DeleteDeceasedFlag", FunctionValue2 = chkDeceased.Checked.ToString(), FunctionValue3 = playerFlags.FlagTypeID.ToString(), PlayerID = Session["PlayerId"] as string, PlayerFunctionType = OverRideType.InactiveAccountAuthorization };
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "Timer", js, true);
                    Session["PlayerFunction"] = func;
                }
                else
                {
                    RemoveDeceasedFlag(playerFlags, objSessionInfo.LoginName);
                }
            }
        }

        /// <summary>
        /// Removes the deceased flag.
        /// </summary>
        /// <param name="playerFlags">The player flags.</param>
        private void RemoveDeceasedFlag(PlayerStatusFlags playerFlags, string userName)
        {
            try
            {
                PublishHelper publishHelper = new PublishHelper();
                var userLoginId = Convert.ToString(Session["LoginUserId"]);
                long.TryParse(userLoginId, out long userId);

                long updateSuccess = objPlayerStatusFlagsDAL.UpdatePlayerStatusFlags(playerFlags);
                var data = objPlayerManager.AddRemoveDeaceasedFlag(playerID, false, userName);
                if (data != null && data.Tables.Count > 0 && data.Tables[0].Rows.Count > 0)
                {
                    publishHelper.PublishMessageToOutbound(data, Session["str_UniversalPlayerID"].ToString(), userId);
                }
                var overrideDal = new OverrideDAL();
                var overridetype = overrideDal.GetUC_X_OverrideTypeList(Convert.ToInt64(OverRideType.InactiveAccountAuthorization))[0];
                _accessControlManager.insertPlayerAccessLog(DateTime.Now, Session["str_UniversalPlayerID"].ToString(), userName, (overridetype.IsVisibleSecondaryUserAuthorization && overridetype.IsActiveSecondaryUserAuthorization && !userName.Equals(objSessionInfo.LoginName)) ? Convert.ToInt64(Session["SecondaryAuth_DefaultProp"]) : Convert.ToInt64(Session[DEFAULT_PROPERTY]), "Inactive", (updateSuccess > 0) ? false : true, (updateSuccess > 0) ? "Completed : DeceasedPlayerUnFlagged" : "Failed : LoyaltyWebApp_DeceasedPlayerUnFlagged");
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "SuccessDeseaced", "SuccessDeseaced();", true);
                Session[PLAYER_FUNCTION] = null;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, GetType().Name, ex.Message);
            }
        }

        #endregion

    }
}
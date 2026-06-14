using ATI.Loyalty.Common.Business.Manager.Class;
using ATI.Loyalty.Common.Business.Manager.Interface;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Enum;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utils;
using BUSINESS.DAL;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.Services;

namespace ATI.Loyalty.WebApp
{
    public partial class AjaxUtility : BasePage
    {
        long _propertyId;
        /// <summary>
        /// The string child class
        /// </summary>
        string strChildClass = String.Empty;
        /// <summary>
        /// The player identifier
        /// </summary>
        int PlayerId = 0;
        /// <summary>
        /// The dap
        /// </summary>
        static bool _Deceased = false, _TempPlayer, _IsPinLocked = false;
        /// <summary>
        /// The is merge victim
        /// </summary>
        static bool _IsMergeVictim = false;
        /// <summary>
        /// The session reset
        /// </summary>
        private const string SESSION_RESET = "Session Reset Successfully";
        /// <summary>
        /// The reset pin
        /// </summary>
        private const string RESET_PIN = "Reset Pin";
        /// <summary>
        /// The player pin information
        /// </summary>
        private const string PLAYER_PIN_INFO = "PlayerPinInfo";
        /// <summary>
        /// The add pin
        /// </summary>
        private const string ADD_PIN = "Add Pin";
        /// <summary>
        /// The group permissions
        /// </summary>
        private const string GROUP_PERMISSIONS = "GROUPPERMISSIONS";
        /// <summary>
        /// The user session data
        /// </summary>
        private const string USER_SESSION_DATA = "UserSessionData";
        /// <summary>
        /// The parent
        /// </summary>
        private const string PARENT = "Parent";
        /// <summary>
        /// The sub
        /// </summary>
        private const string SUB = "Sub";
        /// <summary>
        /// The player identifier
        /// </summary>
        private const string PLAYER_ID = "PlayerId";
        /// <summary>
        /// The menu identifier
        /// </summary>
        private const string MENU_ID = "MenuId";
        /// <summary>
        /// The previous identifier
        /// </summary>
        private const string PREV_ID = "PrevId";
        /// <summary>
        /// The property identifier
        /// </summary>
        private const string PROPERTY_ID = "PropertyID";
        /// <summary>
        /// The default property
        /// </summary>
        private const string DEFAULT_PROP = "DefaultProp";
        /// <summary>
        /// The menu details
        /// </summary>
        private const string MENU_DETAILS = "MenuDetails";
        /// <summary>
        /// The yes
        /// </summary>
        private const string YES = "Y";
        /// <summary>
        /// The deceased flag group menu identifier
        /// </summary>
        private const string DECEASED_FLAG_GROUP_MENU_ID = "DeceasedFlagGroupMenuID";
        /// <summary>
        /// The inactiveplayer message
        /// </summary>
        private const string INACTIVEPLAYER_MESSAGE = " ><a onclick=\"PumaMessage('Function not allowed due to account status','";

        /// <summary>
        /// The badpin message
        /// </summary>
        private const string BADPIN_MESSAGE = " ><a onclick=\"PumaMessage('Reset Bad PIN from player dashboard.','";
        /// <summary>
        /// The li tag
        /// </summary>
        private const string LI_TAG = "<li";
        /// <summary>
        /// The closing brackets
        /// </summary>
        private const string CLOSING_BRACKETS = "')\">";
        /// <summary>
        /// The closing tags
        /// </summary>
        private const string CLOSING_TAGS = "</a></li>";
        private const string INACTIVE_PLAYER_BOOTSTRAP_MENU = "<li class='{0}' ><a onclick=\"ShowMasterModalWindow('ErrorModalMaster', '{1}', '{2}')\">{1}</a></li>";
        private const string CONFIGURABLE_EXCLUSION_HEADER_KEY = "ConfigurableExclusionHeader";
        private const string SINGLE_QUOTE = "'";
        private const string REPLACE_SINGLE_QUOTE = "\\'";
        GroupPermissionInfo _objGroupPermission;
        IExclusionManager _exclusionManager;

        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                _Deceased = false;
                _TempPlayer = false;
                _IsMergeVictim = false;
                //_IsPropertyDap = false;
                _IsPinLocked = false;

                if (base.Session[GROUP_PERMISSIONS] != null)
                {
                    _objGroupPermission = (GroupPermissionInfo)base.Session[GROUP_PERMISSIONS];
                }
                if (base.Session[USER_SESSION_DATA] == null)
                {
                    if (WebAppPageHelper.IsIDSLoginEnabled())
                    {
                        WebAppPageHelper.RedirectToUnifiedLogout(Context, "AjaxUtility.PageLoad.UserSessionMissing");
                        return;
                    }

                    Response.Redirect("~/Login.aspx");
                    return;
                }

                if (Request.QueryString[PARENT] != null)
                {
                    base.Session[PARENT] = Convert.ToString(Request.QueryString[PARENT]);
                }

                if (Request.QueryString[SUB] != null)
                {
                    base.Session[SUB] = Convert.ToString(Request.QueryString[SUB]);
                    strChildClass = "class='nav2'";
                }

                if (base.Session[PLAYER_ID] != null)
                {
                    PlayerId = Convert.ToInt32(base.Session[PLAYER_ID]);
                }
                if (base.Session[DEFAULT_PROP] != null)
                {
                    _propertyId = Convert.ToInt64(base.Session[DEFAULT_PROP]);
                }

                if (PlayerId != 0)
                {
                    ATI.Loyalty.PlayerPin.PlayerPin objPin = new ATI.Loyalty.PlayerPin.PlayerPin();
                    objPin.ConnectionString = ConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ToString();
                    objPin.PlayerID = PlayerId;
                    objPin.EncryptionKey = StaticGlobalInfo.objConfigInfo.EncryptionKey;
                    objPin.GetPin();
                    if (objPin != null)
                    {
                        Session[PLAYER_PIN_INFO] = objPin;
                    }
                    else
                    {
                        Session[PLAYER_PIN_INFO] = null;
                    }

                    base.Session[PREV_ID] = Convert.ToString(Request.QueryString[MENU_ID]);

                    //Check DAP status for Property 86
                    //PropertyDAPPlanDAL objPropDapdal = new PropertyDAPPlanDAL();
                    //DataSet dsPropDapGrid = objPropDapdal.GetPropertyDAPbyPlayerID(PlayerId);
                    //long propertyID = Convert.ToInt64(base.Session[DEFAULT_PROP]);
                    //bool IsDefaultExist = dsPropDapGrid.Tables[0].AsEnumerable().Any(row => propertyID == row.Field<long>(PROPERTY_ID));


                    //if (dsPropDapGrid != null)
                    //{
                    //    if (dsPropDapGrid.Tables.Count > 0)
                    //    {
                    //        if (dsPropDapGrid.Tables[0].Rows.Count > 0)
                    //        {
                    //            if (IsDefaultExist && !_objGroupPermission.DAPPROPOVERRIDE)
                    //                _IsPropertyDap = true;

                    //        }
                    //    }
                    //}

                    PlayerManager objPlayerManager = new PlayerManager();
                    _Deceased = objPlayerManager.PlayerDeceased(PlayerId);
                    _TempPlayer = objPlayerManager.IsTempPlayer(PlayerId);
                    _IsPinLocked = objPlayerManager.IsPlayerPinLocked(PlayerId);
                    // MergeVictim Player
                    MergeAccountInquiryManager objMergeInquiryMgr = new MergeAccountInquiryManager();
                    _IsMergeVictim = objMergeInquiryMgr.IsPlayerMergeVictim(PlayerId);
                }

                //DrawGroupsToMenuBar(Convert.ToInt32(Request.QueryString[MENU_ID]));
            }
            catch (ThreadAbortException)
            {
                //Ignoring the Exception for now. This behaviour is by design.
                //https://support.microsoft.com/en-us/help/312629/prb-threadabortexception-occurs-if-you-use-response-end-response-redir 
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "AjaxUtility", ex.Message);
            }
        }

        /// <summary>
        /// Draws the groups to menu bar.
        /// </summary>
        /// <param name="_AccessMenuId">The access menu identifier.</param>
        public void DrawGroupsToMenuBar(int _AccessMenuId)
        {
            string strSub = String.Empty;
            try
            {
                SessionInfo objSessionInfo = new SessionInfo();
                objSessionInfo = (SessionInfo)Session[USER_SESSION_DATA];

                if (objSessionInfo != null)
                {
                    List<MenuDetailsInfo> lstMenuDetailsInfo = new List<MenuDetailsInfo>();
                    MenuManager ObjMenu = new MenuManager();
                    if (base.Session[MENU_DETAILS] == null)
                    {
                        lstMenuDetailsInfo = ObjMenu.getAccessMenu(objSessionInfo.ADGroups, Convert.ToBoolean(Session[GlobalConstants.IsRestrictedPermission]));
                        base.Session[MENU_DETAILS] = lstMenuDetailsInfo;
                    }
                    else
                    {
                        lstMenuDetailsInfo = (List<MenuDetailsInfo>)base.Session[MENU_DETAILS];
                    }
                    var _LMenuNames = from _MId in lstMenuDetailsInfo where _MId.ParentAccessMenuId == _AccessMenuId && _MId.HasAccess == YES select _MId;
                    if (_LMenuNames.Count() > 0)
                    {
                        foreach (var _SubMenu in _LMenuNames)
                        {
                            if (_SubMenu.MenuName.ToUpper().Contains("VIEWDISASSOSCIATEDPERSONS_POPUP"))
                            {
                                base.Session[DECEASED_FLAG_GROUP_MENU_ID] = _AccessMenuId;
                            }

                            strSub = strSub + DrawGroupMenuItems(lstMenuDetailsInfo, _SubMenu.ParentAccessMenuId, _SubMenu.AccessMenuId, _SubMenu.MenuName, _SubMenu.DisplayName, _SubMenu.HasSubMenu, _SubMenu.HasAccess, _SubMenu.CustomContentID);
                        }
                    }

                    Response.Clear();
                    Response.Write("<ul>" + strSub + "</ul>");
                    Response.End();
                }
            }
            catch (ThreadAbortException)
            {
                //Ignoring the Exception for now. This behaviour is by design.
                //https://support.microsoft.com/en-us/help/312629/prb-threadabortexception-occurs-if-you-use-response-end-response-redir 
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("DrawGroupsToMenuBar", "AjaxUtility", ex.Message);
            }
        }

        public string DrawGroupMenuItems(List<MenuDetailsInfo> lstMenuDetailsInfo, long _ParentAccessMenuId, long _AccessMenuId, string _MenuName, string _DisplayName, bool _HasSubMenu, string hasAccess, long customcontentID = 0)
        {
            string strmenue = String.Empty;
            try
            {
                if (_HasSubMenu)
                    strmenue = "<li><a class='nav-selected' href='javascript:togglesub(" + _AccessMenuId + ",\"sub_nav_" + _AccessMenuId + "\");' id='main_nav_" + _AccessMenuId + "'>" + _DisplayName + "</a><div id='sub_nav_" + _AccessMenuId + "'></div></li>";
                else if (hasAccess != "Y")
                {
                    strmenue = string.Format("<li {0} ><a onclick=\"PumaMessage('Function not allowed due to account status','{1}')\">{1}</a></li>", strChildClass, _DisplayName);
                }
                else
                {
                    #region hasAccess

                    if (_MenuName.ContainsCaseCompared("ResetTier_Popup"))
                    {
                        strmenue = LI_TAG + strChildClass + " ><a onclick=\"launchWindow('#dialog1','" + _MenuName + ".aspx?Child=" + _AccessMenuId + "','" + _DisplayName + "','" + 1 + CLOSING_BRACKETS + _DisplayName + CLOSING_TAGS;
                    }
                    else
                        if (_MenuName.ContainsCaseCompared("ManageContactInformation"))
                        {
                            if ((PlayerId != 0) && (Session["DisableotherFunctionsEditPatron"] == null))
                            {
                                strmenue = LI_TAG + strChildClass + " ><a href='#' onclick=\"launchWindow('#dialog1','" + _MenuName + ".aspx?Child=" + _AccessMenuId + "','" + _DisplayName + "','" + 1 + CLOSING_BRACKETS + _DisplayName + CLOSING_TAGS;
                            }
                            else
                            {
                                strmenue = "<li><a>" + _DisplayName + CLOSING_TAGS;
                            }
                        }
                        else
                            if (_MenuName.ContainsCaseCompared("ViewComment_Popup"))
                            {
                                PlayerRestriction restriction = IsExcluded(Restrictions.PlayerComment, _propertyId, PlayerId, _objGroupPermission.DAPOVERRIDE);
                                if (restriction.IsRestricted || _Deceased || _IsMergeVictim)
                                {
                                    string message = restriction.IsRestricted ? string.Format(GlobalConstants.CONFIGURABLE_EXCLUSION_MESSAGE, restriction.ExclusionPlan.ExclusionPlanName) : GlobalConstants.FUNCTIONNOTALLOWED;
                                    message = message.Replace(GlobalConstants.SINGLE_QUOTE, GlobalConstants.REPLACE_SINGLE_QUOTE);
                                    strmenue = string.Format(INACTIVE_PLAYER_BOOTSTRAP_MENU, strChildClass, _DisplayName, message);
                                }
                                else
                                {
                                    if ((Session["CommentHeader"] != null) && (Session["DisableotherFunctionsEditPatron"] == null))
                                    {
                                        strmenue = LI_TAG + strChildClass + " ><a onclick=\"launchWindow1('#dialog3','" + _MenuName + ".aspx?Child=" + _AccessMenuId + "','" + Session["CommentHeader"].ToString() + "','" + PlayerId + CLOSING_BRACKETS + _DisplayName + CLOSING_TAGS;
                                    }
                                }
                            }
                            else if (_MenuName.ContainsCaseCompared("ManagePlayerInterests_Popup"))
                            {
                                PlayerRestriction restriction = IsExcluded(Restrictions.PlayerInterest, _propertyId, PlayerId, _objGroupPermission.DAPOVERRIDE);
                                if (!restriction.IsRestricted && !_Deceased && !_IsMergeVictim)
                                {
                                    if ((Session["PlayerID"] != null) && (Session["DisableotherFunctionsEditPatron"] == null))
                                        strmenue = LI_TAG + strChildClass + " ><a onclick=\"launchWindow1('#dialog3','" + _MenuName + ".aspx?Child=" + _AccessMenuId + "','" + _DisplayName + "','" + 1 + CLOSING_BRACKETS + _DisplayName + CLOSING_TAGS;
                                    else
                                        strmenue = LI_TAG + strChildClass + " ><a>" + _DisplayName + CLOSING_TAGS;
                                }
                                else
                                {
                                    string message = restriction.IsRestricted ? string.Format(GlobalConstants.CONFIGURABLE_EXCLUSION_MESSAGE, restriction.ExclusionPlan.ExclusionPlanName) : GlobalConstants.FUNCTIONNOTALLOWED;
                                    message = message.Replace(GlobalConstants.SINGLE_QUOTE, GlobalConstants.REPLACE_SINGLE_QUOTE);
                                    strmenue = string.Format(INACTIVE_PLAYER_BOOTSTRAP_MENU, strChildClass, _DisplayName, message);
                                }
                            }
                            else if (_MenuName.ContainsCaseCompared("PlayerTransactionLog_Popup"))
                            {
                                if (Session["str_UniversalPlayerID"] != null && (Session["DisableotherFunctionsEditPatron"] == null))
                                {
                                    strmenue = LI_TAG + strChildClass + " ><a onclick=\"launchWindow1('#dialog3','" + _MenuName + ".aspx?Child=" + _AccessMenuId + "','Player Transaction Log - " + Session["str_UniversalPlayerID"].ToString() + "','" + PlayerId + CLOSING_BRACKETS + _DisplayName + CLOSING_TAGS;
                                }
                            }
                            else if (_MenuName.Contains("ViewConfigurableExclusion_Popup"))
                            {
                                if (_Deceased || _IsMergeVictim)
                                {
                                    strmenue = LI_TAG + strChildClass + INACTIVEPLAYER_MESSAGE + _DisplayName + CLOSING_BRACKETS + _DisplayName + CLOSING_TAGS;
                                }
                                else if (Session["str_UniversalPlayerID"] != null && (Session["DisableotherFunctionsEditPatron"] == null))
                                {
                                    strmenue = "<li" + strChildClass + " ><a onclick=\"LaunchBootstrapModal('MasterPopUp','" + _MenuName + ".aspx?Child=" + _AccessMenuId + "','" + Globalize(CONFIGURABLE_EXCLUSION_HEADER_KEY).Replace(SINGLE_QUOTE, REPLACE_SINGLE_QUOTE) + Session["str_UniversalPlayerID"].ToString() + "','" + PlayerId + "','700')\">" + _DisplayName + "</a></li>";
                                }
                            }
                            else if (_MenuName.Contains("ViewTierInformation_Popup"))
                            {
                                if (Session["str_UniversalPlayerID"] != null && (Session["DisableotherFunctionsEditPatron"] == null))
                                {
                                    strmenue = LI_TAG + strChildClass + " ><a onclick=\"launchWindow('#dialog1','" + _MenuName + ".aspx?Child=" + _AccessMenuId + "','" + _DisplayName + "','" + PlayerId + CLOSING_BRACKETS + _DisplayName + CLOSING_TAGS;
                                }
                                else
                                {
                                    strmenue = LI_TAG + strChildClass + " ><a onclick=\"launchWindow('#dialog1','" + _MenuName + ".aspx?Child=" + _AccessMenuId + "','" + _DisplayName + "','" + 0 + CLOSING_BRACKETS + _DisplayName + CLOSING_TAGS;
                                }
                            }
                            else if (_MenuName.ContainsCaseCompared("_Popup"))
                            {
                                #region popup menus
                                int EditPatronCheck = 0;
                                if (
                                    (!_TempPlayer && !_Deceased && !IsMenuRestricted(_MenuName) && !_IsMergeVictim) ||
                                    (_MenuName.ContainsCaseCompared("PushPlayerEnrollment_Popup")) ||
                                    (_MenuName.ContainsCaseCompared("SelectPrintCardNumber_Popup") && !_Deceased && !IsMenuRestricted(_MenuName)) ||
                                    (!_TempPlayer && !_Deceased && !_IsMergeVictim && _MenuName.ContainsCaseCompared("PropertyPlay_Popup"))
                                   )
                                {
                                    if (isMergeBlocked(_MenuName))
                                    {
                                        string message = GlobalConstants.FUNCTIONNOTALLOWED;
                                        strmenue = string.Format(INACTIVE_PLAYER_BOOTSTRAP_MENU, strChildClass, _DisplayName, message);
                                    }
                                    else
                                    {
                                        if (_MenuName.ContainsCaseCompared("DeleteDAPAccount_Popup"))
                                        {
                                            if (_objGroupPermission.DELETEDAPACCOUNT || _objGroupPermission.DELETEPROPDAP)
                                            {
                                                if (Session["DisableotherFunctionsEditPatron"] == null)
                                                    strmenue = LI_TAG + strChildClass + " ><a onclick=\"launchWindow('#dialog1','" + _MenuName + ".aspx?Child=" + _AccessMenuId + "','" + _DisplayName + "','" + PlayerId + CLOSING_BRACKETS + _DisplayName + CLOSING_TAGS;
                                                else
                                                    strmenue = LI_TAG + strChildClass + " ><a onclick=\"launchWindow('#dialog1','" + _MenuName + ".aspx?Child=" + _AccessMenuId + "','" + _DisplayName + "','" + EditPatronCheck + CLOSING_BRACKETS + _DisplayName + CLOSING_TAGS;

                                            }
                                        }
                                        else if (_MenuName.ContainsCaseCompared("PinEntry_Popup"))
                                        {
                                            if (_DisplayName == RESET_PIN)
                                            {
                                                if (_IsPinLocked)
                                                {
                                                    strmenue = LI_TAG + strChildClass + BADPIN_MESSAGE + _DisplayName + CLOSING_BRACKETS + _DisplayName + CLOSING_TAGS;
                                                }
                                                else
                                                {
                                                    if (Session[PLAYER_PIN_INFO] != null)
                                                    {
                                                        ATI.Loyalty.PlayerPin.PlayerPin objPin = (ATI.Loyalty.PlayerPin.PlayerPin)Session[PLAYER_PIN_INFO];
                                                        if (!String.IsNullOrWhiteSpace(objPin.Pin))
                                                        {
                                                            if (Session["DisableotherFunctionsEditPatron"] == null)
                                                                strmenue = "<li" + strChildClass + " ><a onclick=\"launchWindow('#dialog1','" + _MenuName + ".aspx?Child=" + _AccessMenuId + "','" + _DisplayName + "','" + PlayerId + "')\">" + _DisplayName + "</a></li>";
                                                            else
                                                                strmenue = "<li" + strChildClass + " ><a onclick=\"launchWindow('#dialog1','" + _MenuName + ".aspx?Child=" + _AccessMenuId + "','" + _DisplayName + "','" + EditPatronCheck + "')\">" + _DisplayName + "</a></li>";
                                                        }
                                                    }
                                                }
                                            }

                                            else if (_DisplayName == ADD_PIN)
                                            {
                                                if (Session[PLAYER_PIN_INFO] == null)
                                                {
                                                    strmenue = LI_TAG + strChildClass + " ><a onclick=\"launchWindow('#dialog1','" + _MenuName + ".aspx?Child=" + _AccessMenuId + "','" + _DisplayName + "','" + PlayerId + CLOSING_BRACKETS + _DisplayName + CLOSING_TAGS;
                                                }
                                                else if (Session[PLAYER_PIN_INFO] != null)
                                                {
                                                    ATI.Loyalty.PlayerPin.PlayerPin objPin = (ATI.Loyalty.PlayerPin.PlayerPin)Session[PLAYER_PIN_INFO];
                                                    if (String.IsNullOrWhiteSpace(objPin.Pin))
                                                    {
                                                        strmenue = LI_TAG + strChildClass + " ><a onclick=\"launchWindow('#dialog1','" + _MenuName + ".aspx?Child=" + _AccessMenuId + "','" + _DisplayName + "','" + PlayerId + CLOSING_BRACKETS + _DisplayName + CLOSING_TAGS;
                                                    }
                                                }
                                            }
                                        }
                                        else if ((_Deceased || IsMenuRestricted(_MenuName)) && (_MenuName.ContainsCaseCompared("PushPlayerEnrollment_Popup")))
                                        {
                                            if (PlayerId != 0)
                                            {
                                                string message = RestrictedMessage(_MenuName);
                                                message = message.Replace(GlobalConstants.SINGLE_QUOTE, GlobalConstants.REPLACE_SINGLE_QUOTE);
                                                strmenue = string.Format(INACTIVE_PLAYER_BOOTSTRAP_MENU, strChildClass, _DisplayName, message);
                                            }
                                            else
                                            {
                                                if (Session["DisableotherFunctionsEditPatron"] == null)
                                                    strmenue = LI_TAG + strChildClass + " ><a onclick=\"launchWindow('#dialog1','" + _MenuName + ".aspx?Child=" + _AccessMenuId + "','" + _DisplayName + "','" + PlayerId + CLOSING_BRACKETS + _DisplayName + CLOSING_TAGS;
                                                else
                                                    strmenue = LI_TAG + strChildClass + " ><a onclick=\"launchWindow('#dialog1','" + _MenuName + ".aspx?Child=" + _AccessMenuId + "','" + _DisplayName + "','" + EditPatronCheck + CLOSING_BRACKETS + _DisplayName + CLOSING_TAGS;
                                            }
                                        }
                                        else if (_MenuName.ContainsCaseCompared("AdjustPlayerTier_Popup"))
                                        {
                                            if (Session["DisableotherFunctionsEditPatron"] == null)
                                                strmenue = LI_TAG + strChildClass + " ><a onclick=\"launchWindow('#dialog1','" + _MenuName + ".aspx?Child=" + _AccessMenuId + "','" + _DisplayName + "','" + PlayerId + CLOSING_BRACKETS + _DisplayName + CLOSING_TAGS;
                                            else
                                                strmenue = LI_TAG + strChildClass + " ><a onclick=\"launchWindow('#dialog1','" + _MenuName + ".aspx?Child=" + _AccessMenuId + "','" + _DisplayName + "','" + EditPatronCheck + CLOSING_BRACKETS + _DisplayName + CLOSING_TAGS;
                                        }
                                        else
                                        {
                                            if (Session["DisableotherFunctionsEditPatron"] == null)
                                                strmenue = LI_TAG + strChildClass + " ><a onclick=\"launchWindow('#dialog1','" + _MenuName + ".aspx?Child=" + _AccessMenuId + "','" + _DisplayName + "','" + PlayerId + CLOSING_BRACKETS + _DisplayName + CLOSING_TAGS;
                                            else
                                                strmenue = LI_TAG + strChildClass + " ><a onclick=\"launchWindow('#dialog1','" + _MenuName + ".aspx?Child=" + _AccessMenuId + "','" + _DisplayName + "','" + EditPatronCheck + CLOSING_BRACKETS + _DisplayName + CLOSING_TAGS;

                                        }
                                    }
                                }
                                else
                                {
                                    string message = RestrictedMessage(_MenuName);
                                    message = message.Replace(GlobalConstants.SINGLE_QUOTE, GlobalConstants.REPLACE_SINGLE_QUOTE);
                                    strmenue = string.Format(INACTIVE_PLAYER_BOOTSTRAP_MENU, strChildClass, _DisplayName, message);
                                }
                                #endregion  popup menus
                            }
                            else if (_MenuName.ContainsCaseCompared("_DAP"))
                            {
                                if ((PlayerId != 0) && (Session["DisableotherFunctionsEditPatron"] == null))
                                {
                                    if (isMergeBlocked(_MenuName))
                                    {
                                        strmenue = LI_TAG + strChildClass + INACTIVEPLAYER_MESSAGE + _DisplayName + CLOSING_BRACKETS + _DisplayName + CLOSING_TAGS;
                                    }
                                    else
                                    {
                                        strmenue = "<li><a href='" + _MenuName + ".aspx?Child=" + _AccessMenuId + " '>" + _DisplayName + CLOSING_TAGS;
                                    }
                                }
                                else
                                {
                                    strmenue = "<li><a href='#'>" + _DisplayName + CLOSING_TAGS;
                                }
                            }
                            else if (_MenuName.ContainsCaseCompared("HotelReservationHistory"))
                            {
                                if ((PlayerId != 0) && (Session["DisableotherFunctionsEditPatron"] == null))
                                {
                                    strmenue = "<li><a href='" + _MenuName + ".aspx?Child=" + _AccessMenuId + " '>" + _DisplayName + CLOSING_TAGS;
                                }
                                else
                                {
                                    strmenue = "<li><a href='#'>" + _DisplayName + CLOSING_TAGS;
                                }
                            }
                            else if (_DisplayName == "Edit Patron Data" && (_Deceased || IsMenuRestricted(_MenuName) || _IsMergeVictim))
                            {
                                if (PlayerId != 0)
                                {
                                    string message = RestrictedMessage(_MenuName);
                                    message = message.Replace(GlobalConstants.SINGLE_QUOTE, GlobalConstants.REPLACE_SINGLE_QUOTE);
                                    strmenue = string.Format(INACTIVE_PLAYER_BOOTSTRAP_MENU, strChildClass, _DisplayName, message);
                                }
                                else
                                {
                                    strmenue = "<li><a href='" + _MenuName + ".aspx?Child=" + _AccessMenuId + " '>" + _DisplayName + CLOSING_TAGS;
                                }
                            }
                            else if (_MenuName.ContainsCaseCompared("PurgeException"))
                            {
                                strmenue = "<li " + strChildClass + "><a href='" + _MenuName + ".aspx?Child=" + _AccessMenuId + " '>" + _DisplayName.Replace("Comp Dollar", ATI.Loyalty.WebApp.Global.DisplayName.DisplayNameComps) + CLOSING_TAGS;
                            }
                            //Custome Content
                            else if (customcontentID != 0)
                            {
                                strmenue = "<li" + strChildClass + " ><span class='customcontent-menu' onclick=\"launchWindow('#dialog1','" + "CustomContent.aspx?ContentID=" + customcontentID + "','" + _DisplayName + "','" + 1 + "')\">" + _DisplayName + "</span></li>";
                            }
                            else
                            {
                                if (isMergeBlocked(_MenuName))
                                {
                                    strmenue = LI_TAG + strChildClass + INACTIVEPLAYER_MESSAGE + _DisplayName + CLOSING_BRACKETS + _DisplayName + CLOSING_TAGS;
                                }
                                else
                                {
                                    if (_DisplayName == "Edit Patron Data")
                                    {
                                        strmenue = "<li " + strChildClass + "><span class='customcontent-menu' onclick=\"EditEnrollPlayer()\">" + _DisplayName + "</span></li>";
                                    }
                                    else
                                    {
                                        strmenue = "<li " + strChildClass + "><a href='" + _MenuName + ".aspx?Child=" + _AccessMenuId + " '>" + _DisplayName + CLOSING_TAGS;
                                    }
                                }
                            }
                    #endregion 'hasAccess'
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("DrawGroupMenuItems", "AjaxUtility", ex.Message);
            }
            return strmenue;
        }

        private PlayerRestriction IsExcluded(Restrictions restriction, long propertyId, long playerId, bool overrideRestriction)
        {
            _exclusionManager = new ExclusionManager(GlobalConstants.LOYALTYCONNSTRING);
            PlayerRestriction playerRestriction = _exclusionManager.GetPlayerRestriction(propertyId, playerId, restriction, DateTime.Now, overrideRestriction);
            return playerRestriction != null ? playerRestriction : new PlayerRestriction() { IsRestricted = false };
        }

        private bool isMergeBlocked(string _MenuName)
        {
            bool BlockStatus = false;
            try
            {
                if (Convert.ToBoolean(Session["MergePlayer"]))
                {
                    switch (_MenuName)
                    {
                        case "ViewBucketBalances_Popup":
                        case "PropertyPlay_Popup":
                        case "UnlinkPlayer_Popup":
                        case "LinkPlayer_Popup":
                        case "RedeemChoiceCredits_Popup":
                        case "AdjustBucketValue_Popup":
                        case "ManagePlayerInterests_Popup":
                        case "AdjustPlayerTier_Popup":
                        case "MergeAccountsIDEntry":
                        case "DeleteDAPAccount_Popup":
                        case "CaptureIDImageTwo_Popup":
                        case "BrowseDeleteDapAccount":
                        case "PushPlayerEnrollment_Popup":
                        case "PlayerInfoSync_Popup":
                        case "SelectPrintCardNumber_Popup":
                        case "CaptureIDImage_Popup":
                        case "AdjustCompEarnings_Popup":
                        case "PinEntry_Popup":
                        //case "Reset Pin":
                        case "ViewDisassosciatedPersons_Popup":
                            BlockStatus = true;
                            break;
                        default:
                            BlockStatus = false;
                            break;
                    }

                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("isMergeBlocked", "AjaxUtility", ex.Message);
            }
            return BlockStatus;
        }

        /// <summary>
        /// Determines whether Side menu is restricted or not. Logic Added for Print Card as of now.
        /// </summary>
        /// <param name="menuName">Name of the menu.</param>
        /// <returns>
        ///   <c>true</c> if [is menu restricted] [the specified menu name]; otherwise, <c>false</c>.
        /// </returns>
        private bool IsMenuRestricted(string menuName)
        {
            bool exclusionStatus = false;
            Restrictions? restriction = null;
            try
            {
                switch (menuName.ToLower())
                {
                    case "selectprintcardnumber_popup":
                        restriction = Restrictions.PrintCards;
                        break;
                    case "unlinkplayer_popup":
                    case "linkplayer_popup":
                        restriction = Restrictions.LinkUnlinkAccounts;
                        break;
                    case "enrollnewplayer":
                        restriction = Restrictions.EditPatronData;
                        break;
                    case "pinentry_popup":
                        restriction = Restrictions.AddOrResetPin;
                        break;
                    case "adjustplayertier_popup":
                        restriction = Restrictions.AdjustTier;
                        break;
                    case "pushplayerenrollment_popup":
                        restriction = Restrictions.PushPlayerEnrollment;
                        break;
                    case "adjustbucketvalue_popup":
                        restriction = Restrictions.AdjustBucketBalance;
                        break;
                    case "playerinfosync_popup":
                        restriction = Restrictions.PlayerInformationSync;
                        break;
                    case "viewbucketbalances_popup":
                        restriction = Restrictions.ViewBucketBalancePopup;
                        break;
                    case "captureidimagetwo_popup":
                    case "captureidimage_popup":
                        restriction = Restrictions.CapturePatronImage;
                        break;
                }

                PlayerRestriction playerRestriction = restriction.HasValue ? IsExcluded(restriction.Value, _propertyId, PlayerId, _objGroupPermission.DAPOVERRIDE) : new PlayerRestriction() { IsRestricted = false };
                exclusionStatus = playerRestriction != null && playerRestriction.IsRestricted;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("isMergeBlocked", "AjaxUtility", ex.Message);
            }
            return exclusionStatus;
        }

        /// <summary>
        /// Returns the message to be shown for the Inactive Patron.
        /// </summary>
        /// <param name="menuName">Name of the menu.</param>
        /// <returns></returns>
        private string RestrictedMessage(string menuName)
        {
            string restrictionMessage = string.Empty;
            Restrictions? restriction = null;
            try
            {
                switch (menuName.ToLower())
                {
                    case "selectprintcardnumber_popup":
                        restriction = Restrictions.PrintCards;
                        break;
                    case "unlinkplayer_popup":
                    case "linkplayer_popup":
                        restriction = Restrictions.LinkUnlinkAccounts;
                        break;
                    case "enrollnewplayer":
                        restriction = Restrictions.EditPatronData;
                        break;
                    case "pinentry_popup":
                        restriction = Restrictions.AddOrResetPin;
                        break;
                    case "adjustplayertier_popup":
                        restriction = Restrictions.AdjustTier;
                        break;
                    case "pushplayerenrollment_popup":
                        restriction = Restrictions.PushPlayerEnrollment;
                        break;
                    case "adjustbucketvalue_popup":
                        restriction = Restrictions.AdjustBucketBalance;
                        break;
                    case "playerinfosync_popup":
                        restriction = Restrictions.PlayerInformationSync;
                        break;
                    case "viewbucketbalances_popup":
                        restriction = Restrictions.ViewBucketBalancePopup;
                        break;
                    case "captureidimagetwo_popup":
                    case "captureidimage_popup":
                        restriction = Restrictions.CapturePatronImage;
                        break;
                }

                PlayerRestriction playerRestriction = restriction.HasValue ? IsExcluded(restriction.Value, _propertyId, PlayerId, _objGroupPermission.DAPOVERRIDE) : new PlayerRestriction() { IsRestricted = false };
                restrictionMessage = playerRestriction != null && playerRestriction.ExclusionPlan != null && !string.IsNullOrEmpty(playerRestriction.ExclusionPlan.ExclusionPlanName) ? string.Format(GlobalConstants.CONFIGURABLE_EXCLUSION_MESSAGE, playerRestriction.ExclusionPlan.ExclusionPlanName) : GlobalConstants.FUNCTIONNOTALLOWED;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("isMergeBlocked", "AjaxUtility", ex.Message);
            }
            return restrictionMessage;
        }

        [WebMethod(EnableSession = true)]
        public static void ResetSessions()
        {
            HttpContext.Current.Session["linkedplayer"] = null;
            HttpContext.Current.Session["AdjustEntries"] = null;
            HttpContext.Current.Session["CurrentAction"] = null;
            HttpContext.Current.Session["PlayerFunction"] = null;
        }

        [WebMethod(EnableSession = true)]
        public static string RestoreServerSession()
        {
            DateTime activityUtc = DateTime.UtcNow;
            HttpContext context = HttpContext.Current;
            string sessionId = context != null && context.Session != null ? context.Session.SessionID : string.Empty;
            bool hasUserSessionData = context != null && context.Session != null && context.Session[USER_SESSION_DATA] != null;
            bool hasLoginUserName = context != null && context.Session != null && context.Session["LoginUserName"] != null;
            bool hasDefaultProperty = context != null && context.Session != null && context.Session["DefaultProp"] != null;
            bool isNewSession = context != null && context.Session != null && context.Session.IsNewSession;

            if (context != null && context.Session != null)
            {
                context.Session["LastActivityUtc"] = activityUtc;
                context.Session["LastActivitySource"] = "WebAppDoTimer";
            }

            string trace = string.Format(
                "[HeartbeatSync][WebApp][Server][RestoreServerSession] SessionId={0}; HasUserSessionData={1}; HasLoginUserName={2}; HasDefaultProp={3}; IsNewSession={4}; LastActivityUtc={5:o}; SessionSlid=True",
                sessionId,
                hasUserSessionData,
                hasLoginUserName,
                hasDefaultProperty,
                isNewSession,
                activityUtc);

            LoggingManager.WriteInfo(trace);

            return string.Format(
                "{0}; SessionId={1}; HasUserSessionData={2}; HasLoginUserName={3}; HasDefaultProp={4}; IsNewSession={5}; LastActivityUtc={6:o}; SessionSlid=True",
                SESSION_RESET,
                sessionId,
                hasUserSessionData,
                hasLoginUserName,
                hasDefaultProperty,
                isNewSession,
                activityUtc);
        }
    }
}

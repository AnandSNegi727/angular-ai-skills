using ATI.Loyalty.Common.Business.Manager.Class;
using ATI.Loyalty.Common.Business.Manager.Interface;
using ATI.Loyalty.Common.Data;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Enum;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.WebApp.App_Constants;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utils;
using BUSINESS.DAL;
using BUSINESS.Manager;
using Entity;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Web;
using System.Web.UI.WebControls;

namespace ATI.Loyalty.WebApp.UserControls
{
    public partial class uc_MainSidebar : BaseUserControl
    {
        #region " Private Variable / Constants "

        private const string USER_SESSION_DATA = "UserSessionData";
        private const string GROUP_PERMISSIONS = "GROUPPERMISSIONS";
        private const string MENU_DETAILS = "MenuDetails";
        private const string INACTIVEPLAYER_MESSAGE = "Function not allowed due to account status";
        private const string BADPIN_MESSAGE = "Reset Bad PIN from player dashboard.";
        private const string RESET_PIN = "Reset Pin";
        private const string ADD_PIN = "Add Pin";
        private const string PLAYER_PIN_INFO = "ATI.Loyalty.PlayerPinInfo";
        public string MenuList = "UserSessionData";
        private const string PLAYER_ID = "PlayerId";
        private const string DEFAULT_PROP = "DefaultProp";

        #endregion

        #region " Public Constants"

        public const string DECEASED_FLAG_GROUP_MENU_ID = "DeceasedFlagGroupMenuID";

        #endregion

        public long PlayerId = 0;
        public long _propertyId = 0;
        public IEnumerable<MenuDetailsInfo> MenuDetailsInfos;
        public static bool _Dap = false, _Deceased = false, _TempPlayer, _IsPropertyDap = false, _IsPinLocked = false, Archived = false;
        public static bool _IsMergeVictim = false;
        #region " Variables "
        SessionInfo sessionInfo = new SessionInfo();
        GroupPermissionInfo _objGroupPermission;
        IExclusionManager _exclusionManager;
        private ExclusionManagementManager _manager = new ExclusionManagementManager();
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            LoggingManager.WriteInfo("uc_MainSidebar load start");
            _Dap = false;
            _Deceased = false;
            _TempPlayer = false;
            _IsMergeVictim = false;
            _IsPropertyDap = false;
            _IsPinLocked = false;
            Archived = false;
            _objGroupPermission = new GroupPermissionInfo();

            if (base.Session[USER_SESSION_DATA] == null)
            {
                Response.Redirect("~/Login.aspx");
            }

            if (base.Session[PLAYER_ID] != null)
            {
                long.TryParse(base.Session[PLAYER_ID].ToString(), out PlayerId);

            }
            if (base.Session[DEFAULT_PROP] != null)
            {
                _propertyId = Convert.ToInt64(base.Session[DEFAULT_PROP]);
            }
            if (base.Session[GROUP_PERMISSIONS] != null)
            {
                _objGroupPermission = (GroupPermissionInfo)base.Session[GROUP_PERMISSIONS];
            }

            if (!IsPostBack)
            {
                sessionInfo = (SessionInfo)Session[USER_SESSION_DATA];

                LoggingManager.WriteInfo("uc_MainSidebar GetNavigationMenus start");
                GetNavigationMenus(sessionInfo.ADGroups);
                LoggingManager.WriteInfo("uc_MainSidebar GetNavigationMenus end");

                if (base.Session[PLAYER_ID] != null)
                {
                    PlayerId = Convert.ToInt64(base.Session[PLAYER_ID]);

                    if (!PlayerId.Equals(0))
                    {
                        #region " DAP , Deceased, TempPlayer, IsPinLocked"

                        PlayerManager objPlayerManager = new PlayerManager();
                        LoggingManager.WriteInfo("uc_MainSidebar PlayerDeceased start");
                        _Deceased = objPlayerManager.PlayerDeceased(PlayerId);
                        LoggingManager.WriteInfo("uc_MainSidebar PlayerDeceased end and IsTempPlayer start ");

                        _TempPlayer = objPlayerManager.IsTempPlayer(PlayerId);
                        LoggingManager.WriteInfo("uc_MainSidebar IsTempPlayer end and IsPlayerPinLocked start ");
                        _IsPinLocked = objPlayerManager.IsPlayerPinLocked(PlayerId);

                        LoggingManager.WriteInfo("uc_MainSidebar IsPlayerPinLocked end and IsDap start ");
                        _Dap = IsDap();
                        Session["DAP"] = _Dap;
                        LoggingManager.WriteInfo("uc_MainSidebar IsDap end and IsArchived start ");
                        Archived = IsArchived();
                        LoggingManager.WriteInfo("uc_MainSidebar IsArchived end ");
                        Session["Archived"] = Archived;
                        #endregion

                        #region "  MergeVictim Player "
                        MergeAccountInquiryManager objMergeInquiryMgr = new MergeAccountInquiryManager();
                        LoggingManager.WriteInfo("uc_MainSidebar IsPlayerMergeVictim start ");
                        _IsMergeVictim = objMergeInquiryMgr.IsPlayerMergeVictim(PlayerId);

                        LoggingManager.WriteInfo("uc_MainSidebar IsPlayerMergeVictim end ");
                        #endregion // MergeVictim Player

                        #region " Player Pin " 

                        ATI.Loyalty.PlayerPin.PlayerPin objPin = new ATI.Loyalty.PlayerPin.PlayerPin
                        {
                            ConnectionString = ConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ToString(),
                            PlayerID = PlayerId,
                            EncryptionKey = StaticGlobalInfo.objConfigInfo.EncryptionKey
                        };

                        LoggingManager.WriteInfo("uc_MainSidebar GetPin start ");
                        objPin.GetPin();
                        LoggingManager.WriteInfo("uc_MainSidebar GetPin end ");
                        if (objPin != null)
                        {
                            Session[PLAYER_PIN_INFO] = objPin;
                        }
                        else
                        {
                            Session[PLAYER_PIN_INFO] = null;
                        }
                        #endregion
                    }
                }
                LoggingManager.WriteInfo("uc_MainSidebar SetCardArtImageToMenuSideBar start ");
                SetCardArtImageToMenuSideBar();
                LoggingManager.WriteInfo("uc_MainSidebar SetCardArtImageToMenuSideBar end ");
            }
            LoggingManager.WriteInfo("uc_MainSidebar load end");

        }

        public string RenderChildMenu(MenuDetailsInfo menuDetails)
        {
            if (menuDetails.MenuName.ToUpper().Contains("VIEWDISASSOSCIATEDPERSONS_POPUP"))
            {
                base.Session[DECEASED_FLAG_GROUP_MENU_ID] = menuDetails.ParentAccessMenuId;
            }

            string childMenuToolTip = menuDetails.DisplayName;
            string childMenuName = menuDetails.DisplayName;
            //bool isLengthHigh = (menuDetails.DisplayName.Length > 28);

            StringBuilder menuBuilder = new StringBuilder();
            if (menuDetails.HasSubMenu)
            {
                menuBuilder.Append("<li class='nav-item' menutype='child'>");
                menuBuilder.Append($"<a href='#' class='nav-link' title='{childMenuToolTip}'>");
                //menuBuilder.Append("<i class='far fa-circle nav-icon'></i>");

                if (menuDetails.MenuName.Equals("Earning Management/Configurations", StringComparison.InvariantCultureIgnoreCase))
                {
                    childMenuName = (childMenuName.Length > 25)
                        ? string.Format("{0}...", childMenuName.Substring(0, 25))
                        : childMenuName;

                    menuBuilder.Append($"<p>{childMenuName}</p>");
                }
                else
                {
                    menuBuilder.Append($"<p>{childMenuName}</p>");
                }
                menuBuilder.Append("<i class='fas fa-angle-right right'></i></a>");
                menuBuilder.Append("<ul class='nav nav-treeview' style='display: none;'>");
                RenderSubChildMenu(menuBuilder, menuDetails);
                menuBuilder.Append("</ul>");
                menuBuilder.Append("</li>");
            }
            else
            {
                menuBuilder.Append("<li class='nav-item'>");
                RenderMenuItem(menuDetails, childMenuToolTip, childMenuName, menuBuilder);
                menuBuilder.Append("</li>");
            }
            return menuBuilder.ToString();
        }

        private void RenderSubChildMenu(StringBuilder menuBuilder, MenuDetailsInfo menuDetails)
        {
            var menuDetailsInfos = (List<MenuDetailsInfo>)Session["MenuDetails"];
            var subChildMenus = menuDetailsInfos.Where(smenu => smenu.ParentAccessMenuId.Equals(menuDetails.AccessMenuId) && (smenu.HasAccess.Equals("Y")));

            foreach (var subChildMenu in subChildMenus)
            {
                StringBuilder subChildMenuBuilder = new StringBuilder();
                string subChildMenuToolTip = subChildMenu.DisplayName;
                string subChildMenuName = subChildMenu.DisplayName;
                //string subChildMenuName = (subChildMenu.DisplayName.Length > 20) 
                //    ? string.Format("{0}...", subChildMenu.DisplayName.Substring(0, 20)) 
                //    : subChildMenu.DisplayName;
                subChildMenuBuilder.Append("<li class='nav-item'>");
                //subChildMenuBuilder.Append($"<a href='{subChildMenu.MenuName}.aspx?Child={subChildMenu.AccessMenuId}' class='nav-link' title='{subChildMenuToolTip}'>");
                //subChildMenuBuilder.Append("<i class='far fa-dot-circle nav-icon'></i>");
                //subChildMenuBuilder.Append($" <p> {subChildMenuName}</p>");
                //subChildMenuBuilder.Append("</a>");
                RenderMenuItem(subChildMenu, subChildMenuToolTip, subChildMenuName, subChildMenuBuilder, true);
                subChildMenuBuilder.Append("</li>");
                menuBuilder.Append(subChildMenuBuilder);
            }
        }

        private string BuildLoyaltyUiUrl(string pathKey, string fallbackPath)
        {
            string loyaltyUiBaseUrl = ConfigurationManager.AppSettings["LoyaltyUi:BaseUrl"];
            string configuredPath = ConfigurationManager.AppSettings[pathKey];

            if (string.IsNullOrWhiteSpace(loyaltyUiBaseUrl))
            {
                loyaltyUiBaseUrl = ConfigurationManager.AppSettings["LoyaltyUi:LoggedOutUrl"];
                if (!string.IsNullOrWhiteSpace(loyaltyUiBaseUrl) && loyaltyUiBaseUrl.EndsWith("/loggedout", StringComparison.InvariantCultureIgnoreCase))
                {
                    loyaltyUiBaseUrl = loyaltyUiBaseUrl.Substring(0, loyaltyUiBaseUrl.Length - "/loggedout".Length);
                }
            }

            return CombineUrl(loyaltyUiBaseUrl, string.IsNullOrWhiteSpace(configuredPath) ? fallbackPath : configuredPath);
        }

        private static string CombineUrl(string baseUrl, string pathOrUrl)
        {
            if (string.IsNullOrWhiteSpace(pathOrUrl))
            {
                return baseUrl ?? string.Empty;
            }

            Uri absoluteUri;
            if (Uri.TryCreate(pathOrUrl, UriKind.Absolute, out absoluteUri))
            {
                return absoluteUri.ToString();
            }

            if (string.IsNullOrWhiteSpace(baseUrl))
            {
                return pathOrUrl;
            }

            return string.Format("{0}/{1}", baseUrl.TrimEnd('/'), pathOrUrl.TrimStart('/'));
        }

        private static string BuildLoyaltyUiChildTabLink(string url, string toolTip, string text)
        {
            string href = HttpUtility.HtmlAttributeEncode(url ?? string.Empty);
            string title = HttpUtility.HtmlAttributeEncode(toolTip ?? string.Empty);
            string displayText = HttpUtility.HtmlEncode(text ?? string.Empty);
            string jsUrl = HttpUtility.JavaScriptStringEncode(url ?? string.Empty);

            return string.Format(
                "<a href='{0}' class='nav-link' title='{1}' target='_blank' onclick=\"window.open('{2}', '_blank'); return false;\"><p>{3}</p> </a>",
                href,
                title,
                jsUrl,
                displayText);
        }

        private void RenderMenuItem(MenuDetailsInfo menuDetails, string childMenuToolTip, string childMenuName, StringBuilder menuBuilder, bool isSubChild = false)
        {
            if (menuDetails.MenuName.ContainsCaseCompared("ResetTier_Popup"))
            {
                var resetTiermenu = GetModalPopupMenu(menuDetails.DisplayName, menuDetails.MenuName, childMenuName, childMenuToolTip, menuDetails.AccessMenuId, isSubChild, "295px", "400px");
                menuBuilder.Append(resetTiermenu);
            }
            else if (menuDetails.MenuName.ContainsCaseCompared("ManageContactInformation"))
            {
                if ((PlayerId != 0) && (Session["DisableotherFunctionsEditPatron"] == null))
                {
                    var contactMenu = GetModalPopupMenu(menuDetails.DisplayName, menuDetails.MenuName, childMenuName, childMenuToolTip, menuDetails.AccessMenuId, isSubChild);
                    menuBuilder.Append(contactMenu);
                }
                else
                {
                    menuBuilder.Append($"<a class='nav-link' title='{childMenuToolTip}'>");
                    //menuBuilder.Append("<i class='far fa-circle nav-icon'></i>");
                    menuBuilder.Append($"<p>{childMenuName}</p></a> ");
                }
            }
            else if (menuDetails.MenuName.ContainsCaseCompared("ViewComment_Popup"))
            {
                PlayerRestriction restriction = IsExcluded(Restrictions.PlayerComment, _propertyId, PlayerId, _objGroupPermission.DAPOVERRIDE);
                if (restriction.IsRestricted || _Deceased || _IsMergeVictim || Archived)
                {
                    string message = restriction.IsRestricted ? string.Format(GlobalConstants.CONFIGURABLE_EXCLUSION_MESSAGE, restriction.ExclusionPlan.ExclusionPlanName) : GlobalConstants.FUNCTIONNOTALLOWED;
                    message = message.Replace(GlobalConstants.SINGLE_QUOTE, GlobalConstants.REPLACE_SINGLE_QUOTE);
                    var warnPopupMenuItem = GetWarningModalPopupMenu(Globalize("Alert"), message, childMenuName, childMenuToolTip, isSubChild);
                    menuBuilder.Append(warnPopupMenuItem);
                }
                else
                {
                    if (!PlayerId.Equals(0) && (Session["CommentHeader"] != null) && (Session["DisableotherFunctionsEditPatron"] == null))
                    {
                        var viewCommentMenu = GetModalPopupMenu(Session["CommentHeader"].ToString(), menuDetails.MenuName, childMenuName, childMenuToolTip, menuDetails.AccessMenuId, isSubChild, "lg", "500px");
                        menuBuilder.Append(viewCommentMenu);
                    }
                    else
                    {
                        menuBuilder.Append($"<a class='nav-link' title='{childMenuToolTip}'>");
                        menuBuilder.Append($"<p>{childMenuName}</p></a> ");
                    }
                }
            }
            else if (menuDetails.MenuName.ContainsCaseCompared("ManagePlayerInterests_Popup"))
            {
                if (IsMergeBlocked(menuDetails.MenuName) || _Deceased || IsMenuRestricted(menuDetails.MenuName) || Archived)
                {
                    string message = RestrictedMessage(menuDetails.MenuName);
                    var popupMenuUrl = GetWarningModalPopupMenu(Globalize("Alert"), message, childMenuName, childMenuToolTip, isSubChild);
                    menuBuilder.Append(popupMenuUrl);

                }
                else if (Session["DisableotherFunctionsEditPatron"] == null && !PlayerId.Equals(0))
                {
                    var popupMenuUrl = GetModalPopupMenu($"{menuDetails.DisplayName}", menuDetails.MenuName, childMenuName, childMenuToolTip, menuDetails.AccessMenuId, isSubChild, "lg", "500px");
                    menuBuilder.Append(popupMenuUrl);
                }
                else
                {
                    menuBuilder.Append($"<a class='nav-link' title='{childMenuToolTip}'>");
                    menuBuilder.Append($"<p>{childMenuName}</p></a> ");
                }

            }
            else if (menuDetails.MenuName.ContainsCaseCompared("PlayerTransactionLog_Popup"))
            {
                if (Session["str_UniversalPlayerID"] != null && (Session["DisableotherFunctionsEditPatron"] == null))
                {
                    if (!PlayerId.Equals(0))
                    {

                        var popupMenuUrl = GetModalPopupMenu($"{menuDetails.DisplayName} - {Session["str_UniversalPlayerID"]}", menuDetails.MenuName, childMenuName, childMenuToolTip, menuDetails.AccessMenuId, isSubChild, string.Empty, "430px");
                        menuBuilder.Append(popupMenuUrl);
                    }
                    else
                    {
                        menuBuilder.Append($"<a class='nav-link' title='{childMenuToolTip}'>");
                        //menuBuilder.Append("<i class='far fa-circle nav-icon'></i>");
                        menuBuilder.Append($"<p>{childMenuName}</p></a> ");
                    }
                }
            }
            else if (menuDetails.MenuName.ContainsCaseCompared("ViewBucketBalances_Popup"))
            {
                if (PlayerId.Equals(0))
                {
                    menuBuilder.Append($"<a class='nav-link' title='{childMenuToolTip}'>");
                    //menuBuilder.Append("<i class='far fa-circle nav-icon'></i>");
                    menuBuilder.Append($"<p>{childMenuName}</p></a> ");
                }
                else
                {
                    var popupMenuUrl = GetModalPopupMenu($"{menuDetails.DisplayName}", menuDetails.MenuName, childMenuName, childMenuToolTip, menuDetails.AccessMenuId, isSubChild, string.Empty, "460px");
                    menuBuilder.Append(popupMenuUrl);
                }
            }

            else if (menuDetails.MenuName.ContainsCaseCompared("PlayerArchivalStatus_Popup") && !Archived && !_Dap)
            {

                if (PlayerId.Equals(0))
                {
                    menuBuilder.Append($"<a class='nav-link' title='{childMenuToolTip}'>");
                    menuBuilder.Append($"<p>{childMenuName}</p></a> ");
                }
                else
                {
                    var popupMenuUrl = GetModalPopupMenu($"{menuDetails.DisplayName}", menuDetails.MenuName, childMenuName, childMenuToolTip, menuDetails.AccessMenuId, isSubChild, string.Empty, "300px");
                    menuBuilder.Append(popupMenuUrl);

                }

            }

            else if (menuDetails.MenuName.ContainsCaseCompared("PropertyPlay_Popup"))
            {
                if (IsMergeBlocked(menuDetails.MenuName) || _Deceased || IsMenuRestricted(menuDetails.MenuName))
                {
                    string message = RestrictedMessage(menuDetails.MenuName);
                    var popupMenuUrl = GetWarningModalPopupMenu(Globalize("Alert"), message, childMenuName, childMenuToolTip, isSubChild);
                    menuBuilder.Append(popupMenuUrl);
                }
                else if (PlayerId.Equals(0))
                {
                    menuBuilder.Append($"<a class='nav-link' title='{childMenuToolTip}'>");
                    //menuBuilder.Append("<i class='far fa-circle nav-icon'></i>");
                    menuBuilder.Append($"<p>{childMenuName}</p></a> ");
                }
                else
                {
                    var popupMenuUrl = GetModalPopupMenu($"{menuDetails.DisplayName}", menuDetails.MenuName, childMenuName, childMenuToolTip, menuDetails.AccessMenuId, isSubChild, string.Empty, "420px");
                    menuBuilder.Append(popupMenuUrl);
                }
            }
            else if (menuDetails.MenuName.ContainsCaseCompared("AdjustBucketValue_Popup"))
            {
                if (IsMergeBlocked(menuDetails.MenuName) || _Deceased || IsMenuRestricted(menuDetails.MenuName) || Archived)
                {
                    string message = RestrictedMessage(menuDetails.MenuName);
                    var popupMenuUrl = GetWarningModalPopupMenu(Globalize("Alert"), message, childMenuName, childMenuToolTip, isSubChild);
                    menuBuilder.Append(popupMenuUrl);
                }
                else if (PlayerId.Equals(0))
                {
                    menuBuilder.Append($"<a class='nav-link' title='{childMenuToolTip}'>");
                    //menuBuilder.Append("<i class='far fa-circle nav-icon'></i>");
                    menuBuilder.Append($"<p>{childMenuName}</p></a> ");
                }
                else
                {
                    var popupMenuUrl = GetModalPopupMenu($"{menuDetails.DisplayName}", menuDetails.MenuName, childMenuName, childMenuToolTip, menuDetails.AccessMenuId, isSubChild, string.Empty, "455px");
                    menuBuilder.Append(popupMenuUrl);
                }
            }
            else if (menuDetails.MenuName.ContainsCaseCompared("ViewConfigurableExclusion_Popup"))
            {
                if (_Deceased || _IsMergeVictim || Archived)
                {
                    var warnPopupMenuItem = GetWarningModalPopupMenu(Globalize("Alert"), INACTIVEPLAYER_MESSAGE, childMenuName, childMenuToolTip, isSubChild);
                    menuBuilder.Append(warnPopupMenuItem);
                }
                else if (Session["str_UniversalPlayerID"] != null && (Session["DisableotherFunctionsEditPatron"] == null))
                {
                    if (PlayerId.Equals(0))
                    {
                        menuBuilder.Append($"<a class='nav-link' title='{childMenuToolTip}'>");
                        //menuBuilder.Append("<i class='far fa-circle nav-icon'></i>");
                        menuBuilder.Append($"<p>{childMenuName}</p></a> ");
                    }
                    else
                    {
                        var popupMenuUrl = GetModalPopupMenu($"{menuDetails.DisplayName} - {Session["str_UniversalPlayerID"]}", menuDetails.MenuName, childMenuName, childMenuToolTip, menuDetails.AccessMenuId, isSubChild, string.Empty, "540px");
                        menuBuilder.Append(popupMenuUrl);
                    }
                }
            }
            else if (menuDetails.MenuName.ContainsCaseCompared("ViewTierInformation_Popup"))
            {
                if (IsMergeBlocked(menuDetails.MenuName) || _Deceased || IsMenuRestricted(menuDetails.MenuName))
                {
                    string message = RestrictedMessage(menuDetails.MenuName);
                    var popupMenuUrl = GetWarningModalPopupMenu(Globalize("Alert"), message, childMenuName, childMenuToolTip, isSubChild);
                    menuBuilder.Append(popupMenuUrl);
                }
                else if (!PlayerId.Equals(0) && Session["str_UniversalPlayerID"] != null
                    && (Session["DisableotherFunctionsEditPatron"] == null))
                {
                    var popupMenuUrl = GetModalPopupMenu($"{menuDetails.DisplayName}", menuDetails.MenuName, childMenuName, childMenuToolTip, menuDetails.AccessMenuId, isSubChild, string.Empty, "400px");
                    menuBuilder.Append(popupMenuUrl);
                }
                else
                {
                    menuBuilder.Append($"<a class='nav-link' title='{childMenuToolTip}'>");
                    //menuBuilder.Append("<i class='far fa-circle nav-icon'></i>");
                    menuBuilder.Append($"<p>{childMenuName}</p></a> ");
                }
            }
            else if (menuDetails.MenuName.ContainsCaseCompared("UnLinkPlayer_Popup") && !Archived)
            {
                if (IsMergeBlocked(menuDetails.MenuName) || _Deceased || IsMenuRestricted(menuDetails.MenuName))
                {
                    string message = RestrictedMessage(menuDetails.MenuName);
                    var popupMenuUrl = GetWarningModalPopupMenu(Globalize("Alert"), message, childMenuName, childMenuToolTip, isSubChild);
                    menuBuilder.Append(popupMenuUrl);
                }
                else if (!PlayerId.Equals(0) && Session["str_UniversalPlayerID"] != null)
                {
                    var popupMenuUrl = GetModalPopupMenu($"{menuDetails.DisplayName}", menuDetails.MenuName, childMenuName, childMenuToolTip, menuDetails.AccessMenuId, isSubChild, string.Empty, "300px");
                    menuBuilder.Append(popupMenuUrl);
                }
                else
                {
                    menuBuilder.Append($"<a class='nav-link' title='{childMenuToolTip}'>");
                    //menuBuilder.Append("<i class='far fa-circle nav-icon'></i>");
                    menuBuilder.Append($"<p>{childMenuName}</p></a> ");
                }
            }
            else if (menuDetails.MenuName.ContainsCaseCompared("LinkPlayer_Popup") && !Archived)
            {
                if (IsMergeBlocked(menuDetails.MenuName) || _Deceased || IsMenuRestricted(menuDetails.MenuName))
                {
                    string message = RestrictedMessage(menuDetails.MenuName);
                    var popupMenuUrl = GetWarningModalPopupMenu(Globalize("Alert"), message, childMenuName, childMenuToolTip, isSubChild);
                    menuBuilder.Append(popupMenuUrl);
                }
                else if (!PlayerId.Equals(0) && Session["str_UniversalPlayerID"] != null)
                {
                    var popupMenuUrl = GetModalPopupMenu($"{menuDetails.DisplayName}", menuDetails.MenuName, childMenuName, childMenuToolTip, menuDetails.AccessMenuId, isSubChild, string.Empty, "400px");
                    menuBuilder.Append(popupMenuUrl);
                }
                else
                {
                    menuBuilder.Append($"<a class='nav-link' title='{childMenuToolTip}'>");
                    //menuBuilder.Append("<i class='far fa-circle nav-icon'></i>");
                    menuBuilder.Append($"<p>{childMenuName}</p></a> ");
                }
            }
            else if (menuDetails.MenuName.ContainsCaseCompared("AwardEventPrizeRedemptionHistory"))
            {
                if (PlayerId != 0)
                {
                    menuBuilder.Append($"<a href='{menuDetails.MenuName}.aspx?Child={menuDetails.AccessMenuId}&PlayerId={PlayerId}' class='nav-link' title='{childMenuToolTip}'>");
                    //menuBuilder.Append("<i class='far fa-circle nav-icon'></i>");
                    menuBuilder.Append($"<p>{childMenuName}</p> </a>");
                }
                else
                {
                    menuBuilder.Append($"<a class='nav-link' title='{childMenuToolTip}'>");
                    //menuBuilder.Append("<i class='far fa-circle nav-icon'></i>");
                    menuBuilder.Append($"<p>{childMenuName}</p></a> ");
                }
            }
            else if (menuDetails.MenuName.ContainsCaseCompared("CaptureIDImageTwo_Popup"))
            {
                if (StaticGlobalInfo.objConfigInfo.DisplayCaptureIdImage)
                {
                    if (IsMergeBlocked(menuDetails.MenuName) || _Deceased || IsMenuRestricted(menuDetails.MenuName))
                    {
                        string message = RestrictedMessage(menuDetails.MenuName);
                        var popupMenuUrl = GetWarningModalPopupMenu(Globalize("Alert"), message, childMenuName, childMenuToolTip, isSubChild);
                        menuBuilder.Append(popupMenuUrl);
                    }
                    else if (PlayerId.Equals(0))
                    {
                        menuBuilder.Append($"<a class='nav-link' title='{childMenuToolTip}'>");
                        //menuBuilder.Append("<i class='far fa-circle nav-icon'></i>");
                        menuBuilder.Append($"<p>{childMenuName}</p></a> ");
                    }
                    else
                    {
                        ArchivedMenuItem(menuDetails, childMenuToolTip, childMenuName, menuBuilder, isSubChild, "430px");
                    }
                }
            }
            else if (menuDetails.MenuName.ContainsCaseCompared("SelectPrintCardNumber_Popup"))
            {
                if (IsMergeBlocked(menuDetails.MenuName) || _Deceased || IsMenuRestricted(menuDetails.MenuName))
                {
                    string message = RestrictedMessage(menuDetails.MenuName);
                    var popupMenuUrl = GetWarningModalPopupMenu(Globalize("Alert"), message, childMenuName, childMenuToolTip, isSubChild);
                    menuBuilder.Append(popupMenuUrl);
                }
                else if (PlayerId.Equals(0))
                {
                    menuBuilder.Append($"<a class='nav-link' title='{childMenuToolTip}'>");
                    //menuBuilder.Append("<i class='far fa-circle nav-icon'></i>");
                    menuBuilder.Append($"<p>{childMenuName}</p></a> ");
                }
                else
                {
                    ArchivedMenuItem(menuDetails, childMenuToolTip, childMenuName, menuBuilder, isSubChild, "265px");
                }
            }
            else if (menuDetails.MenuName.ContainsCaseCompared("CaptureIDImage_Popup"))
            {
                if (IsMergeBlocked(menuDetails.MenuName) || _Deceased || IsMenuRestricted(menuDetails.MenuName))
                {
                    string message = RestrictedMessage(menuDetails.MenuName);
                    var popupMenuUrl = GetWarningModalPopupMenu(Globalize("Alert"), message, childMenuName, childMenuToolTip, isSubChild);
                    menuBuilder.Append(popupMenuUrl);
                }
                else if (PlayerId.Equals(0))
                {
                    menuBuilder.Append($"<a class='nav-link' title='{childMenuToolTip}'>");
                    //menuBuilder.Append("<i class='far fa-circle nav-icon'></i>");
                    menuBuilder.Append($"<p>{childMenuName}</p></a> ");
                }
                else
                {
                    ArchivedMenuItem(menuDetails, childMenuToolTip, childMenuName, menuBuilder, isSubChild, "430px");
                }
            }
            else if (menuDetails.MenuName.ContainsCaseCompared("playerinfosync_popup"))
            {
                if (_Deceased || IsMenuRestricted(menuDetails.MenuName) || Archived)
                {
                    string message = RestrictedMessage(menuDetails.MenuName);
                    var popupMenuUrl = GetWarningModalPopupMenu(Globalize("Alert"), message, childMenuName, childMenuToolTip, isSubChild);
                    menuBuilder.Append(popupMenuUrl);
                }
                else
                {
                    if (Session["DisableotherFunctionsEditPatron"] == null && !PlayerId.Equals(0))
                    {
                        var popupMenuUrl = GetModalPopupMenu($"{menuDetails.DisplayName}", menuDetails.MenuName, childMenuName, childMenuToolTip, menuDetails.AccessMenuId, isSubChild);
                        menuBuilder.Append(popupMenuUrl);
                    }
                    else
                    {
                        menuBuilder.Append($"<a class='nav-link' title='{childMenuToolTip}'>");
                        //menuBuilder.Append("<i class='far fa-circle nav-icon'></i>");
                        menuBuilder.Append($"<p>{childMenuName}</p></a> ");
                    }
                }
            }
            else if (menuDetails.MenuName.ContainsCaseCompared("_Popup"))
            {
                if (
                    (!_TempPlayer && !_Deceased && !_IsMergeVictim && ((!IsMenuRestricted(menuDetails.MenuName) && !Archived) || menuDetails.MenuName.ContainsCaseCompared("PropertyPlay_Popup"))) ||
                    (menuDetails.MenuName.IsIn("PushPlayerEnrollment_Popup", "SelectPrintCardNumber_Popup") && !_Deceased && !IsMenuRestricted(menuDetails.MenuName) && !Archived)
                   )
                {
                    if (IsMergeBlocked(menuDetails.MenuName))
                    {
                        var popupMenuUrl = GetWarningModalPopupMenu(Globalize("Alert"), GlobalConstants.FUNCTIONNOTALLOWED, childMenuName, childMenuToolTip, isSubChild);
                        menuBuilder.Append(popupMenuUrl);
                    }
                    else
                    {
                        if (menuDetails.MenuName.ContainsCaseCompared("DeleteDAPAccount_Popup"))
                        {
                            if (_objGroupPermission.DELETEDAPACCOUNT || _objGroupPermission.DELETEPROPDAP)
                            {
                                if (Session["DisableotherFunctionsEditPatron"] == null && !PlayerId.Equals(0))
                                {
                                    var popupMenuUrl = GetModalPopupMenu($"{menuDetails.DisplayName}", menuDetails.MenuName, childMenuName, childMenuToolTip, menuDetails.AccessMenuId, isSubChild);
                                    menuBuilder.Append(popupMenuUrl);
                                }
                                else
                                {
                                    menuBuilder.Append($"<a class='nav-link' title='{childMenuToolTip}'>");
                                    //menuBuilder.Append("<i class='far fa-circle nav-icon'></i>");
                                    menuBuilder.Append($"<p>{childMenuName}</p></a> ");
                                }
                            }
                        }
                        else if (menuDetails.MenuName.ContainsCaseCompared("PinEntry_Popup"))
                        {
                            if (menuDetails.DisplayName.Equals(RESET_PIN, StringComparison.InvariantCultureIgnoreCase))
                            {
                                if (_IsPinLocked)
                                {
                                    var popupMenuUrl = GetWarningModalPopupMenu(Globalize("Alert"), BADPIN_MESSAGE, childMenuName, childMenuToolTip, isSubChild);
                                    menuBuilder.Append(popupMenuUrl);
                                }
                                else
                                {
                                    if (Session[PLAYER_PIN_INFO] != null)
                                    {
                                        ATI.Loyalty.PlayerPin.PlayerPin objPin = (ATI.Loyalty.PlayerPin.PlayerPin)Session[PLAYER_PIN_INFO];
                                        if (!String.IsNullOrWhiteSpace(objPin?.Pin))
                                        {
                                            if (Session["DisableotherFunctionsEditPatron"] == null && !PlayerId.Equals(0))
                                            {
                                                var popupMenuUrl = GetModalPopupMenu($"{menuDetails.DisplayName}", menuDetails.MenuName, childMenuName, childMenuToolTip, menuDetails.AccessMenuId, isSubChild, string.Empty, "297px");
                                                menuBuilder.Append(popupMenuUrl);
                                            }
                                            else
                                            {
                                                menuBuilder.Append($"<a class='nav-link' title='{childMenuToolTip}'>");
                                                //menuBuilder.Append("<i class='far fa-circle nav-icon'></i>");
                                                menuBuilder.Append($"<p>{childMenuName}</p></a> ");
                                            }
                                        }
                                    }
                                }
                            }
                            else if (menuDetails.DisplayName.Equals(ADD_PIN, StringComparison.InvariantCultureIgnoreCase))
                            {
                                if (Session[PLAYER_PIN_INFO] == null && !PlayerId.Equals(0))
                                {
                                    var popupMenuUrl = GetModalPopupMenu($"{menuDetails.DisplayName}", menuDetails.MenuName, childMenuName, childMenuToolTip, menuDetails.AccessMenuId, isSubChild);
                                    menuBuilder.Append(popupMenuUrl);
                                }
                                else if (Session[PLAYER_PIN_INFO] != null && !PlayerId.Equals(0))
                                {
                                    ATI.Loyalty.PlayerPin.PlayerPin objPin = (ATI.Loyalty.PlayerPin.PlayerPin)Session[PLAYER_PIN_INFO];
                                    if (String.IsNullOrWhiteSpace(objPin.Pin))
                                    {
                                        var popupMenuUrl = GetModalPopupMenu($"{menuDetails.DisplayName}", menuDetails.MenuName, childMenuName, childMenuToolTip, menuDetails.AccessMenuId, isSubChild);
                                        menuBuilder.Append(popupMenuUrl);
                                    }
                                }
                                else
                                {
                                    menuBuilder.Append($"<a class='nav-link' title='{childMenuToolTip}'>");
                                    //menuBuilder.Append("<i class='far fa-circle nav-icon'></i>");
                                    menuBuilder.Append($"<p>{childMenuName}</p></a> ");
                                }

                            }
                        }
                        else if (menuDetails.MenuName.ContainsCaseCompared("PushPlayerEnrollment_Popup"))
                        {
                            if (Session["DisableotherFunctionsEditPatron"] == null && !PlayerId.Equals(0))
                            {
                                var popupMenuUrl = GetModalPopupMenu($"{menuDetails.DisplayName}", menuDetails.MenuName, childMenuName, childMenuToolTip, menuDetails.AccessMenuId, isSubChild);
                                menuBuilder.Append(popupMenuUrl);
                            }
                            else
                            {
                                menuBuilder.Append($"<a class='nav-link' title='{childMenuToolTip}'>");
                                //menuBuilder.Append("<i class='far fa-circle nav-icon'></i>");
                                menuBuilder.Append($"<p>{childMenuName}</p></a> ");
                            }
                        }
                        else if (menuDetails.MenuName.ContainsCaseCompared("AdjustPlayerTier_Popup"))
                        {
                            if (Session["DisableotherFunctionsEditPatron"] == null && !PlayerId.Equals(0))
                            {
                                var popupMenuUrl = GetModalPopupMenu($"{menuDetails.DisplayName}", menuDetails.MenuName, childMenuName, childMenuToolTip, menuDetails.AccessMenuId, isSubChild, string.Empty, "400px");
                                menuBuilder.Append(popupMenuUrl);
                            }
                            else
                            {
                                menuBuilder.Append($"<a class='nav-link' title='{childMenuToolTip}'>");
                                //menuBuilder.Append("<i class='far fa-circle nav-icon'></i>");
                                menuBuilder.Append($"<p>{childMenuName}</p></a> ");
                            }
                        }
                        else
                        {
                            if (Session["DisableotherFunctionsEditPatron"] == null)
                            {
                                var popupMenuUrl = GetModalPopupMenu($"{menuDetails.DisplayName}", menuDetails.MenuName, childMenuName, childMenuToolTip, menuDetails.AccessMenuId, isSubChild);
                                menuBuilder.Append(popupMenuUrl);
                            }
                            else
                            {
                                menuBuilder.Append($"<a class='nav-link' title='{childMenuToolTip}'>");
                                //menuBuilder.Append("<i class='far fa-circle nav-icon'></i>");
                                menuBuilder.Append($"<p>{childMenuName}</p></a> ");
                            }
                        }
                    }
                }
                else
                {
                    string message = RestrictedMessage(menuDetails.MenuName);
                    var popupMenuUrl = GetWarningModalPopupMenu(Globalize("Alert"), message, childMenuName, childMenuToolTip, isSubChild);
                    menuBuilder.Append(popupMenuUrl);
                }
            }
            else if (menuDetails.MenuName.ContainsCaseCompared("_DAP"))
            {
                if ((PlayerId != 0) && (Session["DisableotherFunctionsEditPatron"] == null))
                {
                    if (IsMergeBlocked(menuDetails.MenuName))
                    {
                        var popupMenuUrl = GetWarningModalPopupMenu(Globalize("Alert"), INACTIVEPLAYER_MESSAGE, childMenuName, childMenuToolTip, isSubChild);
                        menuBuilder.Append(popupMenuUrl);
                    }
                    else
                    {
                        menuBuilder.Append($"<a href='{menuDetails.MenuName}.aspx?Child={menuDetails.AccessMenuId}' class='nav-link' title='{childMenuToolTip}'>");
                        //menuBuilder.Append("<i class='far fa-circle nav-icon'></i>");
                        menuBuilder.Append($"<p>{childMenuName}</p> </a>");
                    }
                }
                else
                {
                    menuBuilder.Append($"<a class='nav-link' title='{childMenuToolTip}'>");
                    //menuBuilder.Append("<i class='far fa-circle nav-icon'></i>");
                    menuBuilder.Append($"<p>{childMenuName}</p></a> ");
                }
            }
            else if (menuDetails.MenuName.ContainsCaseCompared("HotelReservationHistory"))
            {
                if ((PlayerId != 0) && (Session["DisableotherFunctionsEditPatron"] == null))
                {
                    menuBuilder.Append($"<a href='{menuDetails.MenuName}.aspx?Child={menuDetails.AccessMenuId}' class='nav-link' title='{childMenuToolTip}'>");
                    //menuBuilder.Append("<i class='far fa-circle nav-icon'></i>");
                    menuBuilder.Append($"<p>{childMenuName}</p> </a>");
                }
                else
                {
                    menuBuilder.Append($"<a class='nav-link' title='{childMenuToolTip}'>");
                    //menuBuilder.Append("<i class='far fa-circle nav-icon'></i>");
                    menuBuilder.Append($"<p>{childMenuName}</p></a> ");
                }
            }
            else if (menuDetails.DisplayName == "Edit Patron Data" && (_Deceased || IsMenuRestricted(menuDetails.MenuName) || _IsMergeVictim || Archived))
            {
                if (PlayerId != 0)
                {
                    string message = RestrictedMessage(menuDetails.MenuName);
                    var warnPopupMenuItem = GetWarningModalPopupMenu(Globalize("Alert"), message, childMenuName, childMenuToolTip, isSubChild);
                    menuBuilder.Append(warnPopupMenuItem);
                }
                else
                {
                    menuBuilder.Append($"<a href='{menuDetails.MenuName}.aspx?Child={menuDetails.AccessMenuId}' class='nav-link' title='{childMenuToolTip}'>");
                    //menuBuilder.Append("<i class='far fa-circle nav-icon'></i>");
                    menuBuilder.Append($"<p>{childMenuName}</p> </a>");
                }
            }
            else if (menuDetails.MenuName.ContainsCaseCompared("PurgeException"))
            {
                menuBuilder.Append($"<a href='{menuDetails.MenuName}.aspx?Child={menuDetails.AccessMenuId}' class='nav-link' title='{childMenuToolTip}'>");
                //menuBuilder.Append("<i class='far fa-circle nav-icon'></i>");
                menuBuilder.Append($"<p>{menuDetails.DisplayName.Replace("Comp Dollar", ATI.Loyalty.WebApp.Global.DisplayName.DisplayNameComps)}</p> </a>");
            }
            else if (menuDetails.CustomContentID != 0)
            {
                StringBuilder modalLinkBuilder = new StringBuilder();
                modalLinkBuilder.Append($"<a onclick=\"launchWindow('#dialog1','CustomContent.aspx?ContentID={menuDetails.CustomContentID}&IsMenuOption=true','{menuDetails.DisplayName}','1')\" class='nav-link' title='{childMenuToolTip}'>");
                if (isSubChild)
                {
                    //modalLinkBuilder.Append("<i class='far fa-dot-circle nav-icon'></i>");
                }
                else
                {
                    //modalLinkBuilder.Append("<i class='far fa-circle nav-icon'></i>");
                }
                modalLinkBuilder.Append($"<p>{menuDetails.DisplayName}</p></a> ");
                menuBuilder.Append(modalLinkBuilder);
            }
            else
            {
                if (IsMergeBlocked(menuDetails.MenuName))
                {
                    var warnPopupMenuItem = GetWarningModalPopupMenu(Globalize("Alert"), INACTIVEPLAYER_MESSAGE, childMenuName, childMenuToolTip, isSubChild);
                    menuBuilder.Append(warnPopupMenuItem);
                }
                else
                {
                    if (menuDetails.DisplayName == "Edit Patron Data")
                    {
                        StringBuilder modalLinkBuilder = new StringBuilder();
                        modalLinkBuilder.Append($"<a onclick=\"EditEnrollPlayer()\" class='nav-link' title='{childMenuToolTip}'>");
                        if (isSubChild)
                        {
                            //modalLinkBuilder.Append("<i class='far fa-dot-circle nav-icon'></i>");
                        }
                        else
                        {
                            //modalLinkBuilder.Append("<i class='far fa-circle nav-icon'></i>");
                        }
                        modalLinkBuilder.Append($"<p>{menuDetails.DisplayName}</p></a> ");
                        menuBuilder.Append(modalLinkBuilder);
                    }
                    else if (menuDetails.MenuName.Equals("AwardEventPrizeRedemptionHistory", StringComparison.InvariantCultureIgnoreCase))
                    {
                        if (Session["PlayerId"] != null)
                        {
                            menuBuilder.Append($"<a href='{menuDetails.MenuName}.aspx?Child={menuDetails.AccessMenuId}' class='nav-link' title='{childMenuToolTip}'>");

                        }
                        else
                        {
                            menuBuilder.Append($"<a class='nav-link' title='{childMenuToolTip}'>");

                        }
                        menuBuilder.Append($"<p>{childMenuName}</p> </a>");
                    }
                    else if (menuDetails.MenuName.ContainsCaseCompared("BalanceExpiration") && !menuDetails.MenuName.ContainsCaseCompared("BulkBalanceExpiration"))
                    {
                        if ((_Dap && !_objGroupPermission.DAPOVERRIDE) || _Deceased || _IsMergeVictim || Archived)
                        {
                            string message = RestrictedMessage(menuDetails.MenuName);
                            var popupMenuUrl = GetWarningModalPopupMenu(Globalize("Alert"), message, childMenuName, childMenuToolTip, isSubChild);
                            menuBuilder.Append(popupMenuUrl);
                        }
                        else
                        {
                            if (PlayerId != 0)
                            {
                                menuBuilder.Append($"<a href='{menuDetails.MenuName}.aspx?Child={menuDetails.AccessMenuId}' class='nav-link' title='{childMenuToolTip}'>");
                            }
                            else
                            {
                                menuBuilder.Append($"<a class='nav-link' title='{childMenuToolTip}'>");
                            }
                            menuBuilder.Append($"<p>{childMenuName}</p> </a>");
                        }

                    }
                    else if (menuDetails.MenuName.Equals("AutoConfigurations", StringComparison.InvariantCultureIgnoreCase))
                    {
                        string autoConfigUrl = BuildLoyaltyUiUrl("LoyaltyUi:UpdateConfigurationPath", "/updateconfiguration");
                        menuBuilder.Append(BuildLoyaltyUiChildTabLink(autoConfigUrl, childMenuToolTip, childMenuName));
                    }
                    else if (menuDetails.MenuName.Equals("ManageRewardsRuleList", StringComparison.InvariantCultureIgnoreCase))
                    {
                        string manageRewardRuleUrl = BuildLoyaltyUiUrl("LoyaltyUi:RewardRuleListPath", "/rewardrulelist");
                        menuBuilder.Append(BuildLoyaltyUiChildTabLink(manageRewardRuleUrl, childMenuToolTip, childMenuName));
                    }
                    else if (menuDetails.MenuName.Equals("ManageAssetGroups", StringComparison.InvariantCultureIgnoreCase))
                    {                        
                        menuBuilder.Append($"<a href='{menuDetails.MenuName}.aspx?Child={menuDetails.AccessMenuId}' class='nav-link' title='{childMenuToolTip}'>");
                        childMenuName = (childMenuName.Length > 32)
                                            ? string.Format("{0}...", childMenuName.Substring(0, 32))
                                            : childMenuName;

                        menuBuilder.Append($"<p>{childMenuName}</p> </a>");
                    }
                    else
                    {

                        menuBuilder.Append($"<a href='{menuDetails.MenuName}.aspx?Child={menuDetails.AccessMenuId}' class='nav-link' title='{childMenuToolTip}'>");


                        if (isSubChild)
                        {
                            //menuBuilder.Append("<i class='far fa-dot-circle nav-icon'></i>");
                        }
                        else
                        {
                            //menuBuilder.Append("<i class='far fa-circle nav-icon'></i>");
                        }
                        menuBuilder.Append($"<p>{childMenuName}</p> </a>");
                    }
                }
            }
        }

        private void ArchivedMenuItem(MenuDetailsInfo menuDetails, string childMenuToolTip, string childMenuName, StringBuilder menuBuilder, bool isSubChild, string popUpWidth)
        {
            if (Archived)
            {
                var warnPopupMenuItem = GetWarningModalPopupMenu(Globalize("Alert"), INACTIVEPLAYER_MESSAGE, childMenuName, childMenuToolTip, isSubChild);
                menuBuilder.Append(warnPopupMenuItem);
            }
            else
            {

                var popupMenuUrl = GetModalPopupMenu($"{menuDetails.DisplayName}", menuDetails.MenuName, childMenuName, childMenuToolTip, menuDetails.AccessMenuId, isSubChild, string.Empty, popUpWidth);
                menuBuilder.Append(popupMenuUrl);
            }
        }

        private StringBuilder GetModalPopupMenu(string popupHeaderTitle, string pageName, string menuDisplayName, string menuToolTip, long accessMenuId, bool isSubChild = false, string popupModalSize = "", string popupHeight = "")
        {
            StringBuilder modalLinkBuilder = new StringBuilder();
            if (pageName.ContainsCaseCompared("ViewConfigurableExclusion_Popup"))
            {
                modalLinkBuilder.Append($"<a onclick=\"LaunchBootstrapModal('MasterPopUp', '{pageName}.aspx?Child={accessMenuId}','{popupHeaderTitle}','{PlayerId}','{popupHeight}')\" class='nav-link' title='{menuToolTip}'>");
            }
            else
            {
                modalLinkBuilder.Append($"<a onclick=\"showModelPopup('{popupHeaderTitle}', '{pageName}.aspx?Child={accessMenuId}&PlayerId={PlayerId}','','','{popupModalSize}','{popupHeight}')\" class='nav-link' title='{menuToolTip}'>");
            }
            if (isSubChild)
            {
                //modalLinkBuilder.Append("<i class='far fa-dot-circle nav-icon'></i>");
            }
            else
            {
                //modalLinkBuilder.Append("<i class='far fa-circle nav-icon'></i>");
            }
            modalLinkBuilder.Append($"<p>{menuDisplayName}</p></a> ");
            return modalLinkBuilder;
        }

        private StringBuilder GetWarningModalPopupMenu(string popupHeaderTitle, string message, string menuDisplayName, string menuToolTip, bool isSubChild = false)
        {
            StringBuilder urlBuilder = new StringBuilder();

            urlBuilder.Append($"<a onclick=\"showModelPopup('{popupHeaderTitle}', '','warn','{message}')\" class='nav-link' title='{menuToolTip}'>");
            if (isSubChild)
            {
                //urlBuilder.Append("<i class='far fa-dot-circle nav-icon'></i>");
            }
            else
            {
                //urlBuilder.Append("<i class='far fa-circle nav-icon'></i>");
            }
            urlBuilder.Append($"<p>{menuDisplayName}</p></a> ");
            return urlBuilder;
        }

        private void GetNavigationMenus(string adGroupList)
        {
            List<MenuDetailsInfo> lstMenuDetailsInfo;
            var funcId = WebAppPageHelper.GetFunctionIdByName("VIEWREWARDRULES", adGroupList);
            if (Session[MENU_DETAILS] == null)
            {
                lstMenuDetailsInfo = (new MenuManager()).getAccessMenu(adGroupList, Convert.ToBoolean(Session[ATI.Loyalty.Common.Shared.GlobalConstants.IsRestrictedPermission]));
                RemoveExtraMenuLink(lstMenuDetailsInfo, funcId);
                Session[MENU_DETAILS] = lstMenuDetailsInfo;
            }
            else
            {
                lstMenuDetailsInfo = (List<MenuDetailsInfo>)Session[MENU_DETAILS];
                RemoveExtraMenuLink(lstMenuDetailsInfo, funcId);
            }
        }

        /// <summary>
        /// Removes the extra menu link.
        /// </summary>
        /// <param name="lstMenuDetailsInfo">The LST menu details information.</param>
        private void RemoveExtraMenuLink(List<MenuDetailsInfo> lstMenuDetailsInfo, int funcId = 0)
        {
            var index = 1;
            var archivalMenulst = lstMenuDetailsInfo.Where(i => i.MenuName == "PlayerArchivalStatus_Popup" && i.HasAccess == "Y").ToList();

            var rewardRuleList = lstMenuDetailsInfo.Where(i => i.MenuName == "ManageRewardsRuleList").ToList();
            if (archivalMenulst.Count() > 1)
            {
                foreach (var archival in archivalMenulst)
                {
                    if (archivalMenulst.Count() > index)
                        lstMenuDetailsInfo.Remove(archival);
                    index = index + 1;
                }
            }
            index = 1;
            if (rewardRuleList.Count() > 1)
            {
                foreach (var reward in rewardRuleList)
                {
                    if (reward.FunctionId != funcId)
                        lstMenuDetailsInfo.Remove(reward);
                    index = index + 1;
                }
            }
        }

        private PlayerRestriction IsExcluded(Restrictions restriction, long propertyId, long playerId, bool overrideRestriction)
        {
            _exclusionManager = new ExclusionManager(GlobalConstants.LOYALTYCONNSTRING);
            PlayerRestriction playerRestriction = _exclusionManager.GetPlayerRestriction(propertyId, playerId, restriction, DateTime.Now, overrideRestriction);
            return playerRestriction != null ? playerRestriction : new PlayerRestriction() { IsRestricted = false };
        }
        private bool IsMergeBlocked(string _MenuName)
        {
            bool BlockStatus = false;
            try
            {
                if (Convert.ToBoolean(Session["MergePlayer"]))
                {
                    switch (_MenuName)
                    {
                        case "ViewBucketBalances_Popup":
                        case "PlayerArchivalStatus_Popup":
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
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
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
                    case "manageplayerinterests_popup":
                        restriction = Restrictions.PlayerInterest;
                        break;
                }

                PlayerRestriction playerRestriction = restriction.HasValue ? IsExcluded(restriction.Value, _propertyId, PlayerId, _objGroupPermission.DAPOVERRIDE) : new PlayerRestriction() { IsRestricted = false };
                exclusionStatus = playerRestriction != null && playerRestriction.IsRestricted;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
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
                    case "manageplayerinterests_popup":
                        restriction = Restrictions.PlayerInterest;
                        break;
                }

                PlayerRestriction playerRestriction = restriction.HasValue ? IsExcluded(restriction.Value, _propertyId, PlayerId, _objGroupPermission.DAPOVERRIDE) : new PlayerRestriction() { IsRestricted = false };
                restrictionMessage = playerRestriction != null && playerRestriction.ExclusionPlan != null && !string.IsNullOrEmpty(playerRestriction.ExclusionPlan.ExclusionPlanName) ? string.Format(GlobalConstants.CONFIGURABLE_EXCLUSION_MESSAGE, playerRestriction.ExclusionPlan.ExclusionPlanName).Replace(GlobalConstants.SINGLE_QUOTE, GlobalConstants.REPLACE_SINGLE_QUOTE) : GlobalConstants.FUNCTIONNOTALLOWED;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            return restrictionMessage;
        }

        private bool IsArchived()
        {
            bool isArchived = false;
            PlayerArchivalStatusDAL objPlayerArchivalStatus = new PlayerArchivalStatusDAL(new LoggingManagerWrapper());
            DataTable dtPlayerArchivalStatus = objPlayerArchivalStatus.FetchPlayerArchivalStatus(PlayerId);
            if ((dtPlayerArchivalStatus?.Rows?.Count ?? 0) > 0)
            {
                isArchived = String.IsNullOrEmpty(dtPlayerArchivalStatus.Rows[0]["Archived"].ToString()) ? false : Convert.ToBoolean(dtPlayerArchivalStatus.Rows[0]["Archived"].ToString());
            }
            return isArchived;
        }

        private bool IsDap()
        {
            bool result = false;
            if (base.Session[DEFAULT_PROP] != null)
            {
                DateTime propertyTime = ATI.Loyalty.Common.Business.Utilities.TimeZoneHelper.Instance.ConvertedPropertyDateTimeByPropertyId(DateTime.Now, _propertyId);
                List<PlayerExclusionFlagStatus> exclusionFlagStatus = _manager.GetPatronExclusionsPlanStatus(PlayerId, propertyTime);
                if (exclusionFlagStatus != null && exclusionFlagStatus.Any())
                {
                    var playerExclusionDap = exclusionFlagStatus.Where(x => x.IsPlayerExclusion == true && x.IsLocalExclusion == false && x.IsConfigurableExclusion == false).FirstOrDefault();
                    result = playerExclusionDap != null ? true : false;
                }
            }
            return result;
        }

        private void SetCardArtImageToMenuSideBar()
        {
            var imageFilePath = Server.MapPath(AppConstants.CardArtImagePath);
            if (!Directory.Exists(imageFilePath))
                return;

            string fileName = string.Empty;
            dvSideBar.Attributes.Remove("style");

            //Get All files from folder and read
            var filesInfolder = Directory.GetFiles(imageFilePath);

            //when images are more than default 
            if (filesInfolder.Length > 1)
            {
                fileName = Path.GetFileName(filesInfolder.FirstOrDefault(x => !(new FileInfo(x)).FullName.Contains(AppConstants.DefaultImageName)));
            }
            else if (filesInfolder.Length.Equals(1))
            {
                //Default Image Name
                fileName = Path.GetFileName(filesInfolder.FirstOrDefault(x => (new FileInfo(x)).FullName.Contains(AppConstants.DefaultImageName)));
            }

            if (!string.IsNullOrEmpty(fileName))
            {
                dvSideBar.Attributes.Add("style", "background-image: url('" + AppConstants.SideBarCardArtImagePath + fileName + "');background-repeat: no-repeat;background-position: bottom;background-size: cover;");
            }
        }

    }
}
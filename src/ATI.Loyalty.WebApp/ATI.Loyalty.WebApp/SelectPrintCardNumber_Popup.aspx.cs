using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.Common.Business.System.Common;
using ATI.Loyalty.Common.Data;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Constants.Configuration;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.Entity;
using BUSINESS.Manager;
using BUSINESS.SyncPlayer;
using Entity;

namespace ATI.Loyalty.WebApp
{
    public partial class SelectPrintCardNumber_Popup : BasePage
    {
        /// <summary>
        /// The player identifier
        /// </summary>
        private const string PLAYER_ID = "PlayerId";
        /// <summary>
        /// The card encode trac k1
        /// </summary>
        private const string CARD_ENCODE_TRACK1 = "CARD_ENCODE_SDS_TRACK1";
        /// <summary>
        /// The configvalu e1
        /// </summary>
        private const string CONFIGVALUE1 = "ConfigValue1";
        /// <summary>
        /// The true
        /// </summary>
        private const string TRUE = "TRUE";
        /// <summary>
        /// The default property
        /// </summary>
        private const string DEFAULT_PROP = "DefaultProp";
        /// <summary>
        /// The action
        /// </summary>
        private const string ACTION = "Action";
        /// <summary>
        /// The reissuecard
        /// </summary>
        private const string REISSUECARD = "ReissueCard";
        /// <summary>
        /// The display message
        /// </summary>
        private const string DISPLAY_MESSAGE = "DisplayMessage";
        /// <summary>
        /// The displayajax
        /// </summary>
        private const string DISPLAYAJAX = "DisplayAjax();";
        /// <summary>
        /// The select print card number
        /// </summary>
        private const string SELECT_PRINT_CARD_NUM = "SelectPrintCardNumber";
        /// <summary>
        /// The print message
        /// </summary>
        private const string PRINT_MESSAGE = "PrintMessage();";
        /// <summary>
        /// The btnofcard
        /// </summary>
        private const string BTNOFCARD = "BtnNoOfCard_Click";
        /// <summary>
        /// The selectprintcardpopup
        /// </summary>
        private const string SELECTPRINTCARDPOPUP = "SelectPrintCardNumber_Popup";
        /// <summary>
        /// The parent reissue card
        /// </summary>
        private const string PARENT_REISSUE_CARD = "if (!isBackForwardNavigation()) parent.reissuecard(";
        /// <summary>
        /// The semicolon
        /// </summary>
        private const string SEMICOLON = ");";
        /// <summary>
        /// The parent printcard
        /// </summary>
        private const string PARENT_PRINTCARD = "if (!isBackForwardNavigation()) parent.printcard(";
        /// <summary>
        /// The comma
        /// </summary>
        private const string COMMA = ",";
        /// <summary>
        /// The usersessiondata
        /// </summary>
        private const string USERSESSIONDATA = "UserSessionData";
        /// <summary>
        /// The playerdash
        /// </summary>
        private const string PLAYERDASH = "PlayerDash";
        /// <summary>
        /// The logouttomain
        /// </summary>
        private const string LOGOUTTOMAIN = "LogoutToMain();";
        /// <summary>
        /// The loginproperties
        /// </summary>
        private const string LOGINPROPERTIES = "LoginProperties";
        /// <summary>
        /// The playercardprinting
        /// </summary>
        private const string PLAYERCARDPRINTING = "PlayerCardPrinting";
        /// <summary>
        /// The universalplayerid
        /// </summary>
        private const string UNIVERSALPLAYERID = "str_UniversalPlayerID";
        /// <summary>
        /// The images
        /// </summary>
        private const string IMAGES = "~/images/";
        /// <summary>
        /// The PNG
        /// </summary>
        private const string PNG = ".png";
        /// <summary>
        /// The defaultimage
        /// </summary>
        private const string DEFAULTIMAGE = "~/Images/Default.png";
        /// <summary>
        /// The displaynoofcards
        /// </summary>
        private const string DISPLAYNOOFCARDS = "DisplayNoOfCards();";
        /// <summary>
        /// The printlimitexceeded
        /// </summary>
        private const string PRINTLIMITEXCEEDED = "Print Limit has exceeded for this day";
        /// <summary>
        /// The displaystatus
        /// </summary>
        private const string DISPLAYSTATUS = "DisplayStatus(";
        /// <summary>
        /// The usernotauthorized
        /// </summary>
        private const string USERNOTAUTHORIZED = "User Not Authorized Due to Player Property Relationship.";
        /// <summary>
        /// The pageload
        /// </summary>
        private const string PAGELOAD = "Page_Load";
        /// <summary>
        /// The object print card manager
        /// </summary>
        PrintCardManager objPrintCardManager = new PrintCardManager();
        /// <summary>
        /// The created by
        /// </summary>
        string CreatedBy = string.Empty;
        /// <summary>
        /// The ln property identifier
        /// </summary>
        static long lnPropertyId = 0, playerID = 0,lnTierId = 0;
        /// <summary>
        /// The exp date
        /// </summary>
        static DateTime ExpDate = DateTime.MinValue;
        /// <summary>
        /// The count
        /// </summary>
        static int Count = 0;
        /// <summary>
        /// The string universal player identifier
        /// </summary>
        static string  str_UniversalPlayerID = "";

        /// <summary>
        /// Is Max Card Enabled
        /// </summary>
        static bool IsMaxCardEnabled = false;
        /// <summary>
        /// Is ReIssue
        /// </summary>
        static bool IsReIssue = false;
        /// <summary>
        /// The tier information manager
        /// </summary>
        TierInfoManager _tierInfoManager;
        /// <summary>
        /// PennUnivDB DB
        /// </summary>
        private PennUnivDBDB db = new PennUnivDBDB(GlobalConstants.LOYALTYCONNSTRING);
        static SessionInfo objSessionInfo = new SessionInfo();
        /// <summary>
        /// The object group permission
        /// </summary>
        private GroupPermissionInfo objGroupPermission;

        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {
            if (this.ValidatePageOnInitialization("PRINTCARD,REISSUECARD", "PRINT/REISSUE CARD", ref objSessionInfo, ref objGroupPermission, CommonPopup))
            {
                if (!IsPostBack)
                {
                    if (Session[USERSESSIONDATA] == null && Session[GlobalConstants.GROUP_PERMISSION] == null)
                    {
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), PLAYERDASH, LOGOUTTOMAIN, true);
                    }
                    else
                    {
                        PropertyPlayManager ObjMgr = new PropertyPlayManager();
                        try
                        {
                            var _objGroupPermission = (GroupPermissionInfo)Session[GlobalConstants.GROUP_PERMISSION];
                            hdnIsReIssueCardPermitted.Value = Convert.ToString(_objGroupPermission.REISSUECARD);
                            StringBuilder sbPropPlay = (StringBuilder)Session[LOGINPROPERTIES];
                            playerID = Convert.ToInt64(Session[PLAYER_ID]);
                            objSessionInfo = (SessionInfo)Session[USERSESSIONDATA];
                            IsReIssue = (Request.QueryString.AllKeys.Contains(ACTION) && Request.QueryString[ACTION] == REISSUECARD) ? true : false;
                            hdnIsReIssue.Value = IsReIssue.ToString();
                            if (ObjMgr.ValidatePropertyConfig(sbPropPlay.ToString(), playerID, PLAYERCARDPRINTING))
                            {
                                UC_PL_Card card = db.usp_UC_PL_Card_GetByPlayerID(playerID);
                                lblActiveCards.Text = hdnActiveCardCount.Value = Convert.ToString(card?.PrintCount ?? 0);
                                //Checking MAXCARD Enable Status
                                UC_X_Config configEnableMaxCard = db.usp_UC_X_Config_GetFirst(null, ConfigSectionNames.ENABLEMAXCARD);
                                IsMaxCardEnabled = configEnableMaxCard.ConfigValue1.Equals(GlobalConstants.Yes, StringComparison.InvariantCultureIgnoreCase);
                                if (configEnableMaxCard != null && IsMaxCardEnabled)
                                {
                                    divActiveCards.Visible = true;
                                    var manager = new EnrollmentConfigurationManager();
                                    OtherCriteria otherCriteria = manager.GetOtherCriteria();
                                    hdnMaxCardCount.Value = Convert.ToString(otherCriteria.MaxActiveCards);
                                    lblMaxNumberOfCard.Text = (otherCriteria?.MaxActiveCards == 0) ? Localize("NoLimit") : Convert.ToString(otherCriteria?.MaxActiveCards);
                                    txtNumberOfCard.Text = (IsReIssue && otherCriteria.DefaultCount > 0) ? otherCriteria.DefaultCount.ToString() : string.Empty;
                                    btnPrint.Enabled = IsReIssue && otherCriteria.DefaultCount > 0;
                                }
                                else
                                {
                                    divActiveCards.Visible = btnPrint.Enabled = false;
                                    lnPropertyId = Convert.ToInt64(Session[DEFAULT_PROP]);
                                    PrintCardManager objPritMngr = new PrintCardManager();
                                    int AvailableNoOfCards = objPritMngr.CheckPlayerDailyPrintLimit(playerID, lnPropertyId, IsReIssue);
                                    hdnMaxCardCount.Value = lblMaxNumberOfCard.Text = Convert.ToString(AvailableNoOfCards);
                                    if (AvailableNoOfCards == 0)
                                    {
                                        ConfigInfo objConfigInfo = StaticGlobalInfo.objConfigInfo;
                                        string Str_Message = objPritMngr.GetSystemMessages(objConfigInfo.PRINTCARDLIMITEXCEED);
                                        if (Str_Message != string.Empty)
                                            lblStatus.Text = Str_Message;
                                        else
                                            lblStatus.Text = PRINTLIMITEXCEEDED;
                                        ScriptManager.RegisterStartupScript(Page, this.GetType(), PLAYERDASH,
                                            DISPLAYSTATUS + Convert.ToString(StaticGlobalInfo.objConfigInfo.MSGEXPPERIOD) +
                                            SEMICOLON, true);
                                        return;
                                    }
                                }
                                btnReIssue.Visible = !IsReIssue;
                                str_UniversalPlayerID = Convert.ToString(Session[UNIVERSALPLAYERID]);
                                PlayerDAL ObjPlayerInfo = new PlayerDAL();
                                List<PlayerInfo> lstPlayerTierInfo = new List<PlayerInfo>();
                                lstPlayerTierInfo = PlayerDAL.getPlayerTierInfo(str_UniversalPlayerID);
                                if (lstPlayerTierInfo.Count > 0)
                                {
                                    imgTier.ImageUrl = IMAGES + lstPlayerTierInfo[0].TITLE + PNG;
                                    lnTierId = lstPlayerTierInfo[0].TierId;
                                    LoadTierImageData(imgTier, lnTierId);
                                }
                                else
                                    imgTier.ImageUrl = DEFAULTIMAGE;
                                ScriptManager.RegisterStartupScript(Page, this.GetType(), PLAYERDASH,
                                    DISPLAYNOOFCARDS, true);
                            }
                            else
                            {
                                lblStatus.Text = USERNOTAUTHORIZED;
                                ScriptManager.RegisterStartupScript(Page, this.GetType(), PLAYERDASH,
                                    DISPLAYSTATUS + Convert.ToString(StaticGlobalInfo.objConfigInfo.MSGEXPPERIOD) + SEMICOLON,
                                    true);
                                return;
                            }
                        }
                        catch (Exception ex)
                        {
                            ErrorLoggerDAL.ErrorLog(PAGELOAD, SELECTPRINTCARDPOPUP, ex.Message);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Loads the tier image data.
        /// </summary>
        /// <param name="control">The control.</param>
        /// <param name="TierID">The tier identifier.</param>
        private void LoadTierImageData(Image control, long TierID)
        {
            try
            {
                _tierInfoManager = new TierInfoManager();
                TierImageInfo tierImageInfo = _tierInfoManager.GetTierImageInfoByTierID(TierID);

                if (tierImageInfo == null) return;
                if (tierImageInfo.BigImage == null) return;
                //Create Base64String from MemoryStream
                //Remember to add data:image/jpeg;base64
                string base64String = string.Format("data:image/jpeg;base64,{0}", Convert.ToBase64String(tierImageInfo.SmallImage));
                //Add attribute "src" to asp:image control and assign base64String as its value
                control.Attributes.Add("src", base64String);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("LoadTierImageData", SELECTPRINTCARDPOPUP, ex.Message);
            }
        }

        /// <summary>
        /// Handles the Click event of the btnStatusOk control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnStatusOk_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), PLAYERDASH, "Cancel();", true);
        }

        /// <summary>
        /// Handles the Click event of the btnPrint control.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnPrint_Click(object sender, EventArgs e)
        {
            if (IsMaxCardEnabled && IsReIssue)
            {
                ShowConfirmationPopup(Localize("DeactivatingOlderCardMessage"));
            }
            else
            {
                ProcessCardPrint();
            }
        }

        /// <summary>
        /// Handles the Click event of the btnPrint control.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnReIssue_Click(object sender, EventArgs e)
        {
            if (Session[GlobalConstants.GROUP_PERMISSION] != null)
            {
                var _objGroupPermission = (GroupPermissionInfo)Session[GlobalConstants.GROUP_PERMISSION];
                if(_objGroupPermission.REISSUECARD)
                {
                    
                    Response.Redirect($"SelectPrintCardNumber_Popup.aspx?Child={0}&Action=ReissueCard&PlayerId={playerID}");
                }
                else
                {
                    lblMaxCardPrintException.Text = Localize("DoNotHaveReissuePermission");
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), PLAYERDASH, LOGOUTTOMAIN, true);
            }
        }
        /// <summary>
        /// Handles the Click event of the btnConfirmOk control.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnConfirmOk_Click(object sender, EventArgs e)
        {
            ProcessCardPrint();
        }
        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }

        /// <summary>
        /// Show confirmation popup
        /// </summary>
        private void ShowConfirmationPopup(string msg)
        {
            lblConfirmMsg.Text = msg;
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "Alert Popup",
                "if (!isBackForwardNavigation()) { ShowConfirmPopup(); }", true);
        }

        private void ProcessCardPrint()
        {
            try
            {
                Count = string.IsNullOrEmpty(txtNumberOfCard.Text)? 0 : Convert.ToInt32(txtNumberOfCard.Text);
                if (Count == 0)
                {
                    lblMaxCardPrintException.Text = IsReIssue ? Localize("NumberOfCardsReIssueValidation") : Localize("NumberOfCardsPrintValidation");
                    btnPrint.Enabled = false;
                }
                else
                {   //Generating OCR when MaxCardEnabled and printing 1st card or reissuing card
                    if (IsMaxCardEnabled)
                    {
                        int activeCardCount = Convert.ToInt32(hdnActiveCardCount.Value);
                        string playerOCR = string.Empty;
                        if (activeCardCount == 0)
                        {
                            var lstPlayerCardSeeds = db.PlayerCardSeedsGetAll(playerID);
                            if (!lstPlayerCardSeeds.IsNullOrEmpty())
                            {
                                playerOCR = lstPlayerCardSeeds.Where(x => x.Active).FirstOrDefault()?.OCRNumber;
                            }
                        }
                        if (IsReIssue || (activeCardCount == 0 && string.IsNullOrEmpty(playerOCR)))
                        {
                            var playerBLL = new PlayerBLL();
                            playerBLL.GenerateNewOCR(playerID);
                            SyncPlayerAfterUpdate(playerID, str_UniversalPlayerID);
                        }
                    }

                    var objMngr = new PrintCardManager();
                    string script = string.Empty;
                    lnPropertyId = Convert.ToInt64(Session[DEFAULT_PROP]);
                    if (IsReIssue)
                        script = PARENT_REISSUE_CARD + Count + COMMA + lnPropertyId + SEMICOLON;
                    else
                        script = PARENT_PRINTCARD + Count + SEMICOLON;
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), DISPLAY_MESSAGE, DISPLAYAJAX, true);
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), SELECT_PRINT_CARD_NUM, script, true);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(BTNOFCARD, SELECTPRINTCARDPOPUP, ex.Message);
            }
        }

        private void SyncPlayerAfterUpdate(long playerID, string universalPlayerID)
        {
            try
            {
                long loginUserId;
                var loginId = Convert.ToString(HttpContext.Current.Session["LoginUserId"]);
                long.TryParse(loginId, out loginUserId);
                new Thread(() =>
                {
                    try
                    {
                        //Sending 0 propertyID so that it can send the request to own CMS as well
                        SyncPlayerData syncPlayer = new SyncPlayerData(playerID, universalPlayerID, "", objSessionInfo.LoginName, 0, true, true, true, true, false, true, true);
                        syncPlayer.SyncPlayer(loginUserId);
                    }
                    catch (Exception ex)
                    {
                        ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
                    }
                }
                ).Start();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }
    }
}

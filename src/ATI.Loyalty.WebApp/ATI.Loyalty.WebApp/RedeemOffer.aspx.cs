using Ati.Buckets.Models.BO.BucketStore;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Common.Business.System.Configuration;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.BUSINESS;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.WebApp.Entity;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;

namespace ATI.Loyalty.WebApp
{
	public partial class RedeemOffer : System.Web.UI.Page
    {
        #region Variable Declaration
        /// <summary>
        /// The true
        /// </summary>
        private const string TRUE = "True";
        /// <summary>
        /// The adgrouplist
        /// </summary>
        private const string ADGROUPLIST = "ADGroupList";
        /// <summary>
        /// The false
        /// </summary>
        private const string FALSE = "False";
        /// <summary>
        /// The redeem must be greater 0
        /// </summary>
        private const string REDEEM_MUST_BE_GREATER_0 = "Redeem value must be greater than 0.";
        /// <summary>
        /// The flag pop
        /// </summary>
        private const string FLAG_POP = "flagPop";
        /// <summary>
        /// The authorization
        /// </summary>
        private const string AUTHORIZATION = "Authorization";
        /// <summary>
        /// The replace popup
        /// </summary>
        private const string REPLACE_POPUP = "ReplacePopupHeader(2);";
        /// <summary>
        /// The not authorized redeem higher value
        /// </summary>
        private const string NOT_AUTHORIZED_REDEEM_HIGHER_VALUE = "You are not authorized to redeem higher value than offer value.";
        /// <summary>
        /// The defaultprop
        /// </summary>
        private const string DEFAULTPROP = "DefaultProp";
        /// <summary>
        /// The usersessiondata
        /// </summary>
        private const string USERSESSIONDATA = "UserSessionData";
        /// <summary>
        /// The playerofferid
        /// </summary>
        private const string PLAYEROFFERID = "PlayerOfferId";
        /// <summary>
        /// The processed successfully
        /// </summary>
        private const string PROCESSED_SUCCESSFULLY = "Processed Successfully";
        /// <summary>
        /// The pl fun flag
        /// </summary>
        private const string PL_FUN_FLAG = "PlFunFlag";
        /// <summary>
        /// The function not allowed
        /// </summary>
        private const string FUNCTION_NOT_ALLOWED = "Function not allowed due to account status.";
        /// <summary>
        /// The process not completed
        /// </summary>
        private const string PROCESS_NOT_COMPLETED = "This process did not complete successfully, Please contact IT.";
        /// <summary>
        /// The BTN redeem click
        /// </summary>
        private const string BTN_REDEEM_CLICK = "BtnRedeem_OnClick";
        /// <summary>
        /// The redeemoffer page
        /// </summary>
        private const string REDEEMOFFER_PAGE = "RedeemOffer.aspx";
        /// <summary>
        /// The playerdash
        /// </summary>
        private const string PLAYERDASH = "PlayerDash";
        /// <summary>
        /// The displaystatus
        /// </summary>
        private const string DISPLAYSTATUS = "DisplayStatus(";
        /// <summary>
        /// The login name req
        /// </summary>
        private const string LOGIN_NAME_REQ = "Login name required.";
        /// <summary>
        /// The difflogin name message
        /// </summary>
        private const string DIFFLOGIN_NAME_MESSAGE = "Login name must be different from current user.";
        /// <summary>
        /// The override password
        /// </summary>
        private const string OVERRIDE_PASSWORD = "OverridePassword";
        /// <summary>
        /// The password required
        /// </summary>
        private const string PASSWORD_REQUIRED = "Password required.";
        /// <summary>
        /// The reason required
        /// </summary>
        private const string REASON_REQUIRED = "Reason required.";
        /// <summary>
        /// The invalid password
        /// </summary>
        private const string INVALID_PASSWORD = "Invalid password.";
        /// <summary>
        /// The offer redeemed for
        /// </summary>
        private const string OFFER_REDEEMED_FOR = "Offer {0} has been redeemed for ${1} for account {2}";
        /// <summary>
        /// The redeem
        /// </summary>
        private const string REDEEM = "Redeem";
        /// <summary>
        /// The replacepopupheader
        /// </summary>
        private const string REPLACEPOPUPHEADER = "ReplacePopupHeader(1);";
        /// <summary>
        /// The process click
        /// </summary>
        private const string PROCESS_CLICK = "btnProcess_OnClick";
        /// <summary>
        /// The uplayerid
        /// </summary>
        private const string UPLAYERID = "UPlayerID";
		/// <summary>
		/// NonPromo Offer Currency
		/// </summary>
		private const string NON_PROMO_OFFER_CURRENCY = "NonPromoOfferCurrency";

		/// <summary>
		/// The object offer manager
		/// </summary>
		readonly DashBoardOfferManager _objOfferManager = new DashBoardOfferManager();
        /// <summary>
        /// The object group permission manager
        /// </summary>
        GroupPermissionManager objGroupPermissionManager = new GroupPermissionManager();
        /// <summary>
        /// The object group permission information
        /// </summary>
        GroupPermissionInfo objGroupPermissionInfo = new GroupPermissionInfo();

        
        /// <summary>
        /// Gets or sets the name of the offer.
        /// </summary>
        /// <value>
        /// The name of the offer.
        /// </value>
        private string OfferName
        {
            get
            {
                return ViewState["OfferName"].ToString();
            }
            set
            {
                ViewState["OfferName"] = value;
            }
        }

        /// <summary>
        /// Gets the player offer identifier.
        /// </summary>
        /// <value>
        /// The player offer identifier.
        /// </value>
        private long _PlayerOfferId
        {
            get
            {
                return Convert.ToInt64(Session[PLAYEROFFERID]);
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="RedeemOffer"/> is printable.
        /// </summary>
        /// <value>
        ///   <c>true</c> if printable; otherwise, <c>false</c>.
        /// </value>
        private bool Printable
        {
            get
            {
                return Convert.ToBoolean(ViewState["Printable"]);
            }
            set
            {
                ViewState["Printable"] = value;
            }
        }

		/// <summary>
		/// Get NonPromoOffer Currency Config
		/// </summary>
		private UC_X_Config NonPromoOfferCurrencyConfig
		{
			get
			{
				if (Application["NonPromoOfferCurrency"] == null)
				{
					Application["NonPromoOfferCurrency"] = new ConfigurationBLL().LoadConfigurationByName(NON_PROMO_OFFER_CURRENCY);
				}
				return (UC_X_Config)Application["NonPromoOfferCurrency"];
			}
		}
		/// <summary>
		/// Currency Collection
		/// </summary>
		private List<Currencies> CurrencyCollection
		{
			get
			{
				return (ViewState["currencies"] != null)
					? (List<Currencies>)ViewState["currencies"]
					: null;
			}
			set
			{
				ViewState["currencies"] = value;
			}
		}
		/// <summary>
		/// The object session information
		/// </summary>
		SessionInfo _objSessionInfo = new SessionInfo();
        /// <summary>
        /// The player identifier
        /// </summary>
        long _playerId = 0;
        /// <summary>
        /// The ln property identifier
        /// </summary>
        long _lnPropId = 0;
        bool _Deceased = false, _TempPlayer, _IsMergeVictim = false;
        #endregion

        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session[USERSESSIONDATA] != null)
            {
                if (Session["PlayerId"] != null)
                {
                    _Deceased = false;
                    _TempPlayer = false;
                    _IsMergeVictim = false;
                    hidkey.Value = Cryptography.EncryptString(ConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ConnectionString);
                    hidplayer.Value = Convert.ToString(Session["str_UniversalPlayerID"]);
                    long _lnPropId = Convert.ToInt64(Session[DEFAULTPROP]);
                    _playerId = Convert.ToInt64(Session["PlayerId"].ToString());
                    if (!Page.IsPostBack)
                    {

                        BindOfferReason();
                        string groupList = string.Empty;
                        if (Session[ADGROUPLIST] != null)
                        {
                            groupList = Convert.ToString(Session[ADGROUPLIST]);
                        }
                        objGroupPermissionInfo = objGroupPermissionManager.GetFilteredGroupPermissions(groupList, Convert.ToBoolean(Session[GlobalConstants.IsRestrictedPermission]));
                        if (!objGroupPermissionInfo.EDITREDEEMPLAYEROFFERVALUE)
                        {
                            txtValueToRedeem.Enabled = false;
                        }
                        if (HttpContext.Current.Session[PLAYEROFFERID] != null)
                            GetOfferDetails(_PlayerOfferId);
                        else
                        {
                            //Close Window
                        }
                        RedeemArea.Visible = true;
                        OverrideConfirmationPanel.Visible = false;

                        PlayerManager objPlayerManager = new PlayerManager();
                        _Deceased = objPlayerManager.PlayerDeceased(_playerId);
                        _TempPlayer = objPlayerManager.IsTempPlayer(_playerId);

                        // MergeVictim Player
                        MergeAccountInquiryManager objMergeInquiryMgr = new MergeAccountInquiryManager();
                        _IsMergeVictim = objMergeInquiryMgr.IsPlayerMergeVictim(_playerId);
                        hdnScalingLength.Value = Convert.ToString(StaticGlobalInfo.objConfigInfo.DecimalScalingValue);
                    }
                }
            }
            else
            {
                Response.Redirect("Login.aspx");
            }
            lblRedeemMessage.Text = "";
        }

        /// <summary>
        /// Gets the offer details.
        /// </summary>
        /// <param name="playerOfferId">The player offer identifier.</param>
        private void GetOfferDetails(long playerOfferId)
        {
            var ds = _objOfferManager.GetOfferDetail(playerOfferId, 0, Session["AssignedProperties"].ToString());
            try
            {
                if (ds != null)
                {
                    OfferName = ds.Tables[0].Rows[0]["Name"].ToString();
                    Printable = ds.Tables[0].Rows[0]["Printable"] == DBNull.Value ? false : Convert.ToBoolean(ds.Tables[0].Rows[0]["Printable"]);
                    lblstatusRedeem.Text = string.Format("Click Redeem to redeem {0} for {1} OR Cancel to return to the previous screen.", OfferName, ds.Tables[0].Rows[0]["UniversalPlayerID"].ToString());

					var amount= ds.Tables[0].Rows[0]["AvailableAmount"] == DBNull.Value ? string.Empty :
						Math.Round(Convert.ToDecimal(ds.Tables[0].Rows[0]["AvailableAmount"]), 2).ToString();
										
					txtoffervalue.ReadOnly = true;
                    txtoffervalue.Enabled = false;
				
                    txtValueToRedeem.Text = amount;

					var currencySymbol = GetCurrencySymbol();
					if (!string.IsNullOrWhiteSpace(currencySymbol))
					{						
						lblAmountRedeem.Text += " (" + currencySymbol + "):";
                        txtoffervalue.Text = currencySymbol+amount;
                    }
                    else
                    {
                        lblAmountRedeem.Text += ":";
                        txtoffervalue.Text = amount;
                    }

					Session[UPLAYERID] = ds.Tables[0].Rows[0]["UniversalPlayerID"].ToString();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetOfferDetails", "RedeemOffer", ex.ToString());
            }
        }

		/// <summary>
		/// Gets the currency symbol 
		/// </summary>
		private string GetCurrencySymbol()
		{
			var config = (UC_X_Config)NonPromoOfferCurrencyConfig;
			var currencySymbol = GetNonPromoSymbol(config.ConfigValue1);
			return currencySymbol;
		}

		/// <summary>
		/// API call to get Symbol from code
		/// </summary>
		/// <param name="currencyCode"></param>
		/// <returns></returns>
		private string GetNonPromoSymbol(string currencyCode)
		{
			if (CurrencyCollection == null)
			{
				var bucketLookups = BucketApiHandler.ApiAccess.GetBucketLookUps();
				CurrencyCollection = bucketLookups?.Currencies.ToList();
			}
			var currency = CurrencyCollection?.SingleOrDefault(c => c.CurrencyCode.Equals(currencyCode));
			return (currency != null) ? currency.Symbol : string.Empty;
		}

		/// <summary>
		/// Handles the OnClick event of the BtnRedeem control.
		/// </summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
		protected void BtnRedeem_OnClick(object sender, EventArgs e)
        {
            if (_IsMergeVictim || _TempPlayer || _Deceased)
            {
                {
                    BtnRedeem.Enabled = true;
                    lblRedeemMessage.Text = FUNCTION_NOT_ALLOWED;
                    return;
                }
            }
            hdnRedeemCount.Value = TRUE;
            string groupList = string.Empty;
            if (Session[ADGROUPLIST] != null)
            {
                groupList = Convert.ToString(Session[ADGROUPLIST]);
            }
            lblRedeemMessage.Text = "";
            decimal redeemValue = Convert.ToDecimal(txtValueToRedeem.Text == string.Empty ? "0" : txtValueToRedeem.Text);
            if (redeemValue <= 0)
            {
                hdnRedeemCount.Value = FALSE;
                lblRedeemMessage.Text = REDEEM_MUST_BE_GREATER_0;
                return;

            }
			var currencySymbol = GetCurrencySymbol();
			var offerVal = txtoffervalue.Text.Replace(currencySymbol, string.Empty);
			if (redeemValue > Convert.ToDecimal(offerVal))
            {
                objGroupPermissionInfo = objGroupPermissionManager.GetFilteredGroupPermissions(groupList, Convert.ToBoolean(Session[GlobalConstants.IsRestrictedPermission]));
                if (objGroupPermissionInfo.OVERRIDEREDEEMPLAYERVALUE)
                {
                    Session[FLAG_POP] = 4;
                    AuthorizationPanel.Visible = true;
                    RedeemPanel.Visible = false;
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), AUTHORIZATION, REPLACE_POPUP, true);
                }
                else
                {
                    BtnRedeem.Enabled = true;
                    lblRedeemMessage.Text = NOT_AUTHORIZED_REDEEM_HIGHER_VALUE;
                    return;
                }
            }
            else
            {
                try
                {
                    objGroupPermissionInfo = objGroupPermissionManager.GetFilteredGroupPermissions(groupList, Convert.ToBoolean(Session[GlobalConstants.IsRestrictedPermission]));
                    _lnPropId = Convert.ToInt64(Session[DEFAULTPROP]);
                    _objSessionInfo = (SessionInfo)Session[USERSESSIONDATA];
                    long? sourcePropertyID = Session[DEFAULTPROP] != null ? Convert.ToInt64(Session[DEFAULTPROP]) : (long?)null;
                    string userId = _objSessionInfo.LoginName;
                    string authorizerID = _objSessionInfo.LoginName;
                    long returnValue = _objOfferManager.usp_UC_PL_OfferRedeem_Redeem(Convert.ToInt64(Session[PLAYEROFFERID]), Convert.ToDecimal(txtValueToRedeem.Text), null, _objSessionInfo.LoginName, _lnPropId, sourcePropertyID, userId, authorizerID, objGroupPermissionInfo.DAPPROPOVERRIDE);
                    if (returnValue > 0)
                    {
                        lblStatus.Text = PROCESSED_SUCCESSFULLY;
                        Session[PL_FUN_FLAG] = true;

                    }
                    else if (returnValue == -1)
                    {
                        BtnRedeem.Enabled = true;
                        lblRedeemMessage.Text = FUNCTION_NOT_ALLOWED;
                        lblStatus.Text = FUNCTION_NOT_ALLOWED;
                    }
                    else
                    {
                        BtnRedeem.Enabled = true;
                        lblRedeemMessage.Text = PROCESS_NOT_COMPLETED;
                        lblStatus.Text = PROCESS_NOT_COMPLETED;
                    }
                }
                catch (Exception ex)
                {
                    ErrorLoggerDAL.ErrorLog(BTN_REDEEM_CLICK, REDEEMOFFER_PAGE, ex.ToString());
                }
                finally
                {                   
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), PLAYERDASH, DISPLAYSTATUS + Convert.ToString(StaticGlobalInfo.objConfigInfo.MSGEXPPERIOD) + ");", true);
                }
            }
        }

        /// <summary>
        /// Handles the OnClick event of the btnProcess control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnProcess_OnClick(object sender, EventArgs e)
        {
            try
            {
                if (_IsMergeVictim || _TempPlayer || _Deceased)
                {
                    {
                        BtnRedeem.Enabled = true;
                        lblRedeemMessage.Text = FUNCTION_NOT_ALLOWED;
                        return;
                    }
                }
                _objSessionInfo = (SessionInfo)Session[USERSESSIONDATA];
                string groupList = string.Empty;
                if (Session[ADGROUPLIST] != null)
                {
                    groupList = Convert.ToString(Session[ADGROUPLIST]);
                }

                objGroupPermissionInfo = objGroupPermissionManager.GetFilteredGroupPermissions(groupList, Convert.ToBoolean(Session[GlobalConstants.IsRestrictedPermission]));
                if (txtLogin.Text.Trim() == string.Empty)
                {
                    lblOverrideMessage.Text = LOGIN_NAME_REQ;
                    return;
                }
                if (txtLogin.Text.Trim() == _objSessionInfo.LoginName)
                {
                    lblOverrideMessage.Text = DIFFLOGIN_NAME_MESSAGE;
                    return;
                }
                if (ViewState[OVERRIDE_PASSWORD].ToString() == string.Empty)
                {
                    lblOverrideMessage.Text = PASSWORD_REQUIRED;
                    return;
                }
                if (ddlReason.SelectedIndex == -1)
                {
                    lblOverrideMessage.Text = REASON_REQUIRED;
                    return;
                }
                LoginManager objLoginManager = new LoginManager();
                ADConfigSettingsInfo objConfigDetails = objLoginManager.getADSettingsDetails(_objSessionInfo.ADGroupName);
                List<ActiveDirectoryGroupInfo> lstActiveDirGrpInfo = new List<ActiveDirectoryGroupInfo>();
                lstActiveDirGrpInfo = objLoginManager.getADUserGroup(objConfigDetails, txtLogin.Text.Trim(), ViewState[OVERRIDE_PASSWORD].ToString());

                if (lstActiveDirGrpInfo == null || lstActiveDirGrpInfo.Count == 0)
                {
                    lblOverrideMessage.Text = INVALID_PASSWORD;
                    return;
                }
                _lnPropId = Convert.ToInt64(Session[DEFAULTPROP]);
                long? sourcePropertyID = Session[DEFAULTPROP] != null ? Convert.ToInt64(Session[DEFAULTPROP]) : (long?)null;
                string userId = _objSessionInfo.LoginName;
                string authorizerID = _objSessionInfo.LoginName;
                long returnValue =
                    _objOfferManager.usp_UC_PL_OfferRedeem_Redeem(Convert.ToInt64(Session[PLAYEROFFERID]),
                        Convert.ToDecimal(txtValueToRedeem.Text), null, _objSessionInfo.LoginName, _lnPropId, sourcePropertyID, userId, authorizerID, objGroupPermissionInfo.DAPPROPOVERRIDE);
                if (returnValue > 0)
                {
                    FormDAL.InsertOverridingLog(Request.UserHostAddress, string.Empty, txtLogin.Text, _objSessionInfo.LoginName, "", "", _playerId, _lnPropId, OverRideType.RedeemOffer, _objSessionInfo.LoginName, returnValue, Convert.ToInt64(ddlReason.SelectedValue.ToString()), null);
                    lblOverrideConfirmText.Text = string.Format(OFFER_REDEEMED_FOR, OfferName, System.Net.WebUtility.HtmlEncode(txtValueToRedeem.Text), Session[UPLAYERID].ToString());
                    RedeemPanel.Visible = true;
                    AuthorizationPanel.Visible = false;
                    RedeemArea.Visible = false;
                    OverrideConfirmationPanel.Visible = true;
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), REDEEM, REPLACEPOPUPHEADER, true);
                    Session[PL_FUN_FLAG] = true;

                }
                else if (returnValue == -1)
                {
                    lblOverrideMessage.Text = FUNCTION_NOT_ALLOWED;
                }
                else
                {
                    lblOverrideMessage.Text = PROCESS_NOT_COMPLETED;
                }
            }
            catch (Exception ex)
            {
                lblOverrideMessage.Text = INVALID_PASSWORD;
                ErrorLoggerDAL.ErrorLog(PROCESS_CLICK, REDEEMOFFER_PAGE, ex.ToString());
            }
            finally
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), PLAYERDASH, DISPLAYSTATUS + Convert.ToString(StaticGlobalInfo.objConfigInfo.MSGEXPPERIOD) + ");", true);
            }
        }

        /// <summary>
        /// Handles the Click event of the btnStatusOk control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ImageClickEventArgs"/> instance containing the event data.</param>
        protected void btnStatusOk_Click(object sender, EventArgs e)
        {
            if (Session[PL_FUN_FLAG] != null && Convert.ToBoolean(Session[PL_FUN_FLAG]))
            {
                Session["PlayerTierFlag"] = true;
            }
            else
            {
                Session[PL_FUN_FLAG] = null;
            }
            ScriptManager.RegisterStartupScript(Page, this.GetType(), PLAYERDASH, "Cancel();", true);
        }

        /// <summary>
        /// Enable or disable button
        /// </summary>
        /// <param name="activate">if set to <c>true</c> [activate].</param>
        private void EnableDisable(bool activate)
        {
            if (imgStopPlayer.Visible == true)
            {
                imgStopPlayer.Visible = false;
            }

        }

        /// <summary>
        /// Handles the Click event of the imgStopPlayer control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ImageClickEventArgs"/> instance containing the event data.</param>
        protected void imgStopPlayer_Click(object sender, ImageClickEventArgs e)
        {
            EnableDisable(true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), PLAYERDASH, "dvProgressHide();", true);
            txtValueToRedeem.Text = string.Empty;
        }

        /// <summary>
        /// Binds the offer reason.
        /// </summary>
        private void BindOfferReason()
        {
            try
            {
                DataSet dsOffer = new DataSet();
                dsOffer = _objOfferManager.GetOfferReason();

                if (dsOffer != null && dsOffer.Tables[0].Rows.Count > 0)
                {
                    ddlReason.DataTextField = "Reason";
                    ddlReason.DataValueField = "ID";
                    ddlReason.DataSource = dsOffer;
                    ddlReason.DataBind();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindReason", "DashBoardOffer", ex.ToString());
            }
        }

        /// <summary>
        /// Handles the Click event of the btnRedeemPopupSubmit control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnRedeemPopupSubmit_Click(object sender, EventArgs e)
        {
            ViewState[OVERRIDE_PASSWORD] = Txtpwd.Text.Trim();
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "PlayerDashRedeemOffer", "doTimerOfferRedeemOffer();", true);
        }

        /// <summary>
        /// Handles the Click event of the ImageButton2 control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void ImageButton2_Click(object sender, EventArgs e)
        {
            AuthorizationPanel.Visible = false;
            RedeemPanel.Visible = true;
            lblOverrideMessage.Text = string.Empty;
            lblStatus.Text = string.Empty;
            lblRedeemMessage.Text = string.Empty;
            ScriptManager.RegisterStartupScript(Page, this.GetType(), AUTHORIZATION, "ReplacePopupHeader(1);", true);
        }
    }
}
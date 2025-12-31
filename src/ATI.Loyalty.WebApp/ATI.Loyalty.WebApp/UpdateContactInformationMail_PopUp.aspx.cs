using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.Common.Business.Manager.Class;
using ATI.Loyalty.Common.Business.Manager.Interface;
using BUSINESS.Manager;
using BUSINESS.SyncPlayer;
using Entity;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utitlity;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Enum;
using System.Reflection;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.Utility;
using PlayerInfoService;
using static ATI.Loyalty.WebApp.App_Constants.AppConstants;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.WebApp.Entity.Enums;
using System.Diagnostics;

namespace ATI.Loyalty.WebApp
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="System.Web.UI.Page" />
    public partial class UpdateContactInformationMail_PopUp : BasePage
    {
        #region Variable Declaration
        /// <summary>
        /// The object session information
        /// </summary>
        private SessionInfo _objSessionInfo;
        /// <summary>
        /// The LST player address
        /// </summary>
        List<PlayerAddress> _lstPlayerAddress;
        /// <summary>
        /// The other criterias
        /// </summary>
        OtherCriteria OtherCriterias = null;
        /// <summary>
        /// The manager
        /// </summary>
        EnrollmentConfigurationManager manager = new EnrollmentConfigurationManager();
        GroupPermissionInfo _objGroupPermission = new GroupPermissionInfo();
        IExclusionManager _exclusionManager;
        long _propertyId = 0;
        long _playerId = 0;
        #endregion

        #region Constants        
        private const string LstPlayerAddress = "lstPlayerAddress";
        private const string AddressTypeID = "AddressTypeID";
        private const string AddressType = "AddressType";
        private const string AddressTypeMasterID = "AddressTypeMasterID";
        private const string CountryCodeID = "CountryCodeID";
        private const string DefaultCountry = "DefaultCountry";
        private const string State = "State";
        private const string Country = "Country";
        private const string ZipCode = "ZipCode";
        private const string CIAddressList = "CIAddressList";
        private const string IDName = "id";
        private const string UnitedStates = "united states";
        private const string Canada = "canada";
        private const string UnitedStatesRegex = @"^(?!00000)\d{5}(\d{4})?$";
        private const string CanadaRegex = @"^(?![DFIOQU])[ABCEGHJ-NPRSTVXY]\d[ABCEGHJ-NPRSTV-Z]\d[ABCEGHJ-NPRSTV-Z]\d$";
        #endregion

        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {
            _objSessionInfo = new SessionInfo();

            if (Session[GlobalConstants.USER_SESSION_DATA] != null)
            {
                _objSessionInfo = (SessionInfo)Session[GlobalConstants.USER_SESSION_DATA];
            }
            else
            {
                Response.Redirect(GlobalConstants.LOGIN_PAGE_NAME, false);
            }
            if (Session[GlobalConstants.GROUP_PERMISSION] != null)
            {
                _objGroupPermission = (GroupPermissionInfo)Session[GlobalConstants.GROUP_PERMISSION];
            }
            if (Session[GlobalConstants.DEFAULTPROP] != null)
            {
                _propertyId = Convert.ToInt64(Session[GlobalConstants.DEFAULTPROP]);
            }
            if (Session[GlobalConstants.PLAYER_ID] != null)
            {
                _playerId = Convert.ToInt64(Session[GlobalConstants.PLAYER_ID]);
            }
            //Restriction check on Temporary Address
            PlayerRestriction playerRestriction = PlayerRestriction(_playerId, _propertyId, Restrictions.AddTemporaryAddress, _objGroupPermission.DAPOVERRIDE);
            if (playerRestriction.IsRestricted)
            {
                chkTemporaryAddress.Enabled = false;
            }

            if (!IsPostBack)
            {
                OtherCriterias = manager.GetOtherCriteria();
                Session[LstPlayerAddress] = null;
                string playerAddrId = Request.QueryString[IDName];
                hdnPlayerMailID.Value = playerAddrId;
                wdgValidPopup.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
                wdgDiscardPopup.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
                if (Convert.ToInt64(playerAddrId) > 0)
                {
                    BindFields(playerAddrId);
                }
                else
                {
                    GetMailType(_propertyId, null);
                    GetCountryCode(_propertyId, null);
                    GetStateCode(Convert.ToInt64(ddlCountry.SelectedValue));
                    ResetAll();
                }
            }
            //txtFromDate.Text = hdnFromDate.Value;
            //txtToDate.Text = hdnToDate.Value;
            IsTempCheckBoxChecked(chkTemporaryAddress.Checked);
        }

        /// <summary>
        /// Resets all.
        /// </summary>
        private void ResetAll()
        {
            txtStreet.Text = string.Empty;
            txtStreet2.Text = string.Empty;
            txtCity.Text = string.Empty;
            txtZipCode.Text = string.Empty;
            txtZipPlusFour.Text = string.Empty;
            ddlStatus.SelectedValue = "1";
            chkGlobalPreference.Checked = false;
            chkpreferred.Checked = false;
            chkTemporaryAddress.Checked = false;
            txtFromDate.Enabled = false;
            txtToDate.Enabled = false;
            lblErrorMsg.Text = string.Empty;
            chkBadMail.Checked = false;
            ChkOptin.Checked = OtherCriterias.DefaultOptIn;
        }

        /// <summary>
        /// responsible for fill querystring data into corresponding field
        /// </summary>
        /// <param name="playerAddId">The player add identifier.</param>
        private void BindFields(string playerAddId)
        {
            try
            {
                long PropertyID = 0;
                string strUniversalPlayerId = Convert.ToString(Session[GlobalConstants.UniversalPlayerId_Str]);
                _lstPlayerAddress = new List<PlayerAddress>();
                _lstPlayerAddress = UpdateContactInformationDAL.getAddress(strUniversalPlayerId, Convert.ToInt64(playerAddId));
                _lstPlayerAddress = (from a in _lstPlayerAddress
                                     where a.ID == Convert.ToInt64(playerAddId)
                                     select a).ToList<PlayerAddress>();
                if (_lstPlayerAddress != null)
                {
                    PropertyID = _lstPlayerAddress[0].PropertyId == 0 ? Convert.ToInt64(Session[GlobalConstants.DEFAULTPROP]) : _lstPlayerAddress[0].PropertyId;
                    GetCountryCode(PropertyID, _lstPlayerAddress[0].CountryCodeID);
                    GetStateCode(_lstPlayerAddress[0].CountryCodeID);
                    if (_lstPlayerAddress[0].AddressTypeID > 0)
                    {
                        GetMailType(null, _lstPlayerAddress[0].AddressTypeID);
                    }
                    else
                    {
                        GetMailType(Convert.ToInt64(Session[GlobalConstants.DEFAULTPROP]), null);
                    }

                    ddlMailType.SelectedValue = _lstPlayerAddress[0].AddressTypeID.ToString();
                    ddlStatus.SelectedValue = _lstPlayerAddress[0].Active.ToString().ToLower() == "false" ? "0" : "1";
                    txtStreet.Text = _lstPlayerAddress[0].Address1;
                    txtStreet2.Text = _lstPlayerAddress[0].Address2;
                    ddlState.SelectedValue = _lstPlayerAddress[0].StateCodeID.ToString();
                    txtCity.Text = _lstPlayerAddress[0].City;
                    txtZipCode.Text = _lstPlayerAddress[0].ZipCode;
                    txtZipPlusFour.Text = _lstPlayerAddress[0].ZipPlusFour;
                    ddlCountry.SelectedValue = _lstPlayerAddress[0].CountryCodeID.ToString();
                    hdnVerificationStatus.Value = _lstPlayerAddress[0].ContactVerificationStatusId.ToString();
                    txtFromDate.Enabled = false;
                    txtToDate.Enabled = false;

                    if (!string.IsNullOrEmpty(Convert.ToString(_lstPlayerAddress[0].TempAddressStartDateTime)) && !string.IsNullOrEmpty(Convert.ToString(_lstPlayerAddress[0].TempAddressEndDateTime)))
                    {
                        if (_lstPlayerAddress[0].TempAddressStartDateTime != DateTime.MinValue)
                        {
                            txtFromDate.Enabled = true;
                            txtToDate.Enabled = true;
                            txtFromDate.Text = Convert.ToDateTime(_lstPlayerAddress[0].TempAddressStartDateTime).ToShortDateString();
                            txtToDate.Text = Convert.ToDateTime(_lstPlayerAddress[0].TempAddressEndDateTime).ToShortDateString();
                            txtToDate.Enabled = txtFromDate.Enabled = chkTemporaryAddress.Checked = _lstPlayerAddress[0].IsTempAddress = true;
                        }
                    }
                    var preferred = _lstPlayerAddress[0].Preferred;
                    if (preferred != null)
                        chkpreferred.Checked = (bool)preferred;
                    chkGlobalPreference.Checked = Convert.ToBoolean(_lstPlayerAddress[0].GlobalPrefrence);
                    chkBadMail.Checked = _lstPlayerAddress[0].Bad;
                    ChkOptin.Checked = _lstPlayerAddress[0].OptIn;
                    Session[LstPlayerAddress] = _lstPlayerAddress;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
            finally
            {
            }
        }

        /// <summary>
        /// responsible for bind email type ddl
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="mailTypeId">The mail type identifier.</param>
        private void GetMailType(long? propertyId = null, long? mailTypeId = null)
        {
            try
            {
                DataSet ds = UpdateContactInformationDAL.GetAddressTypeList(propertyId, mailTypeId);
                if (ds != null && ds.Tables[0] != null)
                {
                    BindDropDown(ddlMailType, ds.Tables[0], AddressTypeID,
                        AddressType);
                }
                else
                {
                    var li = new ListItem { Text = "-- Select --", Value = "-1" };
                    ddlMailType.Items.Insert(0, li);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        /// <summary>
        /// responsible for bind state code
        /// </summary>
        /// <param name="CountryCodeID">The country code identifier.</param>
        private void GetStateCode(long CountryCodeID)
        {
            try
            {

                if (CountryCodeID > 0)
                {
                    DataSet ds = UpdateContactInformationDAL.GetStateCodeList(CountryCodeID);
                    if (ds != null && ds.Tables[0] != null)
                    {
                        BindDropDown(ddlState, ds.Tables[0], "StateCodeID", "StateCodeDesc");
                    }
                }
                else
                {
                    var li = new ListItem { Text = "-- Select --", Value = "-1" };
                    ddlState.Items.Insert(0, li);

                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        /// <summary>
        /// responsible for bind country code
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="countryCodeId">The country code identifier.</param>
        private void GetCountryCode(long? propertyId = null, long? countryCodeId = null)
        {
            try
            {
                ViewState[CountryCodeID] = countryCodeId;
                DataSet ds = UpdateContactInformationDAL.GetCountryCodeList(propertyId, countryCodeId);
                if (ds != null && ds.Tables[0] != null)
                {
                    BindDropDown(ddlCountry, ds.Tables[0], CountryCodeID, GlobalConstants.COUNTRY_NAME);
                    if (propertyId != null && countryCodeId == null)
                    {
                        var results = from row in ds.Tables[0].AsEnumerable()
                                      where row.Field<int>(DefaultCountry).Equals(1)
                                      select row.Field<Int64>(CountryCodeID);
                        ddlCountry.SelectedValue = results.ToList()[0].ToString();
                        ViewState[CountryCodeID] = results.ToList()[0].ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        /// <summary>
        /// responsible for bind ddl
        /// </summary>
        /// <param name="drpObject">The DRP object.</param>
        /// <param name="dataBinder">The data binder.</param>
        /// <param name="value">The value.</param>
        /// <param name="text">The text.</param>
        /// <param name="customSelectText">The custom select text.</param>
        private void BindDropDown(DropDownList drpObject, object dataBinder, string value, string text, string customSelectText = "-- Select --")
        {
            try
            {
                drpObject.DataSource = dataBinder;
                drpObject.DataTextField = text;
                drpObject.DataValueField = value;
                drpObject.DataBind();
                var li = new ListItem { Text = customSelectText, Value = "0" };
                drpObject.Items.Insert(0, li);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        /// <summary>
        /// responsible for save update contact information
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                PlayerAddress address = FillData();
                address.ReferenceNumber = new Guid().ToString();
                List<PlayerAddress> playerAddresses = new List<PlayerAddress>() { address };

                if (ValidateControl())
                {
                    if (StaticGlobalInfo.objConfigInfo.ENABLECONTACTVERIFICATION
                            && address != null
                            && address.Active
                            && IsAddressChanged(address)
                            && address.ContactVerificationStatusId != (byte)ContactVerificationStatusEnum.VERIFIED)
                    {
                        playerAddresses = new List<PlayerAddress>() { address };
                        uc_ContactInformationAddress.BindAddressAndEmailInGrid(playerAddresses, new List<PlayerEmail>());
                        if (uc_ContactInformationAddress.ContactVerifications.Count() > 0 )
                        {
                            Session[ContactVerificationConstant.CONTACTVERIFICATIONSOURCE] = ContactVerificationConstant.CONTACTINFORMATIONADDRESSSOURCE;                            
                            uc_ContactInformationAddress.ShowContactVerification();
                            lblErrorMsg.Text = string.Empty;
                        }
                        else
                        {
                            SaveAddress(playerAddresses);
                        }
                    }
                    else
                    {
                        SaveAddress(playerAddresses);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }
        public void SaveAddress(List<PlayerAddress> playerAddresses)
        {
            string strMsg;
            PlayerAddress objPlayerAddress;
            try
            {
                int count = Convert.ToInt32(Session["NonTempAddress"]);
                int TotalAddress = Convert.ToInt32(Session["listPlayerAdd"]);
                long AddressID = 0;
                long PermanetAddress = 0;
                var lstPhysicalAddress = (List<PlayerAddress>)Session[CIAddressList];
                wdgValidPopup.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
                objPlayerAddress = FillAddressData(playerAddresses);

                strMsg = AddUpdateAddress(objPlayerAddress, count, TotalAddress, ref AddressID, ref PermanetAddress);

                if (objPlayerAddress.Bad)
                {
                    ContactInformationHelper.ValidateAndUpdatePreferredContactInfo(objPlayerAddress.ID, GlobalConstants.ADDRESS, lstPhysicalAddress);
                }

                if (AddressID > 0)
                {
                    string UniversalPlayerId = Convert.ToString(Session[GlobalConstants.UniversalPlayerId_Str]);
                    try
                    {
                        long loginUserId;
                        var loginId = Convert.ToString(HttpContext.Current.Session[GlobalConstants.LOGIN_USER_ID]);
                        long.TryParse(loginId, out loginUserId);
                        new Thread(() =>
                        {
                            try
                            {
                                //Sending 0 propertyID so that it can send the request to own CMS as well
                                SyncPlayerData syncPlayer = new SyncPlayerData(Convert.ToInt64(Session[GlobalConstants.PLAYERID]), UniversalPlayerId, "", _objSessionInfo.LoginName, 0, true, true, true, true, false, true, true);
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

                    lblupdateStatus.Text = $"{Localize("ContactInfo")} {strMsg}";
                    wdgUpdateStatus.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
                    System.Web.UI.ScriptManager.RegisterStartupScript(Page, this.GetType(), "Refresh", "RefreshDashBoard();", true);
                }
                else if (PermanetAddress == 1)
                {
                    lblupdateStatus.Text = Localize("FirstAddressShouldParmanent");
                    wdgUpdateStatus.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
                }
                else
                {
                    lblupdateStatus.Text = Localize("SomethingWrong");
                    wdgUpdateStatus.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }

        }

        private string AddUpdateAddress(PlayerAddress objPlayerAddress, int count, int TotalAddress, ref long AddressID, ref long PermanetAddress)
        {
            string strMsg;

            if (IsEditMode())
            {
                strMsg = UpdateAddress(objPlayerAddress, TotalAddress, ref AddressID, ref PermanetAddress);
            }
            else
            {
                strMsg = AddAddress(objPlayerAddress, count, TotalAddress, ref AddressID, ref PermanetAddress);

            }

            return strMsg;
        }

        private string AddAddress(PlayerAddress objPlayerAddress, int count, int TotalAddress, ref long AddressID, ref long PermanetAddress)
        {
            string strMsg = "inserted.";
            objPlayerAddress.sourcePropertyID = Session[GlobalConstants.DEFAULTPROP] != null ? Convert.ToInt64(Session[GlobalConstants.DEFAULTPROP]) : (long?)null;
            objPlayerAddress.userId = _objSessionInfo.LoginName;
            objPlayerAddress.authorizerID = null;

            if ((TotalAddress == 0 && !objPlayerAddress.IsTempAddress) || count <= TotalAddress)
            {
                AddressID = UpdateContactInformationDAL.InsertContactInformationMailDefault(objPlayerAddress);
            }
            else
            {
                PermanetAddress = 1;
            }

            return strMsg;
        }

        private string UpdateAddress(PlayerAddress objPlayerAddress, int TotalAddress, ref long AddressID, ref long PermanetAddress)
        {
            string strMsg = "updated.";
            objPlayerAddress.sourcePropertyID = Session[GlobalConstants.DEFAULTPROP] != null ? Convert.ToInt64(Session[GlobalConstants.DEFAULTPROP]) : (long?)null;
            objPlayerAddress.userId = _objSessionInfo.LoginName;
            objPlayerAddress.authorizerID = null;

            if ((TotalAddress == 1 && !objPlayerAddress.IsTempAddress) || TotalAddress > 1)
            {
                AddressID = UpdateContactInformationDAL.UpdateContactInformationMailDefault(objPlayerAddress);
            }
            else
                PermanetAddress = 1;
            return strMsg;
        }
        #region pop up

        /// <summary>
        /// Validates the control.
        /// </summary>
        /// <returns></returns>
        private bool ValidateControl()
        {
            var lbl = new Label();
            try
            {
                if (FormValidator.IsRequired(txtStreet, lblErrorMsg, Localize("Address_Line_One")))
                    return false;
                if (FormValidator.IsDropdownSelectedMail(ddlMailType, lblErrorMsg, Globalize(AddressType)))
                    return false;
                if (ddlState.Items.Count > 1)
                {
                    if (FormValidator.IsDropdownSelectedMail(ddlState, lblErrorMsg, Globalize(State)))
                        return false;
                }
                if (FormValidator.IsDropdownSelectedMail(ddlCountry, lblErrorMsg, Globalize(Country)))
                    return false;
                if (FormValidator.IsRequired(txtZipCode, lblErrorMsg, Globalize(ZipCode)))
                    return false;
                if (txtZipPlusFour.Text.Length > 0)
                {
                    if (txtZipPlusFour.Text.Length != 4)
                    {
                        lblErrorMsg.Text = Globalize("ZipCodeValidation");
                        return false;
                    }
                }
                if (!chkBadMail.Checked)
                {
                    // ---------- UNITED STATES ----------
                    if (ddlCountry.SelectedItem.ToString().ToLower() == UnitedStates)
                    {
                        string zip = txtZipCode.Text.Trim();
                        string zipPlus = txtZipPlusFour.Text.Trim();

                        bool isValid =
                            // 5 digit only
                            (zip.Length == 5 && string.IsNullOrEmpty(zipPlus) &&
                             Regex.IsMatch(zip, UnitedStatesRegex))

                            // 9 digit combined
                            || (zip.Length == 9 && string.IsNullOrEmpty(zipPlus) &&
                                Regex.IsMatch(zip, UnitedStatesRegex))

                            // 5 + 4 split
                            || (zip.Length == 5 && zipPlus.Length == 4 &&
                                Regex.IsMatch(zip + zipPlus, UnitedStatesRegex));

                        if (!isValid)
                        {
                            lblErrorMsg.Text = Globalize("ZipCodeValidation");
                            return false;
                        }
                    }
                    else if (ddlCountry.SelectedItem.ToString().ToLower() == Canada)
                    {
                        string zip = txtZipCode.Text.Trim();
                        string zipPlus = txtZipPlusFour.Text.Trim();

                        bool isValid =
                            // 3 + 3 split
                            (zip.Length == 3 && zipPlus.Length == 3 &&
                             Regex.IsMatch((zip + zipPlus).ToUpper(), CanadaRegex))

                            // 6 digit combined
                            || (zip.Length == 6 && string.IsNullOrEmpty(zipPlus) &&
                                Regex.IsMatch(zip.ToUpper(), CanadaRegex));

                        if (!isValid)
                        {
                            lblErrorMsg.Text = Globalize("ZipCodeValidation");
                            return false;
                        }
                    }
                }

                if (chkBadMail.Checked && (chkpreferred.Checked || ChkOptin.Checked || chkGlobalPreference.Checked))
                {
                    lblErrorMsg.Text = $"Cannot be selected as preferred/opt-in/global preference for bad status.";
                    return false;
                }

                var lstPhysicalAddress = (List<PlayerAddress>)Session[CIAddressList];
                long playerAddrId = Convert.ToInt64(Request.QueryString[IDName]);

                if (!chkpreferred.Checked
                    && (!chkBadMail.Checked || playerAddrId == 0)
                    && IsPreferredRequired(playerAddrId))
                {
                    lblErrorMsg.Text = GlobalConstants.PlayerPreferredRequired;
                    return false;
                }

                if (chkTemporaryAddress.Checked)
                {
                    if (string.IsNullOrEmpty(txtFromDate.Text))
                    {
                        lblErrorMsg.Text = $"From date {Globalize("IsRequired")}.";
                        return false;
                    }
                    else
                    {
                        if (string.IsNullOrEmpty(txtToDate.Text))
                        {
                            lblErrorMsg.Text = $"To date {Globalize("IsRequired")}.";
                            return false;
                        }
                        else
                        {
                            if (!FormValidator.ValidToFromDateValidate(txtToDate.Text, txtFromDate.Text, lbl, " End Date"))
                            {
                                lblErrorMsg.Text = Localize("EndDateValidation");
                                return false;
                            }
                        }
                    }
                }

                #region PoBox

                DataSet ds = EnrollmentDAL.GetAddressTypeList(null, null);
                var rowCol = ds.Tables[0].AsEnumerable();
                var AddressMasterTypeId = (from r in rowCol
                                           where r.Field<System.Int64>(AddressTypeID) == Convert.ToInt64(ddlMailType.SelectedValue)
                                           select r.Field<System.Int64>(AddressTypeMasterID)).FirstOrDefault<System.Int64>();
                OtherCriterias = manager.GetOtherCriteria();
                string[] PoBoxMasterId = OtherCriterias.POBox.Split(',');
                string PoBox = Array.Find(PoBoxMasterId, x => x == Convert.ToString(AddressMasterTypeId));
                string spattern = @"\bbox(?:\b$|([\s|\-]+)?[0-9]+)|(p[\-\.\s]*o[\-\.\s]*|(post office|post)\s)b(\.|ox|in)?\b|(^p[\.]?(o|b)[\.]?$)";

                if (!string.IsNullOrEmpty(PoBox) && OtherCriterias.DisablePOBoxFor)
                {
                    if (!string.IsNullOrEmpty(txtStreet.Text))
                    {
                        Match match = Regex.Match(txtStreet.Text, spattern, RegexOptions.IgnoreCase);
                        if (match.Success)
                        {
                            lblErrorMsg.Text = Localize("StreetPONotAllow");
                            return false;
                        }
                    }
                    if (!string.IsNullOrEmpty(txtCity.Text))
                    {
                        Match match = Regex.Match(txtCity.Text, spattern, RegexOptions.IgnoreCase);
                        if (match.Success)
                        {
                            lblErrorMsg.Text = Localize("CityPONotAllow");
                            return false;
                        }
                    }
                }
                #endregion

                #region duplicate AddressType
                bool result = ValidateType(Convert.ToInt64(Session[GlobalConstants.PLAYERID]), Convert.ToInt64(hdnPlayerMailID.Value), ddlMailType.SelectedItem.Text);
                if (!result)
                {
                    lblErrorMsg.Text = Localize("AddressTypeDuplicateMsg");
                    return false;
                }
                #endregion

                #region Duplicate Temp Player
                long playerId = Convert.ToInt64(Session[GlobalConstants.PLAYERID]);
                bool Tempresult = ValidateTempPlayer(Convert.ToInt64(Session[GlobalConstants.PLAYERID]), Convert.ToInt64(Request.QueryString[IDName]), chkTemporaryAddress.Checked);
                if (!Tempresult)
                {
                    lblErrorMsg.Text = Localize("SeasonalAddressDuplicateMsg");
                    return false;
                }
                #endregion
                #region Prefered
                if (!IsPrefeeredAllowed())
                {
                    if ((IsPrefeeredAllowedWithActive(Convert.ToInt64(Request.QueryString[IDName]))) && ((ddlStatus.SelectedValue == "0") || !(chkpreferred.Checked)))
                    {
                        lblErrorMsg.Text = Localize("PreferredLocationSelectedMsg");
                        return false;
                    }
                    else if ((Convert.ToInt64(Request.QueryString[IDName]) != 0))
                    {
                        List<PlayerAddress> lstPlayerAddressCI = (List<PlayerAddress>)Session[CIAddressList];
                        List<PlayerAddress> lstPlayerAddressCIAll = (List<PlayerAddress>)Session[CIAddressList];
                        if (lstPlayerAddressCI.Count > 0)
                        {
                            lstPlayerAddressCI = lstPlayerAddressCI.Where(x => x.Active == true).ToList();
                            if (lstPlayerAddressCI.Count == 2)
                            {
                                long playerAddressID = Convert.ToInt64(Request.QueryString[IDName]);
                                lstPlayerAddressCI = lstPlayerAddressCI.Where(x => x.ID == playerAddressID && x.IsTempAddress == true).ToList();
                                if (lstPlayerAddressCI.Count == 1)
                                {
                                    return true;
                                }
                                else if ((lstPlayerAddressCIAll.Any(x => x.IsTempAddress == true && x.Active == true)) && lstPlayerAddressCI.Count == 0 && ddlStatus.SelectedValue == "0")
                                {
                                    lblErrorMsg.Text = Localize("FirstAddressShouldParmanent");
                                    return false;
                                }
                            }
                        }
                    }
                    if ((ddlStatus.SelectedValue == "0") && (chkpreferred.Checked))
                    {
                        lblErrorMsg.Text = Localize("PrefereedCanBeInactive");
                        return false;
                    }
                }
                else if (Convert.ToInt64(Request.QueryString[IDName]) == 0)
                {
                    if ((ddlStatus.SelectedValue == "0") && (chkpreferred.Checked))
                    {
                        lblErrorMsg.Text = Localize("PrefereedCanBeInactive");
                        return false;
                    }
                }

                #endregion

                #region Temp Overlaping
                string Result = ValidateCheckTemp();
                if (!string.IsNullOrEmpty(Result))
                {
                    lblErrorMsg.Text = Result;
                    return false;
                }
                #endregion

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
                return false;
            }
            return true;
        }

        /// <summary>
        /// Validates the check temporary.
        /// </summary>
        /// <returns></returns>
        private string ValidateCheckTemp()
        {
            string message = string.Empty;
            try
            {
                long playerAddrId = Convert.ToInt64(Request.QueryString[IDName]);
                var Currentaddress = (List<PlayerAddress>)Session[CIAddressList];
                int CurrentaddressCount = Currentaddress.Count;
                List<PlayerAddress> liTempAddress = new List<PlayerAddress>();
                if (CurrentaddressCount > 1)
                {
                    List<PlayerAddress> tempaddress = Currentaddress.Where(x => x.IsTempAddress == true).ToList();
                    if (tempaddress.Count() > 1)
                    {
                        foreach (var item in tempaddress)
                        {
                            if (playerAddrId != item.ID)
                            {
                                List<PlayerAddress> overlap = tempaddress.Where(a => (Convert.ToDateTime(txtFromDate.Text) >= Convert.ToDateTime(item.TempAddressStartDateTime) &&
                                                                    Convert.ToDateTime(txtFromDate.Text) <= Convert.ToDateTime(item.TempAddressEndDateTime))).ToList();
                                int count = overlap.Count;
                                if (count > 1)
                                {
                                    message += Localize("TempAddressOverlapped");
                                    break;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
            return message;
        }

        /// <summary>
        /// Determines whether [is prefeered allowed].
        /// </summary>
        /// <returns>
        ///   <c>true</c> if [is prefeered allowed]; otherwise, <c>false</c>.
        /// </returns>
        private bool IsPrefeeredAllowed()
        {
            bool result = false;

            List<PlayerAddress> lstPlayerAddressCI = (List<PlayerAddress>)Session[CIAddressList];
            if (lstPlayerAddressCI.Count > 0)
            {
                lstPlayerAddressCI = lstPlayerAddressCI.Where(x => x.Active == true).ToList();
                if (lstPlayerAddressCI.Count == 1)
                {
                    result = true;
                }
            }
            return result;
        }

        /// <summary>
        /// Determines whether [is prefeered allowed with active] [the specified player address identifier].
        /// </summary>
        /// <param name="playerAddressID">The player address identifier.</param>
        /// <returns>
        ///   <c>true</c> if [is prefeered allowed with active] [the specified player address identifier]; otherwise, <c>false</c>.
        /// </returns>
        private bool IsPrefeeredAllowedWithActive(long playerAddressID)
        {
            bool result = false;

            List<PlayerAddress> lstPlayerAddressCI = (List<PlayerAddress>)Session[CIAddressList];
            if (lstPlayerAddressCI.Count > 0)
            {
                lstPlayerAddressCI = lstPlayerAddressCI.Where(x => x.ID == playerAddressID && x.Active == true && x.Preferred == true).ToList();
                if (lstPlayerAddressCI.Count == 1)
                {
                    result = true;
                }
            }
            return result;
        }

        /// <summary>
        /// Check whether preferred required
        /// </summary>
        /// <param name="playerAddressId"></param>
        /// <returns></returns>
        private bool IsPreferredRequired(long playerAddressId)
        {
            bool result = true;
            var lstPlayerAddress = (List<PlayerAddress>)Session[CIAddressList];
            if (lstPlayerAddress != null && lstPlayerAddress.Count > 0)
            {
                lstPlayerAddress = lstPlayerAddress.Where(x => x.Preferred == true).ToList();
                if (lstPlayerAddress != null && lstPlayerAddress.Count > 0)
                {
                    result = lstPlayerAddress[0].ID == playerAddressId;
                }
            }
            return result;
        }


        /// <summary>
        /// Handles the OnClick event of the btnConfirm control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnConfirm_OnClick(object sender, EventArgs e)
        {
            wdgValidPopup.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
            // lblconfirmText.Text = "There are no updated address available.";
        }

        /// <summary>
        /// Fills the data.
        /// </summary>
        /// <returns></returns>
        private PlayerAddress FillData()
        {
            PlayerAddress objPlayerAddress = new PlayerAddress();
            objPlayerAddress.ID = Convert.ToInt64(hdnPlayerMailID.Value);
            objPlayerAddress.PlayerId = Convert.ToInt64(Session[GlobalConstants.PLAYERID]);
            objPlayerAddress.Address1 = txtStreet.Text;
            objPlayerAddress.Address2 = txtStreet2.Text;
            objPlayerAddress.AddressTypeID = Convert.ToInt64(ddlMailType.SelectedValue);
            objPlayerAddress.AddressType = objPlayerAddress.AddressTypeID > 0 ? ddlMailType.SelectedItem.Text : string.Empty;
            objPlayerAddress.City = txtCity.Text;
            objPlayerAddress.StateCodeID = Convert.ToInt64(ddlState.SelectedValue);
            objPlayerAddress.ZipCode = txtZipCode.Text;
            objPlayerAddress.ZipPlusFour = txtZipPlusFour.Text;
            objPlayerAddress.CountryCodeID = Convert.ToInt64(ddlCountry.SelectedValue);
            objPlayerAddress.Preferred = chkpreferred.Checked;
            objPlayerAddress.GlobalPrefrence = chkGlobalPreference.Checked;
            objPlayerAddress.Active = ddlStatus.SelectedValue == "1";
            objPlayerAddress.UpdatedBy = _objSessionInfo.LoginName;
            objPlayerAddress.UpdatedDate = DateTime.Now;
            objPlayerAddress.CreatedBy = _objSessionInfo.LoginName;
            objPlayerAddress.CreatedDate = DateTime.Now;
            objPlayerAddress.State = objPlayerAddress.StateCodeID > 0 ? ddlState.SelectedItem.Text : "";
            objPlayerAddress.Country = objPlayerAddress.CountryCodeID > 0 ? ddlCountry.SelectedItem.Text : "";
            if (chkTemporaryAddress.Checked && !string.IsNullOrEmpty(txtFromDate.Text) && !string.IsNullOrEmpty(txtToDate.Text))
            {

                objPlayerAddress.IsTempAddress = chkTemporaryAddress.Checked;
                objPlayerAddress.TempAddressStartDateTime = Convert.ToDateTime(txtFromDate.Text);
                objPlayerAddress.TempAddressEndDateTime = Convert.ToDateTime(txtToDate.Text);
            }
            objPlayerAddress.Bad = chkBadMail.Checked;
            objPlayerAddress.OptIn = ChkOptin.Checked;
            objPlayerAddress.ContactVerificationStatusId = !string.IsNullOrWhiteSpace(hdnVerificationStatus.Value) ? Convert.ToByte(hdnVerificationStatus.Value) : (byte)ContactVerificationStatusEnum.NOTVERIFIED;
            return objPlayerAddress;
        }
        private PlayerAddress FillAddressData(List<PlayerAddress> playerAddresses)
        {
            PlayerAddress objPlayerAddress = new PlayerAddress();
            objPlayerAddress.ID = playerAddresses[0].ID;
            objPlayerAddress.PlayerId = playerAddresses[0].PlayerId;
            objPlayerAddress.Address1 = playerAddresses[0].Address1;
            objPlayerAddress.Address2 = playerAddresses[0].Address2;
            objPlayerAddress.AddressTypeID = playerAddresses[0].AddressTypeID;
            objPlayerAddress.City = playerAddresses[0].City;
            objPlayerAddress.StateCodeID = playerAddresses[0].StateCodeID;
            objPlayerAddress.ZipCode = playerAddresses[0].ZipCode;
            objPlayerAddress.ZipPlusFour = playerAddresses[0].ZipPlusFour;
            objPlayerAddress.CountryCodeID = playerAddresses[0].CountryCodeID;
            objPlayerAddress.Preferred = playerAddresses[0].Preferred;
            objPlayerAddress.GlobalPrefrence = playerAddresses[0].GlobalPrefrence;
            objPlayerAddress.Active = playerAddresses[0].Active;
            objPlayerAddress.UpdatedBy = playerAddresses[0].UpdatedBy;
            objPlayerAddress.UpdatedDate = DateTime.Now;
            objPlayerAddress.CreatedBy = _objSessionInfo.LoginName;
            objPlayerAddress.CreatedDate = DateTime.Now;
            objPlayerAddress.ContactVerificationStatusId = playerAddresses[0].ContactVerificationStatusId;
            if (playerAddresses[0].IsTempAddress && !string.IsNullOrEmpty(playerAddresses[0].TempAddressStartDateTime.ToString()) && !string.IsNullOrEmpty(playerAddresses[0].TempAddressEndDateTime.ToString()))
            {
                objPlayerAddress.IsTempAddress = playerAddresses[0].IsTempAddress;
                objPlayerAddress.TempAddressStartDateTime = playerAddresses[0].TempAddressStartDateTime;
                objPlayerAddress.TempAddressEndDateTime = playerAddresses[0].TempAddressEndDateTime;
            }
            objPlayerAddress.Bad = playerAddresses[0].Bad;
            objPlayerAddress.OptIn = playerAddresses[0].OptIn;
            return objPlayerAddress;
        }

        /// <summary>
        /// responsible for proceed for update information Email
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnProceed_OnClick(object sender, EventArgs e)
        {
            string strMsg;
            PlayerAddress objPlayerAddress;
            try
            {
                int count = Convert.ToInt32(Session["NonTempAddress"]);
                int TotalAddress = Convert.ToInt32(Session["listPlayerAdd"]);
                long AddressID = 0;
                long PermanetAddress = 0;
                var lstPhysicalAddress = (List<PlayerAddress>)Session[CIAddressList];
                wdgValidPopup.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
                objPlayerAddress = FillData();

                if (IsEditMode())
                {
                    strMsg = "updated.";
                    objPlayerAddress.sourcePropertyID = Session[GlobalConstants.DEFAULTPROP] != null ? Convert.ToInt64(Session[GlobalConstants.DEFAULTPROP]) : (long?)null;
                    objPlayerAddress.userId = _objSessionInfo.LoginName;
                    objPlayerAddress.authorizerID = null;

                    if ((TotalAddress == 1 && !objPlayerAddress.IsTempAddress) || TotalAddress > 1)
                    {
                        AddressID = UpdateContactInformationDAL.UpdateContactInformationMailDefault(objPlayerAddress);
                    }
                    else
                        PermanetAddress = 1;
                }
                else
                {
                    strMsg = "inserted.";
                    objPlayerAddress.sourcePropertyID = Session[GlobalConstants.DEFAULTPROP] != null ? Convert.ToInt64(Session[GlobalConstants.DEFAULTPROP]) : (long?)null;
                    objPlayerAddress.userId = _objSessionInfo.LoginName;
                    objPlayerAddress.authorizerID = null;
                    if (TotalAddress == 0)
                    {
                        if (!objPlayerAddress.IsTempAddress)
                            AddressID = UpdateContactInformationDAL.InsertContactInformationMailDefault(objPlayerAddress);
                        else
                            PermanetAddress = 1;
                    }
                    else if (count <= TotalAddress)
                        AddressID = UpdateContactInformationDAL.InsertContactInformationMailDefault(objPlayerAddress);
                    else
                        PermanetAddress = 1;

                }
                if (objPlayerAddress.Bad)
                {
                    ContactInformationHelper.ValidateAndUpdatePreferredContactInfo(objPlayerAddress.ID, GlobalConstants.ADDRESS, lstPhysicalAddress);
                }

                if (AddressID > 0)
                {
                    string UniversalPlayerId = Convert.ToString(Session[GlobalConstants.UniversalPlayerId_Str]);
                    try
                    {
                        long loginUserId;
                        var loginId = Convert.ToString(HttpContext.Current.Session[GlobalConstants.LOGIN_USER_ID]);
                        long.TryParse(loginId, out loginUserId);
                        new Thread(() =>
                        {
                            try
                            {
                                //Sending 0 propertyID so that it can send the request to own CMS as well
                                SyncPlayerData syncPlayer = new SyncPlayerData(Convert.ToInt64(Session[GlobalConstants.PLAYERID]), UniversalPlayerId, "", _objSessionInfo.LoginName, 0, true, true, true, true, false, true, true);
                                syncPlayer.SyncPlayer(loginUserId);
                            }
                            catch (Exception ex)
                            {
                                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
                            }
                        }
                        ).Start();
                        //new PlayerManager().SyncPlayer(UniversalPlayerId, Session["DefaultProp"].ToString());
                    }
                    catch (Exception ex)
                    {
                        ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
                    }

                    lblupdateStatus.Text = $"{Localize("ContactInfo")} {strMsg}";
                    wdgUpdateStatus.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
                    System.Web.UI.ScriptManager.RegisterStartupScript(Page, this.GetType(), "Refresh", "RefreshDashBoard();", true);
                }
                else if (PermanetAddress == 1)
                {
                    lblupdateStatus.Text = Localize("FirstAddressShouldParmanent");
                    wdgUpdateStatus.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
                }
                else
                {
                    lblupdateStatus.Text = Localize("SomethingWrong");
                    wdgUpdateStatus.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }

        }

        private bool IsEditMode()
        {
            return Convert.ToInt64(hdnPlayerMailID.Value) > 0;
        }

        /// <summary>
        /// responsible for close pop up of update confirmation
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnNo_OnClick(object sender, EventArgs e)
        {
            wdgValidPopup.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
        }

        /// <summary>
        /// responsible for discard the update confirm
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnDiscard_OnClick(object sender, EventArgs e)
        {
            wdgDiscardPopup.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;

            if (Request.QueryString["Tag"] == "ContactInfo")
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "CancelPopupContact", "CancelPopupContact();", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "CancelPopup", "CancelPopup();", true);
            }

        }

        /// <summary>
        /// responsible for discard the update confirm cancel
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnDiscardNo_OnClick(object sender, EventArgs e)
        {
            wdgDiscardPopup.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
        }

        /// <summary>
        /// responsible for success or failure message close
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnYes_OnClick(object sender, EventArgs e)
        {
            wdgUpdateStatus.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;

            if (Request.QueryString["Tag"] == "ContactInfo")
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "CancelPopupContact", "CancelPopupContact();", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "CancelPopup", "CancelPopup();", true);
            }

        }

        #endregion pop up end

        /// <summary>
        /// responsible for close update contact information mail pop up
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnCancel_Click1(object sender, EventArgs e)
        {
            PlayerAddress objPlayerAddress = new PlayerAddress();
            objPlayerAddress = FillData();
            _lstPlayerAddress = (List<PlayerAddress>)Session[LstPlayerAddress];
            if (((Convert.ToInt64(hdnPlayerMailID.Value) > 0) && (_lstPlayerAddress[0].AddressTypeID != objPlayerAddress.AddressTypeID
                || _lstPlayerAddress[0].Address1 != objPlayerAddress.Address1
                || _lstPlayerAddress[0].Address2 != objPlayerAddress.Address2
                || _lstPlayerAddress[0].StateCodeID != objPlayerAddress.StateCodeID
                || _lstPlayerAddress[0].City != objPlayerAddress.City
                || _lstPlayerAddress[0].ZipCode != objPlayerAddress.ZipCode
                || _lstPlayerAddress[0].CountryCodeID != objPlayerAddress.CountryCodeID
                || _lstPlayerAddress[0].Active != objPlayerAddress.Active
                || _lstPlayerAddress[0].Primary != objPlayerAddress.Primary
                || _lstPlayerAddress[0].GlobalPrefrence != objPlayerAddress.GlobalPrefrence
                || _lstPlayerAddress[0].OptIn != objPlayerAddress.OptIn
                || _lstPlayerAddress[0].Bad != objPlayerAddress.Bad))
                || ((Convert.ToInt64(hdnPlayerMailID.Value) <= 0) &&
                (objPlayerAddress.AddressTypeID != 0
                || objPlayerAddress.Address1 != ""
                || objPlayerAddress.Address2 != ""
                || objPlayerAddress.StateCodeID != 0
                || objPlayerAddress.City != ""
                || objPlayerAddress.ZipCode != ""
                || objPlayerAddress.CountryCodeID != Convert.ToInt32(ViewState[CountryCodeID])
                || objPlayerAddress.Active != true
                || objPlayerAddress.Primary != false
                || objPlayerAddress.GlobalPrefrence != false
                || objPlayerAddress.OptIn != false
                || objPlayerAddress.Bad != false
                )))
            {
                wdgDiscardPopup.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
            }
            else
            {
                wdgDiscardPopup.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
                if (Request.QueryString["Tag"] == "ContactInfo")
                {
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "CancelPopupContact", "CancelPopupContact();", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "CancelPopup", "CancelPopup();", true);
                }

            }
        }

        /// <summary>
        /// Handles the OnSelectedIndexChanged event of the ddlCountry control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void ddlCountry_OnSelectedIndexChanged(object sender, EventArgs e)
        {
            GetStateCode(Convert.ToInt64(ddlCountry.SelectedValue));
        }

        /// <summary>
        /// Handles the SelectedIndexChanged event of the ddlMailType control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void ddlMailType_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                DataSet ds = EnrollmentDAL.GetAddressTypeList(null, null);
                var rowCol = ds.Tables[0].AsEnumerable();
                var AddressMasterTypeId = (from r in rowCol
                                           where r.Field<System.Int64>(AddressTypeID) == Convert.ToInt64(ddlMailType.SelectedValue)
                                           select r.Field<System.Int64>(AddressTypeMasterID)).FirstOrDefault<System.Int64>();
                OtherCriterias = manager.GetOtherCriteria();
                string[] PoBoxMasterId = OtherCriterias.POBox.Split(',');
                string PoBox = Array.Find(PoBoxMasterId, x => x == Convert.ToString(AddressMasterTypeId));
                if (!string.IsNullOrEmpty(PoBox) && OtherCriterias.DisablePOBoxFor)
                    lblPoBoxMsg.Text = "The " + ddlMailType.SelectedItem.Text + " address cannot be a PO Box ";
                else
                    lblPoBoxMsg.Text = "";

                //ddlMailType.Focus();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        /// <summary>
        /// Validates the type.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="playerAddressID">The player address identifier.</param>
        /// <param name="addressType">Type of the address.</param>
        /// <returns></returns>
        private bool ValidateType(long playerID, long playerAddressID, string addressType)
        {
            bool result = false;

            List<PlayerAddress> lstPlayerAddressCI = (List<PlayerAddress>)Session[CIAddressList];
            //If lstPlayerAddressCI is null, no need to verify address types and we are good to go. 
            if (lstPlayerAddressCI == null)
                return true;

            if (chkTemporaryAddress.Checked == true)
            {
                result = true;
            }
            else if (playerAddressID == 0)
            {
                result = lstPlayerAddressCI.Where(x => x.AddressType == addressType && x.IsTempAddress == false).Count() < 1;
            }
            else
            {
                bool IsSame = false;
                IsSame = lstPlayerAddressCI.Where(x => x.ID == playerAddressID && x.AddressType == addressType).Count() > 0;
                if (IsSame)
                {
                    var add = lstPlayerAddressCI.Where(x => x.ID == playerAddressID && x.AddressType == addressType).FirstOrDefault();
                    if (add != null && add.IsTempAddress)
                    {
                        result = lstPlayerAddressCI.Where(x => x.AddressType == addressType && x.IsTempAddress == false).Count() < 1;
                    }
                    else
                    {
                        result = lstPlayerAddressCI.Where(x => x.AddressType == addressType && x.IsTempAddress == false).Count() <= 1;
                    }
                }
                else
                {
                    result = lstPlayerAddressCI.Where(x => x.AddressType == addressType && x.IsTempAddress == false).Count() < 1;
                }
            }
            return result;
        }

        /// <summary>
        /// Validates the temporary player.
        /// </summary>
        /// <param name="playerID">The player identifier.</param>
        /// <param name="playerAddressID">The player address identifier.</param>
        /// <param name="tempstatus">if set to <c>true</c> [tempstatus].</param>
        /// <returns></returns>
        private bool ValidateTempPlayer(long playerID, long playerAddressID, bool tempstatus)
        {
            bool result = false;

            if (!tempstatus)
                return true;

            List<PlayerAddress> lstPlayerAddressCI = (List<PlayerAddress>)Session[CIAddressList];

            if (playerAddressID == 0)
            {
                if (chkTemporaryAddress.Checked)
                    result = lstPlayerAddressCI.Where(x => x.IsTempAddress == true).Count() < 1;
                else
                    result = true;
            }
            else
            {
                bool IsSame = false;
                IsSame = lstPlayerAddressCI.Where(x => x.ID == playerAddressID && x.IsTempAddress == tempstatus).Count() == 1;
                if (IsSame)
                {
                    var add = lstPlayerAddressCI.Where(x => x.ID == playerAddressID && x.IsTempAddress == tempstatus).FirstOrDefault();
                    if (add != null && add.IsTempAddress)
                    {
                        result = lstPlayerAddressCI.Where(x => x.IsTempAddress == true).Count() >= 1;
                    }
                    else
                    {
                        result = lstPlayerAddressCI.Where(x => x.IsTempAddress == false).Count() > 1;
                    }
                }
                else
                {
                    if (chkTemporaryAddress.Checked)
                        result = lstPlayerAddressCI.Where(x => x.IsTempAddress == tempstatus).Count() < 1;
                    else
                        result = true;
                }
            }
            return result;
        }

        private PlayerRestriction PlayerRestriction(long playerId, long propertyId, Restrictions restriction, bool overrideRestriction)
        {
            _exclusionManager = new ExclusionManager(GlobalConstants.LOYALTYCONNSTRING);
            PlayerRestriction playerRestricted = _exclusionManager.GetPlayerRestriction(propertyId, playerId, restriction, DateTime.Now, overrideRestriction);
            return playerRestricted;
        }

        protected void chkTemporaryAddress_CheckedChanged(object sender, EventArgs e)
        {
            IsTempCheckBoxChecked(chkTemporaryAddress.Checked);
        }

        private void IsTempCheckBoxChecked(bool isChecked)
        {
            txtFromDate.Enabled = txtToDate.Enabled = isChecked;
            if (!isChecked) txtFromDate.Text = txtToDate.Text = string.Empty;
        }

        private bool IsAddressChanged(PlayerAddress newAddress)
        {
            bool isChanged = false;
            if (Session[LstPlayerAddress] == null) { return true; }
            PlayerAddress savedAddress = ((List<PlayerAddress>)Session[LstPlayerAddress]).FirstOrDefault();

            try
            {
                if (newAddress != null && (savedAddress.Address1.Trim() != newAddress.Address1.Trim()
                        || savedAddress.Address2.Trim() != newAddress.Address2.Trim()
                        || savedAddress.City.Trim() != newAddress.City.Trim()
                        || savedAddress.CountryCodeID != newAddress.CountryCodeID
                        || savedAddress.StateCodeID != newAddress.StateCodeID
                        || savedAddress.ZipCode.Trim() != newAddress.ZipCode.Trim()
                        || savedAddress.ZipPlusFour != newAddress.ZipPlusFour.Trim()))
                {
                    isChanged = true;
                    newAddress.ContactVerificationStatusId = (byte)ContactVerificationStatusEnum.NOTVERIFIED;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
            return isChanged;
        }
    }
}
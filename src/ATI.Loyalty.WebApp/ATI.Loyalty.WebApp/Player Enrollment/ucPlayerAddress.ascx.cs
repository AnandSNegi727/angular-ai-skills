using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utitlity;
using Infragistics.Web.UI.EditorControls;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Business.Manager.Class;
using ATI.Loyalty.Common.Shared.Enum;
using ATI.Loyalty.Common.Business.Manager.Interface;
using System.Web.UI;
using System.Collections.Generic;
using Entity;
using ATI.Loyalty.Common.Shared.EnrollmentDefaultEnums;
using ATI.Loyalty.Common.Shared.Utilities;
using System.Reflection;
using ATI.Loyalty.WebApp.Resources;
using ATI.Loyalty.WebApp.Entity.Enums;
using ATI.Loyalty.WebApp.Business.DAL;
using static ATI.Loyalty.WebApp.App_Constants.AppConstants;

namespace ATI.Loyalty.WebApp.Player_Enrollment
{
    public partial class ucPlayerAddress : System.Web.UI.UserControl
    {
        private const string SECONDARY_AUTH_CONFIG_CODE = "SecondaryUserAuthorization";
        private const Int64 USA = 253;
        private const string Validation_Error = "ValidationError";
        private const string UnitedStates = "united states";
        private const string Canada = "canada";
        private const string UnitedStatesRegex = @"^(?!00000)\d{5}(\d{4})?$";
        private const string CanadaRegex = @"^(?![DFIOQU])[ABCEGHJ-NPRSTVXY]\d[ABCEGHJ-NPRSTV-Z]\d[ABCEGHJ-NPRSTV-Z]\d$";

        private SessionInfo _objSessionInfo = new SessionInfo();
        public RadioButton Prefered { get { return rbtPerferred; } }
        public CheckBox OptIn { get { return chkOptIn; } }
        public CheckBox Temporary { get { return chkTemporaryAddress; } }
        public TextBox FromDate { get { return txtFromDate; } }
        public TextBox ToDate { get { return txtToDate; } }
        //public WebMonthCalendar CalendarView { get { return CalendarViewmaster; } }
        //public WebMonthCalendar WebMonthCalendar { get { return WebMonthCalendar1; } }
        //public HtmlImage imgFrom { get { return img1; } }
        //public HtmlImage imgTo { get { return img2; } }
        public HiddenField HdnId { get { return hdnId; } }
        public HiddenField HdnContactVerificationId { get { return hdnContactVerificationId; } }
        public DropDownList DropDownType { get { return ddlAddressType; } }
        public TextBox AddressLine1 { get { return txtAddressLine1; } }
        public TextBox AddressLine2 { get { return txtAddressLine2; } }
        public TextBox City { get { return txtCity; } }
        public DropDownList Country { get { return ddlCountry; } }
        public DropDownList State { get { return ddlState; } }
        public TextBox ZipCode { get { return txtZipPostalCode; } }
        public TextBox ZipPlusFour { get { return txtZipPlusFour; } }
         
             
        GroupPermissionInfo _objGroupPermission;
        IExclusionManager _exclusionManager;
        long _propertyId = 0;
        long _playerId = 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {

                var enroll = (EnrollNewPlayer)this.Page;
                if (enroll.OtherCriterias.EnableDuplicateCheck)
                {
                    if (enroll != null && enroll.DuplicateCriterias.IsCity) txtCity.Attributes["onchange"] = "return onTextChange(this);";
                    if (enroll != null && enroll.DuplicateCriterias.IsState) ddlState.Attributes["onchange"] = "return onTextChange(this);";
                    // if(enroll != null && (enroll.DuplicateCriterias.IsState || enroll.DuplicateCriterias.IsCity))rbtPerferred.Attributes["onmousedown"] = "return onTextChange(this);";
                }

                _objSessionInfo = new SessionInfo();

                if (Session[GlobalConstants.USERSESSIONDATA] != null)
                {
                    _objSessionInfo = (SessionInfo)Session[GlobalConstants.USERSESSIONDATA];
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
                if (_playerId > 0 && _objGroupPermission != null && _propertyId > 0)
                {
                    PlayerRestriction playerRestriction = PlayerRestriction(_playerId, _propertyId, Restrictions.AddTemporaryAddress, _objGroupPermission.DAPOVERRIDE);
                    if (playerRestriction.IsRestricted)
                    {
                        chkTemporaryAddress.Enabled = false;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        public void BindData(bool hideBad, long propertyId = 0, bool isEditMode = false)
        {
            try
            {
                if (!Request.QueryString.AllKeys.Contains("Mode") || hideBad)
                    chkBad.Visible = false;
                propertyId = propertyId == 0 ? Convert.ToInt64(Session[GlobalConstants.DEFAULTPROP]) : propertyId;
                DataSet ds = EnrollmentDAL.GetAddressTypeList(propertyId, null);
                ViewState[GlobalConstants.ADDRESS_TYPE] = ds;
                BindDropDown(ddlAddressType, ds.Tables[0], "AddressTypeID", "AddressType");
                ds = EnrollmentDAL.GetCountryCodeList(propertyId, null);
                ViewState[GlobalConstants.COUNTRY_TYPE] = ds;
                BindDropDown(ddlCountry, ds.Tables[0], "CountryCodeID", "CountryName");
                PlayerAddressFieldVisiblity();
                var enroll = (EnrollNewPlayer)this.Page;
                chkOptIn.Checked = enroll.OtherCriterias.DefaultOptIn;

                if (isEditMode)
                {
                    SetConatactVerificationOnPostbackBind();

                    BindStateDropDown(ds, USA);
                }
                if (Session["PlayerID"] == null)
                {
                    BindDefaultsAddress();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        public void BindDefaultsAddress()
        {
            try
            {
                var enroll = (EnrollNewPlayer)this.Page;

                foreach (var enrollmentDefault in enroll.EnrollmentDefaultList)
                {
                    switch (enrollmentDefault.EnrollmentDefaultKey.StringParseToEnum(EnrollmentDefaultEnums.None))
                    {
                        case EnrollmentDefaultEnums.AddressType:
                            if (enrollmentDefault.Active)
                            {
                                DataSet addessTypeDSet = (DataSet)ViewState[GlobalConstants.ADDRESS_TYPE];
                                if (addessTypeDSet.HasData())
                                {
                                    var rowCol = addessTypeDSet.Tables[0].AsEnumerable();
                                    var SelectedValue = (from r in rowCol
                                                         where r.Field<System.Int64>(GlobalConstants.ADDRESS_TYPE_MASTER_ID) == enrollmentDefault.EnrollmentDefaultValue
                                                         select r).FirstOrDefault();
                                    if (SelectedValue != null)
                                    {
                                        ddlAddressType.SelectedValue = DBUtil.Parse<Int64>(SelectedValue[GlobalConstants.ADDRESS_TYPE_ID]).ToString();
                                        ddlAddressType_SelectedIndexChanged(null, null);
                                    }
                                }
                            }
                            break;

                        case EnrollmentDefaultEnums.CountryType:
                            if (enrollmentDefault.Active)
                            {
                                DataSet countryTypeDSet = (DataSet)ViewState[GlobalConstants.COUNTRY_TYPE];
                                if (countryTypeDSet.HasData())
                                {
                                    var rowCol = countryTypeDSet.Tables[0].AsEnumerable();
                                    var SelectedValue = (from r in rowCol
                                                         where r.Field<System.Int64>(GlobalConstants.COUNTRY_CODE_MASTER_ID) == enrollmentDefault.EnrollmentDefaultValue
                                                         select r).FirstOrDefault();
                                    if (SelectedValue != null)
                                    {
                                        ddlCountry.SelectedValue = DBUtil.Parse<Int64>(SelectedValue[GlobalConstants.COUNTRY_CODE_ID]).ToString();
                                        ddlCountry_SelectedIndexChanged(null, null);
                                    }
                                }
                            }
                            break;

                        default: break;

                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private void BindStateDropDown(DataSet countryCodes, Int64 countryCodeID)
        {
    
            long CountryCodeID = 0;
            if (Session[ClientID]!=null && Convert.ToInt64(Session[ClientID]) > 0)
            {
                CountryCodeID = Convert.ToInt64(Session[ClientID]);

            }
            else
            {
                var rowCol = countryCodes.Tables[0].AsEnumerable(); 
                CountryCodeID = (from r in rowCol
                                 where r.Field<System.Int64>("CountryCodeMasterID") == countryCodeID
                                 select r.Field<System.Int64>("CountryCodeID")).FirstOrDefault<System.Int64>();
            }
           
            if (CountryCodeID != 0)
            {
                ddlCountry.SelectedValue = Convert.ToString(CountryCodeID);
                DataSet ds = EnrollmentDAL.GetStateCodeList(Convert.ToInt64(CountryCodeID));
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    BindDropDown(ddlState, ds.Tables[0], "StateCodeId", "StateCodeDesc");
                }
                else
                {
                    reqStateProvince.Visible = false;
                }
            }
        }

        public string AddValidateType()
        {
            string result = "error";
            ddlAddressType.CssClass += " ValidationError";
            return result;

        }

        public string RemoveValidateType()
        {
            string result = "error";
            ddlAddressType.CssClass = ddlAddressType.CssClass.Replace("ValidationError", "");
            return result;

        }

        public string Validate()
        {
            var _out = string.Empty;
            try
            {
                var enroll = (EnrollNewPlayer)this.Page;
                bool AddressRequired = enroll.EnrollmentTypeFields.EnrollmentTypeFieldList.FirstOrDefault(x => x.FieldName == "Address").IsRequired;
                var sb = new StringBuilder();
                var lbl = new Label();

                if (AddressRequired)
                {
                    if (FormValidator.IsDropdownSelected(ddlAddressType, lbl, "Address Type"))
                    {
                        sb.Append($",Address Type");
                        ddlAddressType.CssClass += $" {Validation_Error}";
                    }
                    else
                    {
                        sb.Append(string.Format("{0}", string.Empty));
                        ddlAddressType.CssClass = ddlAddressType.CssClass.Replace(Validation_Error, "");
                    }

                    if (FormValidator.IsRequired(txtAddressLine1, lbl, "Address Line1"))
                    {
                        sb.Append($",Address Line1");
                        txtAddressLine1.CssClass += $" {Validation_Error}";
                    }
                    else
                    {
                        sb.Append(string.Format("{0}", string.Empty));
                        txtAddressLine1.CssClass = txtAddressLine1.CssClass.Replace(Validation_Error, "");
                    }

                    if (FormValidator.IsRequired(txtCity, lbl, "City"))
                    {
                        sb.Append(string.Format("{0}", ",City"));
                        txtCity.CssClass += $" {Validation_Error}";
                    }
                    else
                    {
                        sb.Append(string.Format("{0}", string.Empty));
                        txtCity.CssClass = txtCity.CssClass.Replace(Validation_Error, "");
                    }

                    if (FormValidator.IsDropdownSelected(ddlState, lbl, "State / Province") && reqStateProvince.Visible)
                    {
                        sb.Append(string.Format("{0}", ",State / Province"));
                        ddlState.CssClass += $" {Validation_Error}";
                    }
                    else
                    {
                        sb.Append(string.Format("{0}", string.Empty));
                        ddlState.CssClass = ddlState.CssClass.Replace(Validation_Error, "");
                    }

                    if (FormValidator.IsDropdownSelected(ddlCountry, lbl, "Country"))
                    {
                        sb.Append(string.Format("{0}", ",Country"));
                        ddlCountry.CssClass += $" {Validation_Error}";
                    }
                    else
                    {
                        sb.Append(string.Format("{0}", string.Empty));
                        ddlCountry.CssClass = ddlCountry.CssClass.Replace(Validation_Error, "");
                    }
                }
                else
                {
                    sb.Append(string.Format("{0}", string.Empty));
                }


                // PO Box 
                #region PO BOX
                DataSet ds = (DataSet)ViewState["AddressType"];
                var rowCol = ds.Tables[0].AsEnumerable();

                var AddressMasterTypeId = (from r in rowCol
                                           where r.Field<System.Int64>("AddressTypeID") == Convert.ToInt64(ddlAddressType.SelectedValue)
                                           select r.Field<System.Int64>("AddressTypeMasterID")).FirstOrDefault<System.Int64>();

                string[] PoBoxMasterId = enroll.OtherCriterias.POBox.Split(',');
                string PoBox = Array.Find(PoBoxMasterId, x => x == Convert.ToString(AddressMasterTypeId));
                string spattern = @"\bbox(?:\b$|([\s|\-]+)?[0-9]+)|(p[\-\.\s]*o[\-\.\s]*|(post office|post)\s)b(\.|ox|in)?\b|(^p[\.]?(o|b)[\.]?$)";
                if (!string.IsNullOrEmpty(PoBox) && enroll.OtherCriterias.DisablePOBoxFor)
                {
                    if (!string.IsNullOrEmpty(txtAddressLine1.Text))
                    {
                        Match match = Regex.Match(txtAddressLine1.Text, spattern, RegexOptions.IgnoreCase);
                        if (match.Success)
                        {
                            sb.Append(",Address Line1 PO Box not allowed");
                            txtAddressLine1.CssClass += $" {Validation_Error}";
                        }
                    }
                    if (!string.IsNullOrEmpty(txtAddressLine2.Text))
                    {
                        Match match = Regex.Match(txtAddressLine2.Text, spattern, RegexOptions.IgnoreCase);
                        if (match.Success)
                        {
                            sb.Append(",Address Line2 PO Box not allowed");
                            txtAddressLine2.CssClass += $" {Validation_Error}";
                        }
                    }
                }

                #endregion
                // --------------Summary:-----------------
                // Earlier there was no proper ZIP/Postal Code validation.
                // System only checked the length (9 characters) and split the ZIP,
                // otherwise it saved whatever value was entered into the database.
                // Now, for US and Canada only, proper ZIP/Postal Code format validation is added so that only correct and valid ZIP codes are saved.
                // Separate validation rules are used for US and Canada to ensure correct format.
                // Because of this, the old generic alphanumeric validation is skipped for these two countries.
                // For all other countries, the behavior remains the same with no impact.

                string country = ddlCountry.SelectedItem.ToString().ToLower();
                if (AddressRequired)
                {
                    if (!FormValidator.IsRequired(txtZipPostalCode, lbl, "Zip / Postal Code"))
                    {
                        // ---------- UNITED STATES ----------
                        if (country.ToLower() != UnitedStates && country.ToLower() != Canada)
                        {
                            bool result = FormValidator.IsAlphaNumeric(txtZipPostalCode, lbl, "Zip / Postal Code");
                            if (result)
                            {
                                sb.Append(",Zip / Postal Code");
                                txtZipPostalCode.CssClass += $" {Validation_Error}";
                            }
                            else
                            {
                                sb.Append(string.Format("{0}", string.Empty));
                                txtZipPostalCode.CssClass = txtZipPostalCode.CssClass.Replace(Validation_Error, "");
                            }
                        }
                        else
                        {
                            if (!chkBad.Checked)
                            {
                                string zipError;
                                if (!IsValidZipByCountry(out zipError))
                                {
                                    sb.Append("," + zipError);
                                    txtZipPostalCode.CssClass += $" {Validation_Error}";
                                    txtZipPlusFour.CssClass += $" {Validation_Error}";
                                }
                                else
                                {
                                    sb.Append(string.Format("{0}", string.Empty));
                                    txtZipPostalCode.CssClass = txtZipPostalCode.CssClass.Replace(Validation_Error, "");
                                    txtZipPlusFour.CssClass = txtZipPlusFour.CssClass.Replace(Validation_Error, "");
                                }

                            }
                        }
                    }
                    else
                    {
                        sb.Append(",Zip / Postal Code");
                        txtZipPostalCode.CssClass += $" {Validation_Error}";
                    }
                }
                else
                {
                    if(country.ToLower() == UnitedStates || country.ToLower() == Canada)
                    {
                        if(string.IsNullOrEmpty(txtZipPostalCode.Text) && !string.IsNullOrEmpty(txtZipPlusFour.Text))
                        {
                            sb.Append("," + $"Invalid Zip Code for {ddlCountry.SelectedItem.Text}");
                            txtZipPostalCode.CssClass += $" {Validation_Error}";
                            txtZipPlusFour.CssClass += $" {Validation_Error}";
                        }
                        else if (!string.IsNullOrEmpty(txtZipPostalCode.Text))
                        {
                            sb.Append(string.Format("{0}", string.Empty));
                            txtZipPostalCode.CssClass = txtZipPostalCode.CssClass.Replace(Validation_Error, "");
                            txtZipPlusFour.CssClass = txtZipPlusFour.CssClass.Replace(Validation_Error, "");
                            if (!chkBad.Checked)
                            {
                                string zipError;
                                if (!IsValidZipByCountry(out zipError))
                                {
                                    sb.Append("," + zipError);
                                    txtZipPostalCode.CssClass += $" {Validation_Error}";
                                    txtZipPlusFour.CssClass += $" {Validation_Error}";
                                }
                                else
                                {
                                    sb.Append(string.Format("{0}", string.Empty));
                                    txtZipPostalCode.CssClass = txtZipPostalCode.CssClass.Replace(Validation_Error, "");
                                    txtZipPlusFour.CssClass = txtZipPlusFour.CssClass.Replace(Validation_Error, "");
                                }

                            }
                        }
                    }
                }

                if (chkTemporaryAddress.Checked)
                {
                    // sb.Append(string.Format("{0}", AddressRequired == true ? (FormValidator.IsRequired(txtFromDate, lbl, "From Date") ? ",From Date" : (FormValidator.IsValidDateTime(txtFromDate.Text, lbl, "From Date") ? ",From Date" : string.Empty)) : string.Empty));
                    // sb.Append(string.Format("{0}", AddressRequired == true ? (FormValidator.IsRequired(txtToDate, lbl, "To Date") ? ",To Date" : (FormValidator.IsValidDateTime(txtToDate.Text, lbl, "To Date") ? ",To Date" : string.Empty)) : string.Empty));
                    //if (AddressRequired)
                    //{
                    if (FormValidator.IsRequired(txtFromDate, lbl, "From Date"))
                    {
                        sb.Append(string.Format("{0}", ",From Date"));
                        txtFromDate.CssClass += $" {Validation_Error}";
                    }
                    else
                    {
                        if (FormValidator.IsValidDateTime(txtFromDate.Text, lbl, "From Date"))
                        {
                            sb.Append(string.Format("{0}", ",From Date"));
                            txtFromDate.CssClass += $" {Validation_Error}";
                        }
                        else
                        {
                            sb.Append(string.Format("{0}", string.Empty));
                            txtFromDate.CssClass = txtFromDate.CssClass.Replace(Validation_Error, "");
                        }
                    }

                    if (FormValidator.IsRequired(txtToDate, lbl, "To Date"))
                    {
                        sb.Append(string.Format("{0}", ",To Date"));
                        txtToDate.CssClass += $" {Validation_Error}";
                    }
                    else
                    {
                        if (FormValidator.IsValidDateTime(txtToDate.Text, lbl, "To Date"))
                        {
                            sb.Append(string.Format("{0}", ",To Date"));
                            txtToDate.CssClass += $" {Validation_Error}";
                        }
                        else
                        {
                            sb.Append(string.Format("{0}", string.Empty));
                            txtToDate.CssClass = txtToDate.CssClass.Replace(Validation_Error, "");
                        }
                    }
                }
                else
                {
                    sb.Append(string.Format("{0}", string.Empty));
                }
                // }

                if (chkBad.Checked && (Prefered.Checked || OptIn.Checked))
                {
                    sb.Append(string.Format("{0}", Resource.BAD_STATUS_CANNOT_BE_SELECTED));
                    chkBad.CssClass += $" {Validation_Error}";
                }

                if (enroll.OtherCriterias.EnableTempAddress == true && FormValidator.IsRequired(txtFromDate, lbl, "From Date") == false && FormValidator.IsValidDateTime(txtFromDate.Text, lbl, "From Date") == false && FormValidator.IsRequired(txtToDate, lbl, "To Date") == false && FormValidator.IsValidDateTime(txtToDate.Text, lbl, "To Date") == false)
                {
                    if (chkTemporaryAddress.Checked)
                    {
                        if (Convert.ToDateTime(txtFromDate.Text) < Convert.ToDateTime(DateTime.Now.ToShortDateString()))
                        {
                            sb.Append(" Start date should not be less than current date ");
                            txtFromDate.CssClass += $" {Validation_Error}";
                        }
                        else if (Convert.ToDateTime(txtToDate.Text) < Convert.ToDateTime(DateTime.Now.ToShortDateString()))
                        {
                            sb.Append(" End date should not be less than current date ");
                            txtToDate.CssClass += $" {Validation_Error}";
                        }
                        else if (!FormValidator.ValidToFromDateValidate(txtToDate.Text, txtFromDate.Text, lbl, " To Date"))
                        {
                            sb.Append(string.Format("{0}", "," + lbl.Text + " then From Date "));
                            txtToDate.CssClass += $" {Validation_Error}";
                        }
                        else
                        {
                            sb.Append(string.Format("{0}", string.Empty));
                            txtToDate.CssClass = txtToDate.CssClass.Replace(Validation_Error, "");
                            txtFromDate.CssClass = txtToDate.CssClass.Replace(Validation_Error, "");
                        }
                    }
                    else
                    {
                        sb.Append(string.Format("{0}", string.Empty));
                    }
                    // sb.Append(string.Format("{0}", AddressRequired == true ? (FormValidator.ValidToFromDateValidate(txtToDate.Text, txtFromDate.Text, lbl, "From Date") ? "," + lbl.Text + "then To Date" : string.Empty) : string.Empty));
                }
                _out = sb.ToString();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
            return (_out.Length > 1 ? _out : string.Empty);
        }
        private bool IsValidZipByCountry(out string errorMsg)
        {
            errorMsg = string.Empty;

            string zip = txtZipPostalCode.Text.Trim();
            string zipPlus = txtZipPlusFour.Text.Trim();
            string country = ddlCountry.SelectedItem.ToString().ToLower();

            // ---------- UNITED STATES ----------
            if (country.ToLower() == UnitedStates)
            {
                // 5 digit only
                if (zip.Length == 5 && string.IsNullOrEmpty(zipPlus))
                {
                    if (Regex.IsMatch(zip, UnitedStatesRegex))
                        return true;
                }

                // 9 digit combined
                if (zip.Length == 9 && string.IsNullOrEmpty(zipPlus))
                {
                    if (Regex.IsMatch(zip, UnitedStatesRegex))
                        return true;
                }

                // 5 + 4 split
                if (zip.Length == 5 && zipPlus.Length == 4)
                {
                    if (Regex.IsMatch(zip + zipPlus, UnitedStatesRegex))
                        return true;
                }


                errorMsg = $"Invalid Zip Code for {ddlCountry.SelectedItem.Text}";
                return false;
            }

            // ---------- CANADA ----------
            if (country.ToLower() == Canada)
            {
                // 3 + 3 split
                if (zip.Length == 3 && zipPlus.Length == 3)
                {
                    if (Regex.IsMatch((zip + zipPlus).ToUpper(), CanadaRegex))
                        return true;
                }

                // 6 digit combined
                if (zip.Length == 6 && string.IsNullOrEmpty(zipPlus))
                {
                    if (Regex.IsMatch(zip.ToUpper(), CanadaRegex))
                        return true;
                }

                errorMsg = $"Invalid Zip Code for {ddlCountry.SelectedItem.Text}";
                return false;
            }

            // No rule → valid
            return true;
        }


        private void BindDropDown(DropDownList drpObject, object dataBinder, string value, string text, string customSelectText = "-- Select --")
        {
            try
            {
                drpObject.DataSource = dataBinder;
                drpObject.DataTextField = text;
                drpObject.DataValueField = value;
                drpObject.DataBind();
                var li = new ListItem { Text = customSelectText, Value = "-1" };
                drpObject.Items.Insert(0, li);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        public void BindAddress(PlayerAddress objAddress)
        {
            try
            {
                hdnId.Value = Convert.ToString(objAddress.ID);
                chkOptIn.Checked = objAddress.OptIn;
                rbtPerferred.Checked = Convert.ToBoolean(objAddress.Preferred);
                ddlAddressType.SelectedValue = objAddress.AddressTypeID.ToString();
                txtAddressLine1.Text = objAddress.Address1;
                txtAddressLine2.Text = objAddress.Address2;
                txtCity.Text = objAddress.City;
                txtZipPostalCode.Text = objAddress.ZipCode;
                txtZipPlusFour.Text = objAddress.ZipPlusFour;
                hdnContactVerificationId.Value = objAddress.ContactVerificationStatusId.ToString();

                if (StaticGlobalInfo.objConfigInfo.ENABLECONTACTVERIFICATION)
                {
                    SetContactVerificationIconAddress();
                }

                DataSet ds = EnrollmentDAL.GetCountryCodeList(null, objAddress.CountryCodeID);
                ddlCountry.Items.Clear();
                ddlCountry.SelectedIndex = -1;
                ddlCountry.SelectedValue = null;
                ddlCountry.ClearSelection();
                BindDropDown(ddlCountry, ds.Tables[0], "CountryCodeID", "CountryName");

                ddlCountry.SelectedValue = objAddress.CountryCodeID.ToString();

                ds = EnrollmentDAL.GetStateCodeList(Convert.ToInt64(ddlCountry.SelectedValue));
                BindDropDown(ddlState, ds.Tables[0], "StateCodeId", "StateCodeDesc");

                if (ds.Tables[0].Rows.Count == 0)
                {
                    reqStateProvince.Visible = false;
                }
                ddlState.SelectedValue = objAddress.StateCodeID.ToString();
                hdnState.Value = objAddress.StateCodeID.ToString();
                //txtZipPostalCode.Text = objAddress.ZipCode;

                if (!string.IsNullOrEmpty(Convert.ToString(objAddress.TempAddressStartDateTime)) && !string.IsNullOrEmpty(Convert.ToString(objAddress.TempAddressEndDateTime)))
                {
                    if (objAddress.TempAddressStartDateTime != DateTime.MinValue)
                    {

                        txtFromDate.Text = Convert.ToDateTime(objAddress.TempAddressStartDateTime).ToShortDateString();
                        txtToDate.Text = Convert.ToDateTime(objAddress.TempAddressEndDateTime).ToShortDateString();
                        txtToDate.Enabled = txtFromDate.Enabled = chkTemporaryAddress.Checked = objAddress.IsTempAddress = true;
                        //img1.Disabled = img2.Disabled = false;
                    }
                }
                chkBad.Checked = objAddress.Bad;
                chkBad.Visible = true;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private void SetConatactVerificationOnPostbackBind()
        {
            if (StaticGlobalInfo.objConfigInfo.ENABLECONTACTVERIFICATION)
            {
                var enroll = (EnrollNewPlayer)this.Page;
                string ControlId = ID.Replace("ucPlayerAddress", string.Empty).Replace('_', '-');
                KeyValuePair<Guid, long> playerAddressId = enroll.AddressIds.Where(x => x.Key.ToString().Equals(ControlId)).FirstOrDefault();
                var playerAddress = enroll.PlayerAddressesViewState.Where(x => x.ID == playerAddressId.Value).FirstOrDefault();
                if (playerAddress != null)
                {
                    hdnContactVerificationId.Value = playerAddress.ContactVerificationStatusId.ToString();
                }

                SetContactVerificationIconAddress();
            }
        }


        private void SetContactVerificationIconAddress()
        {
            try
            {
                ContactVerificationStatusDAL contactVerificationStatusDAL = new ContactVerificationStatusDAL();
                List<ContactVerificationStatus> contactVerificationStatuses = contactVerificationStatusDAL.GetAllContactVerificationStatus();
                var status = contactVerificationStatuses.Where(x => x.Id == Convert.ToByte(hdnContactVerificationId.Value))?.FirstOrDefault();

                if (status != null)
                {
                    ContactStatusButton.Visible = true;
                    ContactStatusLbl.Visible = true;
                    switch (status.Id)
                    {
                        case (byte)ContactVerificationStatusEnum.VERIFIED:
                            ContactStatusButton.ImageUrl = ContactVerificationConstant.VerifiedIconPath;
                            ContactStatusLbl.Text = status.StatusDesc;
                            ContactStatusButton.ToolTip = ContactStatusLbl.ToolTip = ContactVerificationConstant.VerifedToolTip;
                            ContactStatusLbl.ForeColor = System.Drawing.Color.Green;
                            break;

                        default:
                            ContactStatusButton.ImageUrl = ContactVerificationConstant.UnVerifiedIconPath;
                            status = contactVerificationStatuses.Where(x => x.Id == Convert.ToByte(ContactVerificationStatusEnum.NOTVERIFIED)).FirstOrDefault();
                            ContactStatusLbl.Text = status != null ? status.StatusDesc : ContactVerificationConstant.NotVerifed;
                            ContactStatusButton.ToolTip = ContactStatusLbl.ToolTip = ContactVerificationConstant.UnVerifiedToolTip;
                            ContactStatusLbl.ForeColor = System.Drawing.ColorTranslator.FromHtml("#dc3545");
                            break;
                    }
                }
                else
                {
                    ContactStatusButton.Visible = false;
                    ContactStatusLbl.Visible = false;
                }
            }
            catch (Exception ex)
            {
                ContactStatusButton.Visible = false;
                ContactStatusLbl.Visible = false;
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        public bool IsAddressChanged(PlayerAddress objAddress)
        {
            bool isChanged = false;
            try
            {
                if (objAddress != null && (objAddress.Address1.Trim() != txtAddressLine1.Text.Trim()
                        || objAddress.Address2.Trim() != txtAddressLine2.Text.Trim()
                        || objAddress.City.Trim() != txtCity.Text.Trim()
                        || objAddress.CountryCodeID != Convert.ToInt32(ddlCountry.SelectedValue)
                        || objAddress.StateCodeID != Convert.ToInt32(ddlState.SelectedValue)
                        || objAddress.ZipCode.Trim() != txtZipPostalCode.Text.Trim()
                        || objAddress.ZipPlusFour != txtZipPlusFour.Text.Trim()))
                {
                    isChanged = true;
                    hdnContactVerificationId.Value = Convert.ToByte(ContactVerificationStatusEnum.NOTVERIFIED).ToString();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
            return isChanged;
        }

        private byte GetContactVerificationStatusId()
        {
            byte ContactVerificationStatusId = (int)ContactVerificationStatusEnum.NOTVERIFIED;
            if (!string.IsNullOrEmpty(hdnContactVerificationId.Value))
            {
                ContactVerificationStatusId = Convert.ToByte(hdnContactVerificationId.Value);
            }
            return ContactVerificationStatusId;
        }

        public long Save(long playerId)
        {
            long result = 0;
            try
            {
                var playerAddress = new PlayerAddress
                {
                    PlayerId = playerId,
                    AddressTypeID = Convert.ToInt32(ddlAddressType.SelectedValue),
                    Address1 = Convert.ToString(txtAddressLine1.Text),
                    Address2 = Convert.ToString(txtAddressLine2.Text),
                    City = Convert.ToString(txtCity.Text),
                    StateCodeID = (ddlState.SelectedValue != "" ? Convert.ToInt64(ddlState.SelectedValue) : 0),
                    ZipCode = Convert.ToString(txtZipPostalCode.Text),
                    ZipPlusFour = Convert.ToString(txtZipPlusFour.Text),
                    CountryCodeID = Convert.ToInt32(ddlCountry.SelectedValue),
                    ContactVerificationStatusId = GetContactVerificationStatusId(),
                    Active = true,
                    Primary = true
                };

                playerAddress.authorizerID = Session[SECONDARY_AUTH_CONFIG_CODE] != null ? Session[SECONDARY_AUTH_CONFIG_CODE].ToString() : _objSessionInfo.LoginName;

                if (chkOptIn.Visible && rbtPerferred.Visible)
                {
                    playerAddress.Preferred = rbtPerferred.Checked;
                    playerAddress.OptIn = chkOptIn.Checked;
                }

                if (chkTemporaryAddress.Checked && !string.IsNullOrEmpty(txtFromDate.Text) && !string.IsNullOrEmpty(txtToDate.Text))
                {
                    playerAddress.IsTempAddress = chkTemporaryAddress.Checked;
                    playerAddress.TempAddressStartDateTime = Convert.ToDateTime(txtFromDate.Text);
                    playerAddress.TempAddressEndDateTime = Convert.ToDateTime(txtToDate.Text);
                }
                if (!string.IsNullOrEmpty(hdnId.Value))
                {
                    playerAddress.Bad = chkBad.Checked;
                    playerAddress.PlayerId = playerId;
                    playerAddress.UpdatedBy = _objSessionInfo.LoginName;
                    playerAddress.UpdatedDate = DateTime.Now;
                    playerAddress.ID = Convert.ToInt64(hdnId.Value);
                    playerAddress.sourcePropertyID = Session[GlobalConstants.DEFAULTPROP] != null ? Convert.ToInt64(Session[GlobalConstants.DEFAULTPROP]) : (long?)null;
                    playerAddress.userId = _objSessionInfo.LoginName;

                    result = EnrollmentDAL.UpdateAddress(playerAddress);
                    if (rbtPerferred.Checked)
                    {
                        var enroll = (EnrollNewPlayer)this.Page;
                        enroll.AddressId = result;
                    }
                }
                else
                {
                    playerAddress.CreatedBy = _objSessionInfo.LoginName;
                    playerAddress.CreatedDate = DateTime.Now;
                    playerAddress.sourcePropertyID = Session[GlobalConstants.DEFAULTPROP] != null ? Convert.ToInt64(Session[GlobalConstants.DEFAULTPROP]) : (long?)null;
                    playerAddress.userId = _objSessionInfo.LoginName;

                    if (Convert.ToInt64(ddlAddressType.SelectedValue) > 0 && !string.IsNullOrEmpty(txtAddressLine1.Text))
                    {
                        result = EnrollmentDAL.InsertAddress(playerAddress);
                        if (rbtPerferred.Checked)
                        {
                            var enroll = (EnrollNewPlayer)this.Page;
                            enroll.AddressId = result;
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
            return result;
        }

        protected void ddlCountry_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                DataSet ds;

                Session[ClientID] = ddlCountry.SelectedValue.ToString();
                ds = EnrollmentDAL.GetStateCodeList(Convert.ToInt64(ddlCountry.SelectedValue));
                if (ds != null && ds.Tables.Count > 0)
                {
                                        BindDropDown(ddlState, ds.Tables[0], "StateCodeId", "StateCodeDesc");
                    if (!string.IsNullOrEmpty(hdnState.Value))
                    {
                        if (ddlState.Items.FindByValue(hdnState.Value) != null)
                            ddlState.SelectedValue = hdnState.Value;
                    }
                    if (ds.Tables[0].Rows.Count == 0)
                    {
                        reqStateProvince.Visible = false;
                    }
                }
                ddlCountry.Focus();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private void PlayerAddressFieldVisiblity()
        {
            try
            {
                var enroll = (EnrollNewPlayer)this.Page;
                // Visiblity Permission
                bool AddressVisible = !enroll.EnrollmentTypeFields.EnrollmentTypeFieldList.FirstOrDefault(x => x.FieldName == "Address").IsNotVisible;
                bool AddressRequired = enroll.EnrollmentTypeFields.EnrollmentTypeFieldList.FirstOrDefault(x => x.FieldName == "Address").IsRequired;
                dvAddressType.Visible = dvAddressLine1.Visible = dvAddressLine2.Visible = dvCity.Visible = dvStateProvince.Visible = dvZip.Visible = dvCountry.Visible = dvDate.Visible = dvOptInPerferred.Visible = AddressVisible;
                // Required Message Validation
                reqAddressType.Visible = reqAddressLine1.Visible = reqCity.Visible = reqStateProvince.Visible = reqZipPostalCode.Visible = reqCountry.Visible = AddressRequired;

                chkOptIn.Visible = rbtPerferred.Visible = enroll.OtherCriterias.EnableContactPreference;
                dvChkTemporaryAddress.Visible = dvDate.Visible = enroll.OtherCriterias.EnableTempAddress;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        public void ShowDelete(Guid controlId)
        {
            try
            {
                hdnControlId.Value = Convert.ToString(controlId);
                btnDelete.Visible = true;
                btnDelete.Attributes.Add("enabled", "true");
                if (Session["CrLtPermission"] != null
                    && Session["IsCreditOrLimited"] != null
                    && !Convert.ToBoolean(Session["CrLtPermission"])
                    && Convert.ToBoolean(Session["IsCreditOrLimited"]))
                {
                    btnDelete.Attributes.Add("disabled", "true");
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        public PlayerAddress GetAddress()
        {
            PlayerAddress objPlayerAddress = new PlayerAddress();
            try
            {
                objPlayerAddress.AddressTypeID = Convert.ToInt64(ddlAddressType.SelectedValue);
                objPlayerAddress.AddressType = ddlAddressType.SelectedItem.Text;
                objPlayerAddress.Address1 = txtAddressLine1.Text;
                objPlayerAddress.Address2 = txtAddressLine2.Text;
                objPlayerAddress.City = txtCity.Text;
                objPlayerAddress.StateCodeID = Convert.ToInt64(ddlState.SelectedValue);
                objPlayerAddress.State = Convert.ToInt64(ddlState.SelectedValue) != -1 ? ddlState.SelectedItem.Text : string.Empty;
                objPlayerAddress.CountryCodeID = Convert.ToInt64(ddlCountry.SelectedValue);
                objPlayerAddress.Country = Convert.ToInt64(ddlCountry.SelectedValue) != -1 ? ddlCountry.SelectedItem.Text : string.Empty;
                objPlayerAddress.ZipCode = Convert.ToString(txtZipPostalCode.Text);
                objPlayerAddress.ZipPlusFour = Convert.ToString(txtZipPlusFour.Text);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
            return objPlayerAddress;
        }

        public void ShowOptInPrefferd()
        {
            try
            {
                rbtPerferred.Checked = true;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        protected void ddlAddressType_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                var enroll = (EnrollNewPlayer)this.Page;
                DataSet ds = (DataSet)ViewState["AddressType"];
                var rowCol = ds.Tables[0].AsEnumerable();

                var AddressMasterTypeId = (from r in rowCol
                                           where r.Field<System.Int64>("AddressTypeID") == Convert.ToInt64(ddlAddressType.SelectedValue)
                                           select r.Field<System.Int64>("AddressTypeMasterID")).FirstOrDefault<System.Int64>();

                string[] PoBoxMasterId = enroll.OtherCriterias.POBox.Split(',');
                string PoBox = Array.Find(PoBoxMasterId, x => x == Convert.ToString(AddressMasterTypeId));
                if (!string.IsNullOrEmpty(PoBox) && enroll.OtherCriterias.DisablePOBoxFor)
                    lblPoBoxMsg.Text = $"The {ddlAddressType.SelectedItem.Text} address cannot be a PO Box";
                else
                    lblPoBoxMsg.Text = "";

                ddlAddressType.Focus();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
            finally
            {
                ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), "ScrollTo", "var needScroll = true;", true);
            }
        }

        private PlayerRestriction PlayerRestriction(long playerId, long propertyId, Restrictions restriction, bool overrideRestriction)
        {
            _exclusionManager = new ExclusionManager(GlobalConstants.LOYALTYCONNSTRING);
            PlayerRestriction playerRestricted = _exclusionManager.GetPlayerRestriction(propertyId, playerId, restriction, DateTime.Now, overrideRestriction);
            return playerRestricted;
        }

        protected void rbtPerferred_CheckedChanged(object sender, EventArgs e)
        {
            var enroll = (EnrollNewPlayer)this.Page;
            if (rbtPerferred.Checked)
            {
                if (enroll.DuplicateCriterias.IsCity && txtCity.Text == string.Empty
                    || enroll.DuplicateCriterias.IsState && ddlState.SelectedIndex == -1
                    || (!enroll.DuplicateCriterias.IsState && !enroll.DuplicateCriterias.IsCity)
                    || !enroll.OtherCriterias.EnableDuplicateCheck)
                {
                    return;
                }
                enroll.CheckDuplicateCriteria(false, txtCity.Text, ddlState.SelectedValue, "Preferred");
            }
        }

        public bool IsValidAddress()
        {
            return !DropDownType.SelectedValue.IsIn("-1")
                || !string.IsNullOrEmpty(AddressLine1.Text)
                || !string.IsNullOrEmpty(AddressLine2.Text)
                || !string.IsNullOrEmpty(City.Text)
                || !Country.SelectedValue.IsIn("-1")
                || !string.IsNullOrEmpty(ZipCode.Text)
                || !string.IsNullOrEmpty(ZipPlusFour.Text)
                || !string.IsNullOrEmpty(FromDate.Text)
                || !string.IsNullOrEmpty(ToDate.Text);
        }
    }
}
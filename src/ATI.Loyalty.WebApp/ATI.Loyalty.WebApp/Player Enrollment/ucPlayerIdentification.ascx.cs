using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using ATI.Loyalty.WebApp.Utitlity;
using ATI.Loyalty.WebApp.Business;
using System.Data;
using ATI.Loyalty.WebApp.Entity;
using BUSINESS.Manager;
using Entity;
using Infragistics.Web.UI.EditorControls;
using System.Web.UI.HtmlControls;
using System.Drawing;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.EnrollmentDefaultEnums;
using extensionInvoke = ATI.Loyalty.Common.Shared.Utilities.ExtensionInvoke;
using dBUtil = ATI.Loyalty.Common.Shared.Utilities.DBUtil;

namespace ATI.Loyalty.WebApp.Player_Enrollment
{
    public partial class ucPlayerIdentification : System.Web.UI.UserControl
    {
        private const string SECONDARY_AUTH_CONFIG_CODE = "SecondaryUserAuthorization";
        private const string IDENTIFICATION_TYPE = "IdentificationType";

        private SessionInfo _objSessionInfo = new SessionInfo();
        readonly EnrollmentConfigurationManager manager = new EnrollmentConfigurationManager();
        private Dictionary<long, long> IdentificationList = new Dictionary<long, long>();
        public TextBox Dob { get { return txtDOB; } }
        public TextBox ExpireDate { get { return txtExpireDate; } }
        //public WebMonthCalendar CalendarView { get { return CalendarViewmaster; } }
        //public WebMonthCalendar WebMonthCalendar { get { return WebMonthCalendar1; } }
        //public HtmlImage imgDob { get { return img1; } }
        //public HtmlImage imgExpire { get { return img2; } }
        public HiddenField HdnId { get { return hdnId; } }
        public DropDownList ddlType1 { get { return ddlType; } }
        public string gender { get { return ddlGender.SelectedValue; } }
        public bool IsPrimary { get { return chkPrimary.Checked; } }

        public DuplicateCriteria DuplicatePermission
        {
            get
            {
                return Session["DuplicatePermission"] as DuplicateCriteria;
            }
            set
            {
                Session["DuplicatePermission"] = value;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                _objSessionInfo = new SessionInfo();

                if (Session["UserSessionData"] != null)
                {
                    _objSessionInfo = (SessionInfo)Session["UserSessionData"];
                }
                if (DuplicatePermission == null)
                {
                    SetDuplicateCreteria();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "ucPlayerIdentification", ex.Message);
            }
        }

        private void SetDuplicateCreteria()
        {
            EnrollmentConfigurationManager manager = new EnrollmentConfigurationManager();
            DuplicatePermission = manager.GetDuplicateCriteria();
        }

        public void BindData(string controlId, bool hideBad, long propertyId = 0)
        {
            try
            {
                if (!Request.QueryString.AllKeys.Contains("Mode") || hideBad)
                    chkBad.Visible = false;
                var enroll = (EnrollNewPlayer)this.Page;
                propertyId = propertyId == 0 ? Convert.ToInt64(Session["DefaultProp"]) : propertyId;
                DataSet ds;
                ds = EnrollmentDAL.GetIdentificationTypeList(propertyId);
                if (ds != null && ds.Tables.Count > 0)
                {
                    foreach (DataRow row in ds.Tables[0].Rows)
                    {
                        IdentificationList.Add(Convert.ToInt64(row["IdentificationTypeID"]), Convert.ToInt64(row["IdentificationTypeMasterID"]));
                        if (Convert.ToBoolean(row["IsSSN"] == DBNull.Value ? false : row["IsSSN"]))
                            row.Delete();
                    }
                    ds.AcceptChanges();
                }
                // IdentificationType Required Lebel visiblity
                reqIdentificationType.Visible = enroll.EnrollmentTypeFields.EnrollmentTypeFieldList.FirstOrDefault(x => x.FieldName == "Identification").IsRequired;
                if (ds != null && ds.Tables.Count > 0)
                {
                    BindDropDown(ddlType, ds.Tables[0], "IdentificationTypeID", "IdentificationType");
                }

                ViewState[IDENTIFICATION_TYPE] = ds;

                ds = EnrollmentDAL.GetCountryCodeList(Convert.ToInt64(Session["DefaultProp"]), null);
                if (ds != null && ds.Tables.Count > 0)
                {
                    BindDropDown(ddlCountry, ds.Tables[0], "CountryCodeID", "CountryName");
                }

                ViewState[GlobalConstants.COUNTRY_TYPE] = ds;

                ds = EnrollmentDAL.GetStateCodeList(Convert.ToInt64(ddlCountry.SelectedValue));
                BindDropDown(ddlState, null, "StateCodeId", "StateCodeDesc");

                ds = EnrollmentDAL.GetNationalityList();
                BindDropDown(ddlNationality, ds.Tables[0], "NationalityID", "Name");

                var lstGender = new List<TypeInfo>();
                lstGender = EnrollmentDAL.GetGenderType();
                BindDropDown(ddlGender, lstGender, "TypeName", "TypeDesc");

                long IdentificationTypeMasterID = 0;
                if (IdentificationList.ContainsKey(Convert.ToInt64(ddlType.SelectedValue)))
                {
                    IdentificationTypeMasterID = IdentificationList[Convert.ToInt64(ddlType.SelectedValue)];
                }
                if (IdentificationTypeMasterID == 0)
                {
                    List<IdentificationTypeField> lstIdentificationFields = manager.GetIdentificationFields(IdentificationTypeMasterID);
                    if (lstIdentificationFields.Count > 0)
                    {
                        long tot = lstIdentificationFields.Where(c => c.FieldName == "Nationality").Count();
                        long totFilter = lstIdentificationFields.Where(c => c.FieldName == "Nationality" && c.IsNotVisible == true).Count();

                        if (tot == totFilter)
                        {
                            foreach (var FieldItems in lstIdentificationFields)
                            {
                                if (FieldItems.FieldName == "Nationality")
                                {
                                    if (FieldItems.IsNotVisible)
                                        NationalityFieldRow.Visible = !FieldItems.IsNotVisible;
                                }
                            }
                        }
                    }
                }
                if (Session["PlayerID"] == null)
                {
                    BindDefaultIdentificationType();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindData", "ucPlayerIdentification", ex.Message);
            }
        }

        public void BindDefaultIdentificationType()
        {
            try
            {
                var enroll = (EnrollNewPlayer)this.Page;

                foreach (var enrollmentDefault in enroll.EnrollmentDefaultList)
                {
                    switch (extensionInvoke.StringParseToEnum(enrollmentDefault.EnrollmentDefaultKey, EnrollmentDefaultEnums.None))
                    {
                        case EnrollmentDefaultEnums.IdentificationType:
                            if (enrollmentDefault.Active)
                            {
                                DataSet identificationTypeDSet = (DataSet)ViewState[IDENTIFICATION_TYPE];
                                if (dBUtil.HasData(identificationTypeDSet))
                                {
                                    var rowCol = identificationTypeDSet.Tables[0].AsEnumerable();
                                    var SelectedValue = (from r in rowCol
                                                         where r.Field<Int64>(GlobalConstants.IDENTIFICATION_MASTER_TYPE_ID) == enrollmentDefault.EnrollmentDefaultValue
                                                         select r).FirstOrDefault();
                                    if (SelectedValue != null)
                                    {
                                        ddlType.SelectedValue = dBUtil.Parse<Int64>(SelectedValue[GlobalConstants.IDENTIFICATION_TYPE_ID]).ToString();
                                        ddlType_SelectedIndexChanged(null, null);
                                    }
                                }
                            }
                            break;
                        case EnrollmentDefaultEnums.CountryType:
                            if (enrollmentDefault.Active)
                            {
                                DataSet countryCodeDSet = (DataSet)ViewState[GlobalConstants.COUNTRY_TYPE];
                                if (dBUtil.HasData(countryCodeDSet))
                                {
                                    var rowCol = countryCodeDSet.Tables[0].AsEnumerable();
                                    var SelectedValue = (from r in rowCol
                                                         where r.Field<Int64>(GlobalConstants.COUNTRY_CODE_MASTER_ID) == enrollmentDefault.EnrollmentDefaultValue
                                                         select r).FirstOrDefault();
                                    if (SelectedValue != null)
                                    {
                                        ddlCountry.SelectedValue = dBUtil.Parse<Int64>(SelectedValue[GlobalConstants.COUNTRY_CODE_ID]).ToString();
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
                LoggingManager.WriteError(ex);
            }
        }


        #region " Validate() "

        public int GetDifferenceInYears(DateTime startDate, DateTime endDate)
        {
            //Excel documentation says "COMPLETE calendar years in between dates"
            int years = endDate.Year - startDate.Year;

            if (startDate.Month == endDate.Month &&// if the start month and the end month are the same
                endDate.Day < startDate.Day)// BUT the end day is less than the start day
            {
                years--;
            }
            else if (endDate.Month < startDate.Month)// if the end month is less than the start month
            {
                years--;
            }

            return years;
        }
        public void AddValidateDOB()
        {
            txtDOB.CssClass += " ValidationError";
        }

        public void RemoveValidateDOB()
        {
            txtDOB.CssClass = txtDOB.CssClass.Replace("ValidationError", "");
        }

        public void AddValidateGender()
        {
            ddlGender.CssClass += " ValidationError";
        }

        public void RemoveValidateGender()
        {
            ddlGender.CssClass = ddlGender.CssClass.Replace("ValidationError", "");
        }
        public string AddValidateType()
        {
            string result = "error";
            ddlType.CssClass += " ValidationError";
            return result;

        }
        public string RemoveValidateType()
        {
            string result = "error";
            ddlType.CssClass = ddlType.CssClass.Replace("ValidationError", "");
            return result;

        }
        public string Validate()
        {
            lblIdExpireMsg.Text = string.Empty;
            var _out = string.Empty;
            try
            {
                var lbl = new Label();
                var sb = new StringBuilder();
                bool IDNumberIsRequired = false;
                bool DOBIsRequired = false;
                bool ExpiredateIsRequired = false;
                bool CountryIsRequired = false;
                bool StateIsRequired = false;
                bool NationalityIsRequired = false;
                bool GenderIsRequired = false;

                var enroll = (EnrollNewPlayer)this.Page;
                int MinimumAge;
                // Assign Required field value
                long IdentificationTypeMasterID = 0;
                List<IdentificationTypeField> lstIdentificationFieldsIsRequired = new List<IdentificationTypeField>();
                if (IdentificationList.ContainsKey(Convert.ToInt64(ddlType.SelectedValue)))
                {
                    IdentificationTypeMasterID = IdentificationList[Convert.ToInt64(ddlType.SelectedValue)];
                }
                if (IdentificationTypeMasterID > 0)
                {
                    lstIdentificationFieldsIsRequired = manager.GetIdentificationFields(IdentificationTypeMasterID);
                }
                if (lstIdentificationFieldsIsRequired.Count > 0)
                {
                    foreach (var FieldItems in lstIdentificationFieldsIsRequired)
                    {
                        if (FieldItems.FieldName == "ID Number")
                            IDNumberIsRequired = FieldItems.IsRequired;
                        else if (FieldItems.FieldName == "Date of Birth")
                            DOBIsRequired = FieldItems.IsRequired;
                        else if (FieldItems.FieldName == "Expiration Date")
                            ExpiredateIsRequired = FieldItems.IsRequired;
                        else if (FieldItems.FieldName == "Country")
                            CountryIsRequired = FieldItems.IsRequired;
                        else if (FieldItems.FieldName == "State")
                            StateIsRequired = FieldItems.IsRequired;
                        else if (FieldItems.FieldName == "Nationality")
                            NationalityIsRequired = FieldItems.IsRequired;
                        else if (FieldItems.FieldName == "Gender")
                            GenderIsRequired = FieldItems.IsRequired;

                    }
                }
                //}
                // set minimum age according to other config
                if (enroll.OtherCriterias.ExceptionCount > 0)
                {
                    if (enroll.OtherCriterias.enrollmentException != null && enroll.OtherCriterias.enrollmentException.Any(x => x.PropertyID == Convert.ToInt64(Session["DefaultProp"])))
                    {
                        MinimumAge = enroll.OtherCriterias.enrollmentException.FirstOrDefault(x => x.PropertyID == Convert.ToInt64(Session["DefaultProp"])).Age;
                    }
                    else
                        MinimumAge = enroll.OtherCriterias.MinEnrollmentAge;
                }
                else
                    MinimumAge = enroll.OtherCriterias.MinEnrollmentAge;

                // set age from txtDOB
                int age = 0;
                if (!FormValidator.IsValidDateTime(txtDOB, "Birth Date", lbl))
                {
                    age = GetDifferenceInYears(Convert.ToDateTime(txtDOB.Text), DateTime.Now);
                    //age = DateTime.Now.Year - Convert.ToDateTime(txtDOB.Text).Year - (DateTime.Now.DayOfYear < Convert.ToDateTime(txtDOB.Text).DayOfYear ? 1 : 0);
                }

                // validate Identification Type according to EnrollmentType config
                if (enroll.EnrollmentTypeFields.EnrollmentTypeFieldList.FirstOrDefault(x => x.FieldName == "Identification").IsRequired)
                {
                    if (FormValidator.IsDropdownSelected(ddlType, lbl, "Identification Type"))
                    {
                        sb.Append(string.Format("{0}", ",Identification Type"));
                        ddlType.CssClass += " ValidationError";
                    }
                    else
                    {
                        sb.Append(string.Format("{0}", string.Empty));
                        ddlType.CssClass = ddlType.CssClass.Replace("ValidationError", "");
                    }
                    // sb.Append(string.Format("{0}", FormValidator.IsDropdownSelected(ddlType, lbl, "Identification Type") ? ",Identification Type" : string.Empty));               
                }
                else
                {
                    sb.Append(string.Format("{0}", string.Empty));
                }

                //  sb.Append(string.Format("{0}", IDNumberIsRequired == true ? (FormValidator.IsRequired(txtID, lbl, "Identification ID") ? ",Identification ID" : string.Empty) : string.Empty));

                if (IDNumberIsRequired)
                {
                    if (FormValidator.IsRequired(txtID, lbl, "Identification ID"))
                    {
                        sb.Append(string.Format("{0}", ",Identification ID"));
                        txtID.CssClass += " ValidationError";
                    }
                    else
                    {
                        sb.Append(string.Format("{0}", string.Empty));
                        txtID.CssClass = txtID.CssClass.Replace("ValidationError", "");
                    }
                }
                else
                {
                    sb.Append(string.Format("{0}", string.Empty));
                }

                if (DOBIsRequired)
                {
                    if (FormValidator.IsRequired(txtDOB, lbl, "Identification DOB"))
                    {
                        sb.Append(string.Format("{0}", ",Identification DOB"));
                        txtDOB.CssClass += " ValidationError";
                    }
                    else if (FormValidator.IsValidDateTime(txtDOB, "Identification DOB", lbl))
                    {
                        sb.Append(string.Format("{0}", ",Identification DOB"));
                        txtDOB.CssClass += " ValidationError";
                    }
                    else if (MinimumAge > age)
                    {
                        sb.Append(string.Format("{0}", ",Identification DOB is Under Age"));
                        txtDOB.CssClass += " ValidationError";
                    }
                    else
                    {
                        sb.Append(string.Format("{0}", string.Empty));
                        txtDOB.CssClass = txtDOB.CssClass.Replace("ValidationError", "");
                    }
                }
                else
                {
                    if (FormValidator.IsRequired(txtDOB, lbl, "Identification DOB"))
                    {
                        sb.Append(string.Format("{0}", string.Empty));
                        txtDOB.CssClass = txtDOB.CssClass.Replace("ValidationError", "");
                    }
                    else if (FormValidator.IsValidDateTime(txtDOB, "Identification DOB", lbl))
                    {
                        sb.Append(string.Format("{0}", ",Identification DOB"));
                        txtDOB.CssClass += " ValidationError";
                    }
                    else if (MinimumAge > age)
                    {
                        sb.Append(string.Format("{0}", ",Identification DOB is Under Age"));
                        txtDOB.CssClass += " ValidationError";
                    }
                    else
                    {
                        sb.Append(string.Format("{0}", string.Empty));
                        txtDOB.CssClass = txtDOB.CssClass.Replace("ValidationError", "");
                    }
                }

                if (ExpiredateIsRequired)
                {
                    if (FormValidator.IsRequired(txtExpireDate, lbl, "Identification Expire Date"))
                    {
                        sb.Append(string.Format("{0}", ",Identification Expire Date"));
                        txtExpireDate.CssClass += " ValidationError";
                    }
                    else if (FormValidator.IsValidDateTime(txtExpireDate, "Identification Expire Date", lbl))
                    {
                        sb.Append(string.Format("{0}", ",Identification Expire Date"));
                        txtExpireDate.CssClass += " ValidationError";
                    }
                    else if (Convert.ToDateTime(txtExpireDate.Text) < Convert.ToDateTime(DateTime.Now.Date))
                    {
                        sb.Append(string.Format("{0}", ",Identification Expire Date"));
                        txtExpireDate.CssClass += " ValidationError";
                        lblIdExpireMsg.Text = "ID Expired";
                    }
                    else
                    {
                        sb.Append(string.Format("{0}", string.Empty));
                        txtExpireDate.CssClass = txtExpireDate.CssClass.Replace("ValidationError", "");
                    }
                }
                else
                {
                    if (FormValidator.IsRequired(txtExpireDate, lbl, "Identification Expire Date"))
                    {
                        sb.Append(string.Format("{0}", string.Empty));
                        txtExpireDate.CssClass = txtExpireDate.CssClass.Replace("ValidationError", "");
                    }
                    else if (FormValidator.IsValidDateTime(txtExpireDate, "Identification Expire Date", lbl))
                    {
                        sb.Append(string.Format("{0}", ",Identification Expire Date"));
                        txtExpireDate.CssClass += " ValidationError";
                    }
                    else if (Convert.ToDateTime(txtExpireDate.Text) < Convert.ToDateTime(DateTime.Now.Date))
                    {
                        sb.Append(string.Format("{0}", ",Identification Expire Date"));
                        txtExpireDate.CssClass += " ValidationError";
                        lblIdExpireMsg.Text = "ID Expired";
                    }
                    else
                    {
                        sb.Append(string.Format("{0}", string.Empty));
                        txtExpireDate.CssClass = txtExpireDate.CssClass.Replace("ValidationError", "");
                    }
                }

                // sb.Append(string.Format("{0}", CountryIsRequired == true ? (FormValidator.IsDropdownSelected(ddlCountry, lbl, "Identification Country") ? ",Identification Country" : string.Empty) : string.Empty));

                if (CountryIsRequired)
                {
                    if (FormValidator.IsDropdownSelected(ddlCountry, lbl, "Identification Country"))
                    {
                        sb.Append(string.Format("{0}", ",Identification Country"));
                        ddlCountry.CssClass += " ValidationError";
                    }
                    else
                    {
                        sb.Append(string.Format("{0}", string.Empty));
                        ddlCountry.CssClass = ddlCountry.CssClass.Replace("ValidationError", "");
                    }
                }
                else
                {
                    sb.Append(string.Format("{0}", string.Empty));
                }

                if (reqState.Visible == true)
                {
                    StateIsRequired = true;
                }
                if (StateIsRequired && reqState.Visible)
                {
                    if (FormValidator.IsDropdownSelected(ddlState, lbl, "Identification State"))
                    {
                        sb.Append(string.Format("{0}", ",Identification State"));
                        ddlState.CssClass += " ValidationError";
                    }
                    else
                    {
                        sb.Append(string.Format("{0}", string.Empty));
                        ddlState.CssClass = ddlState.CssClass.Replace("ValidationError", "");
                    }
                }

                else
                {
                    sb.Append(string.Format("{0}", string.Empty));
                }

                if (NationalityIsRequired)
                {
                    if (FormValidator.IsDropdownSelected(ddlNationality, lbl, "Identification Nationality"))
                    {
                        sb.Append(string.Format("{0}", ",Identification Nationality"));
                        ddlNationality.CssClass += " ValidationError";
                    }
                    else
                    {
                        sb.Append(string.Format("{0}", string.Empty));
                        ddlNationality.CssClass = ddlNationality.CssClass.Replace("ValidationError", "");
                    }
                }
                else
                {
                    sb.Append(string.Format("{0}", string.Empty));
                }

                if (GenderIsRequired)
                {
                    if (FormValidator.IsDropdownSelected(ddlGender, lbl, "Identification Gender"))
                    {
                        sb.Append(string.Format("{0}", ",Identification Gender"));
                        ddlGender.CssClass += " ValidationError";
                    }
                    else
                    {
                        sb.Append(string.Format("{0}", string.Empty));
                        ddlGender.CssClass = ddlGender.CssClass.Replace("ValidationError", "");
                    }
                }
                else
                {
                    sb.Append(string.Format("{0}", string.Empty));
                }
                _out = sb.ToString();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Validate", "ucPlayerIdentification", ex.Message);
            }
            return (_out.Length > 1 ? _out : string.Empty);
        }
        #endregion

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
                ErrorLoggerDAL.ErrorLog("BindDropDown", "ucPlayerIdentification", ex.Message);
            }
        }

        public void BindIdentification(PlayerIdentification objIdentification)
        {
            try
            {
                string Originalvalue = string.Empty;
                try
                {
                    string decryptionKey = StaticGlobalInfo.objConfigInfo.EncryptionKey;
                    Originalvalue = EncryptionUtil.Decrypt(objIdentification.IDNumber, decryptionKey);
                }
                catch (Exception ex)
                {
                    ErrorLoggerDAL.ErrorLog("BindIdentification", "ucPlayerIdentification", ex.Message);
                }

                hdnId.Value = Convert.ToString(objIdentification.ID);

                ddlType.SelectedValue = objIdentification.IdentificationTypeId.ToString();
                txtID.Text = Convert.ToString(!string.IsNullOrEmpty(Originalvalue) ? Originalvalue.Trim().ToUpper() : Originalvalue);
                txtDOB.Text = objIdentification.BirthDay != DateTime.MinValue ? objIdentification.BirthDay.ToShortDateString() : string.Empty;
                txtExpireDate.Text = objIdentification.ExpireDate != DateTime.MinValue ? objIdentification.ExpireDate.ToShortDateString() : string.Empty;
                ddlCountry.SelectedValue = objIdentification.CountryCodeId.ToString();

                DataSet ds = EnrollmentDAL.GetStateCodeList(Convert.ToInt64(ddlCountry.SelectedValue));
                BindDropDown(ddlState, ds.Tables[0], "StateCodeId", "StateCodeDesc");

                ddlState.SelectedValue = objIdentification.StateCodeId.ToString();
                hdnStateIdentification.Value = objIdentification.StateCodeId.ToString();
                ddlNationality.SelectedValue = objIdentification.NationalityId.ToString();
                ddlGender.SelectedValue = objIdentification.Gender;
                chkPrimary.Checked = objIdentification.Primary;

                if (ddlType.SelectedValue != "-1")
                {
                    IdentificationRequiredLabelVisiblity();
                }
                if (ds.Tables[0].Rows.Count == 0)
                {
                    reqState.Visible = false;
                }
                chkBad.Checked = objIdentification.Bad;
                chkBad.Visible = true;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindIdentification", "ucPlayerIdentification", ex.Message);
            }
        }

        public bool Save(long playerId)
        {
            bool result = false;
            try
            {
                long id = 0;
                string encryptionKey = StaticGlobalInfo.objConfigInfo.EncryptionKey;
                string idNumberDecryptValue = !string.IsNullOrEmpty(txtID.Text) ? txtID.Text.ToUpper().Trim() : txtID.Text;
                string hexvalue = EncryptionUtil.Encrypt(idNumberDecryptValue, encryptionKey);
                DateTime dt = new DateTime();
                PlayerIdentification playerIdentification = new PlayerIdentification();
                playerIdentification.PlayerId = playerId;
                if (long.TryParse(ddlType.SelectedItem?.Value, out id))
                {
                    playerIdentification.IdentificationTypeId = id;
                }
                playerIdentification.IDNumber = Convert.ToString(hexvalue);
                if (DateTime.TryParse(txtDOB.Text, out dt))
                {
                    playerIdentification.BirthDay = Convert.ToDateTime(txtDOB.Text);
                }
                if (DateTime.TryParse(txtExpireDate.Text, out dt))
                {
                    playerIdentification.ExpireDate = Convert.ToDateTime(txtExpireDate.Text);
                }
                if (long.TryParse(ddlCountry.SelectedItem?.Value, out id))
                {
                    playerIdentification.CountryCodeId = id;
                }

                if (long.TryParse(ddlState.SelectedItem?.Value, out id))
                {
                    playerIdentification.StateCodeId = id;
                }
                if (long.TryParse(ddlNationality.SelectedItem?.Value, out id))
                {
                    playerIdentification.NationalityId = id;
                }

                playerIdentification.Gender = Convert.ToString(ddlGender.SelectedItem?.Value);
                playerIdentification.Primary = chkPrimary.Checked;

                if (!string.IsNullOrEmpty(hdnId.Value))
                {
                    //playerIdentification.bad = chkBad.Checked;
                    if (long.TryParse(hdnId.Value, out id))
                    {
                        playerIdentification.ID = id;
                    }
                    playerIdentification.UpdatedBy = _objSessionInfo.LoginName;
                    playerIdentification.UpdatedDate = DateTime.Now;
                    playerIdentification.Bad = Convert.ToBoolean(chkBad.Checked);
                    playerIdentification.sourcePropertyID = Session["DefaultProp"] != null && long.TryParse(Session["DefaultProp"].ToString(), out id) ? id : (long?)null;
                    playerIdentification.userId = _objSessionInfo.LoginName;
                    playerIdentification.authorizerID = Session[SECONDARY_AUTH_CONFIG_CODE] != null ? Session[SECONDARY_AUTH_CONFIG_CODE].ToString() : _objSessionInfo.LoginName;
                    result = Convert.ToBoolean(EnrollmentDAL.UpdateIdentification(playerIdentification));
                }
                else
                {
                    if (long.TryParse(ddlType.SelectedValue, out id) && id > 0)
                    {
                        playerIdentification.CreatedBy = _objSessionInfo.LoginName;
                        playerIdentification.CreatedDate = DateTime.Now;
                        playerIdentification.sourcePropertyID = Session["DefaultProp"] != null && long.TryParse(Session["DefaultProp"].ToString(), out id) ? id : (long?)null;
                        playerIdentification.userId = _objSessionInfo.LoginName;
                        playerIdentification.authorizerID = Session[SECONDARY_AUTH_CONFIG_CODE] != null ? Session[SECONDARY_AUTH_CONFIG_CODE].ToString() : _objSessionInfo.LoginName;
                        result = Convert.ToBoolean(EnrollmentDAL.InsertIdentification(playerIdentification));
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Save", "ucPlayerIdentification", ex.Message);
            }
            return result;
        }

        // <summary>
        /// country selected index change method
        /// </summary>
        protected void ddlCountry_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                DataSet ds;
                ds = EnrollmentDAL.GetStateCodeList(Convert.ToInt64(ddlCountry.SelectedValue));
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    BindDropDown(ddlState, ds.Tables[0], "StateCodeId", "StateCodeDesc");
                    if (!string.IsNullOrEmpty(hdnStateIdentification.Value))
                    {
                        if (ddlState.Items.FindByValue(hdnStateIdentification.Value) != null)
                            ddlState.SelectedValue = hdnStateIdentification.Value;
                    }
                    long IdentificationTypeMasterID = 0;
                    if (IdentificationList.ContainsKey(Convert.ToInt64(ddlType.SelectedValue)))
                    {
                        IdentificationTypeMasterID = IdentificationList[Convert.ToInt64(ddlType.SelectedValue)];
                    }
                    List<IdentificationTypeField> lstIdentificationFields = manager.GetIdentificationFields(IdentificationTypeMasterID);

                    DataSet countryds = EnrollmentDAL.GetCountryCode(Convert.ToInt64(ddlCountry.SelectedValue), null);

                    if (countryds.Tables[0].Rows[0]["CountryCode"].ToString().ToUpper().Trim() == "CAN" || countryds.Tables[0].Rows[0]["CountryCode"].ToString().ToUpper().Trim() == "USA")
                    {
                        if (Convert.ToInt64(lstIdentificationFields.Find(x => x.FieldName == "State").IsRequired) == 0)
                        {
                            reqState.Visible = true;
                        }
                    }
                }
                else if (ds != null && ds.Tables.Count > 0)
                {
                    BindDropDown(ddlState, ds.Tables[0], "StateCodeId", "StateCodeDesc");
                    reqState.Visible = false;
                }
                ddlCountry.Focus();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ddlCountry_SelectedIndexChanged", "ucPlayerIdentification", ex.Message);
            }
        }

        protected void IdentificationRequiredLabelVisiblity()
        {
            try
            {
                var enroll = (EnrollNewPlayer)this.Page;
                long IdentificationTypeMasterID = 0;
                if (IdentificationList.ContainsKey(Convert.ToInt64(ddlType.SelectedValue)))
                {
                    IdentificationTypeMasterID = IdentificationList[Convert.ToInt64(ddlType.SelectedValue)];
                }

                List<IdentificationTypeField> lstIdentificationFields = manager.GetIdentificationFields(IdentificationTypeMasterID);
                ViewState["IdentificationFieldsCryteria"] = lstIdentificationFields;
                if (lstIdentificationFields.Count > 0)
                {
                    if (IdentificationTypeMasterID == 0)
                    {
                        long tot = lstIdentificationFields.Where(c => c.FieldName == "Nationality").Count();
                        long totFilter = lstIdentificationFields.Where(c => c.FieldName == "Nationality" && c.IsNotVisible == true).Count();
                        if (tot == totFilter)
                        {
                            foreach (var FieldItems in lstIdentificationFields)
                            {
                                if (FieldItems.FieldName == "Nationality")
                                {
                                    if (FieldItems.IsNotVisible)
                                        NationalityFieldRow.Visible = !FieldItems.IsNotVisible;
                                }
                            }
                        }
                    }
                    else
                    {
                        foreach (var FieldItems in lstIdentificationFields)
                        {
                            if (FieldItems.FieldName == "ID Number")
                            {
                                if (FieldItems.IsNotVisible)
                                    IDNumberFieldRow.Visible = !FieldItems.IsNotVisible;
                                if (FieldItems.IsRequired)
                                    reqID.Visible = FieldItems.IsRequired;
                            }
                            else if (FieldItems.FieldName == "Date of Birth")
                            {
                                if (FieldItems.IsNotVisible)
                                    DOBFieldRow.Visible = !FieldItems.IsNotVisible;
                                if (FieldItems.IsRequired)
                                    reqDOB.Visible = FieldItems.IsRequired;
                            }
                            else if (FieldItems.FieldName == "Expiration Date")
                            {
                                if (FieldItems.IsNotVisible)
                                    ExpireDateFieldRow.Visible = !FieldItems.IsNotVisible;
                                if (FieldItems.IsRequired)
                                    reqExpireDate.Visible = FieldItems.IsRequired;
                            }
                            else if (FieldItems.FieldName == "Country")
                            {
                                if (FieldItems.IsNotVisible)
                                    CountryFieldRow.Visible = !FieldItems.IsNotVisible;
                                if (FieldItems.IsRequired)
                                    reqCountry.Visible = FieldItems.IsRequired;
                            }
                            else if (FieldItems.FieldName == "State")
                            {
                                if (FieldItems.IsNotVisible)
                                    StateFieldRow.Visible = !FieldItems.IsNotVisible;
                                if (FieldItems.IsRequired)
                                    reqState.Visible = FieldItems.IsRequired;
                            }
                            else if (FieldItems.FieldName == "Nationality")
                            {
                                if (FieldItems.IsNotVisible)
                                    NationalityFieldRow.Visible = !FieldItems.IsNotVisible;
                                if (FieldItems.IsRequired)
                                    reqNationality.Visible = FieldItems.IsRequired;
                            }
                            else if (FieldItems.FieldName == "Gender")
                            {
                                if (FieldItems.IsNotVisible)
                                    GenderFieldRow.Visible = !FieldItems.IsNotVisible;
                                if (FieldItems.IsRequired)
                                    reqGender.Visible = FieldItems.IsRequired;
                            }
                        }
                    }
                }
                int MinimumAge;
                if (enroll.OtherCriterias.ExceptionCount > 0)
                {
                    if (enroll.OtherCriterias.enrollmentException != null && enroll.OtherCriterias.enrollmentException.Any(x => x.PropertyID == Convert.ToInt64(Session["DefaultProp"])))
                    {
                        MinimumAge = enroll.OtherCriterias.enrollmentException.FirstOrDefault(x => x.PropertyID == Convert.ToInt64(Session["DefaultProp"])).Age;
                    }
                    else
                        MinimumAge = enroll.OtherCriterias.MinEnrollmentAge;
                }
                else
                    MinimumAge = enroll.OtherCriterias.MinEnrollmentAge;
                hdnMinimumAge.Value = Convert.ToString(MinimumAge);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("IdentificationRequiredLabelVisiblity", "ucPlayerIdentification", ex.Message);
            }
        }

        protected void ddlType_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                IdentificationRequiredLabelVisiblity();
                ddlType.Focus();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ddlType_SelectedIndexChanged", "ucPlayerIdentification", ex.Message);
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
                ErrorLoggerDAL.ErrorLog("ShowDelete", "ucPlayerIdentification", ex.Message);
            }
        }

        protected void hdnIdentificationButton_Click(object sender, EventArgs e)
        {
            ddlType_SelectedIndexChanged(null, null);
        }

        public PlayerIdentification GetIdentification()
        {
            PlayerIdentification identification = new PlayerIdentification();
            try
            {
                if (ddlType.SelectedIndex != -1 && !string.IsNullOrWhiteSpace(txtID.Text.Trim()))
                {
                    identification.IdentificationTypeId = Convert.ToInt64(ddlType.SelectedItem.Value);
                    identification.IDNumber = !string.IsNullOrEmpty(txtID.Text) ? txtID.Text.ToUpper() : txtID.Text;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetIdentification", "ucPlayerIdentity", ex.Message);
            }
            return identification;
        }

        protected void txtID_TextChanged(object sender, EventArgs e)
        {
            if (ddlType.SelectedIndex != -1 && !string.IsNullOrWhiteSpace(txtID.Text.Trim()) && DuplicatePermission.IsIdentification)
            {
                var enroll = (EnrollNewPlayer)this.Page;
                if (Session["IdentificationTypeId"] != null
                        && Session["IdentificationTypeId"].ToString().Trim() != ddlType.SelectedItem.Value.Trim())
                {
                    enroll.CheckDuplicateCriteria(true, null, null, "IdentityTypeCheck");
                    return;
                }
                enroll.CheckDuplicateCriteria(true, null, null, "IdentityCheck");
            }
        }
    }
}
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Entity;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utitlity;

namespace ATI.Loyalty.WebApp.Player_Enrollment
{
    public partial class ucPlayerIdentity : System.Web.UI.UserControl
    {
        private const string SECONDARY_AUTH_CONFIG_CODE = "SecondaryUserAuthorization";
        SessionInfo _objSessionInfo;
        public TextBox Dob { get { return txtBirthDate; } }
        public TextBox IdentityFirstName { get { return txtFirstName; } }
        public string gender { get { return ddlGender.SelectedValue; } }
        ConfigInfo objConfigInfo = StaticGlobalInfo.objConfigInfo;

        CultureInfo CultureInfo => new CultureInfo(HttpContext.Current.Request.UserLanguages[0]);

        string CultureDateFormat => CultureInfo?.DateTimeFormat?.ShortDatePattern;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {

                var enroll = (EnrollNewPlayer)this.Page;

                if(enroll.OtherCriterias.EnableDuplicateCheck)
                {
                    if (enroll != null && enroll.DuplicateCriterias.IsFirstName) txtFirstName.Attributes["onchange"] = "return onTextChange(this);";
                    if (enroll != null && enroll.DuplicateCriterias.IsLastName) txtLastName.Attributes["onchange"] = "return onTextChange(this);";
                    if (enroll != null && enroll.DuplicateCriterias.IsBirthday) txtBirthDate.Attributes["onchange"] = "return onTextChange(this);";
                    if (enroll != null && enroll.DuplicateCriterias.IsGender) ddlGender.Attributes["onchange"] = "return onTextChange(this);";

                }

                _objSessionInfo = new SessionInfo();

                if (Session["UserSessionData"] != null)
                {
                    _objSessionInfo = (SessionInfo)Session["UserSessionData"];
                }
                if (!IsPostBack)
                {
                    objConfigInfo.PlayerFirstNameMaxLength = objConfigInfo.PlayerFirstNameMaxLength == 0 ? 15 : objConfigInfo.PlayerFirstNameMaxLength;
                    objConfigInfo.PlayerLastNameMaxLength = objConfigInfo.PlayerLastNameMaxLength == 0 ? 15 : objConfigInfo.PlayerLastNameMaxLength;

                    if (objConfigInfo.PlayerFirstNameMaxLength != 0 && objConfigInfo.PlayerLastNameMaxLength != 0)
                    {
                        txtFirstName.MaxLength = objConfigInfo.PlayerFirstNameMaxLength;
                        txtLastName.MaxLength = objConfigInfo.PlayerLastNameMaxLength;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "ucPlayerIdentity", ex.Message);
            }
        }

        public void BindData(long propertyId = 0, long? titleID = 0)
        {
            try
            {
                propertyId = propertyId == 0 ? Convert.ToInt64(Session["DefaultProp"]) : propertyId;
                DataSet ds;
                if (titleID == 0)
                    titleID = null;
                ds = EnrollmentDAL.GetPrefixList(propertyId, titleID);
                if (ds != null && ds.Tables.Count > 0)
                {
                    BindDropDown(ddlPrefix, ds.Tables[0], "TitleID", "TitleDesc");
                }

                ds = EnrollmentDAL.GetSuffixList(propertyId);
                if (ds != null && ds.Tables.Count > 0)
                {
                    BindDropDown(ddlSuffix, ds.Tables[0], "Suffix", "SuffixDesc");
                }

                var lstGender = EnrollmentDAL.GetGenderType();
                BindDropDown(ddlGender, lstGender, "TypeName", "TypeDesc");
                NoVisibleIdentity();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindData", "ucPlayerIdentity", ex.Message);
            }
        }

        private void BindDropDown(DropDownList drpObject, object dataBinder, string value, string text, string customSelectText = "-- Select --")
        {
            try
            {
                drpObject.DataSource = dataBinder;
                drpObject.DataTextField = text.Trim();
                drpObject.DataValueField = value.Trim();
                drpObject.DataBind();
                var li = new ListItem { Text = customSelectText, Value = "-1" };
                drpObject.Items.Insert(0, li);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindDropDown", "ucPlayerIdentity", ex.Message);
            }
        }

        public void BindIdentity(PlayerInfo Info)
        {
            try
            {
                hdnId.Value = Convert.ToString(Info.PlayerId);
                Session["PlayerID"] = Info.PlayerId;
                if (Info.TitleId != 0)
                    ddlPrefix.SelectedValue = Info.TitleId.ToString();
                txtFirstName.Text = Info.FIRSTNAME;
                txtMiddleName.Text = Info.MIDDLENAME;
                txtLastName.Text = Info.LASTNAME;
                ddlSuffix.SelectedValue = Info.Suffix.Trim();
                txtBirthDate.Text = Info.DATEOFBIRTH != DateTime.MinValue ? Info.DATEOFBIRTH.ToShortDateString() : string.Empty;
                ddlGender.SelectedValue = Info.Gender;
                txtOccupation.Text = Info.Occupation;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindIdentity", "ucPlayerIdentity", ex.Message);
            }
        }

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
            txtBirthDate.CssClass += " ValidationError";
        }

        public void RemoveValidateDOB()
        {
            txtBirthDate.CssClass = txtBirthDate.CssClass.Replace("ValidationError", "");
        }

        public void AddValidateGender()
        {
            ddlGender.CssClass += " ValidationError";
        }

        public void RemoveValidateGender()
        {
            ddlGender.CssClass = ddlGender.CssClass.Replace("ValidationError", "");
        }

        public string Validate()
        {
            var _out = string.Empty;
            Session["PlayerDOB"] = null;
            try
            {
                var enroll = (EnrollNewPlayer)this.Page;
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

                var lbl = new Label();
                int age = 0;

                var sb = new StringBuilder();
                if (txtBirthDate.Text != string.Empty)
                {
                    //parse birth date into Date
                    try
                    {
                        DateTime birthDateConvert = Convert.ToDateTime(txtBirthDate.Text);
                    }
                    catch (Exception excBirthDate)
                    {
                        ErrorLoggerDAL.ErrorLog("Validate", "ucPlayerIdentity", $"Invalid Birth date {excBirthDate.Message}");
                        sb.Append(string.Format("{0}", ",Birth Date"));
                        txtBirthDate.CssClass += " ValidationError";
                        return _out = sb.ToString();
                    }
                }

                if (txtBirthDate.Text != string.Empty && !FormValidator.IsValidDateTime(txtBirthDate, "Birth Date", lbl, CultureInfo))
                {
                    age = GetDifferenceInYears(Convert.ToDateTime(txtBirthDate.Text), DateTime.Now);
                    //age = DateTime.Now.Year - Convert.ToDateTime(txtBirthDate.Text).Year - (DateTime.Now.DayOfYear < Convert.ToDateTime(txtBirthDate.Text).DayOfYear ? 1 : 0);
                }
                bool PlayerIdentity1 = enroll.EnrollmentTypeFields.EnrollmentTypeFieldList.FirstOrDefault(x => x.FieldName == "Player Identity 1").IsRequired;
                bool PlayerIdentity2 = enroll.EnrollmentTypeFields.EnrollmentTypeFieldList.FirstOrDefault(x => x.FieldName == "Player Identity 2").IsRequired;
                bool Gender = enroll.EnrollmentTypeFields.EnrollmentTypeFieldList.FirstOrDefault(x => x.FieldName == "Gender").IsRequired;
                bool Occupation = enroll.EnrollmentTypeFields.EnrollmentTypeFieldList.FirstOrDefault(x => x.FieldName == "Occupation").IsRequired;



                if (PlayerIdentity1)
                {
                    if (FormValidator.IsRequired(txtFirstName, lbl, "First Name"))
                    {
                        sb.Append(string.Format("{0}", ",First Name"));
                        txtFirstName.CssClass += " ValidationError";
                    }
                    else
                    {
                        sb.Append(string.Format("{0}", string.Empty));
                        txtFirstName.CssClass = txtFirstName.CssClass.Replace("ValidationError", "");
                    }

                    if (FormValidator.IsRequired(txtLastName, lbl, "Last Name"))
                    {
                        sb.Append(string.Format("{0}", ",Last Name"));
                        txtLastName.CssClass += " ValidationError";
                    }
                    else
                    {
                        sb.Append(string.Format("{0}", string.Empty));
                        txtLastName.CssClass = txtLastName.CssClass.Replace("ValidationError", "");
                    }

                    if (FormValidator.IsRequired(txtBirthDate, lbl, "Birth Date"))
                    {
                        sb.Append(string.Format("{0}", ",Birth Date"));
                        txtBirthDate.CssClass += " ValidationError";
                    }
                    else if (FormValidator.IsValidDateTime(txtBirthDate, "Birth Date", lbl))
                    {
                        sb.Append(string.Format("{0}", ",Birth Date"));
                        txtBirthDate.CssClass += " ValidationError";
                    }
                    else if (MinimumAge > age)
                    {
                        sb.Append(string.Format("{0}", ",Birth Date is Under Age"));
                        txtBirthDate.CssClass += " ValidationError";
                    }
                    else
                    {
                        sb.Append(string.Format("{0}", string.Empty));
                        txtBirthDate.CssClass = txtBirthDate.CssClass.Replace("ValidationError", "");
                        Session["PlayerDOB"] = Convert.ToDateTime(txtBirthDate.Text);
                    }
                }
                else
                {
                    if (FormValidator.IsRequired(txtFirstName, lbl, "First Name"))
                    {
                        sb.Append(string.Format("{0}", string.Empty));
                        txtFirstName.CssClass = txtFirstName.CssClass.Replace("ValidationError", "");
                    }

                    if (FormValidator.IsRequired(txtLastName, lbl, "Last Name"))
                    {
                        sb.Append(string.Format("{0}", string.Empty));
                        txtLastName.CssClass = txtLastName.CssClass.Replace("ValidationError", "");
                    }

                    if (FormValidator.IsRequired(txtBirthDate, lbl, "Birth Date"))
                    {
                        sb.Append(string.Format("{0}", string.Empty));
                        txtBirthDate.CssClass = txtBirthDate.CssClass.Replace("ValidationError", "");
                    }
                    else if (FormValidator.IsValidDateTime(txtBirthDate, "Birth Date", lbl))
                    {
                        sb.Append(string.Format("{0}", ",Birth Date"));
                        txtBirthDate.CssClass += " ValidationError";
                    }
                    else if (MinimumAge > age)
                    {
                        sb.Append(string.Format("{0}", ",Birth Date is Under Age"));
                        txtBirthDate.CssClass += " ValidationError";
                    }
                    else
                    {
                        sb.Append(string.Format("{0}", string.Empty));
                        txtBirthDate.CssClass = txtBirthDate.CssClass.Replace("ValidationError", "");
                        Session["PlayerDOB"] = Convert.ToDateTime(txtBirthDate.Text);
                    }
                }


                if (PlayerIdentity2)
                {
                    if (FormValidator.IsDropdownSelected(ddlPrefix, lbl, "Prefix"))
                    {
                        sb.Append(string.Format("{0}", ",Prefix"));
                        ddlPrefix.CssClass += " ValidationError";
                    }
                    else
                    {
                        sb.Append(string.Format("{0}", string.Empty));
                        ddlPrefix.CssClass = ddlPrefix.CssClass.Replace("ValidationError", "");
                    }

                    if (FormValidator.IsRequired(txtMiddleName, lbl, "Middle Name"))
                    {
                        sb.Append(string.Format("{0}", ",Middle Name"));
                        txtMiddleName.CssClass += " ValidationError";
                    }
                    else
                    {
                        sb.Append(string.Format("{0}", string.Empty));
                        txtMiddleName.CssClass = txtMiddleName.CssClass.Replace("ValidationError", "");
                    }

                    if (FormValidator.IsDropdownSelected(ddlSuffix, lbl, "Suffix"))
                    {
                        sb.Append(string.Format("{0}", ",Suffix"));
                        ddlSuffix.CssClass += " ValidationError";
                    }
                    else
                    {
                        sb.Append(string.Format("{0}", string.Empty));
                        ddlSuffix.CssClass = ddlSuffix.CssClass.Replace("ValidationError", "");
                    }
                }
                else
                {
                    if (FormValidator.IsDropdownSelected(ddlPrefix, lbl, "Prefix"))
                    {
                        sb.Append(string.Format("{0}", string.Empty));
                        ddlPrefix.CssClass = ddlPrefix.CssClass.Replace("ValidationError", "");
                    }

                    if (FormValidator.IsRequired(txtMiddleName, lbl, "Middle Name"))
                    {
                        sb.Append(string.Format("{0}", string.Empty));
                        txtMiddleName.CssClass = txtMiddleName.CssClass.Replace("ValidationError", "");
                    }

                    if (FormValidator.IsDropdownSelected(ddlSuffix, lbl, "Suffix"))
                    {
                        sb.Append(string.Format("{0}", string.Empty));
                        ddlSuffix.CssClass = ddlSuffix.CssClass.Replace("ValidationError", "");
                    }
                }

                if (Gender)
                {

                    if (FormValidator.IsDropdownSelected(ddlGender, lbl, "Gender"))
                    {
                        sb.Append(string.Format("{0}", ",Gender"));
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
                    if (FormValidator.IsDropdownSelected(ddlGender, lbl, "Gender"))
                    {
                        sb.Append(string.Format("{0}", string.Empty));
                        ddlGender.CssClass = ddlGender.CssClass.Replace("ValidationError", "");
                    }
                }
                if (Occupation)
                {

                    if (FormValidator.IsRequired(txtOccupation, lbl, "Occupation"))
                    {
                        sb.Append(string.Format("{0}", ",Occupation"));
                        txtOccupation.CssClass += " ValidationError";
                    }
                    else
                    {
                        sb.Append(string.Format("{0}", string.Empty));
                        txtOccupation.CssClass = txtOccupation.CssClass.Replace("ValidationError", "");
                    }
                }
                else
                {
                    if (FormValidator.IsRequired(txtOccupation, lbl, "Occupation"))
                    {
                        sb.Append(string.Format("{0}", string.Empty));
                        txtOccupation.CssClass = txtOccupation.CssClass.Replace("ValidationError", "");
                    }
                }
                _out = sb.ToString();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Validate", "ucPlayerIdentity", ex.Message);
            }
            return (_out.Length > 1 ? _out : string.Empty);
        }

        public void NoVisibleIdentity()
        {
            try
            {
                var enroll = (EnrollNewPlayer)this.Page;
                if (enroll.EnrollmentTypeFields.EnrollmentTypeFieldList != null)
                {
                    bool Ident1Visiblity = enroll.EnrollmentTypeFields.EnrollmentTypeFieldList.FirstOrDefault(x => x.FieldName == "Player Identity 1").IsNotVisible;
                    dvFirstName.Visible = !Ident1Visiblity;
                    dvLastName.Visible = !Ident1Visiblity;
                    dvBirthDate.Visible = !Ident1Visiblity;

                    bool Ident2Visiblity = enroll.EnrollmentTypeFields.EnrollmentTypeFieldList.FirstOrDefault(x => x.FieldName == "Player Identity 2").IsNotVisible;
                    dvPrefix.Visible = !Ident2Visiblity;
                    dvMiddleName.Visible = !Ident2Visiblity;
                    dvSuffix.Visible = !Ident2Visiblity;

                    bool Gen1Visibility = enroll.EnrollmentTypeFields.EnrollmentTypeFieldList.FirstOrDefault(x => x.FieldName == "Gender").IsNotVisible;
                    dvGender.Visible = !Gen1Visibility;

                    bool OccupationVisibility = enroll.EnrollmentTypeFields.EnrollmentTypeFieldList.FirstOrDefault(x => x.FieldName == "Occupation").IsNotVisible;
                    dvOccupation.Visible = !OccupationVisibility;

                    bool Ident1Required = enroll.EnrollmentTypeFields.EnrollmentTypeFieldList.FirstOrDefault(x => x.FieldName == "Player Identity 1").IsRequired;
                    lblFNameErrorMsg.Visible = Ident1Required;
                    lblLNameErrorMsg.Visible = Ident1Required;
                    lblBirthErrorMsg.Visible = Ident1Required;

                    bool Ident2Required = enroll.EnrollmentTypeFields.EnrollmentTypeFieldList.FirstOrDefault(x => x.FieldName == "Player Identity 2").IsRequired;
                    lblPrefixErrorMsg.Visible = Ident2Required;
                    lblMiddleNameErrorMsg.Visible = Ident2Required;
                    lblSuffixErrorMsg.Visible = Ident2Required;

                    bool Gen1Required = enroll.EnrollmentTypeFields.EnrollmentTypeFieldList.FirstOrDefault(x => x.FieldName == "Gender").IsRequired;
                    lblGenderErrorMsg.Visible = Gen1Required;

                    bool OccupationRequired = enroll.EnrollmentTypeFields.EnrollmentTypeFieldList.FirstOrDefault(x => x.FieldName == "Occupation").IsRequired;
                    lblOccupationMsg.Visible = OccupationRequired;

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
                ErrorLoggerDAL.ErrorLog("NoVisibleIdentity", "ucPlayerIdentity", ex.Message);
            }
        }

        public EnrollmentSpyder Save(long playerId, out string universalPlayerId, string unvisal, long enrollmentTypeId, out bool IsUpdate)
        {
            universalPlayerId = string.Empty;
            IsUpdate = false;
            EnrollmentSpyder objEnrollmentSpyder = new EnrollmentSpyder();
            try
            {
                DateTime dt = new DateTime();
                var objPlayerInfo = new PlayerInfo
                {

                    TitleId = Convert.ToInt64(ddlPrefix.SelectedValue),
                    FIRSTNAME = NormalizeLength(CultureInfo.CurrentCulture.TextInfo.ToTitleCase(txtFirstName.Text.Trim()), objConfigInfo.PlayerFirstNameMaxLength),
                    MIDDLENAME = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(txtMiddleName.Text.Trim()),
                    LASTNAME = NormalizeLength(CultureInfo.CurrentCulture.TextInfo.ToTitleCase(txtLastName.Text.Trim()), objConfigInfo.PlayerLastNameMaxLength),
                    Suffix = Convert.ToString(ddlSuffix.SelectedValue),

                    Gender = Convert.ToString(ddlGender.SelectedValue),
                    EnrollmentTypeId = enrollmentTypeId,
                    Occupation = txtOccupation.Text
                };

                if (Session[GlobalConstants.EnrollmentPropertyString] != null)
                {
                    objPlayerInfo.EnrollmentPropertyId = Convert.ToInt64(Session[GlobalConstants.EnrollmentPropertyString]);
                }

                if (ddlPrefix.SelectedItem.Text != "-- Select --")
                    objPlayerInfo.TITLE = ddlPrefix.SelectedItem.Text.Trim();
                if (DateTime.TryParse(txtBirthDate.Text, out dt))
                {
                    objPlayerInfo.DATEOFBIRTH = Convert.ToDateTime(txtBirthDate.Text);
                }

                objPlayerInfo.sourcePropertyID = Session["DefaultProp"] != null ? Convert.ToInt64(Session["DefaultProp"]) : (long?)null;
                objPlayerInfo.authorizerID = Session[SECONDARY_AUTH_CONFIG_CODE] != null ? Session[SECONDARY_AUTH_CONFIG_CODE].ToString() : _objSessionInfo.LoginName;
                objPlayerInfo.UserId = Convert.ToInt32(Session["LoginUserId"]);
                if ((!string.IsNullOrEmpty(hdnId.Value)) || (Session["PlayerID"] != null))
                {
                    IsUpdate = true;
                    objPlayerInfo.PlayerId = playerId;
                    objPlayerInfo.UniversalPlayerId = unvisal;
                    objPlayerInfo.UpdatedBy = _objSessionInfo.LoginName;
                    objPlayerInfo.UpdatedDate = DateTime.Now;
                    objPlayerInfo.sourcePropertyID = Session["DefaultProp"] != null ? Convert.ToInt64(Session["DefaultProp"]) : (long?)null;
                    Convert.ToInt64(EnrollmentDAL.UpdatePlayer(objPlayerInfo));
                    objEnrollmentSpyder.UniversalPlayerID = unvisal;
                    objEnrollmentSpyder.EnrolledPropertyId = objPlayerInfo.EnrollmentPropertyId;
                    objEnrollmentSpyder.PlayerId = playerId;
                }
                else
                {
                    IsUpdate = false;
                    objPlayerInfo.CreatedBy = _objSessionInfo.LoginName;
                    objPlayerInfo.CreatedDate = DateTime.Now;
                    objEnrollmentSpyder = EnrollmentDAL.InsertPlayer(objPlayerInfo);
                    universalPlayerId = objPlayerInfo.UniversalPlayerId;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Save", "ucPlayerIdentity", ex.Message);
            }
            return objEnrollmentSpyder;
        }
        public PlayerInfo GetPlayerIdentiy()
        {
            PlayerInfo Info = new PlayerInfo();
            try
            {
                DateTime dt = new DateTime();
                Info.FIRSTNAME = Convert.ToString(txtFirstName.Text.Trim());
                Info.LASTNAME = Convert.ToString(txtLastName.Text.Trim());
                if (DateTime.TryParse(txtBirthDate.Text, out dt))
                    Info.DATEOFBIRTH = Convert.ToDateTime(txtBirthDate.Text);
                Info.Gender = Convert.ToString(ddlGender.SelectedValue);
                Info.Occupation = txtOccupation.Text;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetPlayerIdentiy", "ucPlayerIdentity", ex.Message);
            }
            return Info;
        }

        public void RemoveValidationClass()
        {
            try
            {
                txtFirstName.CssClass = txtFirstName.CssClass.Replace("ValidationError", "");
                txtBirthDate.CssClass = txtBirthDate.CssClass.Replace("ValidationError", "");
                txtLastName.CssClass = txtLastName.CssClass.Replace("ValidationError", "");
                txtMiddleName.CssClass = txtMiddleName.CssClass.Replace("ValidationError", "");
                ddlGender.CssClass = ddlGender.CssClass.Replace("ValidationError", "");
                ddlPrefix.CssClass = ddlPrefix.CssClass.Replace("ValidationError", "");
                ddlSuffix.CssClass = ddlSuffix.CssClass.Replace("ValidationError", "");
                txtOccupation.CssClass = txtOccupation.CssClass.Replace("ValidationError", "");
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("RemoveValidationClass", "ucPlayerIdentity", ex.Message);
            }
        }
        private string NormalizeLength(string value, int maxLength)
        {
            if (objConfigInfo.PlayerFirstNameMaxLength != 0 && objConfigInfo.PlayerLastNameMaxLength != 0)
            {
                return value.Length <= maxLength ? value : value.Substring(0, maxLength);
            }
            return value;
        }

        private string GetDateByCulture(string date)
        {
            return DateTime.ParseExact(date, CultureDateFormat, null).ToString();
        }       
    }
}

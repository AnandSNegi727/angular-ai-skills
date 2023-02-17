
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
using System.Drawing;
using System.Text.RegularExpressions;
using ATI.Loyalty.WebApp.App_Constants;
using Entity;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Common.Shared.EnrollmentDefaultEnums;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Models.Enums.Player.ContactInformation;

namespace ATI.Loyalty.WebApp.Player_Enrollment
{
    public partial class ucPlayerTelephone : System.Web.UI.UserControl
    {
        private const string SECONDARY_AUTH_CONFIG_CODE = "SecondaryUserAuthorization";

        private SessionInfo _objSessionInfo = new SessionInfo();
        public RadioButton Prefered { get { return rbtPreferred; } }
        public CheckBox OptIn { get { return chkOptIn; } }
        public HiddenField HdnId { get { return hdnId; } }
        public DropDownList DropDownType { get { return ddlType; } }
        public DropDownList DropDownStatus { get { return ddlStatus; } }
        public TextBox PhoneNumber { get { return txtTelephoneNumber; } }        
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                _objSessionInfo = new SessionInfo();

                if (Session["UserSessionData"] != null)
                {
                    _objSessionInfo = (SessionInfo)Session["UserSessionData"];
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "ucPlayerTelephone", ex.Message);
            }
        }

        public void BindData(long propertyId = 0)
        {
            try
            {
                RequiredLabelAndIsOptInPerferredVisiblity();
                DataSet ds;
                propertyId = propertyId == 0 ? Convert.ToInt64(Session["DefaultProp"]) : propertyId;
                ds = EnrollmentDAL.GetPhoneTypeList(propertyId, null);
                ViewState[GlobalConstants.TELEPHONE_TYPE] = ds;
                BindDropDown(ddlType, ds.Tables[0], "PhoneTypeID", "PhoneTypeDesc");
                ds = EnrollmentDAL.GetContactTypeStatus();
                ds.Tables[0].DefaultView.Sort = AppConstants.ID_SortOrderASC;
                var dataSource = ds.Tables[0].DefaultView.ToTable();
                BindDropDown(ddlStatus, dataSource, GlobalConstants.ID, GlobalConstants.DESCRIPTION);
                var enroll = (EnrollNewPlayer)this.Page;
                chkOptIn.Checked = enroll.OtherCriterias.DefaultOptIn;

                foreach (ListItem item in ddlStatus.Items)
                {
                    if (item.Text == "None Provided")
                    {
                        ddlStatus.SelectedValue = item.Value;
                        break;
                    }
                }
                if (Session["PlayerID"] == null)
                {
                    BindDefaultTelephoneType();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindData", "ucPlayerTelephone", ex.Message);
            }
        }

        public void BindDefaultTelephoneType()
        {
            try
            {
                var enroll = (EnrollNewPlayer)this.Page;

                foreach (var enrollmentDefault in enroll.EnrollmentDefaultList)
                {
                    switch (enrollmentDefault.EnrollmentDefaultKey.StringParseToEnum(EnrollmentDefaultEnums.None))
                    {
                        case EnrollmentDefaultEnums.TelephoneType:
                            if (enrollmentDefault.Active)
                            {
                                DataSet telephoneTypeDSet = (DataSet)ViewState[GlobalConstants.TELEPHONE_TYPE];
                                if (telephoneTypeDSet.HasData())
                                {
                                    var rowCol = telephoneTypeDSet.Tables[0].AsEnumerable();
                                    var SelectedValue = (from r in rowCol
                                                         where r.Field<Int64>(GlobalConstants.PHONE_TYPE_MASTER_ID) == enrollmentDefault.EnrollmentDefaultValue
                                                         select r).FirstOrDefault();
                                    if(SelectedValue != null)
                                    {
                                        ddlType.SelectedValue = DBUtil.Parse<Int64>(SelectedValue[GlobalConstants.PHONE_TYPE_ID]).ToString();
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
            var _out = string.Empty;
            try
            {
                var lbl = new Label();
                var sb = new StringBuilder();
                var enroll = (EnrollNewPlayer)this.Page;
                bool TelephoneIsRequired = enroll.EnrollmentTypeFields.EnrollmentTypeFieldList.FirstOrDefault(x => x.FieldName == "Telephone").IsRequired;
                Regex rx = new Regex(AppConstants.MatchPhonePattern);
                if (TelephoneIsRequired)
                {
                    if (FormValidator.IsDropdownSelected(ddlType, lbl, "Telephone Type"))
                    {
                        sb.Append(string.Format("{0}", ",Telephone Type"));
                        ddlType.CssClass += " ValidationError";
                    }
                    else
                    {
                        sb.Append(string.Format("{0}", string.Empty));
                        ddlType.CssClass = ddlType.CssClass.Replace("ValidationError", "");
                    }
                    if (!(ddlStatus.SelectedValue == "1" || ddlStatus.SelectedValue == "4"))
                    {
                        if (FormValidator.IsRequired(txtTelephoneNumber, lbl, "Telephone Number"))
                        {
                            sb.Append(string.Format("{0}", ",Telephone Number"));
                            txtTelephoneNumber.CssClass += " ValidationError";
                        }
                    }
                  
                    if (txtTelephoneNumber.Text.Length > 0 && txtTelephoneNumber.Text.Length < 7)
                    {
                        sb.Append(string.Format("{0}", ",Telephone Number too short"));
                        txtTelephoneNumber.CssClass += " ValidationError";
                    }
                    else if (txtTelephoneNumber.Text.Length > 14)
                    {
                        sb.Append(string.Format("{0}", ",Telephone Number too long"));
                        txtTelephoneNumber.CssClass += " ValidationError";
                    }
                    else
                    {
                        sb.Append(string.Format("{0}", string.Empty));
                        txtTelephoneNumber.CssClass = txtTelephoneNumber.CssClass.Replace("ValidationError", "");
                    }
                    if(!rx.IsMatch(txtTelephoneNumber.Text))
                    {
                        sb.Append(string.Format("{0}", ",Telephone Number is not in valid format e.g. (xxx)xxx-xxxx"));
                        txtTelephoneNumber.CssClass += " ValidationError";
                    }
                    else
                    {
                        sb.Append(string.Format("{0}", string.Empty));
                        txtTelephoneNumber.CssClass = txtTelephoneNumber.CssClass.Replace("ValidationError", "");
                    }
                    if (FormValidator.IsDropdownSelected(ddlStatus, lbl, "Telephone Status"))
                    {
                        sb.Append(string.Format("{0}", ",Telephone Status"));
                        ddlStatus.CssClass += " ValidationError";
                    }
                    else
                    {
                        sb.Append(string.Format("{0}", string.Empty));
                        ddlStatus.CssClass = ddlStatus.CssClass.Replace("ValidationError", "");
                    }
                }
                else
                {
                    if (!string.IsNullOrEmpty(txtTelephoneNumber.Text))
                    {
                        if (FormValidator.IsDropdownSelected(ddlType, lbl, "Telephone Type"))
                        {
                            sb.Append(string.Format("{0}", ",Telephone Type"));
                            ddlType.CssClass += " ValidationError";
                        }
                        else
                        {
                            sb.Append(string.Format("{0}", string.Empty));
                            ddlType.CssClass = ddlType.CssClass.Replace("ValidationError", "");
                        }
                      
                        if (txtTelephoneNumber.Text.Length < 7)
                        {
                            sb.Append(string.Format("{0}", ",Telephone Number too short"));
                            txtTelephoneNumber.CssClass += " ValidationError";
                        }
                        else if (txtTelephoneNumber.Text.Length > 14)
                        {
                            sb.Append(string.Format("{0}", ",Telephone Number too long"));
                            txtTelephoneNumber.CssClass += " ValidationError";
                        }
                        else
                        {
                            sb.Append(string.Format("{0}", string.Empty));
                            txtTelephoneNumber.CssClass = txtTelephoneNumber.CssClass.Replace("ValidationError", "");
                        }
                        if (!rx.IsMatch(txtTelephoneNumber.Text))
                        {
                            sb.Append(string.Format("{0}", ",Telephone Number is not in valid format e.g. (xxx)xxx-xxxx"));
                            txtTelephoneNumber.CssClass += " ValidationError";
                        }
                        else
                        {
                            sb.Append(string.Format("{0}", string.Empty));
                            txtTelephoneNumber.CssClass = txtTelephoneNumber.CssClass.Replace("ValidationError", "");
                        }
                        if (FormValidator.IsDropdownSelected(ddlStatus, lbl, "Phone Status"))
                        {
                            sb.Append(string.Format("{0}", ",Phone Status"));
                            ddlStatus.CssClass += " ValidationError";
                        }
                        else
                        {
                            sb.Append(string.Format("{0}", string.Empty));
                            ddlStatus.CssClass = ddlStatus.CssClass.Replace("ValidationError", "");
                        }
                    }
                    else
                        sb.Append(string.Format("{0}", string.Empty));
                }
                if (ddlStatus.SelectedValue.IsIn("4", "5") && (Prefered.Checked || OptIn.Checked))
                {
                    sb.Append(string.Format("{0}", $",Cannot be selected as preferred/Opt-In for {ddlStatus.SelectedItem.Text} status."));
                    txtTelephoneNumber.CssClass += " ValidationError";
                }
                if (ddlStatus.SelectedValue.IsIn("4") && !string.IsNullOrEmpty(txtTelephoneNumber.Text))
                {
                    sb.Append(string.Format("{0}", $",{ddlStatus.SelectedItem.Text} status cannot have Telephone."));
                    txtTelephoneNumber.CssClass += " ValidationError";
                }
                _out = sb.ToString();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Validate", "ucPlayerTelephone", ex.Message);
            }
            return (_out.Length > 1 ? _out : string.Empty);
        }

        public void RequiredLabelAndIsOptInPerferredVisiblity()
        {
            try
            {
                var enroll = (EnrollNewPlayer)this.Page;
                bool TelephoneIsRequired = enroll.EnrollmentTypeFields.EnrollmentTypeFieldList.FirstOrDefault(x => x.FieldName == "Telephone").IsRequired;
                chkOptIn.Visible = rbtPreferred.Visible = enroll.OtherCriterias.EnableContactPreference;
                if (TelephoneIsRequired)
                {
                    reqType.Visible = true;
                    reqTelephoneNumber.Visible = true;
                   // reqStatus.Visible = true;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("RequiredLabelAndIsOptInPerferredVisiblity", "ucPlayerTelephone", ex.Message);
            }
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
                ErrorLoggerDAL.ErrorLog("BindDropDown", "ucPlayerTelephone", ex.Message);
            }
        }

        public void BindTelephone(PlayerPhone objTelephone)
        {
            try
            {
                hdnId.Value = Convert.ToString(objTelephone.ID);
                ddlType.SelectedValue = objTelephone.PhoneTypeID.ToString();
                var phoneNumber = objTelephone.FormattedPhoneNumber;
                txtTelephoneNumber.Text = new string(phoneNumber.Where(char.IsDigit).ToArray());
                ddlStatus.SelectedValue = objTelephone.ContactStatusTypeID.ToString();
                chkOptIn.Checked = Convert.ToBoolean(objTelephone.OptIn);
                rbtPreferred.Checked = Convert.ToBoolean(objTelephone.Preferred);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindTelephone", "ucPlayerTelephone", ex.Message);
            }
        }

        public long Save(long playerId)
        {
            long result = 0;
            try
            {
                PlayerPhone playerPhone = new PlayerPhone();
                playerPhone.PlayerId = playerId;
                playerPhone.PhoneNumber = Convert.ToString(txtTelephoneNumber.Text);
                playerPhone.PhoneTypeID = Convert.ToInt64(ddlType.SelectedItem.Value);
                playerPhone.Primary = true;
                playerPhone.ContactStatusTypeID = Convert.ToInt64(ddlStatus.SelectedItem.Value);
                playerPhone.PhoneAreaCode = null;
                playerPhone.Active = true;
                playerPhone.GlobalPrefrence = false;
                playerPhone.BadPhone = ddlStatus.SelectedItem.Text.Equals(ContactStatusTypeEnum.Bad.GetDisplayName(), StringComparison.InvariantCultureIgnoreCase);
                playerPhone.CreatedBy = _objSessionInfo.LoginName;
                playerPhone.CreatedDate = DateTime.Now;
                playerPhone.UpdatedBy = _objSessionInfo.LoginName;
                playerPhone.UpdatedDate = DateTime.Now;
                playerPhone.authorizerID = Session[SECONDARY_AUTH_CONFIG_CODE] != null ? Session[SECONDARY_AUTH_CONFIG_CODE].ToString() : _objSessionInfo.LoginName;
                playerPhone.ExcludePhone = ddlStatus.SelectedItem.Text.Equals(ContactStatusTypeEnum.RefusedNoneProvided.GetDisplayName(), StringComparison.InvariantCultureIgnoreCase);
                if (chkOptIn.Visible && rbtPreferred.Visible)
                {
                    playerPhone.Preferred = Convert.ToBoolean(rbtPreferred.Checked);
                    playerPhone.OptIn = Convert.ToBoolean(chkOptIn.Checked);
                }
                var v = txtTelephoneNumber.Text;
                string phoneNo = new string(v.Where(char.IsDigit).ToArray());
                if (phoneNo.Length == 11 && phoneNo.Substring(0, 1) == "1")
                    phoneNo = phoneNo.Substring(1);
                playerPhone.PhoneNumber = phoneNo;
                if(!string.IsNullOrEmpty(playerPhone.PhoneNumber) || !ddlStatus.SelectedValue.IsIn("-1"))
                {
                    if (!string.IsNullOrEmpty(hdnId.Value))
                    {
                        playerPhone.ID = Convert.ToInt64(hdnId.Value);
                        playerPhone.sourcePropertyID = Session["DefaultProp"] != null ? Convert.ToInt64(Session["DefaultProp"]) : (long?)null;
                        playerPhone.userId = _objSessionInfo.LoginName;

                        result = EnrollmentDAL.UpdatePhone(playerPhone);

                        if (rbtPreferred.Checked)
                        {
                            var enroll = (EnrollNewPlayer)this.Page;
                            enroll.TelephoneId = result;
                        }
                    }
                    else
                    {
                        if (Convert.ToInt64(ddlType.SelectedValue) > 0)
                        {
                            playerPhone.sourcePropertyID = Session["DefaultProp"] != null ? Convert.ToInt64(Session["DefaultProp"]) : (long?)null;
                            playerPhone.userId = _objSessionInfo.LoginName;
                            result = EnrollmentDAL.InsertPhone(playerPhone);

                            if (rbtPreferred.Checked)
                            {
                                var enroll = (EnrollNewPlayer)this.Page;
                                enroll.TelephoneId = result;
                            }
                        }
                    }
                }             
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Save", "ucPlayerTelephone", ex.Message);
            }

            return result;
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
                ErrorLoggerDAL.ErrorLog("ShowDelete", "ucPlayerTelephone", ex.Message);
            }
        }

        public void ShowOptInPrefferd()
        {
            try
            {
                rbtPreferred.Checked = true;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ShowOptInPrefferd", "ucPlayerTelephone", ex.Message);
            }
        }

        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlStatus.SelectedItem != null)
            {
                if (ddlStatus.SelectedValue == AppConstants.FOUR)
                {
                    chkOptIn.Checked = false;
                    Prefered.Checked = false;
                    txtTelephoneNumber.Text = string.Empty;
                }
                else if (ddlStatus.SelectedValue == AppConstants.FIVE)
                {
                    Prefered.Checked = false;
                    chkOptIn.Checked = false;
                }
            }
        }
    }
}
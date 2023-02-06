using System;
using System.Web.UI.WebControls;
using System.Data;
using ATI.Loyalty.WebApp.Business;
using Entity;
using System.Text;
using ATI.Loyalty.WebApp.Utitlity;
using ATI.Loyalty.WebApp.Entity;
using System.Linq;
using System.Drawing;
using System.Collections.Generic;
using ATI.Loyalty.Common.Shared.EnrollmentDefaultEnums;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.App_Constants;
using ATI.Loyalty.Models.Enums.Player.ContactInformation;

namespace ATI.Loyalty.WebApp.Player_Enrollment
{
    #region ""      Player SMSClass           ""
    public partial class ucPlayerSMS : System.Web.UI.UserControl
    {
        private SessionInfo _objSessionInfo = new SessionInfo();
        public RadioButton Prefered { get { return rbtPreferred; } }
        public CheckBox OptIn { get { return chkOptIn; } }
        public HiddenField HdnId { get { return hdnId; } }
        public DropDownList DropDownType { get { return ddlSMSType; } }
        public DropDownList DropDownStatus { get { return ddlStatus; } }
        public TextBox SMSNumber { get { return txtSMS; } }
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
                ErrorLoggerDAL.ErrorLog("Page_Load", "ucPlayerSMS", ex.Message);
            }

        }
        #region ""     BindSMStypeDropDown        ""
        public void BindData(bool hideBad)
        {
            try
            {
                DataSet ds;
                ds = EnrollmentDAL.GetSmsTypeList();
                ViewState[GlobalConstants.SMS_TYPE] = ds;
                BindDropDown(ddlSMSType, ds.Tables[0], "SmsTypeID", "SmsType");
                Visiblility();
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
                    BindDefaultSMSType();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindData", "ucPlayerSMS", ex.Message);
            }
        }

        public void BindDefaultSMSType()
        {
            try
            {
                var enroll = (EnrollNewPlayer)this.Page;

                foreach (var enrollmentDefault in enroll.EnrollmentDefaultList)
                {
                    switch (enrollmentDefault.EnrollmentDefaultKey.StringParseToEnum(EnrollmentDefaultEnums.None))
                    {
                        case EnrollmentDefaultEnums.SMSType:
                            if (enrollmentDefault.Active)
                            {
                                DataSet smsTypeDSet = (DataSet)ViewState[GlobalConstants.SMS_TYPE];
                                if (smsTypeDSet.HasData())
                                {
                                    var rowCol = smsTypeDSet.Tables[0].AsEnumerable();
                                    var SelectedValue = (from r in rowCol
                                                         where r.Field<System.Int64>(GlobalConstants.SMS_TYPE_ID) == enrollmentDefault.EnrollmentDefaultValue
                                                         select r).FirstOrDefault();
                                    if(SelectedValue != null)
                                      ddlSMSType.SelectedValue = DBUtil.Parse<Int64>(SelectedValue[GlobalConstants.SMS_TYPE_ID]).ToString();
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
                ErrorLoggerDAL.ErrorLog("BindDropDown", "ucPlayerSMS", ex.Message);
            }
        }
        public void BindSMSPlayer(ContactSMS contact)
        {
            try
            {
                hdnId.Value = Convert.ToString(contact.PlayerSMSID);
                chkOptIn.Checked = contact.OptIn;
                rbtPreferred.Checked = Convert.ToBoolean(contact.Preferred);
                ddlSMSType.SelectedValue = contact.SmsTypeID.ToString();
                txtSMS.Text = contact.Number.ToString();
                ddlStatus.SelectedValue = Convert.ToString(contact.ContactStatusTypeID);              
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindSMSPlayer", "ucPlayerSMS", ex.Message);
            }
        }
        #endregion

        #region ""        SavePlayerSMS           ""
        public long Save(long playerId)
        {
            long result = 0;
            try
            {
                ContactSMS contact = new ContactSMS();

                contact.PlayerID = playerId;
                contact.SmsTypeID = Convert.ToInt32(ddlSMSType.SelectedValue);
                contact.Number = txtSMS.Text;
                contact.ContactStatusTypeID = Convert.ToInt64(ddlStatus.SelectedValue);
                contact.Status = true;
                contact.Primary = true;
                contact.BadSMS = ddlStatus.SelectedItem.Text.Equals(ContactStatusTypeEnum.Bad.GetDisplayName(), StringComparison.OrdinalIgnoreCase);
                if (chkOptIn.Visible && rbtPreferred.Visible)
                {
                    contact.Preferred = rbtPreferred.Checked;
                    contact.OptIn = chkOptIn.Checked;
                }
                if(!string.IsNullOrEmpty(txtSMS.Text) || !ddlStatus.SelectedValue.IsIn("-1"))
                {
                    if (!string.IsNullOrEmpty(hdnId.Value))
                    {
                        contact.PlayerSMSID = Convert.ToInt64(hdnId.Value);
                        contact.UpdatedBy = _objSessionInfo.LoginName;
                        contact.UpdatedDate = DateTime.Now;
                        result = EnrollmentDAL.UpdateSms(contact);
                        if (rbtPreferred.Checked)
                        {
                            var enroll = (EnrollNewPlayer)this.Page;
                            enroll.SMSId = result;
                        }
                    }
                    else
                    {
                        contact.CreatedBy = _objSessionInfo.LoginName;
                        contact.CreatedDate = DateTime.Now;
                        if (Convert.ToInt64(ddlSMSType.SelectedValue) > 0)
                        {
                            result = EnrollmentDAL.InsertSms(contact);
                            if (rbtPreferred.Checked)
                            {
                                var enroll = (EnrollNewPlayer)this.Page;
                                enroll.SMSId = result;
                            }
                        }
                    }
                }
                
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Save", "ucPlayerSMS", ex.Message);
            }
            return result;
        }
        #endregion

        #region ""       ValidateControls         ""

        public string AddValidateType()
        {
            string result = "error";
            ddlSMSType.CssClass += " ValidationError";
            return result;

        }
        public string RemoveValidateType()
        {
            string result = "error";
            ddlSMSType.CssClass = ddlSMSType.CssClass.Replace("ValidationError", "");
            return result;

        }
        public string Validate()
        {
            var _out = string.Empty;
            try
            {
                var enroll = (EnrollNewPlayer)this.Page;
                bool SmsRequired = enroll.EnrollmentTypeFields.EnrollmentTypeFieldList.FirstOrDefault(x => x.FieldName == "SMS").IsRequired;

                var sb = new StringBuilder();
                var lbl = new Label();

                if (SmsRequired)
                {
                    if (FormValidator.IsDropdownSelected(ddlSMSType, lbl, "SMS Type"))
                    {
                        sb.Append(string.Format("{0}", ",SMS Type"));
                        ddlSMSType.CssClass += " ValidationError";
                    }
                    else
                    {
                        sb.Append(string.Format("{0}", string.Empty));
                        ddlSMSType.CssClass = ddlSMSType.CssClass.Replace("ValidationError", "");
                    }
                    if (!ddlStatus.SelectedValue.IsIn("4"))
                    {
                        if (FormValidator.IsRequired(txtSMS, lbl, "SMS Account"))
                        {
                            sb.Append(string.Format("{0}", ",SMS Account"));
                            txtSMS.CssClass += " ValidationError";
                        }

                    }
                    if (FormValidator.IsValidLong(txtSMS.Text, lbl, "SMS Account") && !string.IsNullOrEmpty(txtSMS.Text))
                    {
                        sb.Append(string.Format("{0}", ",SMS Account"));
                        txtSMS.CssClass += " ValidationError";
                    }
                    else
                    {
                        sb.Append(string.Format("{0}", string.Empty));
                        txtSMS.CssClass = txtSMS.CssClass.Replace("ValidationError", "");
                    }
                }
                else
                {
                    if (!string.IsNullOrEmpty(txtSMS.Text))
                    {
                        if (FormValidator.IsDropdownSelected(ddlSMSType, lbl, "SMS Type"))
                        {
                            sb.Append(string.Format("{0}", ",SMS Type"));
                            ddlSMSType.CssClass += " ValidationError";
                        }
                        else
                        {
                            sb.Append(string.Format("{0}", string.Empty));
                            ddlSMSType.CssClass = ddlSMSType.CssClass.Replace("ValidationError", "");
                        }
                        if (FormValidator.IsValidLong(txtSMS.Text, lbl, "SMS Account"))
                        {
                            sb.Append(string.Format("{0}", ",SMS Account"));
                            txtSMS.CssClass += " ValidationError";
                        }
                        else
                        {
                            sb.Append(string.Format("{0}", string.Empty));
                            txtSMS.CssClass = txtSMS.CssClass.Replace("ValidationError", "");
                        }
                        if (FormValidator.IsDropdownSelected(ddlStatus, lbl, "SMS Status"))
                        {
                            sb.Append(string.Format("{0}", ",SMS Status"));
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
                    txtSMS.CssClass += " ValidationError";
                }
                if (ddlStatus.SelectedValue.IsIn("4") && !string.IsNullOrEmpty(txtSMS.Text))
                {
                    sb.Append(string.Format("{0}", $",{ddlStatus.SelectedItem.Text} status cannot have SMS account."));
                    txtSMS.CssClass += " ValidationError";
                }

                _out = sb.ToString();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Validate", "ucPlayerSMS", ex.Message);
            }
            return (_out.Length > 1 ? _out : string.Empty);
        }
        private void Visiblility()
        {
            try
            {
                var enroll = (EnrollNewPlayer)this.Page;
                // Visiblity Permission
                bool SmsRequired = enroll.EnrollmentTypeFields.EnrollmentTypeFieldList.FirstOrDefault(x => x.FieldName == "SMS").IsRequired;

                lblreqSmsType.Visible = lblreqAccount.Visible  = SmsRequired;
                chkOptIn.Visible = rbtPreferred.Visible = enroll.OtherCriterias.EnableContactPreference;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Visiblility", "ucPlayerSMS", ex.Message);
            }
        }
        #endregion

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
                ErrorLoggerDAL.ErrorLog("ShowDelete", "ucPlayerSMS", ex.Message);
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
                ErrorLoggerDAL.ErrorLog("ShowOptInPrefferd", "ucPlayerSMS", ex.Message);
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
                    txtSMS.Text = string.Empty;
                }
                else if (ddlStatus.SelectedValue == AppConstants.FIVE)
                {
                    Prefered.Checked = false;
                    chkOptIn.Checked = false;
                }
            }
        }
    }
    #endregion
}
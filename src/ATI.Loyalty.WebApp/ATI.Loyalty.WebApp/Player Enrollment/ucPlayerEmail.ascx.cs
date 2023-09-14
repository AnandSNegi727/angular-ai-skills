using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using ATI.Loyalty.WebApp.Business;
using System.Text;
using ATI.Loyalty.WebApp.Utitlity;
using ATI.Loyalty.WebApp.Entity;
using System.Drawing;
using Entity;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Common.Shared.EnrollmentDefaultEnums;
using ATI.Loyalty.WebApp.App_Constants;
using ATI.Loyalty.Models.Enums.Player.ContactInformation;
using System.Reflection;
using ATI.Loyalty.WebApp.Entity.Enums;
using ATI.Loyalty.WebApp.Business.DAL;
using static ATI.Loyalty.WebApp.App_Constants.AppConstants;

namespace ATI.Loyalty.WebApp.Player_Enrollment
{
    public partial class ucPlayerEmail : System.Web.UI.UserControl
    {
        private const string SECONDARY_AUTH_CONFIG_CODE = "SecondaryUserAuthorization";        

        private SessionInfo _objSessionInfo = new SessionInfo();
        public RadioButton Prefered { get { return rbtPerferred; } }
        public CheckBox OptIn { get { return chkOptIn; } }
        public HiddenField HdnId { get { return hdnId; } }
        public HiddenField HdnContactVerificationId { get { return hdnContactVerificationId; } }
        public DropDownList DropDownType { get { return ddlEmailType; } }
        public DropDownList DropDownStatus { get { return ddlStatus; } }
        public TextBox EmailAddress { get { return txtEmailAddress; } }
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
                ErrorLoggerDAL.ErrorLog("Page_Load", "ucPlayerEmail", ex.Message);
            }
        }

        public void BindData(long propertyId = 0)
        {
            try
            {
                DataSet ds;
                propertyId = propertyId == 0 ? Convert.ToInt64(Session["DefaultProp"]) : propertyId;
                ds = EnrollmentDAL.GetEmailTypeList(propertyId, null);
                ViewState[GlobalConstants.EMAIL_TYPE] = ds;
                BindDropDown(ddlEmailType, ds.Tables[0], "EmailTypeID", "EmailType");
                ds = EnrollmentDAL.GetContactTypeStatus();
                ds.Tables[0].DefaultView.Sort = AppConstants.ID_SortOrderASC;
                var dataSource = ds.Tables[0].DefaultView.ToTable();
                BindDropDown(ddlStatus, dataSource, GlobalConstants.ID, GlobalConstants.DESCRIPTION);
                PlayerAddressFieldVisiblity();
                var enroll = (EnrollNewPlayer)this.Page;
                chkOptIn.Checked = enroll.OtherCriterias.DefaultOptIn;

                SetContactVerificationOnPostbackBind();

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
                    BindDefaultEmail();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindData", "ucPlayerEmail", ex.Message);
            }
        }

        public void BindDefaultEmail()
        {
            try
            {
                var enroll = (EnrollNewPlayer)this.Page;

                foreach (var enrollmentDefault in enroll.EnrollmentDefaultList)
                {
                    switch (enrollmentDefault.EnrollmentDefaultKey.StringParseToEnum(EnrollmentDefaultEnums.None))
                    {
                        case EnrollmentDefaultEnums.EmailType:
                            if (enrollmentDefault.Active)
                            {
                                DataSet emailTypeDSet = (DataSet)ViewState[GlobalConstants.EMAIL_TYPE];
                                if (emailTypeDSet.HasData())
                                {
                                    var rowCol = emailTypeDSet.Tables[0].AsEnumerable();
                                    var SelectedValue = (from r in rowCol
                                                         where r.Field<System.Int64>(GlobalConstants.EMAIL_TYPE_MASTER_ID) == enrollmentDefault.EnrollmentDefaultValue
                                                         select r).FirstOrDefault();
                                    if(SelectedValue != null)
                                    {
                                        ddlEmailType.SelectedValue = DBUtil.Parse<Int64>(SelectedValue[GlobalConstants.EMAIL_TYPE_ID]).ToString();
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
            ddlEmailType.CssClass += " ValidationError";
            return result;

        }
        public string RemoveValidateType()
        {
            string result = "error";
            ddlEmailType.CssClass = ddlEmailType.CssClass.Replace("ValidationError", "");
            return result;

        }

        public string Validate()
        {
            var _out = string.Empty;
            try
            {
                var enroll = (EnrollNewPlayer)this.Page;
                bool EmailRequired = enroll.EnrollmentTypeFields.EnrollmentTypeFieldList.FirstOrDefault(x => x.FieldName == "Email address").IsRequired;

                var sb = new StringBuilder();
                var lbl = new Label();

                if (EmailRequired)
                {
                    if (FormValidator.IsDropdownSelected(ddlEmailType, lbl, "Email Type"))
                    {
                        sb.Append(string.Format("{0}", ",Email Type"));
                        ddlEmailType.CssClass += " ValidationError";
                    }
                    else
                    {
                        sb.Append(string.Format("{0}", string.Empty));
                        ddlEmailType.CssClass = ddlEmailType.CssClass.Replace("ValidationError", "");
                    }

                   // if (!(ddlStatus.SelectedItem.Text.ToLower() == "refused" || ddlStatus.SelectedItem.Text.ToLower() == "none provided"))
                    if (!(ddlStatus.SelectedValue == "1" || ddlStatus.SelectedValue == "4"))
                    {
                        if (FormValidator.IsRequired(txtEmailAddress, lbl, "Email Address"))
                        {
                            sb.Append(string.Format("{0}", ",Email Address"));
                            txtEmailAddress.CssClass += " ValidationError";
                        }
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(txtEmailAddress.Text) && FormValidator.IsValidSpecificEmail(txtEmailAddress.Text, lbl, "Email Address"))
                        {
                            sb.Append(string.Format("{0}", ",Invalid Email Address"));
                            txtEmailAddress.CssClass += " ValidationError";
                        }
                        else
                        {
                            sb.Append(string.Format("{0}", string.Empty));
                            txtEmailAddress.CssClass = txtEmailAddress.CssClass.Replace("ValidationError", "");
                        }
                    }
                }
                else
                {
                    if (!string.IsNullOrEmpty(txtEmailAddress.Text))
                    {
                        if (FormValidator.IsDropdownSelected(ddlEmailType, lbl, "Email Type"))
                        {
                            sb.Append(string.Format("{0}", ",Email Type"));
                            ddlEmailType.CssClass += " ValidationError";
                        }
                        else
                        {
                            sb.Append(string.Format("{0}", string.Empty));
                            ddlEmailType.CssClass = ddlEmailType.CssClass.Replace("ValidationError", "");
                        }
                        if (FormValidator.IsValidSpecificEmail(txtEmailAddress.Text, lbl, "Email Address"))
                        {
                            sb.Append(string.Format("{0}", ",Invalid Email Address"));
                            txtEmailAddress.CssClass += " ValidationError";
                        }
                        else
                        {
                            sb.Append(string.Format("{0}", string.Empty));
                            txtEmailAddress.CssClass = txtEmailAddress.CssClass.Replace("ValidationError", "");
                        }

                        if (FormValidator.IsDropdownSelected(ddlStatus, lbl, "Email Status"))
                        {
                            sb.Append(string.Format("{0}", ",Email Status"));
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
                    txtEmailAddress.CssClass += " ValidationError";
                }
                if (ddlStatus.SelectedValue.IsIn("4") && !string.IsNullOrEmpty(txtEmailAddress.Text))
                {
                    sb.Append(string.Format("{0}", $",{ddlStatus.SelectedItem.Text} status cannot have Email account."));
                    txtEmailAddress.CssClass += " ValidationError";
                }

                _out = sb.ToString();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Validate", "ucPlayerEmail", ex.Message);
            }
            return (_out.Length > 1 ? _out : string.Empty);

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
                ErrorLoggerDAL.ErrorLog("BindDropDown", "ucPlayerEmail", ex.ToString());
            }
        }

        public void BindEmail(PlayerEmail objEmail)
        {
            try
            {
                hdnContactVerificationId.Value = objEmail.ContactVerificationStatusId.ToString();
                if (StaticGlobalInfo.objConfigInfo.ENABLECONTACTVERIFICATION)
                {
                    SetContactVerificationIconEmail();
                }                    
                hdnId.Value = Convert.ToString(objEmail.ID);
                chkOptIn.Checked = objEmail.OptIn;
                rbtPerferred.Checked = Convert.ToBoolean(objEmail.Preferred);
                ddlEmailType.SelectedValue = objEmail.EmailTypeId.ToString();
                txtEmailAddress.Text = Convert.ToString(objEmail.EmailAddress);
                ddlStatus.SelectedValue = Convert.ToString(objEmail.ContactStatusTypeID);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindEmail", "ucPlayerEmail", ex.Message);
            }
        }

        private void SetContactVerificationOnPostbackBind()
        {            
            if (StaticGlobalInfo.objConfigInfo.ENABLECONTACTVERIFICATION)
            {
                var enroll = (EnrollNewPlayer)this.Page;
                string ControlId = ID.Replace("ucPlayerEmail", string.Empty).Replace('_', '-');
                KeyValuePair<Guid, long> playerEmailAddressId = enroll.EmailIds.Where(x => x.Key.ToString().Equals(ControlId)).FirstOrDefault();
                var playerEmailAddress = enroll.PlayerEmailAddressesViewState.Where(x => x.ID == playerEmailAddressId.Value).FirstOrDefault();
                if (playerEmailAddress != null)
                {
                    hdnContactVerificationId.Value = playerEmailAddress.ContactVerificationStatusId.ToString();
                }

                SetContactVerificationIconEmail();
            }
        }

        private void SetContactVerificationIconEmail()
        {
            try
            {
                ContactVerificationStatusDAL contactVerificationStatusDAL = new ContactVerificationStatusDAL();
                List<ContactVerificationStatus> contactVerificationStatuses = contactVerificationStatusDAL.GetAllContactVerificationStatus();
                var status  = contactVerificationStatuses.Where(x => x.Id == Convert.ToByte(hdnContactVerificationId.Value))?.FirstOrDefault();
                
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

        public bool IsEmailChanged(PlayerEmail playerEmail)
        {
            bool isChanged = false;
            try
            {
                if (playerEmail != null && (playerEmail.EmailAddress.Trim() != txtEmailAddress.Text.Trim()))
                {
                    isChanged = true;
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
            byte ContactVerificationStatusId = (int)ContactVerificationStatusEnum.NOTVERIFIED; ;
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
                PlayerEmail playerEmail = new PlayerEmail();
                playerEmail.PlayerId = playerId;
                playerEmail.EmailAddress = Convert.ToString(txtEmailAddress.Text);
                playerEmail.EmailTypeId = Convert.ToInt64(ddlEmailType.SelectedValue);
                playerEmail.Active = true;
                playerEmail.ContactStatusTypeID = Convert.ToInt64(ddlStatus.SelectedValue);
                playerEmail.Primary = true;
                playerEmail.ContactVerificationStatusId = GetContactVerificationStatusId();                   
                playerEmail.authorizerID = Session[SECONDARY_AUTH_CONFIG_CODE] != null ? Session[SECONDARY_AUTH_CONFIG_CODE].ToString() : _objSessionInfo.LoginName;
                playerEmail.ExcludeEmail = ddlStatus.SelectedItem.Text.Equals(ContactStatusTypeEnum.RefusedNoneProvided.GetDisplayName(), StringComparison.OrdinalIgnoreCase);
                playerEmail.BadEmail = ddlStatus.SelectedItem.Text.Equals(ContactStatusTypeEnum.Bad.GetDisplayName(), StringComparison.OrdinalIgnoreCase);
                if (chkOptIn.Visible && rbtPerferred.Visible)
                {
                    playerEmail.Preferred = rbtPerferred.Checked;
                    playerEmail.OptIn = chkOptIn.Checked;
                }
                if(!string.IsNullOrEmpty(playerEmail.EmailAddress) || !ddlStatus.SelectedValue.IsIn("-1"))
                {
                    if (!string.IsNullOrEmpty(hdnId.Value))
                    {
                        playerEmail.UpdatedBy = _objSessionInfo.LoginName;
                        playerEmail.UpdatedDate = DateTime.Now;
                        playerEmail.ID = Convert.ToInt64(hdnId.Value);
                        playerEmail.sourcePropertyID = Session["DefaultProp"] != null ? Convert.ToInt64(Session["DefaultProp"]) : (long?)null;
                        playerEmail.userId = _objSessionInfo.LoginName;
                        result = EnrollmentDAL.UpdateEmail(playerEmail);
                        if (rbtPerferred.Checked)
                        {
                            var enroll = (EnrollNewPlayer)this.Page;
                            enroll.EmailId = result;
                        }
                    }
                    else
                    {
                        playerEmail.CreatedBy = _objSessionInfo.LoginName;
                        playerEmail.CreatedDate = DateTime.Now;
                        playerEmail.sourcePropertyID = Session["DefaultProp"] != null ? Convert.ToInt64(Session["DefaultProp"]) : (long?)null;
                        playerEmail.userId = _objSessionInfo.LoginName;
                        if (Convert.ToInt64(ddlEmailType.SelectedValue) > 0)
                        {
                            result = EnrollmentDAL.InsertEmail(playerEmail);
                            if (rbtPerferred.Checked)
                            {
                                var enroll = (EnrollNewPlayer)this.Page;
                                enroll.EmailId = result;
                            }
                        }
                    }
                }
                
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Save", "ucPlayerEmail", ex.Message);
            }
            return result;
        }


        private void PlayerAddressFieldVisiblity()
        {
            try
            {
                var enroll = (EnrollNewPlayer)this.Page;
                // Visiblity Permission            
                bool EmailRequired = enroll.EnrollmentTypeFields.EnrollmentTypeFieldList.FirstOrDefault(x => x.FieldName == "Email address").IsRequired;
                // Required message on Permission based
                reqEmailType.Visible = reqEmailAddress.Visible = reqStatus.Visible = EmailRequired;
                chkOptIn.Visible = rbtPerferred.Visible = enroll.OtherCriterias.EnableContactPreference;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("PlayerAddressFieldVisiblity", "ucPlayerEmail", ex.Message);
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
                ErrorLoggerDAL.ErrorLog("ShowDelete", "ucPlayerEmail", ex.Message);
            }
        }

        public void ShowOptInPrefferd()
        {
            try
            {
                rbtPerferred.Checked = true;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ShowOptInPrefferd", "ucPlayerEmail", ex.Message);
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
                    txtEmailAddress.Text = string.Empty;
                }
                else if (ddlStatus.SelectedValue == AppConstants.FIVE)
                {
                    chkOptIn.Checked = false;
                    Prefered.Checked = false;
                }
            }
        }


        public PlayerEmail GetEmail()
        {
            PlayerEmail objPlayerEmail = new PlayerEmail();
            try
            {
                objPlayerEmail.ID = string.IsNullOrEmpty(hdnId.Value) ? 0 : Convert.ToInt64(hdnId.Value);
                objPlayerEmail.OptIn = chkOptIn.Checked;
                objPlayerEmail.Preferred = rbtPerferred.Checked;
                objPlayerEmail.EmailTypeId = Convert.ToInt64(ddlEmailType.SelectedValue);
                string EmailTypeDesc = GetEmailTypeName(objPlayerEmail.EmailTypeId);
                objPlayerEmail.EmailTypeDesc = string.IsNullOrWhiteSpace(EmailTypeDesc) ? ddlEmailType.SelectedItem.Text : EmailTypeDesc;
                objPlayerEmail.EmailAddress = txtEmailAddress.Text;
                objPlayerEmail.ContactStatusTypeID = Convert.ToInt64(ddlStatus.SelectedValue);               
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
            return objPlayerEmail;
        }

        public string GetEmailTypeName(long EmailTypeId)
        {
            string EmailTypeDesc = string.Empty;
            DataSet emailTypeDSet = (DataSet)ViewState[GlobalConstants.EMAIL_TYPE];
            if (emailTypeDSet.HasData())
            {
                var rowCol = emailTypeDSet.Tables[0].AsEnumerable();
                var SelectedValue = (from r in rowCol
                                     where r.Field<System.Int64>(GlobalConstants.EMAIL_TYPE_ID) == EmailTypeId
                                     select r).FirstOrDefault();
                if (SelectedValue != null)
                {
                    EmailTypeDesc = DBUtil.Parse<string>(SelectedValue[GlobalConstants.EMAIL_TYPE_DESC]).ToString();
                }
            }
            return EmailTypeDesc;
        }

    }
}
using System;
using System.Web.UI.WebControls;
using System.Data;
using ATI.Loyalty.WebApp.Business;
using System.Text;
using ATI.Loyalty.WebApp.Utitlity;
using Entity;
using ATI.Loyalty.WebApp.Entity;
using System.Linq;
using System.Drawing;
using System.Collections.Generic;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Common.Shared.EnrollmentDefaultEnums;
using ATI.Loyalty.WebApp.App_Constants;
using ATI.Loyalty.Models.Enums.Player.ContactInformation;

namespace ATI.Loyalty.WebApp.Player_Enrollment
{
    #region ""      Player SocialClass           ""
    public partial class ucPlayerSocial : System.Web.UI.UserControl
    {
        private SessionInfo _objSessionInfo = new SessionInfo();
        public RadioButton Prefered { get { return rbtPreferred; } }
        public CheckBox OptIn { get { return chkOptIn; } }
        public HiddenField HdnId { get { return hdnId; } }
        public DropDownList DropDownType { get { return ddlSocialType; } }
        public DropDownList DropDownStatus { get { return ddlStatus; } }
        public TextBox SocialAccount { get { return txtSocialAccount; } }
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
                ErrorLoggerDAL.ErrorLog("Page_Load", "ucPlayerSocial", ex.Message);
            }
        }

        #region ""     BindSocialtypeDropDown        ""
        public void BindData(bool hideBad)
        {
            try
            {
                //if (!Request.QueryString.AllKeys.Contains("Mode") || hideBad)
                //    chkBad.Visible = false;
                DataSet ds;
                ds = EnrollmentDAL.GetSocialTypeList();
                ViewState[GlobalConstants.SOCIAL_TYPE] = ds;
                BindDropDown(ddlSocialType, ds.Tables[0], "SocialTypeID", "SocialType");
                ds = EnrollmentDAL.GetContactTypeStatus();
                ds.Tables[0].DefaultView.Sort = AppConstants.ID_SortOrderASC;
                var dataSource = ds.Tables[0].DefaultView.ToTable();
                BindDropDown(ddlStatus, dataSource, GlobalConstants.ID, GlobalConstants.DESCRIPTION);
                Visiblility();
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
                    BindDefaultSocialNetoworkType();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindData", "ucPlayerSocial", ex.Message);
            }
        }

        public void BindDefaultSocialNetoworkType()
        {
            try
            {
                var enroll = (EnrollNewPlayer)this.Page;

                foreach (var enrollmentDefault in enroll.EnrollmentDefaultList)
                {
                    switch (enrollmentDefault.EnrollmentDefaultKey.StringParseToEnum(EnrollmentDefaultEnums.None))
                    {
                        case EnrollmentDefaultEnums.SocialNetworkType:
                            if (enrollmentDefault.Active)
                            {
                                DataSet smsTypeDSet = (DataSet)ViewState[GlobalConstants.SOCIAL_TYPE];
                                if (smsTypeDSet.HasData())
                                {
                                    var rowCol = smsTypeDSet.Tables[0].AsEnumerable();
                                    var SelectedValue = (from r in rowCol
                                                         where r.Field<System.Int64>(GlobalConstants.SOCIAL_TYPE_ID) == enrollmentDefault.EnrollmentDefaultValue
                                                         select r).FirstOrDefault();
                                    if(SelectedValue != null)
                                    {
                                        ddlSocialType.SelectedValue = DBUtil.Parse<Int64>(SelectedValue[GlobalConstants.SOCIAL_TYPE_ID]).ToString();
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
                ErrorLoggerDAL.ErrorLog("BindDropDown", "ucPlayerSocial", ex.Message);
            }
        }
        #endregion

        #region ""        SaveSocialPlayer           ""
        public void BindSocialPlayer(ContactSocial contact)
        {
            try
            {
                hdnId.Value = Convert.ToString(contact.PlayerSocialID);
                chkOptIn.Checked = contact.OptIn;
                rbtPreferred.Checked = Convert.ToBoolean(contact.Preferred);
                ddlSocialType.SelectedValue = contact.SocialTypeID.ToString();
                txtSocialAccount.Text = contact.AccountIdentifier;
                ddlStatus.SelectedValue = contact.ContactStatusTypeID.ToString();
                //chkBad.Checked = contact.BadSocial;
                //chkBad.Visible = true;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindSocialPlayer", "ucPlayerSocial", ex.Message);
            }
        }
        public long Save(long playerId)
        {
            long result = 0;
            try
            {
                ContactSocial contact = new ContactSocial();

                contact.PlayerID = playerId;
                contact.SocialTypeID = Convert.ToInt32(ddlSocialType.SelectedValue);
                contact.AccountIdentifier = txtSocialAccount.Text;
                contact.Status = true;
                contact.Primary = true;
                contact.ContactStatusTypeID = Convert.ToInt64(ddlStatus.SelectedValue);
                contact.BadSocial = ddlStatus.SelectedItem.Text.Equals(ContactStatusTypeEnum.Bad.GetDisplayName(), StringComparison.OrdinalIgnoreCase);
                if (chkOptIn.Visible && rbtPreferred.Visible)
                {
                    contact.OptIn = chkOptIn.Checked;
                    contact.Preferred = rbtPreferred.Checked;
                }
                if(!string.IsNullOrEmpty(contact.AccountIdentifier) || !ddlStatus.SelectedValue.IsIn("-1"))
                {
                    if (!string.IsNullOrEmpty(hdnId.Value))
                    {
                        //contact.BadSocial = chkBad.Checked;
                        contact.PlayerSocialID = Convert.ToInt64(hdnId.Value);
                        contact.UpdatedBy = _objSessionInfo.LoginName;
                        contact.UpdatedDate = DateTime.Now;
                        result = EnrollmentDAL.UpdateSocial(contact);

                        if (rbtPreferred.Checked)
                        {
                            var enroll = (EnrollNewPlayer)this.Page;
                            enroll.SocialId = result;
                        }
                    }
                    else
                    {
                        contact.CreatedBy = _objSessionInfo.LoginName;
                        contact.CreatedDate = DateTime.Now;
                        if (Convert.ToInt64(ddlSocialType.SelectedValue) > 0)
                        {
                            result = EnrollmentDAL.InsertSocial(contact);
                            if (rbtPreferred.Checked)
                            {
                                var enroll = (EnrollNewPlayer)this.Page;
                                enroll.SocialId = result;
                            }
                        }
                    }
                }           
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Save", "ucPlayerSocial", ex.Message);
            }
            return result;

        }
        #endregion

        #region ""        ValidateControls           ""

        public string AddValidateType()
        {
            string result = "error";
            ddlSocialType.CssClass += " ValidationError";
            return result;

        }
        public string RemoveValidateType()
        {
            string result = "error";
            ddlSocialType.CssClass = ddlSocialType.CssClass.Replace("ValidationError", "");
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
                bool SocialIsRequired = enroll.EnrollmentTypeFields.EnrollmentTypeFieldList.FirstOrDefault(x => x.FieldName == "Social Network").IsRequired;

                if (SocialIsRequired)
                {
                    if (FormValidator.IsDropdownSelected(ddlSocialType, lbl, "Social Type"))
                    {
                        sb.Append(string.Format("{0}", ",Social Type"));
                        ddlSocialType.CssClass += " ValidationError";
                    }
                    else
                    {
                        sb.Append(string.Format("{0}", string.Empty));
                        ddlSocialType.CssClass = ddlSocialType.CssClass.Replace("ValidationError", "");
                    }

                    if (!ddlStatus.SelectedValue.IsIn("4") && FormValidator.IsRequired(txtSocialAccount, lbl, "Social Account"))
                    {
                        sb.Append(string.Format("{0}", ",Social Account"));
                        txtSocialAccount.CssClass += " ValidationError";
                    }
                    if (FormValidator.IsRequired(txtSocialAccount, lbl, "Account") && !string.IsNullOrEmpty(txtSocialAccount.Text))
                    {
                        sb.Append(string.Format("{0}", ",Social Account"));
                        txtSocialAccount.CssClass += " ValidationError";
                    }
                    else
                    {
                        sb.Append(string.Format("{0}", string.Empty));
                        txtSocialAccount.CssClass = txtSocialAccount.CssClass.Replace("ValidationError", "");
                    }
                }
                else
                {
                    if (!string.IsNullOrEmpty(txtSocialAccount.Text))
                    {
                        if (FormValidator.IsDropdownSelected(ddlSocialType, lbl, "Social Type"))
                        {
                            sb.Append(string.Format("{0}", ",Social Type"));
                            ddlSocialType.CssClass += " ValidationError";
                        }
                        else
                        {
                            sb.Append(string.Format("{0}", string.Empty));
                            ddlSocialType.CssClass = ddlSocialType.CssClass.Replace("ValidationError", "");
                        }
                        if (FormValidator.IsDropdownSelected(ddlStatus, lbl, "Social Status"))
                        {
                            sb.Append(string.Format("{0}", ",Social Status"));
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
                    txtSocialAccount.CssClass += " ValidationError";
                }

                if (ddlStatus.SelectedValue.IsIn("4") && !string.IsNullOrEmpty(txtSocialAccount.Text))
                {
                    sb.Append(string.Format("{0}", $",{ddlStatus.SelectedItem.Text} status cannot have Social account."));
                    txtSocialAccount.CssClass += " ValidationError";
                }
                _out = sb.ToString();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Validate", "ucPlayerSocial", ex.Message);
            }
            return (_out.Length > 1 ? _out : string.Empty);
        }
        private void Visiblility()
        {
            try
            {
                var enroll = (EnrollNewPlayer)this.Page;
                bool SocialRequired = enroll.EnrollmentTypeFields.EnrollmentTypeFieldList.FirstOrDefault(x => x.FieldName == "Social Network").IsRequired;
                chkOptIn.Visible = rbtPreferred.Visible = enroll.OtherCriterias.EnableContactPreference;
                if (SocialRequired)
                {
                    lblreqSocailType.Visible = true;
                    lblreqAccount.Visible = true;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Visiblility", "ucPlayerSocial", ex.Message);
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
                ErrorLoggerDAL.ErrorLog("ShowDelete", "ucPlayerSocial", ex.Message);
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
                ErrorLoggerDAL.ErrorLog("ShowOptInPrefferd", "ucPlayerSocial", ex.Message);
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
                    txtSocialAccount.Text = string.Empty;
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
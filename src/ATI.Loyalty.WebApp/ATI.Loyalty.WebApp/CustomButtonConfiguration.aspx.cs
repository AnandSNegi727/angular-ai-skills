using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.UI;
using System.Text.RegularExpressions;
using ATI.Loyalty.Common.Business.Manager.Class;
using ATI.Loyalty.Common.Business.Manager.Interface;
using BUSINESS.Manager;
using Entity;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Utitlity;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.Common.Shared;
using Infragistics.Web.UI.ListControls;
using ATI.Loyalty.WebApp.CommonBase;

namespace ATI.Loyalty.WebApp
{
    public partial class CustomButtonConfiguration : BasePage
    {
        EnrollmentConfigurationManager objEnrollmentConfManager = new EnrollmentConfigurationManager();
        CustomButtonConfigurationManager _CustomButtonConfigManager = new CustomButtonConfigurationManager();
        private SessionInfo _objSessionInfo;
        ICustomContentExclusionManager _exclusionManager;
        GroupPermissionInfo groupPermission = null;


        private enum ActiveFilter
        {
            Active,
            Inactive,
            All
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserSessionData"] != null)
                _objSessionInfo = (SessionInfo)Session["UserSessionData"];
            if (this.ValidatePageOnInitialization("VIEW_CUSTOMBUTTONCONFIGURATION", "Custom Button Configuration", ref _objSessionInfo, ref groupPermission, CommonPopup))
            {

                if (!IsPostBack)
                {
                    BindProperty();
                    hidActiveFilter.Value = ActiveFilter.Active.ToString();
                    BindSideList(null);
                    //BindControl();
                }
            }
        }
        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }
        private void BindSideList(CustomButtonConfigurationEntity objCustom)
        {
            try
            {
                if (objCustom == null)
                {
                    objCustom = new CustomButtonConfigurationEntity();

                }
                if (ddlStatus.SelectedItem.Text == ActiveFilter.Active.ToString())
                {
                    objCustom.Active = true;
                }
                else if (ddlStatus.SelectedItem.Text == ActiveFilter.Inactive.ToString())
                {
                    objCustom.Active = false;
                }
                else if (ddlStatus.SelectedItem.Text == ActiveFilter.All.ToString())
                {
                    objCustom.Active = null;
                }

                var data = _CustomButtonConfigManager.GetCustomButtonDetail(objCustom);
                lstCustomContent.DataSource = data;
                lstCustomContent.DataTextField = "Name";
                lstCustomContent.DataValueField = "ID";
                lstCustomContent.DataBind();

                lstCustomContent.SelectedIndex = 0;
                BindControl(Convert.ToInt64(lstCustomContent.SelectedValue));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindSideList", "CustomButtonConfiguration", ex.Message);
            }
        }


        void BindProperty()
        {
            try
            {
                DataSet dsAllActiveProperty;
                dsAllActiveProperty = objEnrollmentConfManager.GetAllActiveProperties();

                ddlProperty.DataSource = dsAllActiveProperty;
                ddlProperty.TextField = "PropertyName";
                ddlProperty.ValueField = "PropertyID";
                ddlProperty.DataBind();
                ddlProperty.CurrentValue = string.Empty;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindProperty", "CustomButtonConfiguration", ex.Message);
            }
        }

        protected void lstCustom_SelectedIndexChanged(object sender, EventArgs e)
        {
            ClearControls();
            BindControl(Convert.ToInt64(lstCustomContent.SelectedValue));
        }

        void BindControl(long ContentID = 1)
        {
            try
            {
                lstCustomContent.SelectedValue = ContentID.ToString();
                CustomButtonConfigurationEntity _customButtonConfigEntity = new CustomButtonConfigurationEntity();
                _customButtonConfigEntity.ID = ContentID;
                _customButtonConfigEntity = _CustomButtonConfigManager.GetCustomButtonDetail(_customButtonConfigEntity)[0];

                txtCustomBtnName.Text = _customButtonConfigEntity.Name;
                txtDisplayBtnName.Text = _customButtonConfigEntity.DisplayName;
                txtURL.Text = _customButtonConfigEntity.URL;
                chkEnable.Checked = _customButtonConfigEntity.Active == true ? true : false;
                chkFunctionMenu.Checked = _customButtonConfigEntity.MenuOption == true ? true : false;
                chkPlayerDashboard.Checked = _customButtonConfigEntity.Dashboard == true ? true : false;
                chkUniversalPlayerID.Checked = _customButtonConfigEntity.UniversalPlayerID == true ? true : false;
                chkSecurity.Checked = _customButtonConfigEntity.UserSecurityGroups == true ? true : false;
                chkUserID.Checked = _customButtonConfigEntity.UserID == true ? true : false;
                chkUserAssociotions.Checked = _customButtonConfigEntity.UserProperties == true ? true : false;
                chkPropertyDefault.Checked = _customButtonConfigEntity.UserDefaultProperty == true ? true : false;
                chkProperty.Checked = _customButtonConfigEntity.SelectedProperties.Count() > 0 ? true : false;
                ddlProperty.Enabled = _customButtonConfigEntity.SelectedProperties.Count() > 0 ? true : false;
                chkIsChrome.Checked = _customButtonConfigEntity.IsChrome ?? false;
                foreach (var item in _customButtonConfigEntity.SelectedProperties.Split(','))
                {
                    DropDownItem obj = ddlProperty.Items.FindItemByValue(item);
                    if (obj != null)
                        obj.Selected = true;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindControl", "CustomButtonConfiguration", ex.Message);
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ClearControls();
            if (string.IsNullOrEmpty(Convert.ToString(lstCustomContent.SelectedValue)))
                BindControl();
            else
                BindControl(Convert.ToInt64(lstCustomContent.SelectedValue));
        }

        private void ClearControls()
        {
            txtCustomBtnName.Text = string.Empty;
            txtDisplayBtnName.Text = string.Empty;
            txtURL.Text = string.Empty;
            chkEnable.Checked = false;
            chkFunctionMenu.Checked = false;
            chkPlayerDashboard.Checked = false;
            txtUniversalPlayerID.Text = string.Empty;
            chkSecurity.Checked = false;
            chkUserID.Checked = false;
            chkUserAssociotions.Checked = false;
            chkPropertyDefault.Checked = false;
            chkProperty.Checked = false;
            BindProperty();
            chkUniversalPlayerID.Checked = false;
            lblErrorMsg.Text = string.Empty;
            ddlProperty.Enabled = false;
            chkIsChrome.Checked = false;
        }


        protected void btnSave_Click(object sender, EventArgs e)
        {
            lblErrorMsg.Text = "";
            if (Validate())
            {
                long result = 0;
                CustomButtonConfigurationEntity _customButtonConfigEntity = new CustomButtonConfigurationEntity();
                try
                {
                    StringBuilder SelectedPropertyId = new StringBuilder();
                    foreach (var item in ddlProperty.Items.Cast<DropDownItem>().Where(li => li.Selected))
                    {
                        SelectedPropertyId.Append(item.Value + ",");
                    }
                    _customButtonConfigEntity.ID = Convert.ToInt64(lstCustomContent.SelectedValue);
                    _customButtonConfigEntity.Name = txtCustomBtnName.Text;
                    _customButtonConfigEntity.DisplayName = txtDisplayBtnName.Text;
                    _customButtonConfigEntity.URL = txtURL.Text;
                    _customButtonConfigEntity.Active = chkEnable.Checked;
                    _customButtonConfigEntity.MenuOption = chkFunctionMenu.Checked;
                    _customButtonConfigEntity.Dashboard = chkPlayerDashboard.Checked;
                    _customButtonConfigEntity.UniversalPlayerID = chkUniversalPlayerID.Checked;
                    _customButtonConfigEntity.UserSecurityGroups = chkSecurity.Checked;
                    _customButtonConfigEntity.UserID = chkUserID.Checked;
                    _customButtonConfigEntity.UserProperties = chkUserAssociotions.Checked;
                    _customButtonConfigEntity.UserDefaultProperty = chkPropertyDefault.Checked;
                    if (chkProperty.Checked)
                        _customButtonConfigEntity.SelectedProperties = SelectedPropertyId.ToString();
                    else
                        _customButtonConfigEntity.SelectedProperties = string.Empty;
                    _customButtonConfigEntity.UpdatedBy = _objSessionInfo.LoginName;
                    _customButtonConfigEntity.UpdatedDate = DateTime.Now;
                    _customButtonConfigEntity.IsChrome = chkIsChrome.Checked;

                    result = _CustomButtonConfigManager.UpdateCustomButtonConfig(_customButtonConfigEntity);

                    if (result > 0)
                    {
                        ClearControls();
                        BindSideList(null);
                        BindControl(_customButtonConfigEntity.ID);

                        lblErrorMsg.Text = "Successfully Updated";
                        lblErrorMsg.ForeColor = System.Drawing.Color.Green;
                    }
                    else if (result == -1)
                    {
                        lblErrorMsg.Text = "Custom Button With Same Display Name Already exists.";
                        lblErrorMsg.ForeColor = System.Drawing.Color.Red;
                        //unique display name is required
                    }
                }
                catch (Exception ex)
                {
                    ErrorLoggerDAL.ErrorLog("btnSave_Click", "CustomButtonConfiguration", ex.Message);
                }
            }
            else
            {
                lblErrorMsg.ForeColor = System.Drawing.Color.Red;
            }
        }

        protected void chkProperty_Checked(object sender, EventArgs e)
        {
            if (chkProperty.Checked == true)
            {
                ddlProperty.Enabled = true;
            }
            else
            {
                ddlProperty.Enabled = false;
            }
        }

        private new bool Validate()
        {
            lblErrorMsg.Text = string.Empty;

            txtDisplayBtnName.Text = txtDisplayBtnName.Text.Trim();
            txtURL.Text = txtURL.Text.Trim();
            txtUniversalPlayerID.Text = txtUniversalPlayerID.Text.Trim();

            if (lstCustomContent.SelectedIndex == -1)
            {
                lblErrorMsg.Text = "Please select Custom Content";
                return false;
            }
            if (FormValidator.IsRequired(txtDisplayBtnName, lblErrorMsg, "Custom Button Display Name")) return false;
            if (FormValidator.IsRequired(txtURL, lblErrorMsg, "URL")) return false;
            if (txtURL.Text.ToLower().Contains("https") || txtURL.Text.ToLower().Contains("http") || !IsUrlValid(txtURL.Text))
            {
                lblErrorMsg.Text = "Invalid URL";
                return false;
            }

            StringBuilder SelectedPropertyId = new StringBuilder();
            foreach (var item in ddlProperty.Items.Cast<DropDownItem>().Where(li => li.Selected))
            {
                SelectedPropertyId.Append(item.Value + ",");
            }

            if (chkProperty.Checked && (SelectedPropertyId.ToString() == string.Empty || SelectedPropertyId.ToString() == "0,"))
            {
                lblErrorMsg.Text = "Atleast one property must be selected";
                return false;
            }

            if (txtDisplayBtnName.Text.Length > 100)
            {
                lblErrorMsg.Text = "Custom Button Display Name must not be greater than 100 characters";
                return false;
            }

            return true;
        }

        private bool IsUrlValid(string url)
        {


            const string pattern = @"^(([a-z0-9-]+\.)+[a-z]{2,6}|((25[0-5]|2[0-4][0-9]|[01]?[0-9]?[0-9])\.){3}(25[0-5]|2[0-4][0-9]|[01]?[0-9]?[0-9]))(:(6553[0-5]|655[0-2]\\d|65[0-4]\\d{2}|6[0-4]\d{3}|[1-5]\d{4}|[1-9]\d{0,3}))?(/[\w/.]*)?$";

            Regex reg = new Regex(pattern, RegexOptions.Compiled | RegexOptions.IgnoreCase);
            bool result = reg.IsMatch(url);
            return result;
        }

        public string PreviewURL()
        {
            string Url = string.Empty;
            string propertyIds = string.Empty;
            string SelectedcorpProp = string.Empty;
            string groupName = string.Empty;

            try
            {
                if (!string.IsNullOrEmpty(txtURL.Text))
                    Url = txtURL.Text;

                if (Session["ADGroupList"] != null)
                {
                    groupName = Convert.ToString(Session["ADGroupList"]);
                }

                if (chkUniversalPlayerID.Checked == true)
                {

                    bool universalDap = false;
                    _exclusionManager = new ExclusionManager(GlobalConstants.LOYALTYCONNSTRING);
                    universalDap = _exclusionManager.IsPlayerDap(Convert.ToInt64(Session[GlobalConstants.DEFAULTPROP]), txtUniversalPlayerID.Text);

                    Url = Url + "?UID=" + txtUniversalPlayerID.Text + "&dap=" + universalDap;
                }
                if (chkPropertyDefault.Checked == true)
                {
                    string defaultProp = Session["DefaultProp"].ToString();
                    SelectedcorpProp = _CustomButtonConfigManager.GetCorpProp(defaultProp);
                    SelectedcorpProp = SelectedcorpProp.Replace(" ", "");
                    if (Url.IndexOf('?') > 0)
                    {
                        Url = Url + "&PProp=" + SelectedcorpProp.Trim();
                    }
                    else
                    {
                        Url = Url + "?PProp=" + SelectedcorpProp.Trim();
                    }
                }
                if (chkProperty.Checked == true)
                {
                    StringBuilder SelectedPropertyId = new StringBuilder();
                    SelectedcorpProp = "";

                    if (SelectedPropertyId.Length == 0)
                    {
                        if (ddlProperty.Items.Count > 0)
                        {
                            foreach (var item in ddlProperty.Items.Cast<DropDownItem>().Where(li => li.Selected))
                            {
                                SelectedPropertyId.Append(item.Value + ",");
                            }
                        }
                    }

                    if (!string.IsNullOrEmpty(Convert.ToString(SelectedPropertyId)))
                    {
                        SelectedcorpProp = _CustomButtonConfigManager.GetCorpProp(SelectedPropertyId.ToString());
                        SelectedcorpProp = SelectedcorpProp.Replace(" ", "");
                        if (Url.IndexOf('?') > 0)
                        {
                            Url = Url + "&DProp=" + SelectedcorpProp.Trim();
                        }
                        else
                        {
                            Url = Url + "?DProp=" + SelectedcorpProp.Trim();
                        }
                    }
                }

                if (chkUserAssociotions.Checked == true)
                {
                    if (Session["ADGroupList"] != null)
                    {
                        AccessControlManager objAccessControlManager = new AccessControlManager();
                        SelectedcorpProp = "";
                        string userGroup = Convert.ToString(Session["ADGroupList"]);
                        userGroup = userGroup.Replace(",", "");
                        if (userGroup.EndsWith(","))
                            userGroup = userGroup.Remove(userGroup.Length - 1);
                        SelectedcorpProp = _CustomButtonConfigManager.GetADGroupCorpProp(userGroup);
                        SelectedcorpProp = SelectedcorpProp.Replace(" ", "");
                        if (Url.IndexOf('?') > 0)
                        {
                            Url = Url + "&OProp=" + SelectedcorpProp;
                        }
                        else
                        {
                            Url = Url + "?OProp=" + SelectedcorpProp;
                        }
                    }
                }

                if (chkUserID.Checked == true)
                {
                    //HttpCookie getCookie = Request.Cookies.Get("login");
                    string ActivedirUsers = Session["username"].ToString();
                    //string Domain = getCookie.Values["DomainName"].ToString();
                    string Domain = _objSessionInfo.ADGroupName; //Naming conversation is quite confusing but in the login page, we are setting domain name in this key only.
                    if (Url.IndexOf('?') > 0)
                    {
                        Url = Url + "&Domain=" + Domain + "&UserID=" + ActivedirUsers;
                    }
                    else
                    {
                        Url = Url + "?Domain=" + Domain + "&UserID=" + ActivedirUsers;
                    }
                }
                if (chkSecurity.Checked == true)
                {
                    if (groupName.EndsWith(","))
                        groupName = groupName.Remove(groupName.Length - 1);
                    if (Url.IndexOf('?') > 0)
                    {
                        Url = Url + "&userSecurityGroups=" + groupName;
                    }
                    else
                    {
                        Url = Url + "?userSecurityGroups=" + groupName;

                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("PreviewURL", "CustomButtonConfiguration", ex.Message);
            }
            return Url;
        }

        public bool CheckPreviewValidation()
        {
            txtDisplayBtnName.Text = txtDisplayBtnName.Text.Trim();
            txtURL.Text = txtURL.Text.Trim();
            txtUniversalPlayerID.Text = txtUniversalPlayerID.Text.Trim();
            lblErrorMsg.Text = string.Empty;
            if (chkUniversalPlayerID.Checked)
            {
                if (String.IsNullOrEmpty(txtUniversalPlayerID.Text))
                {
                    lblErrorMsg.Text = "Please provide Universal Player ID";
                    return false;
                }

                if (FormValidator.IsAlphaNumeric(txtUniversalPlayerID, lblErrorMsg, "Universal Player ID")) return false;

                if (txtUniversalPlayerID.Text.Length > 11)
                {
                    lblErrorMsg.Text = "Universal Player ID must not be greater than 11 characters";
                    return false;
                }

                if (_CustomButtonConfigManager.IsPlayerExists(txtUniversalPlayerID.Text) == 0)
                {
                    lblErrorMsg.Text = "Universal Player ID is Invalid";
                    return false;
                }
            }

            StringBuilder SelectedPropertyId = new StringBuilder();
            foreach (var item in ddlProperty.Items.Cast<DropDownItem>().Where(li => li.Selected))
            {
                SelectedPropertyId.Append(item.Value + ",");
            }

            if (chkProperty.Checked && (SelectedPropertyId.ToString() == string.Empty || SelectedPropertyId.ToString() == "0,"))
            {
                lblErrorMsg.Text = "Atleast one property must be selected";
                return false;
            }

            return true;
        }

        protected void btnPreview_Click(object sender, EventArgs e)
        {
            try
            {
                if (CheckPreviewValidation())
                {
                    string Url = PreviewURL();
                    CustomButtonConfigurationEntity _customButtonConfigEntity = new CustomButtonConfigurationEntity();
                    ConfigInfo ConfigValue = ConfigDetailsDAL.Get("CUSTOM_CONTENT_SECURITY");
                    if (ConfigValue.CustomContentSecurity)
                    {
                        _customButtonConfigEntity.URL = "https://" + Url;
                    }
                    else
                    {
                        _customButtonConfigEntity.URL = "http://" + Url;
                    }
                    theiframe.Attributes.Add("src", _customButtonConfigEntity.URL);

                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "LaunchCustomPopUp", "LaunchCustomPopUp('" + txtDisplayBtnName.Text + "');", true);
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnPreview_Click", "CustomButtonConfiguration", ex.Message);
            }
        }

        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindSideList(null);
        }
    }
}
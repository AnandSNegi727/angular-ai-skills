using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.WebApp.Entity;
using BUSINESS.DAL;
using ATI.Loyalty.WebApp.Business;
using Entity;
using ATI.Loyalty.WebApp.Utitlity;
using System.Collections.Generic;

namespace ATI.Loyalty.WebApp
{
    public partial class ConfigurePropertyStopCode : Page
    {
        SessionInfo _objGetSessionInfo;
        GroupPermissionInfo _objGroupPermission;
        readonly PropertyDAPPlanDAL _dal = new PropertyDAPPlanDAL();
        long StatusCodeId
        {
            get { return (long)ViewState["StatusCodeId"]; }
            set { ViewState["StatusCodeId"] = value; }
        }
        #region Page Events
        protected void Page_Load(object sender, EventArgs e)
        {

            try
            {
                _objGetSessionInfo = new SessionInfo();

                if (Session["UserSessionData"] != null)
                {
                    _objGetSessionInfo = (SessionInfo)Session["UserSessionData"];
                }

                if (Session["GROUPPERMISSIONS"] != null)
                {
                    _objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                }
                if (!_objGroupPermission.VIEWPROPDAP)
                {
                    string Msg = "User does not have permissions to use this function";
                    ScriptManager.RegisterStartupScript(Page, GetType(), "Property DAP Plan Inventory", "PumaMessage('" + Msg + "', 'Property DAP Plan Inventory');", true);
                    return;
                }
                if (!_objGroupPermission.CONFIGUREPROPDAP)
                {
                    btnAddPropertyDAPPlanCategories.Visible = false;
                    btnCancel.Visible = false;
                    btnSave.Visible = false;

                    txtPropertyDAPPlan.Enabled = false;
                    txtStatusCode.Enabled = false;

                    lblProperty.Enabled = false;
                    chkActive.Enabled = false;
                }
                if (!IsPostBack)
                {
                    hidID.Value = "-1";
                    ToggleControl(false);
                    BindProperty();
                    hidActiveFilter.Value = ActiveFilter.Active.ToString();
                    SearchPropertyStopCodeByName();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "PropertyDAPPlanInventory", ex.Message);
            }

            lblMessage.Text = "";
        }

        #endregion Page Events

        public void SearchPropertyStopCodeByName()
        {
            try
            {
                btnActive.CssClass = "LINKOFF";
                btnInactive.CssClass = "LINKOFF";
                btnAll.CssClass = "LINKOFF";
                var propertyDapPlan = new PropertyDAPPlanEntity();
                switch ((ActiveFilter)Enum.Parse(typeof(ActiveFilter), hidActiveFilter.Value))
                {
                    case ActiveFilter.Active:
                        btnActive.CssClass = "LINKON";
                        propertyDapPlan.Active = true;
                        propertyDapPlan.IsLocalExclusion = true;
                        break;
                    case ActiveFilter.Inactive:
                        btnInactive.CssClass = "LINKON";
                        propertyDapPlan.Active = false;
                        propertyDapPlan.IsLocalExclusion = true;
                        break;
                    case ActiveFilter.All:
                        btnAll.CssClass = "LINKON";
                        propertyDapPlan.IsLocalExclusion = true;
                        break;
                }

                if (ddlPropertyFilter.SelectedValue != "-1")
                    propertyDapPlan.PropertyID = Convert.ToInt64(ddlPropertyFilter.SelectedValue);
                if (!string.IsNullOrEmpty(txtFilter.Text.Trim()))
                    propertyDapPlan.StatusCodeDesc = txtFilter.Text.Trim();

                DataSet ds = _dal.PropertyDAPPlan_Get(propertyDapPlan);
                if (ds != null && ds.Tables.Count > 0)
                {
                    lstPropertyDAPPlan.DataSource = ds.Tables[0];
                    lstPropertyDAPPlan.DataTextField = "StatusCodeDesc";
                    lstPropertyDAPPlan.DataValueField = "StatusCodeId";
                    lstPropertyDAPPlan.DataBind();
                }
                // ResetControl();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("SearchPropertyDAPPlanByName", "PropertyDAPPlanInventory", ex.Message);
            }
        }

        #region validation
        private bool ValidatePropertyDapPlan()
        {
            if (FormValidator.IsRequired(txtPropertyDAPPlan, lblMessage, "Property DAP Plan")) return false;

            if (FormValidator.IsRequired(txtStatusCode, lblMessage, "Status Code")) return false;

            if (FormValidator.IsDropdownSelected(ddlProperty, lblMessage, "Property")) return false;

            return true;
        }

        private bool CheckDuplicateStatusCode()
        {
            List<PropertyDAPPlanEntity> list = _dal.GetAllStatusCodeList();
            long propertyDapPlanId = Convert.ToInt64(hidID.Value);

            if (propertyDapPlanId == -1)
            {
                list = list.FindAll(x => x.StatusCodeDesc.ToLower() == txtPropertyDAPPlan.Text.ToLower().Trim()
                && x.StatusCode.ToLower() == txtStatusCode.Text.ToLower().Trim()
                && x.PropertyID == Convert.ToInt64(ddlProperty.SelectedValue));              
            }
            else
            {
                list = list.FindAll(x => x.StatusCodeDesc.ToLower() == txtPropertyDAPPlan.Text.ToLower().Trim()
                && x.StatusCode.ToLower() == txtStatusCode.Text.ToLower().Trim() 
                && x.PropertyID == Convert.ToInt64(ddlProperty.SelectedValue)
                && x.StatusCodeId != StatusCodeId);
            }

            if (list.Count > 0)
            {
                lblMessage.Text = "DAP Plan already exists.";

                return false;
            }
            return true;
        }

        #endregion validation

        protected void btnApplyFilter_Click(object sender, EventArgs e)
        {
            SearchPropertyStopCodeByName();
        }

        #region save and cancel add delete

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidatePropertyDapPlan())
                {
                    if (CheckDuplicateStatusCode())
                    {
                        long propertyDapPlanId = Convert.ToInt64(hidID.Value);
                        var propertyDapPlan = new PropertyDAPPlanEntity
                        {
                            StatusCodeId = Convert.ToInt64(hidID.Value),
                            StatusCode = txtStatusCode.Text.Trim(),
                            PropertyID = Convert.ToInt64(ddlProperty.SelectedValue),
                            DaysValid = 1,
                            Priority = 1,
                            StatusCodeDesc = txtPropertyDAPPlan.Text,
                            Active = chkActive.Checked,
                            CreatedBy = _objGetSessionInfo.LoginName,
                            UpdatedBy = _objGetSessionInfo.LoginName
                        };

                        long saved;
                        // Save
                        if (propertyDapPlanId == -1)
                        {
                            propertyDapPlan.CreatedBy = _objGetSessionInfo.LoginName;
                            propertyDapPlan.IsLocalExclusion = true;
                            saved = _dal.PropertyDAPPlan_Insert(propertyDapPlan);
                        }
                        else
                        {
                            // Update
                            propertyDapPlan.IsLocalExclusion = true;
                            saved = _dal.PropertyDAPPlan_Update(propertyDapPlan);
                        }

                        SearchPropertyStopCodeByName();

                        if (saved != 0)
                        {
                            if (propertyDapPlanId != -1 && saved == -1)
                            {
                                lblMessage.Text = "Dap Plan cannot be marked as Inactive as it is assigned to a Player.";
                            }
                            else if (propertyDapPlanId != -1)
                            {
                                lblMessage.Text = "Property DAP Plan Detail Updated";
                            }
                            else
                            {
                                btnSave.Visible = false;
                                lblMessage.Text = "Property DAP Plan Detail Saved";
                            }
                            ResetControl();
                            ToggleControl(false);
                        }
                        else
                        {
                            btnSave.Visible = false;
                            lblMessage.Text = "Property DAP Plan not Updated. Please try again.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnSave_Click", "Property DAP Plan Inventory", ex.Message);
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ResetControl();
            SearchPropertyStopCodeByName();
            ToggleControl(false);
            btnSave.Visible = false;
        }

        #endregion save cancel add delete

        public void ResetControl()
        {
            chkActive.Checked = true;
            txtPropertyDAPPlan.Text = txtFilter.Text = txtStatusCode.Text = string.Empty;
            hidID.Value = "-1";
            ddlProperty.SelectedIndex = -1;
            ddlPropertyFilter.SelectedIndex = -1;
            lstPropertyDAPPlan.SelectedIndex = -1;
        }

        public void ToggleControl(bool value)
        {
            txtPropertyDAPPlan.Enabled = txtStatusCode.Enabled = value;
            chkActive.Enabled = value;
            btnSave.Visible = value;
            btnCancel.Visible = value;
            ddlProperty.Enabled = value;
        }

        public void LoadPropertyStopCodeDetails(long statusCodeId)
        {
            try
            {
                var propertyDapPlan = new PropertyDAPPlanEntity();
                propertyDapPlan.StatusCodeId = statusCodeId;
                propertyDapPlan.IsLocalExclusion = true;
                DataSet ds = _dal.PropertyDAPPlan_Get(propertyDapPlan);
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    txtPropertyDAPPlan.Text = ds.Tables[0].Rows[0]["StatusCodeDesc"] != DBNull.Value ? Convert.ToString(ds.Tables[0].Rows[0]["StatusCodeDesc"].ToString()) : string.Empty;
                    txtStatusCode.Text = ds.Tables[0].Rows[0]["StatusCode"] != DBNull.Value ? Convert.ToString(ds.Tables[0].Rows[0]["StatusCode"].ToString()) : string.Empty;
                    chkActive.Checked = ds.Tables[0].Rows[0]["Active"] != DBNull.Value && Convert.ToBoolean(ds.Tables[0].Rows[0]["Active"]);
                    ddlProperty.SelectedValue = ds.Tables[0].Rows[0]["PropertyID"] != DBNull.Value ? Convert.ToString(ds.Tables[0].Rows[0]["PropertyID"]) : "-1";
                    hidID.Value = statusCodeId.ToString();
                    StatusCodeId = statusCodeId;
                }
                if (_objGroupPermission.CONFIGUREPROPDAP)
                {
                    ToggleControl(true);
                }
                else
                {
                    ToggleControl(false);
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("LoadPropertyDAPPlanDetails", "PropertyDAPPlanInventory", ex.Message);
            }
        }

        protected void btnAddPropertyDAPPlanCategories_Click(object sender, EventArgs e)
        {
            ResetControl();
            ToggleControl(true);
        }
        
        private void BindProperty()
        {
            var s = Session["AssignedProperties"];
            PlayerManager objPlayerManager = new PlayerManager();
            var dsProperties = objPlayerManager.GetSyncPropertyByPropertyIdList(Convert.ToString(s));
            if (dsProperties != null && dsProperties.Tables.Count > 0 && dsProperties.Tables[0].Rows.Count > 0)
            {
                ddlProperty.DataSource = dsProperties;
                ddlProperty.DataTextField = "PropertyName";
                ddlProperty.DataValueField = "PropertyID";
                ddlProperty.DataBind();
                ddlProperty.Items.Insert(0, new ListItem("Select One", "-1"));

                ddlPropertyFilter.DataSource = dsProperties;
                ddlPropertyFilter.DataTextField = "PropertyName";
                ddlPropertyFilter.DataValueField = "PropertyID";
                ddlPropertyFilter.DataBind();
                ddlPropertyFilter.Items.Insert(0, new ListItem("All", "-1"));
            }
        }

        protected void lstPropertyDAPPlan_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadPropertyStopCodeDetails(Convert.ToInt64(lstPropertyDAPPlan.SelectedValue));
        }

        enum ActiveFilter { Active, Inactive, All }

        protected void btnActive_Click(object sender, EventArgs e)
        {
            hidActiveFilter.Value = ActiveFilter.Active.ToString();
            SearchPropertyStopCodeByName();
            ResetControl();
        }

        protected void btnInactive_Click(object sender, EventArgs e)
        {
            hidActiveFilter.Value = ActiveFilter.Inactive.ToString();
            SearchPropertyStopCodeByName();
            ResetControl();
        }

        protected void btnAll_Click(object sender, EventArgs e)
        {
            hidActiveFilter.Value = ActiveFilter.All.ToString();
            SearchPropertyStopCodeByName();
            ResetControl();
        }

        protected void ddlPropertyFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            SearchPropertyStopCodeByName();
        }
    }
}
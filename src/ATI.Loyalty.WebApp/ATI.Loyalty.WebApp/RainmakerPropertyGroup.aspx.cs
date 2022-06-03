using BUSINESS.Manager;
using ATI.Loyalty.WebApp.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Utitlity;

namespace ATI.Loyalty.WebApp
{
    public partial class RainmakerPropertyGroup : System.Web.UI.Page
    {
        RainmakerPropertyManager objRainmakerPropertyManager = new RainmakerPropertyManager();
        GroupPermissionInfo _objGroupPermission;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["GROUPPERMISSIONS"] != null)
            {
                _objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
            }
            if (!IsPostBack)
            {
                ResetControls();
                DisableControls(false);
                ddlStatus_SelectedIndexChanged(null, null);
                BindGroupProperty(null);
                BindddlProperty();
            }
        }
        public void BindddlProperty()
        {
            try
            {
                List<RainmakerPropConfig> lstrainmakerprop = objRainmakerPropertyManager.GetRainmakerProperty(null, true);
                if (lstrainmakerprop != null && lstrainmakerprop.Count > 0)
                {
                    lstrainmakerprop.Insert(0, new RainmakerPropConfig() { PropertyID = 0, PropertyName = "All" });
                    ddlPropertyList.DataSource = lstrainmakerprop;
                    ddlPropertyList.DataTextField = "PropertyName";
                    ddlPropertyList.DataValueField = "PropertyID";
                    ddlPropertyList.DataBind();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindddlProperty", "RainmakerPropertyGroup.aspx.cs", ex.Message);
            }
        }
        #region Property Group List Binding
        public void BindPropertyGroupList(long? groupPropertID = null)
        {
            try
            {
                List<RainmakerPropConfigGroup> lstPropConfigGrp = objRainmakerPropertyManager.GetRainmakerPropertyGroup(groupPropertID);
                if (lstPropConfigGrp != null && lstPropConfigGrp.Count > 0)
                {
                    lstRainmaker.DataSource = lstPropConfigGrp;
                    lstRainmaker.DataValueField = "ID";
                    lstRainmaker.DataTextField = "Name";
                    lstRainmaker.DataBind();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindPropertyGroupList", "RainmakerPropertyGroup.aspx.cs", ex.Message);
            }
        }
        #endregion

        private void BindGroupProperty(long? groupPropertID = null)
        {
            try
            {
                List<RainmakerPropConfig> lstrainmakerincludeprop = new List<RainmakerPropConfig>();
                lstRainmakerExcluded.Items.Clear();
                lstRainmakerIncluded.Items.Clear();
                List<RainmakerPropConfig> lstrainmakerprop = objRainmakerPropertyManager.GetRainmakerProperty();
                if (groupPropertID > 0)
                {
                    lstrainmakerincludeprop = objRainmakerPropertyManager.GetRainmakerPropertyList(groupPropertID);
                }
                if (lstrainmakerincludeprop != null && lstrainmakerincludeprop.Count > 0)
                {
                    lstRainmakerIncluded.DataSource = lstrainmakerincludeprop;
                    lstRainmakerIncluded.DataTextField = "PropertyName";
                    lstRainmakerIncluded.DataValueField = "PropertyID";
                    lstRainmakerIncluded.DataBind();
                    foreach (var item in lstrainmakerincludeprop)
                    {
                        lstrainmakerprop.RemoveAll(x => x.PropertyID == Convert.ToInt64(item.PropertyID));
                    }
                }
                lstRainmakerExcluded.DataSource = lstrainmakerprop;
                lstRainmakerExcluded.DataTextField = "PropertyName";
                lstRainmakerExcluded.DataValueField = "PropertyID";
                lstRainmakerExcluded.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindGroupProperty", "RainmakerPropertyGroup.aspx.cs", ex.Message);
            }

        }

        #region RainmakerPropertyGroup List
        protected void lstRainmaker_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                DisableControls(true);
                DisplayPropertyGroup(Convert.ToInt64(lstRainmaker.SelectedValue));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("lstRainmaker_SelectedIndexChanged", "RainmakerPropertyGroup.aspx.cs", ex.Message);
            }
        }
        private void DisplayPropertyGroup(long PropertyGroupID)
        {
            try
            {
                List<RainmakerPropConfigGroup> lstRainmakerPropGrp = objRainmakerPropertyManager.GetRainmakerPropertyGroup(PropertyGroupID);
                if (lstRainmakerPropGrp != null && lstRainmakerPropGrp.Count > 0)
                {
                    txtRainPropGroup.Text = lstRainmakerPropGrp[0].Name;
                    chkActive.Checked = lstRainmakerPropGrp[0].Active;
                    BindGroupProperty(PropertyGroupID);
                }
                if (_objGroupPermission.RAINMAKER_UPDATEPROPERTYGROUP)
                    btnSave.Enabled = true;
                else
                    btnSave.Enabled = false;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("DisplayPropertyGroup", "RainmakerPropertyGroup.aspx.cs", ex.Message);
            }
        }

        #endregion

        #region Rainmaker Excluded Included List
        protected void btnAddOne_Click(object sender, EventArgs e)
        {
            try
            {
                for (int i = lstRainmakerExcluded.Items.Count - 1; i >= 0; i--)
                {
                    if (lstRainmakerExcluded.Items[i].Selected)
                    {
                        lstRainmakerIncluded.Items.Add(lstRainmakerExcluded.Items[i]);
                        lstRainmakerIncluded.ClearSelection();
                        lstRainmakerExcluded.Items.Remove(lstRainmakerExcluded.Items[i]);
                    }
                }
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "dvProgressHide", "dvProgressHide();", true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnAddOne_Click", "RainmakerPropertyGroup.aspx.cs", ex.Message);
            }

        }


        protected void btnAddAll_Click(object sender, EventArgs e)
        {
            try
            {
                while (lstRainmakerExcluded.Items.Count != 0)
                {
                    for (int i = 0; i < lstRainmakerExcluded.Items.Count; i++)
                    {
                        lstRainmakerIncluded.Items.Add(lstRainmakerExcluded.Items[i]);
                        lstRainmakerExcluded.Items.Remove(lstRainmakerExcluded.Items[i]);
                        lstRainmakerIncluded.ClearSelection();
                    }
                }
                System.Web.UI.ScriptManager.RegisterStartupScript(Page, this.GetType(), "dvProgressHide", "dvProgressHide();", true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnAddAll_Click", "RainmakerPropertyGroup.aspx.cs", ex.Message);
            }

        }

        protected void btnRemoveAll_Click(object sender, EventArgs e)
        {
            try
            {
                while (lstRainmakerIncluded.Items.Count != 0)
                {
                    for (int i = 0; i < lstRainmakerIncluded.Items.Count; i++)
                    {
                        lstRainmakerExcluded.Items.Add(lstRainmakerIncluded.Items[i]);
                        lstRainmakerIncluded.Items.Remove(lstRainmakerIncluded.Items[i]);
                        lstRainmakerIncluded.ClearSelection();
                    }
                }
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "dvProgressHide", "dvProgressHide();", true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnRemoveAll_Click", "RainmakerPropertyGroup.aspx.cs", ex.Message);
            }
        }

        protected void btnRemoveOne_Click(object sender, EventArgs e)
        {
            try
            {
                List<ListItem> deletedItems = new List<ListItem>();
                for (int i = lstRainmakerIncluded.Items.Count - 1; i >= 0; i--)
                {
                    if (lstRainmakerIncluded.Items[i].Selected)
                    {
                        ListItem item = lstRainmakerIncluded.Items[i];
                        lstRainmakerExcluded.Items.Add(item);
                        lstRainmakerExcluded.ClearSelection();
                        lstRainmakerIncluded.Items.Remove(item);
                    }
                }
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "dvProgressHide", "dvProgressHide();", true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnRemoveOne_Click", "RainmakerPropertyGroup.aspx.cs", ex.Message);
            }
        }

        #endregion

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                long res = 0;
                SessionInfo objSessionInfo = new SessionInfo();
                objSessionInfo = (SessionInfo)Session["UserSessionData"];
                RainmakerPropConfigGroup objRainmakerPropgroup = new RainmakerPropConfigGroup();
                if (lstRainmaker.SelectedValue != null && lstRainmaker.SelectedValue != "")
                    objRainmakerPropgroup.ID = Convert.ToInt64(lstRainmaker.SelectedValue);

                objRainmakerPropgroup.Name = txtRainPropGroup.Text;
                objRainmakerPropgroup.Active = chkActive.Checked;
                for (int i = 0; i < lstRainmakerIncluded.Items.Count; i++)
                {
                    objRainmakerPropgroup.PropertyIDs += lstRainmakerIncluded.Items[i].Value.ToString() + ",";
                }
                if (!String.IsNullOrEmpty(objRainmakerPropgroup.PropertyIDs))
                    objRainmakerPropgroup.PropertyIDs = objRainmakerPropgroup.PropertyIDs.Remove(objRainmakerPropgroup.PropertyIDs.Length - 1);
                objRainmakerPropgroup.CreatedBy = objSessionInfo.LoginName;
                objRainmakerPropgroup.UpdatedBy = objSessionInfo.LoginName;
                if (ValidateInputs())
                {
                    res = objRainmakerPropertyManager.RainmakerPropertyGroupInsUpd(objRainmakerPropgroup);
                    ResetControls();
                    DisableControls(false);
                    ddlStatus_SelectedIndexChanged(null, null);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnSave_Click", "RainmakerPropertyGroup.aspx.cs", ex.Message);
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ResetControls();
            DisableControls(false);
            ddlStatus_SelectedIndexChanged(null, null);
        }
        public void ResetControls()
        {
            txtRainPropGroup.Text = string.Empty;
            lblError.Text = string.Empty;
            chkActive.Checked = false;
            BindPropertyGroupList();
            BindGroupProperty(0);
            lstRainmakerIncluded.Items.Clear();
            lstRainmaker.ClearSelection();
            BindddlProperty();
        }
        public void DisableControls(bool input)
        {
            txtRainPropGroup.Enabled = input;
            chkActive.Enabled = input;
            btnAddOne.Enabled = input;
            btnAddAll.Enabled = input;
            btnRemoveOne.Enabled = input;
            btnRemoveAll.Enabled = input;
            btnSave.Enabled = input;
            btnCancel.Enabled = input;
            txtIncludedFilter.Enabled = input;
            txtExcludedFilter.Enabled = input;
            lstRainmakerIncluded.Enabled = input;
            lstRainmakerExcluded.Enabled = input;
            chkActive.Checked = input;
        }

        private void PropertyListBoxToList(ListBox lstBox, out List<RainmakerPropConfig> lstProperty)
        {
            lstProperty = new List<RainmakerPropConfig>();
            if (lstBox.Items.Count > 0)
            {
                foreach (ListItem lstBoxItem in lstBox.Items)
                {
                    RainmakerPropConfig rainmarkProperty = new RainmakerPropConfig();
                    rainmarkProperty.PropertyID = Convert.ToInt64(lstBoxItem.Value.ToString());
                    rainmarkProperty.PropertyName = lstBoxItem.Text;
                    lstProperty.Add(rainmarkProperty);
                }
            }

        }

        protected void ddlPropertyList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                List<RainmakerPropConfigGroup> lstPropConfigGrp = new List<RainmakerPropConfigGroup>();
                if (ddlPropertyList.SelectedIndex != -1)
                {
                    if (Convert.ToInt32(ddlPropertyList.SelectedValue) != 0)
                    {
                        lstPropConfigGrp = objRainmakerPropertyManager.GetRainmakerPropertyGroup(null, Convert.ToInt64(ddlPropertyList.SelectedValue));
                        if (lstPropConfigGrp != null && lstPropConfigGrp.Count > 0)
                        {
                            lstRainmaker.DataSource = lstPropConfigGrp;
                            lstRainmaker.DataValueField = "ID";
                            lstRainmaker.DataTextField = "Name";
                            lstRainmaker.DataBind();
                            txtRainPropGroup.Text = string.Empty;
                            chkActive.Checked = false;
                            lstRainmakerIncluded.Items.Clear();
                            lstRainmakerExcluded.Items.Clear();
                            BindGroupProperty();
                            lstRainmaker.ClearSelection();
                            DisableControls(false);
                        }
                        else
                        {
                            lstRainmaker.DataSource = null;
                            lstRainmaker.DataBind();
                            txtRainPropGroup.Text = string.Empty;
                            chkActive.Checked = false;
                            lstRainmakerIncluded.Items.Clear();
                            lstRainmakerExcluded.Items.Clear();
                            lstRainmaker.Items.Clear();
                            BindGroupProperty();
                            lstRainmaker.ClearSelection();
                            DisableControls(false);
                        }
                    }
                    else
                    {
                        ddlStatus_SelectedIndexChanged(null, null);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ddlPropertyList_SelectedIndexChanged", "RainmakerPropertyGroup.aspx.cs", ex.Message);
            }
        }
        private bool ValidateInputs()
        {
            if (FormValidator.IsRequired(txtRainPropGroup, lblError, "Group Name")) return false;
            if (lstRainmakerIncluded.Items.Count == 0)
            {
                lblError.Text = "At least one property should be included";
                return false;
            }
            return true;
        }

        protected void btnAddRainmakerPropertyGroup_Click(object sender, EventArgs e)
        {
            DisableControls(true);
            if (_objGroupPermission.RAINMAKER_UPDATEPROPERTYGROUP)
                btnSave.Enabled = true;
            else
                btnSave.Enabled = false;
        }

        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool isactive = ddlStatus.SelectedValue.Equals("Active") ? true : false;
            GetActiveInactiveRecords(isactive);
        }

        private void GetActiveInactiveRecords(bool isActive)
        {
            ResetControls();
            DisableControls(false);

            List<RainmakerPropConfigGroup> lstActiveProperties = new List<RainmakerPropConfigGroup>();
            lstActiveProperties = objRainmakerPropertyManager.GetRainmakerPropertyGroup();
            if (!ddlStatus.SelectedValue.Equals("All"))
            {
                lstActiveProperties = lstActiveProperties.Where(x => x.Active == isActive).ToList();
            }
            lstRainmaker.DataSource = lstActiveProperties.OrderBy(x => x.Name).ToList();
            lstRainmaker.DataTextField = "Name";
            lstRainmaker.DataValueField = "ID";
            lstRainmaker.DataBind();
            Session["lnkTab"] = ddlStatus.SelectedItem.Text;
        }
    }
}
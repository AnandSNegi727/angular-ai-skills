using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.WebApp.Entity;
using BUSINESS.DAL;
using ATI.Loyalty.WebApp.Business;
using Entity;
using System.Drawing;
using ATI.Loyalty.WebApp.BUSINESS;
using System.Text;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.Common.Shared;

namespace ATI.Loyalty.WebApp
{
    public partial class ManagePreferences : BasePage
    {
        SessionInfo objGetSessionInfo;
        GroupPermissionInfo objGroupPermission;
        readonly PrefrenceCategoryDAL _dal = new PrefrenceCategoryDAL();
        PreferenceDAL objPreferenceDal = new PreferenceDAL();
        enum ActiveFilter { Active, Inactive, All }
        #region Page Events

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (this.ValidatePageOnInitialization("MANAGEPREFERENCES", "MANAGE PREFERENCES", ref objGetSessionInfo, ref objGroupPermission, CommonPopup))
                {
                    if (!IsPostBack)
                    {
                        hidActiveFilter.Value = ActiveFilter.Active.ToString();
                        BindProperty();
                        SearchPreferenceCategoryByName("", true);
                        hidID.Value = "-1";
                        ToggleControl(false);
                    }
                }
                else
                {
                    hidActiveFilter.Value = ActiveFilter.Active.ToString();
                    hidID.Value = "-1";
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "PreferenceCategoryInventory", ex.Message);
            }

            lblMessage.Text = "";
        }

        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }

        #endregion Page Events

        #region display

        public void SearchPreferenceCategoryByName(string Name, bool? Active)
        {
            try
            {
                lblMessage.Text = "";
                Name = string.IsNullOrWhiteSpace(Name) ? null : Name;
                ResetControl();
                DataSet ds = _dal.GetAllPreferenceCategory(Name, Active);
                lstPreferenceCategory.Items.Clear();
                if ((ds != null) && (ds.Tables[0].Rows.Count > 0))
                {
                    lstPreferenceCategory.DataSource = ds;
                    lstPreferenceCategory.DataTextField = "Name";
                    lstPreferenceCategory.DataValueField = "ID";
                    lstPreferenceCategory.DataBind();
                }               
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("SearchPreferencesCategoryByName", "PreferencesCategoryInventory", ex.Message);
            }

        }


        #endregion display

        #region validation
        private bool IsRequired(TextBox textBox, string msg)
        {
            if (string.IsNullOrEmpty(textBox.Text.Trim()))
            {
                lblMessage.Text = msg + " Is Required";
                return true;
            }
            return false;
        }

        private bool IsSelected(CheckBoxList dropDown, string msg)
        {
            if (dropDown.SelectedIndex == -1)
            {
                lblMessage.Text = "Please Select  " + msg;
                return true;
            }
            return false;
        }

        private bool ValidPreferenceCategory()
        {
            if ((IsRequired(txPreferenceCategory, "Preference Category")) || (IsSelected(chklstProperty, "Property"))) { return false; } else { return true; }

        }

        #endregion validation

        #region filter

        protected void lstPreferenceCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            ResetControl();
            LoadPreferenceCategoryDetails(Convert.ToInt64(lstPreferenceCategory.SelectedValue));
            btnSave.Visible = true;
        }

        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                switch ((ActiveFilter)Enum.Parse(typeof(ActiveFilter), ddlStatus.SelectedItem.Text))
                {
                    case ActiveFilter.Active:
                        SearchPreferenceCategoryByName("", true);
                        break;
                    case ActiveFilter.Inactive:
                        SearchPreferenceCategoryByName("", false);
                        break;
                    case ActiveFilter.All:
                        SearchPreferenceCategoryByName("", null);
                        break;
                }
                txtFilter.Text = "";
                ResetControl();
                ToggleControl(true);
                chkActive.Enabled = false;

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("SearchOutletTypes", "ManageTransactionDetail", ex.ToString());
            }
        }

        #endregion filter

        #region save and cancel add delete

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidPreferenceCategory())
                {
                    long PreferencesCategoryId = Convert.ToInt64(hidID.Value);
                    var chklist = string.Join(", ", chklstProperty.Items.Cast<System.Web.UI.WebControls.ListItem>().Where(li => li.Selected).Select(x => x.Value).ToArray());
                    string allAssignedProperties = "";
                    if (!string.IsNullOrEmpty(chklist))
                    {
                        if (!string.IsNullOrEmpty(allAssignedProperties))
                            allAssignedProperties = allAssignedProperties + ", " + chklist;
                        else
                            allAssignedProperties = chklist;
                    }
                    var PreferencesCategory = new PreferenceCategoryEntity
                    {
                        Active = chkActive.Checked,
                        Name = txPreferenceCategory.Text.Trim(),
                        PropertyIDList = allAssignedProperties == string.Empty ? null : allAssignedProperties
                    };

                    long saved;
                    if (PreferencesCategoryId == -1)
                    {
                        PreferencesCategory.CreatedBy = objGetSessionInfo.LoginName;
                        PreferencesCategory.CreatedDate = DateTime.Now;
                        saved = _dal.Insert_PreferenceCategory(PreferencesCategory);
                    }
                    else
                    {
                        PreferencesCategory.ID = PreferencesCategoryId;
                        PreferencesCategory.UpdatedBy = objGetSessionInfo.LoginName;
                        PreferencesCategory.UpdatedDate = DateTime.Now;
                        saved = _dal.Update_PreferenceCategory(PreferencesCategory);
                    }
                    hidActiveFilter.Value = ActiveFilter.Active.ToString();
                    ddlStatus_SelectedIndexChanged(null, null);                  

                    if (saved != 0)
                    {
                        if (saved == -1)
                        {
                            lblMessage.Text = "Please enter different Preference Category Name.";
                            return;
                        }
                        if (PreferencesCategoryId != -1)
                        {
                            lblMessage.Text = "Preference Category Detail Updated";
                            lblMessage.ForeColor = Color.Green;
                        }
                        else
                        {

                            btnSave.Visible = false;
                            lblMessage.Text = "Preference Category Detail Saved";
                            lblMessage.ForeColor = Color.Green;
                        }
                        ResetControl();
                        ToggleControl(false);
                    }
                    else
                    {
                        btnSave.Visible = false;
                        lblMessage.Text = "Preference Category Definition not Updated. Please try again.";
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnSave_Click", "Preference Category Inventory", ex.Message);
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ResetControl();
            ToggleControl(false);
            btnSave.Visible = false;
        }

        #endregion save cancel add delete

        private void BindProperty()
        {
            List<PreferenceProperty> lstPropertyobj = new List<PreferenceProperty>();
            lstPropertyobj = objPreferenceDal.GetAllActiveProperty();
            if ((lstPropertyobj != null) && (lstPropertyobj.Count > 0))
            {
                chklstProperty.DataTextField = "PropertyName";
                chklstProperty.DataValueField = "PropertyID";
                chklstProperty.DataSource = lstPropertyobj;
                chklstProperty.DataBind();
            }
        }
        public void ResetControl()
        {
            chkActive.Checked = false;
            txPreferenceCategory.Text = string.Empty;
            int count = chklstProperty.Items.Count;
            for (int i = 0; i < count; i++)
            {
                if (chklstProperty.Items[i].Selected == true)
                {
                    chklstProperty.Items[i].Selected = false;
                }
            }
            hidID.Value = "-1";
        }

        public void ToggleControl(bool value)
        {
            txPreferenceCategory.Enabled = value;
            chklstProperty.Enabled = value;
            chkActive.Enabled = value;
            btnSave.Visible = value;
            btnCancel.Visible = value;
        }

        public void LoadPreferenceCategoryDetails(long PreferencesCategoryId)
        {
            try
            {
                DataSet ds = _dal.GetAllPreferenceCategory(PreferencesCategoryId);
                if (ds != null)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        txPreferenceCategory.Text = Convert.ToString(ds.Tables[0].Rows[0]["Name"].ToString());
                        chkActive.Checked = Convert.ToBoolean(ds.Tables[0].Rows[0]["Active"]);
                        hidID.Value = PreferencesCategoryId.ToString();
                        var dsProp = _dal.GetAllPreferenceCategoryProperty(PreferencesCategoryId);
                        if (dsProp != null)
                        {
                            if (dsProp.Tables[0].Rows.Count > 0)
                            {
                                for (int m = 0; m <= dsProp.Tables[0].Rows.Count - 1; m++)
                                {
                                    for (int i = 0; i <= chklstProperty.Items.Count - 1; i++)
                                    {
                                        if (chklstProperty.Items[i].Value.Trim() == dsProp.Tables[0].Rows[m]["PropertyID"].ToString().Trim())
                                        {
                                            chklstProperty.Items[i].Selected = true;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

                ToggleControl(true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("LoadPreferencesCategoryDetails", "PreferencesCategoryInventory", ex.Message);
            }
        }

        protected void btnAddPreferencesCategories_Click(object sender, EventArgs e)
        {
            ResetControl();
            ToggleControl(true);
            hidActiveFilter.Value = ActiveFilter.Active.ToString();
            SearchPreferenceCategoryByName("", true);
            chkActive.Enabled = true;
        }
    }
}
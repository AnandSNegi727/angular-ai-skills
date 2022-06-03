using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.UI;
using BUSINESS.Manager;
using Entity;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using System.Web.UI.WebControls;
using ATI.Loyalty.WebApp.Utitlity;

namespace ATI.Loyalty.WebApp
{
    public partial class ExclusionUserAlerts : System.Web.UI.Page
    {
        #region Variables, Properties & Objects
        private GroupPermissionInfo _objGroupPermission;
        private SessionInfo _objSessionInfo;
        private readonly ExclusionUserAlertsManager _objManager = new ExclusionUserAlertsManager();
        private enum ActiveFilter
        {
            Active,
            Inactive,
            All
        }

        #endregion Variables, Properties & Objects

        #region Page Load

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["UserSessionData"] == null)
                    Response.Redirect("Login.aspx");

                #region Permissions
                if (Session["GROUPPERMISSIONS"] != null)
                    _objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];

                if (Session["UserSessionData"] != null)
                    _objSessionInfo = (SessionInfo)Session["UserSessionData"];


                if (_objGroupPermission.EXCLUSIONALERTVIEW == false)
                {
                    const string msg = "User does not have permissions to use this function";
                    ScriptManager.RegisterStartupScript(Page, GetType(), "Exclusion User Alerts", "PumaMessage('" + msg + "', 'User Alerts');", true);
                    return;
                }

                if (_objGroupPermission.EXCLUSIONALERTCREATE == true)
                {
                    btnAddExclusionUser.Enabled = true;
                }
                else
                {
                    btnAddExclusionUser.Enabled = false;
                }

                #endregion

                if (!IsPostBack)
                {
                    lblMessage.Text = "";
                    EnableDisableControls(false);
                    ClearControls();
                    hidActiveFilter.Value = ActiveFilter.Active.ToString();
                    ApplyListBoxFilter();
                }

            }
            catch (Exception ex)
            {

                ErrorLoggerDAL.ErrorLog("Page_Load", "ExclusionUserAlerts", ex.Message);
            }

        }
        #endregion

        #region Custom Methods
        private void ClearControls()
        {
            hdnUserAlertsID.Value = "0";
            txtUserName.Text = string.Empty;
            chkNameActive.Checked = false;
            lblMessage.Text = string.Empty;
            txtUserEmail.Text = string.Empty;
            txtFilter.Text = string.Empty;
            txtExcludedFilter.Text = string.Empty;
            txtIncludedFilter.Text = string.Empty;
            //lstExclusionUserAlertsExcluded.Items.Clear();
            lstExclusionUserAlertsIncluded.Items.Clear();
            lstExclusionUserAlertsIncluded1.Items.Clear();
            lstExclusionUserAlertsExcluded1.Items.Clear();
            lstUserAlerts.ClearSelection();
        }

        private void EnableDisableControls(bool isControlEnabled)
        {
            txtUserName.Enabled = isControlEnabled;
            chkNameActive.Enabled = isControlEnabled;
            txtUserEmail.Enabled = isControlEnabled;
            btnAddOne.Enabled = isControlEnabled;
            btnAddAll.Enabled = isControlEnabled;
            btnRemoveOne.Enabled = isControlEnabled;
            btnRemoveAll.Enabled = isControlEnabled;
            btnSave.Enabled = isControlEnabled;
            btnCancel.Enabled = isControlEnabled;
            txtIncludedFilter.Enabled = isControlEnabled;
            txtExcludedFilter.Enabled = isControlEnabled;
         
        }
        #endregion

        #region Get / Display

        private void BindSideList(ExclusionUserAlertsEntity objEntity)
        {
            lstUserAlerts.DataSource = _objManager.GetExclusionUserAlertsSideList(objEntity);
            Session["ActiveUserAlerts"] = _objManager.GetExclusionUserAlertsSideList(objEntity);
            lstUserAlerts.DataTextField = "Name";
            lstUserAlerts.DataValueField = "UserExclusionAlertsID";
            lstUserAlerts.DataBind();
        }

        private void BindData(long UserExclusionAlertsID)
        {
            var result = _objManager.GetExclusionUserAlerts(new ExclusionUserAlertsEntity { UserExclusionAlertsID = UserExclusionAlertsID }).SingleOrDefault();//Todo 
            if (result != null)
            {
                txtUserName.Text = result.Name;
                txtUserEmail.Text = result.EmailAddress;
                if (result.Active != null) chkNameActive.Checked = (bool)result.Active;
                hdnUserAlertsID.Value = Convert.ToString(UserExclusionAlertsID);
                string ExclusionPlansIds = result.ExclusionPlansIds;
                BindExclusionPlans(result.ExclusionPlansList);
            }
        }

        private void BindExclusionPlans(List<ExclusionPlanList> objList)
        {
            var source = _objManager.GetAllListExclusionPlans(true);
            if (objList.Count > 0)
            {
                var assignPropertyType = objList;
                if (assignPropertyType.Count > 0)
                {
                    if (source != null && source.Tables[0].Rows.Count > 0)
                    {
                        var check = source.Tables[0].AsEnumerable().Where(x => assignPropertyType.All(p2 => p2.ID != x.Field<Int64>("ID"))).ToList();//todo
                        if (check.Any())
                            lstExclusionUserAlertsExcluded.DataSource = check.CopyToDataTable();
                        else
                        {
                            lstExclusionUserAlertsExcluded.DataSource = check;
                        }

                        lstExclusionUserAlertsExcluded.DataTextField = "ExclusionPlanName";
                        lstExclusionUserAlertsExcluded.DataValueField = "ID";
                        lstExclusionUserAlertsExcluded.DataBind();
                    }
                    lstExclusionUserAlertsIncluded.DataSource = assignPropertyType;
                    lstExclusionUserAlertsIncluded.DataTextField = "ExclusionPlanName";
                    lstExclusionUserAlertsIncluded.DataValueField = "ID";
                    lstExclusionUserAlertsIncluded.DataBind();
                }
                else
                {
                    if (source != null && source.Tables[0].Rows.Count > 0)
                    {

                        lstExclusionUserAlertsExcluded.DataSource = source;
                        lstExclusionUserAlertsExcluded.DataTextField = "ExclusionPlanName";
                        lstExclusionUserAlertsExcluded.DataValueField = "ID";
                        lstExclusionUserAlertsExcluded.DataBind();
                    }
                }
            }
            else
            {
                if (source != null && source.Tables[0].Rows.Count > 0)
                {
                    lstExclusionUserAlertsExcluded.DataSource = source;
                    lstExclusionUserAlertsExcluded.DataTextField = "ExclusionPlanName";
                    lstExclusionUserAlertsExcluded.DataValueField = "ID";
                    lstExclusionUserAlertsExcluded.DataBind();
                }
            }

            FilterExclusionUserAlertsType(null);
        }
        #endregion

        #region Save / Updated
        protected void btnSave_OnClick(object sender, EventArgs e)
        {
            ExclusionUserAlertsEntity objEntity = new ExclusionUserAlertsEntity();
            objEntity.UserExclusionAlertsID = Convert.ToInt64(hdnUserAlertsID.Value);
            objEntity.Name = txtUserName.Text.Trim();
            objEntity.EmailAddress = txtUserEmail.Text.Trim();
            objEntity.Active = chkNameActive.Checked;
            objEntity.UpdatedBy = _objSessionInfo.LoginName;
            objEntity.UpdatedDate = DateTime.Now;
            objEntity.CreatedBy = _objSessionInfo.LoginName;
            objEntity.CreatedDate = DateTime.Now;
            string exclusionPlansIds = lstExclusionUserAlertsIncluded.Items.Cast<ListItem>().Aggregate(string.Empty, (current, item) => current + (item.Value + ","));
            if (exclusionPlansIds != string.Empty)
            {
                exclusionPlansIds = exclusionPlansIds.Substring(0, exclusionPlansIds.Length - 1);

            }
            objEntity.ExclusionPlansIds = exclusionPlansIds;

            long _out = hdnUserAlertsID.Value == "0"
                ? _objManager.InsertExclusionUserAlerts(objEntity)
                : _objManager.UpdateExclusionUserAlerts(objEntity);

            if (_out > 0)
            {
                string message = string.Format("Record {0} successfully", (hdnUserAlertsID.Value == "0" ? "inserted" : "updated"));
                ClearControls();
                EnableDisableControls(false);
                ApplyListBoxFilter();
                lblMessage.Text = message;
            }
            else
            {
                lblMessage.Text = "User Name already exists.";
            }
        }
        
        protected void btnAddExclusionUser_Click(object sender, ImageClickEventArgs e)
        {
            lblMessage.Text = "";
            ViewState["Choice"] = "Add";
            ClearControls();
            EnableDisableControls(true);
            chkNameActive.Checked = true;
            BindExclusionPlans(new List<ExclusionPlanList>());
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            lstUserAlerts.SelectedIndex = -1;
            ClearControls();
            EnableDisableControls(false);
        }
        #endregion

        #region UserAlerts SideList Binding and Filter Criteria
        protected void lstUserAlerts_OnSelectedIndexChanged(object sender, EventArgs e)
        {
            lblMessage.Text = "";
            BindData(Convert.ToInt64(lstUserAlerts.SelectedValue));
            ViewState["SelectedID"] = Convert.ToInt64(lstUserAlerts.SelectedValue);
            EnableDisableControls(_objGroupPermission.EXCLUSIONALERTVIEW);
            btnSave.Enabled = _objGroupPermission.EXCLUSIONALERTUPDATE;
            if (_objGroupPermission.EXCLUSIONALERTUPDATE == false)
            {
                EnableDisableControls(false);
            }



        }

        protected void btnActive_Click(object sender, EventArgs e)
        {
            hidActiveFilter.Value = ActiveFilter.Active.ToString();
            ApplyListBoxFilter();
        }

        protected void btnInactive_Click(object sender, EventArgs e)
        {
            hidActiveFilter.Value = ActiveFilter.Inactive.ToString();
            ApplyListBoxFilter();
        }

        protected void btnAll_Click(object sender, EventArgs e)
        {
            hidActiveFilter.Value = ActiveFilter.All.ToString();
            ApplyListBoxFilter();
        }

        protected void btntxtFilter_Click(object sender, ImageClickEventArgs e)
        {
            ApplyListBoxFilter();
        }

        private void ApplyListBoxFilter()
        {
            EnableDisableControls(false);
            lblMessage.Text = "";
            var objEntity = new ExclusionUserAlertsEntity();
            if (hidActiveFilter.Value == ActiveFilter.Active.ToString())
            {
                objEntity.Active = true;
                btnActive.CssClass = "LINKON";
                btnInactive.CssClass = btnAll.CssClass = "LINKOFF";
            }
            else if (hidActiveFilter.Value == ActiveFilter.Inactive.ToString())
            {
                objEntity.Active = false;
                btnInactive.CssClass = "LINKON";
                btnActive.CssClass = btnAll.CssClass = "LINKOFF";
            }
            else if (hidActiveFilter.Value == ActiveFilter.All.ToString())
            {
                objEntity.Active = null;
                btnAll.CssClass = "LINKON";
                btnInactive.CssClass = btnActive.CssClass = "LINKOFF";
            }
            objEntity.Name = !string.IsNullOrEmpty(txtFilter.Text) ? txtFilter.Text : null;
            ClearControls();
            BindSideList(objEntity);


        }
        #endregion

        #region ExclusionUserAlerts Selection Box Events
        private void FilterExclusionUserAlertsType(string Tag)
        {
            if (Tag == "Not Included")
            {
                lstExclusionUserAlertsExcluded1.Items.Clear();
                foreach (ListItem item in lstExclusionUserAlertsExcluded.Items)
                {
                    if (item.Text.ToUpper().Contains(txtExcludedFilter.Text.ToUpper()))
                        lstExclusionUserAlertsExcluded1.Items.Add(item);

                }
            }
            else if (Tag == "Included")
            {
                lstExclusionUserAlertsIncluded1.Items.Clear();
                foreach (ListItem item in lstExclusionUserAlertsIncluded.Items)
                {
                    if (item.Text.ToUpper().Contains(txtIncludedFilter.Text.ToUpper()))
                        lstExclusionUserAlertsIncluded1.Items.Add(item);
                }
            }
            else
            {
                lstExclusionUserAlertsExcluded1.Items.Clear();
                foreach (ListItem item in lstExclusionUserAlertsExcluded.Items)
                {
                    if (item.Text.ToUpper().Contains(txtExcludedFilter.Text.ToUpper()))
                        lstExclusionUserAlertsExcluded1.Items.Add(item);

                }
                lstExclusionUserAlertsIncluded1.Items.Clear();
                foreach (ListItem item in lstExclusionUserAlertsIncluded.Items)
                {
                    if (item.Text.ToUpper().Contains(txtIncludedFilter.Text.ToUpper()))
                        lstExclusionUserAlertsIncluded1.Items.Add(item);
                }
            }
        }

        protected void imgExcludedFilter_Click(object sender, EventArgs e)
        {
            FilterExclusionUserAlertsType("Not Included");
        }

        protected void imgIncludedFilter_Click(object sender, EventArgs e)
        {
            FilterExclusionUserAlertsType("Included");
        }
        protected void btnAddOne_Click(object sender, EventArgs e)
        {
            MoveExclusionUserAlerts(true);
            FilterExclusionUserAlertsType(null);
        }
        protected void btnRemoveOne_Click(object sender, EventArgs e)
        {
            MoveExclusionUserAlerts(false);
            FilterExclusionUserAlertsType(null);
        }
        protected void btnAddAll_Click(object sender, EventArgs e)
        {
            MoveAllExclusionUserAlerts(true);
            FilterExclusionUserAlertsType(null);
        }
        protected void btnRemoveAll_Click(object sender, EventArgs e)
        {
            MoveAllExclusionUserAlerts(false);
            FilterExclusionUserAlertsType(null);
        }
        private void MoveExclusionUserAlerts(bool isAdd)
        {
            try
            {
                if (isAdd)// means if you add items to the right box
                {
                    for (int i = lstExclusionUserAlertsExcluded1.Items.Count - 1; i >= 0; i--)
                    {
                        if (lstExclusionUserAlertsExcluded1.Items[i].Selected)
                        {
                            lstExclusionUserAlertsIncluded.Items.Add(lstExclusionUserAlertsExcluded1.Items[i]);
                            lstExclusionUserAlertsIncluded.ClearSelection();
                            lstExclusionUserAlertsExcluded.Items.Remove(lstExclusionUserAlertsExcluded1.Items[i]);
                        }
                    }
                }

                else // means if you remove items from the right box and add it back to the left box
                {
                    for (int i = lstExclusionUserAlertsIncluded1.Items.Count - 1; i >= 0; i--)
                    {
                        if (lstExclusionUserAlertsIncluded1.Items[i].Selected)
                        {
                            lstExclusionUserAlertsExcluded.Items.Add(lstExclusionUserAlertsIncluded1.Items[i]);
                            lstExclusionUserAlertsExcluded.ClearSelection();
                            lstExclusionUserAlertsIncluded.Items.Remove(lstExclusionUserAlertsIncluded1.Items[i]);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("MoveExclusionUserAlerts", "ExclusionUserAlerts", ex.Message);

            }
            FilterExclusionUserAlertsType(null);
        }
        private void MoveAllExclusionUserAlerts(bool isAddAll)
        {
            try
            {
                if (isAddAll)// means if you add ALL items to the right box
                {
                    for (int i = 0; i <= lstExclusionUserAlertsExcluded1.Items.Count - 1; i++)
                    {
                        lstExclusionUserAlertsIncluded.Items.Add(lstExclusionUserAlertsExcluded1.Items[i]);
                        lstExclusionUserAlertsExcluded.Items.Remove(lstExclusionUserAlertsExcluded1.Items[i]);
                    }
                    lstExclusionUserAlertsIncluded.ClearSelection();
                }
                else // means if you remove ALL items from the right box and add it back to the left box
                {
                    for (int i = 0; i <= lstExclusionUserAlertsIncluded1.Items.Count - 1; i++)
                    {
                        lstExclusionUserAlertsExcluded.Items.Add(lstExclusionUserAlertsIncluded1.Items[i]);
                        lstExclusionUserAlertsIncluded.Items.Remove(lstExclusionUserAlertsIncluded1.Items[i]);
                    }
                    lstExclusionUserAlertsExcluded.ClearSelection();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("MoveAllExclusionUserAlerts", "ExclusionUserAlerts", ex.Message);

            }
            FilterExclusionUserAlertsType(null);
        }
        #endregion
    }
}

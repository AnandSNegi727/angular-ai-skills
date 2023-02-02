using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.BUSINESS;
using ATI.Loyalty.WebApp.Entity;
using Infragistics.Web.UI.GridControls;

namespace ATI.Loyalty.WebApp
{
    public partial class ManageRestrictedPermissions : System.Web.UI.Page
    {
        #region PUBLIC DEECLARATIONS
        
        string UserName = string.Empty;
        GroupPermissionInfo objGroupPermission;

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserSessionData"] == null)
                Response.Redirect("Login.aspx");

            if (Session["GROUPPERMISSIONS"] != null)
                objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];

            if (!objGroupPermission.VIEWRESTRICTEDPERMISSIONS)
            {
                const string msg = "User does not have permissions to use this function";
                ScriptManager.RegisterStartupScript(Page, GetType(), "ManageRestrictedPermissions", "PumaMessage('" + msg + "', 'Manage Restricted Permissions');", true);
                return;
            }

            btnEditFunSave.Visible = objGroupPermission.SAVERESTRICTEDPERMISSIONS;
            btnEditFunCancel.Visible = objGroupPermission.SAVERESTRICTEDPERMISSIONS;

            try
            {
                if (!IsPostBack)
                {
                    BindFunctionCategory();
                    if (Session["PlayerId"] != null)
                        Session["PlayerId"] = null;
                    Session["actions"] = "";

                    long? functionCategoryId = null;
                    LoadAllPermssions(functionCategoryId);
                }

                SessionInfo objgetSessionInfo = new SessionInfo();
                objgetSessionInfo = (SessionInfo)Session["UserSessionData"];
                UserName = objgetSessionInfo.LoginName;

                if (Session["GROUPPERMISSIONS"] != null)
                {
                    objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                }
                lblNewMessage.Text = string.Empty;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "ManageRestrictedPermissions", ex.Message);
            }
        }

        private void SaveAllPermssions()
        {
            try
            {
                AccessControlManager objAccessControlManager = new AccessControlManager();

                SessionInfo objSessionInfo = (SessionInfo)Session["UserSessionData"];

                long? functionCategoryId = Convert.ToInt64(ddlEditFunCat.SelectedValue);
                functionCategoryId = functionCategoryId == 0 ? (long?)null : functionCategoryId;

                DataSet ds = objAccessControlManager.GetRestrictedPermission(functionCategoryId);

                string hasAccess = "";
                if (ds != null)
                {
                    if (ds.Tables.Count > 0)
                    {
                        DataTable dt = ds.Tables[0];

                        foreach (DataRow dr in dt.Rows)
                        {
                            foreach (GridRecord grow in wdgEditFunction.Rows)
                            {
                                string functionId = Convert.ToString(grow.Items[0].Value);
                                bool isSelected = Convert.ToBoolean(grow.Items[1].Value);

                                if (dr["FunctionID"].ToString() == functionId)
                                {
                                    dr["IsRestricted"] = isSelected;
                                    break;
                                }
                            }
                            if ((bool)dr["IsRestricted"])
                                hasAccess += dr["FunctionId"] + ",";
                        }
                    }

                    if (hasAccess != "")
                        hasAccess = hasAccess.Substring(0, hasAccess.Length - 1);
                    objAccessControlManager.CreateRestrictedPermission(hasAccess, UserName);
                    Session["actions"] = "";
                    lblNewMessage.Text = "Permissions Saved";
                    lblNewMessage.ForeColor = System.Drawing.Color.Green;
                }
            }
            catch (Exception ex)
            {
                lblNewMessage.Text = "Permissions Not Saved";
                lblNewMessage.ForeColor = System.Drawing.Color.Red;
                ErrorLoggerDAL.ErrorLog("SaveAllPermssions", "ManageRestrictedPermissions", ex.Message);
            }
        }


        private void LoadAllPermssions(long? categoryId = null)
        {
            try
            {
                AccessControlManager objAccessControlManager = new AccessControlManager();
                SessionInfo objSessionInfo = (SessionInfo)Session["UserSessionData"];

                DataSet ds = objAccessControlManager.GetRestrictedPermission(categoryId);

                DataTable dt = ds.Tables[0];

                dt.PrimaryKey = new DataColumn[] { dt.Columns["FunctionID"] };

                wdgEditFunction.ClearDataSource();

                wdgEditFunction.DataSource = dt;
                wdgEditFunction.DataKeyFields = "FunctionID";
                wdgEditFunction.DataBind();
                

                if (categoryId != null || !string.IsNullOrEmpty(txtEditFuncSearch.Text))
                {
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "RefreshList", "RefreshPermissions();", true);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("loadAllPermssions", "Manage Restricted Permissions", ex.Message);
            }
        }

        protected void btn_RefreshPermissions_Click(object sender, EventArgs e)
        {
            try
            {
                long? functionCategoryId = Convert.ToInt64(ddlEditFunCat.SelectedValue);
                functionCategoryId = functionCategoryId == 0 ? (long?)null : functionCategoryId;

                AccessControlManager objAccessControlManager = new AccessControlManager();

                SessionInfo objSessionInfo = (SessionInfo)Session["UserSessionData"];

                DataSet ds = objAccessControlManager.GetRestrictedPermission(functionCategoryId);

                string search = txtEditFuncSearch.Text.ToUpper().Trim();

                string searchString = "FunctionCode LIKE '%" + search + "%'";
                ds.Tables[0].DefaultView.RowFilter = searchString;

                DataTable dt = ds.Tables[0];

                dt.PrimaryKey = new DataColumn[] { dt.Columns["FunctionID"] };

                wdgEditFunction.ClearDataSource();

                wdgEditFunction.DataSource = dt;
                wdgEditFunction.DataBind();
                wdgEditFunction.DataKeyFields = "FunctionId";
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btn_RefreshPermissions_Click", "Manage Restricted Permissions", ex.Message);
            }
        }

        private void BindFunctionCategory()
        {
            try
            {
                AccessControlManager objAccessControlManager = new AccessControlManager();
                ddlEditFunCat.Items.Clear();
                ddlEditFunCat.DataSource = objAccessControlManager.GetFunctionCategoryList();
                ddlEditFunCat.DataTextField = "Category";
                ddlEditFunCat.DataValueField = "FunctionCategoryID";
                ddlEditFunCat.DataBind();

                ddlEditFunCat.Items.Insert(0, new ListItem { Text = "All", Value = "0" });
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindFunctionCategory", "Manage Restricted Permissions", ex.Message);
            }
        }

        protected void ddlEditFunCat_change(object sender, EventArgs e)
        {
            try
            {
                txtEditFuncSearch.Text = "";
                long? functionCategoryId = Convert.ToInt64(ddlEditFunCat.SelectedValue);
                functionCategoryId = functionCategoryId == 0 ? (long?)null : functionCategoryId;
                LoadAllPermssions(functionCategoryId);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ddlEditFunCat_change", "Manage Restricted Permissions", ex.Message);
            }
        }

        protected void btnEditFunSearch_click(object sender, EventArgs e)
        {
            long? functionCategoryId = Convert.ToInt64(ddlEditFunCat.SelectedValue);
            functionCategoryId = functionCategoryId == 0 ? (long?)null : functionCategoryId;
            LoadAllPermssions(functionCategoryId);
        }

        protected void iBtnClearSearch_click(object sender, EventArgs e)
        {
            txtEditFuncSearch.Text = "";
            btnEditFunSearch_click(sender, e);
        }
        protected void btnEditFunSave_click(object sender, EventArgs e)
        {
            try
            {
                SaveAllPermssions();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnEditFunSave_click", "ManageRestrictedPermissions", ex.Message);
            }

            long? functionCategoryId = Convert.ToInt64(ddlEditFunCat.SelectedValue);
            functionCategoryId = functionCategoryId == 0 ? (long?)null : functionCategoryId;
            LoadAllPermssions(functionCategoryId);

            try
            {
                string _GroupList = string.Empty;
                if (Session["ADGroupList"] != null)
                {
                    _GroupList = Convert.ToString(Session["ADGroupList"]);
                }
                GroupPermissionManager objGroupPermissionManager = new GroupPermissionManager();
                Session["GROUPPERMISSIONS"] = objGroupPermissionManager.GetFilteredGroupPermissions(_GroupList, Convert.ToBoolean(Session[GlobalConstants.IsRestrictedPermission]));
                ReloadMenuList();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnEditFunSave_click", "Manage Restricted Permissions", ex.Message);
            }
        }

        protected void btnEditFunCancel_click(object sender, EventArgs e)
        {
            try
            {
                ddlEditFunCat.SelectedIndex = 0;
                wdgEditFunction.ClearDataSource();
                LoadAllPermssions();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnEditFunCancel_click", "Manage Restricted Permissions", ex.Message);
            }
        }


        #region RELOAD MENULIST

        private void ReloadMenuList()
        {
            try
            {
                string _AdGroupList = string.Empty;
                if (Session["ADGroupList"] != null)
                {
                    _AdGroupList = Convert.ToString(Session["ADGroupList"]);
                }
                List<MenuDetailsInfo> lstMenuDetailsInfo = new List<MenuDetailsInfo>();
                MenuManager ObjMenu = new MenuManager();
                lstMenuDetailsInfo = ObjMenu.getAccessMenu(_AdGroupList, Convert.ToBoolean(Session[GlobalConstants.IsRestrictedPermission]));
                RemoveExtraMenuLink(lstMenuDetailsInfo);
                Session["MenuDetails"] = lstMenuDetailsInfo;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ReloadMenuList", "Manage Restricted Permissions", ex.Message);
            }
        }

        private void RemoveExtraMenuLink(List<MenuDetailsInfo> lstMenuDetailsInfo)
        {
            try
            {
                var index = 1;
                var rewardsMenulst = lstMenuDetailsInfo.Where(i => i.MenuName == "ManageRewardsRuleList" && i.HasAccess == "Y").ToList();
                if (rewardsMenulst.Count() > 1)
                {
                    foreach (var rewards in rewardsMenulst)
                    {
                        if (rewardsMenulst.Count() > index)
                            lstMenuDetailsInfo.Remove(rewards);
                        index = index + 1;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("RemoveExtraMenuLink", "Manage Restricted Permissions", ex.Message);
            }
        }

        #endregion

        protected void wdgEditFunction_DataFiltering(object sender, FilteringEventArgs e)
        {
            try
            {
                long? functionCategoryId = Convert.ToInt64(ddlEditFunCat.SelectedValue);
                functionCategoryId = functionCategoryId == 0 ? (long?)null : functionCategoryId;
                LoadAllPermssions(functionCategoryId);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("wdgEditFunction_DataFiltering", "Manage Restricted Permissions", ex.Message);
            }
        }
    }
}
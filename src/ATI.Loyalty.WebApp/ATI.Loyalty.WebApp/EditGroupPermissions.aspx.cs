using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BUSINESS.DAL;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.BUSINESS;
using ATI.Loyalty.WebApp.Entity;
using Infragistics.Web.UI.GridControls;
using System.Reflection;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Utilities;
using ClosedXML.Excel;
using System.IO;
using ATI.Loyalty.Common.Data2.DAL.Abstractions;
using ATI.Loyalty.Common.Data2.DAL.Repositories;
using ATI.Loyalty.Common.Data2.Helper;
using System.Configuration;

namespace ATI.Loyalty.WebApp
{
    public partial class EditGroupPermissions : BasePage
    {
        #region Private Variables

        DataSet dsADUserGroups;
        string UserName = string.Empty;
        GroupPermissionInfo objGroupPermission;
        SessionInfo sessionInfo;
        #endregion

        #region Constants
        private const string USER_SESSION_DATA = "UserSessionData";
        private const string LOGIN_PROPERTIES = "LoginProperties";
        private const string ADGROUP_NAME = "ADGroupName";
        private const string ADGROUP_ID = "ADGroupID";
        private const string IS_ACTIVE = "isActive";
        private const string FUNCTION_ID = "FunctionID";
        private const string PROPERTY_ID = "PropertyID";
        private const string COMMA_SEPERATOR = ",";
        private const string YES = "Y";
        private const string DEFAULT_FLAG = "DefaultFlag";
        private const string COPY_PERMISSION_ERROR = "Error while copying configuration to Destination User Group.";
        private const string INVALID_USER_GROUP_ERROR = "Source/Destination User Group is invalid.";
        private const string ID_Constant = "ID";
        private const string DEPARTMENT_ID = "DepartmentID";
        private const string PLAYER_ID = "PlayerId";
        private const string ACTIONS = "actions";
        private const string GROUP_PERMISSIONS = "GROUPPERMISSIONS";
        private const string Table1 = "Table1";
        private const string Content_Type = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
        private const string Content_Disposition = "content-disposition";
        private const string TemplateFileName = "UserGroupAndPermissionUploadTemplate.xlsx";
        private const string ExportFileName = "UserGroupAndPermissionUpload.xlsx";
        private const string Exlsheet1 = "ADGroups";
        private const string Exlsheet2 = "GroupPermissions";
        private const string ColUserGroup = "User Group";
        private const string ColPermissionName = "Permission Name";
        private const string ColCategory = "Category";
        private const string ColDescription = "Description";
        private const string ColEnable = "Enable(Y/N)";
        private const string ColGlobal = "Global(Y/N)";
        private const string ColProperty = "Property";
        private const string AttachmentFile = "attachment;filename=";
        #endregion

        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                sessionInfo = (SessionInfo)Session[USER_SESSION_DATA];
                UserName = sessionInfo.LoginName;
                if (!IsPostBack)
                {

                    if (this.ValidatePageOnInitialization("VIEWPERMISSIONS", "VIEW PERMISSIONS", ref sessionInfo, ref objGroupPermission, CommonPopup))
                    {

                        BindFunctionCategory();
                        populateActiveDirectoryGroups();
                        ddlUsergrp_SelectedIndexChanged(ddlUsergrp, e);
                        if (Session[PLAYER_ID] != null)
                            Session[PLAYER_ID] = null;
                        Session[ACTIONS] = string.Empty;
                        lblMessage.Text = string.Empty;

                    }
                }
                if (Session[GROUP_PERMISSIONS] != null)
                {
                    objGroupPermission = (GroupPermissionInfo)Session[GROUP_PERMISSIONS];
                    if (!objGroupPermission.MODIFYPERMISSIONS)
                    {
                        btnSave.Enabled = false;
                    }
                }
                setPermissions();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }

        }

        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }

        #region POPULATE ACTIVEDIRECTORY GROUPS
        private void populateActiveDirectoryGroups()
        {
            try
            {
                SessionInfo objSessionInfo = (SessionInfo)Session["UserSessionData"];

                Session["UserSessionData"] = objSessionInfo;
                AccessControlManager objaccesscontrolmanager = new AccessControlManager();
                ///if signed on user Global Privilege is false populating AD Groups which are sharing the cached properties 
                /// else populating all properties
                if (objSessionInfo.GlobalPrivilege == false)
                {
                    StringBuilder sb = (StringBuilder)Session["LoginProperties"];
                    dsADUserGroups = objaccesscontrolmanager.getActiveDirectoryGroupsByPropIdList(sb.ToString());
                }
                else
                {
                    dsADUserGroups = objaccesscontrolmanager.getActiveDirectoryGroups();
                }
                ddlUsergrp.DataSource = dsADUserGroups;
                ddlUsergrp.DataTextField = "ADGroupName";
                ddlUsergrp.DataValueField = "ADGroupID";
                ddlUsergrp.DataBind();

                ddlUsergrp.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }

        }
        #endregion

        #region GET SITES
        #region GET SELECTED SITES
        private void getSelectedSites()
        {
            try
            {
                lstselectedSites.Items.Clear();
                hdnDefaultSiteId.Value = "0";
                Session["ActualDefaultsite"] = null;
                AccessControlManager objAccessControlManager = new AccessControlManager();
                DataSet DSSites = objAccessControlManager.getSitesforAdGroup(Convert.ToInt64(ddlUsergrp.SelectedValue.ToString()), "Y");
                StringBuilder SbPropertyList = (StringBuilder)Session["LoginProperties"];


                DataView dv = new DataView(DSSites.Tables[0]);
                SessionInfo objSessionInfo = (SessionInfo)Session["UserSessionData"];
                if (objSessionInfo.GlobalPrivilege == false)
                {
                    string strIds = SbPropertyList.ToString().Substring(0, SbPropertyList.ToString().Length - 1);
                    dv.RowFilter = "PropertyID in(" + strIds + ")";
                }

                if (DSSites.Tables[0].Rows.Count > 0)
                {
                    lstselectedSites.DataSource = dv;
                    lstselectedSites.DataTextField = "SiteName";
                    lstselectedSites.DataValueField = "PropertyID";
                    lstselectedSites.DataBind();
                }
                ViewState["RightSite"] = DSSites;
                DataRow[] Dr = DSSites.Tables[0].Select("DefaultFlag=1");
                if (Dr.Length > 0)
                {
                    hdnDefaultSiteId.Value = Dr[0]["PropertyID"].ToString();
                    Session["ActualDefaultsite"] = Dr[0]["PropertyID"].ToString();
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }

        }
        #endregion

        #region GET NON SELECTED SITES
        private void getSites()
        {
            try
            {

                LstNonselectedsites.Items.Clear();
                SessionInfo objSessionInfo = (SessionInfo)Session["UserSessionData"];
                AccessControlManager objaccesscontrolmanager = new AccessControlManager();
                if (objSessionInfo.GlobalPrivilege)
                {
                    AccessControlManager objAccessControlManager = new AccessControlManager();
                    DataSet DSSites = objAccessControlManager.getSitesforAdGroup(Convert.ToInt64(ddlUsergrp.SelectedValue.ToString()), "N");
                    if (DSSites.Tables[0].Rows.Count > 0)
                    {
                        LstNonselectedsites.DataSource = DSSites;
                        LstNonselectedsites.DataTextField = "SiteName";
                        LstNonselectedsites.DataValueField = "PropertyID";
                        LstNonselectedsites.DataBind();
                    }

                    ViewState["LeftSite"] = DSSites;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }
        #endregion
        #endregion

        private void saveAllPermssions()
        {
            try
            {
                AccessControlManager objAccessControlManager = new AccessControlManager();

                SessionInfo objSessionInfo = (SessionInfo)Session["UserSessionData"];

                DataSet ds = objAccessControlManager.getFunctionsForUSerGroupAll(Convert.ToInt64(ddlUsergrp.SelectedValue.ToString()), objSessionInfo.GlobalPrivilege);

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
                                    dr["isActive"] = isSelected;
                                    break;
                                }
                            }
                            if ((bool)dr["isActive"])
                                hasAccess += dr["FunctionId"] + ",";
                        }
                    }

                    if (hasAccess != "")
                        hasAccess = hasAccess.Substring(0, hasAccess.Length - 1);
                    UpdateUserPermissioninBulk(objAccessControlManager, hasAccess);
                    Session["actions"] = "";
                    lblMessage.Text = (string)GetLocalResourceObject("SAVE_PERMISSION");
                    lblMessage.ForeColor = System.Drawing.Color.Green;
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = (string)GetLocalResourceObject("Save_Error");
                lblMessage.ForeColor = System.Drawing.Color.Red;
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private void loadAllPermssions(long? categoryId = null)
        {
            try
            {
                AccessControlManager objAccessControlManager = new AccessControlManager();
                SessionInfo objSessionInfo = (SessionInfo)Session["UserSessionData"];

                DataSet ds = objAccessControlManager.getFunctionsForUSerGroupAll(Convert.ToInt64(ddlUsergrp.SelectedValue.ToString()), objSessionInfo.GlobalPrivilege);
                DataTable dt = ds.Tables[0];

                dt.PrimaryKey = new DataColumn[] { dt.Columns["FunctionID"] };

                wdgEditFunction.ClearDataSource();

                wdgEditFunction.DataSource = dt;
                wdgEditFunction.DataBind();
                wdgEditFunction.DataKeyFields = "FunctionId";

                if (categoryId != null || !string.IsNullOrEmpty(txtEditFuncSearch.Text))
                {
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "RefreshList", "RefreshPermissions();", true);
                }

                if (objGroupPermission == null && Session["GROUPPERMISSIONS"] != null)
                {
                    objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                }

                if (objGroupPermission != null && objGroupPermission.MODIFYPERMISSIONS)
                {
                    btnEditFunSave.Enabled = true;
                }
                else
                {
                    btnEditFunSave.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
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

                DataSet ds = objAccessControlManager.getFunctionsForUSerGroupAll(Convert.ToInt64(ddlUsergrp.SelectedValue.ToString()), objSessionInfo.GlobalPrivilege, functionCategoryId);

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
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        #region GET DEPARTMENT

        private void GetDept()
        {
            try
            {
                LstNonSelectedLocation.Items.Clear();
                LstSelectedLocation.Items.Clear();
                var objSessionInfo = (SessionInfo)Session["UserSessionData"];
                var objAdGroupDepartmentDal = new ADGroupDepartmentDAL();
                if (objSessionInfo.GlobalPrivilege)
                {
                    DataSet dsDeptAll = objAdGroupDepartmentDal.GetAllDepartment();

                    DataSet dsSelectedDepByAd =
                        objAdGroupDepartmentDal.GetAllDepartmentByADGroup(Convert.ToInt64(ddlUsergrp.SelectedValue));

                    var query = (from ds1 in dsDeptAll.Tables[0].AsEnumerable()
                                 join ds2 in dsSelectedDepByAd.Tables[0].AsEnumerable()
                                     on ds1.Field<long>("ID")
                                     equals ds2.Field<long>("DepartmentID")
                                 select ds1);

                    var dtSelecteds = new DataTable();
                    if (query.Any())
                    { dtSelecteds = query.CopyToDataTable(); }


                    DataTable dtNonSelecteds = null;
                    if (dtSelecteds.Rows.Count >= 1)
                    {
                        var query1 = (from a in dsDeptAll.Tables[0].AsEnumerable()
                                      join b in dsSelectedDepByAd.Tables[0].AsEnumerable()
                                      on
                                      a["ID"].ToString() equals b["DepartmentID"].ToString()
                                      into g
                                      where g.Count() == 0
                                      select a);

                        if (query1.Any())
                            dtNonSelecteds = query1.CopyToDataTable();
                    }
                    else
                    {
                        dtNonSelecteds = dsDeptAll.Tables[0];
                    }

                    BindNonSelected(dtNonSelecteds);
                    BindSelected(dtSelecteds);

                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        #endregion

        #region Private Methods


        private void MoveSiteItems(bool isAdd)
        {
            try
            {
                if (isAdd)// means if you add items to the right box
                {
                    for (int i = LstNonselectedsites.Items.Count - 1; i >= 0; i--)
                    {
                        if (LstNonselectedsites.Items[i].Selected)
                        {
                            if (Session["ActualDefaultsite"] != null)//if defaultsite already set..set it back 
                            {
                                if (LstNonselectedsites.Items[i].Value == Session["ActualDefaultsite"].ToString())
                                {
                                    hdnDefaultSiteId.Value = LstNonselectedsites.Items[i].Value;
                                }
                            }

                            lstselectedSites.Items.Add(LstNonselectedsites.Items[i]);
                            lstselectedSites.ClearSelection();
                            LstNonselectedsites.Items.Remove(LstNonselectedsites.Items[i]);
                        }
                    }
                }

                else // means if you remove items from the right box and add it back to the left box
                {
                    for (int i = lstselectedSites.Items.Count - 1; i >= 0; i--)
                    {
                        if (lstselectedSites.Items[i].Selected)
                        {
                            //defaultsite if moved to left side remove the defaultsetting
                            if (lstselectedSites.Items[i].Value == hdnDefaultSiteId.Value)
                            {
                                hdnDefaultSiteId.Value = "0";
                                chkDefaultSite.Checked = false;
                            }

                            LstNonselectedsites.Items.Add(lstselectedSites.Items[i]);
                            LstNonselectedsites.ClearSelection();
                            lstselectedSites.Items.Remove(lstselectedSites.Items[i]);
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private void MoveAllSiteItems(bool isAddAll)
        {
            try
            {
                if (isAddAll)// means if you add ALL items to the right box
                {
                    for (int i = LstNonselectedsites.Items.Count - 1; i >= 0; i--)
                    {
                        lstselectedSites.Items.Add(LstNonselectedsites.Items[i]);
                        lstselectedSites.ClearSelection();
                        LstNonselectedsites.Items.Remove(LstNonselectedsites.Items[i]);

                    }
                    if (Session["ActualDefaultsite"] != null && hdnDefaultSiteId.Value == "0")
                    {
                        hdnDefaultSiteId.Value = Session["ActualDefaultsite"].ToString();
                    }

                }
                else // means if you remove ALL items from the right box and add it back to the left box
                {
                    for (int i = lstselectedSites.Items.Count - 1; i >= 0; i--)
                    {
                        LstNonselectedsites.Items.Add(lstselectedSites.Items[i]);
                        LstNonselectedsites.ClearSelection();
                        lstselectedSites.Items.Remove(lstselectedSites.Items[i]);

                    }
                    hdnDefaultSiteId.Value = "0";
                    chkDefaultSite.Checked = false;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private void MoveDepartmentItems(bool isAdd)
        {
            try
            {
                if (isAdd)// means if you add items to the right box
                {
                    for (int i = LstNonSelectedLocation.Items.Count - 1; i >= 0; i--)
                    {
                        if (LstNonSelectedLocation.Items[i].Selected)
                        {
                            LstSelectedLocation.Items.Add(LstNonSelectedLocation.Items[i]);
                            LstSelectedLocation.ClearSelection();
                            LstNonSelectedLocation.Items.Remove(LstNonSelectedLocation.Items[i]);
                        }
                    }
                }

                else // means if you remove items from the right box and add it back to the left box
                {
                    for (int i = LstSelectedLocation.Items.Count - 1; i >= 0; i--)
                    {
                        if (LstSelectedLocation.Items[i].Selected)
                        {
                            LstNonSelectedLocation.Items.Add(LstSelectedLocation.Items[i]);
                            LstNonSelectedLocation.ClearSelection();
                            LstSelectedLocation.Items.Remove(LstSelectedLocation.Items[i]);
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private void MoveAllDepartmentItems(bool isAddAll)
        {
            try
            {
                if (isAddAll)// means if you add ALL items to the right box
                {
                    for (int i = LstNonSelectedLocation.Items.Count - 1; i >= 0; i--)
                    {
                        LstSelectedLocation.Items.Add(LstNonSelectedLocation.Items[i]);
                        LstSelectedLocation.ClearSelection();
                        LstNonSelectedLocation.Items.Remove(LstNonSelectedLocation.Items[i]);
                    }
                }
                else // means if you remove ALL items from the right box and add it back to the left box
                {
                    for (int i = LstSelectedLocation.Items.Count - 1; i >= 0; i--)
                    {
                        LstNonSelectedLocation.Items.Add(LstSelectedLocation.Items[i]);
                        LstNonSelectedLocation.ClearSelection();
                        LstSelectedLocation.Items.Remove(LstSelectedLocation.Items[i]);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private void BindNonSelected(DataTable dt)
        {
            try
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    LstNonSelectedLocation.DataSource = dt;
                    LstNonSelectedLocation.DataTextField = "Name";
                    LstNonSelectedLocation.DataValueField = "ID";
                    LstNonSelectedLocation.DataBind();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private void BindSelected(DataTable dt)
        {
            try
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    LstSelectedLocation.DataSource = dt;
                    LstSelectedLocation.DataTextField = "Name";
                    LstSelectedLocation.DataValueField = "ID";
                    LstSelectedLocation.DataBind();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }

        }

        #endregion Private Methods

        protected void ddlUsergrp_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                lblMessage.Text = string.Empty;
                getSites();
                getSelectedSites();
                LoadCopyGroup(true);

                long? functionCategoryId = Convert.ToInt64(ddlEditFunCat.SelectedValue);
                functionCategoryId = functionCategoryId == 0 ? (long?)null : functionCategoryId;
                loadAllPermssions(functionCategoryId);

                GetDept();
                chkDefaultSite.Checked = false;
                //set save btns visibile as false...set them true only when edited

                BtnSaveLocation.Visible = false;

                //BucketView Permission load
                if (tdBucketAssociation.Visible)
                {
                    lblMessage.Text = string.Empty;
                    long? AdGroupValue = Convert.ToInt64(ddlUsergrp.SelectedValue);
                    AdGroupValue = AdGroupValue == 0 ? (long?)null : AdGroupValue;
                    GetBucketViewPermissionFromDB(AdGroupValue);
                    BindParentBucketViewGrid();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }

        }

        /// <summary>
        /// Handles the Click event of the Btneditsites control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Btneditsites_Click(object sender, EventArgs e)
        {
            try
            {
                RemoveActiveCssOnTabs();
                Btneditsites.AddCssClass(" active");
                lblMessage.Text = string.Empty;
                lblMessage.Text = string.Empty;
                lblMessage.Text = string.Empty;
                tdBucketAssociation.Visible = false;
                pnltdBucketAssociation.Visible = false;
                tdfns.Visible = false;
                pnltdfns.Visible = false;
                tdloc.Visible = false;
                pnltdloc.Visible = false;
                tdsites.Visible = true;
                pnltdsites.Visible = true;
                tdCopyPermissions.Visible = false;
                pnltdCopyPermissions.Visible = false;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        /// <summary>
        /// Handles the Click event of the Btneditfns control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Btneditfns_Click(object sender, EventArgs e)
        {
            try
            {
                RemoveActiveCssOnTabs();
                Btneditfns.AddCssClass(" active");
                tdfns.Visible = true;
                pnltdfns.Visible = true;
                ddlEditFunCat.SelectedIndex = 0;
                loadAllPermssions();
                tdsites.Visible = false;
                pnltdsites.Visible = false;
                tdloc.Visible = false;
                pnltdloc.Visible = false;
                tdCopyPermissions.Visible = false;
                pnltdCopyPermissions.Visible = false;
                lblMessage.Text = string.Empty;
                tdBucketAssociation.Visible = false;
                pnltdBucketAssociation.Visible = false;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        /// <summary>
        /// Handles the Click event of the Btneditlocation control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Btneditlocation_Click(object sender, EventArgs e)
        {
            try
            {
                RemoveActiveCssOnTabs();
                Btneditlocation.AddCssClass(" active");
                tdloc.Visible = true;
                pnltdloc.Visible = true;
                tdsites.Visible = false;
                pnltdsites.Visible = false;
                tdfns.Visible = false;
                pnltdfns.Visible = false;
                tdCopyPermissions.Visible = false;
                pnltdCopyPermissions.Visible = false;
                lblMessage.Text = string.Empty;
                tdBucketAssociation.Visible = false;
                pnltdBucketAssociation.Visible = false;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        /// <summary>
        /// Handles the Click event of the btnCopyPermissions control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnCopyPermissions_Click(object sender, EventArgs e)
        {
            try
            {
                RemoveActiveCssOnTabs();
                btnCopyPermissions.AddCssClass(" active");
                tdCopyPermissions.Visible = true;
                pnltdCopyPermissions.Visible = true;
                tdloc.Visible = false;
                pnltdloc.Visible = false;
                tdsites.Visible = false;
                pnltdsites.Visible = false;
                tdfns.Visible = false;
                pnltdfns.Visible = false;
                lblMessage.Text = string.Empty;
                tdBucketAssociation.Visible = false;
                pnltdBucketAssociation.Visible = false;
                chkCopyBucketViewPrmsn.Checked = false;
                LoadCopyGroup(true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        /// <summary>
        /// Handles the Click event of the btnCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            try
            {
                LoadCopyGroup(true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        /// <summary>
        /// Handles the Click event of the btnSave control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (chkCopyBucketViewPrmsn.Checked)
                {
                    //write code to save bucket view permission user group wise
                    long sourceBucketAdgroupId = 0;
                    long destinationBucketAdgroupId = 0;
                    long.TryParse(ddlCopyFrom.SelectedValue, out sourceBucketAdgroupId);
                    long.TryParse(ddlCopyTo.SelectedValue, out destinationBucketAdgroupId);
                    string exceptionResult = string.Empty;
                    //FirstGet Bucket View Data according to ADGroup
                    List<BucketViewAdGroup> bucketViewAds = GetBucketViewPermissionFromDB(sourceBucketAdgroupId);

                    if (bucketViewAds.Count <= 0)
                    {
                        lblMessage.Text = (string)GetLocalResourceObject("AdGroupNotExist") + ddlCopyFrom.SelectedItem.Text;
                        lblMessage.ForeColor = System.Drawing.Color.Red;
                        return;
                    }
                    DataTable dataTable = ConversionHelper.ToDataTable(bucketViewAds);
                    DataColumnCollection columnCollection = dataTable.Columns;
                    if (columnCollection.Contains("ADGroupID"))
                    {
                        columnCollection.Remove("ADGroupID");
                    }
                    long result = _bucketViewPermission.ADGroupBucketViewPermission_InsAndUpdate(destinationBucketAdgroupId.ToString(), dataTable, out exceptionResult);

                    if (result.Equals(-1))
                    {
                        ddlUsergrp.SelectedValue = destinationBucketAdgroupId.ToString();
                        chkCopyBucketViewPrmsn.Checked = false;
                        tdfns.Visible = false;
                        pnltdfns.Visible = false;
                        tdsites.Visible = false;
                        pnltdsites.Visible = false;
                        tdloc.Visible = false;
                        pnltdloc.Visible = false;
                        tdCopyPermissions.Visible = false;
                        pnltdCopyPermissions.Visible = false;
                        ddlEditFunCat.SelectedIndex = 0;
                        tdBucketAssociation.Visible = true;
                        pnltdBucketAssociation.Visible = true;
                        txtBcktPrmsnFltr.Text = string.Empty;
                        _bucketViewCollection = null;
                        bucketViewDefaults = null;
                        GetBucketViewPermissionFromDB(destinationBucketAdgroupId);
                        BindParentBucketViewGrid();
                        lblMessage.Text = (string)GetLocalResourceObject("Copy_Persmission_SuccessMsg") + ddlCopyTo.SelectedItem.Text;
                        lblMessage.ForeColor = System.Drawing.Color.Green;
                    }
                    else
                    {
                        ddlUsergrp.SelectedValue = sourceBucketAdgroupId.ToString();
                        chkCopyBucketViewPrmsn.Checked = false;
                        tdfns.Visible = false;
                        pnltdfns.Visible = false;
                        tdsites.Visible = false;
                        pnltdsites.Visible = false;
                        tdloc.Visible = false;
                        pnltdloc.Visible = false;
                        tdCopyPermissions.Visible = false;
                        pnltdCopyPermissions.Visible = false;
                        ddlEditFunCat.SelectedIndex = 0;
                        tdBucketAssociation.Visible = true;
                        pnltdBucketAssociation.Visible = true;
                        txtBcktPrmsnFltr.Text = string.Empty;
                        _bucketViewCollection = null;
                        bucketViewDefaults = null;
                        GetBucketViewPermissionFromDB(sourceBucketAdgroupId);
                        BindParentBucketViewGrid();
                        lblMessage.Text = exceptionResult;
                        lblMessage.ForeColor = System.Drawing.Color.Red;
                    }
                }
                ADGroupDepartmentDAL adGroupDepartmentDal = new ADGroupDepartmentDAL();
                AccessControlManager objAccessControlManager = new AccessControlManager();

                long sourceAdgroupId = 0;
                long destinationAdgroupId = 0;
                long.TryParse(ddlCopyFrom.SelectedValue, out sourceAdgroupId);
                long.TryParse(ddlCopyTo.SelectedValue, out destinationAdgroupId);

                SessionInfo objSessionInfo = (SessionInfo)Session[USER_SESSION_DATA];

                if (sourceAdgroupId > 0 && destinationAdgroupId > 0)
                {
                    //Save Permissions
                    DataSet associatedPermissions = objAccessControlManager.getFunctionsForUSerGroupAll(sourceAdgroupId, objSessionInfo.GlobalPrivilege);
                    if (associatedPermissions != null && associatedPermissions.Tables.Count > 0 && associatedPermissions.Tables[0].Rows.Count > 0)
                    {
                        var data = associatedPermissions.Tables[0].AsEnumerable();
                        string activePermissions = String.Join(COMMA_SEPERATOR, (from r in data where r.Field<bool>(IS_ACTIVE) == true select r.Field<long>(FUNCTION_ID)));
                        UpdateUserPermissioninBulk(objAccessControlManager, activePermissions);
                    }
                    //Save Site Association
                    string activeSiteAssociations = string.Empty;
                    DataSet associatedSites = objAccessControlManager.getSitesforAdGroup(sourceAdgroupId, YES);
                    StringBuilder loggedinProperties = (StringBuilder)Session[LOGIN_PROPERTIES];
                    string[] properties = loggedinProperties.ToString().Split(',');
                    if (associatedSites != null && associatedSites.Tables.Count > 0 && associatedSites.Tables[0].Rows.Count > 0)
                    {
                        var data = associatedSites.Tables[0].AsEnumerable();
                        if (objSessionInfo.GlobalPrivilege == false)
                        {
                            activeSiteAssociations = String.Join(COMMA_SEPERATOR, (from r in data select r.Field<long>(PROPERTY_ID)).FirstOrDefault(x => properties.Any(z => z == x.ToString())));
                        }
                        else
                        {
                            activeSiteAssociations = String.Join(COMMA_SEPERATOR, (from r in data select r.Field<long>(PROPERTY_ID)));
                        }
                        long defaultSite = (from r in data where r.Field<Boolean>(DEFAULT_FLAG) == true select r.Field<long>(PROPERTY_ID)).FirstOrDefault();

                        CreateADGroupSiteMapping(activeSiteAssociations, defaultSite, ddlCopyTo);

                    }

                    //Save Department Association
                    DataSet dsAllDepartments = adGroupDepartmentDal.GetAllDepartment();
                    DataSet dsSelectedDepartments = adGroupDepartmentDal.GetAllDepartmentByADGroup(sourceAdgroupId);
                    string selectedDepartments = String.Join(COMMA_SEPERATOR, (from ds1 in dsAllDepartments.Tables[0].AsEnumerable()
                                                                               join ds2 in dsSelectedDepartments.Tables[0].AsEnumerable()
                                                                                   on ds1.Field<long>(ID_Constant)
                                                                                   equals ds2.Field<long>(DEPARTMENT_ID)
                                                                               select ds1.Field<long>(ID_Constant)));

                    adGroupDepartmentDal.ADGroupDepartmentXref_InsAndUpdate(destinationAdgroupId, selectedDepartments, UserName);


                    //Load Edit Permission Page
                    ddlUsergrp.SelectedValue = destinationAdgroupId.ToString();
                    getSelectedSites();
                    getSites();
                    GetDept();
                    Btneditfns_Click(null, null);
                    lblMessage.Text = (string)GetLocalResourceObject("Copy_Persmission_SuccessMsg") + ddlCopyTo.SelectedItem.Text;
                    lblMessage.ForeColor = System.Drawing.Color.Green;
                }
                else
                {
                    lblMessage.Text = INVALID_USER_GROUP_ERROR;
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = COPY_PERMISSION_ERROR;
                lblMessage.ForeColor = System.Drawing.Color.Red;
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private void UpdateUserPermissioninBulk(AccessControlManager objAccessControlManager, string activePermissions)
        {
            DataTable dtPermissions = new DataTable();
            dtPermissions.Columns.Add("ADGroupId", typeof(long));
            dtPermissions.Columns.Add("FunctionId", typeof(long));
            dtPermissions.Columns.Add("GlobalFlag", typeof(bool));

            long userGroupId = Convert.ToInt64(ddlUsergrp.SelectedValue.ToString());

            if (!string.IsNullOrEmpty(activePermissions))
            {
                string[] arrFunctionIds = activePermissions.Split(',');
                foreach (var id in arrFunctionIds)
                {
                    dtPermissions.Rows.Add(userGroupId, id, true);
                }
            }
            else
            {
                dtPermissions.Rows.Add(userGroupId, 0, false);
            }
            objAccessControlManager.createFunctionGroup(dtPermissions, UserName);
        }

        protected void ddlCopyFrom_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                LoadCopyGroup(false);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        protected void BtnAddSites_Click(object sender, EventArgs e)
        {
            try
            {
                MoveSiteItems(true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        protected void BtnAddAllSites_Click(object sender, EventArgs e)
        {
            try
            {
                MoveAllSiteItems(true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);

            }
        }

        protected void BtnRemoveSites_Click(object sender, EventArgs e)
        {
            try
            {
                MoveSiteItems(false);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);

            }
        }

        protected void BtnRemoveAllSites_Click(object sender, EventArgs e)
        {
            try
            {
                MoveAllSiteItems(false);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);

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
                ddlEditFunCat.Items.Insert(0, new System.Web.UI.WebControls.ListItem { Text = "All", Value = "0" });
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);

            }
        }

        protected void ddlEditFunCat_change(object sender, EventArgs e)
        {
            try
            {
                lblMessage.Text = string.Empty;
                txtEditFuncSearch.Text = "";
                long? functionCategoryId = Convert.ToInt64(ddlEditFunCat.SelectedValue);
                functionCategoryId = functionCategoryId == 0 ? (long?)null : functionCategoryId;
                loadAllPermssions(functionCategoryId);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);

            }
        }

        protected void btnEditFunSearch_click(object sender, EventArgs e)
        {
            try
            {
                lblMessage.Text = string.Empty;
                long? functionCategoryId = Convert.ToInt64(ddlEditFunCat.SelectedValue);
                functionCategoryId = functionCategoryId == 0 ? (long?)null : functionCategoryId;
                loadAllPermssions(functionCategoryId);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        protected void iBtnClearSearch_click(object sender, EventArgs e)
        {
            try
            {
                txtEditFuncSearch.Text = "";
                btnEditFunSearch_click(sender, e);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);

            }
        }

        protected void btnEditFunSave_click(object sender, EventArgs e)
        {
            try
            {
                lblMessage.Text = string.Empty;
                saveAllPermssions();
                long? functionCategoryId = Convert.ToInt64(ddlEditFunCat.SelectedValue);
                functionCategoryId = functionCategoryId == 0 ? (long?)null : functionCategoryId;
                string _GroupList = string.Empty;
                if (Session["ADGroupList"] != null)
                {
                    _GroupList = Convert.ToString(Session["ADGroupList"]);
                }
                GroupPermissionManager objGroupPermissionManager = new GroupPermissionManager();
                Session["GROUPPERMISSIONS"] = objGroupPermissionManager.GetFilteredGroupPermissions(_GroupList, Convert.ToBoolean(Session[GlobalConstants.IsRestrictedPermission]));
                loadAllPermssions(functionCategoryId);
                reloadMenuList();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);

            }
        }

        protected void btnEditFunCancel_click(object sender, EventArgs e)
        {
            try
            {
                lblMessage.Text = string.Empty;
                ddlEditFunCat.SelectedIndex = 0;
                wdgEditFunction.ClearDataSource();
                loadAllPermssions();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);

            }
        }

        private void clearEditFunSearch()
        {
            try
            {
                txtEditFuncSearch.Text = "";
                ddlEditFunCat.Items.FindByText("All").Selected = true;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);

            }
        }

        protected void BtnSaveSites_Click(object sender, EventArgs e)
        {
            try
            {
                string strSiteIds = "";
                for (int i = lstselectedSites.Items.Count - 1; i >= 0; i--)
                {
                    strSiteIds = strSiteIds + lstselectedSites.Items[i].Value.ToString() + ",";
                }
                if (strSiteIds != "")
                {
                    strSiteIds = strSiteIds.Substring(0, strSiteIds.Length - 1);
                }
                int defaultValue = 0;
                if (hdnDefaultSiteId.Value != string.Empty && hdnDefaultSiteId.Value != "0")
                {
                    defaultValue = Convert.ToInt32(hdnDefaultSiteId.Value);
                }
                else
                {
                    lblMessage.Text = (string)GetLocalResourceObject("Save_Site_Msg");
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                }

                if (defaultValue != 0)
                {
                    CreateADGroupSiteMapping(strSiteIds, defaultValue, ddlUsergrp);
                    lblMessage.Text = string.Empty;
                    Session["AssignedProperties"] = strSiteIds;
                }

                getSelectedSites();
                getSites();
                chkDefaultSite.Checked = false;
                //set the button visibility false

                if (Session["DefaultProp"] != null)
                {

                    ConfigDetailsManager objPropConfig = new ConfigDetailsManager();
                    ConfigInfo objPropConfigInfoDtl = objPropConfig.GetConfigPropertyDetails(Convert.ToInt64(Session["DefaultProp"]));
                    ConfigInfo objPropConfigInfo = StaticGlobalInfo.objConfigInfo;
                    if (objPropConfigInfoDtl != null)
                    {
                        if (objPropConfigInfoDtl.AppTimeOut != 0)
                            objPropConfigInfo.AppTimeOut = objPropConfigInfoDtl.AppTimeOut;

                        if (objPropConfigInfoDtl.PwdExpNotifyPeriod != 0)
                            objPropConfigInfo.PwdExpNotifyPeriod = objPropConfigInfoDtl.PwdExpNotifyPeriod;

                        if (objPropConfigInfoDtl.MSGEXPPERIOD != 0)
                            objPropConfigInfo.MSGEXPPERIOD = objPropConfigInfoDtl.MSGEXPPERIOD;

                        if (objPropConfigInfoDtl.PRINTCARDLIMITEXCEED != 0)
                            objPropConfigInfo.PRINTCARDLIMITEXCEED = objPropConfigInfoDtl.PRINTCARDLIMITEXCEED;

                        if (objPropConfigInfoDtl.CARDPRINTTEMPLATE != null)
                            objPropConfigInfo.CARDPRINTTEMPLATE = objPropConfigInfoDtl.CARDPRINTTEMPLATE;
                        HttpContext.Current.Session["CofigInfo"] = objPropConfigInfo;
                        ErrorLoggerDAL.ErrorLog("Session refreshing in EditGroupPermissions.aspx", "Property Id and App Time Out", Convert.ToString(Context.Session["DefaultProp"]) + "-" + objPropConfigInfoDtl.AppTimeOut.ToString());
                    }

                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }


        }

        private void CreateADGroupSiteMapping(string strSiteIds, long defaultValue, DropDownList ddADGroup)
        {
            DataTable dtADGroups = new DataTable();
            dtADGroups.Columns.Add("PropertyID", typeof(long));
            dtADGroups.Columns.Add("ADGroupName", typeof(string));
            dtADGroups.Columns.Add("GlobalFlag", typeof(bool));
            dtADGroups.Columns.Add("ADGroupId", typeof(long));
            dtADGroups.Columns.Add("IsDefaultProperty", typeof(bool));
            bool isdefault = false;
            foreach (var propid in strSiteIds.Split(','))
            {
                if (propid.Equals(defaultValue.ToString()))
                    isdefault = true;

                dtADGroups.Rows.Add(propid, ddADGroup.SelectedItem, false, ddADGroup.SelectedValue, isdefault);
                isdefault = false;
            }

            ConfigADGroupManager objConfigADGroupManager = new ConfigADGroupManager();
            objConfigADGroupManager.SaveADGroupPropertyList(dtADGroups, false, UserName, false, true);
        }

        protected void btnCancelSites_Click(object sender, EventArgs e)
        {
            try
            {
                LstNonselectedsites.Items.Clear();
                lstselectedSites.Items.Clear();
                getSelectedSites();
                getSites();
                chkDefaultSite.Checked = false;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        protected void LstFnsgranted_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void chkDefaultSite_CheckedChanged(object sender, EventArgs e)
        {

        }

        #region SET PERMISSIONS

        private void setPermissions()
        {
            try
            {
                if (!objGroupPermission.MANAGEDEPARTMENTS)
                {
                    Btneditlocation.Visible = false;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        #endregion

        #region RELOAD MENULIST

        public void reloadMenuList()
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


                string loyaltyDBConnectionString = ConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ConnectionString;
                IUserLoginDAL userLoginDAL = new UserLoginDAL(loyaltyDBConnectionString, ATI.Loyalty.Common.Container.Unity.Resolve<IRepositoryHelper>());

                var userFunc = userLoginDAL.GetUserFunctions(_AdGroupList)?.Where(x => x.FunctionName.Equals("VIEWREWARDRULES")).FirstOrDefault();

                RemoveExtraMenuLink(lstMenuDetailsInfo, userFunc == null ? 0 : userFunc.FunctionID);
                Session["MenuDetails"] = lstMenuDetailsInfo;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private void RemoveExtraMenuLink(List<MenuDetailsInfo> lstMenuDetailsInfo, int funcId = 0)
        {
            try
            {
                var index = 1;
                var archivalMenulst = lstMenuDetailsInfo.Where(i => i.MenuName == "PlayerArchivalStatus_Popup").ToList();
                var rewardRuleList = lstMenuDetailsInfo.Where(i => i.MenuName == "ManageRewardsRuleList").ToList();
                if (archivalMenulst.Count() > 1)
                {
                    foreach (var archival in archivalMenulst)
                    {
                        if (archivalMenulst.Count() > index)
                            lstMenuDetailsInfo.Remove(archival);
                        index = index + 1;
                    }
                }
                index = 1;
                if (rewardRuleList.Count() > 1)
                {
                    foreach (var reward in rewardRuleList)
                    {
                        if (reward.FunctionId != funcId)
                            lstMenuDetailsInfo.Remove(reward);
                        index = index + 1;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        #endregion

        #region Add Remove Department

        protected void BtnAddLocation_Click(object sender, EventArgs e)
        {
            try
            {
                BtnSaveLocation.Visible = true;
                MoveDepartmentItems(true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        protected void BtnAddAllLocation_Click(object sender, EventArgs e)
        {
            try
            {
                BtnSaveLocation.Visible = true;
                MoveAllDepartmentItems(true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        protected void BtnRemoveLocation_Click(object sender, EventArgs e)
        {
            try
            {
                BtnSaveLocation.Visible = true;
                MoveDepartmentItems(false);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        protected void BtnRemoveAllLocation_Click(object sender, EventArgs e)
        {
            try
            {
                BtnSaveLocation.Visible = true;
                MoveAllDepartmentItems(false);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        #endregion Add Remove Department

        #region Save Cancel Department

        protected void BtnSaveLocation_Click(object sender, EventArgs e)
        {
            try
            {
                long saved;
                string strDepartmentIds = "";
                for (int i = LstSelectedLocation.Items.Count - 1; i >= 0; i--)
                {
                    strDepartmentIds = strDepartmentIds + LstSelectedLocation.Items[i].Value.ToString() + ",";
                }
                if (strDepartmentIds != "")
                {
                    strDepartmentIds = strDepartmentIds.Substring(0, strDepartmentIds.Length - 1);
                }

                ADGroupDepartmentDAL objADGroupDepartmentDAL = new ADGroupDepartmentDAL();

                saved = objADGroupDepartmentDAL.ADGroupDepartmentXref_InsAndUpdate(Convert.ToInt64(ddlUsergrp.SelectedValue.ToString()), strDepartmentIds, UserName);
                GetDept();
                BtnSaveLocation.Visible = false;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        protected void BtnCancelLocation_Click(object sender, EventArgs e)
        {
            try
            {
                LstNonSelectedLocation.Items.Clear();
                LstSelectedLocation.Items.Clear();
                GetDept();
                BtnSaveLocation.Visible = false;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        #endregion Save Cancel Department

        protected void wdgEditFunction_DataFiltering(object sender, FilteringEventArgs e)
        {
            try
            {
                long? functionCategoryId = Convert.ToInt64(ddlEditFunCat.SelectedValue);
                functionCategoryId = functionCategoryId == 0 ? (long?)null : functionCategoryId;
                loadAllPermssions(functionCategoryId);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        /// <summary>
        /// Loads the copy group.
        /// </summary>
        /// <param name="reloadCopyFrom">if set to <c>true</c> [reload copy from].</param>
        private void LoadCopyGroup(bool reloadCopyFrom)
        {
            try
            {
                DataSet adUserGroups;
                DataTable copyToData = null;
                SessionInfo objSessionInfo = (SessionInfo)Session[USER_SESSION_DATA];
                AccessControlManager accessControlManager = new AccessControlManager();
                if (objSessionInfo.GlobalPrivilege == false)
                {
                    StringBuilder sb = (StringBuilder)Session[LOGIN_PROPERTIES];
                    adUserGroups = accessControlManager.getActiveDirectoryGroupsByPropIdList(sb.ToString());
                }
                else
                {
                    adUserGroups = accessControlManager.getActiveDirectoryGroups();
                }

                if (reloadCopyFrom)
                {
                    ddlCopyFrom.DataSource = adUserGroups;
                    ddlCopyFrom.DataTextField = ADGROUP_NAME;
                    ddlCopyFrom.DataValueField = ADGROUP_ID;
                    ddlCopyFrom.DataBind();
                    ddlCopyFrom.SelectedValue = ddlUsergrp.SelectedValue;
                }

                if (adUserGroups != null && adUserGroups.Tables.Count != 0 && adUserGroups.Tables[0].Rows.Count != 0)
                {
                    var data = adUserGroups.Tables[0].AsEnumerable();
                    var adGroups = from r in data where r.Field<long>(ADGROUP_ID) != Convert.ToInt64(ddlCopyFrom.SelectedValue) select r;
                    copyToData = adGroups.CopyToDataTable();
                }

                ddlCopyTo.DataSource = copyToData;
                ddlCopyTo.DataTextField = ADGROUP_NAME;
                ddlCopyTo.DataValueField = ADGROUP_ID;
                ddlCopyTo.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        protected void lbDownloadSampleXls_Click(object sender, EventArgs e)
        {
            try
            {
                DataSet GroupPermissions = GetPermissonsData(false);
                CreateXLWorkbook(GroupPermissions, TemplateFileName);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }
        private void CreateXLWorkbook(DataSet GroupPermissions, string fielName)
        {
            using (XLWorkbook wb = new XLWorkbook())
            {
                var sheet1 = wb.Worksheets.Add(GroupPermissions.Tables[0]);
                sheet1.Table(Table1).ShowAutoFilter = false;
                sheet1.Table(Table1).Theme = XLTableTheme.None;
                sheet1.Columns().AdjustToContents();

                var sheet2 = wb.Worksheets.Add(GroupPermissions.Tables[1]);
                sheet2.Table(Table1).ShowAutoFilter = false;
                sheet2.Table(Table1).Theme = XLTableTheme.None;
                sheet2.Columns().AdjustToContents();

                Response.Clear();
                Response.Buffer = true;
                Response.Charset = "";
                Response.ContentType = Content_Type;
                Response.AddHeader(Content_Disposition, AttachmentFile + fielName);
                using (MemoryStream MyMemoryStream = new MemoryStream())
                {
                    wb.SaveAs(MyMemoryStream);
                    MyMemoryStream.WriteTo(Response.OutputStream);
                    Response.Flush();
                    Response.End();
                }
            }
        }

        private DataSet GetPermissonsData(bool isExport)
        {
            AccessControlManager objAccessControlManager = new AccessControlManager();
            SessionInfo objSessionInfo = (SessionInfo)Session[USER_SESSION_DATA];
            DataSet ds = objAccessControlManager.getFunctionsForUSerGroupAll(Convert.ToInt64(ddlUsergrp.SelectedValue.ToString()), objSessionInfo.GlobalPrivilege, null, isExport);
            DataTable dt = ds.Tables[0];
            DataSet resultDS = new DataSet();
            DataTable dtADGropus = new DataTable(Exlsheet1);
            dtADGropus.Columns.Add(ColUserGroup, typeof(string));
            dtADGropus.Columns.Add(ColProperty, typeof(string));
            dtADGropus.Columns.Add(ColGlobal, typeof(string));
            resultDS.Tables.Add(dtADGropus);

            DataTable dtPermissons = new DataTable(Exlsheet2);
            dtPermissons.Columns.Add(ColUserGroup, typeof(string));
            dtPermissons.Columns.Add(ColPermissionName, typeof(string));
            dtPermissons.Columns.Add(ColCategory, typeof(string));
            dtPermissons.Columns.Add(ColDescription, typeof(string));
            dtPermissons.Columns.Add(ColEnable, typeof(string));


            if (dt != null && dt.Rows.Count > 0)
            {
                DataView dataView = dt.DefaultView;
                if (isExport)
                    dataView.Sort = "UserGroup,FunctionCode";
                else
                    dataView.Sort = "FunctionCode";

                foreach (DataRowView dr in dataView)
                {
                    dtPermissons.Rows.Add
                        (
                      isExport ? dr["UserGroup"] : null,
                        dr["FunctionCode"],
                        dr["Category"],
                        dr["FunctionDesc"],
                        isExport ? (SafeDataUtil.SafeInt(dr["IsActive"]) > 0 ? "Y" : "N") : null
                        );
                }
            }
            resultDS.Tables.Add(dtPermissons);
            resultDS.AcceptChanges();
            return resultDS;
        }
        protected void btnExportPermissions_Click(object sender, EventArgs e)
        {
            try
            {
                DataSet GroupPermissions = GetPermissonsData(true);
                CreateXLWorkbook(GroupPermissions, ExportFileName);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());

            }
        }
    }
}


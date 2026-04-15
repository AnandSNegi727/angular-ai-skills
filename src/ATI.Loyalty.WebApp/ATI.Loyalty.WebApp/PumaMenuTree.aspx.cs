using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.UI;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.BUSINESS;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.Entity;
using Infragistics.Web.UI.NavigationControls;

namespace ATI.Loyalty.WebApp
{
    public partial class PumaMenuTree : BasePage
    {
        #region PUBLIC DECLARATION

        GroupPermissionInfo objGroupPermission;
        SessionInfo objSessionInfo;

        #endregion

        #region PAGE LOAD

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {

                if (this.ValidatePageOnInitialization("VIEWMENU", "EDIT MENU", ref objSessionInfo, ref objGroupPermission, CommonPopup))
                {
                    if (!IsPostBack)
                    {
                        if (Session["PlayerId"] != null)
                            Session["PlayerId"] = null;
                        bindDataTree();
                        PageLoadFunctions();
                    }
                    if (Session["GROUPPERMISSIONS"] != null)
                    {
                        objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                    }
                    setPermissions();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "Edit Menu", ex.Message);
            }
        }
        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }
        #endregion

        #region BIND DATATREE

        public void bindDataTree()
        {
            DDWebDataTree.DataSource = GetData();
            DDWebDataTree.DataBind();
        }

        #endregion

        #region PAGE LOAD FUNCTIONS

        public void PageLoadFunctions()
        {
            string pageMode = "";
            ViewState["PAGEMODE"] = pageMode;
            setControlEnableDisable();
            LoadFunctionName();
            BindCustomContent();
        }

        #endregion

        #region BUTTON SAVE CLICK

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (ViewState["PAGEMODE"] != null)
                {
                    string valMessage = validateTextFields();
                    if (valMessage == string.Empty)
                    {
                        if (Convert.ToString(ViewState["PAGEMODE"]) == "EDIT")
                        {
                            EditMenuItem(string.Empty);
                        }
                        else
                        {
                            AddNewMenuItem();
                        }
                        reloadMenuList();
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(string), "ErrorMessage", "PumaMessage('" + valMessage + "', 'Edit Menu');", true);
                    }

                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnSave_Click", "Edit Menu", ex.Message);
            }
        }

        #endregion

        #region RELOAD MENULIST

        public void reloadMenuList()
        {
            string _AdGroupList = string.Empty;
            if (Session["ADGroupList"] != null)
            {
                _AdGroupList = Convert.ToString(Session["ADGroupList"]);
            }
            List<MenuDetailsInfo> lstMenuDetailsInfo = new List<MenuDetailsInfo>();
            MenuManager ObjMenu = new MenuManager();
            lstMenuDetailsInfo = ObjMenu.getAccessMenu(_AdGroupList, Convert.ToBoolean(Session[GlobalConstants.IsRestrictedPermission]));

            if (!objGroupPermission.VIEWMANAGEASSETGROUP && !objGroupPermission.REPROCESSMULTIPLIER)
            {
                lstMenuDetailsInfo = lstMenuDetailsInfo.Where(x => x.MenuName != "ManageAssetGroups").ToList();
            }
            Session["MenuDetails"] = lstMenuDetailsInfo;
        }

        #endregion

        #region VALIDATION

        public string validateTextFields()
        {
            string valMessage = string.Empty;

            if (txtMenuDescription.Text.Trim() == string.Empty)
            {
                valMessage = "Menu Description is mandatory";
                return valMessage;
            }
            if (txtMenuName.Text.Trim() == string.Empty)
            {
                valMessage = "Menu Name is mandatory";
                return valMessage;
            }
            return valMessage;
        }

        #endregion

        #region EDIT MENU ITEM

        public void EditMenuItem(string SortOrder)
        {
            try
            {
                bool Active = false;
                if (string.IsNullOrEmpty(SortOrder))
                {
                    SortOrder = txtSortOrder.Text.Trim();
                }

                if (chkActiveFlag.Checked)
                {
                    Active = true;
                }
                else
                {
                    Active = false;
                }
                string ParentAccessMenuId = "";
                ParentAccessMenuId = Convert.ToString(ViewState["CURRENTNODEPARENT"]);
                long? CustomContentID = (chkCustomContentFlag.Checked == true && Convert.ToInt64(ddlCustomContentItem.SelectedValue) > 0) ? Convert.ToInt64(ddlCustomContentItem.SelectedValue) : (long?)null;
                SessionInfo objSessionInfo = new SessionInfo();
                objSessionInfo = (SessionInfo)Session["UserSessionData"];
                string strUserName = Convert.ToString(objSessionInfo.LoginName);
                EditMenuManager objEditMenuManager = new EditMenuManager();
                bool result = objEditMenuManager.EditMenuItem(ParentAccessMenuId, txtEditmenuItemsID.Text.Trim(), hdnMenuId.Value, txtMenuName.Text.Trim(), txtMenuDescription.Text.Trim(), SortOrder, Convert.ToString(drpFunction.SelectedValue).Trim(), Active, strUserName, hdnCreatedBy.Value, hdnCreatedDate.Value, hdnStatus.Value, CustomContentID);
                if (result)
                {
                    bindDataTree();
                    PageLoadFunctions();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("EditMenuItem", "Edit Menu", ex.Message);
            }
        }

        #endregion

        #region ADD NEW MENU ITEM

        public void AddNewMenuItem()
        {
            try
            {
                bool Active = false;
                if (chkActiveFlag.Checked)
                {
                    Active = true;
                }
                else
                {
                    Active = false;
                }
                string ParentAccessMenuId = "";
                if (ViewState["CURRENTNODEVALUE"] != null)
                {
                    ParentAccessMenuId = Convert.ToString(ViewState["CURRENTNODEVALUE"]);
                }
                long? CustomContentID = (chkCustomContentFlag.Checked == true && Convert.ToInt64(ddlCustomContentItem.SelectedValue) > 0) ? Convert.ToInt64(ddlCustomContentItem.SelectedValue) : (long?)null;
                SessionInfo objSessionInfo = new SessionInfo();
                objSessionInfo = (SessionInfo)Session["UserSessionData"];
                string strUserName = Convert.ToString(objSessionInfo.LoginName);
                EditMenuManager objEditMenuManager = new EditMenuManager();
                bool result = objEditMenuManager.AddMenuItem(ParentAccessMenuId, txtEditmenuItemsID.Text.Trim(), txtMenuName.Text.Trim(), txtMenuDescription.Text.Trim(), txtSortOrder.Text.Trim(), Convert.ToString(drpFunction.SelectedValue).Trim(), Active, strUserName, CustomContentID);
                if (result)
                {
                    bindDataTree();
                    PageLoadFunctions();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("AddNewMenuItem", "Edit Menu", ex.Message);
            }
        }

        #endregion

        #region BUTTON CANCEL CLICK

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            try
            {
                if (Convert.ToString(ViewState["PAGEMODE"]) == "EDIT" || Convert.ToString(ViewState["PAGEMODE"]) == "ADD")
                {
                    bindDataTree();
                    ViewState["PAGEMODE"] = "";
                    setControlEnableDisable();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnCancel_Click", "Edit Menu", ex.Message);
            }
        }

        #endregion

        #region BUTTON ADD CLICK

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (ViewState["CURRENTNODELEVEL"] != null)
                {
                    if (Convert.ToInt32(ViewState["CURRENTNODELEVEL"]) >= 2)
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(string), "ErrorMessage", "PumaMessage('You cannot create a new menu under " + Convert.ToString(ViewState["CURRENTNODETEXT"]) + "', 'Edit Menu');", true);
                        return;
                    }
                }
                ViewState["PAGEMODE"] = "ADD";
                setControlEnableDisable();
                txtEditmenuItemsID.Focus();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnAdd_Click", "Edit Menu", ex.Message);
            }
        }

        #endregion

        #region GET DATA TO BIND TREE

        public DataSet GetData()
        {
            DataSet dsParent = new DataSet();
            try
            {
                EditMenuManager objEditMenuManager = new EditMenuManager();
                dsParent = objEditMenuManager.getZeroLevelMenuItems();
                if (dsParent.Tables.Count > 0)
                {
                    dsParent.Tables[0].TableName = "ParentData";
                }

                DataSet dsChild = new DataSet();
                dsChild = objEditMenuManager.getFirstLevelMenuItems();
                if (dsChild.Tables.Count > 0)
                {
                    dsChild.Tables[0].TableName = "ChildData";
                    DataTable dtS = dsChild.Tables[0].Copy();
                    dsParent.Tables.Add(dtS);
                    DataRelation dR = new DataRelation("", dsParent.Tables["ParentData"].Columns["AccessMenuId"], dsParent.Tables["ChildData"].Columns["ParentAccessMenuId"]);
                    dsParent.Relations.Add(dR);
                }

                DataSet dsChild2 = new DataSet();
                dsChild2 = objEditMenuManager.getSecondLevelMenuItems();
                if (dsChild2.Tables.Count > 0)
                {
                    dsChild2.Tables[0].TableName = "ChildData2";
                    DataTable dtC = dsChild2.Tables[0].Copy();
                    dsParent.Tables.Add(dtC);
                    DataRelation dR1 = new DataRelation("", dsParent.Tables["ChildData"].Columns["AccessMenuId"], dsParent.Tables["ChildData2"].Columns["ParentAccessMenuId"]);
                    dsParent.Relations.Add(dR1);
                }
                ViewState["DATATREE_SOURCE"] = dsParent;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetData", "Edit Menu", ex.Message);
            }
            return dsParent;
        }

        #endregion

        #region WEB DATA TREE DATABOUND EVENT

        protected void DDWebDataTree_DataBound(object sender, EventArgs e)
        {
            try
            {
                foreach (DataTreeNode node in ((WebDataTree)sender).AllNodes)
                {
                    node.Expanded = true;
                    node.ExpandAnscestors();

                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("DDWebDataTree_DataBound", "Edit Menu", ex.Message);
            }
        }

        #endregion

        #region TREE NODE CLICK

        protected void DDWebDataTree_NodeClick(object sender, DataTreeNodeClickEventArgs e)
        {
            try
            {
                string NodeText = e.Node.Text;
                string NodeValue = e.Node.Value;
                string ParentNode = "";
                int NodeLevel;
                if (e.Node.ParentNode != null)
                {
                    ParentNode = e.Node.ParentNode.Value;
                }
                NodeLevel = e.Node.Level;
                int NewSortOrder = -1;
                bindDataToControls(NodeText, NodeValue, ParentNode, NodeLevel, NewSortOrder);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("DDWebDataTree_NodeClick", "Edit Menu", ex.Message);
            }
        }

        #endregion

        #region CONTROLS ENABLE DISABLE

        public void setControlEnableDisable()
        {
            string pageMode = Convert.ToString(ViewState["PAGEMODE"]);

            switch (pageMode)
            {
                case "ADD":
                    clearControls();
                    btnAdd.Enabled = false;
                    btnSave.Visible = true;
                    txtEditmenuItemsID.Enabled = false;
                    txtMenuName.Enabled = true;
                    txtSortOrder.Enabled = false;
                    break;
                case "EDIT":
                    clearControls();
                    btnAdd.Enabled = true;
                    btnSave.Visible = true;
                    txtEditmenuItemsID.Enabled = false;
                    txtMenuName.Enabled = false;
                    txtSortOrder.Enabled = false;
                    break;
                default:
                    clearControls();
                    btnAdd.Enabled = true;
                    btnAdd.Enabled = true;
                    btnSave.Visible = true;
                    txtEditmenuItemsID.Enabled = true;
                    txtMenuName.Enabled = true;
                    txtSortOrder.Enabled = false;
                    break;
            }
        }

        #endregion

        #region CLEAR CONTROLS

        public void clearControls()
        {
            string pageMode = Convert.ToString(ViewState["PAGEMODE"]);
            if (pageMode != "ADD")
            {
                txtEditmenuItemsID.Text = "";
                ViewState["CURRENTNODETEXT"] = null;
                ViewState["CURRENTNODEVALUE"] = null;
                ViewState["CURRENTNODEPARENT"] = null;
                ViewState["CURRENTNODELEVEL"] = null;
            }
            txtMenuDescription.Text = "";
            txtMenuName.Text = "";
            txtSortOrder.Text = "";
            if (drpFunction.Items.Count > 0)
                drpFunction.SelectedValue = drpFunction.Items.FindByText(string.Empty).Value;
            chkActiveFlag.Checked = false;
            chkCustomContentFlag.Checked = false;
            if (ddlCustomContentItem.Items.Count > 0)
                ddlCustomContentItem.SelectedValue = ddlCustomContentItem.Items.FindByText(string.Empty).Value;
        }

        #endregion

        #region LOAD FUNCTION NAME
        private void LoadFunctionName()
        {
            try
            {
                DataSet dsFunctionList = new DataSet();
                EditMenuManager objEditmenumanager = new EditMenuManager();
                dsFunctionList = objEditmenumanager.getFunctionList();
                DataRow dr = dsFunctionList.Tables[0].NewRow();

                dr["FunctionDescription"] = "None";
                dr["FunctionId"] = 0;
                dr["FunctionCategoryId"] = 0;
                dr["FunctionName"] = "";
                dr["SortOrder"] = 0;
                dr["Status"] = "";


                dsFunctionList.Tables[0].Rows.InsertAt(dr, 0);
                dsFunctionList.Tables[0].AcceptChanges();

                drpFunction.Items.Clear();
                drpFunction.DataSource = dsFunctionList;
                drpFunction.DataTextField = "FunctionName";
                drpFunction.DataValueField = "FunctionId";
                drpFunction.DataBind();

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("LoadFunctionName", "Edit Menu", ex.Message);
            }

        }

        #endregion

        #region DATA TREE NODE DROPPED

        protected void DDWebDataTree_NodeDropped(object sender, DataTreeNodeDroppedEventArgs e)
        {
            try
            {
                string NodeText = "";
                string NodeValue = "";
                string ParentNode = "";
                int NodeLevel;
                int NewIndex = -1;
                if (e.SourceNodes.Count > 0)
                {
                    NodeText = e.SourceNodes[0].Text;
                    NodeValue = e.SourceNodes[0].Value;
                    NodeLevel = e.SourceNodes[0].Level;
                    if (e.DestNode != null)
                    {
                        if (e.DragDropPoint == Infragistics.Web.UI.DragDropPoint.On)
                        {
                            ParentNode = e.DestNode.Value;
                            NewIndex = -1;
                        }
                        else if (e.DragDropPoint == Infragistics.Web.UI.DragDropPoint.Before)
                        {
                            if (e.DestNode.ParentNode != null)
                            {
                                ParentNode = e.DestNode.ParentNode.Value;
                            }
                            NewIndex = e.DestNode.Index - 1;
                        }
                        else
                        {
                            if (e.DestNode.ParentNode != null)
                            {
                                ParentNode = e.DestNode.ParentNode.Value;
                            }
                            NewIndex = e.DestNode.Index + 1;
                        }
                    }
                    bindDataToControls(NodeText, NodeValue, ParentNode, NodeLevel, NewIndex);
                }
                if (e.DestNode != null)
                {
                    if (e.DragDropPoint == Infragistics.Web.UI.DragDropPoint.On)
                    {
                        ViewState["CURRENTNODEPARENT"] = e.DestNode.Value;
                        //ParentNode = e.DestNode.Value;
                    }
                    else
                    {
                        if (e.DestNode.ParentNode != null)
                        {
                            ViewState["CURRENTNODEPARENT"] = e.DestNode.ParentNode.Value;
                        }
                        //ParentNode = e.DestNode.ParentNode.Value;
                    }
                    //ViewState["CURRENTNODEPARENT"] = e.DestNode.Value;
                }
                EditMenuItem(Convert.ToString(NewIndex));
                reloadMenuList();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("DDWebDataTree_NodeDropped", "Edit Menu", ex.Message);
            }
        }

        #endregion

        #region BIND DATA TO CONTROLS

        public void bindDataToControls(string NodeText, string NodeValue, string ParentNode, int NodeLevel, int NewIndex)
        {
            try
            {
                ViewState["PAGEMODE"] = "EDIT";
                setControlEnableDisable();
                ViewState["CURRENTNODETEXT"] = NodeText;
                ViewState["CURRENTNODEVALUE"] = NodeValue;
                if (ParentNode != string.Empty)
                {
                    ViewState["CURRENTNODEPARENT"] = ParentNode;
                }
                ViewState["CURRENTNODELEVEL"] = NodeLevel;
                string _MenuText = NodeText;
                string _MenuValue = NodeValue;
                DataSet dsMenu = new DataSet();
                if (ViewState["DATATREE_SOURCE"] != null)
                {
                    dsMenu = (DataSet)ViewState["DATATREE_SOURCE"];
                }
                DataRow[] dRMenu = null;
                if (dsMenu.Tables.Count > 0)
                {
                    dRMenu = dsMenu.Tables[0].Select("AccessMenuId=" + _MenuValue);
                    if (dRMenu.Length == 0)
                    {
                        dRMenu = dsMenu.Tables[1].Select("AccessMenuId=" + _MenuValue);
                    }
                    if (dRMenu.Length == 0)
                    {
                        dRMenu = dsMenu.Tables[2].Select("AccessMenuId=" + _MenuValue);
                    }
                }
                if (dRMenu != null)
                {
                    if (dRMenu.Length > 0)
                    {
                        txtMenuName.Text = Convert.ToString(dRMenu[0]["MenuName"]);
                        if (NewIndex >= 0)
                        {
                            txtSortOrder.Text = NewIndex.ToString();
                        }
                        else
                        {
                            txtSortOrder.Text = Convert.ToString(dRMenu[0]["SortOrder"]);
                        }
                        txtMenuDescription.Text = Convert.ToString(dRMenu[0]["MenuDescription"]);
                        txtEditmenuItemsID.Text = Convert.ToString(dRMenu[0]["AccessMenuId"]);
                        hdnCreatedBy.Value = Convert.ToString(dRMenu[0]["CreatedBy"]);
                        hdnCreatedDate.Value = Convert.ToString(dRMenu[0]["CreatedDate"]);
                        hdnStatus.Value = Convert.ToString(dRMenu[0]["Status"]);
                        hdnMenuId.Value = Convert.ToString(dRMenu[0]["MenuId"]);
                        if (Convert.ToString(dRMenu[0]["FunctionID"]) != string.Empty)
                        {
                            drpFunction.SelectedValue = Convert.ToString(dRMenu[0]["FunctionID"]);
                        }
                        if (Convert.ToBoolean(dRMenu[0]["ActiveFlag"]))
                        {
                            chkActiveFlag.Checked = true;
                        }
                        else
                        {
                            chkActiveFlag.Checked = false;
                        }
                        if (!string.IsNullOrWhiteSpace(dRMenu[0]["CustomContentID"].ToString()))
                        {
                            chkCustomContentFlag.Checked = true;
                            ddlCustomContentItem.Enabled = true;
                            ddlCustomContentItem.SelectedValue = dRMenu[0]["CustomContentID"].ToString();
                        }
                        else
                        {
                            chkCustomContentFlag.Checked = false;
                            ddlCustomContentItem.Enabled = false;
                            ddlCustomContentItem.SelectedValue = "0";
                        }
                        chkActiveFlag.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("bindDataToControls", "Edit Menu", ex.Message);
            }
        }

        #endregion

        #region SET PERMISSIONS

        private void setPermissions()
        {
            if (objGroupPermission != null)
            {
                if (!objGroupPermission.ADDMENU)
                {
                    btnAdd.Visible = false;
                }
                if (!objGroupPermission.DELETEMENU)
                {
                    chkActiveFlag.Enabled = false;
                }
            }
        }

        #endregion

        #region BIND CUSTOM CONTENT
        private void BindCustomContent()
        {
            try
            {
                DataSet dsCustonContentList = new DataSet();
                EditMenuManager objEditmenumanager = new EditMenuManager();
                dsCustonContentList = objEditmenumanager.getCustomContentList();
                DataRow dr = dsCustonContentList.Tables[0].NewRow();
                dr["ID"] = 0;
                dr["Name"] = "";
                dr["DisplayName"] = "";
                dr["Description"] = "None";
                dsCustonContentList.Tables[0].Rows.InsertAt(dr, 0);
                dsCustonContentList.Tables[0].AcceptChanges();

                ddlCustomContentItem.Items.Clear();
                ddlCustomContentItem.DataSource = dsCustonContentList;
                ddlCustomContentItem.DataTextField = "DisplayName";
                ddlCustomContentItem.DataValueField = "ID";
                ddlCustomContentItem.DataBind();

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("LoadFunctionName", "Edit Menu", ex.Message);
            }
        }
        #endregion
        protected void chkCustomContentFlag_CheckedChanged(object sender, EventArgs e)
        {
            ddlCustomContentItem.Enabled = chkCustomContentFlag.Checked;
        }


    }
}

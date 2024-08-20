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
using System.Text;
using ATI.Loyalty.WebApp.CommonBase;

namespace ATI.Loyalty.WebApp
{
    public partial class ManageOfferProperties : BasePage
    {
        #region Variables, Properties & Objects
        private GroupPermissionInfo _objGroupPermission;
        private SessionInfo _objSessionInfo;

        private readonly PropertyGroupManager _objManager = new PropertyGroupManager();
        private readonly PropertyManager _objPropertyManager = new PropertyManager();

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



            if (this.ValidatePageOnInitialization("VIEWOFFERPROPERTIES", "VIEW OFFER PROPERTIES", ref _objSessionInfo, ref _objGroupPermission, CommonPopup))
            {
                btnAddRecord.Enabled = _objGroupPermission.MANAGEOFFERPROPERTIES;

                if (!IsPostBack)
                {
                    lblErrorMsg.Text = "";
                    EnableDisableControls(false);
                    ClearControls();
                    hidActiveFilter.Value = ActiveFilter.Active.ToString();
                    ddlStatus.SelectedValue = "Active";
                    ApplyListBoxFilter();
                }
            }
            else
            {
                lblErrorMsg.Text = "";
            }
        }
        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(Loyalty.Common.Shared.GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }

        #endregion

        #region Custom Methods
        private void ClearControls()
            {
                hdnPropertyGroupID.Value = "0";
                txtDisplayValue.Text = string.Empty;
                txtPropertyCode.Text = string.Empty;
                txtPropertyGroupName.Text = string.Empty;
                chkIsActive.Checked = false;
                txtFilter.Text = string.Empty;
                txtFilter1.Text = string.Empty;
                txtFilter2.Text = string.Empty;
                lstPropertyAssign1.Items.Clear();
                lstPropertyAssign.Items.Clear();
                lstProperty1.Items.Clear();
                lstPropertyAssign1.Items.Clear();
            }

            private void EnableDisableControls(bool isControlEnabled)
            {
                txtDisplayValue.Enabled = isControlEnabled;
                txtPropertyCode.Enabled = isControlEnabled;
                txtPropertyGroupName.Enabled = isControlEnabled;
                chkIsActive.Enabled = isControlEnabled;

                btnAdd.Enabled = isControlEnabled;
                btnAddAll.Enabled = isControlEnabled;
                btnRemoveAll.Enabled = isControlEnabled;
                btnRemove.Enabled = isControlEnabled;
                btnFilter1.Enabled = isControlEnabled;
                btnFilter2.Enabled = isControlEnabled;
                btnSave.Enabled = isControlEnabled;
            }
            #endregion

            #region Get / Display

            private void BindSideList(PropertyGroup objEntity)
            {
                lstPropertyGroup.DataSource = _objManager.GetPropertyGroups(objEntity, false);
                Session["ActivePropert"] = _objManager.GetPropertyGroups(objEntity, false);
                lstPropertyGroup.DataTextField = "Name";
                lstPropertyGroup.DataValueField = "Id";
                lstPropertyGroup.DataBind();
            }

            private void BindData(long id)
            {
                var result = _objManager.GetPropertyGroups(new PropertyGroup { Id = id }, true).SingleOrDefault();
                if (result != null)
                {
                    txtDisplayValue.Text = result.DisplayValue;
                    txtPropertyCode.Text = result.GroupCode;
                    txtPropertyGroupName.Text = result.Name;
                    hdnPropertyGroupID.Value = Convert.ToString(id);
                    if (result.Active != null) chkIsActive.Checked = (bool)result.Active;
                    BindProperties(result.PropertyList);
                }
            }

            private void BindProperties(List<Property> objList)
            {
                var source = _objPropertyManager.GetAllProperty(0);
                if (objList.Count > 0)
                {
                    var assignPropertyType = objList;
                    if (assignPropertyType.Count > 0)
                    {
                        if (source != null && source.Tables[0].Rows.Count > 0)
                        {
                            var check = source.Tables[0].AsEnumerable().Where(x => assignPropertyType.All(p2 => p2.PropertyId != x.Field<Int64>("PropertyId"))).ToList();
                            if (check.Any())
                                lstProperty.DataSource = check.CopyToDataTable();
                            else
                            {
                                lstProperty.DataSource = check;
                            }

                            lstProperty.DataTextField = "PropertyName";
                            lstProperty.DataValueField = "PropertyId";
                            lstProperty.DataBind();
                        }
                        lstPropertyAssign.DataSource = assignPropertyType;
                        lstPropertyAssign.DataTextField = "PropertyName";
                        lstPropertyAssign.DataValueField = "PropertyId";
                        lstPropertyAssign.DataBind();
                    }
                    else
                    {
                        if (source != null && source.Tables[0].Rows.Count > 0)
                        {

                            lstProperty.DataSource =
                                source;
                            lstProperty.DataTextField = "PropertyName";
                            lstProperty.DataValueField = "PropertyId";
                            lstProperty.DataBind();
                        }
                    }
                }
                else
                {
                    if (source != null && source.Tables[0].Rows.Count > 0)
                    {
                        lstProperty.DataSource = source;
                        lstProperty.DataTextField = "PropertyName";
                        lstProperty.DataValueField = "PropertyId";
                        lstProperty.DataBind();
                    }
                }

                FilterPropertyType(null);
            }
            #endregion

            #region Save / Updated
            protected void btnSave_OnClick(object sender, EventArgs e)
            {
                if (!string.IsNullOrEmpty(Validate()))
                {
                    lblErrorMsg.Text = Validate();
                }
                else
                {
                    var objEntity = new PropertyGroup
                    {
                        Id = Convert.ToInt64(hdnPropertyGroupID.Value),
                        Name = txtPropertyGroupName.Text,
                        DisplayValue = txtDisplayValue.Text,
                        GroupCode = txtPropertyCode.Text,
                        Description = txtDisplayValue.Text,
                        Active = chkIsActive.Checked,
                        UpdatedBy = _objSessionInfo.LoginName,
                        UpdatedDate = DateTime.Now,
                        CreatedBy = _objSessionInfo.LoginName,
                        CreatedDate = DateTime.Now,
                    };

                    var _out = hdnPropertyGroupID.Value == "0"
                        ? _objManager.InsertPropertyGroup(objEntity)
                        : _objManager.UpdatePropertyGroup(objEntity);

                    if (_out > 0)
                    {
                        string propertyIds = lstPropertyAssign.Items.Cast<ListItem>().Aggregate(string.Empty, (current, item) => current + (item.Value + ","));
                        if (propertyIds != string.Empty)
                        {
                            propertyIds = propertyIds.Substring(0, propertyIds.Length - 1);
                            _objManager.InsertPropertyGroupProperty(Convert.ToInt64(_out), propertyIds);
                        }
                        string message = string.Format("Record {0} successfully", (hdnPropertyGroupID.Value == "0" ? "inserted" : "updated"));
                        ClearControls();
                        EnableDisableControls(false);
                        ApplyListBoxFilter();
                        lblErrorMsg.Text = message;
                    }
                }
            }


        private new string Validate()
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                if (string.IsNullOrEmpty(txtPropertyGroupName.Text))
                    sb.AppendLine("Name should not be empty.");
                if (string.IsNullOrEmpty(txtDisplayValue.Text))
                    sb.AppendLine("Display Value should not be empty.");
                if (string.IsNullOrWhiteSpace(txtPropertyCode.Text))
                    sb.AppendLine("Property Code should not be empty.");
                if (!string.IsNullOrWhiteSpace(txtPropertyCode.Text))
                {
                    bool result = false;
                    if (Session["ActivePropert"] != null)
                    {
                        List<PropertyGroup> LstData = (List<PropertyGroup>)Session["ActivePropert"];
                        if (Convert.ToString(ViewState["Choice"]) == "Add")
                        {
                            result = LstData.Where(x => x.GroupCode.ToLower() == Convert.ToString(txtPropertyCode.Text.ToLower())).Count() > 0;
                            if (result == true)
                            {
                                sb.AppendLine("Property code must be unique.");
                            }
                        }
                        else if (Convert.ToString(ViewState["Choice"]) == "Update")
                        {
                            bool IsSame = false;
                            IsSame = LstData.Where(x => x.Id == Convert.ToInt32(ViewState["SelectedID"]) && x.GroupCode.ToLower() == Convert.ToString(txtPropertyCode.Text.ToLower())).Count() > 0;
                            if (IsSame == false)
                            {
                                result = LstData.Where(x => x.GroupCode.ToLower() == Convert.ToString(txtPropertyCode.Text.ToLower()) && x.Id == Convert.ToInt64(hdnPropertyGroupID.Value)).Count() > 0;
                                if (!result)
                                {
                                    result = LstData.Where(x => x.GroupCode.ToLower() == Convert.ToString(txtPropertyCode.Text.ToLower())).Count() > 0;
                                    if (result)
                                        sb.AppendLine("Property code must be unique.");
                                }
                            }
                        }
                    }
                }

                if (lstPropertyAssign.Items.Cast<ListItem>().Aggregate(string.Empty, (current, item) => current + (item.Value + ",")) == string.Empty)
                    sb.AppendLine("At least one property should be selected.");
                return sb.ToString().Replace(Environment.NewLine, "<br />");
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Validate", "ManageOfferProperties", ex.Message);
                return string.Empty;
            }
        }

        protected void btnAddRecord_OnClick(object sender, EventArgs e)
        {
            lblErrorMsg.Text = "";
            ViewState["Choice"] = "Add";
            ClearControls();
            EnableDisableControls(true);
            chkIsActive.Checked = true;
            BindProperties(new List<Property>());
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            lstPropertyGroup.SelectedIndex = -1;
            ClearControls();
            EnableDisableControls(false);
        }
        #endregion

        #region Property SideList Binding and Filter Criteria
        protected void lstPropertyGroup_OnSelectedIndexChanged(object sender, EventArgs e)
        {
            lblErrorMsg.Text = "";
            ViewState["Choice"] = "Update";
            BindData(Convert.ToInt64(lstPropertyGroup.SelectedValue));
            btnSave.Enabled = _objGroupPermission.MANAGEOFFERPROPERTIES;
            EnableDisableControls(_objGroupPermission.MANAGEOFFERPROPERTIES);
        }

        protected void btnApplyFilter_Click(object sender, ImageClickEventArgs e)
        {
            ApplyListBoxFilter();
        }

        protected void DdlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            hidActiveFilter.Value = ActiveFilter.All.ToString();

            if (ddlStatus.SelectedValue.Equals("Active"))
            {
                hidActiveFilter.Value = ActiveFilter.Active.ToString();
                ApplyListBoxFilter();
            }
            else if (ddlStatus.SelectedValue.Equals("Inactive"))
            {
                hidActiveFilter.Value = ActiveFilter.Inactive.ToString();
                ApplyListBoxFilter();
            }
            else
            {
                hidActiveFilter.Value = ActiveFilter.All.ToString();
                ApplyListBoxFilter();
            }
        }

        private void ApplyListBoxFilter()
        {
            EnableDisableControls(false);
            lblErrorMsg.Text = "";
            var objEntity = new PropertyGroup();
            if (hidActiveFilter.Value == ActiveFilter.Active.ToString())
            {
                objEntity.Active = true;
            }
            else if (hidActiveFilter.Value == ActiveFilter.Inactive.ToString())
            {
                objEntity.Active = false;
            }
            else if (hidActiveFilter.Value == ActiveFilter.All.ToString())
            {
                objEntity.Active = null;
            }
            objEntity.Name = !string.IsNullOrEmpty(txtFilter.Text) ? txtFilter.Text : null;
            ClearControls();
            BindSideList(objEntity);
        }
        #endregion

        #region Property Selection Box Events
        private void FilterPropertyType(string Tag)
        {
            if (Tag == "Exclude")
            {
                lstProperty1.Items.Clear();
                foreach (ListItem item in lstProperty.Items)
                {
                    if (item.Text.ToUpper().Contains(txtFilter1.Text.ToUpper()))
                        lstProperty1.Items.Add(item);

                }
            }
            else if (Tag == "Include")
            {
                lstPropertyAssign1.Items.Clear();
                foreach (ListItem item in lstPropertyAssign.Items)
                {
                    if (item.Text.ToUpper().Contains(txtFilter2.Text.ToUpper()))
                        lstPropertyAssign1.Items.Add(item);
                }
            }
            else
            {
                lstProperty1.Items.Clear();
                foreach (ListItem item in lstProperty.Items)
                {
                    if (item.Text.ToUpper().Contains(txtFilter1.Text.ToUpper()))
                        lstProperty1.Items.Add(item);

                }
                lstPropertyAssign1.Items.Clear();
                foreach (ListItem item in lstPropertyAssign.Items)
                {
                    if (item.Text.ToUpper().Contains(txtFilter2.Text.ToUpper()))
                        lstPropertyAssign1.Items.Add(item);
                }
            }
        }

        protected void btnFilter1_Click(object sender, EventArgs e)
        {
            FilterPropertyType("Exclude");
        }

        protected void btnFilter2_Click(object sender, EventArgs e)
        {
            FilterPropertyType("Include");
        }
        protected void BtnAdd_Click(object sender, EventArgs e)
        {
            MovePropertyType(true);
            FilterPropertyType(null);
        }
        protected void Btnremove_Click(object sender, EventArgs e)
        {
            MovePropertyType(false);
            FilterPropertyType(null);
        }
        protected void BtnAddall_Click(object sender, EventArgs e)
        {
            MoveAllPropertyType(true);
            FilterPropertyType(null);
        }
        protected void BtnRemoveall_Click(object sender, EventArgs e)
        {
            MoveAllPropertyType(false);
            FilterPropertyType(null);
        }
        private void MovePropertyType(bool isAdd)
        {
            try
            {
                if (isAdd)// means if you add items to the right box
                {
                    for (int i = lstProperty1.Items.Count - 1; i >= 0; i--)
                    {
                        if (lstProperty1.Items[i].Selected)
                        {
                            lstPropertyAssign.Items.Add(lstProperty1.Items[i]);
                            lstPropertyAssign.ClearSelection();
                            lstProperty.Items.Remove(lstProperty1.Items[i]);
                        }
                    }
                }

                else // means if you remove items from the right box and add it back to the left box
                {
                    for (int i = lstPropertyAssign1.Items.Count - 1; i >= 0; i--)
                    {
                        if (lstPropertyAssign1.Items[i].Selected)
                        {
                            lstProperty.Items.Add(lstPropertyAssign1.Items[i]);
                            lstProperty.ClearSelection();
                            lstPropertyAssign.Items.Remove(lstPropertyAssign1.Items[i]);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("MovePropertyType", "ManageOfferProperties", ex.Message);

            }
            FilterPropertyType(null);
        }
        private void MoveAllPropertyType(bool isAddAll)
        {
            try
            {
                if (isAddAll)// means if you add ALL items to the right box
                {
                    for (int i = 0; i <= lstProperty1.Items.Count - 1; i++)
                    {
                        lstPropertyAssign.Items.Add(lstProperty1.Items[i]);
                        lstProperty.Items.Remove(lstProperty1.Items[i]);
                    }
                    lstPropertyAssign.ClearSelection();
                }
                else // means if you remove ALL items from the right box and add it back to the left box
                {
                    for (int i = 0; i <= lstPropertyAssign1.Items.Count - 1; i++)
                    {
                        lstProperty.Items.Add(lstPropertyAssign1.Items[i]);
                        lstPropertyAssign.Items.Remove(lstPropertyAssign1.Items[i]);
                    }
                    lstProperty.ClearSelection();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("MoveAllPropertyType", "ManageOfferProperties", ex.Message);

            }
            FilterPropertyType(null);
        }
        #endregion

    }
}
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Resources;
using BUSINESS.Manager;
using Entity;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ATI.Loyalty.WebApp
{
    public partial class ManageAssetGroups : BasePage
    {
        #region Private Variables
        private readonly AssetGroupManager _objAssetGroupManager = new AssetGroupManager();
        private SessionInfo _objSessionInfo;
        List<Property> properties;
        /// <summary>
        /// The object group permission
        /// </summary>
        private GroupPermissionInfo _objGroupPermission;
        #endregion

        #region Enum
        private enum ActiveFilter
        {
            Active,
            Inactive,
            All
        }
        #endregion

        #region Methods
        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {
            ucMessage.Visible = false;

            if (this.ValidatePageOnInitialization("VIEWMANAGEASSETGROUP", "Manage Asset groups", ref _objSessionInfo, ref _objGroupPermission, CommonPopup))
            {
                ucMessage.Visible = true;
                properties = null;
                if (Session["UserSessionData"] != null)
                    _objSessionInfo = (SessionInfo)Session["UserSessionData"];

                if (!IsPostBack)
                {
                    InitWork();
                }

                wdgAssociatedAssetList.DataFiltered += WdgAssociatedAssetList_DataFiltered;
            }
        }

        /// <summary>
        /// Handles the DataFiltered event of the WdgAssociatedAssetList control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="Infragistics.Web.UI.GridControls.FilteredEventArgs"/> instance containing the event data.</param>
        private void WdgAssociatedAssetList_DataFiltered(object sender, Infragistics.Web.UI.GridControls.FilteredEventArgs e)
        {
            var obj = e.ColumnFilters as Infragistics.Web.UI.GridControls.ColumnFilters;
            BindAssociatedAssets();
        }

        /// <summary>
        /// Binds the associated assets.
        /// </summary>
        private void BindAssociatedAssets()
        {
            try
            {
                var AssociatedAsstetsdict = new Dictionary<string, string>();
                List<AssetGroup> assets1 = new List<AssetGroup>();
                if (!string.IsNullOrEmpty(lstAssetGroups.SelectedValue))// && txtName.Text.Equals(lstAssetGroups.SelectedItem.Text))
                {
                    assets1 = _objAssetGroupManager.GetAssetsByAssetGroup(Convert.ToInt64(lstAssetGroups.SelectedValue), 0);

                    if (properties == null)
                    {
                        properties = new List<Property>();
                        properties = _objAssetGroupManager.GetProperty();
                    }

                    List<long> PropIds = new List<long>();
                    PropIds = assets1.Select(o => o.PropertyID).Distinct().ToList();
                    PropIds.Sort();
                    foreach (var obj in PropIds)
                    {
                        var sortAssetList = assets1.Where(p => p.PropertyID == obj).Select(p => p.AssetIdentifier.ToString()).ToList();
                        sortAssetList.Sort();
                        var s = string.Join(", ", sortAssetList);
                        if (!string.IsNullOrEmpty(s))
                        {
                            string sPropName = properties.Find(p => p.PropertyId == obj)?.PropertyName;
                            if (!string.IsNullOrEmpty(sPropName))
                            {
                                AssociatedAsstetsdict.Add(sPropName, s);
                            }
                        }
                    }
                }

                if (AssociatedAsstetsdict.Keys.Count > 0)
                {
                    var badKeys = AssociatedAsstetsdict.Where(pair => string.IsNullOrEmpty(pair.Value))
                        .Select(pair => pair.Key)
                        .ToList();
                    foreach (var badKey in badKeys)
                    {
                        AssociatedAsstetsdict.Remove(badKey);
                    }
                }
                wdgAssociatedAssetList.DataSource = AssociatedAsstetsdict;
                wdgAssociatedAssetList.DataBind();


            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ManageAssetGroups", "BindAssociatedAssets", ex.Message);
            }
        }

        /// <summary>
        /// Handles the Click event of the btnViewAssets control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnViewAssets_Click(object sender, EventArgs e)
        {
            //var obj= ((Repeater)((RepeaterItem)((Button)sender).Parent).Parent).Items[0].FindControl("SpanKeyId");
            BindAssociatedAssets();
            updAssetList.Update();
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "LaunchAssociatedAssetListPopUp", "LaunchAssociatedAssetListPopUp('Asset List');", true);
        }

        /// <summary>
        /// Handles the Click event of the btnCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            InitWork();
        }

       

        protected void imgBtnBulkImportSave_OnClick(object sender, EventArgs e)
        {
            lblManageAssetErrorMsg.Text = string.Empty;

            try
            {
                if (!fuBulkImportList.HasFile)
                {
                    lblManageAssetErrorMsg.Text = "Please Select A CSV File";
                    ScriptManager.RegisterStartupScript(Page, GetType(), "MyFun1", "PopDialog('#dialogAddAccesspage');", true);
                    return;
                }
                if (fuBulkImportList.HasFile && fuBulkImportList.FileName.EndsWith("csv"))
                {
                    string filePath = "~/Uploads/" + fuBulkImportList.FileName;
                    string path = Server.MapPath(filePath);
                    fuBulkImportList.SaveAs(path);
                    string[] AssetsIDs = File.ReadAllLines(path);
                    StringBuilder csvData = new StringBuilder();
                    if (AssetsIDs.Length > 0)
                    {
                        if (AssetsIDs.Length > 25000)
                        {
                            lblManageAssetErrorMsg.Text = Resource.CSV_can_not_contain_more_than_25K_records;
                        }
                        else
                        {
                            foreach (var AssetID in AssetsIDs)
                            {
                                csvData.Append(AssetID);
                                if (AssetsIDs.Length > 0)
                                    csvData.Append("|");
                            }

                            List<StaggingBulkAsset> objList = _objAssetGroupManager.InsertBulkAssets(path, Convert.ToInt64(hidID.Value), csvData.ToString(), _objSessionInfo.LoginName);
                            int TotalRecord = objList.Count;
                            int UpdateWithError = 0;
                            int UpdateSuccessfully = 0;
                            if (objList.Count > 0)
                            {
                                foreach (StaggingBulkAsset obj in objList)
                                {
                                    long status = _objAssetGroupManager.BulkInsertStatus(obj.ID);
                                    if (status == 0)
                                    {
                                        UpdateWithError++;
                                    }

                                    if (status == 1)
                                    {
                                        UpdateSuccessfully++;
                                    }
                                }
                                if (lstAssetGroups.Items.Count > 0)
                                {
                                    if (lstAssetGroups.SelectedIndex < 0)
                                        lstAssetGroups.SelectedIndex = 0;
                                    Fetch(lstAssetGroups.SelectedValue);
                                }

                                lblManageAssetErrorMsg.Text = "Total Records:" + TotalRecord.ToString() + "," + " Inserted Successfully:" + UpdateSuccessfully.ToString() + "," + " Errors in:" + UpdateWithError.ToString();
                                lblManageAssetErrorMsg.ForeColor = System.Drawing.Color.Green;

                            }
                            else
                            {
                                lblManageAssetErrorMsg.Text = Resource.Uploaded_csv_file_is_not_in_proper_format;
                            }
                        }
                    }
                    else
                    {
                        lblManageAssetErrorMsg.Text = Resource.Uploaded_csv_file_is_not_in_proper_format;
                    }
                }
                else
                {
                    lblManageAssetErrorMsg.Text = Resource.Only_CSV_file_type_is_allowed;
                    ScriptManager.RegisterStartupScript(Page, GetType(), "MyFun1", "PopDialog('#dialogAddAccesspage');", true);
                    return;
                }
            }
            catch (Exception ex)
            {
                lblManageAssetErrorMsg.Text = Resource.Something_went_wrong_please_try_again_later;
                ScriptManager.RegisterStartupScript(Page, GetType(), "MyFun1", "PopDialog('#dialogAddAccesspage');", true);
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private void BindProperties()
        {
            properties = new List<Property>();
            try
            {
                properties = _objAssetGroupManager.GetProperty();

                //Removing universal Property ID from Drop down
                properties = properties.Where(x => x.PropertyId != 21).ToList();

                ddlProperty.DataSource = properties;
                ddlProperty.DataValueField = "PropertyID";
                ddlProperty.DataTextField = "PropertyName";
                ddlProperty.DataBind();
                ddlProperty.SelectedValue = string.Empty;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindProperties", "ManageAssetGroups", ex.Message);
            }
        }

        private void BindAssets(AssetGroup assetGroup)
        {
            List<AssetsIdentifier> assets = new List<AssetsIdentifier>();
            try
            {
                assets = _objAssetGroupManager.GetAssetsByProperty(assetGroup);

                lstByAssetsLeft.SelectedIndex = -1;
                lstByAssetsLeft.DataSource = assets;
                lstByAssetsLeft.DataTextField = "AssetIdentifier";
                lstByAssetsLeft.DataValueField = "ID";
                lstByAssetsLeft.DataBind();

                for (int i = 0; i < lstByAssetsRight.Items.Count; i++)
                {
                    for (int j = 0; j < lstByAssetsLeft.Items.Count; j++)
                    {
                        if (lstByAssetsLeft.Items[j].Value == lstByAssetsRight.Items[i].Value)
                            lstByAssetsLeft.Items.Remove(lstByAssetsLeft.Items[j]);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindAssets", "ManageAssetGroups", ex.Message);
            }
        }

        private void BindSideList(Boolean? isActive = null)
        {
            try
            {
                List<AssetGroup> lstPM = new List<AssetGroup>();
                AssetGroup assetGroup = new AssetGroup();

                string ValFilter = txtFilter.Text == string.Empty ? string.Empty : txtFilter.Text;

                assetGroup.Name = ValFilter;

                if (isActive == true)
                {
                    assetGroup.Active = true;
                }
                else if (isActive == false)
                {
                    assetGroup.Active = false;
                }

                lstPM = _objAssetGroupManager.GetAssetGroup(assetGroup);
                lstAssetGroups.DataSource = lstPM;
                lstAssetGroups.DataTextField = "Name";
                lstAssetGroups.DataValueField = "AssetGroupID";
                lstAssetGroups.DataBind();

                if (lstAssetGroups.Items.Count > 0)
                {
                    lstAssetGroups.SelectedIndex = 0;
                    Fetch(lstAssetGroups.SelectedValue);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindSideList", "ManageAssetGroups", ex.Message);
            }
        }

        protected void ddlProperty_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                lblManageAssetErrorMsg.Text = string.Empty;
                lstByAssetsRight.Items.Clear();
                if (hidID.Value != "0")
                    BindAssets(Convert.ToInt64(lstAssetGroups.SelectedValue), Convert.ToInt64(ddlProperty.SelectedValue.ToString()));
                else
                    BindAssets(new AssetGroup { PropertyID = Convert.ToInt64(ddlProperty.SelectedValue) });

                //BindAssociatedAssets();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ddlProperty_SelectedIndexChanged", "ManageAssetGroups", ex.Message);
            }
        }

        private void ClearControls()
        {
            txtName.Text = string.Empty;
            ddlProperty.SelectedIndex = -1;
            lblManageAssetErrorMsg.Text = string.Empty;
            //AssociatedAsstetsdict = null;
            //rptAssociatedAsset.DataSource = AssociatedAsstetsdict;
            //rptAssociatedAsset.DataBind();
            while (lstByAssetsRight.Items.Count != 0)
            {
                for (int i = 0; i < lstByAssetsRight.Items.Count; i++)
                {
                    lstByAssetsRight.Items.Remove(lstByAssetsRight.Items[i]);
                }
            }

            while (lstByAssetsLeft.Items.Count != 0)
            {
                for (int i = 0; i < lstByAssetsLeft.Items.Count; i++)
                {
                    lstByAssetsLeft.Items.Remove(lstByAssetsLeft.Items[i]);
                }
            }
        }

        private void ApplyListBoxFilter()
        {
            try
            {
                ClearControls();
                var objEntity = new AssetGroup();
                if (ddlStatus.SelectedItem.Text == ActiveFilter.Active.ToString())
                {
                    objEntity.Active = true;
                    BindSideList(true);
                }
                else if (ddlStatus.SelectedItem.Text == ActiveFilter.Inactive.ToString())
                {
                    objEntity.Active = false;
                    BindSideList(false);
                }
                else if (ddlStatus.SelectedItem.Text == ActiveFilter.All.ToString())
                {
                    objEntity.Active = null;
                    BindSideList();
                }

                objEntity.Name = !string.IsNullOrEmpty(txtFilter.Text) ? txtFilter.Text : null;

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ApplyListBoxFilter", "ManageAssetGroups", ex.Message);
            }
        }

        protected void btnAddOne_Click(object sender, EventArgs e)
        {
            try
            {
                for (int i = lstByAssetsLeft.Items.Count - 1; i >= 0; i--)
                {
                    if (lstByAssetsLeft.Items[i].Selected)
                    {
                        lstByAssetsRight.Items.Add(lstByAssetsLeft.Items[i]);
                        lstByAssetsRight.ClearSelection();
                        lstByAssetsLeft.Items.Remove(lstByAssetsLeft.Items[i]);
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnAddOne_Click", "ManageAssetGroups", ex.Message);
            }
        }

        protected void btnAddAll_Click(object sender, EventArgs e)
        {
            try
            {
                while (lstByAssetsLeft.Items.Count != 0)
                {
                    for (int i = 0; i < lstByAssetsLeft.Items.Count; i++)
                    {
                        lstByAssetsRight.Items.Add(lstByAssetsLeft.Items[i]);
                        lstByAssetsLeft.Items.Remove(lstByAssetsLeft.Items[i]);

                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnAddAll_Click", "ManageAssetGroups", ex.Message);
            }
        }

        protected void btnRemoveOne_Click(object sender, EventArgs e)
        {
            try
            {
                for (int i = lstByAssetsRight.Items.Count - 1; i >= 0; i--)
                {
                    if (lstByAssetsRight.Items[i].Selected)
                    {
                        System.Web.UI.WebControls.ListItem item = lstByAssetsRight.Items[i];
                        lstByAssetsLeft.Items.Add(item);
                        lstByAssetsLeft.ClearSelection();
                        lstByAssetsRight.Items.Remove(item);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnRemoveOne_Click", "ManageAssetGroups", ex.Message);
            }
        }

        protected void btnRemoveAll_Click(object sender, EventArgs e)
        {
            try
            {
                while (lstByAssetsRight.Items.Count != 0)
                {
                    for (int i = 0; i < lstByAssetsRight.Items.Count; i++)
                    {
                        lstByAssetsLeft.Items.Add(lstByAssetsRight.Items[i]);
                        lstByAssetsRight.Items.Remove(lstByAssetsRight.Items[i]);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnRemoveAll_Click", "ManageAssetGroups", ex.Message);
            }
        }

        protected void btnAddAssetGroup_Click(object sender, EventArgs e)
        {
            hidID.Value = "0";
            ClearControls();
            lstAssetGroups.ClearSelection();
            BindAssets(new AssetGroup { PropertyID = Convert.ToInt64(ddlProperty.SelectedValue) });
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            string strAssetGrpName = string.Empty;
            bool isChecked;
            try
            {
                if (txtName.Text == string.Empty)
                {
                    lblManageAssetErrorMsg.Text = "Assets Name is required.";
                    return;
                }

                if (txtName.Text.Trim() != string.Empty)
                {
                    lblManageAssetErrorMsg.Text = string.Empty;
                    AssetGroup assetGroup = new AssetGroup();

                    if ((hidID.Value == string.Empty ? 0 : Convert.ToInt64(hidID.Value)) > 0)
                    {
                        assetGroup.AssetGroupID = Convert.ToInt64(hidID.Value);
                        assetGroup.Name = txtName.Text.Trim();
                        assetGroup.Active = chkActive.Checked;
                        assetGroup.PropertyID = Convert.ToInt64(ddlProperty.SelectedValue);

                        long result = _objAssetGroupManager.UpdateAssetGroup(assetGroup);

                        if (result == -1)
                        {
                            lblManageAssetErrorMsg.Text = "Asset Group Name Already exists.";
                        }
                        else
                        {
                            _objAssetGroupManager.DeleteAssetGroupAssetRef(assetGroup);

                            if (lstByAssetsRight.Items.Count > 0)
                            {
                                long assetID;

                                for (int i = 0; i < lstByAssetsRight.Items.Count; i++)
                                {
                                    assetID = Convert.ToInt32(lstByAssetsRight.Items[i].Value);
                                    _objAssetGroupManager.InsertAssetGroupAssetRef(Convert.ToInt64(hidID.Value), assetID);
                                }
                            }

                            ClearControls();
                            ApplyListBoxFilter();
                            BindAssets(new AssetGroup { PropertyID = Convert.ToInt64(ddlProperty.SelectedValue) });
                            BindAssociatedAssets();
                            lblManageAssetErrorMsg.Text = "The record has been saved successfully";
                            lblManageAssetErrorMsg.ForeColor = System.Drawing.Color.Green;
                        }
                    }
                    else
                    {
                        strAssetGrpName = txtName.Text.Trim();
                        isChecked = chkActive.Checked;

                        long result = _objAssetGroupManager.InsertAssetGroup(strAssetGrpName, isChecked);
                        assetGroup.AssetGroupID = result;

                        if (result > 0)
                        {
                            if (lstByAssetsRight.Items.Count > 0)
                            {
                                long assetID;
                                _objAssetGroupManager.DeleteAssetGroupAssetRef(assetGroup);

                                for (int i = 0; i < lstByAssetsRight.Items.Count; i++)
                                {
                                    assetID = Convert.ToInt32(lstByAssetsRight.Items[i].Value);

                                    _objAssetGroupManager.InsertAssetGroupAssetRef(result, assetID);
                                }
                            }

                            ClearControls();
                            ApplyListBoxFilter();
                            BindAssets(new AssetGroup { PropertyID = Convert.ToInt64(ddlProperty.SelectedValue) });
                            BindAssociatedAssets();
                            lblManageAssetErrorMsg.Text = "The record has been saved successfully";
                            lblManageAssetErrorMsg.ForeColor = System.Drawing.Color.Green;

                        }
                        else if (result == -1)
                        {
                            lblManageAssetErrorMsg.Text = "Asset Group Name Already exists.";
                        }
                        else
                        {
                            lblManageAssetErrorMsg.Text = "Could not create Asset Group.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnSave_Click", "ManageAssetGroups", ex.Message);
            }
        }

        protected void lstAssetGroups_SelectedIndexChanged(object sender, EventArgs e)
        {
            ListBox lstBox = sender as ListBox;

            if (lstBox != null && lstBox.SelectedIndex >= 0)
            {
                Fetch(lstBox.SelectedValue);
            }
        }

        private void Fetch(string value)
        {
            long assetGroupId = Convert.ToInt64(value);
            List<AssetGroup> resultList = _objAssetGroupManager.GetAssetGroup(new AssetGroup { AssetGroupID = assetGroupId });
            if (resultList != null && resultList.Count > 0)
            {
                ClearControls();

                AssetGroup selectItem = resultList[0];
                hidID.Value = selectItem.AssetGroupID.ToString();
                txtName.Text = selectItem.Name;
                chkActive.Checked = Convert.ToBoolean(selectItem.Active);
                BindAssets(new AssetGroup { PropertyID = Convert.ToInt64(ddlProperty.SelectedValue) });
                BindAssets(assetGroupId, Convert.ToInt32(ddlProperty.SelectedValue.ToString()), true);
                BindAssociatedAssets();
            }
        }

        private void BindAssets(long assetGroupId, long propertyid, bool bFlag = false)
        {
            List<AssetGroup> assets = new List<AssetGroup>();
            try
            {
                int i = 0;
                assets = _objAssetGroupManager.GetAssetsByAssetGroup(assetGroupId, Convert.ToInt32(ddlProperty.SelectedValue));

                if (bFlag)
                {
                    if (assets.Count <= 0)
                    {
                        while (i <= ddlProperty.Items.Count)
                        {
                            i++;
                            assets = _objAssetGroupManager.GetAssetsByAssetGroup(assetGroupId, Convert.ToInt32(ddlProperty.Items[i].Value));
                            if (assets.Count > 0)
                                break;
                        }
                    }
                }

                lstByAssetsRight.SelectedIndex = -1;
                lstByAssetsRight.DataSource = assets;
                lstByAssetsRight.DataTextField = "AssetIdentifier";
                lstByAssetsRight.DataValueField = "AssetID";
                lstByAssetsRight.DataBind();
                if (bFlag)
                    ddlProperty.SelectedIndex = i;
                BindAssets(new AssetGroup { PropertyID = Convert.ToInt64(ddlProperty.SelectedValue) });
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindAssets", "ManageAssetGroups", ex.Message);
            }
        }
       
        #endregion

        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyListBoxFilter();
        }       

        protected void btnReprocessMultiplier_Click(object sender, EventArgs e)
        {
            Response.Redirect("ReprocessPointMultiplier.aspx");
        }

        protected void btnAssetGroup_Click(object sender, EventArgs e)
        {
            Response.Redirect("ManageAssetGroups.aspx");
        }
        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect("Home.aspx");
            CommonPopup.Visible = false;
        }
        private void DisplayTab()
        {
            //Hide the button If user do not have permission 
            btnReprocessMultiplier.Visible = _objGroupPermission.REPROCESSMULTIPLIER;
        }
        private void InitWork()
        {
            ClearControls();
            BindProperties();
            BindAssets(new AssetGroup { PropertyID = Convert.ToInt64(ddlProperty.SelectedValue) });
            hidActiveFilter.Value = ActiveFilter.Active.ToString();
            ddlStatus.SelectedValue = "Active";
            ApplyListBoxFilter();
            DisplayTab();
        }
    }
}
using System;
using System.Linq;
using System.Web.UI;
using ATI.Loyalty.WebApp.Utitlity;
using ATI.Loyalty.WebApp.Entity;
using BUSINESS.Manager;
using Entity;
using Infragistics.Web.UI.GridControls;
using BUSINESS.DAL;
using System.Data;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.BUSINESS;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using Infragistics.Web.UI.ListControls;

namespace ATI.Loyalty.WebApp
{
    public partial class BUSAdminTieredCommission : System.Web.UI.Page
    {

        #region Variables, Properties & Objects

        private GroupPermissionInfo _objGroupPermission;
        private SessionInfo _objSessionInfo;

        private readonly TierCommissionTypeDAL _objTierCommissionTypeDAL = new TierCommissionTypeDAL();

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
            #region Permissions

            if (Session["GROUPPERMISSIONS"] != null)
                _objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];

            if (Session["UserSessionData"] != null)
                _objSessionInfo = (SessionInfo)Session["UserSessionData"];

            btnAddType.Enabled = _objGroupPermission.TM_TRANMGMTADMINISTRATION;
            btnSave.Enabled = _objGroupPermission.TM_TRANMGMTADMINISTRATION;

            if (_objGroupPermission.TM_TRANMGMTADMINISTRATION == false)
            {
                const string msg = "User does not have permissions to use this function";
                ScriptManager.RegisterStartupScript(Page, GetType(), "Tier Commissions",
                    "PumaMessage('" + msg + "', 'Tier Commissions');", true);
                return;
            }

            #endregion

            if (!IsPostBack)
            {
                BindAllPropertiesList();
                ClearControls();
                EnableDisableControls(false);
                hidActiveFilter.Value = ActiveFilter.Active.ToString();
                ApplyListBoxFilter();
            }
        }

        #endregion

        #region Custom Methods

        private void BindAllPropertiesList()
        {
            ConfigADGroupManager adGroupManager = new ConfigADGroupManager();
            DataSet dsPropertyList = new DataSet();

            try
            {
                dsPropertyList = adGroupManager.GetPropertyListByADGroups("", _objSessionInfo.ADGroups);
                wddProperty.Items.Clear();

                var datarow = dsPropertyList.Tables[0].NewRow();
                datarow["RowNumber"] = "1";
                datarow["PropertyId"] = "0";
                datarow["PropertyName"] = "Select";
                dsPropertyList.Tables[0].Rows.InsertAt(datarow, 0);

                wddProperty.DataSource = dsPropertyList;
                wddProperty.TextField = "PropertyName";
                wddProperty.ValueField = "PropertyID";
                wddProperty.DataBind();

                wddProperty.Items[0].Enabled = false;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("DataBindAllPropertiesList", "BUSAdminTieredCommsission", ex.Message);

            }
            finally
            {
                dsPropertyList = null;
            }
        }

        private void ClearControls()
        {
            hdnID.Value = "0";
            txtName.Text = string.Empty;
            txtDesc.Text = string.Empty;
            chkActive.Checked = false;
            txtFilter.Text = string.Empty;
            lblErrorMsg.Text = string.Empty;
            ShowMessage(string.Empty, false);
            wddProperty.ClearSelection();
            wdgTierCommissionTypes.DataSource = new List<TierCommissionTypeDetail>();
            wdgTierCommissionTypes.DataBind();
        }

        private void EnableDisableControls(bool isControlEnabled)
        {
            txtName.Enabled = isControlEnabled;
            txtDesc.Enabled = isControlEnabled;
            chkActive.Enabled = isControlEnabled;
            btnAddSubtype.Enabled = isControlEnabled;
            btnSave.Enabled = isControlEnabled;
            wddProperty.Enabled = isControlEnabled;
        }

        #endregion

        #region Filter Criteria

        private void ApplyListBoxFilter()
        {
            lblErrorMsg.Text = "";
            var objEntity = new TierCommissionType
            {
                Name = !string.IsNullOrEmpty(txtFilter.Text) ? txtFilter.Text : null
            };

            if (ddlStatus.SelectedItem.Text.Equals(ActiveFilter.Active.ToString(),StringComparison.InvariantCultureIgnoreCase))
            {
                objEntity.Active = true;
            }
            else if (ddlStatus.SelectedItem.Text.Equals(ActiveFilter.Inactive.ToString(), StringComparison.InvariantCultureIgnoreCase))
            {
                objEntity.Active = false;
            }
            else if (ddlStatus.SelectedItem.Text.Equals(ActiveFilter.All.ToString(), StringComparison.InvariantCultureIgnoreCase))
            {
                objEntity.Active = null;
            }
            BindSideList(objEntity);
            ClearControls();
            EnableDisableControls(false);
        }

        #endregion

        #region Get / Display

        private void BindSideList(TierCommissionType objEntity)
        {
            lstType.DataSource = _objTierCommissionTypeDAL.GetTierCommissionType(objEntity);
            lstType.DataTextField = "Name";
            lstType.DataValueField = "ID";
            lstType.DataBind();
        }

        private void BindData(long id)
        {
            wdgTierCommissionTypes.ClearDataSource();

            hdnID.Value = Convert.ToString(id);
            var result = _objTierCommissionTypeDAL.GetTierCommissionType(new TierCommissionType { ID = id }).SingleOrDefault();
            if (result != null)
            {
                if (_objGroupPermission.TM_TRANMGMTADMINISTRATION)
                {
                    EnableDisableControls(true);
                    btnAddSubtype.Enabled = true;
                }
                txtName.Text = result.Name;
                txtDesc.Text = result.Description;
                chkActive.Checked = (result.Active ?? false);

                List<TieredCommissionTypeProperty> _obj1 = _objTierCommissionTypeDAL.GetTieredCommissionTypeProperty(result.ID, null);

                foreach (var item in wddProperty.Items)
                {
                    if (_obj1.Any(x => x.PropertyID == Convert.ToInt64(((DropDownItem)item).Value)))
                        ((DropDownItem)item).Selected = true;
                }

                List<TierCommissionTypeDetail> resultCollection = _objTierCommissionTypeDAL.GetTierCommissionTypeDetail(new TierCommissionTypeDetail
                    {
                        Active = true,
                        TierCommissionTypeID = result.ID
                    });

                if (resultCollection != null)
                {
                    wdgTierCommissionTypes.DataSource = resultCollection.OrderBy(a => a.MinAverageRange).ToList<TierCommissionTypeDetail>();
                }
                else
                {
                    wdgTierCommissionTypes.DataSource = new List<TierCommissionTypeDetail>();
                }

                
                wdgTierCommissionTypes.DataBind();
            }
        }

        #endregion

        #region Button Events

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (ValidateTierCommissionType())
            {
                var objEntity = new TierCommissionType
                {
                    ID = Convert.ToInt64(hdnID.Value),
                    Name = txtName.Text,
                    Description = txtDesc.Text,
                    Active = chkActive.Checked,
                    UpdatedBy = _objSessionInfo.LoginName,
                    UpdatedDate = DateTime.Now,
                    CreatedBy = _objSessionInfo.LoginName,
                    CreatedDate = DateTime.Now,
                };

                var _out = hdnID.Value == "0"
                    ? _objTierCommissionTypeDAL.InsertTierCommissionType(objEntity)
                    : _objTierCommissionTypeDAL.UpdateTierCommissionType(objEntity);

                if (_out > 0)
                {
                    _objTierCommissionTypeDAL.DeleteTieredCommissionTypeProperty(_out);

                    foreach (var item in wddProperty.Items.Cast<DropDownItem>().Where(li => li.Selected))
                    {
                        var objEntity1 = new TieredCommissionTypeProperty
                        {
                            TieredCommissionTypeID = _out,
                            PropertyID = Convert.ToInt64(item.Value),
                            Active = chkActive.Checked,
                            UpdatedBy = _objSessionInfo.LoginName,
                            UpdatedDate = DateTime.Now,
                            CreatedBy = _objSessionInfo.LoginName,
                            CreatedDate = DateTime.Now,
                        };

                        _objTierCommissionTypeDAL.InsertTieredCommissionTypeProperty(objEntity1);
                    }

                    string message = string.Format("Record {0} successfully",
                        (hdnID.Value == "0" ? "inserted" : "updated"));
                    ClearControls();
                    EnableDisableControls(false);
                    ApplyListBoxFilter();
                    ShowMessage(message, false);
                }
                else
                    ShowMessage("Database failed. Please check the error log.", true);
            }
        }

        protected void btnAddType_Click(object sender, EventArgs e)
        {
            ClearControls();
            EnableDisableControls(true);
            btnAddSubtype.Enabled = false;
            chkActive.Checked = true;
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            lstType.SelectedIndex = -1;
            ClearControls();
            EnableDisableControls(false);
        }

        #endregion

        protected void lstType_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblErrorMsg.Text = "";
            ClearControls();
            BindData(Convert.ToInt64(lstType.SelectedValue));
            btnSave.Enabled = _objGroupPermission.TM_TRANMGMTADMINISTRATION;
            EnableDisableControls(_objGroupPermission.TM_TRANMGMTADMINISTRATION);
        }

        #region Pop Button Events

        protected void btnPopCancel_Click(object sender, EventArgs e)
        {
            wdwSubType.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
        }

        protected void btnPopSave_Click(object sender, EventArgs e)
        {
            if (ValidateTierCommissionTypeDetail())
            {
                var objentitysubtype = new TierCommissionTypeDetail
                {
                    TierCommissionTypeID = Convert.ToInt64(hdnID.Value),
                    MinAverageRange = Convert.ToDecimal(txtMinAverageRange.Text),
                    MaxAverageRange = Convert.ToDecimal(txtMaxAverageRange.Text),
                    CommissionPerCustomer = Convert.ToDecimal(txtCommissionPerCustomer.Text),
                    Active = true,
                    UpdatedBy = _objSessionInfo.LoginName,
                    UpdatedDate = DateTime.Now,
                    CreatedBy = _objSessionInfo.LoginName,
                    CreatedDate = DateTime.Now
                };
                var _out = _objTierCommissionTypeDAL.InsertTierCommissionTypeDetail(objentitysubtype);
                if (_out > 0)
                {
                    wdwSubType.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
                    BindData(Convert.ToInt64(hdnID.Value));

                }
            }
        }

        protected void btnAddSubtype_Click(object sender, EventArgs e)
        {
            lblSubTypeErrorMsg.Text = String.Empty;
            wdwSubType.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
            txtMaxAverageRange.Text = string.Empty;
            txtMinAverageRange.Text = string.Empty;
            txtCommissionPerCustomer.Text = string.Empty;
            lblErrorMsg.Text = string.Empty;
        }

        protected void btnDeleteSubType_OnClick(object sender, ImageClickEventArgs e)
        {
            if (_objGroupPermission.TM_TRANMGMTADMINISTRATION)
            {
                long TierCommissionTypeID = 0;
                long ID = 0;
                var item =
                    ((Infragistics.Web.UI.TemplateContainer)(((Control)(sender)).Parent)).Item as GridRecordItem;
                if (item != null)
                {
                    var gridRecord = item.Row;
                    TierCommissionTypeID = Convert.ToInt64(gridRecord.DataKey[1]);
                    ID = Convert.ToInt64(gridRecord.DataKey[0]);
                }
                if (TierCommissionTypeID > 0)
                {
                    var _out = _objTierCommissionTypeDAL.UpdateTierCommissionTypeDetail(new TierCommissionTypeDetail
                    {
                        Active = false,
                        TierCommissionTypeID = TierCommissionTypeID,
                        ID = ID,
                        UpdatedBy = _objSessionInfo.LoginName,
                        UpdatedDate = DateTime.Now,
                        CreatedBy = _objSessionInfo.LoginName,
                        CreatedDate = DateTime.Now
                    });
                    if (_out > 0)
                    {
                        wdgTierCommissionTypes.ClearDataSource();
                       // lblErrorMsg.Text = "Tier Commission Detail deleted successfully";
                        ShowMessage("Tier Commission Detail deleted successfully", false);
                        wdgTierCommissionTypes.DataSource =
                            _objTierCommissionTypeDAL.GetTierCommissionTypeDetail(new TierCommissionTypeDetail
                            {
                                Active = true,
                                TierCommissionTypeID = TierCommissionTypeID

                            });
                        wdgTierCommissionTypes.DataBind();
                    }
                    else
                        ShowMessage("Database failed. Please check the error log.", true);
                }
            }
            else
            {
                const string msg = "User does not have permissions to use this Button";
                ScriptManager.RegisterStartupScript(Page, GetType(), "Delete", "PumaMessage('" + msg + "', 'Delete');",
                    true);
            }
        }

        #endregion

        #region Validate Data

        private bool ValidateTierCommissionType()
        {
            if (FormValidator.IsRequired(txtName, lblErrorMsg, "Tier Commission name"))
            {
                ShowMessage("Tier Commission name is required", true);
                return false;
            }
            if (FormValidator.IsRequired(txtDesc, lblErrorMsg, "Tier Commission description"))
            {
                ShowMessage("Tier Commission description is required", true);
                return false;
            }
            if (wddProperty.SelectedItems.Count == 0)
            {
                ShowMessage("Property is required", true);
                //lblErrorMsg.Text = "Property is required";
                return false;
            }
            return true;
        }

        private bool ValidateTierCommissionTypeDetail()
        {
            if (FormValidator.IsRequired(txtMinAverageRange, lblSubTypeErrorMsg, "Min Average Range")) return false;
            if (FormValidator.IsRequired(txtMaxAverageRange, lblSubTypeErrorMsg, "Max Average Range")) return false;
            if (FormValidator.IsRequired(txtCommissionPerCustomer, lblSubTypeErrorMsg, "Commission Per Customer")) return false;
            if (FormValidator.IsValidDecimal(txtMinAverageRange.Text, lblSubTypeErrorMsg, "Min Average Range")) return false;
            if (FormValidator.IsValidDecimal(txtMaxAverageRange.Text, lblSubTypeErrorMsg, "Max Average Range")) return false;
            if (FormValidator.IsValidDecimal(txtCommissionPerCustomer.Text, lblSubTypeErrorMsg, "Commission Per Customer")) return false;
            
            //Adding Logic to Validate the Max and Min Range.
            foreach (TierCommissionTypeDetail tierCommissionType in GetGridData())
            {
                if (Convert.ToDecimal(txtMinAverageRange.Text) >= tierCommissionType.MinAverageRange && Convert.ToDecimal(txtMinAverageRange.Text) <= tierCommissionType.MaxAverageRange)
                {
                    lblSubTypeErrorMsg.Text = "Min Range is out of existing range.";
                    return false;
                }
                if (Convert.ToDecimal(txtMaxAverageRange.Text) >= tierCommissionType.MinAverageRange && Convert.ToDecimal(txtMaxAverageRange.Text) <= tierCommissionType.MaxAverageRange)
                {
                    lblSubTypeErrorMsg.Text = "Max Range is out of existing range.";
                    return false;
                }
                if (Convert.ToDecimal(txtMinAverageRange.Text) <= tierCommissionType.MinAverageRange && Convert.ToDecimal(txtMaxAverageRange.Text) >= tierCommissionType.MaxAverageRange)
                {
                    lblSubTypeErrorMsg.Text = "Min/Max Range is out of existing range.";
                    return false;
                }
            }

            if (Convert.ToDecimal(txtMinAverageRange.Text) > Convert.ToDecimal(txtMaxAverageRange.Text))
            {
                lblSubTypeErrorMsg.Text = "Min Range should be less than Max Range.";
                return false;
            }
            return true;
        }

        private List<TierCommissionTypeDetail> GetGridData()
        {
            List<TierCommissionTypeDetail> grdTierCommissionType = new List<TierCommissionTypeDetail>();
            for (int i = 0; i < wdgTierCommissionTypes.Rows.Count; i++)
            {
                TierCommissionTypeDetail tierCommissionType = new TierCommissionTypeDetail();
                GridRecord grdRecord = wdgTierCommissionTypes.Rows[i];

                tierCommissionType.MinAverageRange = String.IsNullOrWhiteSpace(grdRecord.Items[1].Text) ? 0 : Convert.ToDecimal(grdRecord.Items[1].Text);
                tierCommissionType.MaxAverageRange = String.IsNullOrWhiteSpace(grdRecord.Items[2].Text) ? 0 : Convert.ToDecimal(grdRecord.Items[2].Text);
                
                grdTierCommissionType.Add(tierCommissionType);
            }
            return grdTierCommissionType;
        }
        #endregion

        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyListBoxFilter();
        }

        private void ShowMessage(string msg, bool isError)
        {
            lblErrorMsg.Text = msg;
            lblErrorMsg.ForeColor = isError ? System.Drawing.Color.Red : System.Drawing.Color.Green;
        }
    }
}
using Ati.Buckets.Models.BO.BucketStore;
using Ati.Buckets.Models.BO.BucketView;
using Ati.Buckets.Models.BO.Comp;
using Ati.Buckets.Models.BO.Dcomp;
using BUSINESS.Manager;
using BUSINESS.Utitlity;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.BUSINESS;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.WebApp.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.UI.WebControls;
using static ATI.Loyalty.Common.Shared.CoreCommonEnums;
using ATI.Loyalty.WebApp.Common;
using ATI.Loyalty.WebApp.Utils;
using ATI.Loyalty.Common.Shared;

namespace ATI.Loyalty.WebApp
{
    public partial class DcompBucketAdtMatrix : BasePage
    {
        #region Variable Declaration
        SessionInfo sessionInfo;
        private GroupPermissionInfo groupPermission = null;
        private List<DcompBucketMatrixConfiguration> AdtMatrix
        {
            get => (ViewState["AdtMatrix"] != null) ? (List<DcompBucketMatrixConfiguration>)ViewState["AdtMatrix"] : new List<DcompBucketMatrixConfiguration>();
            set => ViewState["AdtMatrix"] = value;
        }

        private List<long> AdtLimits
        {
            get => (ViewState["AdtLimits"] != null) ? (List<long>)ViewState["AdtLimits"] : new List<long>();
            set => ViewState["AdtLimits"] = value;
        }

        private List<BucketViewInfo> DcompBucketViews
        {
            get => (ViewState["DcompBucketViews"] != null) ? (List<BucketViewInfo>)ViewState["DcompBucketViews"] : new List<BucketViewInfo>();
            set => ViewState["DcompBucketViews"] = value;
        }

        private List<DcompBucketAdtRange> DcompAdtMapping
        {
            get => (ViewState["DcompAdtMapping"] != null) ? (List<DcompBucketAdtRange>)ViewState["DcompAdtMapping"] : new List<DcompBucketAdtRange>();
            set => ViewState["DcompAdtMapping"] = value;
        }
        private DataSet Properties
        {
            get => (ViewState["Properties"] != null) ? (DataSet)ViewState["Properties"] : null;
            set => ViewState["Properties"] = value;
        }

        private DataSet Tiers
        {
            get => (ViewState["Tiers"] != null) ? (DataSet)ViewState["Tiers"] : null;
            set => ViewState["Tiers"] = value;
        }
        enum RowIndex { No = 0, AdtLevelId = 1, AdtLevelName = 2, SlotActual = 3, SlotTheo = 4, TableActual = 5, TableTheo = 6, OtherActual = 7, OtherTheo = 8, Delete = 9 }
        #endregion

        #region Protected Methods
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["GROUPPERMISSIONS"] != null)
            {
                sessionInfo = (SessionInfo)Session["UserSessionData"];
            }
                if (this.ValidatePageOnInitialization("MANAGEDISCRETIONARYCOMP", "Manage Matrix", ref sessionInfo, ref groupPermission, CommonPopup))
            {
                if (!IsPostBack)
                {
                    if (Session["PlayerId"] != null)
                        Session["PlayerId"] = null;

                    SearchPitBuckets();
                    LoadProperties(ddlProperty);
                    BindTiers(ddlTier);
                    dvTier.Visible = lblTier.Visible = ddlTier.Visible = chkConfigureByTier.Checked;

                    ddlSourceBucket.Items.Insert(0, new ListItem(Globalize("SelectOption"), "0"));
                    ddlTargetBucket.Items.Insert(0, new ListItem(Globalize("SelectOption"), "0"));
                    dvSourceTier.Visible = dvTargetTier.Visible = chkConfigureByTier.Checked;
                    upCopyMatrix.Update();
                }
                BindCustomGrid(AdtMatrix);
                SetMessage(false, false, string.Empty);
                SetPopUpMessage(false, false, string.Empty);
            }
        }

        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }

        protected void lstPitBucket_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                ddlAdtRangeName.DataSource = new List<ADTLevel>();
                ddlAdtRangeName.DataTextField = "ADTLevelName";
                ddlAdtRangeName.DataValueField = "ADTLevelID";
                ddlAdtRangeName.DataBind();
                ddlAdtRangeName.Items.Insert(0, new ListItem(Globalize("SelectOption"), "0"));

                ddlProperty.ClearSelection();
                ddlTier.ClearSelection();

                ResetData();
                ResetGrid();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        protected void btnPitConfiguration_Click(object sender, EventArgs e)
        {
            var querystringMenuId = HttpContext.Current?.Request?.QueryString?["Child"];
            Response.Redirect($"DcompBucketConfiguration.aspx?Child={querystringMenuId ?? string.Empty}");
        }
        protected void btnConfiguration_Click(object sender, EventArgs e)
        {
            var querystringMenuId = HttpContext.Current?.Request?.QueryString?["Child"];
            Response.Redirect($"DcompBucketParameter.aspx?Child={querystringMenuId ?? string.Empty}");
        }
        protected void btnMatrix_Click(object sender, EventArgs e)
        {
            var querystringMenuId = HttpContext.Current?.Request?.QueryString?["Child"];
            Response.Redirect($"DcompBucketAdtMatrix.aspx?Child={querystringMenuId ?? string.Empty}");
        }

        protected void btnManageADTRanges_Click(object sender, EventArgs e)
        {
            var querystringMenuId = HttpContext.Current?.Request?.QueryString?["Child"];
            Response.Redirect($"DiscretionaryComp.aspx?Child={querystringMenuId ?? string.Empty}");
        }

        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            SearchPitBuckets();
        }

        protected void chkConfigureByTier_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                ddlTier.SelectedValue = "0";
                long.TryParse(ddlProperty.SelectedValue, out long propertyId);
                long.TryParse(ddlTier.SelectedValue, out long tierId);
                int.TryParse(lstPitBucket.SelectedValue, out int bucketViewId);
                ResetGrid();
                if (propertyId > 0 && bucketViewId > 0)
                {
                    ResetData();
                    BindAdtMatrix(bucketViewId, propertyId, tierId);
                }
                dvTier.Visible = lblTier.Visible = ddlTier.Visible = chkConfigureByTier.Checked;
                dvSourceTier.Visible = dvTargetTier.Visible = chkConfigureByTier.Checked;
                upCopyMatrix.Update();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        protected void ddlTier_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                long.TryParse(ddlProperty.SelectedValue, out long propertyId);
                long.TryParse(ddlTier.SelectedValue, out long tierId);
                int.TryParse(lstPitBucket.SelectedValue, out int bucketViewId);
                ResetGrid();
                if (propertyId > 0 && bucketViewId > 0)
                {
                    ResetData();
                    BindAdtMatrix(bucketViewId, propertyId, tierId);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        protected void ddlProperty_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                long.TryParse(ddlProperty.SelectedValue, out long propertyId);
                long.TryParse(ddlTier.SelectedValue, out long tierId);
                int.TryParse(lstPitBucket.SelectedValue, out int bucketViewId);
                ResetGrid();
                if (propertyId > 0 && bucketViewId > 0)
                {
                    MapAdtRange();
                    ResetData();
                    BindAdtMatrix(bucketViewId, propertyId, tierId);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private void BindAdtMatrix(int bucketViewId, long propertyId, long tierId)
        {
            try
            {
                var matrixData = ApiHelper.RestApiAccess.GetPitBucketAdtMatrix(bucketViewId, propertyId, tierId);
                if (matrixData?.Any() == true)
                {
                    matrixData = matrixData.Where(x => AdtLimits.Any(y => y == x.ADTLevelID)).ToList();
                    AdtMatrix = OrderMatrix(matrixData.ToList());
                    BindCustomGrid(AdtMatrix);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }
        protected void ddlAdtRange_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                ResetPercentage();
                long.TryParse(ddlAdtRangeName.SelectedValue, out long adtLevelId);
                if (AdtMatrix?.Any(x => x.ADTLevelID == adtLevelId) == true)
                {
                    var selectedMatrix = AdtMatrix.First(x => x.ADTLevelID == adtLevelId);
                    txtSlotActual.Text = selectedMatrix.SlotActPCT.ToString();
                    txtSlotTheo.Text = selectedMatrix.SlotTheoPCT.ToString();
                    txtTableActual.Text = selectedMatrix.TableActPCT.ToString();
                    txtTableTheo.Text = selectedMatrix.TableTheoPCT.ToString();
                    txtOtherActual.Text = selectedMatrix.OtherActPCT.ToString();
                    txtOtherTheo.Text = selectedMatrix.OtherTheoPCT.ToString();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        protected void ucAdtMatrixGrid_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                var gridView = (GridView)sender;
                var row = gridView.SelectedRow;
                var rowIndex = gridView.SelectedIndex;

                ddlAdtRangeName.SelectedValue = gridView.DataKeys[row.RowIndex].Value.ToString();
                txtSlotActual.Text = row.Cells[(int)RowIndex.SlotActual].ToolTip;
                txtSlotTheo.Text = row.Cells[(int)RowIndex.SlotTheo].ToolTip;
                txtTableActual.Text = row.Cells[(int)RowIndex.TableActual].ToolTip;
                txtTableTheo.Text = row.Cells[(int)RowIndex.TableTheo].ToolTip;
                txtOtherActual.Text = row.Cells[(int)RowIndex.OtherActual].ToolTip;
                txtOtherTheo.Text = row.Cells[(int)RowIndex.OtherTheo].ToolTip;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        protected void ucAdtMatrixGrid_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            AdtMatrix = OrderMatrix(AdtMatrix);
            BindCustomGrid(AdtMatrix);
        }

        protected void ucAdtMatrixGrid_Deleting(object sender, EventArgs e)
        {
            try
            {
                DataControlFieldCell data = (DataControlFieldCell)(((System.Web.UI.Control)(sender)).Parent);
                HiddenField hdnRow = (HiddenField)data.FindControl("hdnRowIndex");
                int.TryParse(hdnRow.Value, out int rowIndex);

                if (AdtMatrix?.Any() == true)
                {
                    AdtMatrix.RemoveAt(rowIndex - 1);
                }
                AdtMatrix = OrderMatrix(AdtMatrix);
                BindCustomGrid(AdtMatrix);
                SetMessage(false, true, Localize("PlsSaveChanges"));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        protected void ucAdtMatrixGrid_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                //Hiding the ADTLevelId column & Other Act/Theo Column
                e.Row.Cells[(int)RowIndex.AdtLevelId].Visible = false;

                e.Row.Cells[(int)RowIndex.Delete].Text = Localize("Action");
                e.Row.Cells[(int)RowIndex.AdtLevelName].Text = Localize("AdtRangeName");
                e.Row.Cells[(int)RowIndex.SlotActual].Text = Localize("SlotActual");
                e.Row.Cells[(int)RowIndex.SlotTheo].Text = Localize("SlotTheo");
                e.Row.Cells[(int)RowIndex.TableActual].Text = Localize("TableActual");
                e.Row.Cells[(int)RowIndex.TableTheo].Text = Localize("TableTheo");
                e.Row.Cells[(int)RowIndex.OtherActual].Text = Localize("OtherActual");
                e.Row.Cells[(int)RowIndex.OtherTheo].Text = Localize("OtherTheo");
            }
            else if (e.Row.RowType == DataControlRowType.Footer)
            {
                //Hiding the ADTLevelId column & Other Act/Theo Column
                e.Row.Cells[(int)RowIndex.AdtLevelId].Visible = false;

            }
            else if (e.Row.RowType == DataControlRowType.DataRow)
            {
                //Hiding the ADTLevelId column & Other Act/Theo Column
                e.Row.Cells[(int)RowIndex.AdtLevelId].Visible = false;

                e.Row.Cells[(int)RowIndex.No].ToolTip = e.Row.Cells[(int)RowIndex.No].Text;
                e.Row.Cells[(int)RowIndex.Delete].ToolTip = e.Row.Cells[(int)RowIndex.Delete].Text;
                e.Row.Cells[(int)RowIndex.AdtLevelName].ToolTip = e.Row.Cells[(int)RowIndex.AdtLevelName].Text;
                e.Row.Cells[(int)RowIndex.SlotActual].ToolTip = e.Row.Cells[(int)RowIndex.SlotActual].Text;
                e.Row.Cells[(int)RowIndex.SlotTheo].ToolTip = e.Row.Cells[(int)RowIndex.SlotTheo].Text;
                e.Row.Cells[(int)RowIndex.TableActual].ToolTip = e.Row.Cells[(int)RowIndex.TableActual].Text;
                e.Row.Cells[(int)RowIndex.TableTheo].ToolTip = e.Row.Cells[(int)RowIndex.TableTheo].Text;
                e.Row.Cells[(int)RowIndex.OtherActual].ToolTip = e.Row.Cells[(int)RowIndex.OtherActual].Text;
                e.Row.Cells[(int)RowIndex.OtherTheo].ToolTip = e.Row.Cells[(int)RowIndex.OtherTheo].Text;

                if (e.Row.Cells[(int)RowIndex.AdtLevelName].Text.Length > 30)
                {
                    e.Row.Cells[(int)RowIndex.AdtLevelName].Text = $@"{e.Row.Cells[(int)RowIndex.AdtLevelName].Text.Substring(0, 27)}..";
                }
                if (e.Row.Cells[(int)RowIndex.SlotActual].Text.Length > 10)
                {
                    e.Row.Cells[(int)RowIndex.SlotActual].Text = $@"{e.Row.Cells[(int)RowIndex.SlotActual].Text.Substring(0, 10)}..";
                }

                if (e.Row.Cells[(int)RowIndex.SlotTheo].Text.Length > 10)
                {
                    e.Row.Cells[(int)RowIndex.SlotTheo].Text = $@"{e.Row.Cells[(int)RowIndex.SlotTheo].Text.Substring(0, 10)}..";
                }

                if (e.Row.Cells[(int)RowIndex.TableActual].Text.Length > 10)
                {
                    e.Row.Cells[(int)RowIndex.TableActual].Text = $@"{e.Row.Cells[(int)RowIndex.TableActual].Text.Substring(0, 10)}..";
                }

                if (e.Row.Cells[(int)RowIndex.TableTheo].Text.Length > 10)
                {
                    e.Row.Cells[(int)RowIndex.TableTheo].Text = $@"{e.Row.Cells[(int)RowIndex.TableTheo].Text.Substring(0, 10)}..";
                }
            }
        }

        protected void btnAddLimits_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidateData())
                {
                    long.TryParse(ddlAdtRangeName.SelectedValue, out long adtLevelId);
                    double.TryParse(txtSlotActual.Text, out var slotActual);
                    double.TryParse(txtSlotTheo.Text, out var slotTheo);
                    double.TryParse(txtTableActual.Text, out var tableActual);
                    double.TryParse(txtTableTheo.Text, out var tableTheo);
                    double.TryParse(txtOtherActual.Text, out var otherActual);
                    double.TryParse(txtOtherTheo.Text, out var otherTheo);

                    DcompBucketMatrixConfiguration limit = new DcompBucketMatrixConfiguration()
                    {
                        ADTLevelID = adtLevelId,
                        ADTLevelName = ddlAdtRangeName.SelectedItem.Text,
                        SlotActPCT = slotActual,
                        SlotTheoPCT = slotTheo,
                        TableActPCT = tableActual,
                        TableTheoPCT = tableTheo,
                        OtherActPCT = otherActual,
                        OtherTheoPCT = otherTheo,
                        Active = true
                    };

                    List<DcompBucketMatrixConfiguration> limits = AdtMatrix == null ? new List<DcompBucketMatrixConfiguration>() : AdtMatrix;
                    if (limits.Exists(x => x.ADTLevelID == adtLevelId && adtLevelId != 0))
                    {
                        limits.Remove(limits.Find(x => x.ADTLevelID == adtLevelId));
                    }

                    limits.Insert(0, limit);
                    AdtMatrix = limits;
                    SetMessage(false, true, Localize("PlsSaveChanges"));
                    ResetData();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            finally
            {
                AdtMatrix = OrderMatrix(AdtMatrix);
                BindCustomGrid(AdtMatrix);
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                int.TryParse(lstPitBucket.SelectedValue, out int bucketViewId);
                long.TryParse(ddlProperty.SelectedValue, out long propertyId);
                long.TryParse(ddlTier.SelectedValue, out long tierId);
                if (bucketViewId == 0)
                {
                    SetMessage(true, false, Localize("ValidBucket"));
                }
                else if (propertyId == 0)
                {
                    SetMessage(true, false, Localize("ValidProperty"));
                }
                else if (!AdtMatrix.Any())
                {
                    SetMessage(true, false, Localize("ValidMatrix"));
                }
                else
                {
                    DcompBucketConfigurations pitConfigurations = new DcompBucketConfigurations()
                    {
                        BucketViewID = bucketViewId,
                        PropertyID = propertyId,
                        DcompBucketMatrix = AdtMatrix,
                        UserId = (int)BucketApiHandler.SessionUserId,
                        CreatedBy = sessionInfo.LoginName,
                        CreatedDate = DateTime.Now,
                        TierID = tierId == 0 ? (long?)null : tierId
                    };
                    (bool isSuccess, string message) = ApiHelper.RestApiAccess.AddOrUpdatePitBucketAdtMatrix(pitConfigurations);
                    if (isSuccess)
                    {
                        SetMessage(false, true, Localize("SaveMessage"));
                    }
                    else
                    {
                        SetMessage(true, false, message);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            finally
            {
                AdtMatrix = OrderMatrix(AdtMatrix);
                BindCustomGrid(AdtMatrix);
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ddlAdtRangeName.DataSource = new List<ADTLevel>();
            ddlAdtRangeName.DataTextField = "ADTLevelName";
            ddlAdtRangeName.DataValueField = "ADTLevelID";
            ddlAdtRangeName.DataBind();
            ddlAdtRangeName.Items.Insert(0, new ListItem(Globalize("SelectOption"), "0"));

            ResetGrid();
            ResetData();

            lstPitBucket.ClearSelection();
            ddlTier.ClearSelection();
            ddlProperty.ClearSelection();
        }

        protected void btnCopyMatrix_Click(object sender, EventArgs e)
        {
            //Initial Set Up of Copy Matrix Pop Up            
            ddlSourceBucket.DataSource = GetPitBucketViews();
            ddlSourceBucket.DataTextField = "Name";
            ddlSourceBucket.DataValueField = "Id";
            ddlSourceBucket.DataBind();
            ddlSourceBucket.Items.Insert(0, new ListItem(Globalize("SelectOption"), "0"));

            LoadProperties(ddlSourceProperty);
            BindTiers(ddlSourceTier);
            ddlSourceProperty.SelectedValue = ddlProperty.SelectedValue;
            ddlSourceTier.SelectedValue = ddlTier.SelectedValue;

            LoadProperties(ddlTargetProperty);
            BindTiers(ddlTargetTier);

            if (!string.IsNullOrEmpty(lstPitBucket.SelectedValue))
            {
                ddlSourceBucket.SelectedValue = lstPitBucket.SelectedValue;
                ddlSourceBucket_SelectedIndexChanged(null, null);
            }
            upCopyMatrix.Update();
        }
        #endregion

        #region Private Methods
        private void ResetData()
        {
            ResetPercentage();
            ddlAdtRangeName.SelectedValue = "0";
        }

        private void ResetPercentage()
        {
            txtSlotActual.Text = string.Empty;
            txtSlotTheo.Text = string.Empty;
            txtTableActual.Text = string.Empty;
            txtTableTheo.Text = string.Empty;
            txtOtherActual.Text = string.Empty;
            txtOtherTheo.Text = string.Empty;
        }
        private void ResetGrid()
        {
            AdtMatrix = null;
            BindCustomGrid(AdtMatrix);
        }

        private bool ValidateData()
        {
            long.TryParse(ddlProperty.SelectedValue, out long propertyId);
            long.TryParse(ddlAdtRangeName.SelectedValue, out long adtRangeId);
            if (propertyId == 0)
            {
                SetMessage(true, false, Localize("ValidProperty"));
                return false;
            }
            if (adtRangeId == 0)
            {
                SetMessage(true, false, Localize("ValidAdtRange"));
                return false;
            }
            if (IsRequired(txtSlotActual, Localize("SlotActual"))) return false;
            if (IsInvalidDecimal(txtSlotActual, Localize("SlotActual"))) return false;

            if (IsRequired(txtSlotTheo, Localize("SlotTheo"))) return false;
            if (IsInvalidDecimal(txtSlotTheo, Localize("SlotTheo"))) return false;

            if (IsRequired(txtTableActual, Localize("TableActual"))) return false;
            if (IsInvalidDecimal(txtTableActual, Localize("TableActual"))) return false;

            if (IsRequired(txtTableTheo, Localize("TableTheo"))) return false;
            if (IsInvalidDecimal(txtTableTheo, Localize("TableTheo"))) return false;

            return true;
        }

        private bool IsRequired(TextBox one, string message)
        {
            if (string.IsNullOrEmpty(one.Text))
            {
                SetMessage(true, false, $"{message} {Localize("IsRequired")}");
                return true;
            }
            else
            {
                return false;
            }
        }

        private bool IsInvalidDecimal(TextBox one, string message)
        {
            Decimal tmp;
            if (!Decimal.TryParse(one.Text, out tmp) || tmp < 0)
            {
                SetMessage(true, false, $"{message} {Localize("IsInvalid")}");
                return true;
            }
            else
            {
                return false;
            }
        }

        private void MapAdtRange()
        {
            SetMessage(false, false, string.Empty);
            int.TryParse(lstPitBucket.SelectedValue, out int bucketViewId);
            DcompBucketAdtRange adtRangeMapping = ApiHelper.RestApiAccess.GetPitBucketAdtMapping(bucketViewId);
            if (adtRangeMapping != null && adtRangeMapping.ADTRangeGroupID > 0)
            {
                var limits = ApiHelper.RestApiAccess.GetADTLimitsByID(adtRangeMapping.ADTRangeGroupID);
                limits = limits.OrderBy(x => x.ADTMin).ToList();
                var data = new List<long>();
                limits.ForEach(x => data.Add(x.ADTLevelID.Value));
                AdtLimits = data;

                ddlAdtRangeName.DataSource = limits;
                ddlAdtRangeName.DataTextField = "ADTLevelName";
                ddlAdtRangeName.DataValueField = "ADTLevelID";
                ddlAdtRangeName.DataBind();
            }
            else
            {
                SetMessage(true, false, Localize("AdtRangeBucketViewMappingMissing"));
            }
            ddlAdtRangeName.Items.Insert(0, new ListItem(Globalize("SelectOption"), "0"));
        }
        private void SearchPitBuckets()
        {
            try
            {
                var pitBucketViews = GetPitBucketViews();
                switch ((ActiveFilter)Enum.Parse(typeof(ActiveFilter), ddlStatus.SelectedItem.Text))
                {
                    case ActiveFilter.Active:
                        pitBucketViews = pitBucketViews.FindAll(x => x.IsActive);
                        break;
                    case ActiveFilter.Inactive:
                        pitBucketViews = pitBucketViews.FindAll(x => !x.IsActive);
                        break;
                    case ActiveFilter.All:
                        break;
                }
                pitBucketViews = pitBucketViews?.OrderBy(x => x.Name).ToList();
                lstPitBucket.DataSource = pitBucketViews;
                lstPitBucket.DataTextField = "DisplayName";
                lstPitBucket.DataValueField = "Id";
                lstPitBucket.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private void LoadProperties(DropDownList propertyDropdown)
        {
            try
            {
                var dsProperty = GetProperties();
                if (dsProperty != null && dsProperty.Tables.Count > 0)
                {
                    var dtProperty = dsProperty.Tables[0];
                    propertyDropdown.DataSource = dtProperty;
                    propertyDropdown.DataTextField = "PropertyName";
                    propertyDropdown.DataValueField = "PropertyID";
                    propertyDropdown.DataBind();
                    propertyDropdown.Items.Insert(0, new ListItem(Globalize("SelectOption"), "0"));
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private DataSet GetProperties()
        {
            if (Properties == null)
            {
                DataSet dsProperty = null;
                ConfigurationPropertyManager configurationPropertyManager = new ConfigurationPropertyManager();
                UserSessionManager objUserSessionManager = new UserSessionManager();
                DataSet filteredDataSet = new DataSet();
                try
                {
                    var adsgroup = Convert.ToString(Session["ADGroupList"]);
                    var logInProperties = Convert.ToString(Session["LoginProperties"]);
                    var globalPrivilege = objUserSessionManager.ADGroupValidateGlobal(adsgroup);
                    dsProperty = configurationPropertyManager.getConfigurationPropertyWithCasinoCode(null, true);

                    if (dsProperty != null && dsProperty.Tables.Count > 0 && globalPrivilege)
                    {
                        var filteredData = dsProperty.Tables[0].AsEnumerable().Where(r => r.Field<bool?>("Active") == true && r.Field<bool?>("DiscComp") == true);
                        if (filteredData != null && filteredData.Count() > 0)
                        {
                            filteredData = filteredData.OrderBy(r => r.Field<string>("PropertyName"));
                            filteredDataSet.Tables.Add(filteredData.CopyToDataTable());
                        }
                    }
                    else if (dsProperty != null && dsProperty.Tables.Count > 0)
                    {
                        var filterProperty = logInProperties.Split(',').Where(s => !string.IsNullOrEmpty(s.Trim())).Select(s => s.Trim()).ToArray();
                        var filteredData = dsProperty.Tables[0].AsEnumerable()
                            .Where
                            (r => r.Field<bool>("Active") &&
                            r.Field<bool>("DiscComp") &&
                            filterProperty.Any(f => f == r.Field<long>("PropertyID").ToString()));

                        if (filteredData != null && filteredData.Count() > 0)
                        {
                            filteredData = filteredData.OrderBy(r => r.Field<string>("PropertyName"));
                            filteredDataSet.Tables.Add(filteredData.CopyToDataTable());
                        }
                    }
                    Properties = filteredDataSet;
                }
                catch (Exception ex)
                {
                    ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                }
            }

            return Properties;
        }

        private List<BucketViewInfo> GetPitBucketViews()
        {
            try
            {
                if (DcompBucketViews != null && DcompBucketViews.Any())
                {
                    return DcompBucketViews;
                }
                else
                {
                    List<BucketInfo> bucketsList = BucketApiHandler.ApiAccess.GetAllExtendedBuckets().FindAll(x => x.IsPointInTime);
                    bucketsList?.ToList().ForEach(x =>
                    {
                        if ((x.EarningEndDateTime != null || x.EarningEndDateTime != DateTime.MinValue)
                        && (x.RedeemEndDateTime != null || x.RedeemEndDateTime != DateTime.MinValue)
                        && x.EarningEndDateTime < WebAppPageHelper.GetPropertyDateTime(Convert.ToInt64(Session["DefaultProp"]))
                        && x.RedeemEndDateTime < WebAppPageHelper.GetPropertyDateTime(Convert.ToInt64(Session["DefaultProp"])))
                        {
                            bucketsList.Remove(x);
                        }
                    });
                    List<BucketViewInfo> extendedBucketViewList = BucketApiHandler.ApiAccess.GetAllBucketViews();
                    List<BucketViewInfo> list = new List<BucketViewInfo>();

                    extendedBucketViewList.ForEach(item =>
                    {
                        if (bucketsList.Exists(x => x.BucketViewInfos?.Any(y => y.BucketViewId == item.Id) == true) && item.IsDefaultBucketView)
                        {
                            list.Add(item);
                        }
                    });
                    DcompBucketViews = list = list?.OrderBy(x => x.Name).ToList();
                    return list;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                return new List<BucketViewInfo>();
            }
        }

        /// <summary>
        /// Hide/Show appropriate messages on UI
        /// </summary>
        /// <param name="error"></param>
        /// <param name="success"></param>
        /// <param name="message"></param>
        private void SetMessage(bool error, bool success, string message)
        {
            errormessage.Visible = error;
            successmessage.Visible = success;
            lblSuccessMessage.Text = success ? message : string.Empty;
            lblErrorMessage.Text = error ? message : string.Empty;
        }

        private List<DcompBucketMatrixConfiguration> OrderMatrix(List<DcompBucketMatrixConfiguration> limits)
        {
            return limits?.Any() == true ? limits.OrderBy(d => AdtLimits.IndexOf(d.ADTLevelID)).ToList() : new List<DcompBucketMatrixConfiguration>();
        }
        private void BindCustomGrid(List<DcompBucketMatrixConfiguration> limits)
        {
            try
            {
                var updatedMatrix = from limit in limits
                                    select new
                                    {
                                        limit.ADTLevelID,
                                        limit.ADTLevelName,
                                        limit.SlotActPCT,
                                        limit.SlotTheoPCT,
                                        limit.TableActPCT,
                                        limit.TableTheoPCT,
                                        limit.OtherActPCT,
                                        limit.OtherTheoPCT
                                    };

                var data = ConversionHelper.ToDataTable(updatedMatrix.ToList());
                ucAdtMatrixGrid.DataSource = data;
                ucAdtMatrixGrid.DataKeyNames = new string[] { "ADTLevelID" };
                ucAdtMatrixGrid.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private void BindTiers(DropDownList tierDropDown)
        {
            try
            {
                tierDropDown.DataSource = GetTiers();
                tierDropDown.DataTextField = "TierName";
                tierDropDown.DataValueField = "TierID";
                tierDropDown.DataBind();
                tierDropDown.Items.Insert(0, new ListItem(Globalize("SelectOption"), "0"));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private DataSet GetTiers()
        {
            if (Tiers == null)
            {
                try
                {
                    TierConfigManager tierManager = new TierConfigManager();
                    Tiers = tierManager.GetTierConfigSliceDetals(); ;
                }
                catch (Exception ex)
                {
                    ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                }
            }
            return Tiers;
        }

        private List<DcompBucketAdtRange> GetDcompAdtMappings()
        {
            try
            {
                if (DcompAdtMapping != null && DcompAdtMapping.Any())
                {
                    return DcompAdtMapping;
                }
                else
                {
                    DcompAdtMapping = ApiHelper.RestApiAccess.GetAllDcompAdtMappings();
                    return DcompAdtMapping;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                return new List<DcompBucketAdtRange>();
            }
        }

        private void SetPopUpMessage(bool error, bool success, string message)
        {
            dvError.Visible = error;
            dvSuccess.Visible = success;
            lblSuccess.Text = success ? message : string.Empty;
            lblError.Text = error ? message : string.Empty;
        }
        #endregion

        protected void ddlSourceBucket_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                //Update Target Bucket based on the Source Bucket.
                int.TryParse(ddlSourceBucket.SelectedValue, out int bucketViewId);
                if (bucketViewId > 0)
                {
                    var sourceBuckets = GetPitBucketViews();
                    var dcompAdtMapping = GetDcompAdtMappings();

                    var adtRangeGroup = dcompAdtMapping?.FirstOrDefault(x => x.BucketViewID == bucketViewId)?.ADTRangeGroupID;
                    var filteredBuckets = adtRangeGroup != null ? dcompAdtMapping?.Where(x => x.ADTRangeGroupID == adtRangeGroup)?.ToList() : new List<DcompBucketAdtRange>();
                    var targetBuckets = sourceBuckets.Where(x => filteredBuckets?.Any(y => x.Id == y.BucketViewID) == true).ToList();

                    if (targetBuckets?.Any() == true)
                    {
                        ddlTargetBucket.DataSource = targetBuckets;
                        ddlTargetBucket.DataTextField = "Name";
                        ddlTargetBucket.DataValueField = "Id";
                        ddlTargetBucket.DataBind();
                        ddlTargetBucket.Items.Insert(0, new ListItem(Globalize("SelectOption"), "0"));
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        protected void btnUpdateTarget_Click(object sender, EventArgs e)
        {
            int.TryParse(ddlSourceBucket.SelectedValue, out int sourceBucketViewId);
            int.TryParse(ddlTargetBucket.SelectedValue, out int targetBucketViewId);
            int.TryParse(ddlSourceProperty.SelectedValue, out int sourcePropertyId);
            int.TryParse(ddlTargetProperty.SelectedValue, out int taretPropertyId);
            int.TryParse(ddlSourceTier.SelectedValue, out int sourceTierId);
            int.TryParse(ddlTargetTier.SelectedValue, out int targetTierId);
            try
            {
                if (sourceBucketViewId <= 0)
                {
                    SetPopUpMessage(true, false, Localize("ValidSourceBucket"));
                }
                else if (targetBucketViewId <= 0)
                {
                    SetPopUpMessage(true, false, Localize("ValidTargetBucket"));
                }
                else if (sourcePropertyId <= 0)
                {
                    SetPopUpMessage(true, false, Localize("ValidSourceProperty"));
                }
                else if (taretPropertyId <= 0)
                {
                    SetPopUpMessage(true, false, Localize("ValidTargetProperty"));
                }
                else if (sourceBucketViewId == targetBucketViewId && sourcePropertyId == taretPropertyId && sourceTierId == targetTierId)
                {
                    SetPopUpMessage(true, false, Localize("ValidInput"));
                }
                else
                {
                    //Copy Matrix if Source Bucket has appropriate matrix associated with it.
                    var matrixData = ApiHelper.RestApiAccess.GetPitBucketAdtMatrix(sourceBucketViewId, sourcePropertyId, sourceTierId);
                    if (matrixData?.Any() == true)
                    {
                        DcompBucketConfigurations pitConfigurations = new DcompBucketConfigurations()
                        {
                            BucketViewID = targetBucketViewId,
                            PropertyID = taretPropertyId,
                            DcompBucketMatrix = matrixData.ToList(),
                            UserId = (int)BucketApiHandler.SessionUserId,
                            CreatedBy = sessionInfo.LoginName,
                            CreatedDate = DateTime.Now,
                            TierID = targetTierId == 0 ? (long?)null : targetTierId
                        };
                        (bool isSuccess, string message) = ApiHelper.RestApiAccess.AddOrUpdatePitBucketAdtMatrix(pitConfigurations);
                        if (isSuccess)
                        {
                            SetPopUpMessage(false, true, Localize("CopyMessage"));
                            ddlTier_SelectedIndexChanged(null, null);
                        }
                        else
                        {
                            SetPopUpMessage(true, false, message);
                        }
                    }
                    else
                    {
                        SetPopUpMessage(true, false, Localize("InvalidMatrix"));
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                SetPopUpMessage(true, false, ex.Message);
            }
        }
    }
}
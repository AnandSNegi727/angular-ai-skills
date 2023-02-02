using BUSINESS.Manager;
using Entity;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using Infragistics.Web.UI.GridControls;
using Infragistics.Web.UI.LayoutControls;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using ATI.Loyalty.Common.Shared;

namespace ATI.Loyalty.WebApp
{
    public partial class ExclusionPlans : System.Web.UI.Page
    {
        #region Variables, Properties & Objects
        private GroupPermissionInfo objGroupPermission;
        private SessionInfo objSessionInfo;
        private ExclusionPlanManager objExcludedManager = new ExclusionPlanManager();
        private DataSet GridDataDetail
        {
            get
            {
                return (ViewState["GridDataDetail"] != null) ? (DataSet)ViewState["GridDataDetail"] : null;
            }
            set
            {
                ViewState["GridDataDetail"] = value;
            }
        }

        private enum ActiveFilter
        {
            Active,
            Inactive,
            All
        }
        #endregion

        #region Constants
        private const string EXCLUSION_ASSIGNED_ERROR = "Patrons are assigned to this Exclusion Plan so it can not marked as inactive.";
        #endregion

        #region Page Load
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserSessionData"] == null)
                Response.Redirect("Login.aspx");

            if (Session["GROUPPERMISSIONS"] != null)
                objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
            if (Session["UserSessionData"] != null)
                objSessionInfo = (SessionInfo)Session["UserSessionData"];

            if (!Page.IsPostBack)
            {
                btnActive_Click(null, null);
                BindTimeFrame();
                btnAddExclusionPlans.Visible = objGroupPermission.EXCLUSIONPLANCREATE;
            }
        }
        #endregion

        #region Grid Actions
        private void BindPlans(ExclusionPlansDetail objEntity)
        {
            try
            {
                List<ExclusionPlan> dsExclusionPlan = new List<ExclusionPlan>();
                dsExclusionPlan = objExcludedManager.GetExclusionPlanDetails(objEntity.Active);
                wdgExclusionPlan.ClearDataSource();
                wdgExclusionPlan.DataSource = dsExclusionPlan;
                wdgExclusionPlan.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindActivePlans", "ExclusionPlans", ex.Message);
            }
        }

        private void BindPropertyDetails()
        {
            try
            {
                ExclusionPlan objExclusionPlanEntity = new ExclusionPlan();
                objExclusionPlanEntity.propertyDetail = new List<PropertyDetails>();
                DataSet dsPropertyDetails = new DataSet();
                if (!string.IsNullOrEmpty(hdnPlanID.Value))
                {
                    dsPropertyDetails = objExcludedManager.GetPropertyDetails(Convert.ToInt64(hdnPlanID.Value));
                    if (dsPropertyDetails.Tables[0].Rows.Count > 0)
                    {
                        txtExclusionPlanName.Text = Convert.ToString(dsPropertyDetails.Tables[0].Rows[0]["ExclusionPlanName"]);
                        txtValue.Text = Convert.ToString(dsPropertyDetails.Tables[0].Rows[0]["TimePeriodValue"]);
                        ddlTimeframe.SelectedValue = Convert.ToString(dsPropertyDetails.Tables[0].Rows[0]["TimePeriodID"]);
                        chkGroupActive.Checked = Convert.ToBoolean(dsPropertyDetails.Tables[0].Rows[0]["Active"]);
                        hdnExclusionNewPlanId.Value = Convert.ToString(dsPropertyDetails.Tables[0].Rows[0]["ID"]);
                        if (chkGroupActive.Checked == true && objGroupPermission.EXCLUSIONPLANDELETE == false)
                        {
                            chkGroupActive.Enabled = false;
                        }
                        else
                        {
                            chkGroupActive.Enabled = true;
                        }
                    }
                    if (dsPropertyDetails.Tables[1] != null && dsPropertyDetails.Tables[1].Rows.Count > 0)
                    {
                        ViewState["GridData"] = dsPropertyDetails;
                        hdnExclusionNewPlanId.Value = Convert.ToString(dsPropertyDetails.Tables[1].Rows[0]["ExclusionPlanID"]);
                        gvPropertyDetails.DataSource = dsPropertyDetails.Tables[1];
                        gvPropertyDetails.DataBind();

                        int i = 0;
                        foreach (GridViewRow gvr in gvPropertyDetails.Rows)
                        {
                            ImageButton btnsave = gvr.FindControl("btnSaveProperty") as ImageButton;
                            btnsave.ImageUrl = "~/Images/buttonEdit.png";
                            btnsave.ToolTip = "Update Property";

                            DropDownList row = gvr.FindControl("ddlPropertyName") as DropDownList;
                            DropDownList code = gvr.FindControl("ddlCode") as DropDownList;

                            string propertyID = dsPropertyDetails.Tables[1].Rows[i]["PropertyID"].ToString();
                            string statusCodeId = dsPropertyDetails.Tables[1].Rows[i]["StatusCodeId"].ToString();
                            string daPPlanId = dsPropertyDetails.Tables[1].Rows[i]["DapPlanID"].ToString();

                            PropertyDetails Plist = new PropertyDetails();
                            Plist.PropertyCode = Convert.ToInt64(propertyID);
                            Plist.StatusCode = Convert.ToInt64(statusCodeId);
                            Plist.IsSave = true;
                            Plist.DapPlanId = Convert.ToInt64(daPPlanId);
                            objExclusionPlanEntity.propertyDetail.Add(Plist);
                            ViewState["ExclusionPlan"] = objExclusionPlanEntity;

                            row.SelectedValue = propertyID;
                            row.Enabled = false;

                            var ds1 = objExcludedManager.GetStatusCodeByProperty(Convert.ToInt64(propertyID));
                            if (ds1 != null && ds1.Tables.Count > 0)
                            {
                                code.DataSource = ds1;
                                code.DataValueField = "StatusCodeId";
                                code.DataTextField = "StatusCode";
                                code.DataBind();
                                code.Items.Insert(0, new ListItem("--Select--", "0"));
                            }

                            code.SelectedValue = statusCodeId;
                            code.Enabled = false;
                            i++;
                        }
                    }
                    else
                    {
                        gvPropertyDetails.DataSource = new string[] { };
                        gvPropertyDetails.DataBind();
                    }
                }
                else
                {
                    gvPropertyDetails.DataSource = new string[] { };
                    gvPropertyDetails.DataBind();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindPropertyDetails", "ExclusionPlans", ex.Message);
            }
        }

        #region Filter Criteria
        protected void btnActive_Click(object sender, EventArgs e)
        {
            try
            {
                hidActiveFilter.Value = ActiveFilter.Active.ToString();
                ApplyListBoxFilter();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnActive_Click", "ManageGroups", ex.Message);
            }
        }

        protected void btnInactive_Click(object sender, EventArgs e)
        {
            try
            {
                hidActiveFilter.Value = ActiveFilter.Inactive.ToString();
                ApplyListBoxFilter();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnInactive_Click", "ManageGroups", ex.Message);
            }
        }

        protected void btnAll_Click(object sender, EventArgs e)
        {
            try
            {
                hidActiveFilter.Value = ActiveFilter.All.ToString();
                ApplyListBoxFilter();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnAll_Click", "ManageGroups", ex.Message);
            }
        }

        protected void btnApplyFilter_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                ApplyListBoxFilter();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnApplyFilter_Click", "ManageGroups", ex.Message);
            }
        }

        private void ApplyListBoxFilter()
        {
            try
            {
                var objEntity = new ExclusionPlansDetail();
                if (hidActiveFilter.Value == ActiveFilter.Active.ToString())
                {
                    objEntity.Active = true;
                    btnActive.CssClass = "LINKON1";
                    btnInactive.CssClass = btnAll.CssClass = "LINKOFF";
                }
                else if (hidActiveFilter.Value == ActiveFilter.Inactive.ToString())
                {
                    objEntity.Active = false;
                    btnInactive.CssClass = "LINKON1";
                    btnActive.CssClass = btnAll.CssClass = "LINKOFF";
                }
                else if (hidActiveFilter.Value == ActiveFilter.All.ToString())
                {
                    objEntity.Active = null;
                    btnAll.CssClass = "LINKON1";
                    btnInactive.CssClass = btnActive.CssClass = "LINKOFF";
                }
                BindPlans(objEntity);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ApplyListBoxFilter", "ExclusionPlans", ex.Message);
            }
        }
        protected void wdgExclusionPlan_DataFiltering(object sender, FilteringEventArgs e)
        {
            ApplyListBoxFilter();
        }
        protected void wdgExclusionPlan_InitializeRow(object sender, Infragistics.Web.UI.GridControls.RowEventArgs e)
        {
            if (e.Row.Items != null)
            {
                ImageButton del = e.Row.Items[5].FindControl("imgbtnDelete") as ImageButton;
                del.Enabled = objGroupPermission.EXCLUSIONPLANDELETE;
                ImageButton edit = e.Row.Items[5].FindControl("btnEditExclusionPlan") as ImageButton;
                edit.Enabled = objGroupPermission.EXCLUSIONPLANUPDATE;
            }

        }
        #endregion

        #region Delete Exclusion Plan        
        /// <summary>
        /// Handles the Click event of the imgbtnDelete control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ImageClickEventArgs"/> instance containing the event data.</param>
        protected void imgbtnDelete_Click(object sender, ImageClickEventArgs e)
        {
            GridRecordItem item = ((Infragistics.Web.UI.TemplateContainer)(((System.Web.UI.Control)(sender)).Parent)).Item as GridRecordItem;
            Infragistics.Web.UI.GridControls.GridRecord gridRecord = (GridRecord)item.Row;
            var hdnval = gridRecord.DataKey[0];
            hdnPlanID.Value = Convert.ToString(hdnval);

            if (hidActiveFilter.Value == "Inactive")
            {
                lblconfirmText.Text = "This Exclusion Plan is already inactive.";
                btnNo.Visible = true;
                btnNo.Text = "Cancel";
                btnConfirm.Visible = false;
                wdgConfiramationPopup.WindowState = DialogWindowState.Normal;
            }
            else
            {
                IsPatronsAssignedInExclusionPlan();
            }
        }

        protected void btnNo_Click(object sender, EventArgs e)
        {
            wdgConfiramationPopup.WindowState = DialogWindowState.Hidden;
        }

        /// <summary>
        /// Determines whether [is patrons assigned].
        /// </summary>
        protected void IsPatronsAssignedInExclusionPlan()
        {
            long Result = objExcludedManager.IsPatronsAssignedInExclusionPlan(GetEncryptionValue(hdnPlanID.Value));

            if (Result == 1)
            {
                lblconfirmText.Text = "Are you sure, do you want to mark this Exclusion Plan as inactive.";
                btnNo.Visible = true;
                btnNo.Text = "Cancel";
                btnConfirm.Visible = true;
                btnConfirm.Text = "Ok";
                wdgConfiramationPopup.WindowState = DialogWindowState.Normal;             
            }
            else
            {
                lblconfirmText.Text = "Patrons are assigned to this Exclusion Plan so it can not marked as inactive.";
                btnNo.Visible = true;
                btnNo.Text = "Ok";
                btnConfirm.Visible = false;
                wdgConfiramationPopup.WindowState = DialogWindowState.Normal;
            }
        }
        /// <summary>
        /// Handles the Click event of the btnConfirm control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnConfirm_Click(object sender, EventArgs e)
        {
            long Result = objExcludedManager.DeleteExclusionPlan(Convert.ToInt64(hdnPlanID.Value));

            if (Result > 0)
            {
                hidActiveFilter.Value = ActiveFilter.Active.ToString();
                ApplyListBoxFilter();
                hdnPlanID.Value = "";
                wdgConfiramationPopup.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
            }
            else
            {
                lblconfirmText.Text = "There is some problem in marking inactive this Exclusion Plan so please contact your administrator.";
                btnNo.Visible = true;
                btnNo.Text = "Ok";
                btnConfirm.Visible = false;
                wdgConfiramationPopup.WindowState = DialogWindowState.Normal;
            }
        }

        #endregion

            #region Drag and Drop
        protected void btnDD_Click(object sender, EventArgs e)
        {
            objExcludedManager.UpdateExclusionSortOrder(Convert.ToInt64(hidTargetID.Value), Convert.ToInt64(this.hidSourceID.Value), true);
            ApplyListBoxFilter();
        }
        #endregion

        #region Add/Edit Button Event
        protected void btnAddExclusionPlans_Click(object sender, ImageClickEventArgs e)
        {
            pnlExcludedGrid.Visible = false;
            pnlAddExcludedPlans.Visible = true;
            chkGroupActive.Checked = true;
            txtExclusionPlanName.Text = string.Empty;
            txtValue.Text = string.Empty;
            ddlTimeframe.SelectedIndex = 0;
            dvExclusionPlanEdit.InnerHtml = string.Format("<span><a href='ExclusionPlans.aspx?Child=1000206' style='color:White'>Exclusion Plans</a></span> - <span>New Exclusion</span>");
            foreach (GridViewRow gvr in gvPropertyDetails.Rows)
            {
                DropDownList row = gvr.FindControl("ddlPropertyName") as DropDownList;
                row.Enabled = false;
                DropDownList code = gvr.FindControl("ddlCode") as DropDownList;
                code.Enabled = false;
                ImageButton btnsave = gvr.FindControl("btnSaveProperty") as ImageButton;
                btnsave.Enabled = false;
                ImageButton btndel = gvr.FindControl("btnDeleteProperty") as ImageButton;
                btndel.Enabled = false;
            }
            hdnPlanID.Value = string.Empty;
            lblMessage.Text = string.Empty;
            lblPriority.Text = "Priority: Not Prioritized";
            ViewState["ExclusionPlan"] = "";
            BindPropertyDetails();
        }
        protected void btnEditExclusionPlan_Click(object sender, ImageClickEventArgs e)
        {
            pnlExcludedGrid.Visible = false;
            pnlAddExcludedPlans.Visible = true;
            GridRecordItem item = ((Infragistics.Web.UI.TemplateContainer)(((System.Web.UI.Control)(sender)).Parent)).Item as GridRecordItem;
            Infragistics.Web.UI.GridControls.GridRecord gridRecord = (GridRecord)item.Row;
            hdnPlanID.Value = Convert.ToString(gridRecord.Items.FindItemByKey("ExclusionPlanId").Text);
            var PlanName = Convert.ToString(gridRecord.Items.FindItemByKey("ExclusionPlanName").Text);
            dvExclusionPlanEdit.InnerHtml = string.Format("<span><a href='ExclusionPlans.aspx?Child=1000206' style='color:White'>Exclusion Plans</a></span> >> <span><span><label class='breadcrumb'>{0}</a></span>", PlanName);
            BindPropertyDetails();
            // lblPriority.Text = "Priority: " + Convert.ToString(gridRecord.Items.FindItemByKey("SortOrder").Text);
            HiddenField hdnSortOrder = gridRecord.Items[4].FindControl("hdnSortOrder") as HiddenField;
            lblPriority.Text = "Priority: " + hdnSortOrder.Value;
        }
        #endregion

        #endregion

        #region Add/Edit Exclusion Plans

        #region Property Grid
        protected void gvPropertyDetails_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                DropDownList cmbType = (DropDownList)e.Row.FindControl("ddlPropertyName");
                DropDownList cmbType1 = (DropDownList)e.Row.FindControl("ddlCode");
                if (cmbType != null && cmbType1 != null)
                {
                    cmbType.Items.Insert(0, new ListItem("--Select--", "0"));
                    cmbType1.Items.Insert(0, new ListItem("--Select--", "0"));
                }
                var ds = objExcludedManager.GetConfigurationProperty();
                if (cmbType != null && ds != null && ds.Tables.Count > 0)
                {
                    cmbType.DataSource = ds;
                    cmbType.DataValueField = "PropertyID";
                    cmbType.DataTextField = "PropertyName";
                    cmbType.DataBind();
                    cmbType.Items.Insert(0, new ListItem("--Select--", "0"));
                }
            }
        }
        protected void ddlPropertyName_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblMessage.Text = string.Empty;
            DropDownList ddlProp = (DropDownList)sender;
            GridViewRow row = (GridViewRow)ddlProp.NamingContainer;
            if (row != null)
            {
                DropDownList ddlCodes = (DropDownList)row.FindControl("ddlCode");
                var ds1 = objExcludedManager.GetStatusCodeByProperty(Convert.ToInt64(ddlProp.SelectedValue));
                if (ds1 != null && ds1.Tables.Count > 0)
                {
                    ddlCodes.DataSource = ds1;
                    ddlCodes.DataValueField = "StatusCodeId";
                    ddlCodes.DataTextField = "StatusCode";
                    ddlCodes.DataBind();
                    ddlCodes.Items.Insert(0, new ListItem("--Select--", "0"));
                }

                foreach (GridViewRow gvr in gvPropertyDetails.Rows)
                {
                    DropDownList PropertyID = gvr.FindControl("ddlPropertyName") as DropDownList;
                    DropDownList CodeID = gvr.FindControl("ddlCode") as DropDownList;

                    if (PropertyID.SelectedValue != "0" && CodeID.SelectedValue != "0")
                    {
                        PropertyID.Enabled = false;
                        CodeID.Enabled = false;
                    }
                }
            }
            // ScriptManager.RegisterStartupScript(this, GetType(), "SuccessMessage", "EnableGridControl();", true);
        }

        #endregion

        #region TimeFrame
        public void BindTimeFrame()
        {
            var ds = objExcludedManager.GetTimePeriod();

            if (ds != null && ds.Tables.Count > 0)
            {
                ddlTimeframe.DataSource = ds;
                ddlTimeframe.DataValueField = "TimePeriodID";
                ddlTimeframe.DataTextField = "TimePeriodName";

                ddlTimeframe.DataBind();
                ddlTimeframe.Items.Remove(ddlTimeframe.Items.FindByText("Quarters"));
                ddlTimeframe.Items.Remove(ddlTimeframe.Items.FindByText("Lifetime"));
                ddlTimeframe.Items.Insert(0, new ListItem("--Select--", "0"));
            }
        }
        #endregion
       
        #region Save/Update Exclusion Plan
        /// <summary>
        /// Handles the Click event of the btnSave control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnSave_Click(object sender, EventArgs e)
        {
            long isExclusionPlanAssigned = objExcludedManager.IsPatronsAssignedInExclusionPlan(GetEncryptionValue(hdnPlanID.Value));
            lblMessage.Text = string.Empty;
            ExclusionPlan objExclusionPlanEntity = new ExclusionPlan();
            int iTotalRecords = gvPropertyDetails.Rows.Count;


            if (Convert.ToString(ViewState["ExclusionPlan"]) != "")
                objExclusionPlanEntity = (ExclusionPlan)ViewState["ExclusionPlan"];

            if (string.IsNullOrEmpty(txtExclusionPlanName.Text))
            {
                lblMessage.Text = "Exclusion Plan Name is required.";
                return;
            }
            if (string.IsNullOrEmpty(txtValue.Text))
            {
                lblMessage.Text = "Value is required.";
                return;
            }
            if (ddlTimeframe.SelectedValue == "0")
            {
                lblMessage.Text = "Timeframe is required.";
                return;
            }
            if (iTotalRecords == 0)
            {
                lblMessage.Text = "Please add atleast one property.";
                return;
            }            
            else
            {
                foreach (GridViewRow gvr in gvPropertyDetails.Rows)
                {
                    DropDownList PropCode = gvr.FindControl("ddlPropertyName") as DropDownList;
                    DropDownList Code = gvr.FindControl("ddlCode") as DropDownList;
                    if (PropCode.SelectedIndex == 0)
                    {
                        lblMessage.Text = "Please select a property.";
                        return;
                    }
                    if (Code.SelectedIndex == 0)
                    {
                        lblMessage.Text = "Please select a code for the selected property.";
                        return;
                    }
                }
            }

            foreach (GridViewRow gvr in gvPropertyDetails.Rows)
            {
                ImageButton image = (ImageButton)gvr.FindControl("btnSaveProperty");
                if (image.ImageUrl == "~/Images/savenew-icon.jpg")
                    lblMessage.Text = "Please save first, Property in Property grid.";
            }

            if (string.IsNullOrEmpty(lblMessage.Text))
            {
                objExclusionPlanEntity.ExclusionPlanName = txtExclusionPlanName.Text.Trim();
                objExclusionPlanEntity.Active = chkGroupActive.Checked;
                if (!string.IsNullOrEmpty(txtValue.Text.Trim()))
                    objExclusionPlanEntity.Value = Convert.ToInt64(txtValue.Text);
                objExclusionPlanEntity.Timeframe = ddlTimeframe.SelectedValue;
                objExclusionPlanEntity.CreatedBy = Convert.ToString(objSessionInfo.LoginName);
                objExclusionPlanEntity.UpdatedBy = Convert.ToString(objSessionInfo.LoginName);
                objExclusionPlanEntity.CreatedPropertyID = Convert.ToInt64(Session["DefaultProp"]);

                if (string.IsNullOrEmpty(hdnPlanID.Value))
                {

                    if (objExclusionPlanEntity.propertyDetail != null && objExclusionPlanEntity.propertyDetail.Count > 0)
                    {
                        objExclusionPlanEntity.propertyDetail = new List<PropertyDetails>();
                        foreach (GridViewRow gvr in gvPropertyDetails.Rows)
                        {
                            DropDownList PropCode = gvr.FindControl("ddlPropertyName") as DropDownList;
                            DropDownList Code = gvr.FindControl("ddlCode") as DropDownList;
                            HiddenField DapPlanID = gvr.FindControl("hdnDapPlanID") as HiddenField;
                            ImageButton image = (ImageButton)gvr.FindControl("btnSaveProperty");

                            if (image.ImageUrl == "~/Images/savenew-icon.jpg")
                            {
                                image.ToolTip = "Save Property";
                                lblMessage.Text = "Please save first, Property in Property grid.";
                                return;
                            }

                            if (image.ImageUrl == "~/Images/buttonEdit.png")
                            {
                                image.ToolTip = "Update Property";
                                PropertyDetails Plist = new PropertyDetails();
                                Plist.PropertyCode = Convert.ToInt64(PropCode.SelectedValue);
                                Plist.StatusCode = Convert.ToInt64(Code.SelectedValue);
                                Plist.IsSave = true;

                                if (DapPlanID.Value != "")
                                    Plist.DapPlanId = Convert.ToInt64(DapPlanID.Value);
                                else
                                    Plist.DapPlanId = 0;

                                objExclusionPlanEntity.propertyDetail.Add(Plist);
                            }
                        }

                        var duplicates = objExclusionPlanEntity.propertyDetail.GroupBy(i => i.PropertyCode).Where(g => g.Count() > 1).Select(g => g.Key);
                        if(duplicates != null && duplicates.Any())
                        {
                            lblMessage.Text = "Property name cannot duplicate.";
                            return;
                        }
                        
                        long result = objExcludedManager.AddUpdateExclusionPlan(objExclusionPlanEntity);
                        if (result > 0)
                        {
                            foreach (var item in objExclusionPlanEntity.propertyDetail)
                            {
                                long ExclusionPlanID = result;
                                long PropertyID = item.PropertyCode;
                                long StatusCodeId = item.StatusCode;
                                bool IsSave = item.IsSave;
                                long dapID = item.DapPlanId;

                                long Propresult = objExcludedManager.AddUpdateExclusionProperty(ExclusionPlanID, PropertyID, StatusCodeId, dapID, IsSave, GetEncryptionValue(Convert.ToString(PropertyID)), GetEncryptionValue(Convert.ToString(ExclusionPlanID)));
                                if (Propresult > 0)
                                {
                                    lblMessage.Text = "";
                                    ScriptManager.RegisterStartupScript(this, GetType(), "SuccessMessage", "SuccessMessage('Exclusion Plan saved successfully',1);", true);
                                }
                            }
                        }
                        else
                        {
                            lblMessage.Text = "";
                            ScriptManager.RegisterStartupScript(this, GetType(), "SuccessMessage", "SuccessMessage('Exclusion Plan already exist with this name',1);", true);
                        }
                    }
                    ScriptManager.RegisterStartupScript(this, GetType(), "SuccessMessage", "SuccessMessage('Exclusion Plan has been successfully inserted.',1);", true);
                }
                else if (!chkGroupActive.Checked && !string.IsNullOrEmpty(hdnPlanID.Value) && isExclusionPlanAssigned!=1)
                {
                    lblMessage.Text = EXCLUSION_ASSIGNED_ERROR;
                    return;
                }
                else
                {
                    objExclusionPlanEntity.ExclusionPlanId = Convert.ToInt64(hdnPlanID.Value);

                    if (objExclusionPlanEntity.propertyDetail != null && objExclusionPlanEntity.propertyDetail.Count > 0)
                    {
                        objExclusionPlanEntity.propertyDetail = new List<PropertyDetails>();
                        foreach (GridViewRow gvr in gvPropertyDetails.Rows)
                        {
                            DropDownList PropCode = gvr.FindControl("ddlPropertyName") as DropDownList;
                            DropDownList Code = gvr.FindControl("ddlCode") as DropDownList;
                            HiddenField DapPlanID = gvr.FindControl("hdnDapPlanID") as HiddenField;
                            ImageButton image = (ImageButton)gvr.FindControl("btnSaveProperty");

                            if (image.ImageUrl == "~/Images/savenew-icon.jpg")
                            {
                                image.ToolTip = "Save Property";
                                lblMessage.Text = "Please save first Property in Property grid.";
                                return;
                            }

                            if (image.ImageUrl == "~/Images/buttonEdit.png")
                            {
                                image.ToolTip = "Update Property";
                                PropertyDetails Plist = new PropertyDetails();
                                Plist.PropertyCode = Convert.ToInt64(PropCode.SelectedValue);
                                Plist.StatusCode = Convert.ToInt64(Code.SelectedValue);
                                Plist.IsSave = true;

                                if (DapPlanID.Value != "")
                                    Plist.DapPlanId = Convert.ToInt64(DapPlanID.Value);
                                else
                                    Plist.DapPlanId = 0;

                                objExclusionPlanEntity.propertyDetail.Add(Plist);
                            }
                        }

                        var duplicates = objExclusionPlanEntity.propertyDetail.GroupBy(i => i.PropertyCode).Where(g => g.Count() > 1).Select(g => g.Key);
                        if(duplicates!= null && duplicates.Any())
                        {
                            lblMessage.Text = "Property name cannot duplicate.";
                            return;
                        }
                        
                        long result = objExcludedManager.AddUpdateExclusionPlan(objExclusionPlanEntity);
                        if (result > 0)
                        {

                            foreach (var item in objExclusionPlanEntity.propertyDetail)
                            {
                                long ExclusionPlanID = result;
                                long PropertyID = item.PropertyCode;
                                long StatusCodeId = item.StatusCode;
                                bool IsSave = item.IsSave;
                                long dapID = item.DapPlanId;

                                long Propresult = objExcludedManager.AddUpdateExclusionProperty(ExclusionPlanID, PropertyID, StatusCodeId, dapID, IsSave, GetEncryptionValue(Convert.ToString(PropertyID)), GetEncryptionValue(Convert.ToString(ExclusionPlanID)));
                                if (Propresult > 0)
                                {
                                    lblMessage.Text = "";
                                    ScriptManager.RegisterStartupScript(this, GetType(), "SuccessMessage", "SuccessMessage('Exclusion Plan updated successfully',1);", true);
                                }
                            }
                        }
                    }
                    ScriptManager.RegisterStartupScript(this, GetType(), "SuccessMessage", "SuccessMessage('Exclusion Plan has been successfully inserted.',1);", true);
                }
                ViewState["ExclusionPlan"] = "";
            }
        }
        #endregion

        /// <summary>
        /// Handles the Click event of the btnClose control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnClose_Click(object sender, EventArgs e)
        {
            try
            {
                if (hdnRedirectionEnabled.Value == "1")
                {
                    pnlAddExcludedPlans.Visible = false;
                    pnlExcludedGrid.Visible = true;
                    hidActiveFilter.Value = ActiveFilter.Active.ToString();
                    ApplyListBoxFilter();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnClose_Click", "AddExclusionPlan", ex.Message);
            }
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("ExclusionPlans.aspx?Child=1000206");
        }

        protected void btnAddProperty_Click(object sender, ImageClickEventArgs e)
        {
            AddPropertyToGrid();
        }

        private void AddPropertyToGrid()
        {
            DataTable dt = new DataTable();
            DataSet dsPropertyDetails = new DataSet();
            lblMessage.Text = "";
            if (!string.IsNullOrEmpty(hdnPlanID.Value) && ViewState["GridData"] == null)
            {
                dsPropertyDetails = objExcludedManager.GetPropertyDetails(Convert.ToInt64(hdnPlanID.Value));
                gvPropertyDetails.DataSource = dsPropertyDetails.Tables[1];
                gvPropertyDetails.DataBind();
                ViewState["GridData"] = dsPropertyDetails;
                dt = (DataTable)dsPropertyDetails.Tables[1];
                ViewState["GridDataDetail"] = ViewState["GridData"];
            }
            else
            {
                int rowk = 0;
                DataColumn dc1 = new DataColumn("PropertyID", typeof(long));
                dt.Columns.Add(dc1);
                DataColumn dc2 = new DataColumn("StatusCodeId", typeof(string));
                dt.Columns.Add(dc2);
                DataColumn dc3 = new DataColumn("DapPlanId", typeof(string));
                dt.Columns.Add(dc3);
                DataColumn dc4 = new DataColumn("CorpProp", typeof(string));
                dt.Columns.Add(dc4);
                DataColumn dc5 = new DataColumn("PropertyName", typeof(string));
                dt.Columns.Add(dc5);
                DataColumn dc6 = new DataColumn("ExclusionPlanID", typeof(string));
                dt.Columns.Add(dc6);

                foreach (GridViewRow gvr in gvPropertyDetails.Rows)
                {
                    DropDownList row = gvr.FindControl("ddlPropertyName") as DropDownList;
                    DropDownList code = gvr.FindControl("ddlCode") as DropDownList;
                    DropDownList PropertyID = (DropDownList)gvPropertyDetails.Rows[rowk].FindControl("ddlPropertyName");
                    DropDownList CodeID = (DropDownList)gvPropertyDetails.Rows[rowk].FindControl("ddlCode");
                    HiddenField HDapID = (HiddenField)gvPropertyDetails.Rows[rowk].FindControl("hdnDapPlanID");
                    HiddenField hdnCorpProc = (HiddenField)gvPropertyDetails.Rows[rowk].FindControl("hdnCorpProc");
                    HiddenField hdnPropertyName = (HiddenField)gvPropertyDetails.Rows[rowk].FindControl("hdnPropertyName");
                    HiddenField hdnExclusionPlanId = (HiddenField)gvPropertyDetails.Rows[rowk].FindControl("hdnExclusionPlanId");
                    if (PropertyID.SelectedValue != "0")
                    {
                        row.Enabled = false;
                        code.Enabled = false;
                    }

                    DataRow drNew = dt.NewRow();
                    drNew["PropertyID"] = PropertyID.SelectedValue;
                    drNew["StatusCodeId"] = CodeID.SelectedValue;
                    drNew["DapPlanId"] = HDapID.Value;
                    drNew["CorpProp"] = hdnCorpProc.Value;
                    drNew["PropertyName"] = hdnPropertyName.Value;
                    drNew["ExclusionPlanID"] = hdnExclusionPlanId.Value;
                    dt.Rows.Add(drNew);

                    rowk++;
                }

                dt.TableName = "Table1";
                dsPropertyDetails.Tables.Add(dt);
                ViewState["GridData"] = dsPropertyDetails;
                ViewState["GridDataDetail"] = ViewState["GridData"];
            }
            DataRow dr = dt.NewRow();
            dt.Rows.Add(dr);

            gvPropertyDetails.DataSource = dt;
            gvPropertyDetails.DataBind();

            SetGridPropertyDetails(gvPropertyDetails, dt);
        }
        #endregion

        private void SetGridPropertyDetails(GridView gvPropertyDetails, DataTable dt)
        {
            int k = 0;
            foreach (GridViewRow gvr in gvPropertyDetails.Rows)
            {
                if (GridDataDetail != null && k < GridDataDetail.Tables[GridDataDetail.Tables.Count == 2 ? 1 : 0].Rows.Count)
                {
                    ImageButton btnsave = gvr.FindControl("btnSaveProperty") as ImageButton;
                    DropDownList PropRow = gvr.FindControl("ddlPropertyName") as DropDownList;
                    DropDownList CodeRow = gvr.FindControl("ddlCode") as DropDownList;

                    btnsave.ToolTip = "Update Property";
                    btnsave.ImageUrl = "~/Images/buttonEdit.png";
                    PropRow.Enabled = false;
                    CodeRow.Enabled = false;
                }
                else
                {
                    ImageButton btnsave = gvr.FindControl("btnSaveProperty") as ImageButton;
                    DropDownList PropRow = gvr.FindControl("ddlPropertyName") as DropDownList;
                    DropDownList CodeRow = gvr.FindControl("ddlCode") as DropDownList;
                    btnsave.ToolTip = "Save Property";
                    btnsave.ImageUrl = "~/Images/savenew-icon.jpg";
                    PropRow.Enabled = true;
                    CodeRow.Enabled = true;
                }
                DropDownList row = gvr.FindControl("ddlPropertyName") as DropDownList;
                DropDownList code = gvr.FindControl("ddlCode") as DropDownList;

                string propertyID = dt.Rows[k]["PropertyID"].ToString();
                string statusCodeId = dt.Rows[k]["StatusCodeId"].ToString();
                row.SelectedValue = propertyID;

                if (propertyID == "" && statusCodeId == "")
                {
                    row.Enabled = true;
                    code.Enabled = true;
                    ImageButton btnsave1 = gvr.FindControl("btnSaveProperty") as ImageButton;
                    btnsave1.ImageUrl = "~/Images/savenew-icon.jpg";
                    btnsave1.ToolTip = "Save Property";
                }

                if (!string.IsNullOrEmpty(propertyID))
                {
                    var ds1 = objExcludedManager.GetStatusCodeByProperty(Convert.ToInt64(propertyID));
                    if (ds1 != null && ds1.Tables.Count > 0)
                    {
                        code.DataSource = ds1;
                        code.DataValueField = "StatusCodeId";
                        code.DataTextField = "StatusCode";
                        code.DataBind();
                        code.Items.Insert(0, new ListItem("--Select--", "0"));
                    }
                    code.SelectedValue = statusCodeId;
                }
                k++;
            }
        }

        protected void gvPropertyDetails_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            ExclusionPlan objExclusionPlanEntity = new ExclusionPlan();
            objExclusionPlanEntity.propertyDetail = new List<PropertyDetails>();
            lblMessage.Text = "";
            if (Convert.ToString(ViewState["ExclusionPlan"]) != "")
                objExclusionPlanEntity = (ExclusionPlan)ViewState["ExclusionPlan"];

            if (e.CommandName == "Save")
            {
                int index = Convert.ToInt32(e.CommandArgument.ToString());
                DropDownList PropertyID = (DropDownList)gvPropertyDetails.Rows[index].FindControl("ddlPropertyName");
                DropDownList CodeID = (DropDownList)gvPropertyDetails.Rows[index].FindControl("ddlCode");
                ImageButton image = (ImageButton)gvPropertyDetails.Rows[index].FindControl("btnSaveProperty");
                HiddenField hdndapId = (HiddenField)gvPropertyDetails.Rows[index].FindControl("hdnDapPlanID");

                if (image.ImageUrl == "~/Images/buttonEdit.png")
                {
                    PropertyID.Enabled = true;
                    CodeID.Enabled = true;
                    image.ImageUrl = "~/Images/savenew-icon.jpg";
                    image.AlternateText = "Save Property";
                    return;
                }

                foreach (GridViewRow gvr in gvPropertyDetails.Rows)
                {
                    DropDownList PropCode = gvr.FindControl("ddlPropertyName") as DropDownList;
                    DropDownList Code = gvr.FindControl("ddlCode") as DropDownList;
                    if (PropCode.SelectedIndex != 0 && Code.SelectedIndex == 0)
                    {
                        lblMessage.Text = "Please select a code for the selected property.";
                        return;
                    }
                }
                if (Convert.ToInt32(PropertyID.SelectedValue) != 0 && Convert.ToInt32(CodeID.SelectedValue) != 0 && string.IsNullOrEmpty(hdndapId.Value))
                {
                    PropertyDetails Plist = new PropertyDetails();
                    Plist.PropertyCode = Convert.ToInt64(PropertyID.SelectedValue);
                    Plist.StatusCode = Convert.ToInt64(CodeID.SelectedValue);
                    Plist.IsSave = true;
                    Plist.DapPlanId = 0;

                    if (lblMessage.Text == "")
                    {
                        var newGrid = GridDataDetail.Tables[GridDataDetail.Tables.Count == 2 ? 1 : 0];

                        objExclusionPlanEntity.propertyDetail.Add(Plist);
                        ViewState["ExclusionPlan"] = objExclusionPlanEntity;
                        if (newGrid != null)
                        {
                            newGrid.Rows[newGrid.Rows.Count - 1]["PropertyId"] = Convert.ToInt64(PropertyID.SelectedValue);
                            newGrid.Rows[newGrid.Rows.Count - 1]["StatusCodeId"] = CodeID.SelectedValue;
                            newGrid.Rows[newGrid.Rows.Count - 1]["PropertyName"] = Convert.ToString(PropertyID.SelectedItem.Text);
                            newGrid.Rows.Add();
                        }
                        else
                        {
                            var dt1 = new DataTable();
                            dt1.TableName = "Table";
                            var dt = new DataTable();
                            dt.TableName = "Table1";
                            GridDataDetail = new DataSet();
                            GridDataDetail.Tables.Add(dt1);
                            DataRow dr = dt.NewRow();
                            dt.Rows.Add(dr);
                            DataColumn dc1 = new DataColumn("PropertyID", typeof(long));
                            dt.Columns.Add(dc1);
                            DataColumn dc2 = new DataColumn("StatusCodeId", typeof(long));
                            dt.Columns.Add(dc2);
                            DataColumn dc3 = new DataColumn("PropertyName", typeof(string));
                            dt.Columns.Add(dc3);
                            DataColumn dc4 = new DataColumn("ExclusionPlanId", typeof(long));
                            dt.Columns.Add(dc4);
                            GridDataDetail.Tables.Add(dt);
                            newGrid.Rows[newGrid.Rows.Count - 1]["PropertyID"] = Convert.ToInt64(PropertyID.SelectedValue);
                            newGrid.Rows[newGrid.Rows.Count - 1]["StatusCodeId"] = CodeID.SelectedValue;
                            newGrid.Rows[newGrid.Rows.Count - 1]["PropertyName"] = Convert.ToString(PropertyID.SelectedItem.Text);
                            newGrid.Rows.Add();
                        }

                        ImageButton btnsave = (ImageButton)gvPropertyDetails.Rows[index].FindControl("btnSaveProperty");
                        btnsave.ImageUrl = "~/Images/buttonEdit.png";
                        btnsave.ToolTip = "Update Property";
                        PropertyID.Enabled = false;
                        CodeID.Enabled = false;
                    }
                }
                else if (!string.IsNullOrEmpty(hdndapId.Value) && Convert.ToInt64(hdndapId.Value) > 0)
                {

                    foreach (var v in objExclusionPlanEntity.propertyDetail)
                    {
                        if (v.DapPlanId == Convert.ToInt64(hdndapId.Value))
                        {
                            v.PropertyCode = Convert.ToInt64(PropertyID.SelectedValue);
                            v.StatusCode = Convert.ToInt64(CodeID.SelectedValue);
                            v.IsSave = true;
                        }
                    }

                    ImageButton btnsave = (ImageButton)gvPropertyDetails.Rows[index].FindControl("btnSaveProperty");
                    btnsave.ImageUrl = "~/Images/buttonEdit.png";
                    btnsave.ToolTip = "Update Property";
                }

            }
            else if (e.CommandName == "Delete")
            {
                long Propresult = 0;
                int index = Convert.ToInt32(e.CommandArgument.ToString());
                DropDownList PropertyID = (DropDownList)gvPropertyDetails.Rows[index].FindControl("ddlPropertyName");
                DropDownList CodeID = (DropDownList)gvPropertyDetails.Rows[index].FindControl("ddlCode");
                HiddenField hdndapId = (HiddenField)gvPropertyDetails.Rows[index].FindControl("hdnDapPlanID");
                HiddenField hdnCorpProc = (HiddenField)gvPropertyDetails.Rows[index].FindControl("hdnCorpProc");
                long ExclusionPlanID = 0;
                if (hdnExclusionNewPlanId.Value != "")
                {
                    ExclusionPlanID = Convert.ToInt64(hdnExclusionNewPlanId.Value);
                }

                if (hdndapId.Value != "")
                {
                    Propresult = objExcludedManager.AddUpdateExclusionProperty(ExclusionPlanID, Convert.ToInt64(PropertyID.SelectedValue), Convert.ToInt64(CodeID.SelectedValue), Convert.ToInt64(hdndapId.Value), false, GetEncryptionValue(Convert.ToString(hdnCorpProc.Value)), GetEncryptionValue(Convert.ToString(ExclusionPlanID)));

                    if (Propresult == -2)
                        lblMessage.Text = "Property has been successfully deleted.";
                    else if (Propresult == -1)
                        lblMessage.Text = "Property cannot be deleted.";
                }

                if (Propresult != -1)
                {
                    DataSet ds = ViewState["GridData"] as DataSet;
                    DataTable dt = ds.Tables[ds.Tables.Count == 2 ? 1 : 0];
                    dt.Rows[index].Delete();
                    dt.AcceptChanges();
                    ds.Tables.Remove("Table1");
                    dt.TableName = "Table1";
                    ds.Tables.Add(dt);
                    ViewState["GridData"] = ds;
                    ViewState["GridDataDetail"] = ViewState["GridData"];

                    gvPropertyDetails.DataSource = dt;
                    gvPropertyDetails.DataBind();

                    SetGridPropertyDetails(gvPropertyDetails, dt);
                }
            }
        }
        protected void gvPropertyDetails_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {

        }
        private string GetEncryptionValue(string IDs)
        {
            string result = string.Empty;
            string encryptionKey = string.Empty;
            encryptionKey = StaticGlobalInfo.objConfigInfo.EncryptionKey;
            String connectionstring = ConfigurationManager.ConnectionStrings["LoyaltyConnString"].ToString();
            List<PlayerExclusionData> objexclusion = new List<PlayerExclusionData>();
            var objExclusion = string.Empty;//new ATI.Util.ExclusionControl.ExclusionHelper(connectionstring);
            result = string.Empty;//objExclusion.Encrypt(IDs);
            return result;
        }
        protected void imgbtnup_Click(object sender, EventArgs e)
        {
            try
            {
                GridRecordItem item = ((Infragistics.Web.UI.TemplateContainer)(((System.Web.UI.Control)(sender)).Parent)).Item as GridRecordItem;
                Infragistics.Web.UI.GridControls.GridRecord gridRecord = (GridRecord)item.Row;

                int index = item.Row.Index;
                string commandArgument = (sender as ImageButton).CommandArgument;
                long exclusionplanid = 0;
                long moveToexclusionplanID = 0;
                if (commandArgument == "up")
                {
                    exclusionplanid = Convert.ToInt64(wdgExclusionPlan.Rows[index].Items.FindItemByKey("ExclusionPlanId").Text);
                    moveToexclusionplanID = Convert.ToInt64(wdgExclusionPlan.Rows[index - 1].Items.FindItemByKey("ExclusionPlanId").Text);
                }
                else if (commandArgument == "down")
                {
                    exclusionplanid = Convert.ToInt64(wdgExclusionPlan.Rows[index].Items.FindItemByKey("ExclusionPlanId").Text);
                    moveToexclusionplanID = Convert.ToInt64(wdgExclusionPlan.Rows[index + 1].Items.FindItemByKey("ExclusionPlanId").Text);
                }
                objExcludedManager.UpdateExclusionSortOrder(moveToexclusionplanID, exclusionplanid, true);
                ApplyListBoxFilter();
            }
            catch (Exception)
            { }
        }
    }
}
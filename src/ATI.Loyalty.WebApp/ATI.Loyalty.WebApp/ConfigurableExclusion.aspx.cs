using BUSINESS.DAL;
using BUSINESS.Manager;
using Entity;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Enums;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.WebControls;
using static ATI.Loyalty.Common.Shared.CoreCommonEnums;
using ATI.Loyalty.Common.Shared.Utilities;

namespace ATI.Loyalty.WebApp.ConfigurableExclusion
{
    public partial class ConfigurableExclusion : BasePage
    {
        #region Constants
        private const string CONFIGURABLE_EXCLUSION_KEY = "ConfigurableExclusion";
        private const string ADD_CONFIGURABLE_EXCLUSION_HEADER_KEY = "AddConfigurableExclusion";
        private const string EDIT_CONFIGURABLE_EXCLUSION_HEADER_KEY = "EditConfigurableExclusion";
        private const string INVALID_EXCLUSION_PLAN_KEY = "InvalidExclusionPlanMessage";
        private const string INVALID_PROPERTY_KEY = "InvalidExclusionPropertyMessage";
        private const string EXCLUSION_PLAN_SAVE_SUCCESSFULL_KEY = "ExclusionPlanSaveMessage";
        private const string INVALID_EXCLUSION_PLAN_NAME_KEY = "InvalidExclusionPlanNameMessage";
        private const string INACTIVATION_ERROR_KEY = "InactivationError";
        private const string ERROR_OCCURRED_KEY = "ErrorMessage";
        private const string EXCLUSION_PLAN_INACTIVATE_SUCCESSFULL_KEY = "ExclusionPlanInactivatedMessage";
        private const string CANNOT_REMOVE = "CannotRemove";

        private const string ROW_FILTER = "RowFilter";
        private const string ACTIVE_CONTROL_ID = "ActiveText";
        private const string GRID_VIEW_SELECTED_ROW_COLOR = "#17a2b8";
        private const string INCLUDED_DATA = "IncludedData";
        private const string EXCLUDED_DATA = "ExcludedData";
        private const string INVALID_EXPIRATIONTIMEFRAME_KEY = "InvalidExclusionExpirationTimeFrameMessage";
        private const string INVALID_EXPIRATIONVALUE_KEY = "InvalidExclusionExpirationValueMessage";

        private const string Y_KEY = "Y";
        private const string N_KEY = "N";
        private const string EditNotAllowed = "EditNotAllowed";
        private const string SINGLE_QUOTE = "'";
        private const string REPLACE_SINGLE_QUOTE = "\\'";
        private const string TIMEPERIOD = "TimePeriod";
        #endregion

        #region Variable Declaration
        private GroupPermissionInfo _groupPermission;
        private ExclusionManagementManager _manager;
        private SessionInfo _sessionInfo;
        #endregion

        #region Page Events
        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {
            if (this.ValidatePageOnInitialization(nameof(_groupPermission.CONFIGURABLEEXCLUSIONVIEW), Localize(CONFIGURABLE_EXCLUSION_KEY), ref _sessionInfo, ref _groupPermission, ucMessage) && !IsPostBack)
            {
                //Setting up the Initial Filter to Active Plans.
                ViewState[ROW_FILTER] = string.Empty;
                ViewState[ACTIVE_CONTROL_ID] = Globalize(GlobalResourceKeys.ACTIVE_CONTROL_DEFAULT_VALUE);
                ViewState[ROW_FILTER] = string.Format("{0} like '%{1}%'", ACTIVE_CONTROL_ID, Globalize(GlobalResourceKeys.ACTIVE_CONTROL_DEFAULT_VALUE));
                BindGridData(null);
                BindTimeFrame();
            }
        }

        /// <summary>
        /// Handles the TextChanged event of the txtSearchBox control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void txtSearchBox_TextChanged(object sender, EventArgs e)
        {
            BindGridData(sender);
        }
        
        /// <summary>
        /// Handles the SelectedIndexChanged event of the ddlSearchProperty control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void ddlSearchProperty_SelectedIndexChanged(object sender, EventArgs e)
        {
            gridSuccessMessage.Visible = false;
            gridWarningMessage.Visible = false;
            gridErrorMessage.Visible = false;
            BindGridData(sender);
        }

        /// <summary>
        /// Binds the grid data.
        /// </summary>
        /// <param name="sender">The sender.</param>
        private void BindGridData(object sender)
        {
            string searchText = string.Empty;
            string controlId = string.Empty;
            bool isDate = false;
            DateTime date = new DateTime();
            _manager = new ExclusionManagementManager();
            try
            {

                List<ExclusionPlan> exclusionPlans = _manager.GetAllConfigurableExclusion(null, false, null);
                exclusionPlans.ForEach(x =>
                {
                    if (x.Active.HasValue && x.Active.Value)
                    {
                        x.ActiveText = Globalize(Y_KEY);
                    }
                    else
                    {
                        x.ActiveText = Globalize(N_KEY);
                    }
                });

                DataTable dtExclusionList = ToDataTable(exclusionPlans);
                DataView dvExclusionList = new DataView(dtExclusionList);

                bool isDateFilterApplicable = false;
                if (sender != null)
                {
                    if (sender.GetType() == typeof(TextBox))
                    {
                        TextBox control = (TextBox)(sender);
                        searchText = control.Text;
                        controlId = control.ID;
                        if (dtExclusionList.Columns[controlId].DataType == typeof(DateTime))
                        {
                            isDate = true;
                            isDateFilterApplicable = DateTime.TryParse(searchText, out date);
                        }
                        control.Focus();
                    }
                    else if (sender.GetType() == typeof(DropDownList))
                    {
                        DropDownList control = (DropDownList)(sender);
                        searchText = control.SelectedItem.Text;
                        if (searchText == Globalize(GlobalResourceKeys.All_DROPDOWN))
                        {
                            searchText = string.Empty;
                        }
                        controlId = control.ID;
                        control.Focus();
                    }
                }

                if (!string.IsNullOrEmpty(controlId))
                {
                    ViewState[controlId] = searchText;
                    if (ViewState[ROW_FILTER] == null || string.IsNullOrEmpty(ViewState[ROW_FILTER].ToString()))
                    {
                        if (!isDate)
                        {
                            ViewState[ROW_FILTER] = controlId + " like '%" + searchText + "%'";
                        }
                        else if (isDate && isDateFilterApplicable)
                        {
                            ViewState[ROW_FILTER] = controlId + " >= #" + date + "# AND " + controlId + " <= #" + date.AddDays(1) + "#";
                        }
                    }
                    else if (ViewState[ROW_FILTER].ToString().Contains(controlId))
                    {
                        if (!isDate)
                        {
                            string splitText = controlId + " like '";
                            string[] filter = ViewState[ROW_FILTER].ToString().Split('%');
                            string text = filter.FirstOrDefault(x => x.Contains(splitText));
                            int index = Array.IndexOf(filter, text);
                            filter[index + 1] = searchText;
                            ViewState[ROW_FILTER] = string.Join("%", filter);
                        }
                        else if (isDate && isDateFilterApplicable)
                        {
                            string splitText = controlId + " >=";
                            string[] filter = ViewState[ROW_FILTER].ToString().Split('#');
                            string text = filter.FirstOrDefault(x => x.Contains(splitText));
                            int index = Array.IndexOf(filter, text);
                            filter[index + 1] = date.ToString();
                            filter[index + 3] = date.AddDays(1).ToString();
                            ViewState[ROW_FILTER] = string.Join("#", filter);
                        }
                        else if (isDate && !isDateFilterApplicable)
                        {
                            string splitText = " AND ";
                            string[] filter = Regex.Split(ViewState[ROW_FILTER].ToString(), splitText);
                            filter = filter.Where(x => !x.Contains(controlId)).ToArray();
                            ViewState[ROW_FILTER] = string.Join(" AND ", filter);
                        }
                    }
                    else
                    {
                        if (!isDate)
                        {
                            ViewState[ROW_FILTER] = ViewState[ROW_FILTER] + " AND " + controlId + " like '%" + searchText + "%'";
                        }
                        else if (isDate && isDateFilterApplicable)
                        {
                            ViewState[ROW_FILTER] = ViewState[ROW_FILTER] + " AND " + controlId + " >= #" + date + "# AND " + controlId + " <= #" + date.AddDays(1) + "#";
                        }
                    }
                }

                if (ViewState[ROW_FILTER] != null)
                {
                    dvExclusionList.RowFilter = ViewState[ROW_FILTER].ToString();
                    configuredExclusionGrid.DataSource = dvExclusionList;
                }
                else
                {
                    configuredExclusionGrid.DataSource = dtExclusionList;
                }

                configuredExclusionGrid.DataBind();
                configuredExclusionGrid.Columns[4].Visible = _groupPermission.CONFIGURABLEEXCLUSIONADDEDIT;
            }
            catch (Exception ex)
            {
                ViewState[ROW_FILTER] = null;
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        /// <summary>
        /// Handles the OnRowDataBound event of the ConfiguredExclusionGrid control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="GridViewRowEventArgs"/> instance containing the event data.</param>
        protected void ConfiguredExclusionGrid_OnRowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                foreach (DataControlFieldHeaderCell control in e.Row.Controls)
                {
                    foreach (object ctrl in control.Controls)
                    {
                        if (ctrl.GetType() == new DropDownList().GetType())
                        {
                            DropDownList dropDown = (DropDownList)(ctrl);

                            List<ExclusionPlan> exclusionPlans = _manager.GetAllConfigurableExclusion(null, false, null);
                            exclusionPlans.ForEach(x =>
                            {
                                if (x.Active.HasValue && x.Active.Value)
                                {
                                    x.ActiveText = Globalize(Y_KEY);
                                }
                                else
                                {
                                    x.ActiveText = Globalize(N_KEY);
                                }
                            });

                            DataTable dtExclusionList = ToDataTable(exclusionPlans);
                            DataTable dtProperty = dtExclusionList.DefaultView.ToTable(true, dropDown.ID);

                            DataRow selectRow = dtProperty.NewRow();
                            selectRow[0] = Globalize(GlobalResourceKeys.All_DROPDOWN);
                            dtProperty.Rows.InsertAt(selectRow, 0);

                            dropDown.DataSource = dtProperty;
                            dropDown.DataTextField = dropDown.ID;
                            dropDown.DataValueField = dropDown.ID;
                            dropDown.DataBind();

                            if (ViewState[dropDown.ID] != null)
                            {
                                dropDown.SelectedValue = ViewState[dropDown.ID].ToString();
                            }
                        }
                        else if (ctrl.GetType() == new TextBox().GetType())
                        {
                            TextBox textBox = (TextBox)(ctrl);
                            if (ViewState[textBox.ID] != null)
                            {
                                textBox.Text = ViewState[textBox.ID].ToString();
                            }
                        }
                    }
                }
            }
            else if (e.Row.RowType == DataControlRowType.EmptyDataRow)
            {
                Label endMessage = (Label)e.Row.FindControl("lblEndMessage");
                endMessage.Visible = _groupPermission.CONFIGURABLEEXCLUSIONADDEDIT;
            }
        }

        /// <summary>
        /// Handles the PageIndexChanging event of the ConfiguredExclusionGrid control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="GridViewPageEventArgs"/> instance containing the event data.</param>
        protected void ConfiguredExclusionGrid_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            configuredExclusionGrid.PageIndex = e.NewPageIndex;
            BindGridData(sender);
            foreach (GridViewRow row in configuredExclusionGrid.Rows)
            {
                row.ForeColor = System.Drawing.Color.Black;
                row.Font.Bold = false;
                if (row.RowIndex % 2 == 0)
                {
                    row.BackColor = System.Drawing.Color.White;
                }
                else
                {
                    row.BackColor = System.Drawing.Color.LightGray;
                }
            }
        }

        /// <summary>
        /// Handles the Click event of the btnAdd control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            //Open Bootstrap Modal
            Session[INCLUDED_DATA] = null;
            Session[EXCLUDED_DATA] = null;
            ExclusionError(ModalType.None, string.Empty, false);

            ResetModal();
            ResetControls();
            ResetControlForEdit(new ExclusionPlan() { IsActiveOnPlayer = false });
            BindConfigurableExclusionModal(null);

            string header = Localize(ADD_CONFIGURABLE_EXCLUSION_HEADER_KEY).Replace(SINGLE_QUOTE, REPLACE_SINGLE_QUOTE);
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowExclusionModal('" + header + "');", true);
            upExclusionModal.Update();
        }

        /// <summary>
        /// Handles the Click event of the btnEdit control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnEdit_Click(object sender, EventArgs e)
        {
            txtNotIncludedFilter.Text = string.Empty;
            txtIncludedFilter.Text = string.Empty;
            Session[INCLUDED_DATA] = null;
            Session[EXCLUDED_DATA] = null;
            ExclusionError(ModalType.None, string.Empty, false);

            DataControlFieldCell data = (DataControlFieldCell)(((System.Web.UI.Control)(sender)).Parent);
            HiddenField hdnExclusion = (HiddenField)data.FindControl("hdnExclusionID");
            long? exclusionId = Convert.ToInt64(hdnExclusion.Value);
            BindConfigurableExclusionModal(exclusionId);
            //Open Bootstrap Modal
            string header = Localize(EDIT_CONFIGURABLE_EXCLUSION_HEADER_KEY).Replace(SINGLE_QUOTE, REPLACE_SINGLE_QUOTE);
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowExclusionModal('" + header + "');", true);
            upExclusionModal.Update();
        }

        /// <summary>
        /// Handles the Click event of the btnDelete control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            Session[INCLUDED_DATA] = null;
            Session[EXCLUDED_DATA] = null;
            ExclusionError(ModalType.None, string.Empty, false);

            try
            {
                DataControlFieldCell data = (DataControlFieldCell)(((System.Web.UI.Control)(sender)).Parent);
                HiddenField hdnExclusion = (HiddenField)data.FindControl("hdnExclusionID");
                long? exclusionId = Convert.ToInt64(hdnExclusion.Value);

                _manager = new ExclusionManagementManager();
                List<ExclusionPlan> exclusionPlans = _manager.GetAllConfigurableExclusion(exclusionId, true, null);
                exclusionPlans.ForEach(x =>
                {
                    if (x.Active.HasValue && x.Active.Value)
                    {
                        x.ActiveText = Globalize(Y_KEY);
                    }
                    else
                    {
                        x.ActiveText = Globalize(N_KEY);
                    }
                });

                ExclusionPlan plan = exclusionPlans.FirstOrDefault(x => x.ExclusionPlanId == exclusionId);
                if(plan != null)
                {
                    if(!plan.IsConfigurableExclusion)
                    {
                        ExclusionError(ModalType.Error, Localize(CANNOT_REMOVE), false);
                        return;
                    }
                }
                plan.Active = false;
                plan.propertyDetail = plan.Property.Split(',').Select(item => new PropertyDetails() { PropertyCode = Convert.ToInt64(item) }).ToList();
                if (Session["DefaultProp"] != null)
                {
                    plan.CreatedPropertyID = Convert.ToInt64(Session["DefaultProp"]);
                }

                plan.CreatedBy = _sessionInfo.LoginName;
                plan.UpdatedBy = _sessionInfo.LoginName;
                int success = _manager.SaveConfigurableExclusion(plan);

                switch ((ErrorCodes)success)
                {
                    case ErrorCodes.Others:
                        ExclusionError(ModalType.Warning, Localize(INVALID_EXCLUSION_PLAN_NAME_KEY), false);
                        break;
                    case ErrorCodes.Warning:
                        ExclusionError(ModalType.Warning, Localize(INACTIVATION_ERROR_KEY), false);
                        break;
                    case ErrorCodes.Error:
                        ExclusionError(ModalType.Error, Localize(ERROR_OCCURRED_KEY), false);
                        break;
                    case ErrorCodes.Success:
                        BindGridData(null);
                        ExclusionError(ModalType.Success, Localize(EXCLUSION_PLAN_INACTIVATE_SUCCESSFULL_KEY), false);
                        upExclusionGrid.Update();
                        ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "HideExclusionModal();", true);
                        break;

                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        /// <summary>
        /// Handles the Click event of the btnRestrictOne control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnRestrictOne_Click(object sender, EventArgs e)
        {
            //Session to Filter Data.
            List<Restriction> includedRestriction = (List<Restriction>)Session[INCLUDED_DATA];
            List<Restriction> excludedRestriction = (List<Restriction>)Session[EXCLUDED_DATA];

            UpdateListItem(lstEventsNotIncluded, lstEventsIncluded, includedRestriction, excludedRestriction);

            Session[INCLUDED_DATA] = includedRestriction;
            Session[EXCLUDED_DATA] = excludedRestriction;
        }

        /// <summary>
        /// Handles the Click event of the btnRestrictAll control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnRestrictAll_Click(object sender, EventArgs e)
        {
            //Session to Filter Data.
            List<Restriction> includedRestriction = (List<Restriction>)Session[INCLUDED_DATA];
            List<Restriction> excludedRestriction = (List<Restriction>)Session[EXCLUDED_DATA];

            UpdateListItem(lstEventsNotIncluded, lstEventsIncluded, includedRestriction, excludedRestriction, true);

            Session[INCLUDED_DATA] = includedRestriction;
            Session[EXCLUDED_DATA] = excludedRestriction;
        }

        /// <summary>
        /// Handles the Click event of the btnExcludeAll control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnExcludeAll_Click(object sender, EventArgs e)
        {
            //Session to Filter Data.
            List<Restriction> includedRestriction = (List<Restriction>)Session[INCLUDED_DATA];
            List<Restriction> excludedRestriction = (List<Restriction>)Session[EXCLUDED_DATA];

            UpdateListItem(lstEventsIncluded, lstEventsNotIncluded, excludedRestriction, includedRestriction, true);

            Session[INCLUDED_DATA] = includedRestriction;
            Session[EXCLUDED_DATA] = excludedRestriction;
        }

        /// <summary>
        /// Handles the Click event of the btnExcludeOne control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnExcludeOne_Click(object sender, EventArgs e)
        {
            //Session to Filter Data.
            List<Restriction> includedRestriction = (List<Restriction>)Session[INCLUDED_DATA];
            List<Restriction> excludedRestriction = (List<Restriction>)Session[EXCLUDED_DATA];

            UpdateListItem(lstEventsIncluded, lstEventsNotIncluded, excludedRestriction, includedRestriction);

            Session[INCLUDED_DATA] = includedRestriction;
            Session[EXCLUDED_DATA] = excludedRestriction;
        }

        /// <summary>
        /// Handles the Click event of the imgExcludedFilter control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ImageClickEventArgs"/> instance containing the event data.</param>
        protected void imgExcludedFilter_Click(object sender, ImageClickEventArgs e)
        {
            List<Restriction> excludedRestriction = (List<Restriction>)Session[EXCLUDED_DATA];
            FilterListBox(lstEventsNotIncluded, txtNotIncludedFilter.Text, excludedRestriction);
        }

        /// <summary>
        /// Handles the Click event of the imgIncludedFilter control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ImageClickEventArgs"/> instance containing the event data.</param>
        protected void imgIncludedFilter_Click(object sender, ImageClickEventArgs e)
        {
            List<Restriction> includedRestriction = (List<Restriction>)Session[INCLUDED_DATA];
            FilterListBox(lstEventsIncluded, txtIncludedFilter.Text, includedRestriction);
        }

        /// <summary>
        /// Handles the Click event of the btnSuccessProceed control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnSuccessProceed_Click(object sender, EventArgs e)
        {
            ExclusionPlan exclusionPlan = new ExclusionPlan();
            _manager = new ExclusionManagementManager();
            exclusionPlan.Active = chkActive.Checked;
            exclusionPlan.ExclusionPlanName = txtPlanName.Enabled ? txtPlanName.Text.Trim() : hdnTxtPlanName.Value.Trim();
            exclusionPlan.ExclusionPlanDescription = txtDescription.Text;
            exclusionPlan.Restrictions = (List<Restriction>)Session[INCLUDED_DATA];
            exclusionPlan.propertyDetail = new List<PropertyDetails>();
            exclusionPlan.ExclusionPlanId = string.IsNullOrEmpty(hdnExclusionIdentity.Value) ? 0 : Convert.ToInt64(hdnExclusionIdentity.Value);
            exclusionPlan.CreatedBy = _sessionInfo.LoginName;
            exclusionPlan.UpdatedBy = _sessionInfo.LoginName;
            exclusionPlan.IsPurgeBalance = chkPurgeBalance.Checked;
            exclusionPlan.IsFlag = chkFlag.Checked;
            exclusionPlan.TimePeriodId =  Convert.ToInt64(ddlTimeFrame.SelectedValue);
            exclusionPlan.TimeValue = string.IsNullOrEmpty(txtTimeFrameValue.Text) ? 0 : Convert.ToInt64(txtTimeFrameValue.Text);
            exclusionPlan.IsConfigurableExclusion = hdnConfigurableExclusion.Value == GlobalConstants.Yes || string.IsNullOrEmpty(hdnExclusionIdentity.Value);
            if (Session["DefaultProp"] != null)
            {
                exclusionPlan.CreatedPropertyID = Convert.ToInt64(Session["DefaultProp"]);
            }

            foreach (ListItem property in lstProperty.Items)
            {
                if (property.Selected)
                {
                    PropertyDetails selectedProperty = new PropertyDetails();
                    selectedProperty.PropertyCode = Convert.ToInt64(property.Value);
                    exclusionPlan.propertyDetail.Add(selectedProperty);
                }
            }
            bool validExclusionPlan = ValidateExclusionData(exclusionPlan);
            if (validExclusionPlan)
            {
                int success = _manager.SaveConfigurableExclusion(exclusionPlan);

                switch ((ErrorCodes)success)
                {
                    case ErrorCodes.Others:
                        ExclusionError(ModalType.Warning, Localize(INVALID_EXCLUSION_PLAN_NAME_KEY), true);
                        break;
                    case ErrorCodes.Warning:
                        ExclusionError(ModalType.Warning, Localize(INACTIVATION_ERROR_KEY), true);
                        break;
                    case ErrorCodes.Error:
                        ExclusionError(ModalType.Error, Localize(ERROR_OCCURRED_KEY), true);
                        break;
                    case ErrorCodes.Success:
                        BindGridData(null);
                        ExclusionError(ModalType.Success, Localize(EXCLUSION_PLAN_SAVE_SUCCESSFULL_KEY), true);
                        upExclusionGrid.Update();
                        ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "HideExclusionModal();", true);
                        break;
                }
            }
        }

        protected void Page_LoadComplete(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowToolTip();", true);
            upExclusionModal.Update();
        }

        /// <summary>
        /// Ucs the message cancel.
        /// </summary>
        protected void ucMessage_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
        }
        #endregion

        #region Private Methods
        /// <summary>
        /// Exclusions the error.
        /// </summary>
        /// <param name="modalType">Type of the modal.</param>
        /// <param name="displayMessage">The display message.</param>
        private void ExclusionError(ModalType modalType, string displayMessage, bool isModalError)
        {
            gridSuccessMessage.Visible = warningMessage.Visible = errorMessage.Visible =
            gridWarningMessage.Visible = gridErrorMessage.Visible = false;
            switch (modalType)
            {
                case (ModalType.Success):
                    gridSuccessMessage.Visible = true;
                    lblGridSuccessMessage.Text = displayMessage;
                    break;
                case (ModalType.Warning):
                    warningMessage.Visible = isModalError;
                    gridWarningMessage.Visible = !isModalError;
                    lblWarningMessage.Text = displayMessage;
                    lblGridWarningMessage.Text = displayMessage;
                    break;
                case (ModalType.Error):
                    errorMessage.Visible = isModalError;
                    gridErrorMessage.Visible = !isModalError;
                    lblErrorMessage.Text = displayMessage;
                    lblGridErrorMessage.Text = displayMessage;
                    break;
            }
        }

        /// <summary>
        /// Updates the list item.
        /// </summary>
        /// <param name="lstFromItems">The LST from items.</param>
        /// <param name="lstToItems">The LST to items.</param>
        /// <param name="moveAllItems">if set to <c>true</c> [move all items].</param>
        private void UpdateListItem(ListBox lstFromItems, ListBox lstToItems, List<Restriction> addRestriction, List<Restriction> removeRestriction, bool moveAllItems = false)
        {
            try
            {
                for (int i = lstFromItems.Items.Count - 1; i >= 0; i--)
                {
                    if (lstFromItems.Items[i].Selected || moveAllItems)
                    {
                        Restriction restriction = removeRestriction.FirstOrDefault(x => x.Id == Convert.ToInt64(lstFromItems.Items[i].Value));
                        if (restriction != null)
                            addRestriction.Add(restriction);
                        lstToItems.Items.Add(lstFromItems.Items[i]);

                        int index = removeRestriction.IndexOf(removeRestriction.FirstOrDefault(x => x.Id == Convert.ToInt64(lstFromItems.Items[i].Value)));
                        removeRestriction.RemoveAt(index);
                        lstFromItems.Items.Remove(lstFromItems.Items[i]);
                    }
                }
                lstToItems.ClearSelection();
                lstFromItems.ClearSelection();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        /// <summary>
        /// Binds the configurable exclusion modal.
        /// </summary>
        /// <param name="configurableExclusionId">The configurable exclusion identifier.</param>
        private void BindConfigurableExclusionModal(long? configurableExclusionId)
        {
            List<Restriction> includedRestriction = new List<Restriction>();
            List<Restriction> excludedRestriction;
            _manager = new ExclusionManagementManager();
            hdnExclusionIdentity.Value = configurableExclusionId.HasValue ? configurableExclusionId.Value.ToString() : string.Empty;

            try
            {
                //DB Calls
                List<ExclusionPlan> exclusionPlans = _manager.GetAllConfigurableExclusion(configurableExclusionId, true, null);
                exclusionPlans.ForEach(x =>
                {
                    if (x.Active.HasValue && x.Active.Value)
                    {
                        x.ActiveText = Globalize(Y_KEY);
                    }
                    else
                    {
                        x.ActiveText = Globalize(N_KEY);
                    }
                });

                ExclusionPlan plan = exclusionPlans.FirstOrDefault(x => x.ExclusionPlanId == configurableExclusionId);
                excludedRestriction = _manager.GetRestrictions();

                var properties = _manager.GetAllProperties(true);
                lstProperty.DataSource = properties;
                lstProperty.DataTextField = "PropertyName";
                lstProperty.DataValueField = "PropertyId";
                lstProperty.DataBind();

                if (plan != null)
                {
                    if (!plan.IsConfigurableExclusion && !plan.IsLocalExclusion)
                    {
                        ResetControls(false);
                    }
                    else if (plan.IsLocalExclusion)
                    {
                        ResetControls(false, true);
                    }
                    else
                    {
                        ResetControls();
                    }

                    ResetControlForEdit(plan);                    
                    txtPlanName.Text = plan.ExclusionPlanName;
                    hdnTxtPlanName.Value = plan.ExclusionPlanNameString;
                    txtDescription.Text = plan.ExclusionPlanDescription;
                    chkActive.Checked = plan.Active.HasValue ? plan.Active.Value : false;
                    chkPurgeBalance.Checked = plan.IsPurgeBalance.HasValue ? plan.IsPurgeBalance.Value : false;
                    chkFlag.Checked = plan.IsFlag.HasValue ? plan.IsFlag.Value : false;
                    txtTimeFrameValue.Text = Convert.ToString(plan.TimeValue);
                    ddlTimeFrame.SelectedValue = Convert.ToString(plan.TimePeriodId);
                    hdnConfigurableExclusion.Value = plan.IsConfigurableExclusion ? GlobalConstants.Yes : GlobalConstants.No;
                    if (plan.Property != null)
                    {
                        List<string> propertyIds = plan.Property.Split(',').ToList();

                        foreach (ListItem property in lstProperty.Items)
                        {
                            if (propertyIds.Any(x => x == property.Value))
                                property.Selected = true;
                            else
                                property.Selected = false;
                        }
                    }

                    includedRestriction = excludedRestriction.Where(x => plan.Restrictions.Any(y => y.Id == x.Id)).ToList();
                    excludedRestriction = excludedRestriction.Where(x => !plan.Restrictions.Any(y => x.Id == y.Id)).ToList();

                    lstEventsIncluded.DataSource = includedRestriction;
                    lstEventsIncluded.DataTextField = nameof(Restriction.Name);
                    lstEventsIncluded.DataValueField = nameof(Restriction.Id);
                    lstEventsIncluded.DataBind();
                }

                lstEventsNotIncluded.DataSource = excludedRestriction;
                lstEventsNotIncluded.DataTextField = nameof(Restriction.Name);
                lstEventsNotIncluded.DataValueField = nameof(Restriction.Id);
                lstEventsNotIncluded.DataBind();

                //Session to Filter Data.
                Session[EXCLUDED_DATA] = excludedRestriction;
                Session[INCLUDED_DATA] = includedRestriction;

                Page.ClientScript.RegisterStartupScript(this.GetType(), "Popup", "RenderMultiSelectDropDown();", true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private void ResetControlForEdit(ExclusionPlan plan)
        {
            btnRestrictAll.Enabled = !plan.IsActiveOnPlayer;
            if (plan.IsActiveOnPlayer && plan.IsConfigurableExclusion)
            {
                ExclusionError(ModalType.Warning, Localize(EditNotAllowed), true);
            }
            if (plan.IsActiveOnPlayer)
            {
                btnRestrictAll.Text = "\r\n <i class=\"fa fa-2x fa-fast-forward text-secondary\"></i>\r\n";
            }
            else
            {
                btnRestrictAll.Text = "\r\n <i class=\"fa fa-2x fa-fast-forward text-info\"></i>\r\n";
            }

            btnRestrictOne.Enabled = !plan.IsActiveOnPlayer;
            if (plan.IsActiveOnPlayer)
            {
                btnRestrictOne.Text = "\r\n <i class=\"fa fa-2x fa-step-forward text-secondary\"></i>\r\n";
            }
            else
            {
                btnRestrictOne.Text = "\r\n <i class=\"fa fa-2x fa-step-forward text-info\"></i>\r\n";
            }
            btnExcludeAll.Enabled = !plan.IsActiveOnPlayer;
            if (plan.IsActiveOnPlayer)
            {
                btnExcludeAll.Text = "\r\n <i class=\"fa fa-2x fa-fast-backward text-secondary\"></i>\r\n";
            }
            else
            {
                btnExcludeAll.Text = "\r\n <i class=\"fa fa-2x fa-fast-backward text-info\"></i>\r\n";
            }
            btnExcludeOne.Enabled = !plan.IsActiveOnPlayer;
            if (plan.IsActiveOnPlayer)
            {
                btnExcludeOne.Text = "\r\n <i class=\"fa fa-2x fa-step-backward text-secondary\"></i>\r\n";
            }
            else
            {
                btnExcludeOne.Text = "\r\n <i class=\"fa fa-2x fa-step-backward text-info\"></i>\r\n";
            }
            chkActive.Enabled = !plan.IsActiveOnPlayer;
            lstProperty.Enabled = !plan.IsActiveOnPlayer;
        }

        /// <summary>
        /// Resets the modal.
        /// </summary>
        private void ResetModal()
        {
            List<Restriction> excludedRestriction;
            _manager = new ExclusionManagementManager();
            excludedRestriction = _manager.GetRestrictions();

            txtPlanName.Text = string.Empty;
            hdnTxtPlanName.Value = string.Empty;
            txtDescription.Text = string.Empty;
            txtNotIncludedFilter.Text = string.Empty;
            txtIncludedFilter.Text = string.Empty;
            txtTimeFrameValue.Text = string.Empty;

            ddlTimeFrame.SelectedIndex = -1;

            lstEventsNotIncluded.ClearSelection();
            lstEventsNotIncluded.DataSource = new List<Restriction>();
            lstEventsNotIncluded.DataBind();

            lstEventsIncluded.ClearSelection();
            lstEventsIncluded.DataSource = new List<Restriction>();
            lstEventsIncluded.DataBind();

            chkActive.Checked = false;
            chkPurgeBalance.Checked = false;
            chkFlag.Checked = true;
            hdnExclusionIdentity.Value = string.Empty;

            foreach (ListItem property in lstProperty.Items)
            {
                property.Selected = false;
            }

            lstEventsNotIncluded.DataSource = excludedRestriction;
            lstEventsNotIncluded.DataTextField = nameof(Restriction.Name);
            lstEventsNotIncluded.DataValueField = nameof(Restriction.Id);
            lstEventsNotIncluded.DataBind();

            Page.ClientScript.RegisterStartupScript(this.GetType(), "Popup", "RenderMultiSelectDropDown();", true);
        }

        /// <summary>
        /// To the data table.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="items">The items.</param>
        /// <returns></returns>
        private DataTable ToDataTable<T>(List<T> items)
        {
            DataTable dataTable = new DataTable(typeof(T).Name);
            //Get all the properties by using reflection   
            PropertyInfo[] Props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            foreach (PropertyInfo prop in Props)
            {
                //Setting column names as Property names  
                dataTable.Columns.Add(prop.Name);
            }
            foreach (T item in items)
            {
                var values = new object[Props.Length];
                for (int i = 0; i < Props.Length; i++)
                {

                    values[i] = Props[i].GetValue(item, null);
                }
                dataTable.Rows.Add(values);
            }

            return dataTable;
        }

        /// <summary>
        /// Filters the ListBox.
        /// </summary>
        /// <param name="filterList">The filter list.</param>
        /// <param name="filterText">The filter text.</param>
        /// <param name="masterData">The master data.</param>
        private void FilterListBox(ListBox filterList, string filterText, List<Restriction> masterData)
        {
            filterList.Items.Clear();
            List<Restriction> filteredData = masterData.Where(x => x.Name.ToLower().Contains(filterText.ToLower())).ToList();
            filterList.DataSource = filteredData;
            filterList.DataTextField = nameof(Restriction.Name);
            filterList.DataValueField = nameof(Restriction.Id);
            filterList.DataBind();
        }

        /// <summary>
        /// Validates the exclusion data.
        /// </summary>
        /// <param name="plan">The plan.</param>
        /// <returns></returns>
        private bool ValidateExclusionData(ExclusionPlan plan)
        {
            bool success = false;
            if (string.IsNullOrEmpty(plan.ExclusionPlanName))
            {
                ExclusionError(ModalType.Error, Localize(INVALID_EXCLUSION_PLAN_KEY), true);
            }
            else if (string.IsNullOrEmpty(lstProperty.SelectedValue))
            {
                ExclusionError(ModalType.Error, Localize(INVALID_PROPERTY_KEY), true);
            }
            else if (plan.TimePeriodId == 0)
            {
                ExclusionError(ModalType.Error, Localize(INVALID_EXPIRATIONTIMEFRAME_KEY), true);
            }
            else if (plan.TimeValue == 0)
            {
                ExclusionError(ModalType.Error, Localize(INVALID_EXPIRATIONVALUE_KEY), true);
            }
            else
            {
                ExclusionError(ModalType.None, string.Empty, true);
                success = true;
            }
            return success;
        }

        private void ResetControls(bool enable = true, bool isLocalExclusion = false)
        {
            txtPlanName.Enabled = enable || isLocalExclusion;
            lstProperty.Enabled = enable;
            txtDescription.Enabled = enable;
            chkActive.Enabled = enable;
            btnExcludeAll.Enabled = enable;
            btnExcludeOne.Enabled = enable;
            btnRestrictAll.Enabled = enable;
            btnRestrictOne.Enabled = enable;
            chkFlag.Enabled = enable;
        }

        /// <summary>
        /// Bind time frame dropdown
        /// </summary>
        private void BindTimeFrame()
        {
            var _exclusionPlanManager = new ExclusionPlanManager();
            var ds = _exclusionPlanManager.GetTimePeriod();
            if (ds != null && ds.Tables.Count > 0)
            {
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    if (!Convert.ToString(dr[TIMEPERIOD]).IsIn(TimePeriod.DD.ToString(), TimePeriod.WK.ToString(), TimePeriod.MM.ToString(), TimePeriod.YY.ToString()))
                    {
                        dr.Delete();
                    }
                }

                ddlTimeFrame.DataSource = ds;
                ddlTimeFrame.DataValueField = "TimePeriodID";
                ddlTimeFrame.DataTextField = "TimePeriodName";
                ddlTimeFrame.DataBind();
                ddlTimeFrame.Items.Insert(0, new ListItem(Globalize(GlobalResourceKeys.SELECT_DROPDOWN), "0"));
            }
        }
        #endregion
    }
}

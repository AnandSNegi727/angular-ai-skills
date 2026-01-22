using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.Common.Business.Manager.Class;
using ATI.Loyalty.Common.Business.Manager.Interface;
using BUSINESS.Manager;
using Entity;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Enums;
using static ATI.Loyalty.Common.Shared.CoreCommonEnums;


namespace ATI.Loyalty.WebApp
{
    public partial class ViewConfigurableExclusion_Popup : BasePage
    {
        #region Constants
        private const string CONFIGURABLE_EXCLUSION_KEY = "ConfigurableExclusion";
        private const string ADD_CONFIGURABLE_EXCLUSION_KEY = "AddConfigurableExclusion";
        private const string EDIT_PLAYER_CONFIGURABLE_EXCLUSION_HEADER_KEY = "EditPlayerConfigurableExclusion";
        private const string SINGLE_QUOTE = "'";
        private const string REPLACE_SINGLE_QUOTE = "\\'";
        private const string ADGROUPS = "ADGroupList";
        private const string SELECT_KEY = "Select";
        private const string INVALID_START_DATE_KEY = "InvalidStartDate";
        private const string INVALID_END_DATE_KEY = "InvalidEndDate";
        private const string ERROR_MESSAGE_KEY = "ErrorMessage";
        private const string WARNING_MESSAGE_KEY = "WarningMessage";
        private const string SUCCESS_MESSAGE_KEY = "SuccessMessage";
        private const string EDIT_SUCCESS_MESSAGE_KEY = "EditSuccessMessage";
        private const string SUCCESS_DELETION_MESSAGE_KEY = "SuccessDeletionMessage";
        private const string INVALID_START_DATE_MESSAGE_KEY = "InvalidStartDateMessage";
        private const string START_END_NOT_SAME = "StartEndNotSame";
        private const string PAST_END_DATE_MESSAGE_KEY = "PastEndDate";
        private const string INVALID_EXCLUSION_PLAN_KEY = "InvalidExclusionPlan";
        private const string PLAYER_ID = "PlayerId";
        private const string DEFAULT_PROPERTY = "DefaultProp";
        private const string PROPERTY_NAME = "PropertyName";
        private const string PROPERTY_ID = "PropertyId";
        private const string PATRON_EXCLUSION_PLAN = "PATRON_EXCLUSION_PLAN";
        private const string IS_OVERRIDE = "IsOverride";
        private const string PLAYER_FUNCTION = "PlayerFunction";
        private const string VIEW_PLAYER_EXCLUSION = "ViewConfigurableExclusion";
        private const string IS_EDIT = "IsEdit";
        private const string ENDDATE_GREATER_THAN_CURRENTDATE = "EndDateGreaterThanCurrentDate";
        private const string PLAN_REMOVAL_CONFIRMATION_MESSAGE_KEY = "PlanRemovalConfirmationMessage";
        private const string PLAN_UPDATE_CONFIRMATION_MESSAGE_KEY = "PlanUpdateConfirmationMessage";
        private const string SELECTED_EXCLUSION_PLAN_ID = "SelectedExclusionPlanID";
        private const string SELECTED_EXCLUSION_PLAN_NAME_ID = "SelectedExclusionPlanNameId";
        private const string SELECTED_EXCLUSION_PLAN = "SelectedExclusionPlan";
        private const string SELECTED_START_DATE = "SelectedStartDate";
        private const string SELECTED_END_DATE = "SelectedEndDate";
        #endregion

        #region Variable Declaration
        private GroupPermissionInfo _groupPermission;
        private ExclusionManagementManager _manager;
        private SessionInfo _sessionInfo;
        private bool _IsFLExclusion = false;
        IExclusionManager _exclusionManager;
        #endregion

        #region Parameter Classes
        /// <summary>
        /// Parameters for UpdateExclusionPlan method
        /// </summary>
        private class UpdateExclusionPlanParams
        {
            public long? ExclusionPlanId { get; set; }
            public long? PropertyId { get; set; }
            public long PatronId { get; set; }
            public DateTime StartDate { get; set; }
            public DateTime? EndDate { get; set; }
            public DBAction DbAction { get; set; }
            public bool Active { get; set; }
            public string LoggedInUser { get; set; }
            public string Authorizer { get; set; }
            public bool IsEdit { get; set; }
            public string PlanNameIds { get; set; }
            public string Comment { get; set; }
            public short? PlanNameId { get; set; }
        }
        #endregion

        #region Page Methods
        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.QueryString["mode"] != null)
            {
                _IsFLExclusion = Request.QueryString["mode"].ToString() == "view" ? true : false;
            }
            bool isValid = this.ValidatePageOnInitialization(nameof(_groupPermission.VIEWCONFIGUREDEXCLUSIONPLAYER), Localize(CONFIGURABLE_EXCLUSION_KEY), ref _sessionInfo, ref _groupPermission, this.ucMessage);
            if (isValid && !IsPostBack)
            {
                BindGridData();
                AuthorizationFlow();
            }
        }

        /// <summary>
        /// Handles the PageIndexChanging event of the ConfiguredExclusionGrid control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="GridViewPageEventArgs"/> instance containing the event data.</param>
        protected void ConfiguredExclusionGrid_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                ResetMessages();
                long patronId = 0;
                long.TryParse(Session[PLAYER_ID]?.ToString(), out patronId);
                if (patronId > 0)
                {
                    configuredExclusionGrid.PageIndex = e.NewPageIndex;
                    BindGridData();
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
                else
                {
                    ExclusionError(ModalType.Error, Globalize(GlobalResourceKeys.SESSION_EXPIRY_MESSAGE), false);
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        /// <summary>
        /// Handles the Click event of the btnAddExclusion control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnAddExclusion_Click(object sender, EventArgs e)
        {
            try
            {
                ResetMessages();
                ViewState[IS_EDIT] = null;
                long patronId = 0;
                long.TryParse(Session[PLAYER_ID]?.ToString(), out patronId);
                Session[IS_EDIT] = false;
                if (_groupPermission.ADDCONFIGUREDEXCLUSIONPLAYER && patronId > 0)
                {
                    ddlExclusionPlans.Enabled = true;
                    txtEndDate.Enabled = chkNoEndDate.Enabled = _groupPermission.EXCLUSIONMODIFYDATES;
                    hdnDateEditPermission.Value = _groupPermission.EXCLUSIONMODIFYDATES ? "1" : "0";
                    lstExclusionPlanNames.Items.Clear();
                    lstExclusionPlanNames.Visible = true;
                    txtExclusionPlanNameValue.Visible = false;
                    divTransactionDate.Visible = false;
                    BindExclusionModal();
                    string header = Localize(ADD_CONFIGURABLE_EXCLUSION_KEY).Replace(SINGLE_QUOTE, REPLACE_SINGLE_QUOTE);
                    ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowExclusionModal('" + header + "');", true);
                    upExclusionModal.Update();
                }
                else if (patronId == 0)
                {
                    ExclusionError(ModalType.Error, Globalize(GlobalResourceKeys.SESSION_EXPIRY_MESSAGE), false);
                }
                else
                {
                    ExclusionError(ModalType.Error, Globalize(GlobalResourceKeys.UNAUTHORIZED_ACCESS_MESSAGE_KEY), false);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        /// <summary>
        /// Handles the SelectedIndexChanged event of the ddlExclusionPlans control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void ddlExclusionPlans_SelectedIndexChanged(object sender, EventArgs e)
        {
            long exclusionPlanId = 0;
            long.TryParse(ddlExclusionPlans.SelectedValue, out exclusionPlanId);
            ddlExclusionPlans.ToolTip = ddlExclusionPlans.SelectedItem?.Text;
            chkNoEndDate.Checked = false;
            try
            {
                if (exclusionPlanId > 0)
                {
                    _manager = new ExclusionManagementManager();
                    List<ExclusionPlan> exclusionPlans = _manager.GetAllConfigurableExclusion(exclusionPlanId, true, true);
                    ExclusionPlan plan = exclusionPlans.FirstOrDefault(x => x.ExclusionPlanId == exclusionPlanId);
                    var properties = _manager.GetAllProperties(true);
                    if (plan != null)
                    {
                        hdnTimePeriod.Value = plan.TimePeriod;
                        hdnTimeValue.Value = Convert.ToString(plan.TimeValue);
                        if (plan.Property != null)
                        {
                            List<string> propertyIds = plan.Property.Split(',').ToList();
                            var lstPropertyName = new List<string>();
                            foreach (var property in properties)
                            {
                                if (propertyIds.Any(x => x == property.PropertyId.ToString()))
                                {
                                    lstPropertyName.Add(property.PropertyName);
                                }
                            }
                            txtProperties.Text = string.Join(", ", lstPropertyName).ToString();
                        }
                        SetEndDate();
                        BindExclusionPlanNames(planNames: null, playerId: Convert.ToInt64(Session[PLAYER_ID]), statusCodeId: exclusionPlanId);
                    }
                    else
                    {
                        BindExclusionModal();
                    }
                }
                else
                {
                    BindExclusionModal();
                }

                upExclusionModal.Update();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        /// <summary>
        /// Handles the Click event of the btnSuccessProceed control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnSuccessProceed_Click(object sender, EventArgs e)
        {
            bool IsEdit = false;
            if (ViewState[IS_EDIT] != null)
                bool.TryParse(ViewState[IS_EDIT].ToString(), out IsEdit);
            try
            {
                if (ValidateData())
                {
                    DateTime startDate;
                    DateTime? endDate = null;
                    DateTime parsedDate;
                    long exclusionPlanId = 0;
                    DateTime.TryParseExact(txtStartDate.Text, GlobalConstants.MM_DD_YYYY_DateFormat, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out startDate);
                    if (!chkNoEndDate.Checked)
                    {
                        DateTime.TryParseExact(txtEndDate.Text, GlobalConstants.MM_DD_YYYY_DateFormat, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out parsedDate);
                        endDate = parsedDate;
                    }
                    var planBeingEdited = this.ViewState[SELECTED_EXCLUSION_PLAN] as ExclusionPlan;
                    long.TryParse(ddlExclusionPlans.SelectedValue, out exclusionPlanId);
                    this.AddEditExclusionPlan(IsEdit, startDate, endDate, exclusionPlanId);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        /// <summary>
        /// Adds the edit exclusion plan.
        /// </summary>
        /// <param name="IsEdit">if set to <c>true</c> [is edit].</param>
        /// <param name="startDate">The start date.</param>
        /// <param name="endDate">The end date.</param>
        /// <param name="exclusionPlanId">The exclusion plan identifier.</param>
        /// <param name="exclusionPlanNameId">The exclusion plan name identifier.</param>
        private void AddEditExclusionPlan(bool IsEdit, DateTime startDate, DateTime? endDate, long exclusionPlanId, short? exclusionPlanNameId = null)
        {
            long propertyId = 0;

            long patronId = 0;
            List<string> planNameIds = new List<string>();
            patronId = Convert.ToInt64(Session[PLAYER_ID]);
            if (Session[DEFAULT_PROPERTY] != null)
            {
                propertyId = Convert.ToInt64(Session[DEFAULT_PROPERTY]);
            }

            foreach (ListItem planNameItem in lstExclusionPlanNames.Items)
            {
                if (planNameItem.Selected)
                {
                    planNameIds.Add(planNameItem.Value);
                }
            }
            string planNameIDsCsv = planNameIds.IsNullOrEmpty() ? "0" : string.Join(",", planNameIds);
            if (Convert.ToBoolean(Session[IS_EDIT]) && exclusionPlanNameId == null && planNameIDsCsv.Length == 1)
            {
                exclusionPlanNameId = Convert.ToInt16(planNameIDsCsv);
            }
            //Introduce the Function Authorization
            var playerFunction = new PlayerFunction()
            {
                Authorized = false,
                FunctionValue1 = exclusionPlanId.ToString(),
                FunctionValue2 = propertyId.ToString(),
                FunctionValue3 = txtStartDate.Text,
                FunctionValue4 = chkNoEndDate.Checked ? string.Empty : txtEndDate.Text,
                FunctionValue5 = planNameIDsCsv,
                FunctionValue6 = txtComment.Text,
                FunctionValue7 = Convert.ToString(exclusionPlanNameId),
                PlayerID = patronId.ToString(),
                PlayerFunctionType = OverRideType.AddConfigExclusion
            };
            string js = FormDAL.OverrideJS(OverRideType.AddConfigExclusion);
            if (js != string.Empty)
            {
                Session[IS_OVERRIDE] = true;
                Session[PLAYER_FUNCTION] = playerFunction;
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "Timer", js.Replace("NewAuthentication", "showSecAuthorizeModalPopup"), true);
            }
            else
            {
                AssignExclusionPlanToPatron(exclusionPlanId, propertyId, patronId, startDate, endDate, planNameIDsCsv, txtComment.Text, exclusionPlanNameId, true);
            }
        }

        /// <summary>
        /// Handles the Cancel event of the ucMessage control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void ucMessage_Cancel(object sender, EventArgs e)
        {
            bool state = false;
            this.ViewState[SELECTED_EXCLUSION_PLAN_ID] = this.ViewState[SELECTED_EXCLUSION_PLAN_NAME_ID] = null;
            if ((this.ViewState[PLAN_REMOVAL_CONFIRMATION_MESSAGE_KEY] == null
                || !bool.TryParse(this.ViewState[PLAN_REMOVAL_CONFIRMATION_MESSAGE_KEY].ToString(), out state))
                && (this.ViewState[PLAN_UPDATE_CONFIRMATION_MESSAGE_KEY] == null
                || !bool.TryParse(this.ViewState[PLAN_UPDATE_CONFIRMATION_MESSAGE_KEY].ToString(), out state)))
            {
                Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            }
            else if (this.ViewState[PLAN_REMOVAL_CONFIRMATION_MESSAGE_KEY] != null
                && bool.TryParse(this.ViewState[PLAN_REMOVAL_CONFIRMATION_MESSAGE_KEY].ToString(), out state))
            {
                this.ViewState[PLAN_REMOVAL_CONFIRMATION_MESSAGE_KEY] = false;
            }
            else if (this.ViewState[PLAN_UPDATE_CONFIRMATION_MESSAGE_KEY] != null
                && bool.TryParse(this.ViewState[PLAN_UPDATE_CONFIRMATION_MESSAGE_KEY].ToString(), out state))
            {
                this.ViewState[PLAN_UPDATE_CONFIRMATION_MESSAGE_KEY] = false;
                string header = Localize(EDIT_PLAYER_CONFIGURABLE_EXCLUSION_HEADER_KEY).Replace(SINGLE_QUOTE, REPLACE_SINGLE_QUOTE);
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowExclusionModal('" + header + "');", true);
            }
        }

        /// <summary>
        /// Handles the Click event of the btnRemove control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnRemove_Click(object sender, EventArgs e)
        {
            ResetMessages();
            Session[IS_EDIT] = false;
            DataControlFieldCell data = (DataControlFieldCell)(((System.Web.UI.Control)(sender)).Parent);
            HiddenField hdnExclusionType = (HiddenField)data.FindControl("hdnExclusionType");
            HiddenField hdnExclusion = (HiddenField)data.FindControl("hdnExclusionID");
            this.ViewState[SELECTED_EXCLUSION_PLAN_ID] = hdnExclusion.Value;
            HiddenField hdnExclusionPlanNameId = (HiddenField)data.FindControl("hdnExclusionPlanNameId");
            this.ViewState[SELECTED_EXCLUSION_PLAN_NAME_ID] = hdnExclusionPlanNameId.Value;
            if (!string.IsNullOrWhiteSpace(hdnExclusionType.Value))
            {
                this.ViewState[PLAN_REMOVAL_CONFIRMATION_MESSAGE_KEY] = true;
                this.InvokeMessagePopup(ucMessage, true, true, Globalize(GlobalResourceKeys.NO_KEY), Globalize(GlobalResourceKeys.YES_KEY), Localize(PLAN_REMOVAL_CONFIRMATION_MESSAGE_KEY), Globalize(GlobalResourceKeys.CONFIRM_POPUP_HEADER_KEY), ModalType.Warning, isOnMasterPage: false);
            }
        }

        /// <summary>
        /// Handles the Click event of the btnEdit control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                long patronId = Convert.ToInt64(Session[PLAYER_ID]);
                if (patronId == 0)
                {
                    ExclusionError(ModalType.Error, Globalize(GlobalResourceKeys.SESSION_EXPIRY_MESSAGE), false);
                }
                else
                {
                    ExclusionError(ModalType.None, string.Empty, false);
                    long exclusionPlanid; short exclusionPlanNameId;
                    DataControlFieldCell data = (DataControlFieldCell)(((System.Web.UI.Control)(sender)).Parent);
                    HiddenField hdnExclusion = (HiddenField)data.FindControl("hdnExclusionID");
                    exclusionPlanid = Convert.ToInt64(hdnExclusion.Value);
                    HiddenField hdnExclusionPlanNameId = (HiddenField)data.FindControl("hdnExclusionPlanNameId");
                    short.TryParse(hdnExclusionPlanNameId?.Value, out exclusionPlanNameId);
                    if (_groupPermission.EXCLUSIONMODIFYDATES)
                    {
                        lstExclusionPlanNames.Visible = true;
                        txtExclusionPlanNameValue.Visible = false;
                        ViewState[IS_EDIT] = true;
                        Session[IS_EDIT] = true;
                        var planNames = BindExclusionModal(exclusionPlanid, exclusionPlanNameId);
                        BindExclusionProperty(exclusionPlanid);
                        BindExclusionPlanNames(planNames, exclusionPlanNameId);
                        ddlExclusionPlans.Enabled = false;
                        txtEndDate.Enabled = !chkNoEndDate.Checked;
                        lstExclusionPlanNames.Enabled = false;
                        divTransactionDate.Visible = false;
                        string header = Localize(EDIT_PLAYER_CONFIGURABLE_EXCLUSION_HEADER_KEY).Replace(SINGLE_QUOTE, REPLACE_SINGLE_QUOTE);
                        ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowExclusionModal('" + header + "');", true);
                        upExclusionModal.Update();
                    }
                    else
                    {
                        ExclusionError(ModalType.Error, Globalize(GlobalResourceKeys.UNAUTHORIZED_ACCESS_MESSAGE_KEY), false);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        protected void txtStartDate_OnTextChanged(object sender, EventArgs e)
        {
            SetEndDate();
            upExclusionModal.Update();
        }

        /// <summary>
        /// Handles the Yes event of the deleteConfirmPopup control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void ucMessage_Yes(object sender, EventArgs e)
        {
            long exclusionPlanId;
            short exclusionPlanNameId;
            try
            {
                if (long.TryParse(this.ViewState[SELECTED_EXCLUSION_PLAN_ID]?.ToString(), out exclusionPlanId) && short.TryParse(this.ViewState[SELECTED_EXCLUSION_PLAN_NAME_ID]?.ToString(), out exclusionPlanNameId))
                {
                    bool isRunningAction = false;
                    if (bool.TryParse(this.ViewState[PLAN_REMOVAL_CONFIRMATION_MESSAGE_KEY]?.ToString(), out isRunningAction) && isRunningAction)
                    {
                        this.ViewState[PLAN_REMOVAL_CONFIRMATION_MESSAGE_KEY] = false;
                        long propertyId = 0;
                        long patronId = 0;
                        ResetMessages();
                        if (long.TryParse(Session[DEFAULT_PROPERTY]?.ToString(), out propertyId)
                            && long.TryParse(Session[PLAYER_ID]?.ToString(), out patronId))
                        {
                            var playerFunction = new PlayerFunction()
                            {
                                Authorized = false,
                                FunctionValue1 = exclusionPlanId.ToString(),
                                FunctionValue2 = propertyId.ToString(),
                                FunctionValue3 = exclusionPlanNameId.ToString(),
                                PlayerID = patronId.ToString(),
                                PlayerFunctionType = OverRideType.RemoveConfigExclusion
                            };
                            string js = FormDAL.OverrideJS(OverRideType.RemoveConfigExclusion);
                            if (js != string.Empty)
                            {
                                //Introduce the Function Authorization
                                Session[IS_OVERRIDE] = true;
                                Session[PLAYER_FUNCTION] = playerFunction;
                                ScriptManager.RegisterStartupScript(Page, this.GetType(), "Timer", js.Replace("NewAuthentication", "showSecAuthorizeModalPopup"), true);
                            }
                            else
                            {
                                this.ClearSession();
                                this.RemovePlayerExclusion(exclusionPlanId, exclusionPlanNameId, propertyId, patronId, _sessionInfo.LoginName);
                            }
                        }
                        else if (patronId == 0)
                        {
                            ExclusionError(ModalType.Error, Globalize(GlobalResourceKeys.SESSION_EXPIRY_MESSAGE), false);
                        }
                    }
                    else if (bool.TryParse(this.ViewState[PLAN_UPDATE_CONFIRMATION_MESSAGE_KEY]?.ToString(), out isRunningAction) && isRunningAction)
                    {
                        this.ViewState[PLAN_UPDATE_CONFIRMATION_MESSAGE_KEY] = false;
                        DateTime startDate;
                        DateTime endDate;
                        if (DateTime.TryParse(this.ViewState[SELECTED_START_DATE]?.ToString(), out startDate))
                        {
                            this.ViewState[SELECTED_START_DATE] = null;
                            this.AddEditExclusionPlan(true, startDate, DateTime.TryParse(this.ViewState[SELECTED_END_DATE]?.ToString(), out endDate) ? endDate : default(DateTime?), exclusionPlanId, exclusionPlanNameId);
                            this.ViewState[SELECTED_END_DATE] = null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }
        #endregion

        #region Private Methods
        /// <summary>
        /// Binds the grid data.
        /// </summary>
        /// <param name="sender">The sender.</param>
        private void BindGridData()
        {
            string groupList = string.Empty;
            long patronId = Convert.ToInt64(Session[PLAYER_ID]);
            if (Session[ADGROUPS] != null)
            {
                groupList = Convert.ToString(Session[ADGROUPS]);
            }
            _manager = new ExclusionManagementManager();
            try
            {
                DateTime clientTime = DateTime.Now;
                TimeZoneInfo localZone = null;
                if (Session["TimeZone"] != null)
                {
                    localZone = TimeZoneInfo.FindSystemTimeZoneById(Session["TimeZone"].ToString());
                    clientTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, localZone);
                }
                List<ExclusionPlan> exclusionPlans = _manager.GetPatronExclusions(patronId, clientTime, groupList, localZone, true).
                    OrderBy(d => d.StatusCode).
                    ThenByDescending(d => d.EndDate == String.Empty ? DateTime.MaxValue : Convert.ToDateTime(d.EndDate)).ToList();
                ViewState[PATRON_EXCLUSION_PLAN] = exclusionPlans;
                configuredExclusionGrid.DataSource = exclusionPlans;
                configuredExclusionGrid.DataBind();

                if (_IsFLExclusion)
                {
                    DisableControl();
                }
                else
                {
                    configuredExclusionGrid.Columns[7].Visible = (_groupPermission != null && _groupPermission.REMOVECONFIGUREDEXCLUSIONPLAYER) && exclusionPlans.Any(x => x.IsRemovable);
                    configuredExclusionGrid.Columns[8].Visible = (_groupPermission != null && _groupPermission.EXCLUSIONMODIFYDATES);
                }
                upExclusionGrid.Update();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        /// <summary>
        /// Binds the exclusion modal.
        /// </summary>
        private void BindExclusionModal()
        {
            string groupList = string.Empty;
            if (Session[ADGROUPS] != null)
            {
                groupList = Convert.ToString(Session[ADGROUPS]);
            }
            long patronId = Convert.ToInt64(Session[PLAYER_ID]);

            _manager = new ExclusionManagementManager();
            List<ExclusionPlan> exclusionPlans = _manager.GetAllConfigurableExclusion(0, false, true, groupList, patronId);
            exclusionPlans.Insert(0, new ExclusionPlan() { ExclusionPlanId = 0, ExclusionPlanName = Globalize(SELECT_KEY) });
            ddlExclusionPlans.DataSource = exclusionPlans;
            ddlExclusionPlans.DataTextField = nameof(ExclusionPlan.ExclusionPlanName);
            ddlExclusionPlans.DataValueField = nameof(ExclusionPlan.ExclusionPlanId);
            ddlExclusionPlans.DataBind();

            txtComment.Text = string.Empty;
            txtDescription.Text = string.Empty;
            txtStartDate.Text = string.Empty;
            txtEndDate.Text = string.Empty;
            chkNoEndDate.Checked = false;
            txtProperties.Text = string.Empty;
        }

        /// <summary>
        /// Validates the data.
        /// </summary>
        /// <returns></returns>
        private bool ValidateData()
        {
            DateTime startDate;
            DateTime endDate;
            bool success = true;
            long exclusionPlanId = 0;
            long.TryParse(ddlExclusionPlans.SelectedValue, out exclusionPlanId);
            long patronId = 0;
            long.TryParse(Session[PLAYER_ID]?.ToString(), out patronId);

            if (exclusionPlanId <= 0)
            {
                success = false;
                ExclusionError(ModalType.Error, Localize(INVALID_EXCLUSION_PLAN_KEY), true);
            }
            else if (!DateTime.TryParseExact(txtStartDate.Text, GlobalConstants.MM_DD_YYYY_DateFormat, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out startDate))
            {
                success = false;
                ExclusionError(ModalType.Error, Localize(INVALID_START_DATE_KEY), true);
            }
            else if (!DateTime.TryParseExact(txtEndDate.Text, GlobalConstants.MM_DD_YYYY_DateFormat, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out endDate) && !chkNoEndDate.Checked)
            {
                success = false;
                ExclusionError(ModalType.Error, Localize(INVALID_END_DATE_KEY), true);
            }
            else if (startDate > endDate && !chkNoEndDate.Checked)
            {
                success = false;
                ExclusionError(ModalType.Error, Localize(INVALID_START_DATE_MESSAGE_KEY), true);
            }
            else if (patronId == 0)
            {
                success = false;
                ExclusionError(ModalType.Error, Globalize(GlobalResourceKeys.SESSION_EXPIRY_MESSAGE), true);
            }

            return success;
        }

        /// <summary>
        /// Exclusions the error.
        /// </summary>
        /// <param name="modalType">Type of the modal.</param>
        /// <param name="displayMessage">The display message.</param>
        /// <param name="isModalError">if set to <c>true</c> [is modal error].</param>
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
        /// Resets the messages.
        /// </summary>
        private void ResetMessages()
        {
            gridSuccessMessage.Visible = warningMessage.Visible = errorMessage.Visible =
            gridWarningMessage.Visible = gridErrorMessage.Visible = false;
        }

        /// <summary>
        /// Assigns the exclusion plan to patron.
        /// </summary>
        /// <param name="exclusionPlanId">The exclusion plan identifier.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="patronId">The patron identifier.</param>
        /// <param name="startDate">The start date.</param>
        /// <param name="endDate">The end date.</param>
        /// <param name="planNameIds">The plan name ids.</param>
        /// <param name="comment">The comment.</param>
        /// <param name="planNameId">The plan name identifier.</param>
        /// <param name="isModalError">if set to <c>true</c> [is modal error].</param>
        /// <param name="hidePopUp">if set to <c>true</c> [hide pop up].</param>
        /// <param name="isOverrideLog">if set to <c>true</c> [is override log].</param>
        private void AssignExclusionPlanToPatron(long exclusionPlanId, long propertyId, long patronId, DateTime startDate, DateTime? endDate, string planNameIds,
                                             string comment, short? planNameId, bool isModalError = true, bool hidePopUp = true, bool isOverrideLog = false)
        {
            bool IsEdit = false;
            long output;
            string properyName = string.Empty;
            if (Session[IS_EDIT] != null)
                bool.TryParse(Session[IS_EDIT].ToString(), out IsEdit);
            var updateParams = new UpdateExclusionPlanParams
            {
                ExclusionPlanId = exclusionPlanId,
                PropertyId = propertyId,
                PatronId = patronId,
                StartDate = startDate,
                EndDate = endDate,
                DbAction = DBAction.INSERT,
                Active = true,
                LoggedInUser = _sessionInfo.LoginName,
                Authorizer = _sessionInfo.LoginName,
                IsEdit = IsEdit,
                PlanNameIds = planNameIds,
                Comment = comment,
                PlanNameId = planNameId
            };
            (output, properyName) = this.UpdateExclusionPlan(updateParams);
            Session[IS_EDIT] = false;
            if ((ErrorCodes)output == ErrorCodes.Error && !string.IsNullOrWhiteSpace(properyName))
            {
                //Error Encountered
                ExclusionError(ModalType.Warning, string.Format(Localize("ErrorProperties"), properyName), true);
            }
            else if ((ErrorCodes)output == ErrorCodes.Error)
            {
                //Error Encountered
                ExclusionError(ModalType.Error, Localize(ERROR_MESSAGE_KEY), isModalError);
            }
            else if ((ErrorCodes)output == ErrorCodes.Warning)
            {
                //Already Assigned
                ExclusionError(ModalType.Warning, Localize(WARNING_MESSAGE_KEY), isModalError);
            }
            else
            {
                if (Session["str_UniversalPlayerID"] != null)
                {
                    string universalPlayerId = Session["str_UniversalPlayerID"].ToString();
                    ClearCache(universalPlayerId, propertyId);
                }

                //Success
                if (isOverrideLog)
                {
                    FormDAL.InsertOverridingLog(Request.UserHostAddress, Session[GlobalConstants.AUTH_COMMENT] as string, _sessionInfo.LoginName, _sessionInfo.LoginName, string.Empty, string.Empty, patronId, propertyId, OverRideType.AddConfigExclusion, GlobalConstants.OasisLoyaltyApp, output, FormDAL.longornull(Session[GlobalConstants.AUTH_REASON]), FormDAL.longornull(Session[GlobalConstants.AUTH_PASSWORD]));
                }
                ExclusionError(ModalType.Success, Localize(IsEdit ? EDIT_SUCCESS_MESSAGE_KEY : SUCCESS_MESSAGE_KEY), isModalError);
                this.SetDAPStatusInSession(patronId);
                BindGridData();
                if (hidePopUp)
                {
                    ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "HideExclusionModal();", true);
                }
            }
        }

        private void SetDAPStatusInSession(long playerId)
        {
            DateTime clientTime = DateTime.Now;
            if (Session["TimeZone"] != null)
            {
                TimeZoneInfo localZone = TimeZoneInfo.FindSystemTimeZoneById(Session["TimeZone"].ToString());
                clientTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, localZone);
            }

            List<PlayerExclusionFlagStatus> exclusionFlagStatus = _manager.GetPatronExclusionsPlanStatus(playerId, clientTime);
            Session[GlobalConstants.DAP] = !exclusionFlagStatus.IsNullOrEmpty() && exclusionFlagStatus.Any(x => x.IsPlayerExclusion && !x.IsLocalExclusion && !x.IsConfigurableExclusion);
        }

        /// <summary>
        /// Authorizations the flow.
        /// </summary>
        private void AuthorizationFlow()
        {
            //Common Variable Declaration
            long exclusionPlanId = 0;
            long propertyId = 0;
            long patronId;
            PlayerFunction playerFunction = Session[PLAYER_FUNCTION] as PlayerFunction;
            if (playerFunction != null
                && playerFunction.Authorized
                && long.TryParse(playerFunction.FunctionValue1, out exclusionPlanId)
                && long.TryParse(Session[PLAYER_ID]?.ToString(), out patronId)
                && long.TryParse(Session[DEFAULT_PROPERTY]?.ToString(), out propertyId)
                && playerFunction.PlayerID.Equals(patronId.ToString()))
            {
                switch (playerFunction.PlayerFunctionType)
                {
                    case OverRideType.AddConfigExclusion:
                        {
                            DateTime startDate;
                            DateTime? endDate = null;
                            DateTime parsedDate;

                            DateTime.TryParseExact(playerFunction.FunctionValue3, GlobalConstants.MM_DD_YYYY_DateFormat, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out startDate);
                            if (!string.IsNullOrEmpty(playerFunction.FunctionValue4))
                            {
                                DateTime.TryParseExact(playerFunction.FunctionValue4, GlobalConstants.MM_DD_YYYY_DateFormat, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out parsedDate);
                                endDate = parsedDate;
                            }

                            short exclusionPlanNameId;
                            this.AssignExclusionPlanToPatron(exclusionPlanId, propertyId, patronId, startDate, endDate, playerFunction.FunctionValue5, playerFunction.FunctionValue6,
                                                             short.TryParse(playerFunction.FunctionValue7?.ToString(), out exclusionPlanNameId) ? exclusionPlanNameId : (short?)null, false, false, true);
                        }
                        break;
                    case OverRideType.RemoveConfigExclusion:
                        {
                            this.RemovePlayerExclusion(exclusionPlanId, short.Parse(playerFunction.FunctionValue3), propertyId, patronId, playerFunction.FunctionValue4, playerFunction.Authorized);
                        }
                        break;
                }

                ClearSession();
            }
        }

        /// <summary>
        /// Clears the session.
        /// </summary>
        private void ClearSession()
        {
            Session[IS_OVERRIDE] = false;
            Session[GlobalConstants.AUTH_COMMENT] = null;
            Session[GlobalConstants.AUTH_REASON] = null;
            Session[GlobalConstants.AUTH_PASSWORD] = null;
            Session[PLAYER_FUNCTION] = null;
            Session[IS_EDIT] = false;
        }

        /// <summary>
        /// Updates the exclusion plan.
        /// </summary>
        /// <param name="exclusionPlanId">The exclusion plan identifier.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="patronId">The patron identifier.</param>
        /// <param name="startDate">The start date.</param>
        /// <param name="endDate">The end date.</param>
        /// <param name="dbAction">The database action.</param>
        /// <param name="active">if set to <c>true</c> [active].</param>
        /// <param name="loggedInUser">The logged in user.</param>
        /// <param name="authorizer">The authorizer.</param>
        /// <param name="isEdit">if set to <c>true</c> [is edit].</param>
        /// <param name="planNameIds">The plan name ids.</param>
        /// <param name="comment">The comment.</param>
        /// <param name="planNameId">The plan name identifier.</param>
        /// <returns></returns>
        private (long, string) UpdateExclusionPlan(UpdateExclusionPlanParams updateParams)
        {
            ExclusionPlan plan = new ExclusionPlan()
            {
                ExclusionPlanId = updateParams.ExclusionPlanId,
                CreatedBy = updateParams.LoggedInUser,
                UpdatedBy = updateParams.LoggedInUser,
                Active = updateParams.Active,
                CreatedPropertyID = updateParams.PropertyId,
                Source = GlobalConstants.WebApp,
                Authorizer = updateParams.Authorizer,
                Operation = ((char)updateParams.DbAction).ToString(),
                ExclusionPlanNameIds = updateParams.PlanNameIds,
                Comment = updateParams.Comment,
                ExclusionPlanNameId = updateParams.PlanNameId
            };
            _manager = new ExclusionManagementManager();
            return _manager.AssignExclusionToPatron(plan, updateParams.PatronId, updateParams.StartDate, updateParams.EndDate, updateParams.IsEdit);
        }

        /// <summary>
        /// Removes the player exclusion.
        /// </summary>
        /// <param name="exclusionPlanid">The exclusion planid.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="patronId">The patron identifier.</param>
        /// <param name="planNameId">The planname  identifier.</param>
        /// <param name="loginUser">The login user.</param>
        /// <param name="isOverrideLog">if set to <c>true</c> [is authorized].</param>
        /// <returns></returns>
        private void RemovePlayerExclusion(long exclusionPlanid, short planNameId, long? propertyId, long patronId, string authorizer, bool isOverrideLog = false)
        {
            if (ViewState[PATRON_EXCLUSION_PLAN] != null)
            {
                List<ExclusionPlan> exclusionPlans = ViewState[PATRON_EXCLUSION_PLAN] as List<ExclusionPlan>;
                if (!exclusionPlans.IsNullOrEmpty() && exclusionPlans.Any(x => x.ExclusionPlanId.Equals(exclusionPlanid)))
                {
                    try
                    {
                        var expiryDate = DateTime.Now.Date;
                        long output; string propertyName = string.Empty;

                        var updateParams = new UpdateExclusionPlanParams
                        {
                            ExclusionPlanId = exclusionPlanid,
                            PropertyId = propertyId,
                            PatronId = patronId,
                            StartDate = DateTime.Now,
                            EndDate = expiryDate,
                            DbAction = DBAction.DELETE,
                            Active = false,
                            LoggedInUser = _sessionInfo.LoginName,
                            Authorizer = authorizer,
                            IsEdit = false,
                            PlanNameIds = planNameId.ToString(),
                            Comment = isOverrideLog ? Convert.ToString(Session[GlobalConstants.AUTH_COMMENT]) : "",
                            PlanNameId = planNameId
                        };
                        (output, propertyName) = this.UpdateExclusionPlan(updateParams);
                        if (output > Convert.ToInt64(ErrorCodes.Warning))
                        {
                            if (Session["str_UniversalPlayerID"] != null && propertyId.HasValue)
                            {
                                string universalPlayerId = Session["str_UniversalPlayerID"].ToString();
                                ClearCache(universalPlayerId, propertyId.Value);
                            }
                            //Success
                            if (isOverrideLog)
                            {
                                var plan = exclusionPlans.FirstOrDefault(x => x.ExclusionPlanId.Equals(exclusionPlanid));
                                FormDAL.InsertOverridingLog(Request.UserHostAddress, Session[GlobalConstants.AUTH_COMMENT] as string, authorizer, _sessionInfo.LoginName, string.Empty, string.Empty, patronId, propertyId.GetValueOrDefault(), OverRideType.RemoveConfigExclusion, GlobalConstants.OasisLoyaltyApp, plan.PlayerStatusCodeId.GetValueOrDefault(), FormDAL.longornull(Session[GlobalConstants.AUTH_REASON]), FormDAL.longornull(Session[GlobalConstants.AUTH_PASSWORD]));
                            }
                            ExclusionError(ModalType.Success, Localize(SUCCESS_DELETION_MESSAGE_KEY), true);
                            this.SetDAPStatusInSession(patronId);
                            BindGridData();
                        }
                        else if (((ErrorCodes)output == ErrorCodes.Error) && !string.IsNullOrWhiteSpace(propertyName))
                        {
                            //Error Encountered
                            ExclusionError(ModalType.Warning,string.Format(Localize("ErrorProperties"),propertyName), false);
                        }
                        else
                        {
                            //Error Encountered
                            ExclusionError(ModalType.Error, Localize(ERROR_MESSAGE_KEY), true);
                        }
                    }
                    catch (Exception ex)
                    {
                        ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                    }
                }
            }
        }

        private void SetEndDate()
        {
            ResetMessages();
            DateTime startDate;
            var endDate = DateTime.Now;
            if (!string.IsNullOrEmpty(hdnTimeValue.Value) && !string.IsNullOrEmpty(hdnTimePeriod.Value) && DateTime.TryParseExact(txtStartDate.Text, GlobalConstants.MM_DD_YYYY_DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out startDate))
            {
                const int weeks = 7;
                int timeValue = Convert.ToInt32(hdnTimeValue.Value);
                string timePeriod = hdnTimePeriod.Value;

                switch (((TimePeriod)Enum.Parse(typeof(TimePeriod), timePeriod)))
                {
                    case TimePeriod.DD:
                        endDate = startDate.AddDays(timeValue);
                        break;
                    case TimePeriod.WK:
                        endDate = startDate.AddDays(weeks * timeValue);
                        break;
                    case TimePeriod.MM:
                        endDate = startDate.AddMonths(timeValue);
                        break;
                    case TimePeriod.YY:
                        endDate = startDate.AddYears(timeValue);
                        break;
                }
                endDate = endDate.AddDays(-1);
                if (endDate.Date < DateTime.Now.Date)
                {
                    txtEndDate.Text = string.Empty;
                    ExclusionError(ModalType.Error, Localize(ENDDATE_GREATER_THAN_CURRENTDATE), true);
                }
                else
                {
                    txtEndDate.Text = endDate.ToString(GlobalConstants.MM_DD_YYYY_DateFormat, CultureInfo.InvariantCulture);
                }
            }
            else
            {
                txtEndDate.Text = string.Empty;
            }
            txtEndDate.Enabled = _groupPermission.EXCLUSIONMODIFYDATES;
            chkNoEndDate.Checked = false;
        }
        #endregion

        protected void lnkView_Click(object sender, EventArgs e)
        {
            try
            {
                long patronId = Convert.ToInt64(Session[PLAYER_ID]);
                if (patronId == 0)
                {
                    ExclusionError(ModalType.Error, Globalize(GlobalResourceKeys.SESSION_EXPIRY_MESSAGE), false);
                }
                else
                {
                    long exclusionPlanid;
                    short exclusionPlanNameId;
                    DataControlFieldCell data = (DataControlFieldCell)(((System.Web.UI.Control)(sender)).Parent);
                    HiddenField hdnExclusion = (HiddenField)data.FindControl("hdnExclusionID");
                    HiddenField hdnExclusionPlanNameId = (HiddenField)data.FindControl("hdnExclusionPlanNameId");
                    exclusionPlanid = Convert.ToInt64(hdnExclusion.Value);
                    short.TryParse(hdnExclusionPlanNameId?.Value, out exclusionPlanNameId);
                    if (_groupPermission.VIEWCONFIGUREDEXCLUSIONPLAYER)
                    {
                        var planNames = BindExclusionModal(exclusionPlanid, exclusionPlanNameId);
                        BindExclusionProperty(exclusionPlanid);
                        lstExclusionPlanNames.Visible = false;
                        txtExclusionPlanNameValue.Visible = true;
                        BindExclusionPlanNames(planNames, exclusionPlanNameId);
                        string header = Localize(VIEW_PLAYER_EXCLUSION).Replace(SINGLE_QUOTE, REPLACE_SINGLE_QUOTE);
                        ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowPopUp('" + header + "');", true);
                        upExclusionModal.Update();
                    }
                    else
                    {
                        ExclusionError(ModalType.Error, Globalize(GlobalResourceKeys.UNAUTHORIZED_ACCESS_MESSAGE_KEY), false);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        /// <summary>
        /// Bind Exclusion Plan detail by ExclusionId
        /// </summary>
        /// <param name="ExclusionId">The exclusion identifier.</param>
        /// <param name="ExclusionPlanNameId">The exclusion plan name identifier.</param>
        /// <returns></returns>
        private List<string> BindExclusionModal(long ExclusionId, short ExclusionPlanNameId)
        {
            string groupList = string.Empty;
            List<string> planNames = new List<string>();
            long patronId = Convert.ToInt64(Session[PLAYER_ID]);
            if (Session[ADGROUPS] != null)
            {
                groupList = Convert.ToString(Session[ADGROUPS]);
            }
            _manager = new ExclusionManagementManager();

            try
            {
                DateTime clientTime = DateTime.Now;
                TimeZoneInfo localZone = null;
                if (Session["TimeZone"] != null)
                {
                    localZone = TimeZoneInfo.FindSystemTimeZoneById(Session["TimeZone"].ToString());
                    clientTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, localZone);
                }
                List<ExclusionPlan> exclusionPlans = _manager.GetPatronExclusions(patronId, clientTime, groupList, localZone, true);
                planNames.Add(ExclusionPlanNameId.ToString());
                ExclusionPlan plan = exclusionPlans?.FirstOrDefault(x => x.ExclusionPlanId == ExclusionId && x.ExclusionPlanNameId == ExclusionPlanNameId);
                if (plan != null)
                {
                    this.ViewState[SELECTED_EXCLUSION_PLAN] = plan;
                    txtStartDate.Text = plan.StartDate;
                    txtEndDate.Text = plan.EndDate;
                    txtComment.Text = plan.Comment;
                    txtDescription.Text = plan.ExclusionPlanDescription;
                    txtTransactionDate.Text = Convert.ToString(plan.TransactionDateTime);
                    if (string.IsNullOrEmpty(plan.EndDate))
                        chkNoEndDate.Checked = true;
                    else
                        chkNoEndDate.Checked = false;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }

            return planNames;
        }
        /// <summary>
        /// Bind Exclusion properties on behalf of exclusion
        /// </summary>
        /// <param name="ExclusionId"></param>
        private void BindExclusionProperty(long ExclusionId)
        {
            _manager = new ExclusionManagementManager();

            List<ExclusionPlan> exclusionPlans = _manager.GetAllConfigurableExclusion(ExclusionId, true, true);
            ExclusionPlan plan = exclusionPlans.FirstOrDefault(x => x.ExclusionPlanId == ExclusionId);

            ddlExclusionPlans.Items.Clear();
            ddlExclusionPlans.DataSource = exclusionPlans;
            ddlExclusionPlans.DataTextField = nameof(ExclusionPlan.ExclusionPlanName);
            ddlExclusionPlans.DataValueField = nameof(ExclusionPlan.ExclusionPlanId);
            ddlExclusionPlans.ToolTip = plan.ExclusionPlanName;
            ddlExclusionPlans.DataBind();

            var properties = _manager.GetAllProperties(true);

            if (plan.Property != null)
            {
                List<string> propertyIds = plan.Property.Split(',').ToList();
                var lstPropertyName = new List<string>();
                foreach (var property in properties)
                {
                    if (propertyIds.Any(x => x == property.PropertyId.ToString()))
                    {
                        lstPropertyName.Add(property.PropertyName);
                    }
                }
                txtProperties.Text = string.Join(", ", lstPropertyName).ToString();
            }
            hdnTimePeriod.Value = plan.TimePeriod;
            hdnTimeValue.Value = Convert.ToString(plan.TimeValue);
        }

        /// <summary>
        /// Binds the exclusion plan names.
        /// </summary>
        /// <param name="planNames">The plan names.</param>
        /// <param name="exclusionPlanNameId">The exclusion plan name identifier.</param>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="statusCodeId">The status code identifier.</param>
        private void BindExclusionPlanNames(List<string> planNames, int? exclusionPlanNameId = null, long? playerId = null, long? statusCodeId = null)
        {
            _exclusionManager = new ExclusionManager(GlobalConstants.LOYALTYCONNSTRING);
            var allplanNames = _exclusionManager.GetExclusionPlanNames(playerId, statusCodeId);
            bool isExclusionPlanNameEnable = !allplanNames.IsNullOrEmpty();
            lstExclusionPlanNames.Enabled = isExclusionPlanNameEnable;

            if (isExclusionPlanNameEnable)
            {
                lstExclusionPlanNames.DataSource = allplanNames;
                lstExclusionPlanNames.DataTextField = "Name";
                lstExclusionPlanNames.DataValueField = "Id";
                lstExclusionPlanNames.DataBind();
                List<string> planNamestrings = new List<string>();
                if (!planNames.IsNullOrEmpty())
                {
                    foreach (ListItem nameItem in lstExclusionPlanNames.Items)
                    {
                        if (planNames.Any(x => x == nameItem.Value))
                        {
                            nameItem.Selected = true;
                            planNamestrings.Add(nameItem.Text);
                        }
                        else
                            nameItem.Selected = false;
                    }
                }

                if (exclusionPlanNameId.HasValue && !allplanNames.IsNullOrEmpty()) // View Applied Plan Case
                {
                    string selectedName = allplanNames.FirstOrDefault(x => x.Id == exclusionPlanNameId)?.Name;
                    txtExclusionPlanNameValue.Text = selectedName;
                    txtExclusionPlanNameValue.ToolTip = selectedName;
                }
                else
                {
                    lstExclusionPlanNames.ToolTip = string.Join(",", planNamestrings); // Edit Plan Case
                }
            }
        }

        /// <summary>
        /// Disable exclusion pouop controls for readonly mode 
        /// </summary>
        private void DisableControl()
        {
            if (_IsFLExclusion)
            {
                ddlExclusionPlans.Enabled = txtComment.Enabled = txtDescription.Enabled = txtProperties.Enabled = txtStartDate.Enabled = txtEndDate.Enabled
                    = btnSuccessProceed.Visible = chkNoEndDate.Enabled = btnAddExclusion.Visible = lstExclusionPlanNames.Enabled
                    = txtExclusionPlanNameValue.Enabled = false;
                dvComment.Visible = dvDescription.Visible = divTransactionDate.Visible = true;
                configuredExclusionGrid.Columns[8].Visible = false;
                spanStartDate.Attributes.Add("class", "input-group-addon");
                spanEndDate.Attributes.Add("class", "input-group-addon");
                foreach (GridViewRow row in configuredExclusionGrid.Rows)
                {
                    LinkButton lnkRemove = (LinkButton)row.FindControl("btnRemove");
                    LinkButton lnkViewExclusion = (LinkButton)row.FindControl("lnkView");
                    lnkRemove.Visible = false;
                    lnkViewExclusion.Visible = true;
                }
            }
        }

        private void ClearCache(string universalPlayerId, long propertyId)
        {
            _exclusionManager = new ExclusionManager(GlobalConstants.LOYALTYCONNSTRING);
            _exclusionManager.RebuildPlayerRestrictions(propertyId, universalPlayerId);
        }
    }
}

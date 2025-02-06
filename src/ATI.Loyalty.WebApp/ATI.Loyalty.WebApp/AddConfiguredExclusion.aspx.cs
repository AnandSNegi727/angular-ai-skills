using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.Common.Business.Manager.Class;
using ATI.Loyalty.Common.Business.Manager.Interface;
using BUSINESS.Manager;
using Entity;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Interface;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Enums;
using ATI.Loyalty.WebApp.Utils;
using static ATI.Loyalty.Common.Shared.CoreCommonEnums;

namespace ATI.Loyalty.WebApp
{
    public partial class AddConfiguredExclusion : BasePage
    {
        #region Variable Declaration
        private GroupPermissionInfo _groupPermission;
        private SessionInfo _sessionInfo;
        private IExcelUtil excelUtility;
        IExclusionManager _exclusionManager;
        #endregion

        #region Constants
        private const string ADD_CONFIGURABLE_EXCLUSION_KEY = "AddConfigurableExclusion";
        private const string ADGROUPS = "ADGroupList";
        private const string SELECT_KEY = "Select";
        private const string COMMA_DELIMITER = ", ";
        private const string INVALID_FILE_KEY = "InvalidFileErrorMessage";
        private const string INVALID_FILE_CONTENT_KEY = "InvalidFileContent";
        private const string INVALID_EXCLUSION_PLAN_KEY = "InvalidExclusionPlan";
        private const string FILE_SEPERATOR = "\\";
        private const string FILE_PATH = "FilePath";
        private const string XLSX_FORMAT = ".XLSX";
        private const string XLS_FORMAT = ".XLS";
        private const string CSV_FORMAT = ".CSV";
        private const string INVALID_START_DATE_MESSAGE_KEY = "InvalidStartDateMessage";
        private const string INVALID_START_DATE_KEY = "InvalidStartDate";
        private const string INVALID_END_DATE_KEY = "InvalidEndDate";
        private const string PAST_END_DATE_MESSAGE_KEY = "PastEndDate";
        private const string INVALID_COMMENT_KEY = "InvalidCommentMessage";
        private const string SUCCESS_MESSAGE_KEY = "SuccessMessage";
        private const string DEFAULT_PROPERTY = "DefaultProp";
        private const string ERROR_MESSAGE_KEY = "ErrorMessage";
        private const string ERROR_DETAILS = "ErrorDetails";
        private const string SAMPLE_EXCEL = "Sample";
        private const string SAMPLE_EXCEL_HEADER_UNIVERSALPLAYERID = "UniversalPlayerId";
        private const string SAMPLE_EXCEL_HEADER_REASON = "Reason";
        private const string EXPORT_ERROR_MESSAGE = "ExportErrorMessage";
        private const string EXPORT_ERROR_EXCEPTION_MESSAGE = "ExportErrorExceptionMessage";
        private const string PROCESS_COMPLETE_MESSAGE = "ProcessComplete";
        private const string IS_OVERRIDE = "IsOverride";
        private const string PLAYER_FUNCTION = "PlayerFunction";
        private const string BULK_EXCLUSION_AUTHORIZATION = "BulkExclusion";
        private const string ENDDATE_GREATER_THAN_CURRENTDATE = "EndDateGreaterThanCurrentDate";
        #endregion

        #region Protected Methods
        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {
            bool isValid = this.ValidatePageOnInitialization(nameof(_groupPermission.MASSADDCONFIGUREDEXCLUSIONPLAYER), Localize(ADD_CONFIGURABLE_EXCLUSION_KEY), ref _sessionInfo, ref _groupPermission, ucMessage);
            if (isValid && !IsPostBack)
            {
                LoadExclusionPlans();
                this.BindExclusionPlanNames();
                ViewState[FILE_PATH] = null;
                txtEndDate.Enabled = chkNoEndDate.Enabled = _groupPermission.EXCLUSIONMODIFYDATES;
                hdnDateEditPermission.Value = _groupPermission.EXCLUSIONMODIFYDATES ? "1" : "0";
            }
            ResetFormMessages();
        }

        /// <summary>
        /// Handles the SelectedIndexChanged event of the ddlExclusionPlans control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void ddlExclusionPlans_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                ResetControlsValue();
                long exclusionPlanId = 0;
                long.TryParse(ddlExclusionPlans.SelectedValue, out exclusionPlanId);                
                if (exclusionPlanId > 0)
                {                    
                    var manager = new ExclusionManagementManager();
                    List<ExclusionPlan> exclusionPlans = manager.GetAllConfigurableExclusion(exclusionPlanId, true, true);
                    ExclusionPlan plan = exclusionPlans.FirstOrDefault(x => x.ExclusionPlanId == exclusionPlanId);
                    var properties = manager.GetAllProperties(true);
                    if (plan != null && properties != null && properties.Any() && !string.IsNullOrEmpty(plan.Property))
                    {
                        hdnTimePeriod.Value = plan.TimePeriod;
                        hdnTimeValue.Value = Convert.ToString(plan.TimeValue);
                        List<string> planProperties = plan.Property.Split(',').ToList();
                        string data = string.Join(COMMA_DELIMITER, properties.Where(x => planProperties.Any(y => y == x.PropertyId.ToString())).Select(x => x.PropertyName));
                        txtProperties.Text = data;
                    }
                    SetEndDate();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }      

        /// <summary>
        /// Handles the Cancel event of the ucMessage control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void ucMessage_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
        }


        /// <summary>
        /// Handles the Click event of the btnSuccessProceed control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnSuccessProceed_Click(object sender, EventArgs e)
        {
            List<PlayerInfo> universalPlayerIds;
            bool deleteFile = false;
            string path = string.Empty;
            long exclusionPlanId = 0;
            DateTime startDate;
            DateTime? endDate = null;
            DateTime parsedDate;

            if (ValidateInputs())
            {
                try
                {
                    string fileExtension = Path.GetExtension(uploadPatronFile.FileName).ToLower();
                    path = Server.MapPath(".") + FILE_SEPERATOR + Convert.ToString(System.Guid.NewGuid()) + fileExtension;
                    uploadPatronFile.SaveAs(path);
                    universalPlayerIds = ReadExcel(path);
                    deleteFile = true;

                    if (universalPlayerIds != null && universalPlayerIds.Count > 0 && universalPlayerIds.Any(x => !string.IsNullOrEmpty(x.UniversalPlayerId)))
                    {
                        DateTime.TryParseExact(txtStartDate.Text, GlobalConstants.MM_DD_YYYY_DateFormat, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out startDate);
                        if (!chkNoEndDate.Checked)
                        {
                            DateTime.TryParseExact(txtEndDate.Text, GlobalConstants.MM_DD_YYYY_DateFormat, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out parsedDate);
                            endDate = parsedDate;
                        }

                        long.TryParse(ddlExclusionPlans.SelectedValue, out exclusionPlanId);

                        ucOverride.OverrideTypeID = (long)OverRideType.AddConfigExclusion;
                        if (ucOverride.ShowUI)
                        {
                            deleteFile = false;
                            ViewState[FILE_PATH] = path;
                            ScriptManager.RegisterStartupScript(this.Page, GetType(), "Function Authorization", "OpenAuthorizationPopUp();", true);
                            upAuthorization.Update();
                        }
                        else
                        {
                            AssignExclusionPlanToPatron(path, exclusionPlanId, startDate, endDate, string.Empty, null, false);
                            deleteFile = true;
                        }
                    }
                }
                catch (Exception ex)
                {
                    ExclusionError(ModalType.Error, Localize(ERROR_MESSAGE_KEY), true);
                    ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                }
                finally
                {
                    if (deleteFile && File.Exists(path))
                        File.Delete(path);
                }
            }
        }

        /// <summary>
        /// Handles the OnOK event of the ucOverride control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="OverrideEventArgs"/> instance containing the event data.</param>
        protected void ucOverride_OnOK(object sender, OverrideEventArgs e)
        {
            string path = string.Empty;
            long exclusionPlanId = 0;
            DateTime startDate;
            DateTime? endDate = null;
            DateTime parsedDate;
            bool passwordUsed = e.passEntered.HasValue ? true : false;
            try
            {
                path = ViewState[FILE_PATH] != null ? ViewState[FILE_PATH].ToString() : string.Empty;
                DateTime.TryParseExact(txtStartDate.Text, GlobalConstants.MM_DD_YYYY_DateFormat, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out startDate);
                if (!chkNoEndDate.Checked)
                {
                    DateTime.TryParseExact(txtEndDate.Text, GlobalConstants.MM_DD_YYYY_DateFormat, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out parsedDate);
                    endDate = parsedDate;
                }
                long.TryParse(ddlExclusionPlans.SelectedValue, out exclusionPlanId);

                AssignExclusionPlanToPatron(path, exclusionPlanId, startDate, endDate, e.comment, e.reasonID, passwordUsed);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            finally
            {
                if (File.Exists(path))
                    File.Delete(path);
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "Function Authorization", "CloseAuthorizationPopUp();", true);
            }
        }

        /// <summary>
        /// Handles the OnCancel event of the ucOverride control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void ucOverride_OnCancel(object sender, EventArgs e)
        {
            string path = string.Empty;
            path = ViewState[FILE_PATH] != null ? ViewState[FILE_PATH].ToString() : string.Empty;
            if (File.Exists(path))
                File.Delete(path);
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "Function Authorization", "CloseAuthorizationPopUp();", true);
        }

        /// <summary>
        /// Handles the Click event of the CloseAuthorization control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void CloseAuthorization_Click(object sender, EventArgs e)
        {
            string path = string.Empty;
            path = ViewState[FILE_PATH] != null ? ViewState[FILE_PATH].ToString() : string.Empty;
            if (File.Exists(path))
                File.Delete(path);
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "Function Authorization", "CloseAuthorizationPopUp();", true);
        }

        /// <summary>
        /// Handles the Click event of the downloadSample control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void downloadSample_Click(object sender, EventArgs e)
        {
            DataTable dtPatronAccounts = new DataTable(SAMPLE_EXCEL);
            dtPatronAccounts.Columns.Add(SAMPLE_EXCEL_HEADER_UNIVERSALPLAYERID);
            dtPatronAccounts.Columns.Add(SAMPLE_EXCEL_HEADER_REASON);
            DataSet dsPatronAccounts = new DataSet(SAMPLE_EXCEL);
            dsPatronAccounts.Tables.Add(dtPatronAccounts);
            string fileName = SAMPLE_EXCEL + XLS_FORMAT.ToLower();

            ExportListFromTable(dsPatronAccounts, fileName);
        }

        /// <summary>
        /// Handles the Click event of the btnError control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnError_Click(object sender, EventArgs e)
        {
            DataTable dtErrorDetails = (DataTable)ViewState[ERROR_DETAILS];
            try
            {
                if (dtErrorDetails != null && dtErrorDetails.Rows.Count > 0)
                {
                    DataSet dsErrorDetails = new DataSet(ERROR_DETAILS);
                    dsErrorDetails.Tables.Add(dtErrorDetails);

                    string fileName = ERROR_DETAILS + XLS_FORMAT.ToLower();
                    ExportListFromTable(dsErrorDetails, fileName);
                }
                else
                {
                    ExclusionError(ModalType.Error, Localize(EXPORT_ERROR_MESSAGE), true);
                }
            }
            catch (Exception ex)
            {
                ExclusionError(ModalType.Error, Localize(EXPORT_ERROR_EXCEPTION_MESSAGE), true);
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            upAssignExclusion.Update();
        }

        /// <summary>
        /// Handles the Click event of the btnCloseSuccessModal control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnCloseSuccessModal_Click(object sender, EventArgs e)
        {
            Response.Redirect(Request.RawUrl);
        }

        /// <summary>
        /// Handles the text changed event of the txtStartDate control.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void txtStartDate_OnTextChanged(object sender, EventArgs e)
        {
            SetEndDate();
            upAddExclusion.Update();
        }
        #endregion

        #region Private Methods
        /// <summary>
        /// Loads the exclusion plans.
        /// </summary>
        private void LoadExclusionPlans()
        {
            var manager = new ExclusionManagementManager();
            List<ExclusionPlan> exclusionPlans = manager.GetAllConfigurableExclusion(0, false, true, string.Empty);
            exclusionPlans.Insert(0, new ExclusionPlan() { ExclusionPlanId = 0, ExclusionPlanName = Globalize(SELECT_KEY) });
            ddlExclusionPlans.DataSource = exclusionPlans;
            ddlExclusionPlans.DataTextField = nameof(ExclusionPlan.ExclusionPlanName);
            ddlExclusionPlans.DataValueField = nameof(ExclusionPlan.ExclusionPlanId);
            ddlExclusionPlans.DataBind();

            ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "RenderDatePicker();", true);
        }

        /// <summary>
        /// Binds the exclusion plan names.
        /// </summary>
        private void BindExclusionPlanNames()
        {
            var manager = new ExclusionManagementManager();
            _exclusionManager = new ExclusionManager(GlobalConstants.LOYALTYCONNSTRING);
            var planNames = _exclusionManager.GetExclusionPlanNames();
            bool isExclusionPlanNameEnable = !planNames.IsNullOrEmpty();
            lstExclusionPlanNames.Enabled = isExclusionPlanNameEnable;
            if (isExclusionPlanNameEnable)
            {
                lstExclusionPlanNames.DataSource = planNames;
                lstExclusionPlanNames.DataTextField = "Name";
                lstExclusionPlanNames.DataValueField = "Id";
                lstExclusionPlanNames.DataBind();
            }
        }

        /// <summary>
        /// Resets the form messages.
        /// </summary>
        private void ResetFormMessages()
        {
            errorMessage.Visible = false;
            warningMessage.Visible = false;
            successMessage.Visible = false;
            btnError.Visible = false;
            upAssignExclusion.Update();
            upAddExclusion.Update();
        }

        /// <summary>
        /// Reads the excel.
        /// </summary>
        /// <param name="path">The path.</param>
        /// <returns></returns>
        private List<PlayerInfo> ReadExcel(string path)
        {
            string fileExtension = Path.GetExtension(path).ToLower();
            List<PlayerInfo> universalPlayerIds = new List<PlayerInfo>();
            DataTable dtPatrons;
            bool success = true;
            try
            {
                excelUtility = new ExcelUtil(path);
                if (fileExtension.ToUpper() != XLSX_FORMAT && fileExtension.ToUpper() != XLS_FORMAT && fileExtension.ToUpper() != CSV_FORMAT)
                {
                    ExclusionError(ModalType.Error, Localize(INVALID_FILE_KEY), true);
                    success = false;
                }
                else if (fileExtension.ToUpper() == CSV_FORMAT)
                {
                    dtPatrons = excelUtility.ConvertCSVtoDataTable();
                    if (dtPatrons != null)
                    {
                        universalPlayerIds = dtPatrons.ToList<PlayerInfo>();
                    }
                }
                else if (fileExtension.ToUpper() == XLSX_FORMAT || fileExtension.ToUpper() == XLS_FORMAT)
                {
                    DataSet dsPatrons = excelUtility.ExcelAsDataSet();
                    if (dsPatrons != null && dsPatrons.Tables.Count > 0)
                    {
                        universalPlayerIds = dsPatrons.Tables[0].ToList<PlayerInfo>();
                    }
                }
                if (success && (universalPlayerIds.Count == 0 || !universalPlayerIds.Any(x => !string.IsNullOrEmpty(x.UniversalPlayerId))))
                {
                    ExclusionError(ModalType.Error, Localize(INVALID_FILE_CONTENT_KEY), true);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }

            return universalPlayerIds;
        }

        /// <summary>
        /// Validates the inputs.
        /// </summary>
        /// <returns></returns>
        private bool ValidateInputs()
        {
            DateTime startDate;
            DateTime endDate;
            bool success = true;
            long exclusionPlanId = 0;
            long.TryParse(ddlExclusionPlans.SelectedValue, out exclusionPlanId);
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
            else if (!uploadPatronFile.HasFile)
            {
                success = false;
                ExclusionError(ModalType.Error, Localize(INVALID_FILE_KEY), true);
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
            warningMessage.Visible = errorMessage.Visible = successMessage.Visible = false;
            lblSuccessMessage.Text = lblWarningMessage.Text = lblErrorMessage.Text = string.Empty;
            switch (modalType)
            {
                case (ModalType.Success):
                    successMessage.Visible = true;
                    lblSuccessMessage.Text = displayMessage;
                    break;
                case (ModalType.Warning):
                    warningMessage.Visible = isModalError;
                    lblWarningMessage.Text = displayMessage;
                    break;
                case (ModalType.Error):
                    errorMessage.Visible = isModalError;
                    lblErrorMessage.Text = displayMessage;
                    break;
            }
        }

        /// <summary>
        /// Exports the list from table.
        /// </summary>
        private void ExportListFromTable(DataSet data, string fileName)
        {
            Response.ContentType = "application/vnd.ms-excel";
            Response.AddHeader("Content-Disposition", string.Format("attachment;filename={0}", fileName));
            Response.Clear();

            MemoryStream result = null;
            try
            {
                ExcelHandler exclhndlr = new ExcelHandler();
                result = exclhndlr.ExportDataToExcel(data);
                Response.BinaryWrite(result.GetBuffer());
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            finally
            {
                if (result != null)
                {
                    result.Dispose();
                }
            }
        }

        /// <summary>
        /// Sets the exclusion details.
        /// </summary>
        /// <returns></returns>
        private ExclusionPlan SetExclusionDetails(long exclusionPlanId, string comment)
        {
            ExclusionPlan plan = new ExclusionPlan();
            long propertyId = 0;

            try
            {
                if (Session[DEFAULT_PROPERTY] != null)
                {
                    propertyId = Convert.ToInt64(Session[DEFAULT_PROPERTY]);
                }
                plan.ExclusionPlanId = exclusionPlanId;
                plan.CreatedPropertyID = propertyId;
                plan.Comment = comment;
                plan.CreatedBy = _sessionInfo.LoginName;
                plan.Authorizer = _sessionInfo.LoginName;
                plan.ExclusionPlanNameIds = this.GetSelectedExclusionPlanNameIds();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            return plan;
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
        }

        /// <summary>
        /// Assigns the exclusion plan to patron.
        /// </summary>
        /// <param name="filePath">The file path.</param>
        /// <param name="exclusionPlanId">The exclusion plan identifier.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="startDate">The start date.</param>
        /// <param name="endDate">The end date.</param>
        private void AssignExclusionPlanToPatron(string filePath, long exclusionPlanId, DateTime startDate, DateTime? endDate, string comment, long? reasonId, bool passwordUsed)
        {
            var manager = new ExclusionManagementManager();
            string ipAddress = Request.UserHostAddress;
            long propertyId = 0;
            try
            {
                List<PlayerInfo> universalPlayerIds = ReadExcel(filePath);
                var data = (from patronId in universalPlayerIds
                            where !string.IsNullOrEmpty(patronId.UniversalPlayerId)
                            select new
                            {
                                UniversalPlayerID = patronId.UniversalPlayerId.Trim(),
                                Reason = patronId.Reason?.Trim()
                            }).ToList();
                DataTable dtUniversalIds = ATI.Loyalty.Common.Shared.Helpers.ListExtensions.ToDataTable(data);
                ExclusionPlan plan = SetExclusionDetails(exclusionPlanId, comment);
                DataTable errorData = manager.AssignExclusionToPatrons(dtUniversalIds, plan, startDate, endDate, (long)OverRideType.AddConfigExclusion, ipAddress, reasonId, passwordUsed, 'A');

                //Clear Data from Cache.
                if (Session[DEFAULT_PROPERTY] != null)
                {
                    propertyId = Convert.ToInt64(Session[DEFAULT_PROPERTY]);
                    ClearCache(data, propertyId);
                }

                ViewState[ERROR_DETAILS] = null;

                if (errorData != null && errorData.Rows.Count == 0)
                {
                    ExclusionError(ModalType.Success, Localize(PROCESS_COMPLETE_MESSAGE), true);
                }
                else
                {
                    ViewState[ERROR_DETAILS] = errorData;
                    btnError.Visible = true;
                    ExclusionError(ModalType.Success, Localize(SUCCESS_MESSAGE_KEY), true);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        /// <summary>
        /// Gets the selected exclusion plan name ids.
        /// </summary>
        /// <returns></returns>
        private string GetSelectedExclusionPlanNameIds()
        {
            List<string> planNameIdList = new List<string>();
            string planNameIds = null;
            foreach (ListItem item in lstExclusionPlanNames.Items)
            {
                if (item.Selected)
                {
                    planNameIdList.Add(item.Value);
                }
            }

            if (!planNameIdList.IsNullOrEmpty())
            {
                planNameIds = string.Join(",", planNameIdList);
            }
            else
            {
                planNameIds = "0";
            }

            return planNameIds;
        }

        /// <summary>
        /// Clears the cache.
        /// </summary>
        /// <param name="universalPlayerIds">The universal player ids.</param>
        /// <param name="propertyId">The property identifier.</param>
        private void ClearCache<T>(List<T> data, long propertyId)
        {
            try
            {
                _exclusionManager = new ExclusionManager(GlobalConstants.LOYALTYCONNSTRING);
                foreach (T player in data)
                {
                    System.Type type = player.GetType();
                    PropertyInfo p = type.GetProperty("UniversalPlayerID");
                    string value = p.GetValue(player).ToString();
                    _exclusionManager.RebuildPlayerRestrictions(propertyId, value);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }
        private void SetEndDate()
        {
            ResetFormMessages();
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

        private void ResetControlsValue()
        {
            this.BindExclusionPlanNames();
            txtProperties.Text = txtEndDate.Text = txtStartDate.Text = string.Empty;
        }
        #endregion

    }
}

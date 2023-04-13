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
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.Common.Shared.Helpers;

namespace ATI.Loyalty.WebApp
{
    public partial class RemoveConfiguredExclusion : BasePage
    {
        #region Variable Declaration
        private GroupPermissionInfo _groupPermission;
        private ExclusionManagementManager _manager;
        private SessionInfo _sessionInfo;
        private IExcelUtil excelUtility;
        IExclusionManager _exclusionManager;
        #endregion

        #region Constants
        private const string FUNCTION_AUTHORIZATION = "Function Authorization";
        private const string GENERIC_ERROR_KEY = "ErrorDetails";
        private const string GENERIC_ERROR_HEADER_KEY = "ErrorHeader";
        private const string PROCESS_COMPLETE_MESSAGE = "ProcessComplete";
        private const string SUCCESS_MESSAGE_KEY = "SuccessMessage";
        private const string INVALID_FILE_KEY = "InvalidFileErrorMessage";
        private const string INVALID_FILE_CONTENT_KEY = "InvalidFileContent";
        private const string INVALID_EXCLUSION_PLAN_KEY = "InvalidExclusionPlan";
        private const string COMMA_DELIMITER = ", ";
        private const string SELECT_KEY = "Select";
        private const string REMOVE_CONFIGURABLE_EXCLUSION_KEY = "RemoveConfigurableExclusion";
        private const string SAMPLE_EXCEL = "Sample";
        private const string SAMPLE_EXCEL_HEADER_UNIVERSALPLAYERID = "UniversalPlayerId";
        private const string SAMPLE_EXCEL_HEADER_REASON = "Reason";
        private const string ERROR_DETAILS = "ErrorDetails";
        private const string ERROR_MESSAGE_KEY = "ErrorMessage";
        private const string EXPORT_ERROR_MESSAGE = "ExportErrorMessage";
        private const string EXPORT_ERROR_EXCEPTION_MESSAGE = "ExportErrorExceptionMessage";
        private const string FILE_PATH = "FilePath";
        private const string XLSX_FORMAT = ".XLSX";
        private const string XLS_FORMAT = ".XLS";
        private const string CSV_FORMAT = ".CSV";
        private const string FILE_SEPERATOR = "\\";
        private const string DEFAULT_PROPERTY = "DefaultProp";
        #endregion

        #region Page Events
        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {
            bool isValid = this.ValidatePageOnInitialization(nameof(_groupPermission.MASSREMOVECONFIGUREDEXCLUSIONPLAYER), Localize(REMOVE_CONFIGURABLE_EXCLUSION_KEY), ref _sessionInfo, ref _groupPermission, ucMessage);
            if (isValid && !IsPostBack)
            {
                LoadExclusionPlans(); 
                this.BindExclusionPlanNames();
                ViewState[FILE_PATH] = null;
            }
            ResetFormMessages();
        }

        protected void ddlExclusionPlans_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                this.BindExclusionPlanNames();
                txtProperties.Text = string.Empty;
                long exclusionPlanId = 0;
                long.TryParse(ddlExclusionPlans.SelectedValue, out exclusionPlanId);
                if (exclusionPlanId > 0)
                {
                    _manager = new ExclusionManagementManager();
                    List<ExclusionPlan> exclusionPlans = _manager.GetAllConfigurableExclusion(exclusionPlanId, true, true);
                    ExclusionPlan plan = exclusionPlans.FirstOrDefault(x => x.ExclusionPlanId == exclusionPlanId);
                    var properties = _manager.GetAllProperties(true);
                    if (plan != null && properties != null && properties.Any() && !string.IsNullOrEmpty(plan.Property))
                    {
                        List<string> planProperties = plan.Property.Split(',').ToList();
                        string data = string.Join(COMMA_DELIMITER, properties.Where(x => planProperties.Any(y => y == x.PropertyId.ToString())).Select(x => x.PropertyName));
                        txtProperties.Text = data;
                    }
                }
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
            List<PlayerInfo> universalPlayerIds;
            bool deleteFile = false;
            string path = string.Empty;
            long exclusionPlanId = 0;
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
                        long.TryParse(ddlExclusionPlans.SelectedValue, out exclusionPlanId);
                        ucOverride.OverrideTypeID = (long)OverRideType.RemoveConfigExclusion;
                        if (ucOverride.ShowUI)
                        {
                            deleteFile = false;
                            ViewState[FILE_PATH] = path;
                            ScriptManager.RegisterStartupScript(this.Page, GetType(), FUNCTION_AUTHORIZATION, "OpenAuthorizationPopUp();", true);
                            upAuthorization.Update();
                        }
                        else
                        {
                            string userName = _sessionInfo.LoginName;
                            RemoveExclusionPlanFromPatron(path, exclusionPlanId, string.Empty, null, false, userName);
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
        /// Handles the Click event of the btnCloseSuccessModal control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnCloseSuccessModal_Click(object sender, EventArgs e)
        {
            Response.Redirect(Request.RawUrl);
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
            bool passwordUsed = e.passEntered.HasValue ? true : false;
            try
            {
                path = ViewState[FILE_PATH] != null ? ViewState[FILE_PATH].ToString() : string.Empty;
                long.TryParse(ddlExclusionPlans.SelectedValue, out exclusionPlanId);
                string userName = string.IsNullOrEmpty(e.UserName) ? _sessionInfo.LoginName : e.UserName;
                RemoveExclusionPlanFromPatron(path, exclusionPlanId, e.comment, e.reasonID, passwordUsed, userName);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            finally
            {
                if (File.Exists(path))
                    File.Delete(path);
                ScriptManager.RegisterStartupScript(this.Page, GetType(), FUNCTION_AUTHORIZATION, "CloseAuthorizationPopUp();", true);
            }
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
            ScriptManager.RegisterStartupScript(this.Page, GetType(), FUNCTION_AUTHORIZATION, "CloseAuthorizationPopUp();", true);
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
            ScriptManager.RegisterStartupScript(this.Page, GetType(), FUNCTION_AUTHORIZATION, "CloseAuthorizationPopUp();", true);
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
        /// Handles the Cancel event of the ucMessage control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void ucMessage_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
        }
        #endregion

        #region Private Methods
        /// <summary>
        /// Loads the exclusion plans.
        /// </summary>
        private void LoadExclusionPlans()
        {
            _manager = new ExclusionManagementManager();
            List<ExclusionPlan> exclusionPlans = _manager.GetAllConfigurableExclusion(0, false, true, string.Empty);
            exclusionPlans.Insert(0, new ExclusionPlan() { ExclusionPlanId = 0, ExclusionPlanName = Globalize(SELECT_KEY) });
            ddlExclusionPlans.DataSource = exclusionPlans;
            ddlExclusionPlans.DataTextField = nameof(ExclusionPlan.ExclusionPlanName);
            ddlExclusionPlans.DataValueField = nameof(ExclusionPlan.ExclusionPlanId);
            ddlExclusionPlans.DataBind();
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
        /// Removes the exclusion plan from patron.
        /// </summary>
        /// <param name="filePath">The file path.</param>
        /// <param name="exclusionPlanId">The exclusion plan identifier.</param>
        /// <param name="startDate">The start date.</param>
        /// <param name="endDate">The end date.</param>
        /// <param name="comment">The comment.</param>
        /// <param name="reasonId">The reason identifier.</param>
        /// <param name="passwordUsed">if set to <c>true</c> [password used].</param>
        private void RemoveExclusionPlanFromPatron(string filePath, long exclusionPlanId, string comment, long? reasonId, bool passwordUsed, string userName)
        {
            string genericErrorHeader = Localize(GENERIC_ERROR_HEADER_KEY);
            string genericError = Localize(GENERIC_ERROR_KEY);
            _manager = new ExclusionManagementManager();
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
                                Reason = patronId.Reason.Trim()
                            }).ToList();
                DataTable dtUniversalIds = ListExtensions.ToDataTable(data);
                ExclusionPlan plan = SetExclusionDetails(exclusionPlanId, comment);
                plan.Authorizer = userName;
                var endDate = DateTime.Now.Date.AddDays(-1);
                DataTable errorData = _manager.RemoveExclusionFromPatrons(dtUniversalIds, plan, (long)OverRideType.AddConfigExclusion, ipAddress, reasonId, passwordUsed, genericErrorHeader, genericError, 'D', endDate);
                ViewState[ERROR_DETAILS] = null;

                //Clear Data from Cache.
                if (Session[DEFAULT_PROPERTY] != null)
                {
                    propertyId = Convert.ToInt64(Session[DEFAULT_PROPERTY]);
                    ClearCache(data, propertyId);
                }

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
                upAssignExclusion.Update();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        /// <summary>
        /// Exports the list from table.
        /// </summary>
        /// <param name="data">The data.</param>
        /// <param name="fileName">Name of the file.</param>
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
        /// Validates the inputs.
        /// </summary>
        /// <returns></returns>
        private bool ValidateInputs()
        {
            bool success = true;
            long exclusionPlanId = 0;
            long.TryParse(ddlExclusionPlans.SelectedValue, out exclusionPlanId);
            if (exclusionPlanId <= 0)
            {
                success = false;
                ExclusionError(ModalType.Error, Localize(INVALID_EXCLUSION_PLAN_KEY), true);
            }
            else if (!uploadPatronFile.HasFile)
            {
                success = false;
                ExclusionError(ModalType.Error, Localize(INVALID_FILE_KEY), true);
            }
            return success;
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
        /// Sets the exclusion details.
        /// </summary>
        /// <param name="exclusionPlanId">The exclusion plan identifier.</param>
        /// <param name="comment">The comment.</param>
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
                plan.ExclusionPlanNameIds = this.GetSelectedExclusionPlanNameIds();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            return plan;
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
            upRemoveExclusion.Update();
        }
        #endregion
    }
}
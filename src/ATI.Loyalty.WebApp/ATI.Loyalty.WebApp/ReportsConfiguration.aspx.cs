using System;
using System.Collections.Generic;
using Entity;
using Infragistics.Web.UI.GridControls;
using BUSINESS.Manager;
using System.Data;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.BUSINESS;
using ATI.Loyalty.WebApp.Entity;

namespace ATI.Loyalty.WebApp
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="System.Web.UI.Page" />
    public partial class ReportsConfiguration : System.Web.UI.Page
    {
        #region Private variables
        /// <summary>
        /// The report configuration
        /// </summary>
        ReportConfiguration _reportConfiguration = null;
        /// <summary>
        /// The LST report configuration
        /// </summary>
        List<ReportConfiguration> _lstReportConfiguration = new List<ReportConfiguration>();
        /// <summary>
        /// The report configuration manager
        /// </summary>
        ReportConfigurationManager _reportConfigurationManager = null;
        /// <summary>
        /// The object group permission manager
        /// </summary>
        GroupPermissionManager objGroupPermissionManager = new GroupPermissionManager();
        /// <summary>
        /// The object group permission information
        /// </summary>
        GroupPermissionInfo objGroupPermissionInfo = new GroupPermissionInfo();
        /// <summary>
        /// The reports configuration
        /// </summary>
        private const string REPORTS_CONFIGURATION = "ReportsConfiguration";
        /// <summary>
        /// The group permissions
        /// </summary>
        private const string GROUP_PERMISSIONS = "GROUPPERMISSIONS";
        #endregion

        #region Constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="ReportsConfiguration"/> class.
        /// </summary>
        public ReportsConfiguration()
        {
            _reportConfiguration = new ReportConfiguration();
            _reportConfigurationManager = new ReportConfigurationManager();
        }
        #endregion

        #region Protected Methods
        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session[GROUP_PERMISSIONS] != null)
            {
                objGroupPermissionInfo = (GroupPermissionInfo)Session[GROUP_PERMISSIONS];
            }
            if (!IsPostBack)
            {
                lstReportTypes.SelectedIndex = 0;
                BindListBox();
                if (lstReportTypes != null && lstReportTypes.Items.Count > 0)
                    BindGrid(Convert.ToInt64(lstReportTypes.SelectedValue));
                btnSave.Visible = objGroupPermissionInfo.EDITREPORTCONFIGURATION;

            }
        }

        /// <summary>
        /// Handles the Click event of the btnSave control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                foreach (GridRecord grow in whdgReports.Rows)
                {
                    ReportConfiguration rptConfiguration = new ReportConfiguration();
                    rptConfiguration.ReportID = Convert.ToInt64(grow.Items[0].Value);
                    rptConfiguration.Active = Convert.ToBoolean(grow.Items[1].Value);
                    _lstReportConfiguration.Add(rptConfiguration);
                }

                DataTable dtReportConfiguration = new DataTable("ReportConfigurationTable");
                dtReportConfiguration.Columns.Add("ReportID", typeof(long));
                dtReportConfiguration.Columns.Add("Active", typeof(bool));

                foreach (ReportConfiguration rptConfig in _lstReportConfiguration)
                {
                    dtReportConfiguration.Rows.Add(rptConfig.ReportID, rptConfig.Active);
                }

                _reportConfigurationManager.SaveReportConfigurationsDetails(dtReportConfiguration);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnSave_Click", REPORTS_CONFIGURATION, ex.Message);
            }
        }

        /// <summary>
        /// Handles the SelectedIndexChanged event of the lstReportTypes control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void lstReportTypes_SelectedIndexChanged(object sender, EventArgs e)
        {
            GetReportsBasedOnReportType();
        }

        /// <summary>
        /// Handles the Click event of the btnCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            GetReportsBasedOnReportType();
        }

        /// <summary>
        /// Handles the DataFiltered event of the whdgReports control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="FilteredEventArgs"/> instance containing the event data.</param>
        protected void whdgReports_DataFiltered(object sender, FilteredEventArgs e)
        {
            GetReportsBasedOnReportType();
        }


        #endregion

        #region Private methods
        /// <summary>
        /// Binds the grid.
        /// </summary>
        /// <param name="reportType">Type of the report.</param>
        private void BindGrid(long reportType)
        {
            try
            {
                List<ReportConfiguration> lstAllReportConfiguration = _reportConfigurationManager.GetReportsConfigurationDetails(reportType);
                whdgReports.DataSource = lstAllReportConfiguration;
                whdgReports.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindGrid", REPORTS_CONFIGURATION, ex.Message);
            }
        }

        /// <summary>
        /// Binds the ListBox.
        /// </summary>
        private void BindListBox()
        {
            try
            {
                DataSet dsReportTypes = _reportConfigurationManager.GetReportTypes();
                dsReportTypes.Tables[0].Rows[0].Delete();
                lstReportTypes.DataSource = dsReportTypes;
                lstReportTypes.DataTextField = "ReportType";
                lstReportTypes.DataValueField = "ReportTypeID";
                lstReportTypes.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindListBox", REPORTS_CONFIGURATION, ex.Message);
            }
        }

        /// <summary>
        /// Gets the type of the reports based on report.
        /// </summary>
        private void GetReportsBasedOnReportType()
        {
            try
            {
                long reportType = Convert.ToInt64(lstReportTypes.SelectedValue);
                BindGrid(reportType);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetReportsBasedOnReportType", REPORTS_CONFIGURATION, ex.Message);
            }
        }

        #endregion



    }
}
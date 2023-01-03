using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using Microsoft.Reporting.WebForms;
using ATI.Loyalty.Rewards.DAL.Utilities;
using System.Collections;
using System.Web.UI.MobileControls;

namespace ATI.Loyalty.WebApp
{
    public partial class Reports : System.Web.UI.Page
    {
        #region Private Variables
        private GroupPermissionInfo groupPermission = null;
        private const string GROUP_PERMISSIONS = "GROUPPERMISSIONS";
        private bool? IsRestrictedPermission = null;
        #endregion

        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["IsRestrictedPermission"] != null)
            {
                IsRestrictedPermission = Convert.ToBoolean(Session["IsRestrictedPermission"].ToString());
            }

            ScriptManager.RegisterStartupScript(Page, this.GetType(), "StopParent", "StopParent();", true);           
            if (Session[GROUP_PERMISSIONS] != null)
            {
                groupPermission = (GroupPermissionInfo)Session[GROUP_PERMISSIONS];
            }
            if (!IsPostBack)
            {
                if (groupPermission != null)
                {
                    btnCommissionReport.Visible = groupPermission.TM_COMMISSIONREPORT;
                    btnTourAnalysisReport.Visible = groupPermission.TM_TOURANALYSISREPORT;
                    btnProfitabilityReport.Visible = groupPermission.TM_PROFITABILITYREPORT;
                    btnInsuranceReport.Visible = groupPermission.TM_INSURANCEREPORT;
                    btnCarrierListReport.Visible = groupPermission.TM_CARRIERLISTREPORT;
                    btnOperatorListReport.Visible = groupPermission.TM_OPERATORLISTREPORT;
                    btnAgreementListReport.Visible = groupPermission.TM_AGREEMENTLISTREPORT;
                    btnTourListReport.Visible = groupPermission.TM_TOURLISTREPORT;
                }
            }
        }

        protected void btnInsuranceReport_Click(object sender, EventArgs e)
        {
            ViewReport("InsuranceReport");
        }
        
        
        public void ViewReport(string ReportName)
        {
            String SUrl = string.Empty;
            var report = AdministrationReportDAL.GetReport(null, 0, ReportName, IsRestrictedPermission);
            ConfigInfo objConfigInfo = StaticGlobalInfo.objConfigInfo;
            reportVwr.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote;
            if (Convert.ToString(objConfigInfo.ReportServer).Contains("http"))
                SUrl = objConfigInfo.ReportServer;
            else
                SUrl = "http://" + objConfigInfo.ReportServer;

            reportVwr.ServerReport.ReportServerUrl = new Uri(SUrl);

            var reportUrl = report.Tables[0].Rows[0]["ReportName"].ToString();

            ConfigInfo objConfig = ConfigDetailsDAL.Get("ReportServer");
            ConfigDetailValues objConfigValues = ConfigDetailsDAL.GetConfigDetailsById(objConfig.ReportServerId);

            reportVwr.ServerReport.ReportPath = reportUrl;

            IReportServerCredentials irsc = new CustomReportCredentials(objConfigValues.ConfigValue1, ATI.Loyalty.Common.Shared.Utilities.EncryptionUtil.Decrypt(objConfigValues.ConfigValue2, StaticGlobalInfo.objConfigInfo.EncryptionKey), objConfigValues.ConfigValue3);
            reportVwr.ServerReport.ReportServerCredentials = irsc;
            reportVwr.ShowParameterPrompts = true;
            reportVwr.ServerReport.Refresh();

            RenderDates();
        }
        
        protected void btnCarrierListReport_Click(object sender, EventArgs e)
        {
            ViewReport("CarrierListReport");
        }

        protected void btnOperatorListReport_Click(object sender, EventArgs e)
        {
            ViewReport("OperatorListReport");
        }

        protected void btnAgreementListReport_Click(object sender, EventArgs e)
        {
            ViewReport("AgreementListReport");
        }

        protected void btnTourListReport_Click(object sender, EventArgs e)
        {
            ViewReport("TourListReport");
        }

        protected void btnCommissionReport_Click(object sender, EventArgs e)
        {
            ViewReport("CommissionReport");
        }

        protected void btnTourAnalysisReport_Click(object sender, EventArgs e)
        {
            ViewReport("TourAnalysisReport");
        }

        protected void btnProfitabilityReport_Click(object sender, EventArgs e)
        {
            ViewReport("ProfitabilityReport");
        }

        protected void btnReportLaunch_Click(object sender, EventArgs e)
        {
            btnCommissionReport.RemoveCssClass("active");
            btnTourAnalysisReport.RemoveCssClass("active");
            btnProfitabilityReport.RemoveCssClass("active");
            btnInsuranceReport.RemoveCssClass("active");
            btnCarrierListReport.RemoveCssClass("active");
            btnOperatorListReport.RemoveCssClass("active");
            btnAgreementListReport.RemoveCssClass("active");
            btnTourListReport.RemoveCssClass("active");

            var linkId = ((LinkButton)sender).ID;
            switch (linkId)
            {
                case "btnCommissionReport":
                    //Schedules
                    btnCommissionReport.AddCssClass("active");
                    ViewReport("CommissionReport");
                    break;
                case "btnTourAnalysisReport":
                    //Schedules
                    btnTourAnalysisReport.AddCssClass("active");
                    ViewReport("TourAnalysisReport");
                    break;
                case "btnProfitabilityReport":
                    //Agreements
                    btnProfitabilityReport.AddCssClass("active");
                    ViewReport("ProfitabilityReport");
                    break;
                case "btnInsuranceReport":
                    //Operators
                    btnInsuranceReport.AddCssClass("active");
                    ViewReport("InsuranceReport");
                    break;
                case "btnCarrierListReport":
                    //Carriers                  
                    btnCarrierListReport.AddCssClass("active");
                    ViewReport("CarrierListReport");
                    break;
                case "btnOperatorListReport":
                    //Reports
                    btnOperatorListReport.AddCssClass("active");
                    ViewReport("OperatorListReport");
                    break;
                case "btnAgreementListReport":
                    //Profitability
                    btnAgreementListReport.AddCssClass("active");
                    ViewReport("AgreementListReport");
                    break;
                case "btnTourListReport":
                    //Administration
                    btnTourListReport.AddCssClass("active");
                    ViewReport("TourListReport");
                    break;
            }
        }

        #region Private Methods
        private void RenderDates()
        {
            try
            {
                var data = GetDateParameters();
                if (data != null && data.Any())
                {
                    DatePickers.Value = string.Join(",", data.ToArray());
                    ScriptManager.RegisterStartupScript(this.Page, GetType(), "RenderDates", "RenderDates();", true);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private IEnumerable<string> GetDateParameters()
        {
            foreach (ReportParameterInfo info in reportVwr.ServerReport.GetParameters())
            {
                if (info.DataType == ParameterDataType.DateTime)
                {
                    yield return string.Format("[{0}]", info.Prompt);
                }
            }
        } 
        #endregion

    }
}
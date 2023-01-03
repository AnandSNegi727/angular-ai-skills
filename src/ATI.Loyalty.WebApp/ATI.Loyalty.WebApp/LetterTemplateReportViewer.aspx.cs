using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Business;
using Microsoft.Reporting.WebForms;
using ATI.Loyalty.Rewards.DAL.Utilities;

namespace ATI.Loyalty.WebApp
{
    public partial class LetterTemplateReportViewer : System.Web.UI.Page
    {
        private long _tourId = -1;
        private bool? IsRestrictedPermission = null;
        protected void Page_Load(object sender, EventArgs e)
        {

            if (Session["IsRestrictedPermission"] != null)
            {
                IsRestrictedPermission = Convert.ToBoolean(Session["IsRestrictedPermission"].ToString());
            }
            string tourId = Session["TourId_View"].ToString();
            long.TryParse(tourId, out _tourId);
            if (!IsPostBack && !string.IsNullOrWhiteSpace(tourId)) 
            {
                ViewReport("LetterTemplateReport");
            }
        }

        private void ViewReport(string ReportName)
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

            IReportServerCredentials irsc = new CustomReportCredentials(objConfigValues.ConfigValue1, Cryptography.DecryptString(objConfigValues.ConfigValue2), objConfigValues.ConfigValue3);
            reportVwr.ServerReport.ReportServerCredentials = irsc;

            ReportParameterInfoCollection rptParameterInfo;
            rptParameterInfo = reportVwr.ServerReport.GetParameters();
            ReportParameter[] parameters = new ReportParameter[rptParameterInfo.Count];

            if (_tourId != 0 && rptParameterInfo["TourID"] != null)
            {
                parameters[0] = new ReportParameter("TourID", _tourId.ToString());
            }
            reportVwr.ServerReport.SetParameters(parameters.Where(x => x != null));
            reportVwr.ShowParameterPrompts = false;
            reportVwr.ServerReport.Refresh();
            reportVwr.DataBind();
        }
    }
}
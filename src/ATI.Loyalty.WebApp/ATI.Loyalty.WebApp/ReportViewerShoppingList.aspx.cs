using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Reporting.WebForms;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Business;
using System.Data;
using System.Net;
using ATI.Loyalty.Common.Authentication;

namespace ATI.Loyalty.WebApp
{
    public partial class ReportViewerShoppingList : System.Web.UI.Page
    {

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                GetReport();
                rptViewer.ServerReport.Refresh();
            }
        }


        private void GetReport()
        {
            String SUrl = string.Empty;
            DataSet dsreport = new DataSet();
            ConfigInfo objConfigInfo = StaticGlobalInfo.objConfigInfo;

            rptViewer.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote;
            if (Convert.ToString(objConfigInfo.ReportServer).Contains("http"))
                SUrl = objConfigInfo.ReportServer;
            else
                SUrl = "http://" + objConfigInfo.ReportServer;

            rptViewer.ServerReport.ReportServerUrl = new Uri(SUrl);

            ConfigInfo objConfig = ConfigDetailsDAL.Get("ReportServer");
            ConfigDetailValues objConfigValues = ConfigDetailsDAL.GetConfigDetailsById(objConfig.ReportServerId);
            rptViewer.ServerReport.ReportPath = "/HaloCoreReports44/AwardManagementReport";

            IReportServerCredentials irsc = new CustomReportCredentialsShoppinList(objConfigValues.ConfigValue1, Cryptography.DecryptString(objConfigValues.ConfigValue2), objConfigValues.ConfigValue3);

            rptViewer.ServerReport.ReportServerCredentials = irsc;
            ReportParameterInfoCollection rptParameterInfo;

            try
            {
                rptParameterInfo = rptViewer.ServerReport.GetParameters();
            }
            catch (Exception ex)
            {
                rptViewer.Visible = false;
                ErrorLoggerDAL.ErrorLog("GetReport", "Report Generation", ex.Message);
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "MergeError", "ReportError('Report server is not configured properly.','Report Server Error');", true);
                return;
            }

            ReportParameter[] parameters = new ReportParameter[rptParameterInfo.Count];
            int i = 0;

            BlankShoppingDetails blankShoppingDetails = new BlankShoppingDetails();
            if (Session["BlankShoppingDetails"] == null)
                return;
            else
                blankShoppingDetails = (BlankShoppingDetails)Session["BlankShoppingDetails"];

            if (rptParameterInfo["EventName"] != null)
            {
                parameters[i] = new ReportParameter("EventName", blankShoppingDetails.EventName, true);
                i += 1;
            }
            if (rptParameterInfo["FullName"] != null)
            {
                parameters[i] = new ReportParameter("FullName", blankShoppingDetails.GuestFullName, true);
                i += 1;
            }
            if (rptParameterInfo["PropertyId"] != null)
            {
                parameters[i] = new ReportParameter("PropertyId", blankShoppingDetails.PropertyId, true);
                i += 1;
            }
            if (rptParameterInfo["Points"] != null)
            {
                parameters[i] = new ReportParameter("Points", blankShoppingDetails.Points, true);
                i += 1;
            }

            if (rptParameterInfo["UniversalPlayerId"] != null)
            {
                parameters[i] = new ReportParameter("UniversalPlayerId", blankShoppingDetails.UniversalPlayerId, true);
            }

            if (rptParameterInfo["barCode"] != null)
            {
                parameters[i] = new ReportParameter("barCode", blankShoppingDetails.barCode, true);
            }

            try
            {
                rptViewer.ServerReport.SetParameters(parameters.Where(x => x != null));
                rptViewer.ShowParameterPrompts = false;
                rptViewer.ServerReport.Refresh();
            }
            catch (Exception Ex)
            {
                ErrorLoggerDAL.ErrorLog("GetReport", "Report Generation", Ex.Message);
            }
        }
    }



    public class CustomReportCredentialsShoppinList : IReportServerCredentials
    {
        private string _UserName;
        private string _PassWord;
        private string _DomainName;

        public CustomReportCredentialsShoppinList(string UserName, string PassWord, string DomainName)
        {
            _UserName = UserName;
            _PassWord = PassWord;
            _DomainName = DomainName;
        }

        public System.Security.Principal.WindowsIdentity ImpersonationUser
        {
            get { return null; }
        }

        public ICredentials NetworkCredentials
        {
            get { return new NetworkCredential(_UserName, _PassWord, _DomainName); }
        }

        public bool GetFormsCredentials(out Cookie authCookie, out string user,
         out string password, out string authority)
        {
            authCookie = null;
            user = password = authority = null;
            return false;
        }
    }

}

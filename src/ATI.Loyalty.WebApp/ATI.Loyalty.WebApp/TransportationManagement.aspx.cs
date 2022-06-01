using ATI.Loyalty.WebApp.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ATI.Loyalty.WebApp
{
    public partial class TransportationManagement : System.Web.UI.Page
    {
        #region Private Variables
        private GroupPermissionInfo groupPermission = null;
        private const string USERSESSIONDATA = "UserSessionData";
        private const string LOGIN = "Login.aspx";
        #endregion
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session[USERSESSIONDATA] == null)
            {
                Response.Redirect(LOGIN);
            }

            if (!IsPostBack)
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "doTimerSync", "doTimerSync();", true);
                ifrContent.Attributes.Add("src", "Schedules.aspx");
                hdnTabName.Value = "ctl00_ContentPlaceHolder1_lnkSchedule";
                hdnTabOrder.Value = "1";
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "ChangeColor", "ChangeColor('" + hdnTabName.Value + "');", true);
                if (Session["GROUPPERMISSIONS"] != null)
                {
                    groupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                }
                if (groupPermission != null)
                {
                    lnkSchedule.Visible = groupPermission.TM_VIEWSCHEDULE;
                    lnkAgreement.Visible = groupPermission.TM_MANAGEAGREEMENT;
                    lnkOperator.Visible = groupPermission.TM_MANAGEOPERATOR;
                    lnkCarrier.Visible = groupPermission.TM_MANAGECARRIER;
                    lnkReport.Visible = groupPermission.TM_TRANMGMTREPORTS;
                    lnkProfitability.Visible = groupPermission.TM_TRANPROFITABILITY;
                    lnkAdministration.Visible = groupPermission.TM_TRANMGMTADMINISTRATION;
                }
            }

        }

        protected void lnkTabPage_Click(object sender, EventArgs e)
        {
            lnkSchedule.RemoveCssClass("active");
            lnkAgreement.RemoveCssClass("active");
            lnkOperator.RemoveCssClass("active");
            lnkCarrier.RemoveCssClass("active");
            lnkReport.RemoveCssClass("active");
            lnkProfitability.RemoveCssClass("active");
            lnkAdministration.RemoveCssClass("active");
            
            var linkId = ((LinkButton)sender).ID;
            if (linkId.ToString().Equals("lnkTabPage") && Session["lnkType"]!=null)
			{
                linkId = Session["lnkType"]!=null ? Session["lnkType"].ToString(): "lnkSchedule";
            }
            else
			{
                Session["lnkType"] = linkId;
            }            
            switch (linkId)
            {
                case "lnkSchedule":
                    //Schedules
                    lnkSchedule.AddCssClass("active");
                    ifrContent.Attributes.Add("src", "Schedules.aspx");
                    break;
                case "lnkAgreement":
                    //Agreements
                    lnkAgreement.AddCssClass("active");
                    ifrContent.Attributes.Add("src", "Agreements.aspx");
                    break;
                case "lnkOperator":
                    //Operators
                    lnkOperator.AddCssClass("active");
                    ifrContent.Attributes.Add("src", "Operators.aspx");
                    break;
                case "lnkCarrier":
                    //Carriers                  
                    lnkCarrier.AddCssClass("active");
                    ifrContent.Attributes.Add("src", "Carriers.aspx");
                    break;
                case "lnkReport":
                    //Reports
                    lnkReport.AddCssClass("active");
                    ifrContent.Attributes.Add("src", "Reports.aspx");
                    break;
                case "lnkProfitability":
                    //Profitability
                    lnkProfitability.AddCssClass("active");
                    ifrContent.Attributes.Add("src", "Profitability.aspx");
                    break;
                case "lnkAdministration":
                    //Administration
                    lnkAdministration.AddCssClass("active");
                    ifrContent.Attributes.Add("src", "AdministrationTransport.aspx");
                    break;
            }
        }
    }
}
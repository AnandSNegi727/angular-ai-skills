using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI.WebControls;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Player_Enrollment_Configuration;
using BUSINESS.Manager;
using Entity;

namespace ATI.Loyalty.WebApp
{
    public partial class PlayerEnrollmentConfiguration : BasePage
    {
        SessionInfo objSessionInfo;
        GroupPermissionInfo groupPermission = null;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (this.ValidatePageOnInitialization("CONFIGUREENROLLMENT", "Player Enrollment Configuration", ref objSessionInfo, ref groupPermission, CommonPopup))
            {
                if (Session[GlobalConstants.USERSESSIONDATA] == null)
                {
                    Response.Redirect("Login.aspx");
                }
                if (!IsPostBack)
                {
                    divEnrollmentTypeControl.Visible = true;
                    divIdentificationControl.Visible = false;
                    divDuplicate.Visible = false;
                    divOther.Visible = false;
                    btnEnrollmentType.AddCssClass("active");
                    btnIdentification.RemoveCssClass("active");
                    btnDuplicate.RemoveCssClass("active");
                    btnOther.RemoveCssClass("active");
                }
                ClientScript.RegisterStartupScript(GetType(), "Javascript", "javascript:pageLoad(); ", true);
            }
        }
        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }


        protected void imgBtn_OnClick(object sender, EventArgs e)
        {
            var imgBtn = (LinkButton)sender;
            switch (imgBtn.ID)
            {
                case "btnEnrollmentType":
                    divEnrollmentTypeControl.Visible = true;
                    divIdentificationControl.Visible = false;
                    divDuplicate.Visible = false;
                    divOther.Visible = false;
                    divEnrollmentDefaults.Visible = false;
                    btnEnrollmentType.AddCssClass("active");
                    btnIdentification.RemoveCssClass("active");
                    btnDuplicate.RemoveCssClass("active");
                    btnOther.RemoveCssClass("active");
                    btnEnrollmentDefaults.RemoveCssClass("active");
                    // ((ListBox)ucEnrollmentType.FindControl("lstEnrollmentType")).SelectedIndex = -1;
                    ucEnrollmentType.ResetEnrollementType(true);
                    ucEnrollmentType.FindControl("btnSave").Visible = false;
                    ucEnrollmentType.SetColorInListBox();
                    break;
                case "btnIdentification":
                    divEnrollmentTypeControl.Visible = false;
                    divIdentificationControl.Visible = true;
                    divDuplicate.Visible = false;
                    divOther.Visible = false;
                    divEnrollmentDefaults.Visible = false;
                    btnEnrollmentType.RemoveCssClass("active");
                    btnIdentification.AddCssClass("active");
                    btnDuplicate.RemoveCssClass("active");
                    btnOther.RemoveCssClass("active");
                    btnEnrollmentDefaults.RemoveCssClass("active");
                    break;
                case "btnDuplicate":
                    divEnrollmentTypeControl.Visible = false;
                    divIdentificationControl.Visible = false;
                    divDuplicate.Visible = true;
                    divOther.Visible = false;
                    divEnrollmentDefaults.Visible = false;
                    btnEnrollmentType.RemoveCssClass("active");
                    btnIdentification.RemoveCssClass("active");
                    btnDuplicate.AddCssClass("active");
                    btnOther.RemoveCssClass("active");
                    btnEnrollmentDefaults.RemoveCssClass("active");
                    break;
                case "btnOther":
                    divEnrollmentTypeControl.Visible = false;
                    divIdentificationControl.Visible = false;
                    divDuplicate.Visible = false;
                    divOther.Visible = true;
                    divEnrollmentDefaults.Visible = false;
                    btnEnrollmentType.RemoveCssClass("active");
                    btnIdentification.RemoveCssClass("active");
                    btnDuplicate.RemoveCssClass("active");
                    btnOther.AddCssClass("active");
                    btnEnrollmentDefaults.RemoveCssClass("active");
                    break;
                case "btnEnrollmentDefaults":
                    divEnrollmentTypeControl.Visible = false;
                    divIdentificationControl.Visible = false;
                    divDuplicate.Visible = false;
                    divOther.Visible = false;
                    divEnrollmentDefaults.Visible = true;
                    btnEnrollmentType.RemoveCssClass("active");
                    btnIdentification.RemoveCssClass("active");
                    btnDuplicate.RemoveCssClass("active");
                    btnOther.RemoveCssClass("active");
                    btnEnrollmentDefaults.AddCssClass("active");
                    break;
            }
        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public static List<ExceptionProperty> GetExceptionProperty()
        {
            List<ExceptionProperty> lstExceptionPropertyt = new List<ExceptionProperty>();
            try
            {
                EnrollmentConfigurationManager objEnrollmentConfManager = new EnrollmentConfigurationManager();
                lstExceptionPropertyt = objEnrollmentConfManager.GetAllProperties();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetExceptionProperty", "ucOther.ascx.cs", ex.Message);
            }
            return lstExceptionPropertyt;
        }

        [WebMethod]
        public static long InsertException(List<EnrollmentException> lstEnrollmentException)
        {
            long record = 0;
            EnrollmentConfigurationManager objEnrollmentConfManager = new EnrollmentConfigurationManager();
            SessionInfo objSessionInfo = new SessionInfo();
            objSessionInfo = (SessionInfo)HttpContext.Current.Session["UserSessionData"];
            string strUserName = Convert.ToString(objSessionInfo.LoginName);
            record = objEnrollmentConfManager.InsertException(lstEnrollmentException, strUserName);
            return record;
        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public static List<EnrollmentException> GetExceptionList()
        {
            List<EnrollmentException> lstEnrollmentException = new List<EnrollmentException>();
            EnrollmentConfigurationManager objEnrollmentConfManager = new EnrollmentConfigurationManager();
            lstEnrollmentException = objEnrollmentConfManager.GetEnrollmentException();
            return lstEnrollmentException;
        }
    }
}
using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.BUSINESS;
using ATI.Loyalty.Common.Authentication;

namespace ATI.Loyalty.WebApp
{
    public partial class ChangePasswordExt : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["PasswordChgMsg"] != null)
            {
                lblError.Text = Session["PasswordChgMsg"].ToString();
            }
            if (!IsPostBack)
            {
                #region populate domains
                LoginManager objLoginManager = new LoginManager();
                
                try
                {
                    ddlDomainchgpwdExt.DataSource = objLoginManager.getADDomains();
                    ddlDomainchgpwdExt.DataTextField = "ADDomainName";
                    ddlDomainchgpwdExt.DataValueField = "ADDomainID";
                    ddlDomainchgpwdExt.DataBind();
                    ddlDomainchgpwdExt.Items.Insert(0, "------------------Select Domain--------------");


                }
                catch (Exception ex)
                {
                    ErrorLoggerDAL.ErrorLog("Populatedomains", "ChangePasswordExt", ex.Message);

                }
                #endregion

            }
        }

        protected void Btnchangepwd_Click(object sender, EventArgs e)
        {
            if (txtNewPassword.Text == string.Empty)
            {
                lblError.Text = "Enter New Password";

            }
            else if (txtConfirmPassword.Text == string.Empty)
            {
                lblError.Text = "Enter Confirm Password";
            }
            else if (txtNewPassword.Text != txtConfirmPassword.Text)
            {
                lblError.Text = "New password and confirmation password do not match";
            }
            else if (ddlDomainchgpwdExt.SelectedIndex == 0)
            {
                lblError.Text = "Please select the Domain";
            }           
            else
            {
                ChangeUserPassword();
            }
        }

        private void ChangeUserPassword()
        {
            //System.Threading.Thread.Sleep(2500);
            bool result = false;
            try
            {
                LoginManager objLoginManager = new LoginManager();

                if (Session["PasswordChgMsg"] != null)
                {
                    result = objLoginManager.ChangePassword(Session["username"].ToString(), Session["password"].ToString(), txtNewPassword.Text.Trim(),true,ddlDomainchgpwdExt.SelectedItem.Text);
                }
                else
                {
                    result = objLoginManager.ChangePassword(Session["username"].ToString(), Session["password"].ToString(), txtNewPassword.Text.Trim(),ddlDomainchgpwdExt.SelectedItem.Text);
                }

            }
            catch (Exception ex)
            {
                if (ex.InnerException != null)
                {
                    lblError.Text = ex.InnerException.Message;
                    ErrorLoggerDAL.ErrorLog("Btnchangepwd_Click", "ChangePasswordExt", ex.InnerException.Message);

                }
                else
                {
                    lblError.Text = ex.Message;
                    ErrorLoggerDAL.ErrorLog("Btnchangepwd_Click", "ChangePasswordExt", ex.Message);

                }
            }
            if (result)
            {
                Session["PasswordChgMsg"] = null;
                Response.Redirect("Login.aspx");
            }
        }

        protected void BtnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("Login.aspx");

        }
        

    }
}

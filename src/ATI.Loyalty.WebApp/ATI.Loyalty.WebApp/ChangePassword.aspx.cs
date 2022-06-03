using System;
using System.Configuration;
using System.IO;
using System.Linq;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Common.Data.Helper;
using ATI.Loyalty.WebApp.App_Constants;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Resources;

namespace ATI.Loyalty.WebApp
{
    public partial class ChangePassword : System.Web.UI.Page
    {
        #region Private Constants
        private const string APP_VERSION = "AppVersion";
        private const string INFO = "info";
        private const string USER = "user";
        private const string PLAYER_ID = "PlayerId";
        private const string AD_DOMAIN_NAME = "ADDomainName";
        private const string AD_DOMAIN_ID = "ADDomainID";
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            string Password = Request.QueryString[INFO];
            string UserName = Request.QueryString[USER];
            if (!string.IsNullOrEmpty(UserName) && !string.IsNullOrEmpty(Password))
            {
                Response.Redirect("ChangePasswordExt.aspx");
            }
            if (!IsPostBack)
            {
                Session[PLAYER_ID] = null;

                lblVersion.Text = ConfigurationManager.AppSettings[APP_VERSION];

                #region Populate domains
                LoginManager objLoginManager = new LoginManager();
                try
                {
                    ddlDomainchgpwd.DataSource = objLoginManager.getADDomains();
                    ddlDomainchgpwd.DataTextField = AD_DOMAIN_NAME;
                    ddlDomainchgpwd.DataValueField = AD_DOMAIN_ID;
                    ddlDomainchgpwd.DataBind();
                    ddlDomainchgpwd.Items.Insert(0, "---Select Domain---");

                    SetCardArtImageToChangePwd();
                }
                catch (Exception ex)
                {
                    ErrorLoggerDAL.ErrorLog("Populatedomains", "ChangePassword", ex.Message);

                }
                #endregion
            }
        }

        protected void BtnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("Login.aspx");
        }

        /// <summary>
        /// Handles the Click event of the Btn change pwd control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Btnchangepwd_Click(object sender, EventArgs e)
        {
            lblError.Text = string.Empty;
            if (txtUsername.Text == string.Empty)
            {
                lblError.Text = Resource.UserID_Required_Msg;
            }
            else if (txtOldPassword.Text == string.Empty)
            {
                lblError.Text = Resource.Old_Password_Required_Msg;
            }
            else if (txtNewPassword.Text == string.Empty)
            {
                lblError.Text = Resource.New_Password_Required_Msg;
            }
            else if (txtConfirmPassword.Text == string.Empty)
            {
                lblError.Text = Resource.Confirm_Password_Required_Msg;
            }
            else if (txtNewPassword.Text != txtConfirmPassword.Text)
            {
                lblError.Text = Resource.Pwd_Not_Matched_Msg;
            }
            else if (ddlDomainchgpwd.SelectedIndex == 0)
            {
                lblError.Text = Resource.Domain_Required_Msg;
            }
            else if (txtOldPassword.Text == txtNewPassword.Text)
            {
                lblError.Text = Resource.Old_New_Pwd_Match_Msg;
            }
            else
            {
                ChangeUserPassword();
            }
        }

        #region Change Password
        private void ChangeUserPassword()
        {
            //System.Threading.Thread.Sleep(2500);
            bool resultfrm_login = false;
            try
            {
                LoginManager objPennLoginManager = new LoginManager();
                resultfrm_login = objPennLoginManager.ChangePassword(txtUsername.Text.Trim(), txtOldPassword.Text.Trim(), txtNewPassword.Text.Trim(), ddlDomainchgpwd.SelectedItem.Text);
                if (resultfrm_login)
                {
                    lblError.Text = "Password changed successfully.please cancel and re-login.";
                    lblError.ForeColor = System.Drawing.Color.Green;
                    //ScriptManager.RegisterStartupScript(this, GetType(), "SuccessMessage", "SuccessMessage('Password changed successfully.',1);", true);
                }
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null)
                {
                    lblError.Text = ex.InnerException.Message;
                    ErrorLoggerDAL.ErrorLog("Btnchangepwd_Click", "ChangePassword", ex.InnerException.Message);

                }
                else
                {
                    if (ex.Message.Contains("Logon failure: unknown user name or bad password."))
                        lblError.Text = "Logon Failure:  Unknown User ID or Bad Password.";
                    else
                        lblError.Text = ex.Message;
                    ErrorLoggerDAL.ErrorLog("Btnchangepwd_Click", "ChangePassword", ex.Message);

                }
            }
        }
        #endregion

        #region "INITILIZING AD HELPER CLASS"
        private ADSHelper CreateADSHelper(ADConfigSettingsInfo objConfigDetails)
        {
            ADSHelper objadsHelper = null;


            try
            {
                objadsHelper = new ADSHelper()
                {
                    DirectoryPath = objConfigDetails.LDAPPaths,
                    UserName = objConfigDetails.ADLoginName,
                    Password = Cryptography.DecryptString(objConfigDetails.ADLoginPassword),
                    DomainName = objConfigDetails.ADDomains,
                    GroupPrefix = objConfigDetails.ADGroupFilter
                };
            }
            catch (Exception)
            {
            }

            return objadsHelper;
        }
        #endregion "INITILIZING AD HELPER CLASS"

        protected void btnClose_Click(object sender, EventArgs e)
        {
            try
            {
                if (hdnRedirectionEnabled.Value == "1")
                    Response.Redirect("Login.aspx");
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnClose_Click", "ChangePassword", ex.Message);
            }
        }

        #region Card Art Image

        private void SetCardArtImageToChangePwd()
        {
            string fileName = string.Empty;
            dvCardArt.Visible = false;
            dvLoginBox.Attributes.Remove("style");
            dvLoginBox.Attributes.Add("style", "margin-left:100px;");

            //Not Exist Directory
            var imageFilePath = Server.MapPath(AppConstants.CardArtImagePath);
            if (!Directory.Exists(imageFilePath))
                return;

            //Get All files from folder and read
            var filesInfolder = Directory.GetFiles(imageFilePath);

            //when images are more than default 
            if (filesInfolder.Length > 1)
            {
                fileName = Path.GetFileName(filesInfolder.FirstOrDefault(x => !(new FileInfo(x)).FullName.Contains(AppConstants.DefaultImageName)));
            }
            else if (filesInfolder.Length.Equals(1))
            {
                //Default Image Name
                fileName = Path.GetFileName(filesInfolder.FirstOrDefault(x => (new FileInfo(x)).FullName.Contains(AppConstants.DefaultImageName)));
            }

            if (!string.IsNullOrEmpty(fileName))
            {
                dvCardArt.Visible = true;
                dvLoginBox.Attributes.Remove("style");
                dvLoginBox.Attributes.Add("style", "margin-left:40px!important;margin-top:60px!important;");
                byte[] imageArray = System.IO.File.ReadAllBytes(Server.MapPath($"{AppConstants.CardArtImagePath}{fileName}"));
                string base64ImageRepresentation = Convert.ToBase64String(imageArray);
                imgChngePwdCardArt.ImageUrl = "data:image/jpeg;base64," + base64ImageRepresentation;
            }
        }

        #endregion
    }
}

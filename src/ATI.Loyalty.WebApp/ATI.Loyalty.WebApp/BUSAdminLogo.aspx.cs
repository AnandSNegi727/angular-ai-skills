using System;
using System.Linq;
using System.Web.UI;
using ATI.Loyalty.WebApp.Utitlity;
using ATI.Loyalty.WebApp.Entity;
using BUSINESS.Manager;
using Entity;
using Infragistics.Web.UI.GridControls;
using BUSINESS.DAL;
using System.IO;

namespace ATI.Loyalty.WebApp
{
    public partial class BUSAdminLogo : System.Web.UI.Page
    {

        #region Variables, Properties & Objects

        private GroupPermissionInfo _objGroupPermission;
        private SessionInfo _objSessionInfo;

        private readonly LogoDAL _objLogoDAL = new LogoDAL();

        private enum ActiveFilter
        {
            Active,
            Inactive,
            All
        }

        #endregion Variables, Properties & Objects

        #region Page Load

        protected void Page_Load(object sender, EventArgs e)
        {
            #region Permissions

            if (Session["GROUPPERMISSIONS"] != null)
                _objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];

            if (Session["UserSessionData"] != null)
                _objSessionInfo = (SessionInfo)Session["UserSessionData"];

            btnAddType.Enabled = _objGroupPermission.TM_TRANMGMTADMINISTRATION;
            btnSave.Enabled = _objGroupPermission.TM_TRANMGMTADMINISTRATION;

            if (_objGroupPermission.TM_TRANMGMTADMINISTRATION == false)
            {
                const string msg = "User does not have permissions to use this function";
                ScriptManager.RegisterStartupScript(Page, GetType(), "Logo",
                    "PumaMessage('" + msg + "', 'Logo');", true);
                return;
            }

            #endregion

            if (!IsPostBack)
            {
                ClearControls();
                EnableDisableControls(false);
                hidActiveFilter.Value = ActiveFilter.Active.ToString();
                ApplyListBoxFilter();
            }
        }

        #endregion

        #region Custom Methods

        private void ClearControls()
        {
            hdnLogoId.Value = "0";
            txtName.Text = string.Empty;
            txtDesc.Text = string.Empty;
            chkActive.Checked = false;
            txtFilter.Text = string.Empty;
            lblErrorMsg.Text = string.Empty;
            lblErrorMsg.Attributes.Remove("style");
            if (Session["UploadedHostImage"] != null)
            {
                File.Delete(Convert.ToString(Session["UploadedHostImage"]));
            }
            Session["UploadedHostImage"] = null;
            imgLogo.Attributes.Add("src", "");
        }

        private void EnableDisableControls(bool isControlEnabled)
        {
            txtName.Enabled = isControlEnabled;
            txtDesc.Enabled = isControlEnabled;
            chkActive.Enabled = isControlEnabled;
            btnSave.Enabled = isControlEnabled;
        }

        #endregion

        #region Filter Criteria

        private void ApplyListBoxFilter()
        {
            lblErrorMsg.Text = "";
            lblErrorMsg.Attributes.Remove("style");
            var objEntity = new Logo
            { 
                Name = !string.IsNullOrEmpty(txtFilter.Text) ? txtFilter.Text : null
            };

            if (ddlStatus.SelectedItem.Text.Equals(ActiveFilter.Active.ToString(), StringComparison.InvariantCultureIgnoreCase))
            {
                objEntity.Active = true;
            }
            else if (ddlStatus.SelectedItem.Text.Equals(ActiveFilter.Inactive.ToString(), StringComparison.InvariantCultureIgnoreCase))
            {
                objEntity.Active = false;
            }
            else if (ddlStatus.SelectedItem.Text.Equals(ActiveFilter.All.ToString(), StringComparison.InvariantCultureIgnoreCase))
            {
                objEntity.Active = null;
            }
            BindSideList(objEntity);
            ClearControls();
            EnableDisableControls(false);
        }

        #endregion

        #region Get / Display

        private void BindSideList(Logo objEntity)
        {
            lstType.DataSource = _objLogoDAL.GetLogo(objEntity);
            lstType.DataTextField = "Name";
            lstType.DataValueField = "ID";
            lstType.DataBind();
        }

        private void BindData(long id)
        {

            hdnLogoId.Value = Convert.ToString(id);
            var result = _objLogoDAL.GetLogo(new Logo { ID = id }).SingleOrDefault();
            if (result != null)
            {
                if (_objGroupPermission.TM_TRANMGMTADMINISTRATION)
                {
                    EnableDisableControls(true);
                }
                txtName.Text = result.Name;
                txtDesc.Text = result.Description;
                //Create Base64String from MemoryStream
                //Remember to add data:image/jpeg;base64
                string base64String = string.Format("data:image/jpeg;base64,{0}", Convert.ToBase64String(result.LogoImg));
                //Add attribute "src" to asp:image control and assign base64String as its value
              
                imgLogo.Attributes.Add("src", base64String);
                chkActive.Checked = (result.Active ?? false);
            }
        }

        #endregion

        #region Button Events

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (ValidateLogo())
            {
                string logofile = Convert.ToString(Session["UploadedHostImage"]);
                var objEntity = new Logo
                {
                    ID = Convert.ToInt64(hdnLogoId.Value),
                    Name = txtName.Text,
                    Description = txtDesc.Text,
                    Active = chkActive.Checked,
                    UpdatedBy = _objSessionInfo.LoginName,
                    UpdatedDate = DateTime.Now,
                    CreatedBy = _objSessionInfo.LoginName,
                    CreatedDate = DateTime.Now,
                };
                if (Session["UploadedHostImage"] != null) objEntity.LogoImg = File.ReadAllBytes(Convert.ToString(Session["UploadedHostImage"]));

                var _out = hdnLogoId.Value == "0"
                    ? _objLogoDAL.InsertLogo(objEntity)
                    : _objLogoDAL.UpdateLogo(objEntity);

                if (_out > 0)
                {
                    string message = string.Format("Record {0} successfully",
                        (hdnLogoId.Value == "0" ? "inserted" : "updated"));
                    ClearControls();
                    EnableDisableControls(false);
                    ApplyListBoxFilter();
                    lblErrorMsg.Text = message;
                    lblErrorMsg.Attributes.Add("style", "color:green");
                }
            }
        }

        protected void btnAddType_Click(object sender, EventArgs e)
        {
            ClearControls();
            EnableDisableControls(true);
            chkActive.Checked = true;
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            lstType.SelectedIndex = -1;
            ClearControls();
            EnableDisableControls(false);
        }

        #endregion

        protected void lstType_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblErrorMsg.Text = "";
            lblErrorMsg.Attributes.Remove("style");
            ClearControls();
            BindData(Convert.ToInt64(lstType.SelectedValue));
            btnSave.Enabled = _objGroupPermission.TM_TRANMGMTADMINISTRATION;
            EnableDisableControls(_objGroupPermission.TM_TRANMGMTADMINISTRATION);
        }

        #region Validate Data

        private bool ValidateLogo()
        {
            if (FormValidator.IsRequired(txtName, lblErrorMsg, "Logo name"))
            {
                lblErrorMsg.Attributes.Add("style", "color:red"); return false;
            }
            if (hdnLogoId.Value=="0" && Session["UploadedHostImage"] == null)
            {
                lblErrorMsg.Text = "Image cannot be blank";
                lblErrorMsg.Attributes.Add("style", "color:red");
                return false;
            }
            return true;
        }

        #endregion

        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyListBoxFilter();
        }
    }
}
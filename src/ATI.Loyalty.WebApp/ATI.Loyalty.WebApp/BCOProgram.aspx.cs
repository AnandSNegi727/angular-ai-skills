using BUSINESS.Manager;
using Entity;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utitlity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ATI.Loyalty.WebApp
{
    public partial class BCOProgram : System.Web.UI.Page
    {
        #region Variables, Properties & Objects
        private GroupPermissionInfo _objGroupPermission;
        private SessionInfo _objSessionInfo;

        private readonly BCOProgramManager _objManager = new BCOProgramManager();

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

            btnAddType.Enabled = _objGroupPermission.MANAGEBCOPROGRAMTYPE;
            btnSave.Enabled = _objGroupPermission.MANAGEBCOPROGRAMTYPE;

            if (_objGroupPermission.VIEWBCOPROGRAMTYPE == false)
            {
                const string msg = "User does not have permissions to use this function";
                ScriptManager.RegisterStartupScript(Page, GetType(), "BCO Program", "PumaMessage('" + msg + "', 'BCO Program');", true);
                return;
            }
            #endregion
            if(!IsPostBack)
            {
                ClearControls();
                EnableDisableControls(false);
                hidActiveFilter.Value = ActiveFilter.Active.ToString();
                ApplyListBoxFilter();
            }
        }
        #endregion

        protected void btnApplyFilter_Click(object sender, ImageClickEventArgs e)
        {
            ApplyListBoxFilter();
        }

        #region Custom Methods
        private void ClearControls()
        {
            hdnBCOProgramTypeId.Value = "0";
            txtName.Text = string.Empty;
            txtDescription.Text = string.Empty;
            chkActive.Checked = false;
            lblErrorMsg.Text = string.Empty;
        }

        private void EnableDisableControls(bool isControlEnabled)
        {
            txtName.Enabled = isControlEnabled;
            chkActive.Enabled = isControlEnabled;
            txtDescription.Enabled = isControlEnabled;
            btnSave.Enabled = isControlEnabled;
        }
        #endregion

        protected void lstBCOProgramType_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblErrorMsg.Text = "";
            BindData(Convert.ToInt64(lstBCOProgramType.SelectedValue));
            btnSave.Enabled = _objGroupPermission.MANAGEBCOPROGRAMTYPE;
            EnableDisableControls(_objGroupPermission.MANAGEBCOPROGRAMTYPE);
        }
        #region Filter Criteria
        protected void btnActive_Click(object sender, EventArgs e)
        {
            hidActiveFilter.Value = ActiveFilter.Active.ToString();
            ApplyListBoxFilter();
        }

        protected void btnInactive_Click(object sender, EventArgs e)
        {
            hidActiveFilter.Value = ActiveFilter.Inactive.ToString();
            ApplyListBoxFilter();
        }

        protected void btnAll_Click(object sender, EventArgs e)
        {
            hidActiveFilter.Value = ActiveFilter.All.ToString();
            ApplyListBoxFilter();
        }
        private void ApplyListBoxFilter()
        {
            lblErrorMsg.Text = "";
            var objEntity = new BCOProgramType
            {
                Name = !string.IsNullOrEmpty(txtFilter.Text) ? txtFilter.Text : null
            };

            if (hidActiveFilter.Value == ActiveFilter.Active.ToString())
            {
                objEntity.Active = true;
                btnActive.CssClass = "LINKON";
                btnInactive.CssClass = btnAll.CssClass = "LINKOFF";
            }
            else if (hidActiveFilter.Value == ActiveFilter.Inactive.ToString())
            {
                objEntity.Active = false;
                btnInactive.CssClass = "LINKON";
                btnActive.CssClass = btnAll.CssClass = "LINKOFF";
            }
            else if (hidActiveFilter.Value == ActiveFilter.All.ToString())
            {
                objEntity.Active = null;
                btnAll.CssClass = "LINKON";
                btnActive.CssClass = btnInactive.CssClass = "LINKOFF";
            }
            BindSideList(objEntity);
            ClearControls();
            EnableDisableControls(false);
        }
        #endregion

        #region Get / Display
        private void BindSideList(BCOProgramType objEntity)
        {
            lstBCOProgramType.DataSource = ViewState["Name"] = _objManager.GetProgramType(objEntity);
            lstBCOProgramType.DataTextField = "Name";
            lstBCOProgramType.DataValueField = "BCOProgramId";
            lstBCOProgramType.DataBind();
        }
        private void BindData(long id)
        {
            hdnBCOProgramTypeId.Value = Convert.ToString(id);
            var result = _objManager.GetProgramType(new BCOProgramType { BCOProgramId = id }).SingleOrDefault();
            
            if (result != null)
            {
                if (_objGroupPermission.MANAGEBCOPROGRAMTYPE)
                {
                    EnableDisableControls(true);
                }
                txtName.Text = result.Name;
                txtDescription.Text = result.Description;
                chkActive.Checked = (result.Active ?? false);
            }
        }
        #endregion
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            lstBCOProgramType.SelectedIndex = -1;
            ClearControls();
            EnableDisableControls(false);
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Validate())
            {
                var objEntity = new BCOProgramType
                {
                    BCOProgramId = Convert.ToInt64(hdnBCOProgramTypeId.Value),
                    Name = txtName.Text,
                    Description=txtDescription.Text,
                    Active = chkActive.Checked,
                    UpdatedBy = _objSessionInfo.LoginName,
                    UpdatedDate = DateTime.Now,
                    CreatedBy = _objSessionInfo.LoginName,
                    CreatedDate = DateTime.Now,
                };
                
                var _out = hdnBCOProgramTypeId.Value == "0"
                    ? _objManager.InsertProgramType(objEntity)
                    : _objManager.UpdateProgramType(objEntity);

                if (_out > 0)
                {
                    string message = string.Format("Record {0} successfully",
                        (hdnBCOProgramTypeId.Value == "0" ? "inserted" : "updated"));
                    ClearControls();
                    EnableDisableControls(false);
                    ApplyListBoxFilter();
                    lblErrorMsg.Text = message;
                }
            }
        }

        protected void btnAddType_Click(object sender, ImageClickEventArgs e)
        {
            ClearControls();
            EnableDisableControls(true);
            chkActive.Checked = true;
            lstBCOProgramType.SelectedIndex = -1;
        }
        private new bool Validate()
        {
            if (FormValidator.IsRequired(txtName, lblErrorMsg, "BCO Program Name")) return false;
            if (FormValidator.IsRequired(txtDescription, lblErrorMsg, "BCO Program Description")) return false;
            if (hdnBCOProgramTypeId.Value == "0")
            {
                if (ViewState["Name"] != null)
                {
                    List<BCOProgramType> objList = (List<BCOProgramType>)ViewState["Name"];
                    if (objList != null)
                    {
                        string name = Convert.ToString(objList.Where(x => x.Name.ToUpper() == txtName.Text.ToUpper()).FirstOrDefault());
                        if (!string.IsNullOrEmpty(name))
                        {
                            lblErrorMsg.Text = "BCO Program Name Already Exist";
                            return false;
                        }
                    }
                }
            }    
            return true;
        }
    }
}
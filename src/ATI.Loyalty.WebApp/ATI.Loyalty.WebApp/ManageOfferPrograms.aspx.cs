using System.Linq;
using BUSINESS.Manager;
using Entity;
using ATI.Loyalty.WebApp.Entity;
using System;
using System.Web.UI;
using ATI.Loyalty.WebApp.Utitlity;
using Infragistics.Web.UI.GridControls;
using System.Web.UI.WebControls;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.Common.Shared;

namespace ATI.Loyalty.WebApp
{
    public partial class ManageOfferPrograms :BasePage
    {
        #region Variables, Properties & Objects
        private GroupPermissionInfo _objGroupPermission;
        private SessionInfo _objSessionInfo;

        private readonly ProgramTypeManager _objProgramTypeManager = new ProgramTypeManager();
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
           
            if (this.ValidatePageOnInitialization("VIEWOFFERPROGRAMS", "VIEW OFFER PROGRAMS", ref _objSessionInfo, ref _objGroupPermission, CommonPopup))
            {

                btnAddType.Enabled = _objGroupPermission.MANAGEOFFERPROGRAMS;
                btnSave.Enabled = _objGroupPermission.MANAGEOFFERPROGRAMS;

                if (_objGroupPermission.VIEWOFFERPROGRAMS == false)
                {
                    msg1.Value = "User does not have permissions to use this function";
                    return;
                }
                #endregion

                if (!IsPostBack)
                {
                    ClearControls();
                    EnableDisableControls(false);
                    hidActiveFilter.Value = ActiveFilter.Active.ToString();
                    ddlStatus.SelectedValue = ActiveFilter.Active.ToString();
                    ApplyListBoxFilter();
                }
            }
        }
        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }

        #endregion

        #region Custom Methods
        private void ClearControls()
        {
            hdnProgramTypeId.Value = "0";
            txtName.Text = string.Empty;
            chkActive.Checked = false;
            lblErrorMsg.Text = string.Empty;
            wdgProgramSubTypes.ClearDataSource();
            wdgProgramSubTypes.DataSource = null;
            wdgProgramSubTypes.DataBind();
        }

        private void EnableDisableControls(bool isControlEnabled)
        {
            txtName.Enabled = isControlEnabled;
            chkActive.Enabled = isControlEnabled;
            btnAddSubtype.Enabled = isControlEnabled;
            btnSave.Enabled = isControlEnabled;
        }
        #endregion

        #region Filter Criteria

        protected void DdlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlStatus.SelectedValue.Equals("Active"))
            {
                hidActiveFilter.Value = ActiveFilter.Active.ToString();

            }
            else if (ddlStatus.SelectedValue.Equals("Inactive"))
            {
                hidActiveFilter.Value = ActiveFilter.Inactive.ToString();
            }
            else
            {
                hidActiveFilter.Value = ActiveFilter.All.ToString();
            }
            ApplyListBoxFilter();
        }

        protected void btnApplyFilter_Click(object sender, ImageClickEventArgs e)
        {
            ApplyListBoxFilter();
        }

        private void ApplyListBoxFilter()
        {
            lblErrorMsg.Text = "";
            var objEntity = new ProgramType
            {
                ProgramTypeName = !string.IsNullOrEmpty(txtFilter.Text) ? txtFilter.Text : null
            };

            if (hidActiveFilter.Value == ActiveFilter.Active.ToString())
            {
                objEntity.Active = true;
            }
            else if (hidActiveFilter.Value == ActiveFilter.Inactive.ToString())
            {
                objEntity.Active = false;
            }
            else if (hidActiveFilter.Value == ActiveFilter.All.ToString())
            {
                objEntity.Active = null;
            }
            BindSideList(objEntity);
            ClearControls();
            EnableDisableControls(false);
        }

        #endregion

        #region Get / Display

        private void BindSideList(ProgramType objEntity)
        {

            lstType.DataSource = _objProgramTypeManager.GetProgramType(objEntity);
            lstType.DataTextField = "ProgramTypeName";
            lstType.DataValueField = "ProgramTypeId";
            lstType.DataBind();
        }

        private void BindData(long id)
        {
            hdnProgramTypeId.Value = Convert.ToString(id);
            var result = _objProgramTypeManager.GetProgramType(new ProgramType { ID = id }).SingleOrDefault();
            if (result != null)
            {
                if (_objGroupPermission.MANAGEOFFERPROGRAMS)
                {
                    EnableDisableControls(true);
                    btnAddSubtype.Enabled = true;
                }
                txtName.Text = result.ProgramTypeName;
                chkActive.Checked = (result.Active ?? false);
                wdgProgramSubTypes.ClearDataSource();

                wdgProgramSubTypes.DataSource =
                    _objProgramTypeManager.GetProgramSubType(new ProgramSubType { Active = true, ProgramTypeId = result.ProgramTypeId });
                wdgProgramSubTypes.DataBind();
            }
        }
        #endregion

        #region Button Events
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Validate())
            {
                var objEntity = new ProgramType
                {
                    ProgramTypeId = Convert.ToInt64(hdnProgramTypeId.Value),
                    ProgramTypeName = txtName.Text,
                    Active = chkActive.Checked,
                    UpdatedBy = _objSessionInfo.LoginName,
                    UpdatedDate = DateTime.Now,
                    CreatedBy = _objSessionInfo.LoginName,
                    CreatedDate = DateTime.Now,
                };

                var _out = hdnProgramTypeId.Value == "0"
                    ? _objProgramTypeManager.InsertProgramType(objEntity)
                    : _objProgramTypeManager.UpdateProgramType(objEntity);

                if (_out > 0)
                {
                    string message = string.Format("Record {0} successfully",
                        (hdnProgramTypeId.Value == "0" ? "inserted" : "updated"));
                    ClearControls();
                    EnableDisableControls(false);
                    ApplyListBoxFilter();
                    lblErrorMsg.Text = message;
                }
            }
        }
        protected void btnAddType_Click(object sender, EventArgs e)
        {
            ClearControls();
            EnableDisableControls(true);
            btnAddSubtype.Enabled = false;
            chkActive.Checked = true;
            lstType.SelectedIndex = -1;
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
            BindData(Convert.ToInt64(lstType.SelectedValue));
            btnSave.Enabled = _objGroupPermission.MANAGEOFFERPROGRAMS;
            EnableDisableControls(_objGroupPermission.MANAGEOFFERPROGRAMS);
        }

        #region Pop Button Events
        protected void btnPopCancel_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, GetType(), "AddSubType", "hideSubTypeModelPopup();", true);
        }

        protected void btnPopSave_Click(object sender, EventArgs e)
        {
            if (SubTypeValidate())
            {
                var objentitysubtype = new ProgramSubType
                {
                    ProgramTypeId = Convert.ToInt64(hdnProgramTypeId.Value),
                    ProgramSubTypeName = txtSubtype.Text,
                    Active = true,
                    UpdatedBy = _objSessionInfo.LoginName,
                    UpdatedDate = DateTime.Now,
                    CreatedBy = _objSessionInfo.LoginName,
                    CreatedDate = DateTime.Now
                };
                var _out = _objProgramTypeManager.InsertProgramSubType(objentitysubtype);
                if (_out > 0)
                {
                    wdgProgramSubTypes.ClearDataSource();
                    wdgProgramSubTypes.DataSource =
                        _objProgramTypeManager.GetProgramSubType(new ProgramSubType
                        {
                            Active = true,
                            ProgramTypeId = objentitysubtype.ProgramTypeId
                        });
                    wdgProgramSubTypes.DataBind();
                    ScriptManager.RegisterStartupScript(Page, GetType(), "AddSubType", "hideSubTypeModelPopup();", true);

                }
            }
        }

        protected void btnAddSubtype_Click(object sender, EventArgs e)
        {
            txtSubtype.Text = string.Empty;
            lblSubTypeErrorMsg.Text = string.Empty;

            ScriptManager.RegisterStartupScript(Page, GetType(), "AddSubType", "showSubTypeModelPopup();", true);
        }

        protected void btnDeleteSubType_OnClick(object sender, ImageClickEventArgs e)
        {
            if (_objGroupPermission.MANAGEOFFERPROGRAMS)
            {
                var item =
                    ((Infragistics.Web.UI.TemplateContainer)(((Control)(sender)).Parent)).Item as GridRecordItem;
                if (item != null)
                {
                    var gridRecord = (GridRecord)item.Row;
                    var programTypeId = Convert.ToInt64(gridRecord.DataKey[1]);
                    var programSubTypeId = Convert.ToInt64(gridRecord.DataKey[0]);
                    var _out = _objProgramTypeManager.UpdateOfferSubType(new ProgramSubType
                    {
                        Active = false,
                        ProgramSubTypeId = programSubTypeId,
                        ProgramTypeId = programTypeId,
                        UpdatedDate = DateTime.Now,
                        UpdatedBy = _objSessionInfo.LoginName
                    });
                    if (_out > 0)
                    {
                        wdgProgramSubTypes.ClearDataSource();
                        lblErrorMsg.Text = "Offer sub type deleted successfully";
                        wdgProgramSubTypes.DataSource =
                            _objProgramTypeManager.GetProgramSubType(new ProgramSubType
                            {
                                Active = true,
                                ProgramTypeId = programTypeId
                            });
                        wdgProgramSubTypes.DataBind();
                    }
                }
            }
            else
            {
                const string msg = "User does not have permissions to use this Button";
                ScriptManager.RegisterStartupScript(Page, GetType(), "Delete", "PumaMessage('" + msg + "', 'Delete');", true);
            }
        }
        #endregion

        private new bool Validate()
        {
            if (FormValidator.IsRequired(txtName, lblErrorMsg, "Program type name")) return false;

            return true;
        }

        private bool SubTypeValidate()
        {
            if (FormValidator.IsRequired(txtSubtype, lblSubTypeErrorMsg, "Program sub type name")) return false;
            return true;
        }
    }
}
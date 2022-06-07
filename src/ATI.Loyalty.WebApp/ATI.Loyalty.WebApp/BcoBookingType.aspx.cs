using BUSINESS.Manager;
using ATI.Loyalty.WebApp.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Entity;
using ATI.Loyalty.WebApp.Utitlity;

namespace ATI.Loyalty.WebApp
{
    public partial class BcoBookingType : Page
    {
        #region Variables, Properties & Objects
        private GroupPermissionInfo _objGroupPermission;
        private SessionInfo _objSessionInfo;

        private readonly BookingTypeManager _objBookingTypeManager = new BookingTypeManager();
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

            btnAddType.Enabled = _objGroupPermission.MANAGEBCOBOOKINGTYPE;
            btnSave.Enabled = _objGroupPermission.MANAGEBCOBOOKINGTYPE;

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
            hdnBookingTypeId.Value = "0";
            txtName.Text = string.Empty;
            txtBcoDesc.Text = string.Empty;
            chkActive.Checked = false;
            lblBcoTypeErrorMsg.Text = string.Empty;
        }

        private void EnableDisableControls(bool isControlEnabled)
        {
            txtName.Enabled = isControlEnabled;
            txtBcoDesc.Enabled = isControlEnabled;
            chkActive.Enabled = isControlEnabled;
            btnSave.Enabled = isControlEnabled;
        }
        #endregion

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

        protected void btnApplyFilter_Click(object sender, ImageClickEventArgs e)
        {
            ApplyListBoxFilter();
        }

        private void ApplyListBoxFilter()
        {
            lblBcoTypeErrorMsg.Text = "";
            var objEntity = new BcoBookingTypeInfo
            {
                BcoBookingTypeName = !string.IsNullOrEmpty(txtFilter.Text) ? txtFilter.Text : null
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

        private void BindSideList(BcoBookingTypeInfo objEntity)
        {

            lstType.DataSource = _objBookingTypeManager.GetBookingType(objEntity);
            lstType.DataTextField = "BcoBookingTypeName";
            lstType.DataValueField = "BcoBookingTypeId";
            lstType.DataBind();
        }

        private void BindData(long id)
        {
            hdnBookingTypeId.Value = Convert.ToString(id);
            var result = _objBookingTypeManager.GetBookingType(new BcoBookingTypeInfo { ID = id }).SingleOrDefault();
            if (result != null)
            {
                if (_objGroupPermission.MANAGEOFFERPROGRAMS)
                {
                    EnableDisableControls(true);
                }
                txtName.Text = result.BcoBookingTypeName;
                txtBcoDesc.Text = result.BcoBookingTypeDescription;
                chkActive.Checked = (result.Active ?? false);

            }
        }
        #endregion

        #region Events
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Validate())
            {
                var objEntity = new BcoBookingTypeInfo
                {
                    BcoBookingTypeId = Convert.ToInt64(hdnBookingTypeId.Value),
                    BcoBookingTypeName = txtName.Text,
                    BcoBookingTypeDescription = txtBcoDesc.Text,
                    Active = chkActive.Checked,
                    UpdatedBy = _objSessionInfo.LoginName,
                    UpdatedDate = DateTime.Now,
                    CreatedBy = _objSessionInfo.LoginName,
                    CreatedDate = DateTime.Now,
                };

                var _out = hdnBookingTypeId.Value == "0"
                    ? _objBookingTypeManager.InsertBookingType(objEntity)
                    : _objBookingTypeManager.UpdateBookingType(objEntity);

                if (_out > 0)
                {
                    string message = string.Format("Record {0} successfully",
                        (hdnBookingTypeId.Value == "0" ? "inserted" : "updated"));
                    ClearControls();
                    EnableDisableControls(false);
                    ApplyListBoxFilter();
                    lblBcoTypeErrorMsg.Text = message;
                }
            }
        }

        private new bool Validate()
        {
            return !FormValidator.IsRequired(txtName, lblBcoTypeErrorMsg, "Booking type name");
        }

        protected void btnAddType_Click(object sender, ImageClickEventArgs e)
        {
            ClearControls();
            EnableDisableControls(true);
            chkActive.Checked = true;
            lstType.SelectedIndex = -1;
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            lstType.SelectedIndex = -1;
            ClearControls();
            EnableDisableControls(false);
        }

        protected void lstType_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblBcoTypeErrorMsg.Text = "";
            BindData(Convert.ToInt64(lstType.SelectedValue));
            btnSave.Enabled = _objGroupPermission.MANAGEBCOBOOKINGTYPE;
            EnableDisableControls(_objGroupPermission.MANAGEBCOBOOKINGTYPE);
        }
        #endregion

        
    }
}
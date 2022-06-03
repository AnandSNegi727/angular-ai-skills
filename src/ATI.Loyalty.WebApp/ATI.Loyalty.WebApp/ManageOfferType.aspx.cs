using System;
using System.Linq;
using System.Web.UI;
using ATI.Loyalty.WebApp.Utitlity;
using ATI.Loyalty.WebApp.Entity;
using BUSINESS.Manager;
using Entity;
using Infragistics.Web.UI.GridControls;
using static ATI.Loyalty.Common.Shared.CoreCommonEnums;

namespace ATI.Loyalty.WebApp
{
    public partial class ManageOfferType : System.Web.UI.Page
    {
        #region Variables, Properties & Objects
        private const string PROMO_CAPS = "PROMO";
        private GroupPermissionInfo _objGroupPermission;
        private SessionInfo _objSessionInfo;

        private readonly OfferTypeManager _objOfferTypeManager = new OfferTypeManager();

        private enum ActiveFilter
        {
            Active,
            Inactive,
            All
        }

        #endregion Variables, Properties & Objects

        #region Page Load

        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {
            #region Permissions

            if (Session["GROUPPERMISSIONS"] != null)
                _objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];

            if (Session["UserSessionData"] != null)
                _objSessionInfo = (SessionInfo)Session["UserSessionData"];

            btnAddType.Enabled = _objGroupPermission.ADDEDITOFFERTYPE;
            btnSave.Enabled = _objGroupPermission.ADDEDITOFFERTYPE;

            if (_objGroupPermission.VIEWOFFERTYPE == false)
            {
                const string msg = "User does not have permissions to use this function";
                hdnMessage.Value = "User does not have permissions to use this function";
                ScriptManager.RegisterStartupScript(Page, GetType(), "Offer Types",
                    "PumaMessage('" + msg + "', 'Offer Types');", true);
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

        #endregion

        #region Custom Methods

        /// <summary>
        /// Clears the controls.
        /// </summary>
        private void ClearControls()
        {
            hdnOfferTypeId.Value = "0";
            txtName.Text = string.Empty;
            txtCode.Text = string.Empty;
            chkActive.Checked = false;
            lblErrorMsg.Text = string.Empty;
            wdgOfferTypes.DataSource = null;
            wdgOfferTypes.DataBind();
        }

        /// <summary>
        /// Enables the disable controls.
        /// </summary>
        /// <param name="isControlEnabled">if set to <c>true</c> [is control enabled].</param>
        private void EnableDisableControls(bool isControlEnabled)
        {
            txtName.Enabled = isControlEnabled;
            txtCode.Enabled = isControlEnabled;
            chkActive.Enabled = isControlEnabled;
            chkWebAppRedemable.Enabled = isControlEnabled;
            btnAddSubtype.Enabled = isControlEnabled;
            btnSave.Enabled = isControlEnabled;
            if (isControlEnabled && txtName.Text.ToUpper() == PROMO_CAPS)
            {
                chkWebAppRedemable.Checked = false;
                chkWebAppRedemable.Enabled = false;
                txtName.Enabled = false;
                chkActive.Enabled = false;
            }
            else if (isControlEnabled && (txtName.Text.ToUpper() == OfferTypes.Bonusing.ToString().ToUpper() || txtName.Text.ToUpper() == OfferTypes.Kiosk.ToString().ToUpper()))
            {
                txtName.Enabled = false;
                chkActive.Enabled = false;
            }
            if (!_objGroupPermission.ADDEDITOFFERTYPE)
            {
                txtName.Enabled = false;
                txtCode.Enabled = false;
                chkActive.Enabled = false;
                chkWebAppRedemable.Enabled = false;
                btnAddSubtype.Enabled = false;
            }
        }

        #endregion

        #region Filter Criteria

        /// <summary>
        /// Handles the Click event of the btnActive control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnActive_Click(object sender, EventArgs e)
        {
            txtFilter.Text = string.Empty;
            hidActiveFilter.Value = ActiveFilter.Active.ToString();
            ApplyListBoxFilter();
        }

        /// <summary>
        /// Handles the Click event of the btnInactive control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnInactive_Click(object sender, EventArgs e)
        {
            txtFilter.Text = string.Empty;
            hidActiveFilter.Value = ActiveFilter.Inactive.ToString();
            ApplyListBoxFilter();
        }

        /// <summary>
        /// Handles the Click event of the btnAll control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnAll_Click(object sender, EventArgs e)
        {
            txtFilter.Text = string.Empty;
            hidActiveFilter.Value = ActiveFilter.All.ToString();
            ApplyListBoxFilter();
        }

        protected void DdlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilter.Text = string.Empty;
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

        /// <summary>
        /// Handles the Click event of the btnApplyFilter control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ImageClickEventArgs"/> instance containing the event data.</param>
        protected void btnApplyFilter_Click(object sender, ImageClickEventArgs e)
        {
            ApplyListBoxFilter();
        }

        /// <summary>
        /// Applies the ListBox filter.
        /// </summary>
        private void ApplyListBoxFilter()
        {
            lblErrorMsg.Text = "";
            var objEntity = new OfferType
            {
                OfferTypeName = !string.IsNullOrEmpty(txtFilter.Text) ? txtFilter.Text : null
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

        /// <summary>
        /// Binds the side list.
        /// </summary>
        /// <param name="objEntity">The object entity.</param>
        private void BindSideList(OfferType objEntity)
        {
            lstType.DataSource = _objOfferTypeManager.GetOfferType(objEntity);
            lstType.DataTextField = "OfferTypeName";
            lstType.DataValueField = "OfferTypeId";
            lstType.DataBind();
        }

        /// <summary>
        /// Binds the data.
        /// </summary>
        /// <param name="id">The identifier.</param>
        private void BindData(long id)
        {
            wdgOfferTypes.ClearDataSource();

            hdnOfferTypeId.Value = Convert.ToString(id);
            var result = _objOfferTypeManager.GetOfferType(new OfferType { OfferTypeId = id }).SingleOrDefault();
            if (result != null)
            {
                if (_objGroupPermission.ADDEDITOFFERTYPE)
                {
                    EnableDisableControls(true);
                    btnAddSubtype.Enabled = true;
                }
                txtName.Text = result.OfferTypeName;
                txtCode.Text = result.OfferTypeCode;
                chkActive.Checked = (result.Active ?? false);
                chkWebAppRedemable.Checked = (result.WebAppRedeemable);

                wdgOfferTypes.DataSource =
                    _objOfferTypeManager.GetOfferSubType(new OfferSubType
                    {
                        Active = true,
                        OfferTypeId = result.OfferTypeId
                    });
                wdgOfferTypes.DataBind();
            }
        }

        #endregion

        #region Button Events

        /// <summary>
        /// Handles the Click event of the btnSave control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (ValidateOfferType())
            {
                var objEntity = new OfferType
                {
                    OfferTypeId = Convert.ToInt64(hdnOfferTypeId.Value),
                    OfferTypeName = txtName.Text,
                    OfferTypeCode = txtCode.Text,
                    Active = chkActive.Checked,
                    WebAppRedeemable = chkWebAppRedemable.Checked,
                    UpdatedBy = _objSessionInfo.LoginName,
                    UpdatedDate = DateTime.Now,
                    CreatedBy = _objSessionInfo.LoginName,
                    CreatedDate = DateTime.Now,
                };

                var _out = hdnOfferTypeId.Value == "0"
                    ? _objOfferTypeManager.InsertOfferType(objEntity)
                    : _objOfferTypeManager.UpdateOfferType(objEntity);

                if (_out > 0)
                {
                    string message = string.Format("Record {0} successfully",
                        (hdnOfferTypeId.Value == "0" ? "inserted" : "updated"));
                    ClearControls();
                    EnableDisableControls(false);
                    ApplyListBoxFilter();
                    lblErrorMsg.Text = message;
                }
            }
        }

        /// <summary>
        /// Handles the Click event of the btnAddType control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ImageClickEventArgs" /> instance containing the event data.</param>
        protected void btnAddType_Click(object sender, EventArgs e)
        {
            ClearControls();
            EnableDisableControls(true);
            btnAddSubtype.Enabled = false;
            chkActive.Checked = true;
        }

        /// <summary>
        /// Handles the Click event of the btnCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            lstType.SelectedIndex = -1;
            ClearControls();
            EnableDisableControls(false);
        }

        #endregion

        #region Protected Events
        /// <summary>
        /// Handles the OnTextChanged event of the txtUniversalid control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        protected void txtName_OnTextChanged(object sender, EventArgs e)
        {
            if (txtName.Text.ToUpper() == PROMO_CAPS)
            {
                chkWebAppRedemable.Checked = false;
                chkWebAppRedemable.Enabled = false;
            }
            else
            {
                chkWebAppRedemable.Enabled = true;
            }
        }

        /// <summary>
        /// Handles the SelectedIndexChanged event of the lstType control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void lstType_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblErrorMsg.Text = "";
            ClearControls();
            BindData(Convert.ToInt64(lstType.SelectedValue));
            btnSave.Enabled = _objGroupPermission.ADDEDITOFFERTYPE;
            EnableDisableControls(true);
        }

        /// <summary>
        /// Handles Data Filter Event.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void OfferGrid_DataFiltered(object sender, FilteredEventArgs e)
        {
            BindData(Convert.ToInt64(lstType.SelectedValue));
        }
        #endregion

        #region Pop Button Events

        /// <summary>
        /// Handles the Click event of the btnPopCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnPopCancel_Click(object sender, EventArgs e)
        {
            lblErrorMsg.Text = "";
            ScriptManager.RegisterStartupScript(Page, GetType(), "AddSubType", "hideSubTypeModelPopup();", true);
        }

        /// <summary>
        /// Handles the Click event of the btnPopSave control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnPopSave_Click(object sender, EventArgs e)
        {
            if (ValidateOfferSubType())
            {
                var objentitysubtype = new OfferSubType
                {
                    OfferTypeId = Convert.ToInt64(hdnOfferTypeId.Value),
                    OfferSubTypeName = txtSubtype.Text,
                    OfferSubTypeCode = txtCodePopup.Text,
                    Active = true,
                    UpdatedBy = _objSessionInfo.LoginName,
                    UpdatedDate = DateTime.Now,
                    CreatedBy = _objSessionInfo.LoginName,
                    CreatedDate = DateTime.Now
                };
                var _out = _objOfferTypeManager.InsertOfferSubType(objentitysubtype);
                if (_out > 0)
                {
					ScriptManager.RegisterStartupScript(Page, GetType(), "AddSubType", "hideSubTypeModelPopup();", true);
                    BindData(Convert.ToInt64(hdnOfferTypeId.Value));
                }
            }
        }

        /// <summary>
        /// Handles the Click event of the btnAddSubtype control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnAddSubtype_Click(object sender, EventArgs e)
        {
            txtSubtype.Text = string.Empty;
            txtCodePopup.Text = string.Empty;
            lblSubTypeErrorMsg.Text = string.Empty;
            ScriptManager.RegisterStartupScript(Page, GetType(), "AddSubType", "showSubTypeModelPopup();", true);
        }

        /// <summary>
        /// Handles the OnClick event of the btnDeleteSubType control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ImageClickEventArgs"/> instance containing the event data.</param>
        protected void btnDeleteSubType_OnClick(object sender, ImageClickEventArgs e)
        {
            if (_objGroupPermission.ADDEDITOFFERTYPE)
            {
                long offerSubTypeId = 0;
                long offerTypeId = 0;
                var item =
                    ((Infragistics.Web.UI.TemplateContainer)(((Control)(sender)).Parent)).Item as GridRecordItem;
                if (item != null)
                {
                    var gridRecord = item.Row;
                    offerSubTypeId = Convert.ToInt64(gridRecord.DataKey[0]);
                    offerTypeId = Convert.ToInt64(gridRecord.DataKey[1]);
                }
                if (offerSubTypeId > 0)
                {
                    var _out = _objOfferTypeManager.UpdateOfferSubType(new OfferSubType
                    {
                        Active = false,
                        OfferSubTypeId = offerSubTypeId,
                        OfferTypeId = offerTypeId,
                        UpdatedBy = _objSessionInfo.LoginName,
                        UpdatedDate = DateTime.Now,
                        CreatedBy = _objSessionInfo.LoginName,
                        CreatedDate = DateTime.Now
                    });
                    if (_out > 0)
                    {
                        wdgOfferTypes.ClearDataSource();
                        lblErrorMsg.Text = "Offer sub type deleted successfully";
                        wdgOfferTypes.DataSource =
                            _objOfferTypeManager.GetOfferSubType(new OfferSubType
                            {
                                Active = true,
                                OfferTypeId = offerTypeId

                            });
                        wdgOfferTypes.DataBind();
                    }
                }
            }
            else
            {
                const string msg = "User does not have permissions to use this Button";
                ScriptManager.RegisterStartupScript(Page, GetType(), "Delete", "PumaMessage('" + msg + "', 'Delete');",
                    true);
            }
        }

        #endregion

        #region Validate Data

        /// <summary>
        /// Validates the type of the offer.
        /// </summary>
        /// <returns></returns>
        private bool ValidateOfferType()
        {
            bool isValid = false;

            if (FormValidator.IsRequired(txtName, lblErrorMsg, "Offer type name"))
            {
                isValid = false;
            }
            else if (FormValidator.IsRequired(txtCode, lblErrorMsg, "Offer type code"))
            {
                isValid = false;
            }
            else if ((hdnOfferTypeId.Value == "0") && (txtName.Text.ToUpper() == OfferTypes.Bonusing.ToString().ToUpper() || txtName.Text.ToUpper() == OfferTypes.Kiosk.ToString().ToUpper() || txtName.Text.ToUpper() == OfferTypes.Promo.ToString().ToUpper()))
            {
                lblErrorMsg.Text = "Invalid Offer Type.";
                isValid = false;
            }
            else
            {
                isValid = true;
            }

            return isValid;
        }

        /// <summary>
        /// Validates the type of the offer sub.
        /// </summary>
        /// <returns></returns>
        private bool ValidateOfferSubType()
        {
            if (FormValidator.IsRequired(txtSubtype, lblSubTypeErrorMsg, "Offer sub type name")) return false;
            if (FormValidator.IsRequired(txtCodePopup, lblSubTypeErrorMsg, "Offer sub type code")) return false;
            return true;
        }

        #endregion
    }
}
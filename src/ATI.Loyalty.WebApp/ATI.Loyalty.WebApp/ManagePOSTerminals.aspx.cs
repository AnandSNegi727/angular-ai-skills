using BUSINESS.DAL;
using BUSINESS.Manager;
using Entity;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ATI.Loyalty.WebApp
{
    public partial class ManagePOSTerminals : BasePage
    {
        #region Members
        enum RowIndex { No = 0, TerminalId = 1, RevenueCenterName = 2, RevenueCenterId = 3, PropertyName = 4, Active = 5, PropertyId = 6 }
        GroupPermissionInfo _objGroupPermission;
        Terminal terminal = new Terminal();
        TerminalOfferManager objTerminalOfferManager = new TerminalOfferManager();
        private const string GROUP_PERMISSIONS = "GROUPPERMISSIONS";
        SessionInfo objSessionInfo;

        #endregion

        #region Page Load Events
        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session[GROUP_PERMISSIONS] != null)
                _objGroupPermission = (GroupPermissionInfo)Session[GROUP_PERMISSIONS];
            else
                Response.Redirect(GlobalConstants.LOGIN_PAGE_NAME);
            if (this.ValidatePageOnInitialization("REVENUECENTERVIEW", "Manage POS Terminals", ref objSessionInfo, ref _objGroupPermission, CommonPopup))
            {

                if (!_objGroupPermission.REVENUECENTERGROUPVIEW)
                {
                    btnTerminalGroups.Visible = false;
                }
                if (!_objGroupPermission.REVENUECENTERVIEW)
                {
                    Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
                }
                if (!_objGroupPermission.REVENUECENTEREDIT)
                {
                    btnAddTerminal.Enabled = false;
                    btnAddTerminal.CssClass = "btn btn-tool bg-gray";
                }

                if (!IsPostBack)
                {
                    ViewState["RevenueCenter"] = null;
                    hdnBtnStatus.Value = "True";
                    btnActive.AddCssClass("btn-info");
                    btnActive.RemoveCssClass("btn-outline-info");
                }
                BindTerminalGrid(hdnBtnStatus.Value);
                SetMessage(false, false, string.Empty);
                SetPopUpMessage(false, false, string.Empty);
            }
        }
            protected void CommonPopup_Cancel(object sender, EventArgs e)
            {
                Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
                CommonPopup.Visible = false;
            }

            #endregion

            #region Page Events
            protected void btnManageTabs_Click(object sender, EventArgs e)
        {
            var imgBtn = (Button)sender;
            var imgBtnId = imgBtn.ID;
            switch (imgBtnId)
            {
                case "btnActive":
                    hdnBtnStatus.Value = "True";
                    btnActive.AddCssClass("btn-info");
                    btnActive.RemoveCssClass("btn-outline-info");
                    btnInactive.AddCssClass("btn-outline-info");
                    btnInactive.RemoveCssClass("btn-info");
                    btnAll.AddCssClass("btn-outline-info");
                    btnAll.RemoveCssClass("btn-info");
                    break;
                case "btnInactive":
                    hdnBtnStatus.Value = "False";
                    btnActive.AddCssClass("btn-outline-info");
                    btnActive.RemoveCssClass("btn-info");
                    btnInactive.AddCssClass("btn-info");
                    btnInactive.RemoveCssClass("btn-outline-info");
                    btnAll.AddCssClass("btn-outline-info");
                    btnAll.RemoveCssClass("btn-info");
                    break;
                case "btnAll":
                    hdnBtnStatus.Value = string.Empty;
                    btnActive.AddCssClass("btn-outline-info");
                    btnActive.RemoveCssClass("btn-info");
                    btnInactive.AddCssClass("btn-outline-info");
                    btnInactive.RemoveCssClass("btn-info");
                    btnAll.AddCssClass("btn-info");
                    btnAll.RemoveCssClass("btn-outline-info");
                    break;
            }
            BindTerminalGrid(hdnBtnStatus.Value);
        }

        protected void imgBtn_OnClick(object sender, EventArgs e)
        {
            var imgBtn = (LinkButton)sender;
            switch (imgBtn.ID)
            {
                case "btnTerminalGroups":
                    Response.Redirect("~/TerminalGroups.aspx", true);
                    break;
                case "btnTerminals":
                    Response.Redirect("~/ManagePOSTerminals.aspx", true);
                    break;
            }
        }

        protected void btnAddTerminal_Click(object sender, EventArgs e)
        {
            hdnActive.Value = string.Empty;
            hdnPropertyId.Value = string.Empty;
            hdnRevenueCenterId.Value = string.Empty;
            hdnRevenueCenterName.Value = string.Empty;
            hdnTerminalId.Value = string.Empty;
            OpenAddEditPopUp();
        }

        protected void revenueCenterGrid_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                var gridView = (GridView)sender;
                var row = gridView.SelectedRow;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        protected void revenueCenterGrid_PageIndexChanged(object sender, EventArgs e)
        {
            if (ViewState["RevenueCenter"] != null)
            {
                BindTerminalGrid(hdnBtnStatus.Value, false);
            }
        }

        protected void revenueCenterGrid_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                e.Row.Cells[(int)RowIndex.TerminalId].Visible = false;
                e.Row.Cells[(int)RowIndex.Active].Visible = false;
                e.Row.Cells[(int)RowIndex.PropertyId].Visible = false;
                e.Row.Cells[(int)RowIndex.RevenueCenterName].Text = Localize("RevenueCenterName");
                e.Row.Cells[(int)RowIndex.RevenueCenterId].Text = Localize("RevenueCenterNumber");
                e.Row.Cells[(int)RowIndex.PropertyName].Text = Localize("PropertyName");
            }
            else if (e.Row.RowType == DataControlRowType.Footer)
            {
                e.Row.Cells[(int)RowIndex.TerminalId].Visible = false;
                e.Row.Cells[(int)RowIndex.Active].Visible = false;
                e.Row.Cells[(int)RowIndex.PropertyId].Visible = false;
            }
            else if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[(int)RowIndex.TerminalId].Visible = false;
                e.Row.Cells[(int)RowIndex.Active].Visible = false;
                e.Row.Cells[(int)RowIndex.PropertyId].Visible = false;
                LinkButton lnkEdit = (e.Row.FindControl("btnPositive") as LinkButton);
                LinkButton lnkDelete = (e.Row.FindControl("btnNegetive") as LinkButton);
                bool.TryParse(e.Row.Cells[(int)RowIndex.Active].Text, out var isActive);
                if (!_objGroupPermission.REVENUECENTEREDIT)
                {
                    lnkEdit.Enabled = false;
                    lnkDelete.Enabled = false;
                    lnkEdit.CssClass = "btn btn-info disabled";
                    lnkDelete.CssClass = "btn btn-danger disabled";
                }
                else if (!isActive)
                {
                    lnkDelete.Enabled = false;
                    lnkDelete.CssClass = "btn btn-danger disabled";
                }
            }
        }

        /// <summary>
        /// Edit Terminal Group
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void revenueCenterGrid_PositiveClicking(object sender, EventArgs e)
        {
            try
            {
                LinkButton redeemButttom = (LinkButton)sender;
                GridViewRow terminal = (GridViewRow)redeemButttom.NamingContainer;
                hdnRevenueCenterId.Value = terminal.Cells[(int)RowIndex.RevenueCenterId].Text;
                hdnRevenueCenterName.Value = terminal.Cells[(int)RowIndex.RevenueCenterName].Text;
                hdnPropertyId.Value = terminal.Cells[(int)RowIndex.PropertyId].Text;
                hdnActive.Value = terminal.Cells[(int)RowIndex.Active].Text;
                hdnTerminalId.Value = terminal.Cells[(int)RowIndex.TerminalId].Text;
                //Set Pop Up Values
                OpenAddEditPopUp();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        /// <summary>
        /// Delete Terminal Group
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void revenueCenterGrid_NegativeClicking(object sender, EventArgs e)
        {
            try
            {
                LinkButton redeemButttom = (LinkButton)sender;
                GridViewRow terminal = (GridViewRow)redeemButttom.NamingContainer;
                hdnRevenueCenterId.Value = terminal.Cells[(int)RowIndex.RevenueCenterId].Text;
                hdnRevenueCenterName.Value = terminal.Cells[(int)RowIndex.RevenueCenterName].Text;

                ScriptManager.RegisterStartupScript(this.Page, GetType(), "ShowConfirmation", "ShowConfirmation();", true);
                upConfirmation.Update();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                long.TryParse(hdnTerminalId.Value, out var terminalId);
                if (ValidateRecord(hdnRevenueCenterName.Value, hdnRevenueCenterId.Value, hdnPropertyId.Value, terminalId))
                {
                    SaveRecord(terminalId);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }
        protected void btnYes_Click(object sender, EventArgs e)
        {
            try
            {
                long saved = 0;
                Terminal request = new Terminal()
                {
                    LoyaltyID = hdnRevenueCenterName.Value,
                    POSTerminalID = hdnRevenueCenterId.Value
                };
                saved = TerminalOfferDAL.DeleteTerminal(request);
                if (saved > 0)
                {
                    SetMessage(false, true, Localize("DeleteSuccess"));
                }
                else
                {
                    SetMessage(true, false, Localize("ErrorMessage"));
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            finally
            {
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "HideConfirmation", "HideConfirmation();", true);
                upConfirmation.Update();
                BindTerminalGrid(hdnBtnStatus.Value, true);
            }
        }
        #endregion

        #region Methods
        private void BindTerminalGrid(string status = "", bool forceReload = false)
        {
            try
            {
                if (ViewState["RevenueCenter"] == null || forceReload)
                {
                    var listTerminals = objTerminalOfferManager.GetAllTerminals(Session["AssignedProperties"].ToString());
                    ViewState["RevenueCenter"] = listTerminals;
                }
                var terminals = ViewState["RevenueCenter"] != null ? (List<Terminal>)ViewState["RevenueCenter"] : new List<Terminal>();
                if (!string.IsNullOrEmpty(status))
                {
                    terminals = terminals.Where(x => x.Active.ToString().Equals(status, StringComparison.InvariantCultureIgnoreCase)).ToList();
                }
                var gridData = (from terminal in terminals
                                select new
                                {
                                    TerminalId = terminal.TerminalID,
                                    LoyaltyId = terminal.LoyaltyID,
                                    POSTerminalID = terminal.POSTerminalID,
                                    PropertyName = terminal.PropertyName,
                                    Active = terminal.Active,
                                    PropertyId = terminal.PropertyID
                                }).ToList();

                BindTerminals(ConversionHelper.ToDataTable(gridData));
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }
        #endregion        

        #region Private Methods
        /// <summary>
        /// Opens Up Add/Edit Pop Up.
        /// </summary>
        private void OpenAddEditPopUp()
        {
            try
            {
                BindProperty();
                txtLoyaltyID.Text = hdnRevenueCenterName.Value;
                txtPOSTerminalID.Text = hdnRevenueCenterId.Value;
                bool.TryParse(hdnActive.Value, out bool active);
                chkIsActive.Checked = active;
                var data = ddlPropertyName.Items.FindByValue(hdnPropertyId.Value);
                if (data != null)
                    ddlPropertyName.SelectedValue = string.IsNullOrEmpty(hdnPropertyId.Value) ? "0" : hdnPropertyId.Value;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            finally
            {
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "ShowAddEdit", "ShowAddEdit();", true);
                upAddEdit.Update();
            }
        }

        //Bind Custom Data Grid
        private void BindTerminals(DataTable data)
        {
            revenueCenterGrid.ClearDataSource();
            revenueCenterGrid.DataSource = data;
            revenueCenterGrid.DataKeyNames = new string[] { "TerminalId" };
            revenueCenterGrid.DataBind();
        }

        private void SetMessage(bool error, bool success, string message)
        {
            errormessage.Visible = error;
            successmessage.Visible = success;
            lblSuccessMessage.Text = success ? message : string.Empty;
            lblErrorMessage.Text = error ? message : string.Empty;
        }

        private void BindProperty()
        {
            string line = Session["LoginProperties"].ToString();
            var userProps = line.Split(',').ToList();
            List<LookupInfo> stList = objTerminalOfferManager.GetPropertyList(Session["AssignedProperties"].ToString());
            var result = stList.Where(x => userProps.Contains(x.ID.ToString())).ToList();

            result.Insert(0, new LookupInfo() { ID = 0, Name = Localize("DefaultPropertySelection") });
            ddlPropertyName.DataSource = result;
            ddlPropertyName.DataTextField = "Name";
            ddlPropertyName.DataValueField = "ID";
            ddlPropertyName.DataBind();
        }

        private bool ValidateRecord(string revenueCenterName, string revenueCenterId, string propertyId, long terminalID = 0)
        {
            bool result = true;
            if (string.IsNullOrEmpty(txtLoyaltyID.Text.Trim()))
            {
                SetPopUpMessage(true, false, Localize("BlankRevenueCenterName"));
                return false;
            }
            if (string.IsNullOrEmpty(txtPOSTerminalID.Text.Trim()))
            {
                SetPopUpMessage(true, false, Localize("BlankRevenueCenterId"));
                return false;
            }
            if (ddlPropertyName.SelectedValue == "0")
            {
                SetPopUpMessage(true, false, Localize("BlankProperty"));
                return false;
            }

            List<Terminal> objTerminals = objTerminalOfferManager.GetAllTerminals(Session["AssignedProperties"].ToString());
            if (terminalID == 0 && objTerminals.Any(x => x.LoyaltyID.Equals(txtLoyaltyID.Text, StringComparison.InvariantCultureIgnoreCase) && x.Active))
            {
                SetPopUpMessage(true, false, Localize("DuplicateRevenueCenterName"));
                return false;
            }
            else if (terminalID != 0 && objTerminals.Any(x => x.LoyaltyID.Equals(txtLoyaltyID.Text, StringComparison.InvariantCultureIgnoreCase) && x.Active && x.TerminalID != terminalID))
            {
                SetPopUpMessage(true, false, Localize("DuplicateRevenueCenterName"));
                return false;
            }

            if (terminalID == 0 && !objTerminalOfferManager.IsExistsPOSTerminalId(txtPOSTerminalID.Text, Convert.ToInt64(ddlPropertyName.SelectedValue)))
            {
                SetPopUpMessage(true, false, Localize("DuplicateRevenueCenterId"));
                return false;
            }
            else if (terminalID != 0)
            {
                if (txtPOSTerminalID.Text.Equals(revenueCenterId, StringComparison.InvariantCultureIgnoreCase) && ddlPropertyName.SelectedValue == propertyId)
                {
                    return true;
                }
                else if (!objTerminalOfferManager.IsExistsPOSTerminalId(txtPOSTerminalID.Text, Convert.ToInt64(ddlPropertyName.SelectedValue)))
                {
                    SetPopUpMessage(true, false, Localize("DuplicateRevenueCenterId"));
                    return false;
                }
            }

            return result;
        }

        private void SaveRecord(long terminalId = 0)
        {
            long ID;
            string userName = string.Empty;
            SessionInfo objgetSessionInfo = new SessionInfo();
            objgetSessionInfo = (SessionInfo)Session["UserSessionData"];
            userName = objgetSessionInfo.LoginName;
            try
            {
                Terminal objTerminal = new Terminal()
                {
                    TerminalID = terminalId,
                    LoyaltyID = txtLoyaltyID.Text.Trim(),
                    POSTerminalID = txtPOSTerminalID.Text.Trim(),
                    PropertyID = Convert.ToInt64(ddlPropertyName.SelectedValue),
                    Active = chkIsActive.Checked,
                    UpdatedBy = userName,
                    CreatedBy = userName
                };

                ID = terminalId == 0 ?
                    objTerminalOfferManager.InsertTerminal(objTerminal) :
                    objTerminalOfferManager.UpdateTerminal(objTerminal);

                if (ID > 0)
                {
                    SetMessage(false, true, Localize("SaveSuccessMessage"));
                }
                else
                {
                    SetMessage(true, false, Localize("ErrorMessage"));
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            finally
            {
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "HideAddEdit", "HideAddEdit();", true);
                upAddEdit.Update();
                BindTerminalGrid(hdnBtnStatus.Value, true);
            }
        }

        private void SetPopUpMessage(bool error, bool success, string message)
        {
            subMessageError.Visible = error;
            subMessageSuccess.Visible = success;
            lblSubMessageSuccess.Text = success ? message : string.Empty;
            lblSubMessageError.Text = error ? message : string.Empty;
        }
        #endregion
    }
}
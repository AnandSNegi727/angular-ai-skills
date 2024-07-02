using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using BUSINESS.DAL;
using Entity;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.CommonBase;

namespace ATI.Loyalty.WebApp
{
    public partial class ManageOutletType : BasePage
    {
        #region Variable Declaration
        SessionInfo objGetSessionInfo;
        GroupPermissionInfo objGroupPermission;
        CompDAL dal = new CompDAL();
        #endregion

        #region Constants
        private const string PAYMENT_MAPPING = "OutletPosMapping.aspx";
        #endregion

        public string Comp_Action
        {
            get
            {
                return (ViewState["Comp_Action"] != null) ? (string)ViewState["Comp_Action"] : null;
            }
            set
            {
                ViewState["Comp_Action"] = value;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (this.ValidatePageOnInitialization("VIEWMANAGECOMP", "Manage Outlet Type", ref objGetSessionInfo, ref objGroupPermission, CommonPopup))
                {
                    SetPagePermissions();

                    if (!IsPostBack)
                    {
                        if (Session["PlayerId"] != null)
                            Session["PlayerId"] = null;

                        hidActiveFilter.Value = ActiveFilter.Active.ToString();
                        SearchOutletTypes();
                        hidTabName.Value = "OutletTypes";
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "ManageOutletType", ex.Message);
            }

            lblMessage.Text = "";
        }

        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }

        private void SetPagePermissions()
        {
            objGetSessionInfo = new SessionInfo();

            if (Session["UserSessionData"] != null)
            {
                objGetSessionInfo = (SessionInfo)Session["UserSessionData"];
            }

            if (Session["GROUPPERMISSIONS"] != null)
            {
                objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                btnOutletTypes.Enabled = objGroupPermission.VIEWMANAGEOUTLETTYPES;
                btnOutlets.Enabled = objGroupPermission.VIEWMANAGEOUTLET;
                btnCompItems.Enabled = objGroupPermission.VIEWMANAGECOMPITEMS;
                btnTerminalGroupMapping.Enabled = objGroupPermission.REVENUECENTERGROUPMAPVIEW;
                btnPosMapping.Enabled = objGroupPermission.VIEWEDITPAYMENTMAPPING;

                if (!objGroupPermission.VIEWMANAGEOUTLETTYPES)
                {
                    var querystringMenuId = HttpContext.Current?.Request?.QueryString?["Child"];
                    Response.Redirect($"{GlobalConstants.MANAGE_OUTLET_PAGE_NAME}?Child={querystringMenuId ?? string.Empty}", false);
                }
            }
        }

        #region display

        private void SearchOutletTypes()
        {
            try
            {
                List<TypeInfo> list = CompDAL.GetOutletType();
                if (txtFilter.Text != "") list = list.FindAll(x => x.TypeName.ToLower().Contains(txtFilter.Text.ToLower()));
                switch ((ActiveFilter)Enum.Parse(typeof(ActiveFilter), ddlExtStatus.SelectedItem.Text))
                {
                    case ActiveFilter.Active:
                        list = list.FindAll(x => x.Active);
                        break;
                    case ActiveFilter.Inactive:
                        list = list.FindAll(x => !x.Active);
                        break;
                    case ActiveFilter.All:
                        break;
                }
                lstMain.DataSource = list;
                lstMain.DataTextField = "TypeName";
                lstMain.DataValueField = "TypeID";
                lstMain.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("SearchOutletTypes", "ManageTransactionDetail", ex.Message);
            }

            ResetTypeInfo();
            btnSave.Visible = false;
        }

        private void ResetTypeInfo()
        {
            hidID.Value = "-1";
            txtName.Text = "";
            txtDesc.Text = "";
            chkActive.Checked = false;
            chkExternal.Checked = false;
            chkFreePlay.Checked = false;
            hidSelectedOutletType.Value = string.Empty;
        }

        protected void lstMain_SelectedIndexChanged(object sender, EventArgs e)
        {
            DisplayTypeInfo(Convert.ToInt64(lstMain.SelectedValue));

            if (objGroupPermission.UPDATEMANAGECOMP && objGroupPermission.UPDATEMANAGEOUTLETTYPES)
                btnSave.Visible = true;
        }

        private void DisplayTypeInfo(long TypeInfoId)
        {
            ResetTypeInfo();
            TypeInfo one = CompDAL.GetOutletType(TypeInfoId)[0];
            hidID.Value = TypeInfoId.ToString();

            txtName.Text = one.TypeName;
            txtDesc.Text = one.TypeDesc;
            chkActive.Checked = one.Active;
            chkExternal.Checked = one.External;
            chkFreePlay.Checked = one.Freeplay;
            hidSelectedOutletType.Value = one.Active.ToString();
        }
        #endregion display

        #region validation
        private bool IsRequired(TextBox one, string Msg)
        {
            if (one.Text == "")
            {
                lblMessage.Text = Msg + " is required";
                return true;
            }
            else
            {
                return false;
            }
        }
        private bool IsInvalidInt(TextBox one, string Msg)
        {
            int tmp;
            if (!int.TryParse(one.Text, out tmp))
            {
                lblMessage.Text = Msg + " is invalid";
                return true;
            }
            else
            {
                if (tmp < 0)
                {
                    lblMessage.Text = Msg + " is invalid";
                    return true;
                }
                return false;
            }
        }

        private bool ValidTypeInfo()
        {
            bool success = true;
            bool.TryParse(hidSelectedOutletType.Value, out bool active);
            if (!objGroupPermission.DELETEMANAGEOUTLETTYPES && !chkActive.Checked && active)
            {
                lblMessage.Text = Localize("UnauthorizedDelete");
                lblMessage.ForeColor = System.Drawing.Color.Red;
                success = false;
            }

            if (IsRequired(txtName, "Outlet Type")) success = false;
            if (IsRequired(txtDesc, "Outlet Type Description")) success = false;

            return success;
        }
        #endregion validation

        #region tabs
        protected void btnSetInbound_Click(object sender, EventArgs e)
        {
            Response.Redirect("ManageTransactionDetail.aspx");
        }
        #endregion tabs

        #region filter
        enum ActiveFilter { Active, Inactive, All }
        private void ApplyListBoxFilter()
        {
            SearchOutletTypes();
        }

        #endregion filter

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (ValidTypeInfo())
            {
                long ID = Convert.ToInt64(hidID.Value);
                long numSaved;
                if (ID > 0)
                    numSaved = CompDAL.UpdateOutletType(ID, txtName.Text, txtDesc.Text, objGetSessionInfo.LoginName, chkActive.Checked, chkExternal.Checked, chkFreePlay.Checked);
                else
                    numSaved = CompDAL.InsertOutletType(txtName.Text, txtDesc.Text, objGetSessionInfo.LoginName, chkActive.Checked, chkExternal.Checked, chkFreePlay.Checked);

                if (numSaved > 0 && ID > 0)
                {
                    SearchOutletTypes();
                    lstMain.SelectedIndex = -1;
                    ResetTypeInfo();
                    lblMessage.Text = "Outlet Type updated";
                }
                else if (numSaved > 0 && ID <= 0)
                {
                    SearchOutletTypes();
                    lstMain.SelectedIndex = -1;
                    ResetTypeInfo();
                    lblMessage.Text = "Outlet Type inserted";
                }
                else if (numSaved == -1)
                {
                    lblMessage.Text = "Failed. Outlet Type already exist.";
                }
                else if (numSaved == -2)
                {
                    lblMessage.Text = "An Outlet Type cannot be Inactivated until all active Outlets are unassociated to it.";
                }
                else
                {
                    lblMessage.Text = "Outlet Type not updated. Please try again.";
                }

            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            if (!IsOutletTypesUnChanged())
            {
                Comp_Action = "Cancel";
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowWarningModal();", true);
            }
            else
            {
                lstMain.SelectedIndex = -1;
                ResetTypeInfo();
                hidID.Value = "-1";
                btnSave.Visible = false;
            }
        }

        private bool IsOutletTypesUnChanged()
        {
            bool isChanged = false;
            if (lstMain.SelectedIndex >= 0)
            {
                List<TypeInfo> _lstOutletType = CompDAL.GetOutletType(Convert.ToInt64(lstMain.SelectedValue));
                var outletType = _lstOutletType.FirstOrDefault();

                isChanged = (chkActive.Checked == outletType.Active) &&
                    (chkExternal.Checked == outletType.External) &&
                    (chkFreePlay.Checked == outletType.Freeplay) &&
                    (txtName.Text == outletType.TypeName) &&
                    (txtDesc.Text == outletType.TypeDesc);
            }
            else
            {
                isChanged = txtDesc.Text == string.Empty &&
                    txtName.Text == string.Empty &&
                    !chkFreePlay.Checked &&
                    !chkExternal.Checked &&
                    !chkActive.Checked;
            }

            return isChanged;
        }

        protected void btnOutlets_Click(object sender, EventArgs e)
        {
            if (!IsOutletTypesUnChanged())
            {
                Comp_Action = "Outlets";
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowWarningModal();", true);
            }
            else
            {
                var querystringMenuId = HttpContext.Current?.Request?.QueryString?["Child"];
                Response.Redirect($"ManageOutlet.aspx?Child={querystringMenuId ?? string.Empty}");
            }
        }

        protected void btnOutletTypes_Click(object sender, EventArgs e)
        {
            if (!IsOutletTypesUnChanged())
            {
                Comp_Action = "OutletTypes";
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowWarningModal();", true);
            }
            else
            {
                var querystringMenuId = HttpContext.Current?.Request?.QueryString?["Child"];
                Response.Redirect($"ManageOutletType.aspx?Child={querystringMenuId ?? string.Empty}");
            }
        }

        protected void btnCompItems_Click(object sender, EventArgs e)
        {
            if (!IsOutletTypesUnChanged())
            {
                Comp_Action = "CompItems";
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowWarningModal();", true);
            }
            else
            {
                var querystringMenuId = HttpContext.Current?.Request?.QueryString?["Child"];
                Response.Redirect($"ManageCompItem.aspx?Child={querystringMenuId ?? string.Empty}");
            }
        }

        protected void btnTerminalGroupMapping_Click(object sender, EventArgs e)
        {
            if (!IsOutletTypesUnChanged())
            {
                Comp_Action = "TerminalGroupMapping";
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowWarningModal();", true);
            }
            else
            {
                var querystringMenuId = HttpContext.Current?.Request?.QueryString?["Child"];
                Response.Redirect($"CompTerminalGroupMapping.aspx?Child={querystringMenuId ?? string.Empty}");
            }
        }

        protected void btnPosMapping_Click(object sender, EventArgs e)
        {
            if (!IsOutletTypesUnChanged())
            {
                Comp_Action = "PosMap";
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowWarningModal();", true);
            }
            else
            {
                var querystringMenuId = HttpContext.Current?.Request?.QueryString?["Child"];
                Response.Redirect($"{PAYMENT_MAPPING}?Child={querystringMenuId ?? string.Empty}");
            }
        }

        protected void ddlExtStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyListBoxFilter();
        }

        protected void btnAddOutletType_Click(object sender, EventArgs e)
        {
            lstMain.SelectedIndex = -1;
            ResetTypeInfo();
            hidID.Value = "-1";
            chkActive.Checked = true;
            if (objGroupPermission.UPDATEMANAGECOMP && objGroupPermission.UPDATEMANAGEOUTLETTYPES)
                btnSave.Visible = true;
            else
            {
                lblMessage.Text = "You don't have permission to add new record.";
            }
        }

        protected void btnDialogOK_Click(object sender, EventArgs e)
        {
            var querystringMenuId = HttpContext.Current?.Request?.QueryString?["Child"];
            switch (Comp_Action)
            {
                case "Cancel":
                    Response.Redirect($"ManageOutletType.aspx?Child={querystringMenuId ?? string.Empty}");
                    break;

                case "Outlets":
                    Response.Redirect($"ManageOutlet.aspx?Child={querystringMenuId ?? string.Empty}");
                    break;

                case "OutletTypes":
                    Response.Redirect($"ManageOutletType.aspx?Child={querystringMenuId ?? string.Empty}");
                    break;

                case "CompItems":
                    Response.Redirect($"ManageCompItem.aspx?Child={querystringMenuId ?? string.Empty}");
                    break;

                case "PosMap":
                    Response.Redirect($"OutletPosMapping.aspx?Child={querystringMenuId ?? string.Empty}");
                    break;

                case "TerminalGroupMapping":
                    Response.Redirect($"CompTerminalGroupMapping.aspx?Child={querystringMenuId ?? string.Empty}");
                    break;
            }
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "HideWarningModal();", true);            
        }

        protected void btnDialogCancel_Click(object sender, EventArgs e)
        {            
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "HideWarningModal();", true);
        }
    }
}
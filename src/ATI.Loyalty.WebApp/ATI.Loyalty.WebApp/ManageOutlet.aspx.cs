using Ati.Buckets.Models.BO.Comp;
using Ati.Buckets.Models.BO.Outlet;
using ATI.Loyalty.Common.Business.Utilities;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Rewards.DAL.Utilities;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.BUSINESS;
using ATI.Loyalty.WebApp.Common;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.WebApp.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ATI.Loyalty.WebApp
{
    public partial class ManageOutlet : BasePage
    {
        #region Variable Declaration

        private SessionInfo objGetSessionInfo;
        private GroupPermissionInfo objGroupPermission;
        private CompDAL dal = new CompDAL();

        #endregion Variable Declaration

        #region Constants

        private const string INVALID_POS_ID_KEY = "InvalidPosIdMessage";
        private const string PAYMENT_MAPPING = "OutletPosMapping.aspx";

        #endregion Constants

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

        private int SessionUserId
        {
            get
            {
                return Convert.ToInt32(Session["LoginUserId"]);
            }
        }

        public string Outlet_Action
        {
            get
            {
                return (ViewState["Outlet_Action"] != null) ? (string)ViewState["Outlet_Action"] : null;
            }
            set
            {
                ViewState["Outlet_Action"] = value;
            }
        }

        private List<Printer> AllPrinters
        {
            get
            {
                return (ViewState["AllPrinters"] != null) ? (List<Printer>)ViewState["AllPrinters"] : new List<Printer>();
            }
            set
            {
                ViewState["AllPrinters"] = value;
            }
        }

        private List<Outlet> AllOutlets
        {
            get
            {
                return (ViewState["AllOutlets"] != null) ? (List<Outlet>)ViewState["AllOutlets"] : new List<Outlet>();
            }
            set
            {
                ViewState["AllOutlets"] = value;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                ucAlert.Visible = false;
                if (this.ValidatePageOnInitialization("VIEWMANAGECOMP", "Manage Outlet", ref objGetSessionInfo, ref objGroupPermission, CommonPopup))
                {
                    ucAlert.Visible = true;

                    SetPagePermissions();

                    if (!IsPostBack)
                    {
                        hidActiveFilter.Value = ActiveFilter.Active.ToString();
                        SearchOutlets();
                        BindDDL();
                        hidTabName.Value = "Outlets";
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "ManageOutlet", ex.Message);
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
          
            if (Session["GROUPPERMISSIONS"] != null)
            {
                objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                btnOutletTypes.Enabled = objGroupPermission.VIEWMANAGEOUTLETTYPES;
                btnOutlets.Enabled = objGroupPermission.VIEWMANAGEOUTLET;
                btnCompItems.Enabled = objGroupPermission.VIEWMANAGECOMPITEMS;
                btnTerminalGroupMapping.Enabled = objGroupPermission.REVENUECENTERGROUPMAPVIEW;
                btnPosMapping.Enabled = objGroupPermission.VIEWEDITPAYMENTMAPPING;

                if (!objGroupPermission.VIEWMANAGEOUTLET)
                {
                    var querystringMenuId = HttpContext.Current?.Request?.QueryString?["Child"];
                    Response.Redirect($"{PAYMENT_MAPPING}?Child={querystringMenuId ?? string.Empty}", false);
                }
            }
        }

        private void BindDDL()
        {
            List<TypeInfo> _lstOutletType = CompDAL.GetOutletType();
            TypeInfo SelectOutLetType = new TypeInfo { TypeName = "-- Select --", TypeDesc = "-- Select --", Active = true };
            _lstOutletType.Insert(0, SelectOutLetType);
            ddlOutletType.DataSource = _lstOutletType.Where(x => x.Active == true);
            ddlOutletType.DataTextField = "TypeName";
            ddlOutletType.DataValueField = "TypeID";
            ddlOutletType.DataBind();
            ddlOutletType.SelectedIndex = -1;

            List<TypeInfo> _lstForms = CompDAL.GetForms();
            TypeInfo SelectForms = new TypeInfo { TypeName = "-- Select --", TypeDesc = "-- Select --" };
            _lstForms.Insert(0, SelectForms);
            ddlForm.DataSource = _lstForms;
            ddlForm.DataTextField = "TypeName";
            ddlForm.DataValueField = "TypeID";
            ddlForm.DataBind();
            ddlForm.SelectedIndex = -1;

            ConfigurationPropertyManager objConfigurationPropertyManager = new ConfigurationPropertyManager();
            List<TypeInfo> _lstProperty = new List<TypeInfo>();
            DataSet dsProperty = objConfigurationPropertyManager.getConfigurationProperty("", true);
            foreach (DataRow dr in dsProperty.Tables[0].Rows)
            {
                if (SafeDataUtil.SafeBool(dr["Active"]) == true)
                {
                    TypeInfo data = new TypeInfo();
                    data.TypeID = SafeDataUtil.SafeLong(dr["PropertyID"]);
                    data.TypeName = SafeDataUtil.SafeString(dr["PropertyName"]);
                    data.Active = true;

                    var isUnivesalProperty = PropertyUtils.IsUniverse(data.TypeID);
                    if (!isUnivesalProperty)
                    {
                        _lstProperty.Add(data);
                    }
                }
            }
            TypeInfo SelectProperty = new TypeInfo { TypeName = "-- Select --", TypeDesc = "-- Select --" };
            _lstProperty.Insert(0, SelectProperty);
            ddlProperty.DataSource = _lstProperty;
            ddlProperty.DataTextField = "TypeName";
            ddlProperty.DataValueField = "TypeID";
            ddlProperty.DataBind();
            ddlProperty.SelectedIndex = -1;
        }

        #region display

        private void SearchOutlets(bool isReloadOutletCache = false)
        {
            try
            {
                List<Outlet> list = BucketApiHandler.ApiAccess.GetOutlets(isReloadOutletCache).ToList();
                AllOutlets = list;
                if (txtFilter.Text != "") list = list.FindAll(x => x.Name.ToLower().Contains(txtFilter.Text.ToLower()));
                switch ((ActiveFilter)Enum.Parse(typeof(ActiveFilter), ddlStatus.SelectedItem.Text))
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
                list = list.OrderBy(x => x.Name).ToList();
                lstMain.DataSource = list;
                lstMain.DataTextField = "Name";
                lstMain.DataValueField = "ID";
                lstMain.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("SearchOutlets", "ManageTransactionDetail", ex.Message);
            }

            ResetUC_X_Outlet();
            if (objGroupPermission.UPDATEMANAGEOUTLET)
            {
                btnSave.Visible = true;
            }
            else
            {
                btnSave.Visible = false;
            }
        }

        private void ResetUC_X_Outlet()
        {
            ClearValidations(new List<TextBox> { txtOutlet });
            ClearValidations(new List<DropDownList> { ddlProperty, ddlOutletType, ddlForm });
            hidID.Value = "-1";
            hidPropertyId.Value = "-1";
            txtOutlet.Text = "";
            txtOutletDesc.Text = "";
            ddlProperty.SelectedIndex = -1;
            ddlForm.SelectedIndex = -1;
            ddlOutletType.SelectedIndex = -1;
            ddlPrinter.SelectedIndex = -1;
            chkAutoSettle.Checked = false;
            txtPOSID.Text = "";
            chkActive.Checked = true;
            AllPrinters = null;
            ddlPrinter.SelectedIndex = -1;
            hidPristine.Value = "true";
            tbPrinterPath.Text = "";
            hidOutletStatus.Value = string.Empty;
        }

        protected void lstMain_SelectedIndexChanged(object sender, EventArgs e)
        {
            DisplayOutlet(Convert.ToInt64(lstMain.SelectedValue));
            if (objGroupPermission.UPDATEMANAGEOUTLET)
                btnSave.Visible = true;
        }

        private void DisplayOutlet(long outletId)
        {
            try
            {
                ResetUC_X_Outlet();
                Outlet outlet = BucketApiHandler.ApiAccess.GetOutletByID(outletId);
                hidID.Value = outletId.ToString();
                txtOutlet.Text = outlet.Name;
                txtOutletDesc.Text = outlet.Description;
                if (ddlProperty.Items.FindByValue(outlet.PropertyID.ToString()) != null)
                {
                    ddlProperty.SelectedValue = outlet.PropertyID.ToString();
                    hidPropertyId.Value = outlet.PropertyID.ToString();
                    BindPrinterDropdown(outlet.PropertyID);
                    int? printerId = AllPrinters.Find(x => x.PrinterPath == outlet.PrinterPath && x.PropertyID == outlet.PropertyID)?.PrinterID;
                    ddlPrinter.SelectedValue = printerId != null ? printerId.ToString() : null;
                }
                if (ddlOutletType.Items.FindByValue(outlet.OutletTypeId.ToString()) != null)
                {
                    ddlOutletType.SelectedValue = outlet.OutletTypeId.ToString();
                }
                chkActive.Checked = outlet.Active;
                hidOutletStatus.Value = outlet.Active.ToString();
                chkAutoSettle.Checked = outlet.AutoSettle;
                txtPOSID.Text = outlet.POSID;
                if (ddlForm.Items.FindByValue(outlet.FormId.ToString()) != null)
                {
                    ddlForm.SelectedValue = outlet.FormId.ToString();
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error, see log for more details";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                ErrorLoggerDAL.ErrorLog("DisplayOutlet", "ManageOutlet", ex.Message);
            }
        }

        #endregion display

        #region validation

        private bool IsRequired(TextBox tb, string Msg)
        {
            if (string.IsNullOrWhiteSpace(tb.Text))
            {
                lblMessage.Text = Msg + " is required";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                tb.AddCssClass("error-box");
                return true;
            }
            tb.RemoveCssClass("error-box");
            return false;
        }

        private bool IsRequired(DropDownList ddl, string Msg)
        {
            if (ddl.SelectedIndex <= 0)
            {
                lblMessage.Text = Msg + " is required";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                ddl.AddCssClass("error-box");
                return true;
            }
            ddl.RemoveCssClass("error-box");
            return false;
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

        private void ClearValidations(List<TextBox> tb_list)
        {
            tb_list.ForEach(tb =>
            {
                tb.RemoveCssClass("error-box");
            });
        }

        private void ClearValidations(List<DropDownList> ddl_list)
        {
            ddl_list.ForEach(ddl =>
            {
                ddl.RemoveCssClass("error-box");
            });
        }

        private bool ValidUC_X_Outlet()
        {

            ClearValidations(new List<TextBox> { txtOutlet });
            ClearValidations(new List<DropDownList> { ddlProperty, ddlOutletType, ddlForm });
            bool.TryParse(hidOutletStatus.Value, out bool active);
            if (!objGroupPermission.DELETEMANAGEOUTLET && !chkActive.Checked && active)
            {
                lblMessage.Text = Localize("UnauthorizedDelete");
                lblMessage.ForeColor = System.Drawing.Color.Red;
                return false;
            }
            if (IsRequired(txtOutlet, "Outlet Name")) return false;
            if (IsRequired(ddlProperty, "Property")) return false;
            if (IsRequired(ddlOutletType, "Outlet Type")) return false;
            if (IsRequired(ddlForm, "Form")) return false;
            if (lstMain.SelectedItem == null || (lstMain.SelectedItem != null && lstMain.SelectedItem.Text != txtOutlet.Text))
            {
                if (AllOutlets.Exists(x => x.PropertyID == Convert.ToInt64(ddlProperty.SelectedValue) && x.Name == txtOutlet.Text))
                {
                    lblMessage.Text = "Outlet Name already exist for selected property";
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                    return false;
                }
            } 
            long.TryParse(hidID.Value, out long outletId);
            if (AllOutlets.Exists(x => string.Equals(x.POSID, txtPOSID.Text.Trim(), StringComparison.InvariantCultureIgnoreCase)
                                  && x.PropertyID == Convert.ToInt64(ddlProperty.SelectedValue) && x.ID != outletId && x.Active) && 
                                       !string.IsNullOrEmpty(txtPOSID.Text.Trim()) )
            {
                var duplicatePosOutlet = AllOutlets.FirstOrDefault(x => string.Equals(x.POSID, txtPOSID.Text.Trim(), StringComparison.InvariantCultureIgnoreCase) && x.ID != outletId);
                lblMessage.Text = string.Format(Localize(INVALID_POS_ID_KEY), duplicatePosOutlet.Name , ddlProperty.SelectedItem.Text);
                lblMessage.ForeColor = System.Drawing.Color.Red;
                return false;
            }
            if (!chkActive.Checked)
            {
                try
                {
                    List<CompItem> comps = ApiHelper.RestApiAccess.GetCompItems();
                    if (comps.Exists(x => x.OutletID == Convert.ToInt64(hidID.Value) && x.Active == true))
                    {
                        lblMessage.Text = "Outlet cannot be marked inactive as one or more associated comp is active";
                        lblMessage.ForeColor = System.Drawing.Color.Red;
                        return false;
                    }
                }
                catch (Exception ex)
                {
                    lblMessage.Text = "Error, see log for more details";
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                    ErrorLoggerDAL.ErrorLog("ValidUC_X_Outlet", "ManageOutlet", ex.Message);
                    return false;
                }
            }
            return true;
        }

        #endregion validation

        #region tabs

        protected void btnSetInbound_Click(object sender, EventArgs e)
        {
            Response.Redirect("ManageTransactionDetail.aspx");
        }

        #endregion tabs

        #region filter

        private enum ActiveFilter
        { Active, Inactive, All }

        private void ApplyListBoxFilter()
        {
            SearchOutlets();
        }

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

        #endregion filter

        protected void btnSave_Click(object sender, EventArgs e)
        {
            string errorTitle = string.Empty;
            try
            {
                if (ValidUC_X_Outlet())
                {
                    Outlet outlet = GetOutletEntity();
                    if (outlet != null)
                    {
                        long newOutletId = Convert.ToInt64(hidID.Value);
                        outlet.ID = Convert.ToInt64(hidID.Value);
                        outlet.UserId = SessionUserId;
                        if (newOutletId <= 0)
                        {
                            errorTitle = "Create_Outlet";
                            newOutletId = BucketApiHandler.ApiAccess.CreateOutlet(outlet);
                        }
                        else
                        {
                            errorTitle = "Update_Outlet";
                            BucketApiHandler.ApiAccess.UpdateOutlet(outlet);
                            newOutletId = outlet.ID;
                        }
                        ResetUC_X_Outlet();
                        lstMain.ClearSelection();
                        lblMessage.Text = "Outlet Saved";
                        lblMessage.ForeColor = System.Drawing.Color.Green;
                        hidActiveFilter.Value = ActiveFilter.All.ToString();
                        SearchOutlets(isReloadOutletCache: true);

                        List<Outlet> data = new List<Outlet>();
                        switch ((ActiveFilter)Enum.Parse(typeof(ActiveFilter), ddlStatus.SelectedItem.Text))
                        {
                            case ActiveFilter.Active:
                                data = AllOutlets.FindAll(x => x.Active);
                                break;

                            case ActiveFilter.Inactive:
                                data = AllOutlets.FindAll(x => !x.Active);
                                break;

                            case ActiveFilter.All:
                                data = AllOutlets;
                                break;
                        }

                        if (data?.Any(x => x.ID == newOutletId) == true)
                        {
                            lstMain.SelectedValue = newOutletId.ToString();
                            lstMain_SelectedIndexChanged(null, null);
                        }
                    }
                    else
                    {
                        lblMessage.Text = "Error, see log for more details";
                        lblMessage.ForeColor = System.Drawing.Color.Red;
                        ErrorLoggerDAL.ErrorLog("btnSave_Click", "ManageOutlet", "Unable to get entity");
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error, see log for more details";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                ErrorLoggerDAL.ErrorLog(errorTitle, "ManageOutlet", ex.Message);
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            if (!IsOutletUnChanged())
            {
                Outlet_Action = "Cancel";
                Comp_Action = "Cancel";
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowWarningModal();", true);
            }
            else
            {
                if (!Convert.ToBoolean(hidPristine.Value))
                {
                    Outlet_Action = "Cancel";
                    Comp_Action = "Cancel";
                    //wdgConfirmCancel.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
                    // ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowWarningModal();", true);
                }
                else
                {
                    lstMain.ClearSelection();
                    ResetUC_X_Outlet();
                }
            }
        }

        protected void btnPosMapping_Click(object sender, EventArgs e)
        {
            if (!IsOutletUnChanged())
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

        protected void btnOutlets_Click(object sender, EventArgs e)
        {
            if (!IsOutletUnChanged())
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
            if (!IsOutletUnChanged())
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
            if (!IsOutletUnChanged())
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
            if (!IsOutletUnChanged())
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

        private void BindPrinterDropdown(long propId)
        {
            AllPrinters = AllPrinters.Count() > 0 ? AllPrinters : BucketApiHandler.ApiAccess.GetPrinters();
            ddlPrinter.DataSource = AllPrinters.Where(x => x.PropertyID == propId || x.PropertyID == -1);
            ddlPrinter.DataTextField = "PrinterPath";
            ddlPrinter.DataValueField = "PrinterID";
            ddlPrinter.DataBind();
            ddlPrinter.SelectedIndex = -1;
        }

        protected void btnPrinterCancel_Click(object sender, EventArgs e)
        {
        }

        protected void btnPrinterAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbPrinterPath.Text))
            {
                return;
            }
            string printerPath = tbPrinterPath.Text.Trim();
            Printer newPrinter = new Printer { PrinterID = -1, PropertyID = -1, PrinterPath = printerPath };
            AllPrinters = AllPrinters.Count() > 0 ? AllPrinters : BucketApiHandler.ApiAccess.GetPrinters();
            if (!AllPrinters.Exists(x => x.PrinterPath == printerPath))
            {
                List<Printer> printers = AllPrinters;
                printers.Add(newPrinter);
                AllPrinters = printers;
                long propId = Convert.ToInt64(ddlProperty.SelectedValue);
                BindPrinterDropdown(propId);
                ddlPrinter.Items.FindByText(newPrinter.PrinterPath).Selected = true;
            }
            tbPrinterPath.Text = "";
        }

        protected void ddlProperty_SelectedIndexChanged(object sender, EventArgs e)
        {
            long propId = Convert.ToInt64(ddlProperty.SelectedValue);
            ShowPropertyNotification(propId);
            BindPrinterDropdown(propId);
        }

        private void ShowPropertyNotification(long propId)
        {
            long outletId = 0;
            long propertyId = 0;
            Int64.TryParse(hidID.Value, out outletId);
            Int64.TryParse(hidPropertyId.Value, out propertyId);

            if (outletId > 0 && propId > 0 && propertyId > 0 && propId != propertyId)
            {
                List<CompItem> CompItems = ApiHelper.RestApiAccess.GetCompItems()?.Where(c => c.Active && c.OutletID == outletId).ToList();
                if (CompItems.Count > 0)
                {
                    ShowMessage(Localize("PropertyChangeRestricted"), Globalize(GlobalResourceKeys.ALERT_KEY), Enums.ModalType.Warning);
                }
            }
        }

        private void ShowMessage(string message, string header, Enums.ModalType modalType)
        {
            message = message.Replace("'", "\\'");
            ucAlert.ShowProceedButton = false;
            ucAlert.CloseButtonText = Globalize("Close");
            ucAlert.ShowCloseButton = true;
            ucAlert.HeaderText = header;
            ucAlert.ModalType = modalType;
            ucAlert.BodyText = message;
            ucAlert.ShowMessageBox_AsyncPostback();
        }

        private Outlet GetOutletEntity()
        {
            try
            {
                Outlet outlet = new Outlet
                {
                    Active = chkActive.Checked,
                    Name = txtOutlet.Text,
                    Description = txtOutletDesc.Text,
                    PropertyID = Int64.Parse(ddlProperty.SelectedValue),
                    FormId = Int64.Parse(ddlForm.SelectedValue),
                    AutoSettle = chkAutoSettle.Checked,
                    OutletTypeId = Int64.Parse(ddlOutletType.SelectedValue),
                    POSID = txtPOSID.Text
                };
                if (ddlPrinter != null && ddlPrinter.SelectedItem != null)
                {
                    outlet.PrinterPath = ddlPrinter.SelectedItem.Text;
                }
                return outlet;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetOutletEntity", "ManageOutlet", ex.Message);
                return null;
            }
        }

        protected void btnCancel_Yes_Click(object sender, EventArgs e)
        {
            var querystringMenuId = HttpContext.Current?.Request?.QueryString?["Child"];
            //wdgConfirmCancel.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
            switch (Outlet_Action)
            {
                case "Cancel":
                    Response.Redirect($"ManageOutlet.aspx?Child={querystringMenuId ?? string.Empty}");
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

                case "TerminalGroupMapping":
                    Response.Redirect($"CompTerminalGroupMapping.aspx?Child={querystringMenuId ?? string.Empty}");
                    break;
            }
        }

        protected void btnCancel_No_Click(object sender, EventArgs e)
        {
            //wdgConfirmCancel.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
        }

        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            SearchOutlets();
        }

        protected void btnAddOutlets_Click(object sender, EventArgs e)
        {
            lstMain.SelectedIndex = -1;
            ResetUC_X_Outlet();
            BindPrinterDropdown(-1);
            hidID.Value = "-1";
            hidPropertyId.Value = "-1";
            chkActive.Checked = true;
            if (objGroupPermission.UPDATEMANAGEOUTLET)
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
                    Response.Redirect($"ManageOutlet.aspx?Child={querystringMenuId ?? string.Empty}");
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

        private bool IsOutletUnChanged()
        {
            bool isChanged = false;
            if (lstMain.SelectedIndex >= 0)
            {
                Outlet outlet = BucketApiHandler.ApiAccess.GetOutletByID(Convert.ToInt64(lstMain.SelectedValue));
                int? printerId = AllPrinters.Find(x => x.PrinterPath == outlet.PrinterPath && x.PropertyID == outlet.PropertyID)?.PrinterID;

                isChanged = (chkActive.Checked == outlet.Active) &&
                    (ddlProperty.SelectedValue == outlet.PropertyID.ToString()) &&
                    (ddlPrinter.SelectedValue == ((printerId != null) ? printerId.ToString() : string.Empty)) &&
                    (ddlOutletType.SelectedValue == outlet.OutletTypeId.ToString()) &&
                    (chkAutoSettle.Checked == outlet.AutoSettle) &&
                    (ddlForm.SelectedValue == outlet.FormId.ToString()) &&
                    (txtPOSID.Text == outlet.POSID) &&
                    (txtOutlet.Text == outlet.Name) &&
                    (txtOutletDesc.Text == outlet.Description);
            }
            else
            {
                isChanged = txtOutletDesc.Text == string.Empty &&
                    txtOutlet.Text == string.Empty &&
                    txtPOSID.Text == string.Empty &&
                    ddlForm.SelectedIndex == 0 &&
                    ddlProperty.SelectedIndex == 0 &&
                    !chkAutoSettle.Checked &&
                    ddlPrinter.SelectedIndex == -1 &&
                    ddlOutletType.SelectedIndex == 0 &&
                    chkActive.Checked;
            }

            return isChanged;
        }
    }
}
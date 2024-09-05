using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Ati.Buckets.Models.BO.BucketView;
using Ati.Buckets.Models.BO.Comp;
using Ati.Buckets.Models.BO.Outlet;
using BUSINESS.Utitlity;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.WebApp.Entity;
using OutletStatusEnum = ATI.Loyalty.Common.Shared.BucketApiEnums.OutletStatus;
using ATI.Loyalty.WebApp.Common;
using Ati.Buckets.Models.BO.BucketStore;
using static System.Reflection.MethodBase;
using System.Web.Services;

namespace ATI.Loyalty.WebApp
{
    public partial class ManageCompItem : BasePage
    {
        #region Variable Declaration

        private SessionInfo objGetSessionInfo;
        private GroupPermissionInfo objGroupPermission;
        private CompDAL dal = new CompDAL();

        #endregion Variable Declaration

        #region Properties
        protected List<BucketViewInfo> _bucketViewCollection
        {
            get
            {
                return (Session["BucketsViews"] != null)
                    ? (List<BucketViewInfo>)Session["BucketsViews"]
                    : null;
            }
            set
            {
                Session["BucketsViews"] = value;
            }
        }

        protected List<BucketInfo> _bucketInfoCollection
        {
            get
            {
                return (Session["BucketInfo"] != null)
                    ? (List<BucketInfo>)Session["BucketInfo"]
                    : null;
            }
            set
            {
                Session["BucketInfo"] = value;
            }
        }
        private int SessionUserId
        {
            get
            {
                return Convert.ToInt32(Session["LoginUserId"]);
            }
        }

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
        #endregion
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (this.ValidatePageOnInitialization("VIEWMANAGECOMP", "Manage Comp Items", ref objGetSessionInfo, ref objGroupPermission, CommonPopup))
                {
                    SetPagePermissions();
                    if (!IsPostBack)
                    {
                        InitialSetup();
                        hidActiveFilter.Value = ActiveFilter.Active.ToString();
                        SearchCompItems();
                        BindDDL();
                        BindBucketList();
                        hidTabName.Value = "CompItems";
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "ManageCompItem", ex.Message);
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

                if (!objGroupPermission.VIEWMANAGECOMPITEMS)
                {
                    var querystringMenuId = HttpContext.Current?.Request?.QueryString?["Child"];
                    Response.Redirect($"{GlobalConstants.MANAGE_OUTLET_TYPE_PAGE_NAME}?Child={querystringMenuId ?? string.Empty}", false);
                }

            }
        }

        private void BindDDL(Outlet outlet = null)
        {
            List<Outlet> list = BucketApiHandler.ApiAccess.GetOutletsByFilter(new Ati.Buckets.Models.Messages.Request.GetOutletByFiltersRequestMessage() { Status = (char?)OutletStatusEnum.Active }); 
            if (outlet != null)
            {
                list.Add(outlet);
            }
            list = list?.OrderBy(x => x.Name).ToList();
            Outlet SelectOutLet = new Outlet { Name = "-- Select --", Description = "-- Select --", ID = -1 };
            list.Insert(0, SelectOutLet);
            ddlCompOutlet.DataSource = list;
            ddlCompOutlet.DataTextField = "Name";
            ddlCompOutlet.DataValueField = "ID";
            ddlCompOutlet.DataBind();
            ddlCompOutlet.SelectedIndex = -1;
        }

        #region display

        private void SearchCompItems()
        {
            try
            {
                List<CompItem> list = ApiHelper.RestApiAccess.GetCompItems();
                if (txtFilter.Text != "") list = list.FindAll(x => !string.IsNullOrEmpty(x.Name) && x.Name.ToLower().Contains(txtFilter.Text.ToLower()));
                switch ((ActiveFilter)Enum.Parse(typeof(ActiveFilter), hidActiveFilter.Value))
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
                list = list?.OrderBy(x => x.Name).ToList();
                lstMain.DataSource = list;
                lstMain.DataTextField = "Name";
                lstMain.DataValueField = "ID";
                lstMain.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("SearchCompItems", "ManageTransactionDetail", ex.Message);
            }

            ResetUC_X_CompItem();
            if (objGroupPermission.UPDATEMANAGECOMP && objGroupPermission.UPDATEMANAGECOMPITEMS)
            {
                btnSave.Visible = true;
            }
            else
            {
                btnSave.Visible = false;
            }
        }

        private void ResetUC_X_CompItem()
        {
            ClearValidations(new List<TextBox> { txtCompItem, txtCompDesc, txtCompValue, txtInternalCompVal });
            ddlCompOutlet.RemoveCssClass("error-box");
            hidID.Value = "-1";
            txtCompItem.Text = "";
            txtCompDesc.Text = "";
            txtInternalCompVal.Text = "";
            ddlCompOutlet.SelectedIndex = -1;
            txtCompValue.Text = "";
            txtInternalCompVal.Text = "";
            chkActive.Checked = true;
            btnCopy.Visible = false;
            Comp_Action = null;
            hidPristine.Value = "true";
            hdnSelectedBucket.Value = string.Empty;
            hidCompItemStatus.Value = string.Empty;
        }

        protected void lstMain_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindDDL();
            txtFilter.Text = string.Empty;
            Display_CompItem(Convert.ToInt64(lstMain.SelectedValue));
            if (objGroupPermission.UPDATEMANAGECOMP && objGroupPermission.UPDATEMANAGECOMPITEMS)
                btnSave.Visible = true;
        }

        private void Display_CompItem(long compId)
        {
            ResetUC_X_CompItem();
            btnCopy.Visible = true;
            btnCopy.Enabled = true;
            CompItem comp = ApiHelper.RestApiAccess.GetCompItemByID(compId);
            hidID.Value = compId.ToString();
            SetCompItemView(comp);
            if(comp != null)
                hidCompItemStatus.Value = comp.Active.ToString();
        }

        #endregion display

        #region validation

        private bool IsValidComp(TextBox textBox, string msg)
        {
            decimal value;
            if (!decimal.TryParse(textBox.Text.Trim(), out value))
            {
                lblMessage.Text = "Value in " + msg + " is Invalid";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                textBox.AddCssClass("error-box");
                return true;
            }

            if (value < 0)
            {
                lblMessage.Text = "Value in " + msg + " should be greater than or equal to 0";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                textBox.AddCssClass("error-box");
                return true;
            }
            textBox.RemoveCssClass("error-box");
            return false;
        }

        private bool IsValidInternalComp(TextBox textBox, string msg)
        {
            decimal value;
            if (!decimal.TryParse(textBox.Text.Trim(), out value))
            {
                lblMessage.Text = "Value in " + msg + " is Invalid";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                textBox.AddCssClass("error-box");
                return true;
            }

            if (value <= 0)
            {
                lblMessage.Text = "Value in " + msg + " should be greater than 0";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                textBox.AddCssClass("error-box");
                return true;
            }
            textBox.RemoveCssClass("error-box");
            return false;
        }

        private bool IsRequiredSelect(DropDownList dd, string Msg)
        {
            if (Convert.ToInt64(dd.SelectedValue) <= 0)
            {
                lblMessage.Text = Msg + " is required";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                dd.AddCssClass("error-box");
                return true;
            }
            dd.RemoveCssClass("error-box");
            return false;
        }

        private bool IsRequiredField(TextBox tb, string Msg)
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

        private bool ValidUC_X_CompItem()
        {
            ClearValidations(new List<TextBox> { txtCompItem, txtCompDesc, txtCompValue, txtInternalCompVal });
            ddlCompOutlet.RemoveCssClass("error-box");
            bool.TryParse(hidCompItemStatus.Value, out bool active);
            if (!objGroupPermission.DELETEMANAGECOMPITEMS && !chkActive.Checked && active)
            {
                lblMessage.Text = Localize("UnauthorizedDelete");
                lblMessage.ForeColor = System.Drawing.Color.Red;
                return false;
            }
            if (IsRequiredField(txtCompItem, "Comp Item")) return false;
            if (IsRequiredSelect(ddlCompOutlet, "Comp Outlet")) return false;
            if (IsRequiredField(txtCompValue, "Customer Comp Value")) return false;
            if (IsRequiredField(txtInternalCompVal, "Internal Comp Value")) return false;
            if (string.IsNullOrEmpty(hdnSelectedBucket.Value))
            {
                lblMessage.Text = "Bucket View is required";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                return false;
            }
            if (IsValidComp(txtCompValue, "Customer Comp Value")) return false;
            if (IsValidInternalComp(txtInternalCompVal, "Internal Comp Value")) return false;
            return true;
        }

        #endregion validation

        #region filter

        private enum ActiveFilter
        { Active, Inactive, All }


        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            hidActiveFilter.Value = ddlStatus.SelectedValue.ToString();
            SearchCompItems();
        }

        #endregion filter

        protected void btnSave_Click(object sender, EventArgs e)
        {
            string errorTitle = string.Empty;
            try
            {
                if (ValidUC_X_CompItem())
                {
                    CompItem compItem = GetCompEntity();
                    if (compItem != null)
                    {
                        long newCompId = Convert.ToInt64(hidID.Value);
                        compItem.ID = Convert.ToInt64(hidID.Value);
                        compItem.UserId = SessionUserId;
                        if (newCompId <= 0)
                        {
                            errorTitle = "Create_CompItem";
                            newCompId = ApiHelper.RestApiAccess.CreateCompItem(compItem);
                        }
                        else
                        {
                            errorTitle = "Update_CompItem";
                            ApiHelper.RestApiAccess.UpdateCompItem(compItem);
                            newCompId = compItem.ID;
                        }
                        ResetUC_X_CompItem();
                        lstMain.ClearSelection();
                        lblMessage.Text = "Comp Item Saved";
                        lblMessage.ForeColor = System.Drawing.Color.Green;
                        ddlStatus.SelectedValue = "All";
                        hidActiveFilter.Value = ActiveFilter.All.ToString();
                        SearchCompItems();
                        lstMain.SelectedValue = newCompId.ToString();
                        lstMain_SelectedIndexChanged(null, null);
                    }
                    else
                    {
                        lblMessage.Text = "Error, see log for more details";
                        lblMessage.ForeColor = System.Drawing.Color.Red;
                        ErrorLoggerDAL.ErrorLog("btnSave_Click", "ManageCompItem", "Unable to get entity");
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error, see log for more details";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                ErrorLoggerDAL.ErrorLog(errorTitle, "ManageCompItem", ex.Message);
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            if (!isCompItemChangedValues())
            {
                Comp_Action = "Cancel";
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowWarningModal();", true);
            }
            else
            {
                lstMain.ClearSelection();
                ResetUC_X_CompItem();
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            lstMain.SelectedIndex = -1;
            ResetUC_X_CompItem();
            hidID.Value = "-1";
            chkActive.Checked = true;
            if (objGroupPermission.UPDATEMANAGECOMP && objGroupPermission.UPDATEMANAGECOMPITEMS)
                btnSave.Visible = true;
            else
            {
                lblMessage.Text = "You don't have permission to add new record.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
            }
            BindDDL();
        }

        protected void btnOutlets_Click(object sender, EventArgs e)
        {
            if (!isCompItemChangedValues())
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
            if (!isCompItemChangedValues())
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
            if (!isCompItemChangedValues())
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
            if (!isCompItemChangedValues())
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
            if (!isCompItemChangedValues())
            {
                Comp_Action = "PosMap";
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowWarningModal();", true);
            }
            else
            {
                var querystringMenuId = HttpContext.Current?.Request?.QueryString?["Child"];
                Response.Redirect($"{GlobalConstants.PAYMENT_MAPPING_PAGE_NAME}?Child={querystringMenuId ?? string.Empty}");
            }
        }

        protected void btnCopy_Click(object sender, EventArgs e)
        {
            try
            {
                if (objGroupPermission.UPDATEMANAGECOMP && objGroupPermission.UPDATEMANAGECOMPITEMS)
                {
                    CompItem comp = GetCompEntity();
                    comp.ID = -1;
                    comp.Name += "_copy";
                    lstMain.ClearSelection();
                    ResetUC_X_CompItem();
                    BindDDL();
                    SetCompItemView(comp);
                    btnSave.Enabled = true;
                    btnSave.Visible = true;
                }
                else
                {
                    lblMessage.Text = "You don't have permission to copy.";
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnCopy_Click", "ManageCompItem", ex.Message);
            }
        }

        private void BindBucketList()
        {
            try
            {
                List<BucketViewInfo> list = new List<BucketViewInfo>();
                var response = ActiveCompBucketViews.Get(SessionUserId);
                response.ForEach(item => { list.Add(item.Item1); });
                list = list.OrderBy(x => x.DisplayName).ToList();
                if (list != null)
                {
                    ddlBucket.DataSource = list;
                    ddlBucket.DataTextField = "DisplayName";
                    ddlBucket.DataValueField = "Id";
                    ddlBucket.DataBind();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindBucketList", "ManageCompItem", ex.Message);
            }
        }

        private void ClearValidations(List<TextBox> tb_list)
        {
            tb_list.ForEach(tb =>
            {
                tb.RemoveCssClass("error-box");
            });
        }

        private CompItem GetCompEntity()
        {
            try
            {
                CompItem comp = new CompItem();
                comp.Active = chkActive.Checked;
                comp.Name = txtCompItem.Text;
                comp.Description = txtCompDesc.Text;
                comp.CustomerValue = decimal.Parse(txtCompValue.Text);
                comp.InternalValue = decimal.Parse(txtInternalCompVal.Text);
                comp.OutletID = Convert.ToInt64(ddlCompOutlet.SelectedValue);
                var bucketList = hdnSelectedBucket.Value.Split(',').ToList();
                List<BucketViews> bucketViews = new List<BucketViews>();
                bucketList.ForEach(item =>
                {
                    if (!string.IsNullOrEmpty(item))
                    {
                        BucketViews bucketview = new BucketViews();
                        bucketview.BucketViewID = Convert.ToInt32(item);
                        bucketViews.Add(bucketview);
                    }
                });
                comp.BucketViews = bucketViews;
                return comp;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetCompEntity", "ManageCompItem", ex.Message);
                return null;
            }
        }

        private void SetCompItemView(CompItem comp)
        {
            txtInternalCompVal.Text = comp.InternalValue.ToString();
            txtCompItem.Text = comp.Name;
            txtCompDesc.Text = comp.Description;
            string selectedBucketViewsId = string.Empty;
            if (ddlCompOutlet.Items.FindByValue(comp.OutletID.ToString()) != null)
            {
                ddlCompOutlet.SelectedValue = comp.OutletID.ToString();
            }
            else
            {
                Outlet outlet = BucketApiHandler.ApiAccess.GetOutletByID(comp.OutletID);
                if (outlet != null)
                {
                    BindDDL(outlet);
                    if (ddlCompOutlet.Items.FindByValue(comp.OutletID.ToString()) != null)
                    {
                        ddlCompOutlet.SelectedValue = comp.OutletID.ToString();
                    }
                }
            }
            txtCompValue.Text = comp.CustomerValue.ToString();
            chkActive.Checked = comp.Active;
            comp.BucketViews.ToList().ForEach(item =>
            {
                selectedBucketViewsId += $"{item.BucketViewID},";
            });
            hdnSelectedBucket.Value = selectedBucketViewsId;
            lblCompValueCurrency.Text = lblInternalCompValCurrency.Text = BucketCurrency(selectedBucketViewsId);
        }

        protected void btnCancel_Yes_Click(object sender, EventArgs e)
        {
            var querystringMenuId = HttpContext.Current?.Request?.QueryString?["Child"];
            switch (Comp_Action)
            {
                case "Cancel":
                    Response.Redirect($"ManageCompItem.aspx?Child={querystringMenuId ?? string.Empty}");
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

        protected void btnCancel_No_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "HideWarningModal();", true);
        }

        private bool isCompItemChangedValues()
        {
            bool isChanged = false;
            if (lstMain.SelectedIndex >= 0)
            {
                //Display_CompItem(Convert.ToInt64(lstMain.SelectedValue));
                CompItem comp = ApiHelper.RestApiAccess.GetCompItemByID(Convert.ToInt64(lstMain.SelectedValue));
                //Outlet outlet = BucketApiHandler.ApiAccess.GetOutletByID(comp.OutletID);

                isChanged = txtCompItem.Text == comp.Name &&
                    txtCompDesc.Text == comp.Description &&
                    chkActive.Checked == comp.Active &&
                    txtCompValue.Text == comp.CustomerValue.ToString() &&
                    txtInternalCompVal.Text == comp.InternalValue.ToString() &&
                    ddlCompOutlet.SelectedValue == ((comp.OutletID <= 0) ? string.Empty : comp.OutletID.ToString());
                
                if(isChanged)
                {
                    //check for buckets
                    if (comp.BucketViews != null && comp.BucketViews.ToList().Count > 0)
                    {
                        if (ddlBucket.SelectedValue == string.Empty)
                        {
                            return false;
                        }
                        else
                        {
                            var bucketList = hdnSelectedBucket.Value.Split(',').ToList();
                            foreach (var item in bucketList)
                            {
                                if (!string.IsNullOrEmpty(item) && comp.BucketViews.ToList().FirstOrDefault(e => e.BucketViewID == int.Parse(item)) == null)
                                {
                                    return false;
                                }
                            }
                            if(bucketList != null && bucketList.Count != comp.BucketViews.ToList().Count)
                            {
                                return false;
                            }
                        }
                    }
                    if(comp.BucketViews == null && ddlBucket.SelectedValue != string.Empty)
                    {
                        return false;
                    }
                }
            }
            else
            {
                isChanged = txtCompItem.Text == string.Empty &&
                    txtCompDesc.Text == string.Empty &&
                    chkActive.Checked == true &&
                    ddlCompOutlet.SelectedIndex <= 0 &&
                    ddlBucket.SelectedIndex <= 0 &&
                    txtCompValue.Text == string.Empty &&
                    txtInternalCompVal.Text == string.Empty;
            }

            return isChanged;
        }

        private void InitialSetup()
        {
            try
            {
                // Get all active bucketviews
                if (_bucketViewCollection == null)
                {
                    _bucketViewCollection = BucketApiHandler.ApiAccess.GetAllBucketViews()?.Where(bv =>
                        bv.IsActive && (!bv.PrimaryBucketViewId.HasValue || bv.PrimaryBucketViewId == 0)).ToList();
                }

                // Get all buckets
                if (_bucketInfoCollection == null)
                {
                    _bucketInfoCollection = BucketApiHandler.ApiAccess.GetAllExtendedBuckets();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private static string BucketCurrency(string bucketViewIds)
        {
            string currency = string.Empty;
            try
            {
                var lstBucketViews = (List<BucketViewInfo>)HttpContext.Current.Session["BucketsViews"];
                var lstBuckets = (List<BucketInfo>)HttpContext.Current.Session["BucketInfo"];
                if (!string.IsNullOrEmpty(bucketViewIds) && lstBucketViews != null && lstBuckets != null)
                {
                    int bucketViewId = Convert.ToInt32(bucketViewIds.Split(',').ToList().FirstOrDefault() ?? "0");
                    if (bucketViewId > 0)
                    {
                        var primaryBucketId = (from bucketView in lstBucketViews
                                               where bucketView.Id.Equals(bucketViewId)
                                               from bucket in bucketView.BucketInfo
                                               where bucket.IsPrimaryBucket
                                               select bucket.Id)?.FirstOrDefault();
                        var bucketInfo = lstBuckets.FirstOrDefault(bucket => bucket.ID.Equals(primaryBucketId));
                        if (bucketInfo != null)
                        {
                            currency = bucketInfo.CurrencySymbol ?? bucketInfo.ConversionCurrencySymbol ?? string.Empty;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(GetCurrentMethod().Name, "ManageCompItem.aspx.cs", ex.ToString());
            }
            return currency;
        }        

        [WebMethod]
        public static string GetBucketCurrency(string key)
        {
            return BucketCurrency(key);
        }
    }
}

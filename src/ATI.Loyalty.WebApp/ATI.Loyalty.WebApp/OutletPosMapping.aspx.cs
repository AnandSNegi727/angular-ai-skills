using Ati.Buckets.Models.BO.BucketStore;
using Ati.Buckets.Models.BO.BucketView;
using Ati.Buckets.Models.BO.Outlet;
using BUSINESS.Utility;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.WebApp.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Ati.Oasis.Loyalty.WebApp
{
    public partial class OutletPosMapping : BasePage
    {
        #region Constants

        private const string OutletPosMappingPermission = "VIEWEDITPAYMENTMAPPING";
        private const string OutletPosMappingKey = "OutletPosMapping";
        private const string PaymentMapping = "OutletPosMapping.aspx";
        private const string AddKey = "Add";
        private const string UpdateKey = "Update";
        private const string InvalidPaymentIdentifierKey = "InvalidPaymentIdentifierMessage";
        private const string InvalidBucketKey = "InvalidBucketMessage";
        private const string InvalidOutletKey = "InvalidOutletId";
        private const string AddUpdateSuccessKey = "AddUpdateSuccessMessage";
        private const string AddUpdateErrorKey = "AddUpdateErrorMessage";
        private const string DeleteErrorKey = "DeleteErrorMessage";
        private const string DeleteSuccessKey = "DeleteSuccessMessage";
        private const string SelectOptionKey = "NoneSelected";
        private const string UnknownErrorKey = "UnknownErrorMessage";
        private const string InvalidRatioKey = "InvalidRatio";

        #endregion Constants

        #region Enum

        private enum ActiveFilter
        { Active, Inactive, All }

        #endregion Enum

        #region Properties

        private int SessionUserId => Convert.ToInt32(Session["LoginUserId"]);
        private List<BucketViewInfo> BucketViewCollection
        {
            get => (List<BucketViewInfo>)ViewState["BucketsViews"];
            set => ViewState["BucketsViews"] = value;
        }

        private List<PaymentMethod> PaymentMethodCollection
        {
            get => (List<PaymentMethod>)ViewState["PaymentMethodCollection"];
            set => ViewState["PaymentMethodCollection"] = value;
        }

        private List<PaymentMethod> OutletPaymentMethodCollection
        {
            get => (List<PaymentMethod>)ViewState["OutletPaymentMethodCollection"];
            set => ViewState["OutletPaymentMethodCollection"] = value;
        }

        #endregion Properties

        #region Variable Declaration

        private SessionInfo _sessionInfo;
        private GroupPermissionInfo _groupPermission;

        #endregion Variable Declaration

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

        #region Protected Methods

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (this.ValidatePageOnInitialization(OutletPosMappingPermission, "Payment Identifier-Bucket Mapping", ref _sessionInfo, ref _groupPermission, CommonPopup) && !IsPostBack)
                {
                    hidFilter.Value = ActiveFilter.Active.ToString();
                    InitialSetUp();

                    SetPagePermissions();
                    SetMessage(false, false);
                    SetToolTip();
                }
                }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        protected void lstOutlets_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                BucketViewCollection = BucketViewCollection?.OrderBy(x => x.DisplayName).ToList();
                if (BucketViewCollection != null)
                {
                    ddlBucketViews.Items.Clear();
                    ddlBucketViews.DataSource = BucketViewCollection;
                    ddlBucketViews.DataTextField = "DisplayName";
                    ddlBucketViews.DataValueField = "Id";
                    ddlBucketViews.DataBind();

                    ddlBucketViews.Items.Clear();
                    ddlBucketViews.DataSource = BucketViewCollection;
                    ddlBucketViews.DataTextField = "DisplayName";
                    ddlBucketViews.DataValueField = "Id";
                    ddlBucketViews.DataBind();
                }

                if (PaymentMethodCollection != null)
                {
                    var paymentMethods = from paymentMethod in PaymentMethodCollection
                                         select new
                                         {
                                             PaymentMethodId = paymentMethod.PaymentMethodID,
                                             DisplayName = $"{paymentMethod.MethodID}-{paymentMethod.ClientName}",
                                             Ratio = paymentMethod.Ratio
                                         };
                    ddlPaymentIdentifier.Items.Clear();
                    ddlPaymentIdentifier.DataSource = paymentMethods;
                    ddlPaymentIdentifier.DataTextField = "DisplayName";
                    ddlPaymentIdentifier.DataValueField = "PaymentMethodId";
                    ddlPaymentIdentifier.DataBind();
                    ddlPaymentIdentifier.Items.Insert(0, new ListItem(Globalize(SelectOptionKey), "0"));


                }

                long.TryParse(lstOutlets.SelectedValue, out long outletId);
                if (outletId > 0)
                {
                    OutletPaymentMethodCollection = BucketApiHandler.ApiAccess.GetPaymentMethodsByOutletId(outletId);
                }

                if (OutletPaymentMethodCollection != null)
                {
                    var paymentMethods = from paymentMethod in OutletPaymentMethodCollection
                                         select new
                                         {
                                             PaymentMethodId = paymentMethod.PaymentMethodID,
                                             DisplayName = $"{paymentMethod.MethodID}-{paymentMethod.ClientName}",
                                             BucketView = paymentMethod.BucketViewDisplayName,
                                             Ratio = paymentMethod.Ratio
                                         };

                    gvOutletPosMapping.DataSource = paymentMethods;
                    gvOutletPosMapping.DataBind();
                    return;
                }

                gvOutletPosMapping.DataSource = null;
                gvOutletPosMapping.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                lblOutletPosMappingErrorMessage.Text = Localize(UnknownErrorKey);
                SetMessage(true, false);
                gvOutletPosMapping.DataSource = null;
                gvOutletPosMapping.DataBind();
            }
            finally
            {
                upPaymentMapping.Update();
            }
        }

        protected void ddlPaymentIdentifier_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {

                long.TryParse(ddlPaymentIdentifier.SelectedValue, out long paymentMethodId);
                var paymentMetd = PaymentMethodCollection.FirstOrDefault(l => l.PaymentMethodID == paymentMethodId);
                txtRatio.Text = paymentMetd.Ratio.ToString();
                if (OutletPaymentMethodCollection.Any(x => x.PaymentMethodID == paymentMethodId))
                {
                    btnAddPaymentMapping.Text = Globalize(UpdateKey);
                    btnDeletePaymentMapping.Visible = true;
                    var paymentMethd = OutletPaymentMethodCollection.FirstOrDefault(l => l.PaymentMethodID == paymentMethodId);
                    txtRatio.Text = paymentMethd.Ratio.ToString();
                    return;
                }

                btnAddPaymentMapping.Text = Globalize(AddKey);
                btnDeletePaymentMapping.Visible = false;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                lblOutletPosMappingErrorMessage.Text = Localize(UnknownErrorKey);
                SetMessage(true, false);
            }
        }

        protected void btnOutlets_Click(object sender, EventArgs e)
        {
            if (!IsOutletMapingUnChanged())
            {
                Comp_Action = "Outlets";
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowWarningModal();", true);
            }
            else
            {
                var querystringMenuId = HttpContext.Current?.Request?.QueryString?["Child"];
                Response.Redirect($"{GlobalConstants.MANAGE_OUTLET_PAGE_NAME}?Child={querystringMenuId ?? string.Empty}");
            }
        }

        protected void btnOutletTypes_Click(object sender, EventArgs e)
        {
            if (!IsOutletMapingUnChanged())
            {
                Comp_Action = "OutletTypes";
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowWarningModal();", true);
            }
            else
            {
                var querystringMenuId = HttpContext.Current?.Request?.QueryString?["Child"];
                Response.Redirect($"{GlobalConstants.MANAGE_OUTLET_TYPE_PAGE_NAME}?Child={querystringMenuId ?? string.Empty}");
            }
        }

        protected void btnCompItems_Click(object sender, EventArgs e)
        {
            if (!IsOutletMapingUnChanged())
            {
                Comp_Action = "CompItems";
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowWarningModal();", true);
            }
            else
            {
                var querystringMenuId = HttpContext.Current?.Request?.QueryString?["Child"];
                Response.Redirect($"{GlobalConstants.MANAGE_COMP_ITEM_PAGE_NAME}?Child={querystringMenuId ?? string.Empty}");
            }
        }

        protected void btnTerminalGroupMapping_Click(object sender, EventArgs e)
        {
            if (!IsOutletMapingUnChanged())
            {
                Comp_Action = "TerminalGroupMapping";
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowWarningModal();", true);
            }
            else
            {
                var querystringMenuId = HttpContext.Current?.Request?.QueryString?["Child"];
                Response.Redirect($"{GlobalConstants.REVENUE_CENTER_MAPPING_PAGE_NAME}?Child={querystringMenuId ?? string.Empty}");
            }
        }

        protected void btnPosMapping_Click(object sender, EventArgs e)
        {
            if (!IsOutletMapingUnChanged())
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

        protected void ucMessage_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
        }

        protected void btnDeletePaymentMapping_Click(object sender, EventArgs e)
        {
            long.TryParse(lstOutlets.SelectedValue, out long outletId);
            long.TryParse(ddlPaymentIdentifier.SelectedValue, out long paymentMethodId);

            try
            {
                if (outletId == 0)
                {
                    lblOutletPosMappingErrorMessage.Text = Localize(InvalidOutletKey);
                    SetMessage(true, false);
                    return;
                }

                if (paymentMethodId == 0)
                {
                    lblOutletPosMappingErrorMessage.Text = Localize(InvalidPaymentIdentifierKey);
                    SetMessage(true, false);
                    return;
                }

                //API call to Add/Update the Mappings
                var outletPaymentMethod = new OutletPaymentMethod() { ID = outletId, UserId = SessionUserId, PaymentInfo = new List<PaymentMethod>() { new PaymentMethod() { PaymentMethodID = paymentMethodId, Active = false } } };
                long output = BucketApiHandler.ApiAccess.UpdatePaymentMethod(outletPaymentMethod);
                if (output <= 0)
                {
                    lblOutletPosMappingSuccessMessage.Text = Localize(DeleteErrorKey);
                    SetMessage(false, true);
                    return;
                }
                lblOutletPosMappingSuccessMessage.Text = Localize(DeleteSuccessKey);
                lstOutlets_SelectedIndexChanged(null, null);
                ddlBucketViews.ClearSelection();
                ddlPaymentIdentifier.SelectedValue = "0";
                txtRatio.Text = string.Empty;
                SetMessage(false, true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                lblOutletPosMappingErrorMessage.Text = Localize(DeleteErrorKey);
                SetMessage(true, false);
            }
        }

        protected void btnAddPaymentMapping_Click(object sender, EventArgs e)
        {
            long output = 0;
            long.TryParse(lstOutlets.SelectedValue, out long outletId);
            long.TryParse(ddlPaymentIdentifier.SelectedValue, out long paymentMethodId);
            int.TryParse(ddlBucketViews.SelectedValue, out int bucketId);
            decimal.TryParse(txtRatio.Text, out decimal ratio);

            try
            {
                if (outletId == 0)
                {
                    lblOutletPosMappingErrorMessage.Text = Localize(InvalidOutletKey);
                    SetMessage(true, false);
                    return;
                }
                if (paymentMethodId == 0)
                {
                    lblOutletPosMappingErrorMessage.Text = Localize(InvalidPaymentIdentifierKey);
                    SetMessage(true, false);
                    return;
                }
                if (bucketId == 0)
                {
                    lblOutletPosMappingErrorMessage.Text = Localize(InvalidBucketKey);
                    SetMessage(true, false);
                    return;
                }
                if (ratio == 0)
                {
                    lblOutletPosMappingErrorMessage.Text = Localize(InvalidRatioKey);
                    SetMessage(true, false);
                    return;
                }

                //API call to Add/Update the Mappings
                OutletPaymentMethod outletPaymentMethod = new OutletPaymentMethod() { ID = outletId, UserId = SessionUserId, PaymentInfo = new List<PaymentMethod>() { new PaymentMethod() { PaymentMethodID = paymentMethodId, BucketViewID = bucketId, Active = true, Ratio = ratio } } };
                if (OutletPaymentMethodCollection.Any(x => x.PaymentMethodID == paymentMethodId))
                {
                    output = BucketApiHandler.ApiAccess.UpdatePaymentMethod(outletPaymentMethod);
                }
                else
                {
                    output = BucketApiHandler.ApiAccess.AddPaymentMethod(outletPaymentMethod);
                }
                if (output <= 0)
                {
                    lblOutletPosMappingSuccessMessage.Text = Localize(AddUpdateErrorKey);
                    SetMessage(true, false);
                    return;
                }
                lstOutlets_SelectedIndexChanged(null, null);
                lblOutletPosMappingSuccessMessage.Text = Localize(AddUpdateSuccessKey);
                ddlBucketViews.ClearSelection();
                ddlPaymentIdentifier.SelectedValue = "0";
                txtRatio.Text = string.Empty;
                SetMessage(false, true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                lblOutletPosMappingErrorMessage.Text = Localize(AddUpdateErrorKey);
                SetMessage(true, false);
            }
        }

        protected void btnCancelPage_Click(object sender, EventArgs e)
        {
            if (!IsOutletMapingUnChanged())
            {
                Comp_Action = "Cancel";
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowWarningModal();", true);
            }
            else
            {
                Response.Redirect(PaymentMapping);
            }
        }

        #endregion Protected Methods

        #region Private Methods

        private void SetMessage(bool error, bool success)
        {
            errormessage.Visible = error;
            successmessage.Visible = success;
        }

        private void SearchOutlets()
        {
            try
            {
                List<Outlet> list = null;
                list = BucketApiHandler.ApiAccess.GetOutlets().ToList();
                if (!string.IsNullOrEmpty(txtSearchOutlets.Text))
                    list = list?.FindAll(x => x.Name.ToLower().Contains(txtSearchOutlets.Text.ToLower()));
                switch ((ActiveFilter)Enum.Parse(typeof(ActiveFilter), ddlStatus.SelectedItem.Text))
                {
                    case ActiveFilter.Active:
                        list = list?.FindAll(x => x.Active);
                        break;

                    case ActiveFilter.Inactive:
                        list = list?.FindAll(x => !x.Active);
                        break;

                    case ActiveFilter.All:
                        break;
                }
                list = list?.OrderBy(x => x.Name).ToList();
                lstOutlets.DataSource = list;
                lstOutlets.DataTextField = "Name";
                lstOutlets.DataValueField = "ID";
                lstOutlets.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                lblOutletPosMappingErrorMessage.Text = Localize(UnknownErrorKey);
                SetMessage(true, false);
            }
        }

        private void InitialSetUp()
        {
            try
            {
                if (BucketViewCollection == null)
                {
                    BucketViewCollection = GetBucketViews();
                }

                if (PaymentMethodCollection == null)
                {
                    PaymentMethodCollection = BucketApiHandler.ApiAccess.GetPaymentMethods().ToList();
                }

                SearchOutlets();

                ddlBucketViews.Items.Clear();
                ddlBucketViews.DataSource = null;
                ddlBucketViews.DataBind();

                ddlBucketViews.Items.Clear();
                ddlBucketViews.DataSource = null;
                ddlBucketViews.DataBind();

                ddlPaymentIdentifier.Items.Clear();
                ddlPaymentIdentifier.Items.Insert(0, new ListItem(Globalize(SelectOptionKey), "0"));
                ddlPaymentIdentifier.DataSource = null;
                ddlPaymentIdentifier.DataBind();

                gvOutletPosMapping.DataSource = null;
                gvOutletPosMapping.DataBind();

                txtRatio.Text = string.Empty;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                lblOutletPosMappingErrorMessage.Text = Localize(UnknownErrorKey);
                SetMessage(true, false);
            }
            finally
            {
                upPaymentMapping.Update();
            }
        }

        private List<BucketViewInfo> GetBucketViews()
        {
            try
            {
                List<BucketViewBucketInfo> consolidatedBuckets = new List<BucketViewBucketInfo>();
                List<BucketInfo> bucketsList = BucketApiHandler.ApiAccess.GetAllExtendedBuckets().FindAll(x => x.IsActive && !x.IsTierPoints && !x.IsFreeplay && !x.IsPointInTime && (x.RedeemEndDateTime == null || x.RedeemEndDateTime > DateTime.Now));
                List<BucketViewInfo> extendedBucketViewList = BucketApiHandler.ApiAccess.GetAllBucketViews().FindAll(x => x.IsActive == true);
                List<BucketViewInfo> consolidatedBucketViews = extendedBucketViewList.Where(x => x.IsConsolidatedBucketView == true).ToList();

                if (consolidatedBucketViews != null)
                {
                    consolidatedBucketViews.ForEach(item =>
                    {
                        consolidatedBuckets.AddRange(item.BucketInfo);
                    });
                }

                List<BucketViewInfo> list = new List<BucketViewInfo>();
                extendedBucketViewList.ForEach(item =>
                {
                    if (item.IsConsolidatedBucketView)
                    {
                        bool next = true;
                        List<BucketViewBucketInfo> internalbuckets = new List<BucketViewBucketInfo>();
                        internalbuckets = item.BucketInfo.ToList();
                        internalbuckets.ForEach(bucket =>
                        {
                            if (next && bucketsList.Exists(x => x.Name == bucket.Name))
                            {
                                list.Add(item);
                                next = false;
                            }
                        });
                    }
                    else if (!consolidatedBuckets.Exists(x => x.Name == item.Name) && bucketsList.Exists(x => x.Name == item.Name))
                    {
                        list.Add(item);
                    }
                    else if (!consolidatedBuckets.Exists(x => x.Name == item.Name) && !bucketsList.Exists(x => x.Name == item.Name))
                    {
                        List<BucketViewBucketInfo> internalbuckets = new List<BucketViewBucketInfo>();
                        internalbuckets = item.BucketInfo.ToList();
                        internalbuckets.ForEach(bucket =>
                        {
                            bool next = true;
                            if (next && bucketsList.Exists(x => x.Name == bucket.Name))
                            {
                                list.Add(item);
                                next = false;
                            }
                        });
                    }

                });
                return list;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                return null;
            }
        }

        private void SetPagePermissions()
        {
            btnOutletTypes.Enabled = _groupPermission.VIEWMANAGEOUTLETTYPES;
            btnOutlets.Enabled = _groupPermission.VIEWMANAGEOUTLET;
            btnCompItems.Enabled = _groupPermission.VIEWMANAGECOMPITEMS;
            btnTerminalGroupMapping.Enabled = _groupPermission.REVENUECENTERGROUPMAPVIEW;
            btnPosMapping.Enabled = _groupPermission.VIEWEDITPAYMENTMAPPING;

            if (!_groupPermission.VIEWEDITPAYMENTMAPPING)
            {
                Response.Redirect(GlobalConstants.MANAGE_COMP_ITEM_PAGE_NAME, false);
            }
        }

        private void SetToolTip()
        {
            foreach (ListItem li in lstOutlets.Items)
            {
                li.Attributes.Add("title", li.Text);
            }
        }
        #endregion Private Methods

        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            SearchOutlets();
        }

        protected void btnDialogOK_Click(object sender, EventArgs e)
        {
            var querystringMenuId = HttpContext.Current?.Request?.QueryString?["Child"];
            switch (Comp_Action)
            {
                case "Cancel":
                    Response.Redirect($"OutletPosMapping.aspx?Child={querystringMenuId ?? string.Empty}");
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

        private bool IsOutletMapingUnChanged()
        {
            bool isChanged = false;
            isChanged = ddlBucketViews.SelectedIndex <= 0 &&
                ddlPaymentIdentifier.SelectedIndex <= 0 &&
                txtRatio.Text == string.Empty;
           
            return isChanged;
        }
    }
}
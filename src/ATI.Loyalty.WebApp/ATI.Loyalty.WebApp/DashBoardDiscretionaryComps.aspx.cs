using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlTypes;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using Ati.Buckets.Models.BO;
using Ati.Buckets.Models.BO.BucketStore;
using Ati.Buckets.Models.BO.Comp;
using Ati.Buckets.Models.BO.Outlet;
using Ati.Buckets.Models.Enums;
using Ati.Buckets.Models.SearchOptions;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Common.Business.Manager.Class;
using ATI.Loyalty.Common.Business.Manager.Interface;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Enum;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.WebApp.App_Constants;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utils;
using BUSINESS.DAL;
using BUSINESS.Enums;
using BUSINESS.Manager;
using BUSINESS.Utility;
using BUSINESS.Utitlity;
using Entity;
using Newtonsoft.Json;
using static ATI.Loyalty.Common.Shared.CoreCommonEnums;
using EbBucketInfo = Ati.Buckets.Models.BO.BucketStore.BucketInfo;
using EbBucketViewInfo = Ati.Buckets.Models.BO.BucketView.BucketViewInfo;
using OutletStatusEnum = ATI.Loyalty.Common.Shared.BucketApiEnums.OutletStatus;
using TransactionType = Entity.Enums.TransactionType;

namespace ATI.Loyalty.WebApp
{
    public partial class DashBoardDiscretionaryComps : BasePage
    {
        #region Private Constants
        private const string Date_Format = "MM/dd/yyyy";
        private const string Deceased = "Deceased";
        #endregion
        private const string Dap = "DAP";
        private const string MergePlayer = "MergePlayer";
        enum RowIndex { No = 0, TransactionID = 1, TransactionDate = 2, Bucket = 3, Property = 4, Outlet = 5, User = 6, TransactionType = 7, Status = 8, CompValue = 9, CompAmount = 10, DataPrecision = 11, CurrencySymbol = 12, InterfaceName = 13, Action = 14 }

        private GroupPermissionInfo _objGroupPermission;
        private SessionInfo _objSessionInfoPage = null;
        IExclusionManager _exclusionManager;

        private Rewards.Data.UC_X_OverrideType _overrideType
        {
            get
            {
                return (ViewState["overrideType"] != null) ? (Rewards.Data.UC_X_OverrideType)ViewState["overrideType"] : null;
            }
            set
            {
                ViewState["overrideType"] = value;
            }
        }


        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="DashBoardComps"/> is deceased.
        /// </summary>
        /// <value>
        ///   <c>true</c> if deceased; otherwise, <c>false</c>.
        /// </value>
        private bool _Deceased
        {
            get
            {
                if (Session[Deceased] != null)
                {
                    return (bool)Session[Deceased];
                }
                else
                {
                    PlayerManager objPlayerManager = new PlayerManager();
                    _Deceased = objPlayerManager.PlayerDeceased(PlayerId);
                    return _Deceased;
                }
            }
            set
            {
                Session[Deceased] = value;
            }
        }

        /// <summary>
        /// Gets a value indicating whether this <see cref="DashBoardComps"/> is merge.
        /// </summary>
        /// <value>
        ///   <c>true</c> if merge; otherwise, <c>false</c>.
        /// </value>
        public bool Merge
        {
            get
            {
                if (Session[MergePlayer] == null) return false;
                return (bool)Session[MergePlayer];
            }
        }

        private long PlayerId
        {
            get
            {
                return Convert.ToInt64(Session["PlayerId"]);
            }
        }


        /// <summary>
        /// Gets a value indicating whether this <see cref="DashBoardComps"/> is archived.
        /// </summary>
        /// <value>
        ///   <c>true</c> if archived; otherwise, <c>false</c>.
        /// </value>
        private bool Archived
        {
            get
            {
                if (Session["Archived"] != null)
                {
                    return (bool)Session["Archived"];
                }
                else
                {
                    PlayerArchivalStatusDAL objPlayerArchivalStatus = new PlayerArchivalStatusDAL(new LoggingManagerWrapper());
                    DataTable dtPlayerArchivalStatus = objPlayerArchivalStatus.FetchPlayerArchivalStatus(PlayerId);
                    if ((dtPlayerArchivalStatus?.Rows?.Count ?? 0) > 0)
                    {
                        Archived = String.IsNullOrEmpty(dtPlayerArchivalStatus.Rows[0]["Archived"].ToString()) ? false : Convert.ToBoolean(dtPlayerArchivalStatus.Rows[0]["Archived"].ToString());
                    }
                    return Archived;
                }
            }
            set
            {
                Session["Archived"] = value;
            }
        }

        private string UniversalPlayerID
        {
            get { return Session["str_UniversalPlayerID"].ToString(); }
        }

        private long PropertyId
        {
            get
            {
                return Convert.ToInt64(Session["DefaultProp"]);
            }
        }

        private long SessionUserId
        {
            get
            {
                return Convert.ToInt64(Session["LoginUserId"]);
            }
        }

        private List<EbBucketInfo> _bucketInfoCollection => BucketApiHandler.ApiAccess.GetAllExtendedBuckets();
        private List<EbBucketViewInfo> _bucketViewCollection => BucketApiHandler.ApiAccess.GetAllBucketViews();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["GROUPPERMISSIONS"] != null)
            {
                _objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
            }
            else
            {
                Response.Redirect(GlobalConstants.LOGIN_PAGE_NAME);
            }

            if (Session[GlobalConstants.PLAYERID] == null)
            {
                Response.Redirect("Home.aspx", true);
            }
            if (this.ValidatePageOnInitialization("VIEWDISCRETIONARYCOMPTAB", "Discretionary Comps", ref _objSessionInfoPage, ref _objGroupPermission, CommonPopup))
            {
                if (!IsPostBack)
                {
                    ViewState["DComp"] = null;
                    Session["TransactionID"] = null;
                    Session["CompAmount"] = null;
                    Session["DataPrecision"] = null;
                    Session["CurrencySymbol"] = null;
                    Session["Outlet"] = null;
                    Session["Property"] = null;
                    Session["TransactionDate"] = null;
                    Session["Bucket"] = null;
                    Session["BucketViewId"] = null;
                    Session["InterfaceName"] = null;
                    Session["CompValue"] = null;
                    Session[Dap] = null;
                    hdnCurrency.Value = string.Empty;
                    BindBucketView();
                    BindMasterData();
                    BindDCompDataGrid();
                }

            }
            if (ViewState["DComp"] != null)
            {
                BindDCompGrid((List<PlayerCompTransaction>)ViewState["DComp"]);
            }
            else
            {
                BindDCompGrid(new List<PlayerCompTransaction>());
            }
        }
        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }
        protected void DCompGridView_OnRowDataBound(object sender, GridViewRowEventArgs e)
        {

            if (e.Row.RowType == DataControlRowType.Header)
            {
                e.Row.Cells[(int)RowIndex.TransactionID].Visible = false;
                e.Row.Cells[(int)RowIndex.DataPrecision].Visible = false;
                e.Row.Cells[(int)RowIndex.CurrencySymbol].Visible = false;
                e.Row.Cells[(int)RowIndex.InterfaceName].Visible = false;                
                e.Row.Cells[(int)RowIndex.Action].Visible = true;

                e.Row.Cells[(int)RowIndex.TransactionDate].Width = Unit.Percentage(15);
                e.Row.Cells[(int)RowIndex.Bucket].Width = Unit.Percentage(15);
                e.Row.Cells[(int)RowIndex.Property].Width = Unit.Percentage(15);
                e.Row.Cells[(int)RowIndex.Outlet].Width = Unit.Percentage(10);
                e.Row.Cells[(int)RowIndex.User].Width = Unit.Percentage(10);
                e.Row.Cells[(int)RowIndex.TransactionType].Width = Unit.Percentage(10);
                e.Row.Cells[(int)RowIndex.Status].Width = Unit.Percentage(10);
                e.Row.Cells[(int)RowIndex.CompValue].Width = Unit.Percentage(15);
                e.Row.Cells[(int)RowIndex.CompAmount].Width = Unit.Percentage(15);


                e.Row.Cells[(int)RowIndex.TransactionDate].Text = Localize("TRANSACTION_DATETIME");
                e.Row.Cells[(int)RowIndex.Bucket].Text = Localize("BUCKET");
                e.Row.Cells[(int)RowIndex.Property].Text = Localize("PROPERTY");
                e.Row.Cells[(int)RowIndex.Outlet].Text = Localize("OUTLET");
                e.Row.Cells[(int)RowIndex.User].Text = Localize("USER");
                e.Row.Cells[(int)RowIndex.TransactionType].Text = Localize("TransactionType");
                e.Row.Cells[(int)RowIndex.Status].Text = Localize("STATUS");
                e.Row.Cells[(int)RowIndex.CompValue].Text = Localize("COMP_VALUE_HEADER");
                e.Row.Cells[(int)RowIndex.CompAmount].Text = Localize("BUCKET_AMOUNT_HEADER");
                e.Row.Cells[(int)RowIndex.Action].Text = Localize("ACTION");
            }
            else if (e.Row.RowType == DataControlRowType.Footer)
            {
                e.Row.Cells[(int)RowIndex.TransactionID].Visible = false;
                e.Row.Cells[(int)RowIndex.DataPrecision].Visible = false;
                e.Row.Cells[(int)RowIndex.CurrencySymbol].Visible = false;
                e.Row.Cells[(int)RowIndex.InterfaceName].Visible = false;
                e.Row.Cells[(int)RowIndex.Action].Visible = false;

                e.Row.Cells[(int)RowIndex.TransactionDate].Width = Unit.Percentage(15);
                e.Row.Cells[(int)RowIndex.Bucket].Width = Unit.Percentage(15);
                e.Row.Cells[(int)RowIndex.Property].Width = Unit.Percentage(15);
                e.Row.Cells[(int)RowIndex.Outlet].Width = Unit.Percentage(10);
                e.Row.Cells[(int)RowIndex.User].Width = Unit.Percentage(10);
                e.Row.Cells[(int)RowIndex.TransactionType].Width = Unit.Percentage(10);
                e.Row.Cells[(int)RowIndex.Status].Width = Unit.Percentage(10);
                e.Row.Cells[(int)RowIndex.CompValue].Width = Unit.Percentage(15);
                e.Row.Cells[(int)RowIndex.CompAmount].Width = Unit.Percentage(15);
            }
            else if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[(int)RowIndex.TransactionID].Visible = false;
                e.Row.Cells[(int)RowIndex.DataPrecision].Visible = false;
                e.Row.Cells[(int)RowIndex.CurrencySymbol].Visible = false;
                e.Row.Cells[(int)RowIndex.InterfaceName].Visible = false;
                e.Row.Cells[(int)RowIndex.Action].Visible = true;

                e.Row.Cells[(int)RowIndex.TransactionDate].Width = Unit.Percentage(15);
                e.Row.Cells[(int)RowIndex.Bucket].Width = Unit.Percentage(15);
                e.Row.Cells[(int)RowIndex.Property].Width = Unit.Percentage(15);
                e.Row.Cells[(int)RowIndex.Outlet].Width = Unit.Percentage(10);
                e.Row.Cells[(int)RowIndex.User].Width = Unit.Percentage(10);
                e.Row.Cells[(int)RowIndex.TransactionType].Width = Unit.Percentage(10);
                e.Row.Cells[(int)RowIndex.Status].Width = Unit.Percentage(10);
                e.Row.Cells[(int)RowIndex.CompValue].Width = Unit.Percentage(15);
                e.Row.Cells[(int)RowIndex.CompAmount].Width = Unit.Percentage(15);

                e.Row.Cells[(int)RowIndex.CurrencySymbol].Text = Context.Server.HtmlDecode(e.Row.Cells[(int)RowIndex.CurrencySymbol].Text.Trim());

                e.Row.Cells[(int)RowIndex.No].ToolTip = e.Row.Cells[(int)RowIndex.No].Text;
                e.Row.Cells[(int)RowIndex.TransactionDate].ToolTip = e.Row.Cells[(int)RowIndex.TransactionDate].Text;
                e.Row.Cells[(int)RowIndex.Property].ToolTip = e.Row.Cells[(int)RowIndex.Property].Text;
                e.Row.Cells[(int)RowIndex.Outlet].ToolTip = e.Row.Cells[(int)RowIndex.Outlet].Text.Replace("&#39;", "'"); ;
                e.Row.Cells[(int)RowIndex.Bucket].ToolTip = e.Row.Cells[(int)RowIndex.Bucket].Text;
                e.Row.Cells[(int)RowIndex.Status].ToolTip = e.Row.Cells[(int)RowIndex.Status].Text;
                e.Row.Cells[(int)RowIndex.TransactionID].ToolTip = e.Row.Cells[(int)RowIndex.TransactionID].Text;
                e.Row.Cells[(int)RowIndex.CurrencySymbol].ToolTip = e.Row.Cells[(int)RowIndex.CurrencySymbol].Text.Replace("&nbsp;", "").Trim();
                e.Row.Cells[(int)RowIndex.DataPrecision].ToolTip = e.Row.Cells[(int)RowIndex.DataPrecision].Text;
                e.Row.Cells[(int)RowIndex.User].ToolTip = e.Row.Cells[(int)RowIndex.User].Text;
                e.Row.Cells[(int)RowIndex.TransactionType].ToolTip = e.Row.Cells[(int)RowIndex.TransactionType].Text;

                if (e.Row.Cells[(int)RowIndex.TransactionDate].Text.Length > 30)
                {
                    e.Row.Cells[(int)RowIndex.TransactionDate].Text = $@"{e.Row.Cells[(int)RowIndex.TransactionDate].Text.Substring(0, 28)}..";
                }
                if (e.Row.Cells[(int)RowIndex.Bucket].Text.Length > 20)
                {
                    e.Row.Cells[(int)RowIndex.Bucket].Text = $@"{e.Row.Cells[(int)RowIndex.Bucket].Text.Substring(0, 18)}..";
                }
                if (e.Row.Cells[(int)RowIndex.Property].Text.Length > 20)
                {
                    e.Row.Cells[(int)RowIndex.Property].Text = $@"{e.Row.Cells[(int)RowIndex.Property].Text.Substring(0, 18)}..";
                }
                if (e.Row.Cells[(int)RowIndex.Outlet].Text.Length > 15)
                {
                    e.Row.Cells[(int)RowIndex.Outlet].Text = $@"{e.Row.Cells[(int)RowIndex.Outlet].Text.Substring(0, 13)}..";
                }
                if (e.Row.Cells[(int)RowIndex.User].Text.Length > 12)
                {
                    e.Row.Cells[(int)RowIndex.User].Text = $@"{e.Row.Cells[(int)RowIndex.User].Text.Substring(0, 10)}..";
                }
                if (e.Row.Cells[(int)RowIndex.TransactionType].Text.Length > 15)
                {
                    e.Row.Cells[(int)RowIndex.TransactionType].Text = $@"{e.Row.Cells[(int)RowIndex.TransactionType].Text.Substring(0, 13)}..";
                }
                if (e.Row.Cells[(int)RowIndex.Status].Text.Length > 12)
                {
                    e.Row.Cells[(int)RowIndex.Status].Text = $@"{e.Row.Cells[(int)RowIndex.Status].Text.Substring(0, 10)}..";
                }
                if (e.Row.Cells[(int)RowIndex.CurrencySymbol].Text.Length > 20)
                {
                    e.Row.Cells[(int)RowIndex.CurrencySymbol].Text = $@"{e.Row.Cells[(int)RowIndex.CurrencySymbol].Text.Substring(0, 18)}..";
                }
                string compAmount = e.Row.Cells[(int)RowIndex.CompAmount].Text;                
                e.Row.Cells[(int)RowIndex.CompAmount].Text = GetFormattedAmount(null, Convert.ToDecimal(compAmount), Convert.ToInt32(e.Row.Cells[(int)RowIndex.DataPrecision].Text));
                if (Decimal.Parse(compAmount, CultureInfo.InvariantCulture) >= 0)
                {
                    e.Row.Cells[(int)RowIndex.CompAmount].Text = (e.Row.Cells[(int)RowIndex.CurrencySymbol].Text != null ? String.Format(e.Row.Cells[(int)RowIndex.CurrencySymbol].Text.Replace("&nbsp;", "").Trim(), CultureInfo.CurrentCulture) : String.Empty) + (e.Row.Cells[(int)RowIndex.CompAmount].Text.Length > 20 ? e.Row.Cells[(int)RowIndex.CompAmount].Text.Substring(0, 20) + "..." : e.Row.Cells[(int)RowIndex.CompAmount].Text);
                    e.Row.Cells[(int)RowIndex.CompAmount].ToolTip = e.Row.Cells[(int)RowIndex.CompAmount].Text;
                }
                else
                {
                    e.Row.Cells[(int)RowIndex.CompAmount].Text = "(" + (e.Row.Cells[(int)RowIndex.CurrencySymbol].Text != null ? String.Format(e.Row.Cells[(int)RowIndex.CurrencySymbol].Text.Replace("&nbsp;", "").Trim(), CultureInfo.CurrentCulture) : String.Empty) + ((Convert.ToDecimal(e.Row.Cells[(int)RowIndex.CompAmount].Text) * -1).ToString().Length > 10 ? (Convert.ToDecimal(e.Row.Cells[(int)RowIndex.CompAmount].Text) * -1).ToString().Substring(0, 10) + "..." : (Convert.ToDecimal(e.Row.Cells[(int)RowIndex.CompAmount].Text) * -1).ToString()) + ")";
                    e.Row.Cells[(int)RowIndex.CompAmount].ForeColor = Color.Red;
                    e.Row.Cells[(int)RowIndex.CompAmount].ToolTip = e.Row.Cells[(int)RowIndex.CompAmount].Text;                   
                }

                SetGridColumnCompValue(e, Convert.ToDecimal(compAmount));                

                if (e.Row.Cells[(int)RowIndex.DataPrecision].Text.Length > 10)
                {
                    e.Row.Cells[(int)RowIndex.DataPrecision].Text = $@"{e.Row.Cells[(int)RowIndex.DataPrecision].Text.Substring(0, 8)}..";
                }

                String transType = e.Row.Cells[(int)RowIndex.Status].Text.ToString();
                LinkButton linkRedeem = (e.Row.FindControl("btnPositive") as LinkButton);
                LinkButton linkVoid = (e.Row.FindControl("btnNegetive") as LinkButton);

                long transactionID = Convert.ToInt64(e.Row.Cells[(int)RowIndex.TransactionID].Text.ToString());
                object playerTransactionDetail = BucketApiHandler.ApiAccess.GetPlayerTransactionDetail((transactionID), true);

                PlayerCompTransactionDetail transactionDetail = JsonConvert.DeserializeObject<List<PlayerCompTransactionDetail>>(playerTransactionDetail.ToString())?.FirstOrDefault();

                linkRedeem.Visible = false;
                linkVoid.Visible = false;

                if (transType.Equals(TransactionInitiatorStatusEnum.Issue.ToString(), StringComparison.InvariantCultureIgnoreCase))
                {
                    if (_objGroupPermission != null)
                    {
                        if (_objGroupPermission.REDEEMCOMP && DateTimeOffset.Now > transactionDetail.IssuedDate)
                        {
                            linkRedeem.Visible = true;
                        }
                        if (_objGroupPermission.VOIDDISCRETIONARYCOMP)
                        {
                            linkVoid.Visible = true;
                        }
                    }
                }
                else if (transType.Equals(TransactionInitiatorStatusEnum.Redeem.ToString(), StringComparison.InvariantCultureIgnoreCase))
                {
                    if (_objGroupPermission != null && _objGroupPermission.VOIDDISCRETIONARYCOMP)
                    {
                        linkVoid.Visible = true;
                    }
                }
                else if (transType.Equals(TransactionInitiatorStatusEnum.Void.ToString(), StringComparison.InvariantCultureIgnoreCase))
                {
                    linkVoid.Visible = false;
                    linkRedeem.Visible = false;
                }
            }

        }        

        protected void DCompGridView_OnSelectedIndexChanged(object sender, EventArgs e)
        {
            var gridView = (GridView)sender;
            var row = gridView.SelectedRow;

            Session["TransactionID"] = null;
            Session["CompAmount"] = null;
            Session["DataPrecision"] = null;
            Session["CurrencySymbol"] = null;
            Session["Outlet"] = null;
            Session["Property"] = null;
            Session["TransactionDate"] = null;
            Session["Bucket"] = null;
            Session["BucketViewId"] = null;
            Session["InterfaceName"] = null;
            Session["CompValue"] = null;
            hdnCurrency.Value = string.Empty;
            try
            {
                Session["TransactionID"] = row.Cells[(int)RowIndex.TransactionID].ToolTip;
                Session["CompAmount"] = GetCompAmountFrmToolTip(row.Cells[(int)RowIndex.CompAmount].ToolTip, row.Cells[(int)RowIndex.CurrencySymbol].ToolTip);
                Session["CurrencySymbol"] = row.Cells[(int)RowIndex.CurrencySymbol].ToolTip;
                Session["DataPrecision"] = row.Cells[(int)RowIndex.DataPrecision].ToolTip;
                Session["Outlet"] = row.Cells[(int)RowIndex.Outlet].ToolTip;
                Session["Property"] = row.Cells[(int)RowIndex.Property].ToolTip;
                Session["TransactionDate"] = row.Cells[(int)RowIndex.TransactionDate].ToolTip;
                Session["Bucket"] = row.Cells[(int)RowIndex.Bucket].ToolTip;
                Session["BucketViewId"] = GetBucketViewId(row.Cells[(int)RowIndex.Bucket].ToolTip);
                Session["InterfaceName"] = row.Cells[(int)RowIndex.InterfaceName].Text;
                Session["CompValue"] = row.Cells[(int)RowIndex.CompValue].ToolTip;
                hdnCurrency.Value = row.Cells[(int)RowIndex.CurrencySymbol].ToolTip;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        protected void DCompGridView_OnPageIndexChanged(object sender, EventArgs e)
        {
            if (ViewState["DComp"] != null)
            {
                BindDCompGrid((List<PlayerCompTransaction>)ViewState["DComp"]);
            }
        }

        protected void btnGetResult_Click(object sender, EventArgs e)
        {
            lblSearchStatus.Text = string.Empty;
            if (!string.IsNullOrEmpty(txtStartDate.Text) && !string.IsNullOrEmpty(txtEndDate.Text))
            {
                DateTime.TryParseExact(txtStartDate.Text, Date_Format, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime startDate);
                DateTime.TryParseExact(txtEndDate.Text, Date_Format, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime endDate);
                if (startDate > endDate)
                {
                    lblSearchStatus.Text = Localize("MSG_SEARCH_INVALID_DATE");
                    return;
                }
            }
            ViewState["DComp"] = null;
            BindDCompDataGrid();
        }
        protected void btnViewDetail_Click(object sender, EventArgs e)
        {
            string header = Localize("VIEW_DETAIL_HEADER");

            if (Session["TransactionID"] != null)
            {

                long transactionID = Convert.ToInt64(Session["TransactionID"].ToString());
                object playerTransactionDetail = BucketApiHandler.ApiAccess.GetPlayerTransactionDetail(transactionID, true);
                List<PlayerCompTransactionDetail> detail = JsonConvert.DeserializeObject<List<PlayerCompTransactionDetail>>(playerTransactionDetail.ToString());
                BindCompModal(detail[0]);
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowDCompModal('" + header + "');", true);
                upDCompModal.Update();
            }
        }
        protected void DCompGridView_RedeemClicking(object sender, EventArgs e)
        {
            try
            {
                LinkButton redeemButttom = (LinkButton)sender;
                GridViewRow dcompTransaction = (GridViewRow)redeemButttom.NamingContainer;
                Session["TransactionID"] = null;
                Session["CompAmount"] = null;
                Session["CompValue"] = null;
                Session["DataPrecision"] = null;
                Session["CurrencySymbol"] = null;
                Session["Outlet"] = null;
                Session["Property"] = null;
                Session["TransactionDate"] = null;
                Session["Bucket"] = null;
                Session["BucketViewId"] = null;
                Session["InterfaceName"] = null;
                Session["RedeemedAmount"] = null;
                hdnCurrency.Value = string.Empty;

                Session["TransactionID"] = dcompTransaction.Cells[(int)RowIndex.TransactionID].ToolTip;
                Session["CompAmount"] = GetCompAmountFrmToolTip(dcompTransaction.Cells[(int)RowIndex.CompAmount].ToolTip, dcompTransaction.Cells[(int)RowIndex.CurrencySymbol].ToolTip);
                Session["CompValue"] = dcompTransaction.Cells[(int)RowIndex.CompValue].ToolTip;
                Session["CurrencySymbol"] = dcompTransaction.Cells[(int)RowIndex.CurrencySymbol].ToolTip;
                Session["DataPrecision"] = dcompTransaction.Cells[(int)RowIndex.DataPrecision].ToolTip;
                Session["Outlet"] = dcompTransaction.Cells[(int)RowIndex.Outlet].ToolTip;
                Session["Property"] = dcompTransaction.Cells[(int)RowIndex.Property].ToolTip;
                Session["TransactionDate"] = dcompTransaction.Cells[(int)RowIndex.TransactionDate].ToolTip;
                Session["Bucket"] = dcompTransaction.Cells[(int)RowIndex.Bucket].ToolTip;
                Session["BucketViewId"] = GetBucketViewId(dcompTransaction.Cells[(int)RowIndex.Bucket].ToolTip);
                Session["InterfaceName"] = dcompTransaction.Cells[(int)RowIndex.InterfaceName].Text;
                hdnCurrency.Value = dcompTransaction.Cells[(int)RowIndex.CurrencySymbol].ToolTip;

                lblRedeemError.Text = string.Empty;

                PlayerRestriction playerRestriction = PlayerRestriction(PlayerId, PropertyId, Restrictions.RedeemDiscretionaryComp, _objGroupPermission.DAPOVERRIDE);
                if (playerRestriction.IsRestricted || _Deceased || Merge || Archived)
                {
                    string restrictionMessage = playerRestriction != null && playerRestriction.ExclusionPlan != null && !string.IsNullOrEmpty(playerRestriction.ExclusionPlan.ExclusionPlanName) ? string.Format(Globalize("ConfigurableExclusionMessage"), playerRestriction.ExclusionPlan.ExclusionPlanName) : Globalize("NotAllowedAccountStatus");
                    ShowInactivePlayerModal(playerRestriction, Merge, _Deceased, Archived);
                    return;
                }
                else
                {
                    long transactionID = Convert.ToInt64(Session["TransactionID"].ToString());
                    object playerTransactionDetail = BucketApiHandler.ApiAccess.GetPlayerTransactionDetail(transactionID, true);
                    List<PlayerCompTransactionDetail> detail = JsonConvert.DeserializeObject<List<PlayerCompTransactionDetail>>(playerTransactionDetail.ToString());
                    string interfaceName = Convert.ToString(Session["InterfaceName"]);
                    hdnRedeemDataPrecision.Value = dcompTransaction.Cells[(int)RowIndex.DataPrecision].ToolTip;
                    string bucketName = Convert.ToString(Session["Bucket"]);
                    bool isNumericBucket = IsNumericBucket(bucketName);
                    if (isNumericBucket)
                    {
                        var bucketInfo = PrimaryBucketDetail(bucketName);
                        if (!string.IsNullOrWhiteSpace(interfaceName) &&
                                            interfaceName.IsIn(InterfacesEnum.OasisLoyaltyWeb.GetDescription(),
                                            InterfacesEnum.LoyaltyLite.GetDescription(),
                                            InterfacesEnum.MassImport.GetDescription()))
                        {
                            hdnRedeemCoversionRate.Value = Convert.ToString(bucketInfo.ConversionRate);

                        }
                        else
                        {
                            hdnRedeemCoversionRate.Value = "1";
                        }
                        hdnRedeemNumericCurrency.Value = bucketInfo.ConversionCurrencySymbol;
                    }
                    if (detail != null)
                    {
                        var currencySymbol = Session["CurrencySymbol"] == null ? string.Empty : Session["CurrencySymbol"].ToString();
                        hdnRedeemCompItem.Value = detail.FirstOrDefault().CompItem;
                        lblRedeemCompItem.Text = string.Format(Localize("MSG_REDEEM_DESCRIPTION"), detail.FirstOrDefault().CompItem, UniversalPlayerID);
                        txtrCompValue.Text = $"{currencySymbol}{Session["CompAmount"].ToString()}";
                        txtAmounttoRedeem.Text = $"{currencySymbol}{Session["CompAmount"].ToString()}";
                        string compValue = Convert.ToString(Session["CompValue"]);
                        if (isNumericBucket && !string.IsNullOrWhiteSpace(compValue) && compValue != Localize("NotApplicableText"))
                        {
                            lblActualIssueCompValue.Visible = lblActualAmountToRedeem.Visible = true;
                            lblActualIssueCompValue.Text = lblActualAmountToRedeem.Text = compValue;
                        }
                        else
                        {
                            lblActualIssueCompValue.Visible = lblActualAmountToRedeem.Visible = false;
                            lblActualIssueCompValue.Text = lblActualAmountToRedeem.Text = string.Empty;
                        }
                    }

                    ScriptManager.RegisterStartupScript(this.Page, GetType(), "RedeemPopup", "ShowDCompModalPopup('redeem', '" + Localize("REDEEM_DCOMP_HEADER") + "');", true);
                    pnlRedeemDCompModalPopup1.Update();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        protected void btnRedeemOK_Click(object sender, EventArgs e)
        {
            try
            {
                int.TryParse(Session["BucketViewId"].ToString(), out int bucketViewId);
                long.TryParse(Session["TransactionID"].ToString(), out long transactionId);

                if (IsValidRedeemDComp())
                {
                    var currencySymbol = Session["CurrencySymbol"] == null ? string.Empty : Session["CurrencySymbol"].ToString();
                    decimal.TryParse(Session["CompAmount"].ToString(), out decimal totalCompValue);
                    decimal amountToRedeem = 0;
                    if (!string.IsNullOrEmpty(currencySymbol)
                        && txtAmounttoRedeem.Text.Contains(currencySymbol))
                    {
                        decimal.TryParse(txtAmounttoRedeem.Text.Replace(currencySymbol, string.Empty), out amountToRedeem);
                    }
                    else
                    {
                        decimal.TryParse(txtAmounttoRedeem.Text, out amountToRedeem);
                    }
                    var remainingCompValue = (totalCompValue - amountToRedeem);

                    var redeem = new CompIssueReversal()
                    {
                        Amount = remainingCompValue,
                        BucketViewId = bucketViewId,
                        DefaultPropertyId = PropertyId,
                        InterfaceId = InterfacesEnum.OasisLoyaltyWeb,
                        OverrideTypeId = null,
                        ParentTransactionId = transactionId,
                        PlayerId = PlayerId,
                        UserId = SessionUserId,
                        TransactionInitiator = TransactionInitiatorsEnum.CompItem
                    };

                    var result = BucketApiHandler.ApiAccess.RedeemComp(redeem);
                    if (result.Item1)
                    {
                        string bucketName = Convert.ToString(Session["Bucket"]) ?? string.Empty;
                        string redeemAmount = Session["RedeemedAmount"] != null ? Convert.ToString(Session["RedeemedAmount"]) : lblActualAmountToRedeem.Text;
                        string message = string.Format(Localize("DcompRedeemSuccessMessage"), hdnRedeemCompItem.Value, (IsNumericBucket(bucketName) && !string.IsNullOrEmpty(lblActualIssueCompValue.Text) ? redeemAmount : txtAmounttoRedeem.Text), UniversalPlayerID);
                        ShowAlert(message, result.Item1);
                        ResetData();
                        BindDCompDataGrid();
                    }
                    else
                    {
                        lblRedeemError.Text = result.Item2;
                    } 
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                lblRedeemError.Text = Localize("MSG_REDEEM_ERROR");
            }
        }

        private void ResetData()
        {
            Session["TransactionID"] = null;
            Session["CompAmount"] = null;
            Session["DataPrecision"] = null;
            Session["CurrencySymbol"] = null;
            Session["Outlet"] = null;
            Session["Property"] = null;
            Session["TransactionDate"] = null;
            Session["Bucket"] = null;
            Session["BucketViewId"] = null;
        }
        protected void DCompGridView_VoidClicking(object sender, EventArgs e)
        {
            try
            {
                LinkButton voidButttom = (LinkButton)sender;
                GridViewRow dcompTransaction = (GridViewRow)voidButttom.NamingContainer;
                Session["TransactionID"] = null;
                Session["CompAmount"] = null;
                Session["CompValue"] = null;
                Session["DataPrecision"] = null;
                Session["CurrencySymbol"] = null;
                Session["Outlet"] = null;
                Session["Property"] = null;
                Session["TransactionDate"] = null;
                Session["Bucket"] = null;
                Session["BucketViewId"] = null;
                hdnCurrency.Value = string.Empty;

                Session["TransactionID"] = dcompTransaction.Cells[(int)RowIndex.TransactionID].ToolTip;
                Session["CompAmount"] = GetCompAmountFrmToolTip(dcompTransaction.Cells[(int)RowIndex.CompAmount].ToolTip, dcompTransaction.Cells[(int)RowIndex.CurrencySymbol].ToolTip);
                Session["CompValue"] = dcompTransaction.Cells[(int)RowIndex.CompValue].ToolTip; 
                Session["CurrencySymbol"] = dcompTransaction.Cells[(int)RowIndex.CurrencySymbol].ToolTip;
                Session["DataPrecision"] = dcompTransaction.Cells[(int)RowIndex.DataPrecision].ToolTip;
                Session["Outlet"] = dcompTransaction.Cells[(int)RowIndex.Outlet].ToolTip;
                Session["Property"] = dcompTransaction.Cells[(int)RowIndex.Property].ToolTip;
                Session["TransactionDate"] = dcompTransaction.Cells[(int)RowIndex.TransactionDate].ToolTip;
                Session["Bucket"] = dcompTransaction.Cells[(int)RowIndex.Bucket].ToolTip;
                Session["BucketViewId"] = GetBucketViewId(dcompTransaction.Cells[(int)RowIndex.Bucket].ToolTip);
                hdnCurrency.Value = dcompTransaction.Cells[(int)RowIndex.CurrencySymbol].ToolTip;

                if (Session["GROUPPERMISSIONS"] != null)
                {
                    _objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                }
                PlayerRestriction playerRestriction = PlayerRestriction(PlayerId, PropertyId, Restrictions.VoidBucketTransaction, _objGroupPermission.DAPOVERRIDE);
                if (playerRestriction.IsRestricted || _Deceased || Merge || Archived)
                {
                    string restrictionMessage = playerRestriction != null && playerRestriction.ExclusionPlan != null && !string.IsNullOrEmpty(playerRestriction.ExclusionPlan.ExclusionPlanName) ? string.Format(Globalize("ConfigurableExclusionMessage"), playerRestriction.ExclusionPlan.ExclusionPlanName) : Globalize("NotAllowedAccountStatus");
                    ShowInactivePlayerModal(playerRestriction, Merge, _Deceased, Archived);
                    return;
                }
                else
                {
                    EnableFunctionAuthControls(OverRideType.VoidBucketBalance);
                    string outlet = Session["Outlet"].ToString() != null ? Session["Outlet"].ToString() : Globalize("NotApplicable");

                    long transactionID = Convert.ToInt64(Session["TransactionID"].ToString());
                    object playerTransactionDetail = BucketApiHandler.ApiAccess.GetPlayerTransactionDetail(transactionID, true);
                    List<PlayerCompTransactionDetail> detail = JsonConvert.DeserializeObject<List<PlayerCompTransactionDetail>>(playerTransactionDetail.ToString());

                    if (detail != null && detail.Count > 0)
                    {
                        var currencySymbol = Session["CurrencySymbol"] == null ? string.Empty : Session["CurrencySymbol"].ToString();
                        string voidAmount = string.Empty;
                        if (Convert.ToString(Session["CompValue"]) == Localize("NotApplicableText"))
                        {
                            voidAmount = Convert.ToString(Session["CompAmount"]);
                        }
                        else
                        {
                            voidAmount = Convert.ToString(Session["CompValue"]);
                        }
                        string voidDescription = string.Format(Localize("MSG_VOID_DESCRIPTION"), detail.First().CompItem, voidAmount.Replace("(","").Replace(")",""), outlet, Session["Property"]);
                        lblCompDesc.Text = voidDescription;
                    }

                    ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowDCompModalPopup('void', '" + Localize("VOID_DCOMP_HEADER") + "');", true);
                    pnlVoidDCompModalPopup.Update();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }
        protected void BtnVoidOK_Click(object sender, EventArgs e)
        {
            try
            {
                lblVoidError.Text = string.Empty;
                if (IsValidVoidDComp(out bool isFunctionAuthEnabled))
                {
                    decimal compValue = 0;
                    int.TryParse(Session["BucketViewId"].ToString(), out int bucketViewId);
                    long.TryParse(Session["TransactionID"].ToString(), out long transactionId);
                    decimal.TryParse(Session["CompAmount"].ToString(), out compValue);

                    var voidcomp = new CompIssueReversal()
                    {
                        Amount = (Math.Abs(compValue) > 0) ? (int?)null : 0,
                        BucketViewId = bucketViewId,
                        DefaultPropertyId = PropertyId,
                        InterfaceId = Ati.Buckets.Models.Enums.InterfacesEnum.OasisLoyaltyWeb,
                        OverrideTypeId = (long)OverRideType.VoidBucketBalance,
                        ParentTransactionId = transactionId,
                        PlayerId = PlayerId,
                        UserId = SessionUserId,
                        ReasonId = ddlReason.SelectedIndex > -1 ? Convert.ToInt64(ddlReason.SelectedValue) : (long?)null,
                        Comments = isFunctionAuthEnabled ? TxtAuthComment.Text.Trim() : string.Empty,
                        TransactionInitiator = Ati.Buckets.Models.Enums.TransactionInitiatorsEnum.CompItem
                    };
                    List<CompIssueReversal> voidRequest = new List<CompIssueReversal>();
                    voidRequest.Add(voidcomp);

                    (bool isSuccess, string message, long transaction) = BucketApiHandler.ApiAccess.VoidComp(PlayerId, voidRequest);
                    if (isSuccess)
                    {
                        ShowAlert(Localize("MSG_DCOMP_VOID_SUCCESS"), isSuccess, true);
                        ResetData();
                        BindDCompDataGrid();
                    }
                    else
                    {
                        lblVoidError.Text = message;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                lblVoidError.Text = Localize("MSG_VOID_ERROR");
            }
        }
        private void EnableFunctionAuthControls(OverRideType overRideType)
        {
            try
            {
                bool isFunctionEnabled = false;
                if (overRideType == OverRideType.VoidBucketBalance)
                {
                    if (_overrideType == null)
                    {
                        _overrideType = CheckFunctionAuthorization(overRideType);
                    }

                    isFunctionEnabled = (_overrideType.ShowPassword || _overrideType.ShowReason || _overrideType.ShowComment) ? true : false;

                    if (isFunctionEnabled && IsBucketFunctionEnabled())
                    {
                        pnlPopupValidation.Visible = true;
                        trPassword.Visible = _overrideType.ShowPassword;
                        PasswordRequired.Visible = _overrideType.RequirePassword;

                        trReason.Visible = _overrideType.ShowReason;
                        ReasonRequired.Visible = _overrideType.RequireReason;

                        ddlReason.Items.Clear();
                        if (_overrideType.ShowReason)
                        {
                            PlayerManager objPlayerManager = new PlayerManager();
                            ddlReason.DataSource = objPlayerManager.GetOverrideReasons((long)OverRideType.VoidBucketBalance);
                            ddlReason.DataTextField = "OverrideReason";
                            ddlReason.DataValueField = "ID";
                            ddlReason.DataBind();
                            ddlReason.Items.Insert(0, new ListItem() { Value = "0", Text = Localize("SELECTREASON") });
                        }

                        trComment.Visible = _overrideType.ShowComment;
                        CommentRequired.Visible = _overrideType.RequireComment;
                    }
                    else
                    {
                        pnlPopupValidation.Visible = false;
                        _overrideType = new Rewards.Data.UC_X_OverrideType();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }
        private bool IsValidVoidDComp(out bool isFunctionAuthEnabled)
        {
            bool isValid = true;
            isFunctionAuthEnabled = false;
            try
            {
                if (Session["GROUPPERMISSIONS"] != null)
                {
                    _objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                }
                PlayerRestriction playerRestriction = PlayerRestriction(PlayerId, PropertyId, Restrictions.VoidBucketTransaction, _objGroupPermission.DAPOVERRIDE);
                if (playerRestriction.IsRestricted || _Deceased || Merge || Archived)
                {
                    string restrictionMessage = playerRestriction != null && playerRestriction.ExclusionPlan != null && !string.IsNullOrEmpty(playerRestriction.ExclusionPlan.ExclusionPlanName) ? string.Format(Globalize("ConfigurableExclusionMessage"), playerRestriction.ExclusionPlan.ExclusionPlanName) : Globalize("NotAllowedAccountStatus");
                    ShowInactivePlayerModal(playerRestriction, Merge, _Deceased, Archived);
                    isValid = false;
                }
                else if (_overrideType.RequirePassword && string.IsNullOrEmpty(TxtAuthorisationPwd.Text))
                {
                    lblVoidError.Text = Localize("MSG_FUNCTION_PASSWORD");
                    isValid = false;
                }
                else if (_overrideType.RequireReason && ddlReason.SelectedIndex == 0)
                {
                    lblVoidError.Text = Localize("MSG_FUNCTION_REASON");
                    isValid = false;
                }
                else if (_overrideType.RequireComment && string.IsNullOrEmpty(TxtAuthComment.Text))
                {
                    lblVoidError.Text = Localize("MSG_FUNCTION_COMMENT");
                    isValid = false;
                }
                else
                {
                    if (!string.IsNullOrEmpty(TxtAuthorisationPwd.Text))
                    {
                        isValid = DoAuthorization();
                    }
                    if (ddlReason.SelectedIndex != 0 || !string.IsNullOrEmpty(TxtAuthorisationPwd.Text) || !string.IsNullOrEmpty(TxtAuthComment.Text))
                        isFunctionAuthEnabled = true;
                }
            }
            catch (Exception ex)
            {
                isValid = false;
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            return isValid;
        }
        private bool IsBucketFunctionEnabled()
        {
            var isFunctionAuthEnabled = false;
            try
            {
                string bucketDisplayName = Session["Bucket"] != null ? Session["Bucket"].ToString().ToString() : string.Empty;
                Dictionary<int, bool> dictFunctionAuthEnabledBuckets = new Dictionary<int, bool>();
                var bucketViewBuckets = _bucketViewCollection?.FirstOrDefault(b => b.DisplayName.Equals(bucketDisplayName, StringComparison.CurrentCultureIgnoreCase))?.BucketInfo;

                if (bucketViewBuckets != null && _bucketInfoCollection != null)
                {
                    bucketViewBuckets.ToList().ForEach(bb =>
                    {
                        var bucket = _bucketInfoCollection?.FirstOrDefault(b => b.ID == bb.Id);
                        var isFuncEnabled = bucket != null && bucket.IsFunctionalAuthorization;
                        dictFunctionAuthEnabledBuckets.Add(bb.Id, isFuncEnabled);
                    });

                    if (dictFunctionAuthEnabledBuckets.ContainsValue(true))
                    {
                        isFunctionAuthEnabled = true;
                    }
                }
            }
            catch (Exception ex)
            {
                isFunctionAuthEnabled = false;
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            return isFunctionAuthEnabled;
        }

        private int GetBucketViewId(string displayName)
        {
            int? bucketViewID = 0;
            try
            {
                bucketViewID = _bucketViewCollection?.FirstOrDefault(b => b.DisplayName.Equals(displayName, StringComparison.CurrentCultureIgnoreCase))?.Id;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                bucketViewID = 0;
            }
            return bucketViewID.HasValue ? bucketViewID.Value : 0;
        }

        private Rewards.Data.UC_X_OverrideType CheckFunctionAuthorization(OverRideType overRideType)
        {
            var overrideType = new Rewards.Data.UC_X_OverrideType();
            try
            {
                var overrideTypeList = (new OverrideDAL()).GetUC_X_OverrideTypeList((long)overRideType);
                overrideType = overrideTypeList != null && overrideTypeList.Count > 0
                    ? overrideTypeList[0]
                    : new Rewards.Data.UC_X_OverrideType()
                    {
                        ShowComment = true,
                        ShowPassword = true,
                        ShowReason = true,
                        RequireComment = true,
                        RequirePassword = true,
                        RequireReason = true
                    };
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            return overrideType;
        }
        private bool DoAuthorization()
        {
            if (string.IsNullOrEmpty(TxtAuthorisationPwd.Text.Trim())) return false;
            bool result = true;
            string lstrDeviceIP = base.Context.Request.UserHostAddress;

            //lblMessage.Text = "";
            string AdGroupSites = string.Empty;
            string AdSessionId = string.Empty;
            string LoginName = string.Empty;

            //Getting Session values
            SessionInfo objSessionInfoNew = new SessionInfo();
            try
            {
                objSessionInfoNew = (SessionInfo)Session["UserSessionData"];
                UserSessionManager objUserSessionManager = new UserSessionManager();
                UserSessionInfo objUserSessionInfo = new UserSessionInfo();
                objUserSessionInfo.Userid = objSessionInfoNew.LoginName;
                objUserSessionInfo.UpdatedDate = DateTime.Now;
                objUserSessionInfo.UpdatedBy = objSessionInfoNew.LoginName;
                objUserSessionInfo.LoginDateTime = DateTime.Now;
                objUserSessionInfo.LastActivitydatetime = DateTime.Now;
                objUserSessionInfo.IPAddress = lstrDeviceIP;
                objUserSessionInfo.UserGroups = objSessionInfoNew.ADGroups;
                objUserSessionInfo.ADGroupName = objSessionInfoNew.ADGroupName;

                if (ViewState["PasswordValidity1"] != null && ViewState["PasswordValidity1"].ToString() == "1")
                {
                    Response.Redirect("Home.aspx");
                }
                else if (ViewState["PasswordValidity1"] != null && ViewState["PasswordValidity1"].ToString() == "2")
                {
                    ViewState["PasswordValidity1"] = "0";
                }
                else if (ViewState["PasswordValidity1"] != null && ViewState["PasswordValidity1"].ToString() == "3")
                {
                    ViewState["PasswordValidity1"] = "0";
                }
                else
                {
                    result = GetActiveDirectoryUsers(objUserSessionInfo);
                }
            }
            catch (Exception ex)
            {
                result = false;
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            return result;
        }

        private bool GetActiveDirectoryUsers(UserSessionInfo objUserSessionInfo)
        {
            bool result = true;
            string adsgroup = null;
            string AdGroupSites = string.Empty;
            string LoginName = string.Empty;
            bool _loginSuccess = false;
            string AdSessionId = string.Empty;
            string domainName = string.Empty;
            PlayerManager objPlayerManager = new PlayerManager();

            UserSessionManager objUserSessionManager = new UserSessionManager();
            try
            {
                LoginManager objLoginManager = new LoginManager();

                #region GET ActiveDirectoryGroups

                domainName = objUserSessionInfo.ADGroupName;
                ADConfigSettingsInfo objConfigDetails = objLoginManager.getADSettingsDetails(domainName);
                List<ActiveDirectoryGroupInfo> lstActiveDirGrpInfo = new List<ActiveDirectoryGroupInfo>();
                lstActiveDirGrpInfo = objLoginManager.getADUserGroup(objConfigDetails, objUserSessionInfo.Userid, TxtAuthorisationPwd.Text.Trim()); //GETTING ACTIVE DIRECTORY GROUP INFO

                #endregion GET ActiveDirectoryGroups

                if (lstActiveDirGrpInfo != null && lstActiveDirGrpInfo.Count > 0)
                {
                    for (int i = 0; i < lstActiveDirGrpInfo.Count; i++)
                    {
                        ;
                        adsgroup += lstActiveDirGrpInfo[i].GroupName;
                        adsgroup += ",";
                    }

                    AccessControlManager objAccessControlManager = new AccessControlManager();
                    AdGroupSites = objAccessControlManager.getSitesforAdGroupAsCSV(string.Empty, adsgroup);
                    Session["ADGroupList"] = adsgroup;

                    LoginName = objUserSessionInfo.Userid;

                    ConfigInfo objConfigInfo = StaticGlobalInfo.objConfigInfo;

                    #region Check Password Expiration

                    try
                    {
                        if (lstActiveDirGrpInfo[0].PWDExpInDays == 512)
                        {
                            ViewState["PasswordValidity1"] = "3";
                            Session["PasswordChgMsg"] = Localize("PASSWORD_CHG_MESS");
                            string Message = Localize("PASSWORD_CHG_MESS"); ScriptManager.RegisterStartupScript(Page, this.GetType(), "alert", string.Format("firstloginpopup('{0}');", Message), true);
                        }
                        else if ((lstActiveDirGrpInfo[0].PWDExpInDays == lstActiveDirGrpInfo[0].MaxPwdAge)
                            || (lstActiveDirGrpInfo[0].PWDExpInDays) > objConfigInfo.PwdExpNotifyPeriod)
                        {
                            _loginSuccess = true;
                        }
                        else if (((lstActiveDirGrpInfo[0].PWDExpInDays) >= 0)
                            && (lstActiveDirGrpInfo[0].PWDExpInDays) <= objConfigInfo.PwdExpNotifyPeriod)
                        {
                            ViewState["PasswordValidity1"] = "1";

                            objUserSessionInfo.UserGroups = adsgroup;
                            // _overridesessionid = objUserSessionManager.LogUserSession(objUserSessionInfo);
                            objUserSessionManager.LogUserSession(objUserSessionInfo);
                            LoginName = objUserSessionInfo.Userid;
                            //ViewState["password1"] = TxtAuthorisationPwd.Text.Trim();
                            //AdSessionId = Convert.ToString(_overridesessionid);
                        }
                        else
                        {
                            ViewState["PasswordValidity1"] = "2";

                            string Message = Localize("PASSWORD_EXP_MESS"); ScriptManager.RegisterStartupScript(Page, this.GetType(), "alert", string.Format("divpopup('{0}');", Message), true);
                        }
                    }
                    catch (Exception ex)
                    {
                        result = false;
                        ErrorLoggerDAL.ErrorLog("GetActiveDirectoryUsers", "DashboardPlayerTransaction", ex.ToString());
                    }

                    #endregion Check Password Expiration
                }
                else
                {
                    result = false;
                    lblVoidError.Text = "Invalid Password";
                    lblVoidError.ForeColor = Color.Red;
                    ViewState["password1"] = string.Empty;
                    ErrorLoggerDAL.ErrorLog("GetActiveDirectoryUsers", "DashboardPlayerTransaction", "Invalid Password");
                }
            }
            catch (Exception ex)
            {
                result = false;
                lblVoidError.Text = "Invalid Password";
                lblVoidError.ForeColor = Color.Red;
                ErrorLoggerDAL.ErrorLog("btnSubmit_Click", "Override Invalid Password", ex.ToString());
            }
            if (_loginSuccess)
            {
                SessionInfo objSessInfoNew = new SessionInfo();
                objSessInfoNew = (SessionInfo)Session["UserSessionData"];
                string entityName = string.Empty;

                SessionInfo objSessionInfoNew = new SessionInfo();
                objSessionInfoNew = (SessionInfo)Session["UserSessionData"];
                long _lnPropId = Convert.ToInt64(Session["DefaultProp"]);
            }
            else
            {
                result = false;
                lblVoidError.Text = "Invalid Password";
                lblVoidError.ForeColor = Color.Red;
                ViewState["password1"] = string.Empty;
            }
            return result;
        }
        private void BindCompModal(PlayerCompTransactionDetail detail)
        {
            var currencySymbol = Session["CurrencySymbol"] == null ? string.Empty : Session["CurrencySymbol"].ToString();
            var dataPrecision = Session["DataPrecision"].ToString();
            int.TryParse(dataPrecision, out int dataPrecisionValue);

            TimeZoneInfo localZone = null;
            if (base.Session["TimeZone"] != null)
            {
                localZone = TimeZoneInfo.FindSystemTimeZoneById(base.Session["TimeZone"].ToString());
            }
            if (string.IsNullOrEmpty(detail.OutletType))
            {
                detail.OutletType = Localize("NOT_APPLICABLE");
            }
            if (string.IsNullOrEmpty(detail.Outlet))
            {
                detail.Outlet = Localize("NOT_APPLICABLE");
            }
            txtOutletType_Comp.Text = detail.OutletType != null && detail.OutletType.Length > 18 ? detail.OutletType.Substring(0, 18) + "..." : detail.OutletType;
            txtOutletType_Comp.ToolTip = detail.OutletType;
            txtStatus.Text = detail.TransactionStatus;
            txtCompItem.Text = detail.CompItem;
            txtCompNumber.Text = detail.CompNumber;
            txtIssuedDate.Text = detail.IssuedDate != null ? TimeZoneInfo.ConvertTimeFromUtc(Convert.ToDateTime(detail.IssuedDate.Value.UtcDateTime), localZone).ToString() : string.Empty;
            txtRedeemedDate.Text = detail.RedeemedDate != null ? TimeZoneInfo.ConvertTimeFromUtc(Convert.ToDateTime(detail.RedeemedDate.Value.UtcDateTime), localZone).ToString() : string.Empty;

            string bucketName = Convert.ToString(Session["Bucket"]) ?? string.Empty;
            string numericBucketCurrencySymbol = string.Empty;
            string interfaceName = Convert.ToString(Session["InterfaceName"]) ?? string.Empty;
            bool isValidInterface = interfaceName.IsIn(InterfacesEnum.OasisLoyaltyWeb.GetDescription(),
                                                       InterfacesEnum.LoyaltyLite.GetDescription(),
                                                       InterfacesEnum.MassImport.GetDescription());
            bool isNumericBucket = IsNumericBucket(bucketName);
            if (isNumericBucket && isValidInterface)
            {
                var bucketInfo = PrimaryBucketDetail(bucketName);
                numericBucketCurrencySymbol = bucketInfo.ConversionCurrencySymbol;
                lblActualIssuedAmount.Visible = lblActualRedeemedAmount.Visible = lblActualCompRemaining.Visible = lblActualCostToPlayer.Visible = true;
                lblActualIssuedAmount.Text = lblActualRedeemedAmount.Text = lblActualCompRemaining.Text = lblActualCostToPlayer.Text = string.Empty;
                string formattedIssuedAmount = Convert.ToString(Session["CompValue"]) ?? string.Empty;
                if (formattedIssuedAmount == Localize("NotApplicableText"))
                {
                    lblActualIssuedAmount.Visible = false;
                }
                else
                {
                    lblActualIssuedAmount.Text = GetFormattedAmount(numericBucketCurrencySymbol, Math.Abs(detail.IssuedAmount * (isValidInterface ? bucketInfo.ConversionRate ?? 1 : 1)), dataPrecisionValue);
                }

                if (detail.RedeemedAmount != null)
                {
                    lblActualRedeemedAmount.Text = GetFormattedAmount(numericBucketCurrencySymbol, Math.Abs(detail.RedeemedAmount.Value * (isValidInterface ? bucketInfo.ConversionRate ?? 1 : 1)), dataPrecisionValue);
                }
                else
                {
                    lblActualRedeemedAmount.Visible = false;
                }
                string actualCompRemaining = GetRemainingComp(detail.TransactionStatus, lblActualIssuedAmount.Text);
                if (!string.IsNullOrWhiteSpace(actualCompRemaining))
                {
                    lblActualCompRemaining.Text = actualCompRemaining;
                }
                else
                {
                    lblActualCompRemaining.Visible = false;
                }
                string actualCostToPlayer = GetCostToPlayerAmount(detail, bucketInfo.ConversionCurrencySymbol, dataPrecisionValue, isValidInterface);
                if (!string.IsNullOrWhiteSpace(actualCostToPlayer))
                {
                    lblActualCostToPlayer.Text = actualCostToPlayer;
                }
                else
                {
                    lblActualCostToPlayer.Visible = false;
                }
                txtCompValue.RemoveCssClass("text-align-right");
            }
            else
            {
                txtCompValue.AddCssClass("text-align-right");
                lblActualIssuedAmount.Visible = lblActualRedeemedAmount.Visible = lblActualCompRemaining.Visible = lblActualCostToPlayer.Visible = false;
            }

            txtIssuedAmount.Text = (detail.TransactionStatus.Equals(TransactionType.Adjustment.ToString(), StringComparison.InvariantCultureIgnoreCase))
                ? Session["CompAmount"].ToString()
                : GetFormattedAmount(currencySymbol, Math.Abs(detail.IssuedAmount), dataPrecisionValue);

            txtRedeemedAmount.Text = detail.RedeemedAmount != null ? GetFormattedAmount(currencySymbol, Math.Abs(detail.RedeemedAmount.Value), dataPrecisionValue) : string.Empty;
            txtCompRemaining.Text = GetRemainingComp(detail.TransactionStatus, txtIssuedAmount.Text);
            txtCompValue.Text = detail.CompValue != null ? GetFormattedAmount(isNumericBucket ? numericBucketCurrencySymbol : currencySymbol, Math.Abs(detail.CompValue.Value * detail.CompCount), dataPrecisionValue) : string.Empty;
            txtCostToPlayer.Text = GetCostToPlayerAmount(detail, currencySymbol, dataPrecisionValue);

            txtIssuedBy.Text = detail.IssuedBy;
            txtRedeemedBy.Text = detail.RedeemedBy;
            txtProperty_Comp.Text = detail.Property;
            txtOutletName_Comp.Text = detail.Outlet;
            txtExpirationDate.Text = detail.TransactionStatus.Equals("EXPIRED", StringComparison.InvariantCultureIgnoreCase) ? TimeZoneInfo.ConvertTimeFromUtc(Convert.ToDateTime(detail.ExpirationDate.Value.UtcDateTime), localZone).ToString() : string.Empty;
            //txtExpirationDate.Text = detail.ExpirationDate != null ? TimeZoneInfo.ConvertTimeFromUtc(Convert.ToDateTime(detail.ExpirationDate.Value.UtcDateTime), localZone).ToString() : string.Empty;
            txtVoidedBy.Text = detail.VoidedBy;
            txtVoidedDate.Text = detail.VoidedDate != null ? TimeZoneInfo.ConvertTimeFromUtc(Convert.ToDateTime(detail.VoidedDate.Value.UtcDateTime), localZone).ToString() : string.Empty;
            txtReason_Comp.Text = detail.Reason;
            txtComments_Comp.Text = detail.Comment != null && detail.Comment.Length > 25 ? detail.Comment.Substring(0, 25) + "..." : detail.Comment;
        }
        private bool IsValidRedeemption(int bucketViewId)
        {
            bool isValidRedeemption = false;
            try
            {
                var bucketRedeemStartDates = new List<DateTime>();
                var bucketRedeemEndDates = new List<DateTime>();
                if (_bucketViewCollection != null && _bucketInfoCollection != null)
                {
                    var bucketViewInfos = _bucketViewCollection.FirstOrDefault(bv => bv.Id.Equals(bucketViewId))?.BucketInfo;
                    if (bucketViewInfos != null)
                    {
                        bucketViewInfos.ToList().ForEach(bi =>
                        {
                            var bucket = _bucketInfoCollection.FirstOrDefault(b => b.ID.Equals(bi.Id));

                            DateTime bucketRedeemStartDate = bucket.RedeemBeginDateTime;
                            if (!bucketRedeemStartDates.Any(a => a.Equals(bucketRedeemStartDate)))
                            {
                                bucketRedeemStartDates.Add(bucketRedeemStartDate);
                            }

                            DateTime bucketRedeemEndDate = bucket.RedeemEndDateTime != null ? bucket.RedeemEndDateTime.Value : new DateTime();
                            if (!bucketRedeemEndDates.Any(a => a.Equals(bucketRedeemEndDate)))
                            {
                                bucketRedeemEndDates.Add(bucketRedeemEndDate);
                            }
                        });
                    }
                }
                var maxRedeemDate = bucketRedeemEndDates.Max(x => x);
                bool isValidStartDate = (bucketRedeemStartDates != null && bucketRedeemStartDates.Any(sd => DateTime.Now >= sd)) ? true : false;
                bool isValidEndDate = (bucketRedeemEndDates.Any(brd => brd.Equals(DateTime.MinValue)) || (DateTime.Now <= maxRedeemDate)) ? true : false;
                isValidRedeemption = (isValidStartDate && isValidEndDate) ? true : false;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("IsValidRedeemption", this.GetType().Name, ex.ToString());
            }
            return isValidRedeemption;
        }
        private bool IsValidRedeemAmount(ref string errorMessage)
        {
            bool isError = false;
            bool isValidDecimalValue = true;

            try
            {
                var curSymbol = Session["CurrencySymbol"] == null ? string.Empty : Session["CurrencySymbol"].ToString();
                int.TryParse(Session["DataPrecision"].ToString(), out int dataPrecision);
                var setPrecision = new NumberFormatInfo() { NumberDecimalDigits = dataPrecision };
                string lblcompvalueMin = $"{curSymbol}{ Convert.ToDecimal(0.ToString("N", setPrecision)) }";
                string lblMax = $"{curSymbol}{Convert.ToDecimal(Session["CompAmount"]).ToString("N", setPrecision)}";
                string errorMsg1 = "Must be a value between " + lblcompvalueMin + " and " + lblMax;
                string errorMsg2 = string.Empty;

                var amtToRedeem = txtAmounttoRedeem.Text;
                var decimalValues = string.Empty;
                if (!string.IsNullOrEmpty(curSymbol)
                    && txtAmounttoRedeem.Text.Contains(curSymbol))
                {
                    amtToRedeem = txtAmounttoRedeem.Text.Replace(curSymbol, string.Empty).Replace("(", string.Empty).Replace(")", string.Empty);
                }

                if (amtToRedeem.Contains('.'))
                {
                    var startIndex = (amtToRedeem.IndexOf('.') + 1);
                    var length = amtToRedeem.Length - startIndex;
                    decimalValues = amtToRedeem.Substring(startIndex, length);
                }

                if (string.IsNullOrEmpty(amtToRedeem))
                {
                    isError = true;
                }
                else if (!decimal.TryParse(amtToRedeem, out decimal amtToRedeemValue))
                {
                    isError = true;
                }
                else if (amtToRedeemValue < 0)
                {
                    isError = true;
                }
                else if (Convert.ToDecimal(Session["CompAmount"]) < amtToRedeemValue)
                {
                    isError = true;
                }
                else if (Convert.ToDecimal(Session["CompAmount"]) == 0 && amtToRedeemValue != 0)
                {
                    isError = true;
                }
                else if (Convert.ToDecimal(Session["CompAmount"]) > 0 && amtToRedeemValue <= 0)
                {
                    isError = true;
                }

                if (!isError && decimal.TryParse(decimalValues, out decimal values) && values > 0)
                {
                    isValidDecimalValue = (decimalValues.Length > dataPrecision) ? false : true;
                    isError = (!isValidDecimalValue) ? true : false;
                    errorMsg2 = (dataPrecision.Equals(0))
                        ? Localize("DECIMAL_NOT_ALLOWED")
                        : $"{dataPrecision} {Localize("DIGIT_ALLOWED")} ";
                }
                if (isError && !isValidDecimalValue)
                {
                    errorMessage = errorMsg2;
                    return false;
                }
                else if (isError)
                {
                    errorMessage = errorMsg1;
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("IsValidRedeemAmount", this.GetType().Name, ex.ToString());
                return false;
            }
        }
        private bool IsValidRedeemDComp()
        {
            bool isValid;
            string errorMessage = string.Empty;
            try
            {
                if (Session["GROUPPERMISSIONS"] != null)
                {
                    _objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                }
                PlayerRestriction playerRestriction = PlayerRestriction(PlayerId, PropertyId, Restrictions.RedeemDiscretionaryComp, _objGroupPermission.DAPOVERRIDE);
                if (playerRestriction.IsRestricted || _Deceased || Merge || Archived)
                {
                    string restrictionMessage = playerRestriction != null && playerRestriction.ExclusionPlan != null && !string.IsNullOrEmpty(playerRestriction.ExclusionPlan.ExclusionPlanName) ? string.Format(Globalize("ConfigurableExclusionMessage"), playerRestriction.ExclusionPlan.ExclusionPlanName) : Globalize("NotAllowedAccountStatus");
                    ShowMessage(restrictionMessage, Globalize(GlobalResourceKeys.ALERT_KEY), Enums.ModalType.Warning);
                    isValid = false;
                }
                else if (string.IsNullOrWhiteSpace(Session["PlayerId"].ToString()))
                {
                    ShowMessage(Localize("MSG_PLAYER_NOT_VALID"), Localize("REDEEM_DCOMP_HEADER"), Enums.ModalType.Warning);
                    isValid = false;
                }
                else if ((new PlayerManager()).IsTempPlayer(PlayerId))
                {
                    ShowMessage(Localize("MSG_TEMP_PLAYER_NOT_REDEEM"), Localize("REDEEM_DCOMP_HEADER"), Enums.ModalType.Warning);
                    isValid = false;
                }
                else if (!IsValidRedeemAmount(ref errorMessage))
                {
                    lblRedeemError.Text = errorMessage;
                    isValid = false;
                }
                else
                {
                    isValid = true;
                }
            }
            catch (Exception ex)
            {
                isValid = false;
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            return isValid;
        }

        private string GetCostToPlayerAmount(PlayerCompTransactionDetail detail, string currencySymbol, int dataPrecisionValue, bool isConversionRequired = false)
        {
            string bucketName = Convert.ToString(Session["Bucket"]) ?? string.Empty;
            var bucketInfo = PrimaryBucketDetail(bucketName);
            if (detail.TransactionStatus.ToLower() == TransactionType.Issue.ToString().ToLower()
                || detail.TransactionStatus.ToLower() == TransactionType.Expired.ToString().ToLower())
            {
                return GetFormattedAmount(currencySymbol, Math.Abs(detail.IssuedAmount * (isConversionRequired ? bucketInfo.ConversionRate ?? 1 : 1)), dataPrecisionValue);
            }
            else if (detail.TransactionStatus.ToLower() == TransactionType.Redeem.ToString().ToLower())
            {
                return GetFormattedAmount(currencySymbol, Math.Abs(detail.RedeemedAmount.Value * (isConversionRequired ? bucketInfo.ConversionRate ?? 1 : 1)), dataPrecisionValue);
            }
            else if (detail.TransactionStatus.ToLower() == TransactionType.Void.ToString().ToLower())
            {
                var amount = detail.RedeemedAmount == null ? detail.IssuedAmount : detail.RedeemedAmount.Value;
                return GetFormattedAmount(currencySymbol, Math.Abs(amount * (isConversionRequired ? bucketInfo.ConversionRate ?? 1 : 1)), dataPrecisionValue);
            }
            else
            {
                return string.Empty;
            }
        }
        private string GetRemainingComp(string transactionStatus, string issuedAmount)
        {
            string remainingComp = string.Empty;
            try
            {
                if (transactionStatus.Equals(TransactionType.Adjustment.ToString(), StringComparison.InvariantCultureIgnoreCase))
                {
                    remainingComp = string.Empty;
                }
                else if (transactionStatus.Equals(TransactionType.Issue.ToString(), StringComparison.InvariantCultureIgnoreCase))
                {
                    remainingComp = issuedAmount;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetRemainingComp", this.GetType().Name, ex.ToString());
            }
            return remainingComp;
        }
        private void BindDCompDataGrid(int skip = 0)
        {
            List<PlayerCompTransaction> lstPLayerComp = new List<PlayerCompTransaction>();

            object playerTransactions = GetDTransactions(skip);
            if (playerTransactions != null)
            {
                lstPLayerComp = JsonConvert.DeserializeObject<List<PlayerCompTransaction>>(playerTransactions.ToString());
            }

            List<EbBucketViewInfo> bucketViewInfo = Session["DefaultBucketView"] as List<EbBucketViewInfo>;
            if (ViewState["DComp"] != null && !lstPLayerComp.Any())
            {
                lstPLayerComp.AddRange((List<PlayerCompTransaction>)ViewState["DComp"]);
            }
            TimeZoneInfo localZone = null;
            if (base.Session["TimeZone"] != null)
            {
                localZone = TimeZoneInfo.FindSystemTimeZoneById(base.Session["TimeZone"].ToString());
            }
            foreach (var playerComp in lstPLayerComp)
            {
                if (localZone != null)
                {
                    playerComp.TransactionDateTime = TimeZoneInfo.ConvertTimeFromUtc(Convert.ToDateTime(playerComp.TransactionDTO.UtcDateTime), localZone);
                }
                else
                {
                    playerComp.TransactionDateTime = playerComp.TransactionDTO.UtcDateTime.ToLocalTime();
                }
                if (playerComp.Status.ToUpper() == TransactionType.Issue.ToString().ToUpper()
                   || playerComp.Status.ToUpper() == TransactionType.Void.ToString().ToUpper())
                {
                    playerComp.CompAmount = Math.Abs(playerComp.CompAmount);
                }
                if (playerComp.Status.ToUpper() == TransactionType.Redeem.ToString().ToUpper())
                {
                    playerComp.CompAmount = playerComp.CompAmount;
                }
                if (string.IsNullOrWhiteSpace(playerComp.CurrencySymbol))
                {
                    playerComp.CurrencySymbol = string.Empty;
                }

                if ((!string.IsNullOrWhiteSpace(playerComp.TransactionType) && playerComp.TransactionType.Equals(TransactionType.Reward.ToString(), StringComparison.InvariantCultureIgnoreCase)) ||
                                                                (!string.IsNullOrWhiteSpace(playerComp.InterfaceName) && playerComp.InterfaceName.Equals(InterfacesEnum.Kiosk.ToString(), StringComparison.InvariantCultureIgnoreCase)))
                {
                    playerComp.UserName = playerComp.InterfaceName;
                }

                if (!string.IsNullOrWhiteSpace(playerComp.TransactionInitiatorStatusName))
                {
                    playerComp.TransactionType = playerComp.TransactionInitiator;
                    playerComp.Status = playerComp.TransactionInitiatorStatusName;
                }
                else
                {
                    playerComp.Status = playerComp.TransactionInitiator;
                }


            }
            ViewState["DComp"] = lstPLayerComp;
            BindDCompGrid(lstPLayerComp);
        }
        private void BindDCompGrid(List<PlayerCompTransaction> transactions)
        {
            string[] columnsToBeDeleted = { "TransactionDTO", "Action", "IsDefaultBucketView", "Type", "BalanceCompAmount", "GamingDate", "TransactionInitiatorStatusName", "TransactionInitiator", "PostedBy", "ApprovedBy", "ExternalTransactionDate" };
            String[] columns = { "TransactionID", "TransactionDateTime", "Bucket", "Property", "Outlet", "UserName", "TransactionType", "Status", "CompAmount", "DataPrecision", "CurrencySymbol", "InterfaceName" };

            var gridData = (from transaction in transactions
                            select new
                            {
                                TransactionID = transaction.TransactionID,
                                TransactionDateTime = transaction.TransactionDateTime,
                                Bucket = transaction.Bucket,
                                Property = transaction.Property,
                                Outlet = transaction.Outlet,
                                UserName = transaction.UserName,
                                TransactionType = transaction.TransactionType,
                                Status = transaction.Status,
                                CompValue = Convert.ToDecimal(0),
                                CompAmount = transaction.CompAmount,
                                DataPrecision = transaction.DataPrecision,
                                CurrencySymbol = transaction.CurrencySymbol,
                                InterfaceName = transaction.InterfaceName
                                
                            }).ToList();

            DCompGridView.ClearDataSource();
            btnViewDetail.Visible = gridData.Count > 0 ? true : false;
            DCompGridView.DataSource = ConversionHelper.ToDataTable(gridData);
            DCompGridView.DataKeyNames = new string[] { Localize("TRANSACTION_ID") };
            DCompGridView.DataBind();
        }

        private DataTable ReorderTable(DataTable table, params String[] columns)
        {
            if (columns.Length != table.Columns.Count)
                ErrorLoggerDAL.ErrorLog("ReorderTable", this.GetType().Name, Localize("COLUMN_COUNT"));

            for (int i = 0; i < columns.Length; i++)
            {
                table.Columns[columns[i]].SetOrdinal(i);
            }
            return table;
        }
        private object GetDTransactions(int skip = 0, int top = 54)
        {
            List<int> bucketViewID = new List<int>();
            List<long> propertyIds = new List<long>();
            List<string> statusList = new List<string>();
            long playerID = Convert.ToInt64(Session["PlayerId"]);

            var countStatusNoneSelected = lstStatus.Items.Cast<ListItem>().Where(item => item.Selected).Count();
            var countPropertyNoneSelected = lstProperty.Items.Cast<ListItem>().Where(item => item.Selected).Count();

            var bucketSelected = lstBuckets.Items.Cast<ListItem>().Where(item => item.Selected).Count();

            foreach (ListItem bucket in lstBuckets.Items)
            {
                if (bucketSelected == 0 || bucket.Selected)
                {
                    GetBucketViewIds(bucketViewID, bucket);
                }
            }


            string errorString = string.Empty;
            DateTime startDateTime;
            DateTime endDateTime;
            DateTimeOffset startDate = SqlDateTime.MinValue.Value;
            DateTimeOffset endDate = new DateTime(2079, 6, 6);

            if (getGraphDates(out startDateTime, out endDateTime, out errorString))
            {
                startDate = startDateTime;
                endDate = endDateTime;
            }

            long? SelectedOutletID = null;
            if (Convert.ToInt64(ddlOutlet.SelectedValue) != -1)
            {
                SelectedOutletID = Convert.ToInt64(ddlOutlet.SelectedValue);
            }
            if (countStatusNoneSelected > 0)
            {
                foreach (ListItem item in lstStatus.Items)
                {
                    if (item.Selected)
                        statusList.Add(item.Text);
                }
            }
            else
            {
                foreach (ListItem item in lstStatus.Items)
                {
                    statusList.Add(item.Text);
                }

            }

            if (countPropertyNoneSelected > 0)
            {
                foreach (ListItem item in lstProperty.Items)
                {
                    if (item.Selected)
                        propertyIds.Add(Convert.ToInt64(item.Value));
                }
            }
            else
            {
                foreach (ListItem item in lstProperty.Items)
                {
                    propertyIds.Add(Convert.ToInt64(item.Value));
                }
            }


            PlayerTransactionSearchOption playerTransactionSearch = new PlayerTransactionSearchOption()
            {
                BucketViewIds = bucketViewID,
                Status = statusList,
                OutletId = SelectedOutletID,
                PropertyIds = propertyIds,
                FromDTO = startDate,
                ToDTO = endDate,
                Skip = skip,
                Top = top
            };
            object playerTransactions = BucketApiHandler.ApiAccess.GetPlayerTransaction(playerID, playerTransactionSearch);
            return playerTransactions;
        }

        private void GetBucketViewIds(List<int> bucketViewID, ListItem bucket)
        {
            int.TryParse(bucket.Value, out int id);
            bucketViewID.Add(id);
        }

        private bool getGraphDates(out DateTime startDate, out DateTime endDate, out string errorString)
        {
            bool goodDates = true;
            string selValue = ddlDateRange.SelectedValue;
            errorString = string.Empty;

            startDate = new DateTime(1900, 1, 1);
            endDate = DateTime.Now.AddDays(1);
            switch (Convert.ToInt32(ddlDateRange.SelectedValue))
            {
                case (int)DateFilter.PastMonth:
                    startDate = DateTime.Today.AddMonths(-1).Date;
                    break;

                case (int)DateFilter.PastTwoMonths:
                    startDate = DateTime.Today.AddMonths(-2).Date;
                    break;

                case (int)DateFilter.PastThreeMonths:
                    startDate = DateTime.Today.AddMonths(-3).Date;
                    break;

                case (int)DateFilter.PastSixMonths:
                    startDate = DateTime.Today.AddMonths(-6).Date;
                    break;

                case (int)DateFilter.PastYear:
                    startDate = DateTime.Today.AddYears(-1).Date;
                    break;

                case (int)DateFilter.PastTwoYear:
                    startDate = DateTime.Today.AddYears(-2).Date;
                    break;

                case (int)DateFilter.YTD:
                    int year = DateTime.Now.Year;
                    startDate = new DateTime(year, 1, 1).Date;
                    break;

                case (int)DateFilter.Custom:
                    if (!DateTime.TryParseExact(txtStartDate.Text, Date_Format, CultureInfo.InvariantCulture, DateTimeStyles.None, out startDate))
                    {
                        goodDates = false;
                        errorString = Localize("INVALID_STARTDATE_MESS");
                    }
                    else
                    {
                        startDate = startDate.Date;
                    }
                    if (!DateTime.TryParseExact(txtEndDate.Text, Date_Format, CultureInfo.InvariantCulture, DateTimeStyles.None, out endDate))
                    {
                        goodDates = false;
                        errorString = Localize("INVALID_ENDDATE_MESS");
                    }
                    break;

                case (int)DateFilter.MTD:
                    var now = DateTime.Now;
                    startDate = new DateTime(now.Year, now.Month, 1);
                    break;

                default:
                    endDate = DateTime.Now.AddDays(1);
                    break;
            }
            return goodDates;
        }
        private void BindBucketView()
        {
            List<EbBucketViewInfo> extendedBucketViewList = _bucketViewCollection
                                       ?.Where(x => (!x.PrimaryBucketViewId.HasValue || x.PrimaryBucketViewId == 0) &&
                                       !x.Name.Equals(AppConstants.SeededBucket_TierPoints, StringComparison.InvariantCulture) &&
                                       !x.Name.Equals(AppConstants.SeededBucket_UniversalPoints, StringComparison.InvariantCulture)
                                       )?.ToList();

            if (extendedBucketViewList != null && extendedBucketViewList.Any())
            {
                List<EbBucketViewInfo> lstValidBucketViews = ValidateBucketViews(extendedBucketViewList);
                string selectedBucketViewsId = string.Empty;
                lstValidBucketViews.ForEach(item =>
                {
                    selectedBucketViewsId += $"{item.Id},";
                });
                hdnSelectedBucket.Value = selectedBucketViewsId;
                lstBuckets.DataSource = lstValidBucketViews;
                lstBuckets.DataTextField = "DisplayName";
                lstBuckets.DataValueField = "Id";
                lstBuckets.DataBind();

                List<string> bucketViewIds = selectedBucketViewsId.Split(',').ToList();

                if (Request.QueryString["bvId"] != null && int.TryParse(Request.QueryString["bvId"], out int bucketViewId))
                {
                    foreach (ListItem bucket in lstBuckets.Items)
                    {
                        if (bucketViewIds.Any(x => x == bucketViewId.ToString()) && bucket.Value == bucketViewId.ToString())
                        {
                            bucket.Selected = true;
                            break;
                        }
                    }
                }
                else
                {
                    foreach (ListItem bucket in lstBuckets.Items)
                    {
                        if (bucketViewIds.Any(x => x == bucket.Value))
                            bucket.Selected = true;
                        else
                            bucket.Selected = false;
                    }
                }
            }
        }

        private void BindMasterData()
        {
            //BindStatus
            List<Status> lstStatusCollection = new List<Status>();
            lstStatusCollection.Add(new Status { StatusDescription = TransactionType.Redeem.ToString(), StatusValue = "1" });
            lstStatusCollection.Add(new Status { StatusDescription = TransactionType.Issue.ToString(), StatusValue = "2" });
            lstStatusCollection.Add(new Status { StatusDescription = TransactionType.Void.ToString(), StatusValue = "3" });
            lstStatusCollection.Add(new Status { StatusDescription = TransactionType.Expired.ToString(), StatusValue = "4" });
            lstStatusCollection.Add(new Status { StatusDescription = TransactionInitiatorStatusEnum.Purge.ToString(), StatusValue = "5" });
            lstStatusCollection.Add(new Status { StatusDescription = TransactionInitiatorStatusEnum.Recovered.ToString(), StatusValue = "6" });
            lstStatusCollection.OrderBy(x => x.StatusDescription).ToList();
            lstStatus.DataSource = lstStatusCollection;
            lstStatus.DataTextField = "StatusDescription";
            lstStatus.DataValueField = "StatusValue";
            lstStatus.DataBind();

            foreach (ListItem statusItem in lstStatus.Items)
            {
                statusItem.Selected = true;
            }

            //BindProperty
            PropertyManager propertyManager = new PropertyManager();
            List<ATI.Loyalty.Common.Shared.Property> lstPropertyCollection = new List<ATI.Loyalty.Common.Shared.Property>();
            lstPropertyCollection = propertyManager.GetAllProperties(true);
            lstPropertyCollection.OrderBy(x => x.PropertyName).ToList();
            lstProperty.DataSource = lstPropertyCollection;
            lstProperty.DataTextField = "PropertyName";
            lstProperty.DataValueField = "PropertyID";
            lstProperty.DataBind();
            foreach (ListItem propItem in lstProperty.Items)
            {
                propItem.Selected = true;
            }

            //BindOutlet            
            lstProperty_SelectedIndexChanged(null, null);

            txtStartDate.Text = string.Empty;
            txtEndDate.Text = string.Empty;

            BindDateRange();
        }


        private void BindDateRange()
        {
            ddlDateRange.DataSource = Enum.GetValues(typeof(DateFilter))
                                                    .Cast<DateFilter>()
                                                    .ToDictionary(i => (int)i, i => string.Concat(i.ToString().Select(x => Char.IsUpper(x) ? " " + x : x.ToString())));
            ddlDateRange.DataTextField = "Value";
            ddlDateRange.DataValueField = "Key";
            ddlDateRange.DataBind();
            var li = new ListItem { Text = Localize("SELECTDATERANGE"), Value = "-1" };
            ddlDateRange.Items.Insert(0, li);
            ddlDateRange.SelectedValue = Convert.ToString((int)DateFilter.LTD);
        }
        private List<EbBucketViewInfo> ValidateBucketViews(List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> bucketViewsList)
        {
            // Get all active consolidatedbucketviews whoses ny one of the bucket is active/notstarted
            // Get active Defaultbucketviews who not part of consolidated bucket view and their bucket is on active/notstarted state

            List<EbBucketViewInfo> extendedBucketViewList = bucketViewsList;
            List<EbBucketInfo> bucketInfos = BucketApiHandler.ApiAccess.GetAllExtendedBuckets();
            Dictionary<int, List<int>> dictBucketViewBucketMapping = new Dictionary<int, List<int>>(); // bucketid, list<bucketViewid>
            Dictionary<int, bool> dictBucketStatus = new Dictionary<int, bool>(); // bucket and bucektstatus
            var currentPropertyDateTime = WebAppPageHelper.GetPropertyDateTime(Convert.ToInt64(Session["DefaultProp"]));

            bucketInfos.ForEach(bkt =>
            {
                if (!dictBucketStatus.ContainsKey(bkt.ID))
                {
                    dictBucketStatus.Add(bkt.ID, IsBucketValid(bkt, currentPropertyDateTime));
                }
            });
            extendedBucketViewList = BucketViewHelper.PointInTimeBucketViews(extendedBucketViewList);
            var bucketViewsWithValidBuckets = extendedBucketViewList.Where(x => x.BucketInfo.Any(bkt => dictBucketStatus[bkt.Id])).ToList();

            var defaultbucketviews = bucketViewsWithValidBuckets.Where(x => x.IsDefaultBucketView).ToList();
            defaultbucketviews = defaultbucketviews.Where(x => x.BucketInfo.Any(y => !dictBucketViewBucketMapping.ContainsKey(y.Id))).ToList();
            List<long> adGroupList = GetAdGroupList();

            defaultbucketviews = bucketViewsList.CheckBucketViewPermission(defaultbucketviews, adGroupList);

            Session["DefaultBucketView"] = defaultbucketviews;
            return defaultbucketviews.OrderBy(x => x.DisplayName).ToList();
        }
        private string GetFormattedAmount(string symbol, decimal amount, int precision)
        {
            string formattedAmount = string.Empty;
            decimal value = Convert.ToDecimal(amount);
            string decimalFormat = $"F{precision}";
            decimal step = (decimal)Math.Pow(10, Convert.ToDouble(precision));
            value = (Math.Truncate(step * value)) / step;
            formattedAmount = string.Format("{0}{1}", symbol?.ToString() ?? string.Empty, value.ToString(decimalFormat));
            return formattedAmount;
        }
        private bool IsBucketValid(Ati.Buckets.Models.BO.BucketStore.BucketInfo bucketInfo, DateTime currentPropertyDateTime)
        {
            if (bucketInfo == null)
            {
                return false;
            }
            var bucketStatuses = new[] { BucketStatus.Inactive, BucketStatus.Expired, BucketStatus.Active };
            (bool status, _) = BucketInfoHelper.GetMatchedBucketStatus(bucketInfo, bucketStatuses, currentPropertyDateTime);
            return status;
        }

        private List<long> GetAdGroupList()
        {
            List<long> groupList = new List<long>();
            SessionInfo objSessionInfo = new SessionInfo();
            List<ActiveDirectoryGroupInfo> adGroupList = new List<ActiveDirectoryGroupInfo>();
            objSessionInfo = (SessionInfo)Session["UserSessionData"];
            if (objSessionInfo != null)
            {
                AccessControlManager objaccesscontrolmanager = new AccessControlManager();
                DataSet dsADUserGroups = null;
                if (objSessionInfo.GlobalPrivilege == false)
                {
                    StringBuilder sb = (StringBuilder)Session["LoginProperties"];
                    dsADUserGroups = objaccesscontrolmanager.getActiveDirectoryGroupsByPropIdList(sb.ToString());
                    if (objSessionInfo.lstActiveDirGrpInfo != null)
                    {
                        adGroupList = objSessionInfo.lstActiveDirGrpInfo;
                    }
                }
                else
                {
                    dsADUserGroups = objaccesscontrolmanager.getActiveDirectoryGroups();
                    if (dsADUserGroups != null && dsADUserGroups.Tables.Count > 0)
                    {
                        foreach (DataRow row in dsADUserGroups.Tables[0].Rows)
                        {
                            ActiveDirectoryGroupInfo groupInfo = new ActiveDirectoryGroupInfo();
                            groupInfo.GroupId = Convert.ToInt64(row.ItemArray.GetValue(0).ToString());
                            groupInfo.GroupName = row.ItemArray.GetValue(1).ToString();
                            adGroupList.Add(groupInfo);
                        }
                    }
                }
            }

            if (adGroupList != null && adGroupList.Any())
            {
                List<string> lstADGroups = objSessionInfo.ADGroups.ToString().Split(',').ToList();
                if (lstADGroups != null && lstADGroups.Any())
                {
                    foreach (var groupName in lstADGroups)
                    {
                        var adGroup = adGroupList.Where(x => x.GroupName == groupName).FirstOrDefault();
                        if (adGroup != null)
                        {
                            groupList.Add(adGroup.GroupId);
                        }
                    }
                }
            }
            return groupList;
        }
        private void ShowAlert(string message, bool isSuccess, bool isVoid = false, bool isNonComp = false)
        {
            string header = isVoid ? Localize("VOID_DCOMP_HEADER") : Localize("REDEEM_DCOMP_HEADER");
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "AlertBox", "ShowDCompModalPopup('alert', '" + header + "');", true);

            //New Message Box
            ucAlert.ProceedButtonText = ucAlert.CloseButtonText = Globalize("Ok");
            ucAlert.ShowProceedButton = isSuccess;
            ucAlert.ShowCloseButton = !isSuccess;
            ucAlert.HeaderText = header;
            ucAlert.ModalType = isSuccess ? Enums.ModalType.Success : Enums.ModalType.Error;
            ucAlert.BodyText = message;
            ucAlert.ShowMessageBox_AsyncPostback();
            //End Message Box
        }
        protected void ucAlertProceed_Click(object sender, EventArgs e)
        {
            try
            {
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "AlertBox", "reloadPlayerTransactions();", true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }


        /// <summary>
        /// Players the restriction.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="restriction">The restriction.</param>
        /// <param name="overrideRestriction">if set to <c>true</c> [override restriction].</param>
        /// <returns></returns>
        private PlayerRestriction PlayerRestriction(long playerId, long propertyId, Restrictions restriction, bool overrideRestriction)
        {
            _exclusionManager = new ExclusionManager(GlobalConstants.LOYALTYCONNSTRING);
            PlayerRestriction playerRestricted = _exclusionManager.GetPlayerRestriction(propertyId, playerId, restriction, DateTime.Now, overrideRestriction);
            return playerRestricted;
        }


        private void ShowMessage(string message, string header, Enums.ModalType modalType)
        {
            message = message.Replace("'", "\\'");
            ucAlert.ShowProceedButton = true;
            ucAlert.ProceedButtonText = Globalize("Ok");
            ucAlert.HeaderText = header;
            ucAlert.ModalType = modalType;
            ucAlert.BodyText = message;
            ucAlert.ShowMessageBox_AsyncPostback();
            ScriptManager.RegisterStartupScript(Page, this.GetType(), header, "HideDCompModalPopup('redeem');HideDCompModalPopup('void');HideDCompModalPopup('alert');", true);
        }

        private string GetCompAmountFrmToolTip(string toolTip, string currencySymbol)
        {
            string compAmount = string.Empty;

            compAmount = toolTip.Replace("(", string.Empty).Replace(")", string.Empty);

            if (!string.IsNullOrEmpty(currencySymbol))
            {
                compAmount = compAmount.Replace(currencySymbol, string.Empty);
            }

            return compAmount;
        }

        protected void lstProperty_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlOutlet.Items.Clear();
            List<Outlet> ddlOutletList = new List<Outlet>();

            List<long> propId = lstProperty.Items.Cast<ListItem>().Where(item => item.Selected)?.Select(x => Convert.ToInt64(x.Value)).ToList();
            if (propId.Count > 0)
            {
                ddlOutletList = BucketApiHandler.ApiAccess.GetOutletsByFilter(new Ati.Buckets.Models.Messages.Request.GetOutletByFiltersRequestMessage() { PropertyIds = propId.ConvertAll<long?>(i => i), Status = (char?)OutletStatusEnum.Active });
                ddlOutletList = ddlOutletList.OrderBy(x => x.Name).ToList();
            }

            ddlOutletList = ddlOutletList.OrderBy(x => x.Name).ToList();
            ddlOutletList.Insert(0, new Ati.Buckets.Models.BO.Outlet.Outlet { Name = Localize("SELECTOUTLET"), ID = -1 });
            ddlOutlet.DataSource = ddlOutletList;
            ddlOutlet.DataTextField = "Name";
            ddlOutlet.DataValueField = "ID";
            ddlOutlet.DataBind();
        }

        protected void btnPropertyChange_Click(object sender, EventArgs e)
        {
            lstProperty_SelectedIndexChanged(null, null);
        }
        private void ShowInactivePlayerModal(PlayerRestriction playerRestriction, bool merged, bool deceased, bool archived)
        {
            string message = string.Empty;
            if (merged || deceased || archived)
            {
                message = GlobalConstants.FUNCTIONNOTALLOWED;
            }
            else if (playerRestriction.IsRestricted)
            {
                message = string.Format(GlobalConstants.CONFIGURABLE_EXCLUSION_MESSAGE, playerRestriction.ExclusionPlan != null ? playerRestriction.ExclusionPlan.ExclusionPlanName : string.Empty);
            }
            message = message.Replace(GlobalConstants.SINGLE_QUOTE, GlobalConstants.REPLACE_SINGLE_QUOTE);
            string method = string.Format(GlobalConstants.INACTIVE_PLAYER_ERROR_MODAL, Globalize(GlobalResourceKeys.ALERT_KEY), message);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), GlobalResourceKeys.ALERT_KEY, method, true);
        }

        private BucketInfo PrimaryBucketDetail(string bucketDisplayName)
        {
            var primaryBucketId = (from bucketView in _bucketViewCollection
                                   where bucketView.DisplayName.Equals(bucketDisplayName, StringComparison.CurrentCultureIgnoreCase)
                                   from bucket in bucketView.BucketInfo
                                   where bucket.IsPrimaryBucket
                                   select bucket.Id)?.FirstOrDefault();

            var bucketInfo = _bucketInfoCollection.FirstOrDefault(bucket => bucket.ID.Equals(primaryBucketId));
            if(bucketInfo == null)
            {
                return new BucketInfo() { ConversionCurrencySymbol = string.Empty, ConversionRate = 1, DataPrecision = 2};
            }
            return bucketInfo;
        }

        private bool IsNumericBucket(string bucketDisplayName)
        {
            var bucketViewInfo = _bucketViewCollection.Where(x => x.DisplayName.Equals(bucketDisplayName, StringComparison.CurrentCultureIgnoreCase)).FirstOrDefault();
            return (bucketViewInfo != null && bucketViewInfo.BucketInfo != null && bucketViewInfo.BucketTypeId == (int)BucketTypeEnum.Numeric);
        }

        private void SetGridColumnCompValue(GridViewRowEventArgs e, decimal compAmount)
        {
            string bucketName = e.Row.Cells[(int)RowIndex.Bucket].ToolTip;
            string interfaceName = e.Row.Cells[(int)RowIndex.InterfaceName].Text;
            bool isConversionRequired = interfaceName.IsIn(InterfacesEnum.OasisLoyaltyWeb.GetDescription(),
                                                InterfacesEnum.LoyaltyLite.GetDescription(),
                                                InterfacesEnum.MassImport.GetDescription());
            bool isNumericBucket = IsNumericBucket(bucketName);
            bool isNegativeAmount = compAmount < 0;
            if (isNumericBucket && isConversionRequired)
            {
                decimal actualValue;
                var bucketInfo = PrimaryBucketDetail(bucketName);

                actualValue = Convert.ToDecimal(isNegativeAmount ? compAmount * bucketInfo.ConversionRate * -1 : compAmount * bucketInfo.ConversionRate);
                string formattedValue = GetFormattedAmount(bucketInfo.ConversionCurrencySymbol ?? string.Empty, actualValue, bucketInfo.DataPrecision);
                e.Row.Cells[(int)RowIndex.CompValue].ToolTip = isNegativeAmount ? "(" + formattedValue + ")" : formattedValue;
                formattedValue = formattedValue.Length > 10 ? formattedValue.Substring(0, 10) + "..." : formattedValue;
                e.Row.Cells[(int)RowIndex.CompValue].Text = isNegativeAmount ? "(" + formattedValue + ")" : formattedValue;
                e.Row.Cells[(int)RowIndex.CompValue].ForeColor = isNegativeAmount ? Color.Red : Color.Black;
            }
            else if(isNumericBucket)
            {
                e.Row.Cells[(int)RowIndex.CompValue].Text = e.Row.Cells[(int)RowIndex.CompValue].ToolTip = Localize("NotApplicableText");
            }
            else
            {
                e.Row.Cells[(int)RowIndex.CompValue].Text = e.Row.Cells[(int)RowIndex.CompAmount].Text;
                e.Row.Cells[(int)RowIndex.CompValue].ToolTip = e.Row.Cells[(int)RowIndex.CompAmount].ToolTip;
                e.Row.Cells[(int)RowIndex.CompValue].ForeColor = isNegativeAmount ? Color.Red : Color.Black;
            }
        }

        [WebMethod]
        public static string GetFormattedAmount(string currency, string amount, string precision)
        {
            string redeemedAmount = CurrencyHelper.GetFormattedAmount(currency, Convert.ToDecimal(amount), Convert.ToInt32(precision));
            HttpContext.Current.Session["RedeemedAmount"] = redeemedAmount;
            return redeemedAmount;
        }
    }
}

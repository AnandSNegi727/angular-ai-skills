using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlTypes;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Ati.Buckets.Models.BO;
using Ati.Buckets.Models.BO.Comp;
using Ati.Buckets.Models.BO.Outlet;
using Ati.Buckets.Models.Enums;
using Ati.Buckets.Models.SearchOptions;
using ATI.Loyalty.Common.Business.Manager.Class;
using ATI.Loyalty.Common.Business.Manager.Interface;
using BUSINESS.DAL;
using BUSINESS.Enums;
using BUSINESS.Manager;
using BUSINESS.Utility;
using Entity;
using Excel.Log.Logger;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.WebApp.App_Constants;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utils;
using Newtonsoft.Json;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Enum;
using static ATI.Loyalty.Common.Shared.CoreCommonEnums;
using EbBucketInfo = Ati.Buckets.Models.BO.BucketStore.BucketInfo;
using EbBucketViewInfo = Ati.Buckets.Models.BO.BucketView.BucketViewInfo;
using TransactionType = Entity.Enums.TransactionType;
using OutletStatusEnum = ATI.Loyalty.Common.Shared.BucketApiEnums.OutletStatus;
using System.Web.Services;
using BUSINESS.Utitlity;
using System.Web;
using ATI.Loyalty.Rewards.DAL.ActivityEvents;

namespace ATI.Loyalty.WebApp
{
    public partial class DashboardPlayerTransaction : BasePage
    {
        private const string BASEPOINT = "BasePoint";
        private const string BASECOMPS = "BaseComps";
        private const string BASETIERPOINTS = "BaseTierPoints";
        private const string KIOSK = "Kiosk-";
        private const string DATE_FORMAT = "MM/dd/yyyy";
        public const string INSIDE_PARENTHESIS_REGEX = @"\(([^)]+)\)";
        private const string DECEASED = "Deceased";
        private const string DAP = "DAP";
        private const string MERGEPLAYER = "MergePlayer";
        private const string COMP_REDEEM_MSG = "Comp {0} has been redeemed for {1} for Player Id {2}";
        private const string sharedAmountmsg = " This amount also includes the comp balance issued from group shared balance.";
        private static Dictionary<int, bool> dictBucketViewIsCompMapping = new Dictionary<int, bool>();
        private GroupPermissionInfo objGroupPermission;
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
                if (Session[DECEASED] != null)
                {
                    return (bool)Session[DECEASED];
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
                Session[DECEASED] = value;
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
                if (Session[MERGEPLAYER] == null) return false;
                return (bool)Session[MERGEPLAYER];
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

        private long PlayerId
        {
            get
            {
                return Convert.ToInt64(Session["PlayerId"]);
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
        private bool _isNumericBucket
        {
            get
            {
                return (ViewState["isNumericBucket"] != null) ? (bool)ViewState["isNumericBucket"] : false;
            }
            set
            {
                ViewState["isNumericBucket"] = value;
            }
        }
        private decimal _numericBucketCoversionRate
        {
            get
            {
                return (ViewState["numericBucketCoversionRate"] != null) ? (decimal)ViewState["numericBucketCoversionRate"] : 1;
            }
            set
            {
                ViewState["numericBucketCoversionRate"] = value;
            }
        }
        private string _numericBucketCurrencySymbol
        {
            get
            {
                return (ViewState["numericBucketCurrencySymbol"] != null) ? (string)ViewState["numericBucketCurrencySymbol"] : string.Empty;
            }
            set
            {
                ViewState["numericBucketCurrencySymbol"] = value;
            }
        }

        private long _groupTransactionID
        {
            get
            {
                return Convert.ToInt64(ViewState["groupTransactionID"]) > 0 ? Convert.ToInt64(ViewState["groupTransactionID"]) : 0;
            }
            set
            {
                ViewState["groupTransactionID"] = value;
            }
        }

        private decimal _groupTransactionAmount
        {
            get
            {
                return (ViewState["groupTransactionAmount"] != null) ? (decimal)ViewState["groupTransactionAmount"] : 1;
            }
            set
            {
                ViewState["groupTransactionAmount"] = value;
            }
        }

        private List<EbBucketInfo> _bucketInfoCollection => BucketApiHandler.ApiAccess.GetAllExtendedBuckets();
        private List<EbBucketViewInfo> _bucketViewCollection => BucketApiHandler.ApiAccess.GetAllBucketViews();


        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session[GlobalConstants.PLAYERID] == null)
            {
                Response.Redirect("Home.aspx", true);
            }
            if (this.ValidatePageOnInitialization("VIEWPLAYERBUCKETTRANSACTION", "PLAYER TRANSACTIONS", ref _objSessionInfoPage, ref objGroupPermission, CommonPopup))
            {
                if (!IsPostBack)
                {
                    Session["PlayerCompTransactions"] = null;
                    Session["PlayerNonCompTransactions"] = null;
                    Session[DAP] = null;
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "StopParent", "StopParent();", true);
                    dictBucketViewIsCompMapping = new Dictionary<int, bool>();
                    BindBucketView();
                    BindMasterData();
                    BindGrids();
                }
            }
            //make it out from postback bcz of void and redeem need permission while grid binding
            if (Session["GROUPPERMISSIONS"] != null)
            {
                objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
            }
        }

        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }
        private void BindMasterData()
        {
            //BindStatus
            List<Status> lstStatusCollection = new List<Status>();
            lstStatusCollection.Add(new Status { StatusDescription = TransactionType.Adjustment.ToString(), StatusValue = "1" });
            lstStatusCollection.Add(new Status { StatusDescription = TransactionType.Redeem.ToString(), StatusValue = "2" });
            lstStatusCollection.Add(new Status { StatusDescription = TransactionType.Reward.ToString(), StatusValue = "3" });
            lstStatusCollection.Add(new Status { StatusDescription = TransactionType.Issue.ToString(), StatusValue = "4" });
            lstStatusCollection.Add(new Status { StatusDescription = TransactionType.Void.ToString(), StatusValue = "5" });
            lstStatusCollection.Add(new Status { StatusDescription = TransactionType.Expired.ToString(), StatusValue = "6" });
            lstStatusCollection.Add(new Status { StatusDescription = TransactionType.CEPIn.GetDisplayName(), StatusValue = "7" });
            lstStatusCollection.Add(new Status { StatusDescription = TransactionType.Deposit.GetDisplayName(), StatusValue = "8" });
            lstStatusCollection.Add(new Status { StatusDescription = TransactionInitiatorStatusEnum.Purge.ToString(), StatusValue = "9" });
            lstStatusCollection.Add(new Status { StatusDescription = TransactionInitiatorStatusEnum.Return.ToString(), StatusValue = "10" });
            lstStatusCollection.Add(new Status { StatusDescription = TransactionInitiatorStatusEnum.Available.ToString(), StatusValue = "11" });
            lstStatusCollection.Add(new Status { StatusDescription = TransactionInitiatorStatusEnum.Rollover.ToString(), StatusValue = "12" });
            lstStatusCollection.Add(new Status { StatusDescription = TransactionInitiatorStatusEnum.Recovered.ToString(), StatusValue = "13" });
            lstStatusCollection.OrderBy(x => x.StatusDescription).ToList();

            lstStatus.DataSource = lstStatusCollection;
            lstStatus.DataTextField = "StatusDescription";
            lstStatus.DataValueField = "StatusValue";
            lstStatus.DataBind();
            foreach (ListItem bucket in lstStatus.Items)
            {
                bucket.Selected = true;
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

            foreach (ListItem bucket in lstProperty.Items)
            {
                bucket.Selected = true;
            }

            //BindOutlet            
            OutletBtn_Click(null, null);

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
            var li = new ListItem { Text = "--Select Date Range--", Value = "-1" };
            ddlDateRange.Items.Insert(0, li);
            ddlDateRange.SelectedValue = Convert.ToString((int)DateFilter.LTD);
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
                    if (!DateTime.TryParseExact(txtStartDate.Text, DATE_FORMAT, CultureInfo.InvariantCulture, DateTimeStyles.None, out startDate))
                    {
                        goodDates = false;
                        errorString = "Invalid Start Date. Please use MM/DD/YYYY";
                    }
                    else
                    {
                        startDate = startDate.Date;
                    }
                    if (!DateTime.TryParseExact(txtEndDate.Text, DATE_FORMAT, CultureInfo.InvariantCulture, DateTimeStyles.None, out endDate))
                    {
                        goodDates = false;
                        errorString = "Invalid End Date. Please use MM/DD/YYYY";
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

        private void BindGrids()
        {
            Session["PlayerCompTransactions"] = null;
            Session["PlayerNonCompTransactions"] = null;
            if (!string.IsNullOrEmpty(ddlBucketType.SelectedValue))
            {
                int id = Convert.ToInt32(ddlBucketType.SelectedValue);
                if (dictBucketViewIsCompMapping != null)
                {
                    var dict = dictBucketViewIsCompMapping.Where(x => x.Key == id).FirstOrDefault();
                    if (dict.Value)
                    {
                        var bucketViewInfo = _bucketViewCollection.Where(x => x.Id == id).FirstOrDefault();
                        ViewState["isNumericBucket"] = ViewState["numericBucketCoversionRate"] = ViewState["numericBucketCurrencySymbol"] = null;
                        if (bucketViewInfo != null && bucketViewInfo.BucketInfo != null && bucketViewInfo.BucketTypeId == (int)BucketTypeEnum.Numeric)
                        {
                            _isNumericBucket = true;
                            var primaryBucketId = (from bucket in bucketViewInfo.BucketInfo
                                                   where bucket.IsPrimaryBucket
                                                   select bucket.Id)?.FirstOrDefault();
                            var bucketInfo = _bucketInfoCollection.FirstOrDefault(bucket => bucket.ID.Equals(primaryBucketId));
                            if (bucketInfo != null)
                            {
                                _numericBucketCoversionRate = bucketInfo.ConversionRate ?? 1;
                                _numericBucketCurrencySymbol = bucketInfo.ConversionCurrencySymbol;
                            }
                        }
                        else
                        {
                            _isNumericBucket = false;
                            _numericBucketCoversionRate = 1;
                            _numericBucketCurrencySymbol = string.Empty;
                        }
                        CompGrid.Visible = true;
                        NonCompGrid.Visible = false;
                        BindCompDataGrid();
                    }
                    else
                    {
                        CompGrid.Visible = false;
                        NonCompGrid.Visible = true;
                        BindNonCompDataGrid();
                    }
                }
            }
            else
            {
                CompGrid.Visible = false;
                NonCompGrid.Visible = true;
                List<PlayerNonCompTransaction> lstPLayerNonComp = new List<PlayerNonCompTransaction>();
                playerTransactionsGrid_NonComp.DataSource = lstPLayerNonComp;
                playerTransactionsGrid_NonComp.DataBind();
            }
        }

        private void BindNonCompDataGrid(int skip = 0, bool skipDataCall = false)
        {
            List<PlayerNonCompTransaction> lstPLayerNonComp = new List<PlayerNonCompTransaction>();
            if (!skipDataCall)
            {
                object playerTransactions = GetPlayerTransactions(skip);
                if (playerTransactions != null)
                {
                    List<PlayerNonCompTransaction> playerNonCompTransactions = JsonConvert.DeserializeObject<List<PlayerNonCompTransaction>>(playerTransactions.ToString());
                    if (playerNonCompTransactions != null && playerNonCompTransactions.Any())
                    {
                        lstPLayerNonComp.AddRange(playerNonCompTransactions);
                    }
                }
            }
            List<EbBucketViewInfo> bucketViewInfo = Session["DefaultBucketView"] as List<EbBucketViewInfo>;
            var info = bucketViewInfo.Where(x => x.Id == Convert.ToInt32(ddlBucketType.SelectedValue)).FirstOrDefault();
            if (info != null)
            {
                playerTransactionsGrid_NonComp.Columns[3].Visible = !info.IsDefaultBucketView;
            }

            TimeZoneInfo localZone = null;
            if (base.Session["TimeZone"] != null)
            {
                localZone = TimeZoneInfo.FindSystemTimeZoneById(base.Session["TimeZone"].ToString());
            }

            foreach (var playerNonComp in lstPLayerNonComp)
            {
                playerNonComp.Amount = Convert.ToDecimal(GetFormattedAmount(null, playerNonComp.Amount, playerNonComp.DataPrecision));
                playerNonComp.Value = Convert.ToDecimal(GetFormattedAmount(null, playerNonComp.Value, playerNonComp.DataPrecision));
                if (localZone != null)
                {
                    playerNonComp.TransactionDateTime = TimeZoneInfo.ConvertTimeFromUtc(Convert.ToDateTime(playerNonComp.TransactionDTO.UtcDateTime), localZone);
                }
                else
                {
                    playerNonComp.TransactionDateTime = playerNonComp.TransactionDTO.UtcDateTime.ToLocalTime();
                }
                if (playerNonComp.Status.Equals(TransactionType.Void.ToString(), StringComparison.InvariantCultureIgnoreCase))
                {
                    playerNonComp.Amount = playerNonComp.Amount * -1;
                    playerNonComp.Value = playerNonComp.Value * -1;
                }

                ModifyTransactionInformation(playerNonComp);

            }
            if (Session["PlayerNonCompTransactions"] != null)
            {
                lstPLayerNonComp.AddRange((List<PlayerNonCompTransaction>)Session["PlayerNonCompTransactions"]);
            }
            Session["PlayerNonCompTransactions"] = lstPLayerNonComp;
            playerTransactionsGrid_NonComp.DataSource = lstPLayerNonComp;
            playerTransactionsGrid_NonComp.DataBind();
        }

        private void BindCompDataGrid(int skip = 0, bool skipDataCall = false)
        {
            List<PlayerCompTransaction> lstPLayerComp = new List<PlayerCompTransaction>();
            if (!skipDataCall)
            {
                object playerTransactions = GetPlayerTransactions(skip);
                if (playerTransactions != null)
                {
                    List<PlayerCompTransaction> playerCompTransactions = JsonConvert.DeserializeObject<List<PlayerCompTransaction>>(playerTransactions.ToString());
                    if (playerCompTransactions != null && playerCompTransactions.Any())
                    {
                        lstPLayerComp.AddRange(playerCompTransactions);
                    }
                }
            }
            List<EbBucketViewInfo> bucketViewInfo = Session["DefaultBucketView"] as List<EbBucketViewInfo>;
            var info = bucketViewInfo.Where(x => x.Id == Convert.ToInt32(ddlBucketType.SelectedValue)).FirstOrDefault();
            if (info != null)
            {
                if (info.IsDefaultBucketView)
                {
                    playerTransactionsGrid_Comp.Columns[2].Visible = false;
                }
                else
                {
                    playerTransactionsGrid_Comp.Columns[2].Visible = true;
                }
            }
            TimeZoneInfo localZone = null;
            if (base.Session["TimeZone"] != null)
            {
                localZone = TimeZoneInfo.FindSystemTimeZoneById(base.Session["TimeZone"].ToString());
            }
            foreach (var playerComp in lstPLayerComp)
            {
                playerComp.BalanceCompAmount = playerComp.CompAmount;
                playerComp.CompAmount = Convert.ToDecimal(GetFormattedAmount(null, playerComp.CompAmount, playerComp.DataPrecision));
                if (localZone != null)
                {
                    playerComp.TransactionDateTime = TimeZoneInfo.ConvertTimeFromUtc(Convert.ToDateTime(playerComp.TransactionDTO.UtcDateTime), localZone);
                }
                else
                {
                    playerComp.TransactionDateTime = playerComp.TransactionDTO.UtcDateTime.ToLocalTime();
                }

                if (playerComp.Status.ToUpper() == TransactionType.Issue.ToString().ToUpper())
                {
                    playerComp.CompAmount = Math.Abs(playerComp.CompAmount);
                }
                else if (playerComp.Status.ToUpper() == TransactionType.Void.ToString().ToUpper())
                {
                    playerComp.CompAmount = playerComp.CompAmount * -1;
                }
                else if (playerComp.Status.ToUpper() == TransactionType.Redeem.ToString().ToUpper())
                {
                    playerComp.CompAmount = playerComp.CompAmount;
                }

                ModifyTransactionInformation(playerComp);
            }
            if (Session["PlayerCompTransactions"] != null)
            {
                lstPLayerComp.AddRange((List<PlayerCompTransaction>)Session["PlayerCompTransactions"]);
            }
            Session["PlayerCompTransactions"] = lstPLayerComp;
            playerTransactionsGrid_Comp.DataSource = lstPLayerComp;
            playerTransactionsGrid_Comp.DataBind();
        }

        private void ModifyTransactionInformation(PlayerTransaction playerTransaction)
        {
            bool isDownloadTransactionType = !string.IsNullOrWhiteSpace(playerTransaction.TransactionType) && playerTransaction.TransactionType.ToUpper() == TransactionType.CEPIn.GetDisplayName().ToUpper();
            if ((!string.IsNullOrWhiteSpace(playerTransaction.TransactionType) && playerTransaction.TransactionType.Equals(TransactionType.Reward.ToString(), StringComparison.InvariantCultureIgnoreCase)) ||
                                                                (!string.IsNullOrWhiteSpace(playerTransaction.InterfaceName) && playerTransaction.InterfaceName.IsIn(InterfacesEnum.Kiosk.ToString(), InterfacesEnum.MassImport.GetDescription())))
            {
                playerTransaction.UserName = playerTransaction.InterfaceName;
            }
            if (string.IsNullOrWhiteSpace(playerTransaction.ApprovedBy))
            {
                playerTransaction.ApprovedBy = Localize("NotApplicableText");
            }
            if (!string.IsNullOrWhiteSpace(playerTransaction.TransactionInitiatorStatusName))
            {
                playerTransaction.TransactionType = isDownloadTransactionType ? playerTransaction.TransactionType :
                                                    GetTransactionType(playerTransaction);

                playerTransaction.Status = isDownloadTransactionType && playerTransaction.Status.Equals(TransactionInitiatorStatusEnum.Redeem.ToString(), StringComparison.InvariantCultureIgnoreCase) ? Localize("NotApplicableText") : playerTransaction.TransactionInitiatorStatusName;
            }
            else if (!string.IsNullOrWhiteSpace(playerTransaction.TransactionInitiator) && playerTransaction.TransactionInitiator.ToUpper() == TransactionInitiatorsEnum.TierBonus.GetDescription().ToUpper())
            {
                playerTransaction.TransactionType = playerTransaction.TransactionInitiator;
                playerTransaction.Status = Localize("NotApplicableText");
            }
            else
            {
                playerTransaction.Status = isDownloadTransactionType ? Localize("NotApplicableText") : playerTransaction.TransactionInitiator;
            }
        }

        private string GetTransactionType(PlayerTransaction playerTransaction)
        {
            string transactionType = playerTransaction.TransactionInitiator;

            //In case of TransactionType.Mobility
            if (playerTransaction.InterfaceName.Equals(InterfacesEnum.Mobility.ToString(), StringComparison.InvariantCultureIgnoreCase)
                && playerTransaction.TransactionInitiatorStatusName.Equals(GlobalConstants.VOID, StringComparison.InvariantCultureIgnoreCase)
                && playerTransaction.TransactionType.Equals(TransactionType.Reward.ToString(), StringComparison.CurrentCultureIgnoreCase))
            {
                transactionType = TransactionType.Reward.ToString();
            }

            return transactionType;
        }

        private object GetPlayerTransactions(int skip = 0, int top = 54)
        {
            bool IsComp = false;
            long playerID = Convert.ToInt64(Session["PlayerId"]);
            List<int> bucketViewID = new List<int>();
            bucketViewID.Add(Convert.ToInt32(ddlBucketType.SelectedValue));
            string errorString = string.Empty;
            DateTime startDateTime;
            DateTime endDateTime;
            DateTimeOffset startDate = SqlDateTime.MinValue.Value;
            DateTimeOffset endDate = new DateTime(2079, 6, 6);

            List<string> statusList = new List<string>();
            List<long> propertyList = new List<long>();

            if (getGraphDates(out startDateTime, out endDateTime, out errorString))
            {
                startDate = startDateTime;
                endDate = endDateTime;
            }

            if (dictBucketViewIsCompMapping != null)
            {
                var dict = dictBucketViewIsCompMapping.Where(x => bucketViewID.Contains(x.Key)).FirstOrDefault();
                IsComp = dict.Value;
            }
            long? SelectedOutletID = null;

            if (Convert.ToInt64(ddlOutlet.SelectedValue) != -1)
            {
                SelectedOutletID = Convert.ToInt64(ddlOutlet.SelectedValue);
            }

            var countStatusNoneSelected = lstStatus.Items.Cast<ListItem>().Where(item => item.Selected).Count();
            var countPropertyNoneSelected = lstProperty.Items.Cast<ListItem>().Where(item => item.Selected).Count();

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
                        propertyList.Add(Convert.ToInt64(item.Value));
                }
            }
            else
            {
                foreach (ListItem item in lstProperty.Items)
                {
                    propertyList.Add(Convert.ToInt64(item.Value));
                }
            }

            PlayerTransactionSearchOption playerTransactionSearch = new PlayerTransactionSearchOption()
            {
                BucketViewIds = bucketViewID,
                Status = statusList,
                OutletId = SelectedOutletID,
                PropertyIds = propertyList,
                FromDTO = startDate,
                ToDTO = endDate,
                Skip = skip,
                Top = top
            };
            object playerTransactions = BucketApiHandler.ApiAccess.GetPlayerTransaction(playerID, playerTransactionSearch);
            return playerTransactions;
        }

        private void BindBucketView()
        {
            // Primary bucket view id
            List<EbBucketViewInfo> extendedBucketViewList = _bucketViewCollection
                                       ?.Where(x => (!x.PrimaryBucketViewId.HasValue || x.PrimaryBucketViewId == 0) &&
                                       !x.Name.Equals(AppConstants.SeededBucket_TierPoints, StringComparison.InvariantCulture) &&
                                       !x.Name.Equals(AppConstants.SeededBucket_UniversalPoints, StringComparison.InvariantCulture)
                                       )?.ToList();

            if (extendedBucketViewList != null && extendedBucketViewList.Any())
            {
                List<EbBucketViewInfo> lstValidBucketViews = ValidateBucketViews(extendedBucketViewList);
                ddlBucketType.DataSource = lstValidBucketViews;
                ddlBucketType.DataTextField = "DisplayName";
                ddlBucketType.DataValueField = "Id";
                ddlBucketType.DataBind();
            }

            if (Request.QueryString["bvId"] != null
                && int.TryParse(Request.QueryString["bvId"], out int bucketViewId))
            {
                if (extendedBucketViewList.Any(ex => ex.Id.Equals(bucketViewId)))
                {
                    ddlBucketType.SelectedValue = bucketViewId.ToString(); ;
                }
            }
        }

        protected void ddlBucketType_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblSearchStatus.Text = string.Empty;
            if (int.TryParse(ddlBucketType.SelectedValue, out int bvId) && bvId != 0)
            {
                var url = $"DashboardPlayerTransaction.aspx?UPlayerId={UniversalPlayerID}&PlayerId={PlayerId}&bvId={bvId}";
                Response.Redirect(url, false);
            }
            //playerTransactionsGrid_Comp.SelectedIndex = -1;
            //playerTransactionsGrid_NonComp.SelectedIndex = -1;
            //BindMasterData();
            //BindGrids();
        }

        protected void btnViewDetail_Click(object sender, EventArgs e)
        {
            string header = Localize("VIEW_DETAIL_HEADER");
            int id = Convert.ToInt32(ddlBucketType.SelectedValue);
            LinkButton linkButton = (LinkButton)sender;
            GridViewRow selectedRow = (GridViewRow)linkButton.NamingContainer;

            if (dictBucketViewIsCompMapping != null)
            {
                var dict = dictBucketViewIsCompMapping.Where(x => x.Key == id).FirstOrDefault();
                if (dict.Value)
                {
                    if (selectedRow != null)
                    {
                        Label lbl = selectedRow.FindControl("lblTransactionID") as Label;
                        long transactionID = Convert.ToInt64(lbl.ToolTip);
                        object playerTransactionDetail = BucketApiHandler.ApiAccess.GetPlayerTransactionDetail(transactionID, dict.Value);
                        List<PlayerCompTransactionDetail> detail = JsonConvert.DeserializeObject<List<PlayerCompTransactionDetail>>(playerTransactionDetail.ToString());
                        BindCompModal(detail[0], selectedRow);
                        ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowCompModal('" + header + "');", true);
                        upCompModal.Update();
                    }
                }
                else
                {
                    if (selectedRow != null)
                    {
                        Label lbl = selectedRow.FindControl("lblTransID") as Label;
                        long transactionID = Convert.ToInt64(lbl.ToolTip);
                        object playerTransactionDetail = BucketApiHandler.ApiAccess.GetPlayerTransactionDetail(transactionID, dict.Value);
                        List<PlayerNonCompTransactionDetail> detail = JsonConvert.DeserializeObject<List<PlayerNonCompTransactionDetail>>(playerTransactionDetail.ToString());
                        BindNonCompModal(detail[0], selectedRow);
                        ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowNonCompModal('" + header + "');", true);
                        upNonCompModal.Update();
                    }
                }
            }
        }

        protected void btnRedeemComp_Click(object sender, EventArgs e)
        {
            try
            {
                Session["RedeemedAmount"] = null;
                lblRedeemError.Text = string.Empty;
                LinkButton linkButton = (LinkButton)sender;
                GridViewRow selectedRow = (GridViewRow)linkButton.NamingContainer;

                PlayerRestriction playerRestriction = PlayerRestriction(PlayerId, PropertyId, Restrictions.RedeemComp, objGroupPermission.DAPOVERRIDE);
                if (playerRestriction.IsRestricted || _Deceased || Merge || Archived)
                {
                    ShowInactivePlayerModal(playerRestriction, Merge, _Deceased, Archived);
                    return;
                }
                else
                {
                    GridViewRow viewRow = playerTransactionsGrid_Comp.SelectedRow;
                    Label lbl = selectedRow.FindControl("lblTransactionID") as Label;
                    Label lblCompValue = selectedRow.FindControl("lblCompValue") as Label;
                    Label lblActualCompValue = selectedRow.FindControl("lblActualCompValue") as Label;
                    var hdnGridCurrencySymbol = selectedRow.FindControl("hdnCurrencySymbol") as HiddenField;
                    var hdnGridCompAmount = selectedRow.FindControl("hdnCompAmount") as HiddenField;
                    var hdnGridDataPrecision = selectedRow.FindControl("hdnDataPrecision") as HiddenField;
                    var hdnGridInterfaceName = selectedRow.FindControl("hdnInterfaceName") as HiddenField;

                    long transactionID = Convert.ToInt64(lbl.ToolTip);
                    object playerTransactionDetail = BucketApiHandler.ApiAccess.GetPlayerTransactionDetail(transactionID, true);
                    List<PlayerCompTransactionDetail> detail = JsonConvert.DeserializeObject<List<PlayerCompTransactionDetail>>(playerTransactionDetail.ToString());

                    if (detail != null)
                    {
                        decimal totalCompvalue = decimal.Parse(hdnGridCompAmount.Value);
                        long GroupTransactionId = 0;
                        decimal amount = 0;
                        TransactionDAL transactionDAL = new TransactionDAL();
                        (GroupTransactionId, amount) = transactionDAL.GetTransactionToVoid(null, transactionID);
                        if (GroupTransactionId > 0)
                        {
                            totalCompvalue = decimal.Parse(hdnGridCompAmount.Value) + Math.Abs(amount);
                            lblCompValue.ToolTip = hdnGridCurrencySymbol.Value + totalCompvalue.ToString();

                        }
                        hdnTransactionID.Value = transactionID.ToString();
                        hdnRedeemCompItem.Value = detail.FirstOrDefault().CompItem;
                        lblRedeemCompItem.Text = string.Format(Localize("MSG_REDEEM_DESCRIPTION"), detail.FirstOrDefault().CompItem, UniversalPlayerID);
                        if (GroupTransactionId > 0)
                            lblRedeemCompItem.Text += sharedAmountmsg;
                        txtrCompValue.Text = lblCompValue.ToolTip;
                        txtAmounttoRedeem.Text = lblCompValue.ToolTip;
                        if (_isNumericBucket && lblActualCompValue.ToolTip != Localize("NotApplicableText"))
                        {
                            lblActualIssueCompValue.Visible = lblActualAmountToRedeem.Visible = true;
                            lblActualIssueCompValue.Text = lblActualAmountToRedeem.Text = lblActualCompValue.ToolTip;
                        }
                        else
                        {
                            lblActualIssueCompValue.Visible = lblActualAmountToRedeem.Visible = false;
                            lblActualIssueCompValue.Text = lblActualAmountToRedeem.Text = string.Empty;
                        }
                        hdnRedeemCurSymbol.Value = hdnGridCurrencySymbol.Value;
                        hdnRedeemDataPrecision.Value = hdnGridDataPrecision.Value;
                        hdnRedeemCompValue.Value = totalCompvalue.ToString();
                        if (!string.IsNullOrWhiteSpace(hdnGridInterfaceName.Value) &&
                                                hdnGridInterfaceName.Value.IsIn(InterfacesEnum.OasisLoyaltyWeb.GetDescription(),
                                                InterfacesEnum.LoyaltyLite.GetDescription(),
                                                InterfacesEnum.MassImport.GetDescription()))
                        {
                            hdnRedeemCoversionRate.Value = Convert.ToString(_numericBucketCoversionRate);

                        }
                        else
                        {
                            hdnRedeemCoversionRate.Value = "1";
                        }
                        hdnRedeemNumericCurrency.Value = _numericBucketCurrencySymbol;
                    }

                    ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowCompModalPopup('redeem', '" + Localize("REDEEM_COMP_HEADER") + "');", true);
                    pnlRedeemCompModalPopup.Update();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        protected void btnRedeemOK_Click(object sender, EventArgs e)
        {
            try
            {
                int.TryParse(ddlBucketType.SelectedValue, out int bucketViewId);
                long.TryParse(hdnTransactionID.Value, out long transactionId);

                if (IsValidRedeemComp())
                {
                    long GroupTransactionId = 0;
                    decimal groupCompValue = 0;
                    TransactionDAL transactionDAL = new TransactionDAL();
                    (GroupTransactionId, groupCompValue) = transactionDAL.GetTransactionToVoid(null, transactionId);

                    groupCompValue = Math.Abs(groupCompValue);

                    btnRedeemOK.Enabled = false;
                    decimal.TryParse(hdnRedeemCompValue.Value, out decimal totalCompValue);
                    decimal amountToRedeem = 0;
                    if (!string.IsNullOrEmpty(hdnRedeemCurSymbol.Value)
                        && txtAmounttoRedeem.Text.Contains(hdnRedeemCurSymbol.Value))
                    {
                        decimal.TryParse(txtAmounttoRedeem.Text.Replace(hdnRedeemCurSymbol.Value, string.Empty), out amountToRedeem);
                    }
                    else
                    {
                        decimal.TryParse(txtAmounttoRedeem.Text, out amountToRedeem);
                    }
                    decimal groupReversalAmount = groupCompValue - amountToRedeem > 0 ? groupCompValue - amountToRedeem : 0;
                    decimal bucketReversalAmount = 0;
                    if (groupReversalAmount > 0)
                    {
                        bucketReversalAmount = totalCompValue - groupCompValue;
                    }
                    else
                    {
                        bucketReversalAmount = totalCompValue - amountToRedeem;
                    }

                    var redeem = new CompIssueReversal()
                    {
                        Amount = bucketReversalAmount,
                        BucketViewId = bucketViewId,
                        DefaultPropertyId = PropertyId,
                        InterfaceId = Ati.Buckets.Models.Enums.InterfacesEnum.OasisLoyaltyWeb,
                        OverrideTypeId = null,
                        ParentTransactionId = transactionId,
                        PlayerId = PlayerId,
                        UserId = SessionUserId,
                        TransactionInitiator = Ati.Buckets.Models.Enums.TransactionInitiatorsEnum.CompItem
                    };

                    var result = BucketApiHandler.ApiAccess.RedeemComp(redeem);


                    bool groupSuccess = true;
                    string groupmessage = string.Empty;

                    if (GroupTransactionId > 0)
                    {
                        var groupredeem = new CompIssueReversal()
                        {
                            Amount = groupReversalAmount,
                            BucketViewId = bucketViewId,
                            DefaultPropertyId = PropertyId,
                            InterfaceId = Ati.Buckets.Models.Enums.InterfacesEnum.OasisLoyaltyWeb,
                            OverrideTypeId = null,
                            ParentTransactionId = GroupTransactionId,
                            PlayerId = PlayerId,
                            UserId = SessionUserId,
                            TransactionInitiator = Ati.Buckets.Models.Enums.TransactionInitiatorsEnum.CompItem,
                            GroupTranReversal = true
                        };
                        (groupSuccess, groupmessage) = BucketApiHandler.ApiAccess.RedeemComp(groupredeem);

                    }
                    if (result.Item1 && groupSuccess)
                    {
                        string redeemAmount = Session["RedeemedAmount"] != null ? Convert.ToString(Session["RedeemedAmount"]) : lblActualAmountToRedeem.Text;
                        string message = string.Format(COMP_REDEEM_MSG, hdnRedeemCompItem.Value, (_isNumericBucket && !string.IsNullOrEmpty(lblActualIssueCompValue.Text) ? redeemAmount : txtAmounttoRedeem.Text), UniversalPlayerID);
                        ShowAlert(message, result.Item1);
                    }
                    else
                    {
                        lblRedeemError.Text = string.IsNullOrEmpty(result.Item2) ? groupmessage : result.Item2;
                        btnRedeemOK.Enabled = true;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
                lblRedeemError.Text = Localize("MSG_REDEEM_ERROR");
                btnRedeemOK.Enabled = true;
            }
        }

        protected void btnVoidComp_Click(object sender, EventArgs e)
        {
            try
            {
                lblVoidError.Text = string.Empty;
                LinkButton linkButton = (LinkButton)sender;
                bool isNonComp = playerTransactionsGrid_NonComp.SelectedRow != null;
                GridViewRow viewRow = (GridViewRow)linkButton.NamingContainer;

                PlayerRestriction playerRestriction = PlayerRestriction(PlayerId, PropertyId, Restrictions.VoidBucketTransaction, objGroupPermission.DAPOVERRIDE);
                if (playerRestriction.IsRestricted || _Deceased || Merge || Archived)
                {
                    ShowInactivePlayerModal(playerRestriction, Merge, _Deceased, Archived);
                    return;
                }
                else
                {
                    EnableFunctionAuthControls(OverRideType.VoidBucketBalance);
                    Label lbl = (viewRow.FindControl("lblTransactionID") ?? viewRow.FindControl("lblTransID")) as Label;
                    Label lblCompValue = viewRow.FindControl("lblCompValue") as Label;
                    Label lblActualCompValue = (viewRow.FindControl("lblActualCompValue") ?? viewRow.FindControl("lblAmount")) as Label;
                    string voidAmount = string.Empty;
                    if (!isNonComp && lblActualCompValue.ToolTip == Localize("NotApplicableText"))
                    {
                        voidAmount = lblCompValue.ToolTip;
                    }
                    else
                    {
                        voidAmount = lblActualCompValue.ToolTip;
                    }
                    Label transactionDate = (viewRow.FindControl("lblTransactionDateTime") ?? viewRow.FindControl("lblTransDateTime")) as Label;
                    Label lblProperty = viewRow.FindControl("lblProperty") as Label;
                    Label lblOutlet = viewRow.FindControl("lblOutlet") as Label;
                    string outlet = lblOutlet != null ? lblOutlet.ToolTip : Globalize("NotApplicable");
                    var lblTransType = (viewRow.FindControl("lblTransType") as Label ?? viewRow.FindControl("lblStatus") as Label).ToolTip;

                    long transactionID = Convert.ToInt64(lbl.ToolTip);
                    object playerTransactionDetail = BucketApiHandler.ApiAccess.GetPlayerTransactionDetail(transactionID, true);
                    List<PlayerCompTransactionDetail> detail = JsonConvert.DeserializeObject<List<PlayerCompTransactionDetail>>(playerTransactionDetail.ToString());

                    if (detail != null && detail.Count > 0)
                    {
                        string voidDescription = string.Format(Localize("MSG_VOID_DESCRIPTION"), isNonComp ? Localize("NON_COMP") : detail.First().CompItem, voidAmount.Replace("(", "").Replace(")", ""), outlet, lblProperty.ToolTip);

                        string msgGroupBalance = Localize("MSG_VOID_GROUPBALANCE");
                        TransactionDAL transactionDAL = new TransactionDAL();
                        (_groupTransactionID, _groupTransactionAmount) = transactionDAL.GetTransactionToVoid(null, transactionID);
                        if (_groupTransactionID > 0)
                            voidDescription= voidDescription +" "+ msgGroupBalance;

                        lblTransStatusType.Value = lblTransType;
                        hdnVoidTransactionId.Value = transactionID.ToString();
                        lblCompDesc.Text = voidDescription;
                        hdnVoidCompValue.Value = (viewRow.FindControl("hdnCompAmount") as HiddenField).Value;
                        hdnNonComp.Value = isNonComp.ToString();
                    }

                    ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowCompModalPopup('void', '" + (isNonComp ? Localize("VOID_NON_COMP_HEADER") : Localize("VOID_COMP_HEADER")) + "');", true);
                    pnlVoidCompModalPopup.Update();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        protected void BtnVoidOK_Click(object sender, EventArgs e)
        {
            try
            {
                btnVoidOK.Enabled = false;
                lblVoidError.Text = string.Empty;
                if (IsValidVoidComp(out bool isFunctionAuthEnabled))
                {
                    decimal compValue = 0;

                   
                    int.TryParse(ddlBucketType.SelectedValue, out int bucketViewId);
                    long.TryParse(hdnVoidTransactionId.Value, out long transactionId);
                    decimal.TryParse(hdnVoidCompValue.Value, out compValue);
                    bool.TryParse(hdnNonComp.Value, out bool isNonComp);
                    long.TryParse(ddlReason.SelectedValue, out long reasonId);
                    List<CompIssueReversal> voidRequest = new List<CompIssueReversal>();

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
                        ReasonId = reasonId == 0 ? (long?)null : reasonId,
                        Comments = TxtAuthComment.Text.Trim(),
                        TransactionInitiator = Ati.Buckets.Models.Enums.TransactionInitiatorsEnum.CompItem
                    };

                    voidRequest.Add(voidcomp);


                    if (_groupTransactionID > 0)
                    {
                        var groupvoidComp = new CompIssueReversal()
                        {
                            Amount = null,
                            BucketViewId = bucketViewId,
                            DefaultPropertyId = PropertyId,
                            InterfaceId = Ati.Buckets.Models.Enums.InterfacesEnum.OasisLoyaltyWeb,
                            OverrideTypeId = (long)OverRideType.VoidBucketBalance,
                            ParentTransactionId = _groupTransactionID,
                            PlayerId = PlayerId,
                            UserId = SessionUserId,
                            ReasonId = reasonId == 0 ? (long?)null : reasonId,
                            Comments = TxtAuthComment.Text.Trim(),
                            TransactionInitiator = Ati.Buckets.Models.Enums.TransactionInitiatorsEnum.CompItem,
                            GroupTranReversal = true
                        };
                        voidRequest.Add(groupvoidComp);

                    }

                    (bool isSuccess, string message, _) = BucketApiHandler.ApiAccess.VoidComp(PlayerId, voidRequest);

                    if (isSuccess )
                    {
                        string universaPlayerId = Request.QueryString["UPlayerId"];
                        ShowAlert(isNonComp ? string.Format(Localize("MSG_NON_COMP_VOID_SUCCESS"), universaPlayerId) : string.Format(Localize("MSG_COMP_VOID_SUCCESS"), universaPlayerId), isSuccess, true, isNonComp);
                    }
                    else
                    {
                        lblVoidError.Text = message;
                        btnVoidOK.Enabled = true;
                    }
                }
                else
                {
                    btnVoidOK.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BtnVoidOK_Click", this.GetType().Name, ex.Message);
                lblVoidError.Text = Localize("MSG_VOID_ERROR");
                btnVoidOK.Enabled = true;
            }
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
            extendedBucketViewList = BucketViewHelper.FilterOutPointInTimeBucketViews(extendedBucketViewList);
            var bucketViewsWithValidBuckets = extendedBucketViewList.Where(x => x.BucketInfo.Any(bkt => dictBucketStatus[bkt.Id])).ToList();
            var consolidatedBucketViews = bucketViewsWithValidBuckets.Where(x => x.IsConsolidatedBucketView).ToList();

            consolidatedBucketViews.ForEach(x =>
            {
                x.BucketInfo.ToList().ForEach(y =>
                {
                    if (!dictBucketViewBucketMapping.ContainsKey(y.Id))
                    {
                        var lst = new List<int>() { x.Id };
                        dictBucketViewBucketMapping.Add(y.Id, lst);
                    }
                    else
                    {
                        dictBucketViewBucketMapping[y.Id].Add(x.Id);
                    }
                });
            });

            var defaultbucketviews = bucketViewsWithValidBuckets.Where(x => x.IsDefaultBucketView).ToList();
            defaultbucketviews = defaultbucketviews.Where(x => x.BucketInfo.Any(y => !dictBucketViewBucketMapping.ContainsKey(y.Id))).ToList();

            //exclude Freeplay bucket
            List<int> FreePlaybucketViewList = new List<int>();
            defaultbucketviews.ForEach(x =>
            {
                if (x.BucketInfo != null)
                {
                    int id = x.BucketInfo.ToList().FirstOrDefault().Id;
                    var info = bucketInfos?.FirstOrDefault(y => y.ID == id);
                    if (info != null && info.IsFreeplay)
                    {
                        FreePlaybucketViewList.Add(x.Id);
                    }
                }
            });

            foreach (int ID in FreePlaybucketViewList)
            {
                defaultbucketviews = defaultbucketviews.Where(x => x.Id != ID).ToList();
            }
            defaultbucketviews.AddRange(consolidatedBucketViews);
            defaultbucketviews.ForEach(x =>
            {
                int id = x.BucketInfo.ToList().FirstOrDefault().Id;
                var info = bucketInfos?.FirstOrDefault(y => y.ID == id);
                if (!dictBucketViewIsCompMapping.ContainsKey(x.Id))
                {
                    bool isCompbucket = info != null && info.IsCompBucket;
                    dictBucketViewIsCompMapping.Add(x.Id, isCompbucket);
                }
            });

            List<long> adGroupList = GetAdGroupList();

            defaultbucketviews = bucketViewsList.CheckBucketViewPermission(defaultbucketviews, adGroupList);

            Session["DefaultBucketView"] = defaultbucketviews;
            return defaultbucketviews.OrderBy(x => x.DisplayName).ToList();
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

        protected void playerTransactionsGrid_Comp_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow && Regex.IsMatch((e.Row.FindControl("lblCompValue") as Label).ToolTip, INSIDE_PARENTHESIS_REGEX))
            {
                e.Row.Cells[10].ForeColor = Color.Red;
            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                SetCompGridValueColumn(e);
                string transType = (e.Row.FindControl("lblTransType") as Label).ToolTip;
                LinkButton linkRedeem = (e.Row.FindControl("lnkRedeem") as LinkButton);
                LinkButton linkVoid = (e.Row.FindControl("lnkVoid") as LinkButton);

                string lblTransactionID = (e.Row.FindControl("lblTransactionID") as Label).ToolTip;
                long.TryParse(lblTransactionID, out long transactionID);
                object playerTransactionDetail = BucketApiHandler.ApiAccess.GetPlayerTransactionDetail(transactionID, true);

                int.TryParse(ddlBucketType.SelectedValue, out int bucketViewId);
                string initiatorStatus = (e.Row.FindControl("lblInitiatorStatus") as Label).ToolTip;
                PlayerCompTransactionDetail transactionDetail = JsonConvert.DeserializeObject<List<PlayerCompTransactionDetail>>(playerTransactionDetail.ToString())?.FirstOrDefault();

                linkRedeem.Visible = false;
                linkVoid.Visible = false;

                linkRedeem.AddCssClass("disabled");
                linkVoid.AddCssClass("disabled");

                objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];

                var playerCompTransaction = (PlayerCompTransaction)e.Row.DataItem;
                var interfaceEnum = DBUtil.ToEnum<InterfacesEnum>(playerCompTransaction.InterfaceName);

                if (transType.Equals("Issue"))
                {
                    if (objGroupPermission != null)
                    {
                        if (objGroupPermission.REDEEMCOMP && IsValidRedeemption(bucketViewId) && DateTimeOffset.Now > transactionDetail.IssuedDate)
                        {
                            linkRedeem.Visible = true;
                            linkRedeem.RemoveCssClass("disabled");
                        }
                        if (objGroupPermission.VOIDCOMP && interfaceEnum != InterfacesEnum.Kiosk) //For Kiosk, Do not show Void button
                        {
                            linkVoid.Visible = true;
                            linkVoid.RemoveCssClass("disabled");
                        }
                    }
                }
                else if (initiatorStatus.Equals(TransactionInitiatorsEnum.Prize.ToString(), StringComparison.InvariantCultureIgnoreCase) &&
                        (transType.Equals(TransactionInitiatorStatusEnum.Redeem.ToString(), StringComparison.InvariantCultureIgnoreCase)
                       || transType.Equals(TransactionInitiatorStatusEnum.Return.ToString(), StringComparison.InvariantCultureIgnoreCase)))
                {
                    linkVoid.Enabled = false;
                    linkVoid.AddCssClass("disabled");
                    linkVoid.ToolTip = Localize("NO_VOID_REDEEMED_MSG");

                }
                else if (transType.Equals("Redeem"))
                {
                    if (objGroupPermission != null && objGroupPermission.VOIDCOMP && interfaceEnum != InterfacesEnum.Kiosk)////For Kiosk, Do not show Void button
                    {
                        linkVoid.Visible = true;
                        linkVoid.Enabled = true;
                        linkVoid.RemoveCssClass("disabled");
                    }
                }

                if (initiatorStatus.Equals("EventBlock", StringComparison.InvariantCultureIgnoreCase) ||
                    initiatorStatus.Equals("Doorman", StringComparison.InvariantCultureIgnoreCase))
                {
                    linkVoid.Visible = false;
                }

                // todo: will be removed
                //e.Row.Attributes["onclick"] = Page.ClientScript.GetPostBackClientHyperlink(playerTransactionsGrid_Comp, "Select$" + e.Row.RowIndex);
            }
        }


        private void SetCompGridValueColumn(GridViewRowEventArgs e)
        {
            string valueToolTip = string.Empty, valueText = string.Empty;
            Label lblCompValue = e.Row.FindControl("lblCompValue") as Label;
            Label lblActualCompValue = e.Row.FindControl("lblActualCompValue") as Label;
            var item = (PlayerCompTransaction)e.Row.DataItem;
            if (lblActualCompValue != null && item != null)
            {
                decimal actualValue;

                bool isNegativeAmount = item.BalanceCompAmount < 0;
                if (item.TransactionInitiator.Equals(TransactionInitiatorsEnum.CompItem.GetDescription(), StringComparison.InvariantCultureIgnoreCase))
                {
                    string formattedValue = string.Empty;
                    if (_isNumericBucket && item.InterfaceName.IsIn(InterfacesEnum.OasisLoyaltyWeb.GetDescription(),
                                                    InterfacesEnum.LoyaltyLite.GetDescription(),
                                                    InterfacesEnum.MassImport.GetDescription()))
                    {
                        actualValue = Convert.ToDecimal(isNegativeAmount ? (item.BalanceCompAmount * _numericBucketCoversionRate * -1) : (item.BalanceCompAmount * _numericBucketCoversionRate));
                        formattedValue = GetFormattedAmount(_numericBucketCurrencySymbol ?? string.Empty, actualValue, item.DataPrecision);
                        valueToolTip = isNegativeAmount ? "(" + formattedValue + ")" : formattedValue;
                        formattedValue = formattedValue.Length > 10 ? formattedValue.Substring(0, 10) + "..." : formattedValue;
                        valueText = isNegativeAmount ? "(" + formattedValue + ")" : formattedValue;
                    }
                    else if (_isNumericBucket)
                    {
                        valueToolTip = valueText = Localize("NotApplicableText");
                    }
                    else  //Money Bucket
                    {
                        actualValue = Convert.ToDecimal(isNegativeAmount ? item.BalanceCompAmount * -1 : item.BalanceCompAmount);
                        formattedValue = GetFormattedAmount(item.CurrencySymbol ?? string.Empty, actualValue, item.DataPrecision);
                        valueToolTip = isNegativeAmount ? "(" + formattedValue + ")" : formattedValue;
                        formattedValue = formattedValue.Length > 10 ? formattedValue.Substring(0, 10) + "..." : formattedValue;
                        valueText = isNegativeAmount ? "(" + formattedValue + ")" : formattedValue;
                    }
                }
                else
                {
                    valueToolTip = valueText = Localize("NotApplicableText");
                }
                lblActualCompValue.Text = valueText;
                lblActualCompValue.ToolTip = valueToolTip;
                if (isNegativeAmount)
                {
                    if (lblCompValue != null)
                    {
                        lblCompValue.ForeColor = Color.Red;
                    }
                    lblActualCompValue.ForeColor = (valueToolTip == Localize("NotApplicableText") ? Color.Black : Color.Red);
                }

            }
        }

        protected void OnSelectedIndexChanged(object sender, EventArgs e)
        {
            foreach (GridViewRow row in playerTransactionsGrid_Comp.Rows)
            {
                if (row.RowIndex == playerTransactionsGrid_Comp.SelectedIndex)
                {
                    row.BackColor = ColorTranslator.FromHtml("#A1DCF2");
                    row.ToolTip = string.Empty;
                }
                else if (row.RowIndex % 2 != 0)
                {
                    row.BackColor = ColorTranslator.FromHtml("#D3D3D3");
                }
                else if (row.RowIndex % 2 == 0)
                {
                    row.BackColor = ColorTranslator.FromHtml("#ffffff");
                }
            }

            EnableButtons(playerTransactionsGrid_Comp.SelectedRow);
        }

        protected void playerTransactionsGrid_NonComp_SelectedIndexChanged(object sender, EventArgs e)
        {
            foreach (GridViewRow row in playerTransactionsGrid_NonComp.Rows)
            {
                if (row.RowIndex == playerTransactionsGrid_NonComp.SelectedIndex)
                {
                    row.BackColor = ColorTranslator.FromHtml("#A1DCF2");
                    row.ToolTip = string.Empty;
                }
                else if (row.RowIndex % 2 != 0)
                {
                    row.BackColor = ColorTranslator.FromHtml("#D3D3D3");
                }
                else if (row.RowIndex % 2 == 0)
                {
                    row.BackColor = ColorTranslator.FromHtml("#ffffff");
                }
            }
            EnableNonCompButtons(playerTransactionsGrid_NonComp.SelectedRow);
        }

        protected void playerTransactionsGrid_NonComp_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                SetNonCompGridValueColumn(e);
                EnableNonCompButtons(e.Row);
            }
        }

        private void SetNonCompGridValueColumn(GridViewRowEventArgs e)
        {
            string valueToolTip = string.Empty, valueText = string.Empty;
            Label lblAmount = e.Row.FindControl("lblAmount") as Label;
            Label lblValue = e.Row.FindControl("lblValue") as Label;
            var item = (PlayerNonCompTransaction)e.Row.DataItem;
            if (lblValue != null && item != null)
            {
                var bucketViewInfo = _bucketViewCollection.Where(x => x.DisplayName == item.Bucket).FirstOrDefault();
                if (bucketViewInfo != null && bucketViewInfo.BucketInfo != null)
                {
                    decimal actualValue;
                    string formattedValue = string.Empty;
                    bool isNegativeAmount = item.Amount < 0;
                    if (bucketViewInfo.BucketTypeId == (int)BucketTypeEnum.Numeric)
                    {
                        int bucketId = bucketViewInfo.BucketInfo.FirstOrDefault()?.Id ?? 0;
                        if (bucketId > 0)
                        {
                            var bucketInfo = _bucketInfoCollection.Where(x => x.ID == bucketId).FirstOrDefault();
                            if (bucketInfo != null)
                            {
                                actualValue = Convert.ToDecimal(isNegativeAmount ? (item.Amount * bucketInfo.ConversionRate * -1) : (item.Amount * bucketInfo.ConversionRate));
                                formattedValue = GetFormattedAmount(bucketInfo.ConversionCurrencySymbol ?? string.Empty, actualValue, item.DataPrecision);
                            }
                        }
                    }
                    else  //Money Bucket
                    {
                        actualValue = Convert.ToDecimal(isNegativeAmount ? item.Amount * -1 : item.Amount);
                        formattedValue = GetFormattedAmount(item.CurrencySymbol ?? string.Empty, actualValue, item.DataPrecision);
                    }
                    valueToolTip = isNegativeAmount ? "(" + formattedValue + ")" : formattedValue;
                    formattedValue = formattedValue.Length > 10 ? formattedValue.Substring(0, 10) + "..." : formattedValue;
                    valueText = isNegativeAmount ? "(" + formattedValue + ")" : formattedValue;
                    lblValue.Text = valueText;
                    lblValue.ToolTip = valueToolTip;
                    if (isNegativeAmount)
                    {
                        if (lblAmount != null)
                        {
                            lblAmount.ForeColor = Color.Red;
                        }
                        lblValue.ForeColor = Color.Red;
                    }
                }
            }
        }

        protected void playerTransactionsGrid_Comp_PageIndexChanged(object sender, EventArgs e)
        {
            int skip = 0;
            playerTransactionsGrid_Comp.SelectedIndex = -1;
            if (playerTransactionsGrid_Comp.PageIndex + 1 == playerTransactionsGrid_Comp.PageCount)
            {
                skip = playerTransactionsGrid_Comp.PageSize * playerTransactionsGrid_Comp.PageCount * ((playerTransactionsGrid_Comp.PageIndex + 1) / playerTransactionsGrid_Comp.PageCount);
            }
            if (skip == 0)
            {
                BindCompDataGrid(skip, true);
            }
            else
            {
                BindCompDataGrid(skip, false);
            }
        }

        protected void playerTransactionsGrid_Comp_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            playerTransactionsGrid_Comp.PageIndex = e.NewPageIndex;
            btnVoid.Enabled = false;
            btnRedeem.Enabled = false;
        }

        protected void playerTransactionsGrid_NonComp_PageIndexChanged(object sender, EventArgs e)
        {
            int skip = 0;
            playerTransactionsGrid_NonComp.SelectedIndex = -1;
            if (playerTransactionsGrid_NonComp.PageIndex + 1 == playerTransactionsGrid_NonComp.PageCount)
            {
                skip = playerTransactionsGrid_NonComp.PageSize * playerTransactionsGrid_NonComp.PageCount * ((playerTransactionsGrid_NonComp.PageIndex + 1) / playerTransactionsGrid_NonComp.PageCount);
            }
            if (skip == 0)
            {
                BindNonCompDataGrid(skip, true);
            }
            else
            {
                BindNonCompDataGrid(skip, false);
            }
        }

        protected void playerTransactionsGrid_NonComp_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            playerTransactionsGrid_NonComp.PageIndex = e.NewPageIndex;
        }

        private void BindNonCompModal(PlayerNonCompTransactionDetail detail, GridViewRow viewRow)
        {
            txtTransactionType.Text = (viewRow.FindControl("lblInitiatorStatus") as Label).ToolTip;
            txtTransactionDate.Text = (viewRow.FindControl("lblTransDateTime") as Label).ToolTip;
            txtAmount.Text = (viewRow.FindControl("lblAmount") as Label).ToolTip;
            txtOutlet.Text = (viewRow.FindControl("lblOutlet") as Label).ToolTip;
            string gamingDate = (viewRow.FindControl("lblGamingDate") as Label).ToolTip;
            txtGamingDate.Text = !string.IsNullOrEmpty(gamingDate) ? Convert.ToDateTime(gamingDate).ToShortDateString() : string.Empty;
            txtProperty.Text = (viewRow.FindControl("lblProperty") as Label).ToolTip;
            txtBucketView.Text = (viewRow.FindControl("lblBucket") as Label).ToolTip;
            txtReason.Text = detail.Reason;
            txtExternalUser.Text = (viewRow.FindControl("lblApprovedBy") as Label).ToolTip;
            txtComment.Text = detail.Comment;
            txtComment.ToolTip = detail.Comment;
            txtUserName.Text = (viewRow.FindControl("lblUser") as Label).ToolTip;
        }

        private void BindCompModal(PlayerCompTransactionDetail detail, GridViewRow viewRow)
        {
            var currencySymbol = (viewRow.FindControl("hdnCurrencySymbol") as HiddenField).Value;
            var dataPrecision = (viewRow.FindControl("hdnDataPrecision") as HiddenField).Value;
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
            if (!string.IsNullOrEmpty(detail.OutletType))
            {
                txtOutletType_Comp.Text = detail.OutletType != null && detail.OutletType.Length > 18 ? detail.OutletType.Substring(0, 18) + "..." : detail.OutletType;
            }
            else
            {
                txtOutletType_Comp.Text = Localize("NotApplicableText");
            }

            txtOutletType_Comp.ToolTip = detail.OutletType;
            txtStatus.Text = (viewRow.FindControl("lblTransType") as Label)?.ToolTip ?? detail.TransactionStatus;
            txtCompItem.Text = string.IsNullOrEmpty(detail.CompItem) ? (viewRow.FindControl("lblTransType") as Label).ToolTip : detail.CompItem;
            txtCompNumber.Text = detail.CompNumber;
            txtExternalIssuedBy.Text = string.IsNullOrEmpty(detail.ExternalIssuedBy) ? string.Empty : detail.ExternalIssuedBy;
            txtExternalRedeemedBy.Text = string.IsNullOrEmpty(detail.ExternalRedeemedBy) ? string.Empty : detail.ExternalRedeemedBy;
            txtExternalVoidedBy.Text = string.IsNullOrEmpty(detail.ExternalVoidedBy) ? string.Empty : detail.ExternalVoidedBy;
            txtIssuedDate.Text = detail.IssuedDate != null ? TimeZoneInfo.ConvertTimeFromUtc(Convert.ToDateTime(detail.IssuedDate.Value.UtcDateTime), localZone).ToShortDateString() : string.Empty;
            txtRedeemedDate.Text = detail.RedeemedDate != null ? TimeZoneInfo.ConvertTimeFromUtc(Convert.ToDateTime(detail.RedeemedDate.Value.UtcDateTime), localZone).ToShortDateString() : string.Empty;
            string interfaceName = (viewRow.FindControl("hdnInterfaceName") as HiddenField)?.Value ?? string.Empty;
            bool isValidInterface = interfaceName.IsIn(InterfacesEnum.OasisLoyaltyWeb.GetDescription(),
                                                  InterfacesEnum.LoyaltyLite.GetDescription(),
                                                  InterfacesEnum.MassImport.GetDescription());
            if (_isNumericBucket && isValidInterface)
            {

                lblActualIssuedAmount.Visible = lblActualRedeemedAmount.Visible = lblActualCompRemaining.Visible = lblActualCostToPlayer.Visible = true;
                lblActualIssuedAmount.Text = lblActualRedeemedAmount.Text = lblActualCompRemaining.Text = lblActualCostToPlayer.Text = string.Empty;
                string formattedIssuedAmount = (viewRow.FindControl("lblActualCompValue") as Label)?.ToolTip;
                if (formattedIssuedAmount == Localize("NotApplicableText"))
                {
                    lblActualIssuedAmount.Visible = false;
                }
                else
                {
                    lblActualIssuedAmount.Text = GetFormattedAmount(_numericBucketCurrencySymbol, Math.Abs(detail.IssuedAmount * (isValidInterface ? _numericBucketCoversionRate : 1)), dataPrecisionValue);
                }

                if (detail.RedeemedAmount != null)
                {
                    lblActualRedeemedAmount.Text = GetFormattedAmount(_numericBucketCurrencySymbol, Math.Abs(detail.RedeemedAmount.Value * (isValidInterface ? _numericBucketCoversionRate : 1)), dataPrecisionValue);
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
                string actualCostToPlayer = GetCostToPlayerAmount(detail, _numericBucketCurrencySymbol, dataPrecisionValue, isValidInterface);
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
            txtIssuedAmount.Text = (viewRow.FindControl("lblInitiatorStatus") as Label).ToolTip.IsIn(TransactionType.Adjustment.ToString(), TransactionInitiatorsEnum.TierBonus.GetDescription())
                ? (viewRow.FindControl("lblCompValue") as Label)?.ToolTip
                : GetFormattedAmount(currencySymbol, Math.Abs(detail.IssuedAmount), dataPrecisionValue);
            txtRedeemedAmount.Text = detail.RedeemedAmount != null ? GetFormattedAmount(currencySymbol, Math.Abs(detail.RedeemedAmount.Value), dataPrecisionValue) : string.Empty;
            txtCompRemaining.Text = GetRemainingComp(detail.TransactionStatus, txtIssuedAmount.Text);
            txtCostToPlayer.Text = GetCostToPlayerAmount(detail, currencySymbol, dataPrecisionValue);

            txtCompValue.Text = detail.CompValue != null ? GetFormattedAmount(_isNumericBucket && isValidInterface ? _numericBucketCurrencySymbol : currencySymbol, Math.Abs(detail.CompValue.Value * detail.CompCount), dataPrecisionValue) : string.Empty;

            txtIssuedBy.Text = detail.IssuedBy;
            txtRedeemedBy.Text = detail.RedeemedBy;
            txtProperty_Comp.Text = detail.Property;
            txtOutletName_Comp.Text = (viewRow.FindControl("lblOutlet") as Label)?.ToolTip;
            txtExpirationDate.Text = detail.TransactionStatus.Equals("EXPIRED", StringComparison.InvariantCultureIgnoreCase) ? TimeZoneInfo.ConvertTimeFromUtc(Convert.ToDateTime(detail.ExpirationDate.Value.UtcDateTime), localZone).ToString() : string.Empty;
            //txtExpirationDate.Text = detail.ExpirationDate != null ? TimeZoneInfo.ConvertTimeFromUtc(Convert.ToDateTime(detail.ExpirationDate.Value.UtcDateTime), localZone).ToString() : string.Empty;
            txtVoidedBy.Text = detail.VoidedBy;
            txtVoidedDate.Text = detail.VoidedDate != null ? TimeZoneInfo.ConvertTimeFromUtc(Convert.ToDateTime(detail.VoidedDate.Value.UtcDateTime), localZone).ToString() : string.Empty;

            txtReason_Comp.Text = detail.Reason;
            txtComments_Comp.Text = detail.Comment;
            txtComment.ToolTip = detail.Comment;
        }

        protected void btnGetResult_Click(object sender, EventArgs e)
        {
            lblSearchStatus.Text = string.Empty;
            if (!string.IsNullOrEmpty(txtStartDate.Text) && !string.IsNullOrEmpty(txtEndDate.Text))
            {
                DateTime.TryParseExact(txtStartDate.Text, DATE_FORMAT, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime startDate);
                DateTime.TryParseExact(txtEndDate.Text, DATE_FORMAT, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime endDate);
                if (startDate > endDate)
                {
                    lblSearchStatus.Text = Localize("MSG_SEARCH_INVALID_DATE");
                    return;
                }
            }

            BindGrids();
        }

        protected void OutletBtn_Click(object sender, EventArgs e)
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
            ddlOutletList.Insert(0, new Ati.Buckets.Models.BO.Outlet.Outlet { Name = "--Select Outlet--", ID = -1 });
            ddlOutlet.DataSource = ddlOutletList;
            ddlOutlet.DataTextField = "Name";
            ddlOutlet.DataValueField = "ID";
            ddlOutlet.DataBind();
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

        private void EnableButtons(GridViewRow viewRow)
        {
            try
            {
                btnRedeem.Enabled = false;
                btnVoid.Enabled = false;

                if (Session["GROUPPERMISSIONS"] != null)
                {
                    objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                }

                int.TryParse(ddlBucketType.SelectedValue, out int bucketViewId);
                string lblTransactionID = (viewRow.FindControl("lblTransactionID") as Label).ToolTip;
                long.TryParse(lblTransactionID, out long transactionID);
                object playerTransactionDetail = BucketApiHandler.ApiAccess.GetPlayerTransactionDetail(transactionID, true);
                PlayerCompTransactionDetail transactionDetail = JsonConvert.DeserializeObject<List<PlayerCompTransactionDetail>>(playerTransactionDetail.ToString())?.FirstOrDefault();

                if (viewRow != null && objGroupPermission != null)
                {
                    Label lblTransType = viewRow.FindControl("lblTransType") as Label;
                    if (lblTransType.ToolTip.Trim().Equals("Issue"))
                    {
                        if (objGroupPermission.REDEEMCOMP && IsValidRedeemption(bucketViewId) && DateTimeOffset.Now > transactionDetail.IssuedDate)
                        {
                            btnRedeem.Enabled = true;
                        }
                        if (objGroupPermission.VOIDDISCRETIONARYCOMP)
                        {
                            btnVoid.Enabled = true;
                        }
                    }
                    else if (lblTransType.ToolTip.Trim().Equals("Redeem"))
                    {
                        if (objGroupPermission.VOIDCOMP)
                        {
                            btnVoid.Enabled = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("EnableButtons", this.GetType().Name, ex.Message);
            }
        }

        private void EnableNonCompButtons(GridViewRow viewRow)
        {
            try
            {
                btnRedeem.Enabled = false;
                btnVoid.Enabled = false;

                LinkButton linkRedeem = (viewRow.FindControl("lnkRedeem") as LinkButton);
                LinkButton linkVoid = (viewRow.FindControl("lnkVoid") as LinkButton);
                linkRedeem.Visible = false;
                linkVoid.Visible = false;

                if (Session["GROUPPERMISSIONS"] != null)
                {
                    objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                }

                int.TryParse(ddlBucketType.SelectedValue, out int bucketViewId);
                string lblTransactionID = (viewRow.FindControl("lblTransID") as Label).ToolTip;
                string lblInterfaceName = (viewRow.FindControl("lblInterfaceName") as Label).ToolTip;
                var interfaceEnum = DBUtil.ToEnum<InterfacesEnum>(lblInterfaceName);

                long.TryParse(lblTransactionID, out long transactionID);
                object playerTransactionDetail = BucketApiHandler.ApiAccess.GetPlayerTransactionDetail(transactionID, true);
                PlayerCompTransactionDetail transactionDetail = JsonConvert.DeserializeObject<List<PlayerCompTransactionDetail>>(playerTransactionDetail.ToString())?.FirstOrDefault();

                if (viewRow != null && objGroupPermission != null)
                {
                    Label lblTransType = viewRow.FindControl("lblStatus") as Label;
                    if (
                            (
                                lblTransType.ToolTip.Trim().Equals("Issue", StringComparison.InvariantCultureIgnoreCase) ||
                                lblTransType.ToolTip.Trim().Equals("Redeem", StringComparison.InvariantCultureIgnoreCase)
                            ) &&
                            objGroupPermission.VOIDCOMP &&
                            (
                                interfaceEnum == InterfacesEnum.Infogenesis ||
                                interfaceEnum == InterfacesEnum.Micros ||
                                interfaceEnum == InterfacesEnum.Opera ||
                                interfaceEnum == InterfacesEnum.Lms ||
                                interfaceEnum == InterfacesEnum.OasisLoyaltyIntegrationGatewayService
                            )
                       )
                    {
                        btnVoid.Enabled = true;
                        linkVoid.Visible = true;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("EnableNonCompButtons", this.GetType().Name, ex.Message);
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
                            ddlReason.Items.Insert(0, new ListItem() { Value = "0", Text = "--Select Reason--" });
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
                ErrorLoggerDAL.ErrorLog("EnableFunctionAuthControls", this.GetType().Name, ex.Message);
            }
        }

        private bool IsBucketFunctionEnabled()
        {
            var isFunctionAuthEnabled = false;
            try
            {
                int.TryParse(ddlBucketType.SelectedValue, out int bucketViewId);
                Dictionary<int, bool> dictFunctionAuthEnabledBuckets = new Dictionary<int, bool>();
                var bucketViewBuckets = _bucketViewCollection?.FirstOrDefault(b => b.Id.Equals(bucketViewId))?.BucketInfo;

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
                ErrorLoggerDAL.ErrorLog("IsBucketFunctionEnabled", this.GetType().Name, ex.Message);
            }
            return isFunctionAuthEnabled;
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
                ErrorLoggerDAL.ErrorLog("IsFunctionAuthorizationEnabled", this.GetType().Name, ex.Message);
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
                    //SessionId = objUserSessionManager.LogUserSession(objUserSessionInfo);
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
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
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

                    //ViewState["password1"] = TxtAuthorisationPwd.Text.Trim();
                    LoginName = objUserSessionInfo.Userid;

                    ConfigInfo objConfigInfo = StaticGlobalInfo.objConfigInfo;

                    #region Check Password Expiration

                    try
                    {
                        if (lstActiveDirGrpInfo[0].PWDExpInDays == 512)
                        {
                            ViewState["PasswordValidity1"] = "3";
                            Session["PasswordChgMsg"] = "You are required to change your password at first logon";
                            string Message = "You are required to change your password at first log on"; ScriptManager.RegisterStartupScript(Page, this.GetType(), "alert", string.Format("firstloginpopup('{0}');", Message), true);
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

                            string Message = "Your password has expired. Do you wish to change?"; ScriptManager.RegisterStartupScript(Page, this.GetType(), "alert", string.Format("divpopup('{0}');", Message), true);
                        }
                    }
                    catch (Exception ex)
                    {
                        result = false;
                        ErrorLoggerDAL.ErrorLog("GetActiveDirectoryUsers", "DashboardPlayerTransaction", ex.Message);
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
                ErrorLoggerDAL.ErrorLog("btnSubmit_Click", "Override Invalid Password", ex.Message);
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

        private void ShowAlert(string message, bool isSuccess, bool isVoid = false, bool isNonComp = false)
        {
            string header = isVoid ? (isNonComp ? Localize("VOID_NON_COMP_HEADER") : Localize("VOID_COMP_HEADER")) : Localize("REDEEM_COMP_HEADER");
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "AlertBox", "ShowCompModalPopup('alert', '" + header + "');", true);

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

        private bool IsValidRedeemComp()
        {
            bool isValid;
            string errorMessage = string.Empty;
            try
            {
                PlayerRestriction playerRestriction = PlayerRestriction(PlayerId, PropertyId, Restrictions.RedeemComp, objGroupPermission.DAPOVERRIDE);
                if (playerRestriction.IsRestricted || _Deceased || Merge || Archived)
                {
                    ShowInactivePlayerModal(playerRestriction, Merge, _Deceased, Archived);
                    isValid = false;
                }
                else if (string.IsNullOrWhiteSpace(Session["PlayerId"].ToString()))
                {
                    ShowAlert(Localize("MSG_PLAYER_NOT_VALID"), false);
                    isValid = false;
                }
                else if ((new PlayerManager()).IsTempPlayer(PlayerId))
                {
                    ShowAlert(Localize("MSG_TEMP_PLAYER_NOT_REDEEM"), false);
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
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
            return isValid;
        }

        private bool IsValidRedeemAmount(ref string errorMessage)
        {
            bool isError = false;
            bool isValidDecimalValue = true;

            try
            {
                var curSymbol = hdnRedeemCurSymbol.Value;
                int.TryParse(hdnRedeemDataPrecision.Value, out int dataPrecision);
                var setPrecision = new NumberFormatInfo() { NumberDecimalDigits = dataPrecision };
                string lblcompvalueMin = $"{curSymbol}{Convert.ToDecimal(0.ToString("N", setPrecision))}";
                string lblMax = $"{curSymbol}{Convert.ToDecimal(hdnRedeemCompValue.Value).ToString("N", setPrecision)}";
                string errorMsg1 = "Must be a value between " + lblcompvalueMin + " and " + lblMax;
                string errorMsg2 = string.Empty;

                var amtToRedeem = txtAmounttoRedeem.Text;
                var decimalValues = string.Empty;
                if (!string.IsNullOrEmpty(curSymbol)
                    && txtAmounttoRedeem.Text.Contains(curSymbol))
                {
                    amtToRedeem = txtAmounttoRedeem.Text.Replace(curSymbol, string.Empty);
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
                else if (Convert.ToDecimal(hdnRedeemCompValue.Value) < amtToRedeemValue)
                {
                    isError = true;
                }
                else if (Convert.ToDecimal(hdnRedeemCompValue.Value) == 0 && amtToRedeemValue != 0)
                {
                    isError = true;
                }
                else if (Convert.ToDecimal(hdnRedeemCompValue.Value) > 0 && amtToRedeemValue <= 0)
                {
                    isError = true;
                }

                if (!isError && decimal.TryParse(decimalValues, out decimal values) && values > 0)
                {
                    isValidDecimalValue = (decimalValues.Length > dataPrecision) ? false : true;
                    isError = (!isValidDecimalValue) ? true : false;
                    errorMsg2 = (dataPrecision.Equals(0))
                        ? "Decimal is not allowed."
                        : $"{dataPrecision} digits allowed after decimal.";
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
                ErrorLoggerDAL.ErrorLog("IsValidRedeemAmount", this.GetType().Name, ex.Message);
                return false;
            }
        }

        private bool IsValidVoidComp(out bool isFunctionAuthEnabled)
        {
            bool isValid = true;
            isFunctionAuthEnabled = false;
            try
            {
                bool.TryParse(hdnNonComp.Value, out bool isNonComp);
                PlayerRestriction playerRestriction = PlayerRestriction(PlayerId, PropertyId, Restrictions.VoidBucketTransaction, objGroupPermission.DAPOVERRIDE);
                if (playerRestriction.IsRestricted || _Deceased || Merge || Archived)
                {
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
                        isFunctionAuthEnabled = true;
                    }
                }
            }
            catch (Exception ex)
            {
                isValid = false;
                ErrorLoggerDAL.ErrorLog("IsValidVoidComp", this.GetType().Name, ex.Message);
            }
            return isValid;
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

        private string GetCostToPlayerAmount(PlayerCompTransactionDetail detail, string currencySymbol, int dataPrecisionValue, bool isConversionRequired = false)
        {
            if (detail.TransactionStatus.ToLower() == TransactionType.Issue.ToString().ToLower()
                || detail.TransactionStatus.ToLower() == TransactionType.Expired.ToString().ToLower())
            {
                return GetFormattedAmount(currencySymbol, Math.Abs(detail.IssuedAmount * (isConversionRequired ? _numericBucketCoversionRate : 1)), dataPrecisionValue);
            }
            else if (detail.TransactionStatus.ToLower() == TransactionType.Redeem.ToString().ToLower())
            {
                return GetFormattedAmount(currencySymbol, Math.Abs(detail.RedeemedAmount.Value * (isConversionRequired ? _numericBucketCoversionRate : 1)), dataPrecisionValue);
            }
            else if (detail.TransactionStatus.ToLower() == TransactionType.Void.ToString().ToLower())
            {
                var amount = detail.RedeemedAmount == null ? detail.IssuedAmount : detail.RedeemedAmount.Value;
                return GetFormattedAmount(currencySymbol, Math.Abs(amount * (isConversionRequired ? _numericBucketCoversionRate : 1)), dataPrecisionValue);
            }
            else
            {
                return string.Empty;
            }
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
                ErrorLoggerDAL.ErrorLog("IsValidRedeemption", this.GetType().Name, ex.Message);
            }
            return isValidRedeemption;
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
                ErrorLoggerDAL.ErrorLog("GetRemainingComp", this.GetType().Name, ex.Message);
            }
            return remainingComp;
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

        /// <summary>
        /// Shows the inactive player modal.
        /// </summary>
        /// <param name="playerRestriction">The player restriction.</param>
        /// <param name="merged">if set to <c>true</c> [merged].</param>
        /// <param name="deceased">if set to <c>true</c> [deceased].</param>
        /// <param name="header">The header.</param>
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

        [WebMethod]
        public static string GetFormattedAmount(string currency, string amount, string precision)
        {
            string redeemedAmount = CurrencyHelper.GetFormattedAmount(currency, Convert.ToDecimal(amount), Convert.ToInt32(precision));
            HttpContext.Current.Session["RedeemedAmount"] = redeemedAmount;
            return redeemedAmount;
        }
    }
}

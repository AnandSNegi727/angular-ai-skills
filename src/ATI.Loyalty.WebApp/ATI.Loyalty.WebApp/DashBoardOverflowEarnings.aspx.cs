using Ati.Buckets.Models.BO.BucketStore;
using Ati.Buckets.Models.BO.BucketView;
using Ati.Buckets.Models.BO.Earnings;
using Ati.Buckets.Models.Enums;
using Ati.Buckets.Models.Messages.Request;
using Ati.Buckets.Models.SearchOptions;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Common.Business.Manager.Class;
using ATI.Loyalty.Common.Business.Manager.Interface;
using ATI.Loyalty.Common.Data;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Enum;
using ATI.Loyalty.WebApp.Resources;
using BUSINESS.DAL;
using BUSINESS.Enums;
using BUSINESS.Manager;
using BUSINESS.Utility;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.Rewards.Data;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utils;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BusinessTransactionType = BUSINESS.ExtendedBucketModels;
using DAL = BUSINESS.DAL;

namespace ATI.Loyalty.WebApp
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="System.Web.UI.Page" />
    public partial class DashBoardOverflowEarnings : BasePage
    {
        private GroupPermissionInfo objGroupPermission;
        private SessionInfo _objSessionInfoPage = null;
        private const string INSIDE_PARENTHESIS_REGEX = @"\(([^)]+)\)";
        private const string TYPE_SLOTS = "SLOTS";
        private const string TYPE_TABLES = "TABLES";
        private const string TYPE_RETAIL = "RETAIL";
        private const string TYPE_HOTEL = "HOTEL";
        private const string TYPE_MANUALSLOT = "MAN.SLOT";
        private const string TYPE_MANUALTABLE = "MAN.TABLE";
        private const string TYPE_PARIMUTUAL = "PARIMUTUAL";
        private const string TYPE_BINGO = "BINGO";
        private const string TYPE_POKER = "POKER";
        private const string TYPE_RACE = "RACE";
        private const string TYPE_KENO = "KENO";
        private const string TYPE_OTHER = "OTHER";
        private const string BADPLAYER = "BAD Player";

        DataSet ReassignData
        {
            get
            {
                return ViewState["ReassignData"] as DataSet;
            }
            set
            {
                ViewState["ReassignData"] = value;
            }
        }
        IExclusionManager _exclusionManager;
        string inactivePlayerMessage = string.Empty;
        private List<PlayerEarnings> PlayerEarningsStore
        {
            get => (ViewState["PlayerEarningsStore"] != null) ? (List<PlayerEarnings>)ViewState["PlayerEarningsStore"] : new List<PlayerEarnings>();
            set => ViewState["PlayerEarningsStore"] = value;
        }

        private List<PlayerEarningTransactions> PlayerEarningTransactionStore
        {
            get => (ViewState["PlayerEarningTransactionStore"] != null) ? (List<PlayerEarningTransactions>)ViewState["PlayerEarningTransactionStore"] : new List<PlayerEarningTransactions>();
            set => ViewState["PlayerEarningTransactionStore"] = value;
        }

        private List<BucketViewInfo> BucketViewCollection
        {
            get => (ViewState["BucketViewCollection"] != null) ? (List<BucketViewInfo>)ViewState["BucketViewCollection"] : new List<BucketViewInfo>();
            set => ViewState["BucketViewCollection"] = value;
        }

        private readonly BucketPermissionDal _bucketPermissionDal = new BucketPermissionDal(LoggingManagerSerilog.Log, GlobalConstants.LOYALTYCONNSTRING);

        protected override void Render(HtmlTextWriter writer)
        {
            // Register controls for event validation
            foreach (GridViewRow row in gvPlayerOverflowEarning.Rows)
            {
                var childGrid = (GridView)(row.FindControl("gvPlayerTransactions"));

                foreach (GridViewRow childRow in childGrid.Rows)
                {
                    this.Page.ClientScript.RegisterForEventValidation(childGrid.UniqueID.ToString(), "Select$" + childRow.RowIndex);
                }
            }
            base.Render(writer);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["GROUPPERMISSIONS"] != null)
            {
                objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
            }

            if (Session[GlobalConstants.PLAYERID] == null)
            {
                Response.Redirect("Home.aspx", true);
            }
            if (this.ValidatePageOnInitialization("VIEWOVERFLOWRATINGS", "Overflow Earnings", ref _objSessionInfoPage, ref objGroupPermission, CommonPopup))
            {
                if (!IsPostBack)
                {
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "StopParent", "StopParent();", true);

                    if (Session["PlayerId"] == null || !objGroupPermission.VIEWOVERFLOWRATINGS)
                    {
                        Response.Redirect("Home.aspx");
                    }
                    hidDateFormat.Value = HttpContext.Current.Request.UserLanguages[0];
                    BindBucketView();
                    BindFilterData();
                    PlayerEarningsStore = null;
                    PlayerEarningTransactionStore = null;
                    BindOuterGrid();
                    EnableDisableControls(false);
                }
                else
                {
                    lblErrorMsg.Text = string.Empty;
                }

            }
        }
        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }
        protected void btnGetResult_Click(object sender, EventArgs e)
        {
            if (IsValidFilter())
            {
                PlayerEarningsStore = null;
                PlayerEarningTransactionStore = null;
                BindOuterGrid();
                updOverflowEarningGrid.Update();
            }
            else
            {
                gvPlayerOverflowEarning.DataSource = new List<PlayerEarnings>();
                gvPlayerOverflowEarning.DataBind();
                updOverflowEarningGrid.Update();
            }
        }

        protected void btnReassign_Click(object sender, EventArgs e)
        {
            if (IsPlayerInactive() || Archived)
            {
                string method = string.Format(GlobalConstants.INACTIVE_PLAYER_ERROR_MODAL, Globalize(GlobalResourceKeys.ALERT_KEY), inactivePlayerMessage);
                ScriptManager.RegisterStartupScript(Page, this.GetType(), GlobalResourceKeys.ALERT_KEY, method, true);
            }
            else
            {
                BindReassignDetails(ViewState["BucketName"].ToString(), Convert.ToDecimal(ViewState["Earning"].ToString()), Convert.ToInt64(ViewState["BucketViewId"]), Convert.ToInt64(ViewState["PropertyId"]));
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowReassignModal();", true);
                upReassigningModal.Update();
            }

        }

        protected void btnReinstate_Click(object sender, EventArgs e)
        {
            if (IsPlayerInactive() || Archived)
            {
                string method = string.Format(GlobalConstants.INACTIVE_PLAYER_ERROR_MODAL, Globalize(GlobalResourceKeys.ALERT_KEY), inactivePlayerMessage);
                ScriptManager.RegisterStartupScript(Page, this.GetType(), GlobalResourceKeys.ALERT_KEY, method, true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowReinstateModal();", true);
            }
        }

        protected void ddlBucketType_SelectedIndexChanged(object sender, EventArgs e)
        {
            PlayerEarningsStore = null;
            PlayerEarningTransactionStore = null;
            ddlProperty.ClearSelection();
            ddlTransactionType.ClearSelection();
            txtStartDate.Text = string.Empty;
            txtEndDate.Text = string.Empty;
            lblSearchStatus.Text = string.Empty;
            BindOuterGrid();
        }

        protected void gvPlayerOverflowEarning_PageIndexChanged(object sender, EventArgs e)
        {
            int skip = 0;
            if (gvPlayerOverflowEarning.PageIndex + 1 == gvPlayerOverflowEarning.PageCount)
            {
                skip = gvPlayerOverflowEarning.PageSize * gvPlayerOverflowEarning.PageCount * ((gvPlayerOverflowEarning.PageIndex + 1) / gvPlayerOverflowEarning.PageCount);
            }
            BindOuterGrid(skip);
        }

        protected void gvPlayerOverflowEarning_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvPlayerOverflowEarning.PageIndex = e.NewPageIndex;
        }

        protected void gvPlayerOverflowEarning_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if (Regex.IsMatch((e.Row.FindControl("lblBucketAmount") as Label).ToolTip, INSIDE_PARENTHESIS_REGEX))
                {
                    e.Row.Cells[1].ForeColor = Color.Red;
                }
                var gamingDay = Convert.ToDateTime(((GridView)sender).DataKeys[e.Row.RowIndex].Value);
                var childGrid = (GridView)(e.Row.FindControl("gvPlayerTransactions"));
                BindInnerGrid(childGrid, gamingDay);
            }
        }

        protected string MyNewRow(object gamingDate)
        {
            string formatedString = string.Empty;
            if (gamingDate != null)
            {
                string id = string.Format("tr{0}", gamingDate.ToString().Split(' ')[0].Replace('/', '-'));
                formatedString = String.Format(@"</td></tr><tr id ='{0}' class='collapsed-row'><td colspan='100' style='padding:0px; margin:0px;'>", id);
            }
            return formatedString;
        }

        private void BindEarningDetails(long ratingId, string transInitiator)
        {
            DataSet dsRatings = null;
            if (transInitiator != null)
            {
                DashBoardTPEarningsManager objDashBoardTPEarningsManager = new DashBoardTPEarningsManager();
                switch (transInitiator.ToUpper())
                {
                    case TYPE_SLOTS:
                    case TYPE_MANUALSLOT:
                        dsRatings = objDashBoardTPEarningsManager.GetDashBoardTierPointRatingSlotGamesGetById(ratingId);
                        break;

                    case TYPE_TABLES:
                    case TYPE_MANUALTABLE:
                    case TYPE_BINGO:
                    case TYPE_POKER:
                    case TYPE_RACE:
                    case TYPE_KENO:
                        dsRatings = objDashBoardTPEarningsManager.GetDashBoardTierPointRatingsTablesGamesGetById(ratingId);
                        break;

                    case TYPE_RETAIL:
                        dsRatings = objDashBoardTPEarningsManager.GetDashBoardRatingRetailGetById(ratingId);
                        break;

                    case TYPE_HOTEL:
                        dsRatings = objDashBoardTPEarningsManager.GetDashBoardRatingHotelGetById(ratingId);
                        break;

                    case TYPE_PARIMUTUAL:
                        dsRatings = objDashBoardTPEarningsManager.GetDashBoardRatingParimutuelGetById(ratingId);
                        break;

                    case TYPE_OTHER:
                        dsRatings = objDashBoardTPEarningsManager.GetDashBoardRatingOtherGetById(ratingId);
                        break;
                }
            }
            BindRatingsGrid(dsRatings);
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowEarningDetailsModal();", true);
        }

        private void BindRatingsGrid(DataSet dsRatings)
        {
            if (dsRatings == null || dsRatings.Tables[0].Rows.Count <= 0)
            {
                dvRatingView.Visible = false;
            }
            else
            {
                WebAppPageHelper.ModifyRatingDataUsingGroupPermissionColumnWise(dsRatings, (GroupPermissionInfo)Session["GROUPPERMISSIONS"]);

                dvRatingView.Visible = true;
                dvRatingView.DataSource = dsRatings;
                dvRatingView.DataBind();
            }
        }

        private void BindAdjustmentDetails()
        {
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowAdjustmentDetailsModal();", true);
        }

        protected void gvPlayerTransactions_PageIndexChanged(object sender, EventArgs e)
        {
            GridView childGrid = (GridView)sender;
            int skip = 0;
            if (childGrid.PageIndex + 1 == childGrid.PageCount)
            {
                skip = childGrid.PageSize * childGrid.PageCount * ((childGrid.PageIndex + 1) / childGrid.PageCount);
            }
            var gamingDay = Convert.ToDateTime(((GridView)sender).DataKeys[0].Values["GamingDate"]);
            BindInnerGrid((GridView)sender, gamingDay, skip);
            var id = gamingDay.ToString().Split(' ')[0].Replace('/', '-');
            ScriptManager.RegisterStartupScript(Page, GetType(), "ToggleGridPanel", string.Format("ToggleGridPanel('{0}')", id), true);
        }

        protected void gvPlayerTransactions_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            ((GridView)sender).PageIndex = e.NewPageIndex;
        }

        protected void gvPlayerTransactions_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow && Regex.IsMatch((e.Row.FindControl("lblAmount") as Label).ToolTip, INSIDE_PARENTHESIS_REGEX))
            {
                e.Row.Cells[6].ForeColor = Color.Red;
            }


            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                LinkButton lnkReassign = (e.Row.FindControl("lnkReassign") as LinkButton);
                LinkButton lnkReinstate = (e.Row.FindControl("lnkReinstate") as LinkButton);
                lnkReassign.AddCssClass("disabled");
                lnkReinstate.AddCssClass("disabled");

                if (Session["GROUPPERMISSIONS"] != null)
                {
                    objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                }
                if (objGroupPermission != null)
                {
                    lnkReassign.Enabled = objGroupPermission.REASSIGNOVERFLOWRATING;
                    lnkReinstate.Enabled = objGroupPermission.REINSTATEOVERFLOWRATINGS;

                    if (lnkReassign.Enabled)
                    {
                        lnkReassign.RemoveCssClass("disabled");
                    }
                    if (lnkReinstate.Enabled)
                    {
                        lnkReinstate.RemoveCssClass("disabled");
                    }
                }
            }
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

        private List<BucketViewInfo> ValidateBucketViews(List<BucketViewInfo> bucketViewsList)
        {
            // Get all active consolidatedbucketviews whoses ny one of the bucket is active/notstarted
            // Get active Defaultbucketviews who not part of consolidated bucket view and their bucket is on active/notstarted state

            List<BucketViewInfo> extendedBucketViewList = bucketViewsList;
            List<Ati.Buckets.Models.BO.BucketStore.BucketInfo> bucketInfos = BucketApiHandler.ApiAccess.GetAllExtendedBuckets();
            Dictionary<int, List<int>> dictBucketViewBucketMapping = new Dictionary<int, List<int>>(); // bucketid, list<bucketViewid>
            Dictionary<int, bool> dictBucketStatus = new Dictionary<int, bool>(); // bucket and bucektstatus
            Dictionary<long, bool> dictAuthorisation = new Dictionary<long, bool>();
            var currentPropertyDateTime = WebAppPageHelper.GetPropertyDateTime(Convert.ToInt64(Session["DefaultProp"]));

            bucketInfos.ForEach(bkt =>
            {
                if (!dictBucketStatus.ContainsKey(bkt.ID))
                {
                    dictBucketStatus.Add(bkt.ID, IsBucketValid(bkt, currentPropertyDateTime));
                }
            });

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

            List<long> adGroupList = GetAdGroupList();

            defaultbucketviews = bucketViewsList.CheckBucketViewPermission(defaultbucketviews, adGroupList);

            defaultbucketviews.ForEach(x =>
            {
                int id = x.BucketInfo.FirstOrDefault().Id;
                var info = bucketInfos?.FirstOrDefault(y => y.ID == id);
                if (!dictAuthorisation.ContainsKey(x.Id))
                {
                    bool isFunctionAuth = info != null && info.IsFunctionalAuthorization;
                    dictAuthorisation.Add(x.Id, isFunctionAuth);
                }
            });
            Session["OverflowAuthorisationDict"] = dictAuthorisation;
            Session["BucketInfo"] = bucketInfos;
            return defaultbucketviews.OrderBy(x => x.DisplayName).ToList();
        }

        private void BindBucketView()
        {
            try
            {
                List<BucketViewInfo> extendedBucketViewList = BucketApiHandler.ApiAccess.GetAllBucketViews()
                                    ?.Where(x => (!x.PrimaryBucketViewId.HasValue || x.PrimaryBucketViewId == 0))?.ToList();

                if (extendedBucketViewList != null && extendedBucketViewList.Any())
                {
                    extendedBucketViewList = ValidateBucketViews(extendedBucketViewList);
                    extendedBucketViewList = extendedBucketViewList != null ? BucketViewHelper.FilterOutPointInTimeBucketViews(extendedBucketViewList) : extendedBucketViewList;
                    ddlBucketType.DataSource = extendedBucketViewList?.OrderBy(l => l.DisplayName);
                    ddlBucketType.DataTextField = "DisplayName";
                    ddlBucketType.DataValueField = "Id";
                    ddlBucketType.DataBind();
                    BucketViewCollection = extendedBucketViewList;
                }
            }
            catch (Exception ex)
            {
                lblErrorMsg.Text = Localize("ErrorMessage");
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private void BindFilterData()
        {
            try
            {
                //BindProperty
                PropertyManager propertyManager = new PropertyManager();
                List<ATI.Loyalty.Common.Shared.Property> lstProperty = new List<ATI.Loyalty.Common.Shared.Property>();
                lstProperty = propertyManager.GetAllProperties(true);
                lstProperty.OrderBy(x => x.PropertyName).ToList();
                lstProperty.Insert(0, new ATI.Loyalty.Common.Shared.Property { PropertyID = -1, PropertyName = "--Select Property--" });
                ddlProperty.DataSource = lstProperty;
                ddlProperty.DataTextField = "PropertyName";
                ddlProperty.DataValueField = "PropertyID";
                ddlProperty.DataBind();

                //BindTransactionType
                List<BusinessTransactionType.TransactionTypes> lstTransTypes = new List<BusinessTransactionType.TransactionTypes>();
                DAL.TransactionTypeDal dal = new DAL.TransactionTypeDal();
                lstTransTypes = dal.GetTransactionInitiators();
                lstTransTypes = lstTransTypes.Where(x => x.IsVisible).ToList();
                lstTransTypes = lstTransTypes?.OrderBy(x => x.Description).ToList();
                lstTransTypes.Insert(0, new BusinessTransactionType.TransactionTypes { TransactionTypeID = -1, Description = "--Select Transaction Type--" });
                ddlTransactionType.DataSource = lstTransTypes;
                ddlTransactionType.DataTextField = "Description";
                ddlTransactionType.DataValueField = "TransactionTypeID";
                ddlTransactionType.DataBind();

                //GamingDate
                txtStartDate.Text = string.Empty;
                txtEndDate.Text = string.Empty;
            }
            catch (Exception ex)
            {
                lblErrorMsg.Text = Localize("ErrorMessage");
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        protected string FormatAmount(object amount, object symbol, object precision, object gamingDate = null)
        {
            if (gamingDate != null)
            {
                var parentValue = PlayerEarningsStore.Find(x => x.GamingDate == Convert.ToDateTime(gamingDate));
                symbol = parentValue.CurrencySymbol;
                precision = parentValue.DataPrecision;
            }
            string formattedAmount = string.Empty;
            decimal value = Convert.ToDecimal(amount);
            string decimalFormat = $"F{precision}";
            decimal step = (decimal)Math.Pow(10, Convert.ToDouble(precision));
            value = (Math.Truncate(step * value)) / step;

            if (value >= 0)
            {
                formattedAmount = string.Format("{0}{1}", symbol?.ToString() ?? string.Empty, value.ToString(decimalFormat));
            }
            else
            {
                value = -value;
                formattedAmount = string.Format("({0}{1})", symbol?.ToString() ?? string.Empty, value.ToString(decimalFormat));
            }
            return formattedAmount;
        }

        protected string FormatDateTime(object dto)
        {
            TimeZoneInfo localZone = null;
            if (base.Session["TimeZone"] != null)
            {
                localZone = TimeZoneInfo.FindSystemTimeZoneById(base.Session["TimeZone"].ToString());
            }
            if (localZone != null)
            {
                var newdateTime = TimeZoneInfo.ConvertTimeFromUtc((DateTimeOffset.Parse(dto.ToString())).UtcDateTime, localZone);
                return newdateTime.ToString(new CultureInfo(hidDateFormat.Value));
            }
            else
            {
                return Convert.ToDateTime(dto).ToString(new CultureInfo(hidDateFormat.Value));
            }
        }

        protected string FormatGamingDate(object date)
        {
            var newdate = Convert.ToDateTime(date).ToString("d", new CultureInfo(hidDateFormat.Value));
            return newdate;
        }

        protected string CheckLength(object val)
        {
            if (val != null && !string.IsNullOrEmpty(val.ToString()))
            {
                if (val.ToString().Length > 15)
                {
                    return string.Format("{0}...", val.ToString().Substring(0, 15));
                }
                return val.ToString();
            }
            return "NA";
        }

        protected void gvAdjustmentDetails_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow && Regex.IsMatch((e.Row.FindControl("lblAmount") as LinkButton).ToolTip, INSIDE_PARENTHESIS_REGEX))
            {
                e.Row.Cells[4].ForeColor = Color.Red;
            }
        }

        protected void gvEarningDetails_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow && Regex.IsMatch((e.Row.FindControl("lblAmount") as Label).ToolTip, INSIDE_PARENTHESIS_REGEX))
            {
                e.Row.Cells[4].ForeColor = Color.Red;
            }
        }

        protected void gvPlayerTransactions_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName.Equals("Page"))
            {
                return;
            }
            EnableDisableControls(false);
            int index = Convert.ToInt32(e.CommandArgument);
            var transId = Convert.ToInt64(((GridView)sender).DataKeys[index].Values["TransactionID"]);
            var row = PlayerEarningTransactionStore?.Find(x => x.TransactionID == transId);
            if (e.CommandName.Equals("View"))
            {
                try
                {
                    gvEarningDetails.DataSource = new List<PlayerEarningTransactions>() { row };
                    gvEarningDetails.DataBind();
                    long ratingId = row.RatingID;
                    string transInitiator = row.TransactionType;
                    litRating.Text = row.RuleName;
                    BindEarningDetails(ratingId, transInitiator);
                    upEarningModal.Update();
                }
                catch (Exception ex)
                {
                    lblErrorMsg.Text = Localize("ErrorMessage");
                    ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
                }
            }
            else if (e.CommandName.Equals("RowReassign"))
            {
                ViewState["Earning"] = FormatAmount(row.Amount, string.Empty, row.DataPrecision);
                ViewState["PropertyId"] = row.PropertyId.ToString();
                ViewState["GamingDate"] = row.GamingDate.ToString();
                ViewState["TransactionDate"] = row.TransactionDTO.ToString();
                ViewState["TransactionDTO"] = row.TransactionDTO.ToString();
                ViewState["BucketViewId"] = row.BucketViewId.ToString();
                ViewState["RatingId"] = row.RatingID;
                ViewState["TransactionType"] = row.TransactionType;
                ViewState["TransactionId"] = row.TransactionID;
                ViewState["BucketName"] = row.Bucket;
                ViewState["RuleID"] = row.RuleId;
                ViewState["EarningType"] = row.EarningTypeName;
                btnReassign_Click(null, null);
            }
            else if (e.CommandName.Equals("RowReinstate"))
            {
                ViewState["Earning"] = FormatAmount(row.Amount, string.Empty, row.DataPrecision);
                ViewState["PropertyId"] = row.PropertyId.ToString();
                ViewState["GamingDate"] = row.GamingDate.ToString();
                ViewState["TransactionDate"] = row.TransactionDTO.ToString();
                ViewState["TransactionDTO"] = row.TransactionDTO.ToString();
                ViewState["BucketViewId"] = row.BucketViewId.ToString();
                ViewState["RatingId"] = row.RatingID;
                ViewState["TransactionType"] = row.TransactionType;
                ViewState["TransactionId"] = row.TransactionID;
                ViewState["BucketName"] = row.Bucket;
                ViewState["RuleID"] = row.RuleId;
                ViewState["EarningType"] = row.EarningTypeName;
                btnReinstate_Click(null, null);
            }

            var gamingDay = Convert.ToDateTime(((GridView)sender).DataKeys[index].Values["GamingDate"]);
            var id = gamingDay.ToString().Split(' ')[0].Replace('/', '-');
            ScriptManager.RegisterStartupScript(Page, GetType(), "ToggleGridPanel", string.Format("ToggleGridPanel('{0}')", id), true);
        }

        private void BindReassignDetails(string bucketName, decimal amount, long bucketViewId, long propertyId)
        {
            lblTextBucketName.Text = bucketName;
            lblTextEarning.Text = amount.ToString();
            DataSet ds = BindExchangeBucketViews(bucketViewId, propertyId);
            ReassignData = ds;
            if (ds != null && ds.Tables.Count > 0)
            {
                var ratiolist = ds.Tables[0].AsEnumerable().Where(x => x.Field<short>("BucketViewID") == Convert.ToInt16(ddlBucketName.SelectedValue))?.FirstOrDefault();
                var ratio = ratiolist.Field<decimal>("Ratio");
                short precision = 1;
                if (Session["BucketInfo"] != null)
                {
                    List<BucketInfo> bucketInfos = Session["BucketInfo"] as List<BucketInfo>;
                    var bucketView = BucketViewCollection?.Where(x => x.Id == Convert.ToInt16(ddlBucketName.SelectedValue)).FirstOrDefault();
                    var bucketInfo = bucketInfos.Where(x => x.ID == bucketView?.BucketInfo.FirstOrDefault()?.Id).FirstOrDefault();
                    precision = bucketInfo != null ? bucketInfo.DataPrecision : precision;
                }
                lblTextToEarning.Text = FormatAmount(Convert.ToString((ratio * amount)), string.Empty, precision, null);

                lblTextEarningRatio.Text = Convert.ToString(decimal.Round(ratio, 2));
                ViewState["BucketView"] = ddlBucketName.SelectedItem.Text;
                ViewState["BucketViewId"] = ddlBucketName.SelectedValue;
                var bucketConversionId = ds.Tables[0].AsEnumerable().Where(x => x.Field<short>("BucketViewID") == Convert.ToInt64(ddlBucketName.SelectedValue)).Select(x => x.Field<long>("BucketConversionID")).FirstOrDefault();
                ViewState["BucketConversionId"] = bucketConversionId;
            }
        }

        private DataSet BindExchangeBucketViews(long bucketViewId, long propertyId)
        {
            OverflowEarningsManager overflowEarningsManager = new OverflowEarningsManager();
            var ds = overflowEarningsManager.GetBucketConversionByBucketProperty(bucketViewId, propertyId);
            if (ds != null && ds.Tables.Count > 0)
            {
                var dt = ds.Tables[0];
                List<long> adGroupList = GetAdGroupList();
                List<BucketViewAdGroup> lstbucketViewADGroup = new List<BucketViewAdGroup>();
                lstbucketViewADGroup.AddRange(_bucketPermissionDal.GetAllBucketViewAdGroup(adGroupList));

                lstbucketViewADGroup = lstbucketViewADGroup.Where(x => x.IsActive).ToList();
                foreach (DataRow dr in dt.Rows)
                {
                    if (lstbucketViewADGroup?.Where(x => x.BucketViewId == Convert.ToInt64(dr["BucketViewId"])).FirstOrDefault() == null)
                        dr.Delete();
                }
                dt.AcceptChanges();
                string rowFilter = "BucketViewId<>" + bucketViewId;
                if (dt != null)
                {
                    var dr = dt.AsDataView();
                    dr.RowFilter = rowFilter;
                    ddlBucketName.DataSource = dr;
                    ddlBucketName.DataTextField = "BucketViewDisplayName";
                    ddlBucketName.DataValueField = "BucketViewId";
                    ddlBucketName.DataBind();
                    if (dr.Count == 0)
                    {
                        ds = new DataSet();
                        lblReassignErrorMsg.Text = "No earning exchange configured.";
                        btnConfirmReassign.Visible = false;
                    }
                    else
                    {
                        lblReassignErrorMsg.Text = string.Empty;
                        btnConfirmReassign.Visible = true;
                    }
                }
            }
            ReassignData = ds;
            return ds;
        }
        protected void btnCancelReinstate_Click(object sender, EventArgs e)
        {
            updOverflowEarningGrid.Update();
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "HideReinstateModal();", true);
        }

        protected void btnConfirmReinstate_Click(object sender, EventArgs e)
        {
            ViewState["EarningAction"] = "Reinstate";
            bool isAuthorise = true;
            Dictionary<long, bool> dictAuthorisation = new Dictionary<long, bool>();
            if (Session["OverflowAuthorisationDict"] != null)
            {
                dictAuthorisation = Session["OverflowAuthorisationDict"] as Dictionary<long, bool>;
            }
            if (dictAuthorisation != null && dictAuthorisation.Any())
            {
                isAuthorise = dictAuthorisation.Where(x => x.Key.ToString() == ddlBucketType.SelectedValue).FirstOrDefault().Value;
            }
            var overridedal = new OverrideDAL();
            UC_X_OverrideType overridetype = overridedal.GetUC_X_OverrideTypeList((long)OverRideType.OverflowEarningsReinstate)[0];
            ViewState["Override"] = overridetype;

            if ((overridetype.RequireComment || overridetype.RequirePassword || overridetype.RequireReason ||
                overridetype.ShowComment || overridetype.ShowPassword || overridetype.ShowReason) && isAuthorise)
            {
                ShowHideAuthorisationPanel(overridetype);
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "Reinstate Popup", "HideReinstateModal(); ShowAuthorisationModal();", true);
                upAuthorisationModal.Update();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "Reinstate Popup", "HideReinstateModal();", true);
                ViewState["Comments"] = null;
                ViewState["PasswordUsed"] = null;
                ViewState["ReasonId"] = null;
                ViewState["OverrideTypeId"] = null;
                ReinstateEarnings();
            }
        }

        protected void btnConfirmReassign_Click(object sender, EventArgs e)
        {
            ViewState["Earning"] = lblTextToEarning.Text;
            ViewState["EarningAction"] = "Reassign";
            bool isAuthorise = true;
            Dictionary<long, bool> dictAuthorisation = new Dictionary<long, bool>();
            if (Session["OverflowAuthorisationDict"] != null)
            {
                dictAuthorisation = Session["OverflowAuthorisationDict"] as Dictionary<long, bool>;
            }
            if (dictAuthorisation != null && dictAuthorisation.Any())
            {
                isAuthorise = dictAuthorisation.Where(x => x.Key.ToString() == ddlBucketType.SelectedValue).FirstOrDefault().Value;
            }
            var overridedal = new OverrideDAL();
            UC_X_OverrideType overridetype = overridedal.GetUC_X_OverrideTypeList((long)OverRideType.OverflowEarningsReassign)[0];
            ViewState["Override"] = overridetype;
            if ((overridetype.RequireComment || overridetype.RequirePassword || overridetype.RequireReason ||
                overridetype.ShowComment || overridetype.ShowPassword || overridetype.ShowReason) && isAuthorise)
            {
                ShowHideAuthorisationPanel(overridetype);
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "Reassign Popup", "HideReassignModal(); ShowAuthorisationModal();", true);
                upAuthorisationModal.Update();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "Reassign Popup", "HideReassignModal(); ShowAuthorisationModal();", true);
                ViewState["Comments"] = null;
                ViewState["ReasonId"] = null;
                ViewState["PasswordUsed"] = null;
                ViewState["OverrideTypeId"] = null;
                ReassignEarnings();
            }

        }


        protected void btnCancelReassign_Click(object sender, EventArgs e)
        {
            updOverflowEarningGrid.Update();
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "HideReassignModal();", true);
        }

        protected void btnConfirm_Click(object sender, EventArgs e)
        {
            btnGetResult_Click(null, null);
            updOverflowEarningGrid.Update();
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "HideConfirmModal();", true);
        }

        protected void ddlBucketName_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (ReassignData != null && ReassignData.Tables.Count > 0)
                {
                    String connString = ConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ConnectionString;
                    var ratiolist = ReassignData.Tables[0].AsEnumerable().Where(x => x.Field<short>("BucketViewID") == Convert.ToInt16(ddlBucketName.SelectedValue)).FirstOrDefault();
                    var ratio = ratiolist.Field<decimal>("Ratio");
                    short precision = 1;
                    if (Session["BucketInfo"] != null)
                    {
                        List<BucketInfo> bucketInfos = Session["BucketInfo"] as List<BucketInfo>;
                        var bucketView = BucketViewCollection?.Where(x => x.Id == Convert.ToInt16(ddlBucketName.SelectedValue)).FirstOrDefault();
                        var bucketInfo = bucketInfos.Where(x => x.ID == bucketView?.BucketInfo.FirstOrDefault()?.Id).FirstOrDefault();
                        precision = bucketInfo != null ? bucketInfo.DataPrecision : precision;
                    }
                    lblTextToEarning.Text = FormatAmount(Convert.ToString((ratio * Convert.ToDecimal(ViewState["Earning"]))), string.Empty, precision, null);
                    lblTextEarningRatio.Text = Convert.ToString(decimal.Round(ratio, 2));
                    ViewState["BucketView"] = ddlBucketName.SelectedItem.Text;
                    ViewState["BucketViewId"] = ddlBucketName.SelectedValue;
                    var bucketConversionId = ReassignData.Tables[0].AsEnumerable().Where(x => x.Field<short>("BucketViewID") == Convert.ToInt64(ddlBucketName.SelectedValue)).Select(x => x.Field<long>("BucketConversionID")).FirstOrDefault();
                    ViewState["BucketConversionId"] = bucketConversionId;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("ddlBucketName_SelectedIndexChanged", "DashBoardOverflowEarnings", ex.Message);
            }
        }
        protected void btnAuthorizeConfirm_Click(object sender, EventArgs e)
        {
            var overridedal = new OverrideDAL();
            UC_X_OverrideType overridetype = ViewState["Override"] as UC_X_OverrideType;
            if (Authorize(overridetype))
            {
                if (ViewState["EarningAction"].ToString() == "Reassign")
                {
                    ReassignEarnings();
                }
                else
                {
                    ReinstateEarnings();
                }
            }
        }
        protected void btnAuthorizeCancel_Click(object sender, EventArgs e)
        {
            updOverflowEarningGrid.Update();
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "HideAuthorisationModal();", true);
        }

        #region Private Methods
        private void ReinstateEarnings()
        {
            string header = "SUCCESS";
            EnableDisableControls(false);
            ViewState["BucketConversionId"] = null;
            string errorMessage = string.Empty;
            if (Session["PlayerId"] == null)
            {
                errorMessage = Localize("INVALID_SESSION");
            }
            else
            {
                errorMessage = BucketApiHandler.ApiAccess.PostPlayerEarnings(Convert.ToInt64(Session["PlayerId"]), GetPlayerEarningsMessage());
            }
            if (string.IsNullOrEmpty(errorMessage))
            {
                lblConfirmText.Text = string.Format($"Earnings of {ViewState["Earning"]} has been reinstated for {ViewState["BucketName"]}.");
                UpdateStatus();
            }
            else
            {
                header = "ERROR!";
                lblConfirmText.Text = string.Format($"{errorMessage}");
            }
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "HideAuthorisationModal();HideReinstateModal(); ShowConfirmModal('" + header + "');", true);
            updVerifyModal.Update();
            EnableDisableControls(false);
        }
        private void UpdateStatus()
        {
            long loginUserId;
            var loginId = Convert.ToString(HttpContext.Current.Session["LoginUserId"]);
            long.TryParse(loginId, out loginUserId);
            long? bucketConversionId = null;

            if (ViewState["BucketConversionId"] != null)
            {
                bucketConversionId = Convert.ToInt64(ViewState["BucketConversionId"]);
            }
            OverflowEarningsManager overflowEarningsManager = new OverflowEarningsManager();
            overflowEarningsManager.UpdateEarningStatus(Convert.ToInt64(ViewState["TransactionId"]), false, bucketConversionId, Convert.ToInt32(loginUserId), (short)InterfacesEnum.OasisLoyaltyWeb, Convert.ToInt64(Session["DefaultProp"]));
        }
        private void EnableDisableControls(bool enable)
        {
            btnReinstate.Enabled = enable;
            btnReassign.Enabled = enable;
        }
        private void ReassignEarnings()
        {
            string header = "SUCCESS";
            EnableDisableControls(false);
            string errorMessage = string.Empty;
            if (Session["PlayerId"] == null)
            {
                errorMessage = Localize("INVALID_SESSION");
            }
            else
            {
                errorMessage = BucketApiHandler.ApiAccess.PostPlayerEarnings(Convert.ToInt64(Session["PlayerId"]), GetPlayerEarningsMessage());
            }
            if (string.IsNullOrEmpty(errorMessage))
            {
                lblConfirmText.Text = string.Format($"Earnings of {ViewState["Earning"]} has been reassigned for {ViewState["BucketView"]}.");
                UpdateStatus();
            }
            else
            {
                header = "ERROR!";
                lblConfirmText.Text = string.Format($"{errorMessage}");
            }
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "HideAuthorisationModal(); ShowConfirmModal('" + header + "');", true);
            updVerifyModal.Update();
            EnableDisableControls(false);
        }
        private void ShowHideAuthorisationPanel(UC_X_OverrideType overridetype)
        {
            PlayerManager objPlayerManager = new PlayerManager();
            ddlreason.DataSource = objPlayerManager.GetOverrideReasons(overridetype.OverrideTypeId);
            ddlreason.DataTextField = "OverrideReason";
            ddlreason.DataValueField = "ID";
            ddlreason.DataBind();
            ddlreason.Items.Insert(0, new ListItem("Select Reason", "0"));
            pnlPassword.Visible = overridetype.ShowPassword;
            pnlComment.Visible = overridetype.ShowComment;
            pnlReason.Visible = overridetype.ShowReason;
            lblReqdPassword.Visible = overridetype.RequirePassword;
            lblReqdReason.Visible = overridetype.RequireReason;
            lblReqdComment.Visible = overridetype.RequireComment;
            txtComment.Text = string.Empty;
            txtPassword.Text = string.Empty;
            lblError.Text = string.Empty;
        }
        private EarningRequestMessage GetPlayerEarningsMessage()
        {
            long loginUserId;
            var loginId = Convert.ToString(HttpContext.Current.Session["LoginUserId"]);
            long.TryParse(loginId, out loginUserId);
            EarningRequestMessage requestMessage = new EarningRequestMessage();
            requestMessage.Amount = Convert.ToDecimal(ViewState["Earning"]);
            requestMessage.BucketViewId = Convert.ToInt32(ViewState["BucketViewId"]);
            requestMessage.PlayerId = Convert.ToInt64(Session["PlayerId"]);
            requestMessage.PropertyId = Convert.ToInt64(ViewState["PropertyId"]);
            requestMessage.DefaultPropertyId = Convert.ToInt64(Session["DefaultProp"]);
            requestMessage.UserId = loginUserId;
            requestMessage.PropertyGroupList = ViewState["PropertyId"].ToString();
            requestMessage.TransactionTypeId = TransactionTypesEnum.Earning;
            requestMessage.InterfaceId = InterfacesEnum.OasisLoyaltyWeb;
            requestMessage.RuleID = Convert.ToInt64(ViewState["RuleID"]);
            requestMessage.RatingID = Convert.ToInt64(ViewState["RatingId"]);
            requestMessage.GamingDate = Convert.ToDateTime(ViewState["GamingDate"]);
            requestMessage.RatingType = ViewState["TransactionType"].ToString();
            requestMessage.TransactionDTO = DateTimeOffset.Parse(ViewState["TransactionDTO"].ToString());
            requestMessage.TransactionDateTime = Convert.ToDateTime(ViewState["TransactionDate"]);
            requestMessage.IsReinstateOrReassign = true;
            requestMessage.EarningTypeName = ViewState["EarningType"].ToString().Trim();
            requestMessage.UserIp = Request.UserHostAddress;
            requestMessage.Comments = null;
            requestMessage.OverrideTypeId = null;
            requestMessage.PasswordUsed = null;
            requestMessage.ReasonID = null;
            if (ViewState["ReasonId"] != null)
            {
                requestMessage.ReasonID = Convert.ToInt64(ViewState["ReasonId"]);
            }
            if (ViewState["PasswordUsed"] != null)
            {
                requestMessage.PasswordUsed = Convert.ToBoolean(ViewState["PasswordUsed"]);
            }
            if (ViewState["Comments"] != null)
            {
                requestMessage.Comments = ViewState["Comments"].ToString();
            }
            if (ViewState["OverrideTypeId"] != null)
            {
                requestMessage.OverrideTypeId = Convert.ToInt64(ViewState["OverrideTypeId"]);
            }
            if (ViewState["BucketConversionId"] != null)
            {
                requestMessage.IsReassign = true;
            }
            return requestMessage;
        }
        private bool Authorize(UC_X_OverrideType overridetype)
        {
            bool result = false;
            var objLoginManager = new LoginManager();
            List<ActiveDirectoryGroupInfo> lstActiveDirGrpInfo = null;
            try
            {
                if (overridetype.ShowPassword && overridetype.RequirePassword && txtPassword.Text == string.Empty)
                {
                    lblError.Text = Resource.Enter_Password;
                }
                else if (overridetype.ShowReason && overridetype.RequireReason && (ddlreason.SelectedValue == "-1" || ddlreason.SelectedValue == "0"))
                {
                    lblError.Text = Resource.Select_Reason;
                }
                else if (overridetype.ShowComment && overridetype.RequireComment && txtComment.Text == string.Empty)
                {
                    lblError.Text = Resource.Enter_Comment;
                }
                else if (overridetype.ShowPassword && overridetype.RequirePassword)
                {
                    SessionInfo objSessionInfo = (SessionInfo)Session["UserSessionData"];
                    ADConfigSettingsInfo objConfigDetails = objLoginManager.getADSettingsDetails(objSessionInfo.ADGroupName);
                    lstActiveDirGrpInfo = objLoginManager.getADUserGroup(objConfigDetails, objSessionInfo.LoginName.Trim(), txtPassword.Text);
                    if (lstActiveDirGrpInfo != null && lstActiveDirGrpInfo.Count > 0)
                    {
                        lblError.Text = string.Empty;
                        result = true;
                    }
                }
                else
                {
                    lblError.Text = string.Empty;
                    result = true;
                }
                ViewState["Comments"] = !string.IsNullOrEmpty(txtComment.Text) ? txtComment.Text : null;
                ViewState["ReasonId"] = ddlreason.SelectedIndex != 0 ? ddlreason.SelectedValue : null;
                ViewState["PasswordUsed"] = !string.IsNullOrEmpty(txtPassword.Text) ? true : false;
                ViewState["OverrideTypeId"] = overridetype.OverrideTypeId;
            }
            catch (Exception)
            {
                lblError.Text = Resource.InvalidPassword;
            }
            return result;
        }
        private bool IsValidFilter()
        {
            lblSearchStatus.Text = string.Empty;
            DateTime? startDate = null;
            DateTime? endDate = null;

            try
            {
                if (!string.IsNullOrEmpty(txtStartDate.Text))
                {
                    startDate = Convert.ToDateTime(txtStartDate.Text);
                }
                if (!string.IsNullOrEmpty(txtEndDate.Text))
                {
                    endDate = Convert.ToDateTime(txtEndDate.Text);
                }
                if (startDate != null && endDate != null)
                {
                    if (startDate > endDate)
                    {
                        lblSearchStatus.Text = Localize("DateRangeErrorMessage");
                        return false;
                    }
                }
                return true;
            }
            catch
            {
                lblSearchStatus.Text = Localize("InvalidDateErrorMessage");
                return false;
            }
        }
        private void BindOuterGrid(int skip = 0, int top = 54)
        {
            List<PlayerEarnings> lstPlayerEarnings = new List<PlayerEarnings>();
            lstPlayerEarnings = PlayerEarningsStore;
            if (skip != 0 || !PlayerEarningsStore.Any())
            {
                var newPlayerEarnings = GetPlayerOverflowEarnings(skip, top);
                if (newPlayerEarnings != null && newPlayerEarnings.Any())
                {
                    lstPlayerEarnings.AddRange(new List<PlayerEarnings>(newPlayerEarnings));
                    PlayerEarningsStore = lstPlayerEarnings;
                }
            }
            gvPlayerOverflowEarning.DataSource = lstPlayerEarnings;
            gvPlayerOverflowEarning.DataBind();
        }
        private List<PlayerEarnings> GetPlayerOverflowEarnings(int skip, int top)
        {
            try
            {
                List<PlayerEarnings> lstPlayerEarnings = new List<PlayerEarnings>();
                long playerID = Convert.ToInt64(Session["PlayerId"]);
                int bucketViewID = -1;
                if (!string.IsNullOrEmpty(ddlBucketType.SelectedValue))
                {
                    bucketViewID = Convert.ToInt32(ddlBucketType.SelectedValue);
                }
                long? propertyID = null;
                int? typeID = null;
                DateTime? startDate = null;
                DateTime? endDate = null;

                if (ddlProperty?.SelectedValue != null && Convert.ToInt64(ddlProperty.SelectedValue) > 0)
                {
                    propertyID = Convert.ToInt64(ddlProperty.SelectedValue);
                }

                if (ddlTransactionType?.SelectedValue != null && Convert.ToInt32(ddlTransactionType.SelectedValue) > 0)
                {
                    typeID = Convert.ToInt32(ddlTransactionType.SelectedValue);
                }

                if (!string.IsNullOrEmpty(txtStartDate.Text))
                {
                    startDate = Convert.ToDateTime(txtStartDate.Text);
                }

                if (!string.IsNullOrEmpty(txtEndDate.Text))
                {
                    endDate = Convert.ToDateTime(txtEndDate.Text);
                }

                PlayerEarningSearchOption filters = new PlayerEarningSearchOption()
                {
                    BucketViewID = bucketViewID,
                    PropertyID = propertyID,
                    TransactionInitiatorID = typeID,
                    FromGamingDate = startDate,
                    ToGamingDate = endDate,
                    Top = top,
                    Skip = skip
                };
                lstPlayerEarnings = BucketApiHandler.ApiAccess.GetPlayerOverflowEarnings(playerID, filters);
                return lstPlayerEarnings;
            }
            catch (Exception ex)
            {
                lblErrorMsg.Text = Localize("ErrorMessage");
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
                return null;
            }
        }
        private void BindInnerGrid(GridView childGrid, DateTime gamingDate, int skip = 0, int top = 54)
        {
            List<PlayerEarningTransactions> lstPlayerEarningTrans = new List<PlayerEarningTransactions>();
            lstPlayerEarningTrans = PlayerEarningTransactionStore?.FindAll(x => x.GamingDate == gamingDate);
            if (skip != 0 || !lstPlayerEarningTrans.Any())
            {
                var newPlayerEarningTrans = GetPlayerOverflowEarningTransactions(gamingDate, skip, top);
                if (newPlayerEarningTrans != null && newPlayerEarningTrans.Any())
                {
                    newPlayerEarningTrans = newPlayerEarningTrans.OrderByDescending(x => x.TransactionDTO).ThenByDescending(x => x.TransactionID).ToList();
                    lstPlayerEarningTrans.AddRange(new List<PlayerEarningTransactions>(newPlayerEarningTrans));
                    lstPlayerEarningTrans = lstPlayerEarningTrans.Select(x => { if (string.IsNullOrWhiteSpace(x.Action)) x.Action = "NA"; return x; }).ToList();
                    var store = PlayerEarningTransactionStore;
                    store.AddRange(new List<PlayerEarningTransactions>(newPlayerEarningTrans));
                    PlayerEarningTransactionStore = store;
                }
            }
            childGrid.DataSource = lstPlayerEarningTrans;
            childGrid.DataBind();

            childGrid.Columns[6].Visible = BucketViewCollection.Find(x => x.Id == Convert.ToInt32(ddlBucketType.SelectedValue))?.IsConsolidatedBucketView ?? false;
        }
        private List<PlayerEarningTransactions> GetPlayerOverflowEarningTransactions(DateTime gamingDate, int skip, int top)
        {
            try
            {
                List<PlayerEarningTransactions> lstPlayerEarningTrans = new List<PlayerEarningTransactions>();
                long playerID = Convert.ToInt64(Session["PlayerId"]);
                int bucketViewID = Convert.ToInt32(ddlBucketType.SelectedValue);
                long? propertyID = null;
                int? typeID = null;
                long? ruleID = null;

                if (ddlProperty?.SelectedValue != null && Convert.ToInt64(ddlProperty.SelectedValue) > 0)
                {
                    propertyID = Convert.ToInt64(ddlProperty.SelectedValue);
                }

                if (ddlTransactionType?.SelectedValue != null && Convert.ToInt32(ddlTransactionType.SelectedValue) > 0)
                {
                    typeID = Convert.ToInt32(ddlTransactionType.SelectedValue);
                }

                PlayerEarningDetailSearchOption filters = new PlayerEarningDetailSearchOption()
                {
                    BucketViewID = bucketViewID,
                    GamingDate = gamingDate,
                    PropertyID = propertyID,
                    TransactionInitiatorID = typeID,
                    RuleID = ruleID,
                    Top = top,
                    Skip = skip
                };
                lstPlayerEarningTrans = BucketApiHandler.ApiAccess.GetPlayerOverflowEarningTransactionDetails(playerID, filters);
                return lstPlayerEarningTrans;
            }
            catch (Exception ex)
            {
                lblErrorMsg.Text = Localize("ErrorMessage");
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
                return null;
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
                    long PlayerId = Convert.ToInt64(Session["PlayerId"]);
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
        /// <summary>
        /// Determines whether [is player inactive].
        /// </summary>
        /// <returns>
        ///   <c>true</c> if [is player inactive]; otherwise, <c>false</c>.
        /// </returns>
        private bool IsPlayerInactive()
        {
            bool isMerge = false;
            bool isDeceased = false;
            bool isDap = false;
            long playerId = Convert.ToInt64(Session[GlobalConstants.PLAYERID]);
            Restrictions restriction;
            PlayerRestriction playerRestriction;
            PlayerManager objPM = new PlayerManager();
            isDeceased = objPM.PlayerDeceased(playerId);
            MergeAccountInquiryManager objMergeInquiryMgr = new MergeAccountInquiryManager();
            isMerge = objMergeInquiryMgr.IsPlayerMergeVictim(playerId);

            #region Validate Against Merge,DAP or Deceased
            if (isMerge || isDeceased || Archived)
            {
                inactivePlayerMessage = GlobalConstants.FUNCTIONNOTALLOWED;
                return true;
            }
            if (ViewState["TransactionType"] != null && Session[GlobalConstants.DEFAULTPROP] != null)
            {
                string transactionType = Convert.ToString(ViewState["TransactionType"]).Trim();
                long propertyId = Convert.ToInt64(Session[GlobalConstants.DEFAULTPROP]);
                _exclusionManager = new ExclusionManager(GlobalConstants.LOYALTYCONNSTRING);
                restriction = _exclusionManager.ResolveRestrictionFromTransactionInitiator(transactionType);
                playerRestriction = _exclusionManager.GetPlayerRestriction(propertyId, playerId, restriction, DateTime.Now, objGroupPermission.DAPOVERRIDE);
                isDap = playerRestriction.IsRestricted;
                inactivePlayerMessage = string.Format(GlobalConstants.CONFIGURABLE_EXCLUSION_MESSAGE, playerRestriction.ExclusionPlan != null ? playerRestriction.ExclusionPlan.ExclusionPlanName : string.Empty);
                inactivePlayerMessage = inactivePlayerMessage.Replace(GlobalConstants.SINGLE_QUOTE, GlobalConstants.REPLACE_SINGLE_QUOTE);
            }

            return isDap || isDeceased || isMerge;
            #endregion
        }

        #endregion
    }
}

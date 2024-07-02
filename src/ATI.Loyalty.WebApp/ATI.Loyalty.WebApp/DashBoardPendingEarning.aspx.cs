using System;
using System.Collections.Generic;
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
using Ati.Buckets.Models.BO.BucketView;
using Ati.Buckets.Models.BO.Earnings;
using Ati.Buckets.Models.Enums;
using Ati.Buckets.Models.Messages.Request;
using Ati.Buckets.Models.SearchOptions;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Common.Business.Manager.Class;
using ATI.Loyalty.Common.Business.Manager.Interface;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Enum;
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
using ATI.Loyalty.WebApp.Resources;
using ATI.Loyalty.WebApp.Utils;
using DAL = BUSINESS.DAL;
using BUSINESSEXT = BUSINESS.ExtendedBucketModels;

namespace ATI.Loyalty.WebApp
{
    public partial class DashBoardPendingEarning : BasePage
    {
        private GroupPermissionInfo objGroupPermission;
        private SessionInfo _objSessionInfoPage = null;
        private const string INSIDE_PARENTHESIS_REGEX = @"\(([^)]+)\)";  

        IExclusionManager _exclusionManager;
        string _inactivePlayerMessage = string.Empty;
        private List<PlayerEarnings> PlayerPendingEarningsStore
        {
            get => (ViewState["PlayerPendingEarningsStore"] != null) ? (List<PlayerEarnings>)ViewState["PlayerPendingEarningsStore"] : new List<PlayerEarnings>();
            set => ViewState["PlayerPendingEarningsStore"] = value;
        }

        private List<PlayerEarningTransactions> PlayerPendingEarningTransactionStore
        {
            get => (ViewState["PlayerPendingEarningTransactionStore"] != null) ? (List<PlayerEarningTransactions>)ViewState["PlayerPendingEarningTransactionStore"] : new List<PlayerEarningTransactions>();
            set => ViewState["PlayerPendingEarningTransactionStore"] = value;
        }

        private List<BucketViewInfo> BucketViewCollection
        {
            get => (ViewState["BucketViewCollection"] != null) ? (List<BucketViewInfo>)ViewState["BucketViewCollection"] : new List<BucketViewInfo>();
            set => ViewState["BucketViewCollection"] = value;
        }            


        /// <summary>
        /// Gets a value indicating whether this <see cref="DashBoardPendingEarnings"/> is archived.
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
                    DataTable dtPlayerArchivalStatus = objPlayerArchivalStatus.FetchPlayerArchivalStatus(Convert.ToInt64(Session["PlayerId"]));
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

        protected override void Render(HtmlTextWriter writer)
        {
            // Register controls for event validation
            foreach (GridViewRow row in gvPlayerPendingEarning.Rows)
            {
                var childGrid = (GridView)(row.FindControl("gvPlayerPendingTransactions"));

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
            if (this.ValidatePageOnInitialization("VIEWPENDINGEARN", "PENDING EARNINGS", ref _objSessionInfoPage, ref objGroupPermission, CommonPopup))
            {
                if (!IsPostBack)
                {
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "StopParent", "StopParent();", true);

                    if (Session["PlayerId"] == null || !objGroupPermission.VIEWPENDINGEARN)
                    {
                        string Msg = "User does not have permissions to use this function";
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), "DashBoard Pending Earning", "PumaMessage('" + Msg + "', 'DashBoard Pending Earning');", true);
                        return;
                    }
                    hidDateFormat.Value = HttpContext.Current.Request.UserLanguages[0];
                    BindBucketView();
                    BindFilterData();
                    PlayerPendingEarningsStore = null;
                    PlayerPendingEarningTransactionStore = null;
                    BindOuterGrid();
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
                PlayerPendingEarningsStore = null;
                PlayerPendingEarningTransactionStore = null;
                BindOuterGrid();
                updPendingEarningGrid.Update();
            }
            else
            {
                gvPlayerPendingEarning.DataSource = new List<PlayerEarnings>();
                gvPlayerPendingEarning.DataBind();
                updPendingEarningGrid.Update();
            }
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

        protected void ddlBucketType_SelectedIndexChanged(object sender, EventArgs e)
        {
            PlayerPendingEarningsStore = null;
            PlayerPendingEarningTransactionStore = null;
            ddlProperty.ClearSelection();
            ddlTransactionType.ClearSelection();
            txtStartDate.Text = string.Empty;
            txtEndDate.Text = string.Empty;
            lblSearchStatus.Text = string.Empty;
            BindOuterGrid();
        }

        protected void gvPlayerPendingEarning_PageIndexChanged(object sender, EventArgs e)
        {
            int skip = 0;
            if (gvPlayerPendingEarning.PageIndex + 1 == gvPlayerPendingEarning.PageCount)
            {
                skip = gvPlayerPendingEarning.PageSize * gvPlayerPendingEarning.PageCount * ((gvPlayerPendingEarning.PageIndex + 1) / gvPlayerPendingEarning.PageCount);
            }
            BindOuterGrid(skip);
        }

        protected void gvPlayerPendingEarning_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvPlayerPendingEarning.PageIndex = e.NewPageIndex;
        }

        protected void gvPlayerPendingEarning_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if (Regex.IsMatch((e.Row.FindControl("lblBucketAmount") as Label).ToolTip, INSIDE_PARENTHESIS_REGEX))
                {
                    e.Row.Cells[1].ForeColor = Color.Red;
                }
                var gamingDay = Convert.ToDateTime(((GridView)sender).DataKeys[e.Row.RowIndex].Value);
                var childGrid = (GridView)(e.Row.FindControl("gvPlayerPendingTransactions"));
                BindInnerGrid(childGrid, gamingDay);
            }
        }

        private void BindOuterGrid(int skip = 0, int top = 54)
        {
            List<PlayerEarnings> lstPlayerEarnings = new List<PlayerEarnings>();
            lstPlayerEarnings = PlayerPendingEarningsStore;
            if (skip != 0 || !PlayerPendingEarningsStore.Any())
            {
                var newPlayerEarnings = GetPlayerPendingEarnings(skip, top);
                if (newPlayerEarnings != null && newPlayerEarnings.Any())
                {
                    lstPlayerEarnings.AddRange(new List<PlayerEarnings>(newPlayerEarnings));
                    PlayerPendingEarningsStore = lstPlayerEarnings;
                }
            }
            gvPlayerPendingEarning.DataSource = lstPlayerEarnings;
            gvPlayerPendingEarning.DataBind();
        }

        private List<PlayerEarnings> GetPlayerPendingEarnings(int skip, int top)
        {
            try
            {
                List<PlayerEarnings> lstPlayerEarnings = new List<PlayerEarnings>();
                long playerID = Convert.ToInt64(Session["PlayerId"]);
                int bucketViewID = Convert.ToInt32(ddlBucketType.SelectedValue);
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
                lstPlayerEarnings = BucketApiHandler.ApiAccess.GetPlayerPendingEarnings(playerID, filters);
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
            lstPlayerEarningTrans = PlayerPendingEarningTransactionStore?.FindAll(x => x.GamingDate == gamingDate);
            if (skip != 0 || !lstPlayerEarningTrans.Any())
            {
                var newPlayerEarningTrans = GetPlayerPendingEarningTransactions(gamingDate, skip, top);
                if (newPlayerEarningTrans != null && newPlayerEarningTrans.Any())
                {
                    newPlayerEarningTrans = newPlayerEarningTrans.OrderByDescending(a => a.TransactionDTO).ThenByDescending(x => x.TransactionID).ToList();
                    lstPlayerEarningTrans.AddRange(new List<PlayerEarningTransactions>(newPlayerEarningTrans));
                    lstPlayerEarningTrans = lstPlayerEarningTrans.Select(x => { if (string.IsNullOrWhiteSpace(x.Action)) x.Action = "NA"; return x; }).ToList();
                    var store = PlayerPendingEarningTransactionStore;
                    store.AddRange(new List<PlayerEarningTransactions>(newPlayerEarningTrans));
                    PlayerPendingEarningTransactionStore = store;
                }
            }
            childGrid.DataSource = lstPlayerEarningTrans;
            childGrid.DataBind();
        }

        private List<PlayerEarningTransactions> GetPlayerPendingEarningTransactions(DateTime gamingDate, int skip, int top)
        {
            try
            {
                List<PlayerEarningTransactions> lstPlayerEarningTrans = new List<PlayerEarningTransactions>();
                long playerID = Convert.ToInt64(Session["PlayerId"]);
                int bucketViewID = Convert.ToInt32(ddlBucketType.SelectedValue);
                long? propertyID = null;
                int? typeID = null;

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
                    Top = top,
                    Skip = skip
                };
                lstPlayerEarningTrans = BucketApiHandler.ApiAccess.GetPlayerPendingEarningTransactionDetails(playerID, filters);
                return lstPlayerEarningTrans;
            }
            catch (Exception ex)
            {
                lblErrorMsg.Text = Localize("ErrorMessage");
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
                return null;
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

        protected void gvPlayerPendingTransactions_PageIndexChanged(object sender, EventArgs e)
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

        protected void gvPlayerPendingTransactions_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            ((GridView)sender).PageIndex = e.NewPageIndex;
        }

        protected void gvPlayerPendingTransactions_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow && Regex.IsMatch((e.Row.FindControl("lblAmount") as Label).ToolTip, INSIDE_PARENTHESIS_REGEX))
            {
                e.Row.Cells[6].ForeColor = Color.Red;
            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                //e.Row.Attributes["onclick"] = Page.ClientScript.GetPostBackClientHyperlink((GridView)sender, "Select$" + e.Row.RowIndex);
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
            Session["PendingAuthorisationDict"] = dictAuthorisation;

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
                List<BUSINESSEXT.TransactionTypes> lstTransTypes = new List<BUSINESSEXT.TransactionTypes>();
                DAL.TransactionTypeDal dal = new DAL.TransactionTypeDal();
                lstTransTypes = dal.GetTransactionInitiators();
                lstTransTypes = lstTransTypes.Where(x => x.IsVisible).ToList();
                lstTransTypes = lstTransTypes?.OrderBy(x => x.Description).ToList();
                lstTransTypes.Insert(0, new BUSINESSEXT.TransactionTypes { TransactionTypeID = -1, Description = "--Select Transaction Type--" });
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
                var parentValue = PlayerPendingEarningsStore.Find(x => x.GamingDate == Convert.ToDateTime(gamingDate));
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

        protected void gvEarningDetails_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow && Regex.IsMatch((e.Row.FindControl("lblAmount") as Label).ToolTip, INSIDE_PARENTHESIS_REGEX))
            {
                e.Row.Cells[4].ForeColor = Color.Red;
            }
        }

        protected void gvPlayerPendingTransactions_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName.Equals("Page"))
            {
                return;
            }
            if (e.CommandName.Equals("EditData"))
            {
                try
                {
                    int index = Convert.ToInt32(e.CommandArgument);
                    var transId = Convert.ToInt64(((GridView)sender).DataKeys[index].Values["TransactionID"]);
                    var row = PlayerPendingEarningTransactionStore?.Find(x => x.TransactionID == transId);
                    ViewState["TransactionId"] = row.TransactionID;
                    txtDateTime.Text = FormatDateTime(row.TransactionDTO).ToString();
                    txtLocation.Text = row.Property;
                    txtEarnedOn.Text = Convert.ToDateTime(FormatDateTime(row.TransactionDTO)).ToShortDateString().ToString();
                    txtValue.Text = FormatAmount(row.Amount, row.CurrencySymbol, row.DataPrecision);
                    ViewState["Earning"] = FormatAmount(row.Amount, string.Empty, row.DataPrecision);
                    txtTransactionType.Text = row.TransactionType;
                    ViewState["BucketViewId"] = row.BucketViewId;
                    ViewState["RatingId"] = row.RatingID;
                    ViewState["GamingDate"] = row.GamingDate;
                    ViewState["PropertyId"] = row.PropertyId;
                    ViewState["TransactionInitiator"] = row.TransactionInitiator;
                    ViewState["TransactionDate"] = row.TransactionDTO.DateTime.ToString();
                    ViewState["TransactionDTO"] = row.TransactionDTO.ToString();
                    ViewState["RuleId"] = row.RuleId;
                    ViewState["TransactionType"] = row.TransactionType;

                    ddlStatus.SelectedValue = "O";
                    ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowPendingEarningDetailsModal();", true);
                    upPendingEarningModal.Update();
                    var gamingDay = Convert.ToDateTime(((GridView)sender).DataKeys[index].Values["GamingDate"]);
                    var id = gamingDay.ToString().Split(' ')[0].Replace('/', '-');
                    ScriptManager.RegisterStartupScript(Page, GetType(), "ToggleGridPanel", string.Format("ToggleGridPanel('{0}')", id), true);
                }
                catch (Exception ex)
                {
                    lblErrorMsg.Text = Localize("ErrorMessage");
                    ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
                }
            }
        }

        protected void btnOk_Click(object sender, EventArgs e)
        {
            if (ddlStatus.SelectedItem.Text != "Pending")
            {                
                if (ddlStatus.SelectedItem.Text.ToUpper() == "ACTIVE" && (IsPlayerInactive() || Archived))
                {
                    string method = string.Format(GlobalConstants.INACTIVE_PLAYER_ERROR_MODAL, Globalize(GlobalResourceKeys.ALERT_KEY), _inactivePlayerMessage);
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), GlobalResourceKeys.ALERT_KEY, method, true);
                    return;
                }
              
                if (ddlStatus.SelectedItem.Text.ToUpper() == "INACTIVE" && !objGroupPermission.VOIDPENDINGEARN)
                {
                    string header = "ERROR!";
                    lblConfirmText.Text = string.Format($"User Don't have permission to edit status");
                    ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "HidePendingEarningDetailsModal(); HideAuthorisationModal(); ShowConfirmModal('" + header + "');", true);
                    updVerifyModal.Update();
                    return;
                }
                if (ddlStatus.SelectedItem.Text.ToUpper() == "ACTIVE" && !objGroupPermission.PROCESSPENDINGEARN)
                {
                    string header = "ERROR!";
                    lblConfirmText.Text = string.Format($"User Don't have permission to edit status");
                    ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "HidePendingEarningDetailsModal(); HideAuthorisationModal(); ShowConfirmModal('" + header + "');", true);
                    updVerifyModal.Update();
                    return;
                }
                ViewState["Status"] = char.Parse(ddlStatus.SelectedValue.ToString());
                ViewState["UpdatedStatus"] = ddlStatus.SelectedItem.Text;               
                bool isAuthorise = true;
                Dictionary<long, bool> dictAuthorisation = new Dictionary<long, bool>();
                if (Session["PendingAuthorisationDict"] != null)
                {
                    dictAuthorisation = Session["PendingAuthorisationDict"] as Dictionary<long, bool>;
                }
                if (dictAuthorisation != null && dictAuthorisation.Any())
                {
                    isAuthorise = dictAuthorisation.Where(x => x.Key.ToString() == ddlBucketType.SelectedValue).FirstOrDefault().Value;
                }
                var overridedal = new OverrideDAL();
                UC_X_OverrideType overridetype = overridedal.GetUC_X_OverrideTypeList((long)OverRideType.PendingEarnings)[0];
                ViewState["Override"] = overridetype;
                if ((overridetype.RequireComment || overridetype.RequirePassword || overridetype.RequireReason ||
                    overridetype.ShowComment || overridetype.ShowPassword || overridetype.ShowReason) && isAuthorise)
                {
                    ShowHideAuthorisationPanel(overridetype);
                    ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "HidePendingEarningDetailsModal(); ShowAuthorisationModal();", true);
                    upAuthorisationModal.Update();
                }
                else
                {
                    ViewState["Comments"] = null;
                    ViewState["ReasonId"] = null;
                    ViewState["PasswordUsed"] = null;
                    ViewState["OverrideTypeId"] = null;
                    ActivateEarning();
                }
            }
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

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "HidePendingEarningDetailsModal();", true);
            //updPendingEarningTransaction.Update();
            updPendingEarningGrid.Update();
        }

        protected void btnAuthorizeConfirm_Click(object sender, EventArgs e)
        {
            var overridedal = new OverrideDAL();
            UC_X_OverrideType overridetype = ViewState["Override"] as UC_X_OverrideType;
            if (Authorize(overridetype))
            {
                ActivateEarning();
            }
        }
        protected void btnAuthorizeCancel_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "HideAuthorisationModal();", true);
        }

        private void ActivateEarning()
        {
            string header = "SUCCESS";
            string errorMessage = string.Empty;
            if (Session["PlayerId"] == null)
            {
                errorMessage = Localize("INVALID_SESSION");
            }
            else
            {
                if (char.Parse(ViewState["Status"].ToString()) == 'V')
                {
                    DashBoardTPEarningsManager earningManager = new DashBoardTPEarningsManager();
                    try
                    {
                        long loginUserId;
                        var loginId = Convert.ToString(HttpContext.Current.Session["LoginUserId"]);
                        long.TryParse(loginId, out loginUserId);
                        earningManager.UpdatePendingEarningStatus(Convert.ToInt64(ViewState["TransactionId"]), 'V', Convert.ToInt32(loginUserId), Convert.ToInt64(Session["DefaultProp"]), (short)InterfacesEnum.OasisLoyaltyWeb);
                    }
                    catch (Exception ex)
                    {
                        errorMessage = ex.Message;
                        ErrorLoggerDAL.ErrorLog("ActivateEarning", "DashboardPendingEarnings", ex.ToString());
                    }
                }
                else
                {
                    errorMessage = BucketApiHandler.ApiAccess.PostPlayerPendingActivatedEarnings(Convert.ToInt64(Session["PlayerId"]), GetPlayerEarningsMessage());
                }
            }
            if (string.IsNullOrEmpty(errorMessage))
            {
                lblConfirmText.Text = string.Format($"Status updated to {ViewState["UpdatedStatus"]} successfully.");
            }
            else
            {
                header = "ERROR!";
                lblConfirmText.Text = string.Format($"{errorMessage}");
            }
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "HidePendingEarningDetailsModal(); HideAuthorisationModal(); ShowConfirmModal('" + header + "');", true);
            updVerifyModal.Update();
        }

        private List<PendingEarningActivateRequestMessage> GetPlayerEarningsMessage()
        {
            long loginUserId;
            var loginId = Convert.ToString(HttpContext.Current.Session["LoginUserId"]);
            long.TryParse(loginId, out loginUserId);
            List<PendingEarningActivateRequestMessage> lstPendingRequestMessage = new List<PendingEarningActivateRequestMessage>();
            PendingEarningActivateRequestMessage requestMessage = new PendingEarningActivateRequestMessage();
            requestMessage.Amount = Convert.ToDecimal(ViewState["Earning"]);
            requestMessage.BucketViewId = Convert.ToInt32(ViewState["BucketViewId"]);
            requestMessage.PlayerId = Convert.ToInt64(Session["PlayerId"]);
            requestMessage.PropertyId = Convert.ToInt64(ViewState["PropertyId"]);
            requestMessage.UserId = loginUserId;
            requestMessage.PropertyGroupList = ViewState["PropertyId"].ToString();
            requestMessage.TransactionTypeId = TransactionTypesEnum.Earning;
            requestMessage.InterfaceId = InterfacesEnum.OasisLoyaltyWeb;
            requestMessage.RuleID = Convert.ToInt64(ViewState["RuleId"]);
            requestMessage.RatingID = Convert.ToInt64(ViewState["RatingId"]);
            requestMessage.GamingDate = Convert.ToDateTime(ViewState["GamingDate"]);
            requestMessage.RatingType = ViewState["TransactionInitiator"].ToString();
            requestMessage.TransactionDateTime = Convert.ToDateTime(ViewState["TransactionDate"]);
            requestMessage.IsActivatingPendingEarning = true;
            requestMessage.TransactionDTO = DateTimeOffset.Parse(ViewState["TransactionDTO"].ToString());
            requestMessage.EarningTypeName = EarningTypesEnum.Base.ToString();
            requestMessage.UserIp = Request.UserHostAddress;
            requestMessage.Comments = null;
            requestMessage.OverrideTypeId = null;
            requestMessage.PasswordUsed = null;
            requestMessage.ReasonID = null;
            requestMessage.PendingTransactionId = Convert.ToInt64(ViewState["TransactionId"]);
            requestMessage.Status = char.Parse(ViewState["Status"].ToString());
            requestMessage.DefaultPropertyId = Convert.ToInt64(Session["DefaultProp"]);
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
            lstPendingRequestMessage.Add(requestMessage);
            return lstPendingRequestMessage;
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

        protected void btnConfirm_Click(object sender, EventArgs e)
        {
            btnGetResult_Click(null, null);
            //updPendingEarningTransaction.Update();
            updPendingEarningGrid.Update();
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "HideConfirmModal();", true);
        }        

        /// <summary>
        /// Determines whether [is player inactive].
        /// </summary>
        /// <returns>
        ///   <c>true</c> if [is player inactive]; otherwise, <c>false</c>.
        /// </returns>
        private bool IsPlayerInactive()
        {
            bool isMerge;
            bool isDeceased;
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
                _inactivePlayerMessage = GlobalConstants.FUNCTIONNOTALLOWED;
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
                _inactivePlayerMessage = string.Format(GlobalConstants.CONFIGURABLE_EXCLUSION_MESSAGE, playerRestriction.ExclusionPlan != null ? playerRestriction.ExclusionPlan.ExclusionPlanName : string.Empty);
                _inactivePlayerMessage = _inactivePlayerMessage.Replace(GlobalConstants.SINGLE_QUOTE, GlobalConstants.REPLACE_SINGLE_QUOTE);
            }

            return isDap || isDeceased || isMerge;
            #endregion
        }
    }
}
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Web.UI.WebControls;
using Ati.Buckets.Models.BO.BucketStore;
using ATI.Loyalty.Common.Business.System.Configuration;
using ATI.Loyalty.Common.Data;
using ATI.Loyalty.Common.Data.BucketsApiHelper;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.BucketApiEnums;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Models.Constants;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.BUSINESS;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utils;
using Entity;
using EbBucketInfo = Ati.Buckets.Models.BO.BucketStore.BucketInfo;
using EbBucketViewInfo = Ati.Buckets.Models.BO.BucketView.BucketViewInfo;

namespace ATI.Loyalty.WebApp.UserControls
{
    public partial class uc_AdvanceAwardSearch : BaseUserControl
    {
        private const string NON_PROMO_OFFER_CURRENCY = "NonPromoOfferCurrency";
        private const string BUCKET_VIEWS = "BucketsViews";

        enum RowIndex
        {
            No = 0,
            AwardId = 1,
            AwardName = 2,
            AwardStartDate = 3,
            AwardEndDate = 4,
            BucketName = 5,
            AwardAmount = 6,
            PropertyNames = 7,
            CorpProps = 8,
            PrivateStatus = 9,
            Action = 10,
            Active = 11
        };

        private List<SearchAward> Awards
        {
            get => (ViewState["Awards"] != null) ? (List<SearchAward>)ViewState["Awards"] : new List<SearchAward>();
            set
            {
                ViewState["Awards"] = value;
            }
        }

        public List<SearchAward> SelectedAwards
        {
            get => (ViewState["SelectedAwards"] != null) ? (List<SearchAward>)ViewState["SelectedAwards"] : new List<SearchAward>();
            set
            {
                ViewState["SelectedAwards"] = value;
            }
        }
        /// <summary>
        /// Gets or sets the currency collection.
        /// </summary>
        /// <value>
        /// The currency collection.
        /// </value>
        private List<Currencies> CurrencyCollection
        {
            get
            {
                return (ViewState["currencies"] != null)
                    ? (List<Currencies>)ViewState["currencies"]
                    : null;
            }
            set
            {
                ViewState["currencies"] = value;
            }
        }

        /// <summary>
        /// Gets or sets the bucket information collection.
        /// </summary>
        /// <value>
        /// The bucket information collection.
        /// </value>
        private List<EbBucketInfo> BucketInfoCollection
        {
            get
            {
                return (ViewState["BucketInfo"] != null)
                    ? (List<EbBucketInfo>)ViewState["BucketInfo"]
                    : null;
            }
            set
            {
                ViewState["BucketInfo"] = value;
            }
        }

        ConfigurationBLL configurationBll = new ConfigurationBLL();
        private readonly BucketPermissionDal _bucketPermissionDal = new BucketPermissionDal(LoggingManagerSerilog.Log, GlobalConstants.LOYALTYCONNSTRING);
        private UC_X_Config NonPromoOfferCurrencyConfig
        {
            get
            {
                if (Application[NON_PROMO_OFFER_CURRENCY] == null)
                {
                    Application[NON_PROMO_OFFER_CURRENCY] = configurationBll.LoadConfigurationByName(NON_PROMO_OFFER_CURRENCY);
                }
                return (UC_X_Config)Application[NON_PROMO_OFFER_CURRENCY];
            }
        }


        /// <summary>
        /// Gets or sets the bucket view collection.
        /// </summary>
        /// <value>
        /// The bucket view collection.
        /// </value>
        private List<EbBucketViewInfo> BucketViewCollection
        {
            get
            {
                return (ViewState[BUCKET_VIEWS] != null)
                    ? (List<EbBucketViewInfo>)ViewState[BUCKET_VIEWS]
                    : null;
            }
            set
            {
                ViewState[BUCKET_VIEWS] = value;
            }
        }

        public bool DisableStartDate { get; set; } = false;
        public bool DisableEndDate { get; set; } = false;
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public bool CheckBoxVisible { get; set; } = true;
        public bool StatusVisible { get; set; } = true;
        public bool PositiveActionVisible { get; set; } = false;
        public bool StatusEnabled { get; set; } = true;
        public bool StatusDataColumnVisible { get; set; } = true;
        public bool DownloadVisible { get; set; } = true;
        public int PageSize { get; set; } = 10;

        private const int PageVisible = 5;
        public string SelectedAwardIds { get; set; }
        public List<long> FilteredProperties { get; set; }

        /// <summary>
        /// The object group permission
        /// </summary>
        GroupPermissionInfo _objGroupPermission;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session[GlobalConstants.GROUP_PERMISSION] != null)
            {
                _objGroupPermission = (GroupPermissionInfo)Session[GlobalConstants.GROUP_PERMISSION];
            }
            LoadAwardSearch();
            if (!this.IsPostBack)
            {
                BindBuckets();
                this.BindProperties(lbAwardProperties);
                btnAwardSearchResult_Click(sender, e);
            }
            else
            {
                BindCustomGrid(DBUtil.ListToDataTable<SearchAward>(Awards));
            }
        }

        private void LoadAwardSearch()
        {
            grid_AwardList.CheckBoxVisible = CheckBoxVisible;
            grid_AwardList.PageSize = PageSize;
            if (DisableStartDate)
            {
                spnPickerStartDate.Controls.Clear();
                spnPickerStartDate.Attributes.Add("class", "input-group-addon");
                txtAwardStartDate.Enabled = false;
            }
            if (DisableEndDate)
            {
                spnPickerEndDate.Controls.Clear();
                spnPickerEndDate.Attributes.Add("class", "input-group-addon");
                txtAwardEndDate.Enabled = false;
            }
            if (!string.IsNullOrEmpty(StartDate))
            {
                txtAwardStartDate.Text = StartDate;
            }
            if (!string.IsNullOrEmpty(EndDate))
            {
                txtAwardEndDate.Text = EndDate;
            }
            grid_AwardList.PositiveActionVisible = PositiveActionVisible;
            grid_AwardList.DownloadVisible = DownloadVisible;
        }


        public void btnAwardSearchResult_Click(object sender, EventArgs e)
        {
            lblAwardErrorMessage.Text = string.Empty;
            grid_AwardList.ClearDataSource();
            grid_AwardList.ResetPageIndex();
            var startDate = this.GetUIDate(txtAwardStartDate);
            var endDate = this.GetUIDate(txtAwardEndDate);
            if (startDate > endDate)
            {
                lblAwardErrorMessage.Text = Localize("EndDateValidation"); ;
            }
            else
            {
                Awards = new List<SearchAward>();
                this.BindAwards((PageVisible * grid_AwardList.PageSize) + 1);
            }
        }

        protected void grid_AwardList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                var gridView = (GridView)sender;
                var row = gridView.SelectedRow;
                var rowIndex = gridView.SelectedIndex;
                BindCustomGrid(DBUtil.ListToDataTable<SearchAward>(Awards));
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error occurred while selecting row in Awards's grid : {ex}");
            }
        }

        protected void grid_AwardList_OnPageIndexChanging(object sender, EventArgs e)
        {
            try
            {
                var gridView = (GridView)sender;
                gridView.SelectedIndex = -1;
                int topRecords = this.GetTopRecordCount(gridView.PageSize, gridView.PageIndex, gridView.PagerSettings.PageButtonCount);
                int skip = Awards.Count;
                if (skip >= topRecords)
                {
                    BindCustomGrid(DBUtil.ListToDataTable<SearchAward>(Awards));
                }
                else
                {
                    this.BindAwards(topRecords, skip);
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }
        }

        private void BindAwards(int topRecords, int skip = 0)
        {
            var awards = this.GetUIAwards(top: topRecords, skip: skip);
            var availableAwards = new List<SearchAward>();
            availableAwards.AddRange(Awards);
            if (awards != null && awards.Count > 0)
            {
                availableAwards.AddRange(awards);
            }
            Awards = availableAwards;

            if (SelectedAwards != null && SelectedAwards.Count > 0)
            {
                Awards.Where(x => x.AwardId.IsIn(SelectedAwards.Select(y => y.AwardId).ToArray())).ToList()?.ForEach(x => x.Active = true);
            }
            BindCustomGrid(DBUtil.ListToDataTable<SearchAward>(Awards));
        }

        private void BindCustomGrid(DataTable data)
        {
            grid_AwardList.DataSource = data;
            grid_AwardList.DataKeyNames = new string[] { "AwardId" };
            grid_AwardList.DataBind();
        }

        protected void grid_AwardList_CheckBoxClick(object sender, GridViewPageEventArgs e)
        {

        }


        protected void chkActive_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                DataControlFieldCell data = (DataControlFieldCell)(((System.Web.UI.Control)(sender)).Parent);
                HiddenField hdnRow = (HiddenField)data.FindControl("hdnRowIndex");
                CheckBox chkActive = (CheckBox)data.FindControl("chkActive");
                int.TryParse(hdnRow.Value, out int rowIndex);
                if (Awards?.Any() == true)
                {
                    Awards[rowIndex - 1].Active = !Awards[rowIndex - 1].Active;
                    Awards = Awards;
                    if (!Awards[rowIndex - 1].Active)
                    {
                        SelectedAwards.RemoveAll(r => r.AwardId == Awards[rowIndex - 1].AwardId);
                    }
                    else
                    {
                        if (SelectedAwards == null || SelectedAwards.Count == 0)
                        {
                            SelectedAwards = Awards.Where(a => a.AwardId == Awards[rowIndex - 1].AwardId).ToList();
                        }
                        else
                        {
                            SelectedAwards.Add(Awards.Where(a => a.AwardId == Awards[rowIndex - 1].AwardId).First());
                        }
                    }
                }
                BindCustomGrid(DBUtil.ListToDataTable<SearchAward>(Awards));
                SelectedAwards = SelectedAwards.Distinct().ToList();
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }
        }

        protected void grid_AwardList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            switch (e.Row.RowType)
            {
                case DataControlRowType.Header:
                    {
                        e.Row.Cells[(int)RowIndex.No].Visible = false;
                        e.Row.Cells[(int)RowIndex.AwardId].Visible = false;
                        e.Row.Cells[(int)RowIndex.AwardName].Visible = true;
                        e.Row.Cells[(int)RowIndex.AwardStartDate].Visible = true;
                        e.Row.Cells[(int)RowIndex.AwardEndDate].Visible = true;
                        e.Row.Cells[(int)RowIndex.BucketName].Visible = true;
                        e.Row.Cells[(int)RowIndex.AwardAmount].Visible = true;
                        e.Row.Cells[(int)RowIndex.CorpProps].Visible = true;
                        e.Row.Cells[(int)RowIndex.PrivateStatus].Visible = _objGroupPermission.VIEWASSIGNPRIVATEAWARD;
                        e.Row.Cells[(int)RowIndex.PropertyNames].Visible = false;
                        e.Row.Cells[(int)RowIndex.Action].Visible = false;
                        e.Row.Cells[(int)RowIndex.Active].Visible = true;

                        e.Row.Cells[(int)RowIndex.AwardName].Width = Unit.Percentage(18);
                        e.Row.Cells[(int)RowIndex.AwardName].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.AwardName].Text = Localize("AwardName");

                        e.Row.Cells[(int)RowIndex.AwardStartDate].Width = Unit.Percentage(10);
                        e.Row.Cells[(int)RowIndex.AwardStartDate].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.AwardStartDate].Text = Localize("StartDate");

                        e.Row.Cells[(int)RowIndex.AwardEndDate].Width = Unit.Percentage(10);
                        e.Row.Cells[(int)RowIndex.AwardEndDate].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.AwardEndDate].Text = Localize("EndDate");

                        e.Row.Cells[(int)RowIndex.BucketName].Width = Unit.Percentage(18);
                        e.Row.Cells[(int)RowIndex.BucketName].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.BucketName].Text = Localize("BucketName");

                        e.Row.Cells[(int)RowIndex.AwardAmount].Width = Unit.Percentage(10);
                        e.Row.Cells[(int)RowIndex.AwardAmount].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.AwardAmount].Text = Localize("Amount");

                        e.Row.Cells[(int)RowIndex.CorpProps].Width = Unit.Percentage(18);
                        e.Row.Cells[(int)RowIndex.CorpProps].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.CorpProps].Text = Localize("Properties");

                        e.Row.Cells[(int)RowIndex.PrivateStatus].Width = Unit.Percentage(8);
                        e.Row.Cells[(int)RowIndex.PrivateStatus].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.PrivateStatus].Text = Localize("Private");

                        e.Row.Cells[(int)RowIndex.Action].Width = Unit.Percentage(8);
                        e.Row.Cells[(int)RowIndex.Action].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.Action].Text = Localize("Action");
                    }
                    break;

                case DataControlRowType.DataRow:
                    {
                        e.Row.Cells[(int)RowIndex.No].Visible = false;
                        e.Row.Cells[(int)RowIndex.AwardId].Visible = false;
                        e.Row.Cells[(int)RowIndex.AwardName].Visible = true;
                        e.Row.Cells[(int)RowIndex.AwardStartDate].Visible = true;
                        e.Row.Cells[(int)RowIndex.AwardEndDate].Visible = true;
                        e.Row.Cells[(int)RowIndex.BucketName].Visible = true;
                        e.Row.Cells[(int)RowIndex.AwardAmount].Visible = true;
                        e.Row.Cells[(int)RowIndex.CorpProps].Visible = true;
                        e.Row.Cells[(int)RowIndex.PrivateStatus].Visible = _objGroupPermission.VIEWASSIGNPRIVATEAWARD;
                        e.Row.Cells[(int)RowIndex.PropertyNames].Visible = false;
                        e.Row.Cells[(int)RowIndex.Action].Visible = false;
                        e.Row.Cells[(int)RowIndex.Active].Visible = true;


                        e.Row.Cells[(int)RowIndex.AwardName].Width = Unit.Percentage(18);
                        e.Row.Cells[(int)RowIndex.AwardName].CssClass = "text-left";

                        e.Row.Cells[(int)RowIndex.AwardStartDate].Width = Unit.Percentage(10);
                        e.Row.Cells[(int)RowIndex.AwardStartDate].CssClass = "text-left";

                        e.Row.Cells[(int)RowIndex.AwardEndDate].Width = Unit.Percentage(10);
                        e.Row.Cells[(int)RowIndex.AwardEndDate].CssClass = "text-left";

                        e.Row.Cells[(int)RowIndex.BucketName].Width = Unit.Percentage(18);
                        e.Row.Cells[(int)RowIndex.BucketName].CssClass = "text-left";

                        e.Row.Cells[(int)RowIndex.AwardAmount].Width = Unit.Percentage(10);
                        e.Row.Cells[(int)RowIndex.AwardAmount].CssClass = "text-left";

                        e.Row.Cells[(int)RowIndex.CorpProps].Width = Unit.Percentage(18);
                        e.Row.Cells[(int)RowIndex.CorpProps].CssClass = "text-left";

                        e.Row.Cells[(int)RowIndex.PrivateStatus].Width = Unit.Percentage(8);
                        e.Row.Cells[(int)RowIndex.PrivateStatus].CssClass = "text-left";

                        e.Row.Cells[(int)RowIndex.Action].Width = Unit.Percentage(8);
                        e.Row.Cells[(int)RowIndex.Action].CssClass = "text-left";

                        e.Row.Cells[(int)RowIndex.AwardName].ToolTip = e.Row.Cells[(int)RowIndex.AwardName].Text;
                        e.Row.Cells[(int)RowIndex.BucketName].ToolTip = e.Row.Cells[(int)RowIndex.BucketName].Text;
                        e.Row.Cells[(int)RowIndex.CorpProps].ToolTip = e.Row.Cells[(int)RowIndex.PropertyNames].Text;
                        if (e.Row.Cells[(int)RowIndex.AwardName].Text.Length > 22)
                        {
                            e.Row.Cells[(int)RowIndex.AwardName].Text = $@"{e.Row.Cells[(int)RowIndex.AwardName].Text.Substring(0, 20)}..";
                        }
                        if (e.Row.Cells[(int)RowIndex.BucketName].Text.Length > 22)
                        {
                            e.Row.Cells[(int)RowIndex.BucketName].Text = $@"{e.Row.Cells[(int)RowIndex.BucketName].Text.Substring(0, 20)}..";
                        }
                        if (e.Row.Cells[(int)RowIndex.CorpProps].Text.Length > 22)
                        {
                            e.Row.Cells[(int)RowIndex.CorpProps].Text = $@"{e.Row.Cells[(int)RowIndex.CorpProps].Text.Substring(0, 20)}..";
                        }

                        if (CheckBoxVisible)
                        {
                            CheckBox chkActive = (CheckBox)e.Row.FindControl("chkActive");
                            chkActive.Checked = Awards.FirstOrDefault(x => x.AwardId.ToString().Equals(e.Row.Cells[(int)RowIndex.AwardId].Text)).Active;
                        }
                    }
                    break;
                default:
                    break;
            }
        }

        private string GetUIAwardName()
        {
            return (txtAwardName.Text?.Trim().Equals(string.Empty) == true ? null : txtAwardName.Text?.Trim());
        }

        private void BindProperties(ListBox listBox)
        {
            listBox.Items.Clear();
            try
            {
                var objConfigurationPropertyManager = new ConfigurationPropertyManager();
                StringBuilder sbPropertyList = (StringBuilder)Session["LoginProperties"];
                DataSet dsProperty = new DataSet();
                dsProperty = objConfigurationPropertyManager.getConfigurationProperty(sbPropertyList.ToString(), false);
                if (dsProperty.Tables[0].Rows.Count > 0)
                {
                    DataView dv = dsProperty.Tables[0].DefaultView;
                    dv.Sort = "PropertyDesc";
                    foreach (DataRowView row in dv)
                    {
                        if (FilteredProperties == null || (FilteredProperties.Count > 0 && Convert.ToInt64(row["PropertyID"]).IsIn(FilteredProperties.ToArray())))
                        {
                            ListItem lsitem = new ListItem
                            {
                                Text = row["PropertyName"].ToString(),
                                Value = row["PropertyID"].ToString()
                            };
                            listBox.Items.Add(lsitem);
                            dv.Sort = "PropertyName";
                        }
                    }

                    foreach (ListItem item in listBox.Items)
                    {
                        item.Selected = true;
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private List<SearchAward> GetUIAwards(int top = 1000, int skip = 0)
        {
            var objBucketAwardManager = new DashBoardBucketAwardManager();
            var objOffer = new DashBoardOfferManager();
            var lstMasterAwards = new List<BucketAward>();
            var lstSearchAwards = new List<SearchAward>();
            List<int> propertyIds = GetPropertyIds(lbAwardProperties.Items);
            long defaultPropertyID = 1;
            if (Session[GlobalConstants.DEFAULTPROP] != null)
                defaultPropertyID = Convert.ToInt64(Session[GlobalConstants.DEFAULTPROP]);
            DateTime? validFrom = null, validTo = null;
            var DATE_FORMAT = DateTimeFormats.MM_dd_yyyy;
            lblAwardErrorMessage.Text = string.Empty;

            if (!string.IsNullOrEmpty(txtAwardStartDate.Text))
            {
                if (!DateTime.TryParseExact(txtAwardStartDate.Text, DATE_FORMAT, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime validFromDt))
                {
                    grid_AwardList.DataSource = null;
                    grid_AwardList.DataBind();
                    lblAwardErrorMessage.Text = string.Format(Localize("VALIDFROM_ERROR_MESSAGE"), DATE_FORMAT);
                    return null;
                }
                validFrom = validFromDt;
            }

            if (!string.IsNullOrEmpty(txtAwardEndDate.Text))
            {
                if (!DateTime.TryParseExact(txtAwardEndDate.Text, DATE_FORMAT, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime validToDt))
                {
                    grid_AwardList.DataSource = null;
                    grid_AwardList.DataBind();
                    lblAwardErrorMessage.Text = string.Format(Localize("VALIDTO_ERROR_MESSAGE"), DATE_FORMAT);
                    return null;
                }
                validTo = validToDt;
            }
            if (!string.IsNullOrEmpty(txtAwardStartDate.Text) && !string.IsNullOrEmpty(txtAwardEndDate.Text))
            {
                DateTime.TryParseExact(txtAwardStartDate.Text, DATE_FORMAT, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime startDate);
                DateTime.TryParseExact(txtAwardEndDate.Text, DATE_FORMAT, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime endDate);
                if (startDate > endDate)
                {
                    grid_AwardList.DataSource = null;
                    grid_AwardList.DataBind();
                    lblAwardErrorMessage.Text = Localize("MSG_SEARCH_INVALID_DATE");
                    return null;
                }
            }

            bool? isPrivate;
            if (_objGroupPermission.VIEWASSIGNPRIVATEAWARD)
            {
                dvAwardPrivateFilter.Visible = true;
                if (ddlAwardIsPrivate.SelectedIndex == 0)
                    isPrivate = null;
                else
                    isPrivate = (ddlAwardIsPrivate.SelectedValue.Equals("1")) ? true : false;
            }
            else
            {
                dvAwardPrivateFilter.Visible = false;
                isPrivate = false;
            }
            var awardList = new List<long>();
            if (string.IsNullOrWhiteSpace(SelectedAwardIds) && SelectedAwards != null && SelectedAwards.Count > 0)
            {
                SelectedAwardIds = string.Join(",", SelectedAwards.Select(x => x.AwardId));
                SelectedAwards.ToList().ForEach((x) => { awardList.Add(Convert.ToInt64(x.AwardId)); });
            }
            //lstMasterOffers = objOffer.GetNotAssignedOffer(playerID: 0, propertyIDs : string.IsNullOrEmpty(propertyIds) && FilteredProperties == null ? Session["ASSIGNEDPROPERTIES"].ToString() : propertyIds,
            //                                               defaultPropertyID: defaultPropertyID, isPrivate : isPrivate, skip: skip, top: top, offerName: GetUIAwardName(), 
            //                                               validFrom: validFrom, validTo: validTo, 
            //                                               campaignCode: string.IsNullOrWhiteSpace(txtCampaignCode.Text) ? null : txtCampaignCode.Text, 
            //                                               selectedOfferIds: SelectedAwardIds, 
            //                                               isAdvanceSearch: true);

            lstMasterAwards = objBucketAwardManager.GetNotAssignedBucketAward(PlayerID: 0, status: "A", recordSkip: skip, recordCount: top, isPrivate: isPrivate, bucketViewId: null,
                                                                              propertyIds: propertyIds, bucketAwardName: GetUIAwardName(), startDate: validFrom, endDate: validTo,
                                                                              awardIds: awardList.Count > 0 ? awardList : null, isKiosk: false, isAdvanceSearch: true);

            if (lstMasterAwards != null && lstMasterAwards.Count > 0)
            {
                lstSearchAwards = lstMasterAwards.Select(x => new SearchAward
                {
                    AwardId = x.ID,
                    AwardName = x.Name,
                    AwardStartDate = x.StartDate.ToString("d", CultureInfo.InvariantCulture),
                    AwardEndDate = x.EndDate.ToString("d", CultureInfo.InvariantCulture),
                    BucketName = x.BucketView,
                    PropertyNames = x.PropertyName,
                    CorpProps = x.CorpProps,
                    AwardAmount = GetFormattedBalance(x.BucketView, x.Amount),
                    PrivateStatus = x.IsPrivate //? Localize("Y") : Localize("N")
                }).ToList();
            }
            return lstSearchAwards;
        }


        #region Currency Logic 

        private void BindBuckets()
        {
            try
            {
                if (this.BucketInfoCollection.IsNullOrEmpty())
                {
                    this.BucketInfoCollection = BucketApiHandler.ApiAccess.GetAllExtendedBuckets();
                }

                if (this.BucketViewCollection.IsNullOrEmpty())
                {
                    List<EbBucketViewInfo> extendedBucketViewList = BucketApiHandler.ApiAccess.GetAllBucketViews();
                    if (extendedBucketViewList != null)
                    {
                        extendedBucketViewList = extendedBucketViewList.Where(x =>
                            x.IsActive && (!x.PrimaryBucketViewId.HasValue || x.PrimaryBucketViewId == 0)).ToList();
                        List<long> adGroupIds = this.GetAdGroupIds();
                        var bucketViewAdGroups = _bucketPermissionDal.GetAllBucketViewAdGroup(adGroupIds);
                        ValidateBucketViewRequest request = new ValidateBucketViewRequest()
                        {
                            BucketViewsToValidate = extendedBucketViewList,
                            Buckets = this.BucketInfoCollection,
                            BucketViewAdGroups = bucketViewAdGroups,
                            BucketStatuses = new[] { BucketStatus.Active },
                            CurrentPropertyDateTime = WebAppPageHelper.GetPropertyDateTime(Convert.ToInt64(Session[GlobalConstants.DEFAULTPROP])),
                            ExcludeDComp = true,
                            ExcludeFreePlayBuckets = false,
                            ExcludeTierPoint = true,
                            ExcludePromo = false
                        };

                        var response = BucketViewsHelper.Instance().ValidateBucketViews(request);
                        this.BucketViewCollection = response.ValidBucketViews;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private List<long> GetAdGroupIds()
        {
            List<long> adGroupIds = null;
            try
            {
                SessionInfo objSessionInfo = new SessionInfo();
                objSessionInfo = (SessionInfo)Session[GlobalConstants.USER_SESSION_DATA];
                if (objSessionInfo != null)
                {
                    AccessControlManager objaccesscontrolmanager = new AccessControlManager();
                    adGroupIds = objaccesscontrolmanager.GetAdGroupList(objSessionInfo.lstActiveDirGrpInfo, objSessionInfo.ADGroups.ToString().Split(',').ToList(), objSessionInfo.GlobalPrivilege);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }

            return adGroupIds;
        }

        /// <summary>
        /// Gets the currency symbol.
        /// </summary>
        /// <param name="currencyId">The currency identifier.</param>
        /// <returns></returns>
        private string GetNonPromoSymbol(string currencyCode)
        {

            var bucketLookups = BucketApiHandler.ApiAccess.GetBucketLookUps();
            CurrencyCollection = bucketLookups?.Currencies.ToList();
            var currency = CurrencyCollection?.SingleOrDefault(c => c.CurrencyCode.Equals(currencyCode));
            return (currency != null) ? currency.Symbol : string.Empty;
        }

        private string GetCurrencySymbol(int currencyId)
        {
            if (CurrencyCollection == null)
            {
                var bucketLookups = BucketApiHandler.ApiAccess.GetBucketLookUps();
                CurrencyCollection = bucketLookups?.Currencies.ToList();
            }

            var currency = CurrencyCollection?.SingleOrDefault(c => c.CurrencyID.Equals(currencyId));

            return (currency != null) ? currency.Symbol : string.Empty;
        }

        /// <summary>
        /// Gets the formated balance.
        /// </summary>
        /// <param name="currencyId">The currency identifier.</param>
        /// <param name="balance">The balance.</param>
        /// <param name="precisionValue">The precision value.</param>
        /// <returns></returns>
        private string GetFormattedBalance(string bucketView, decimal amount)
        {
            string formattedAmount = string.Empty;
            var bucketCurrency = GetCurrency(bucketView);
            var bucketVeiwPrecisionValue = bucketCurrency.Item1;
            var currencyId = bucketCurrency.Item2;
            var currencySymbol = GetCurrencySymbol(currencyId);
            var amountStr = GetDecimalFormat(bucketVeiwPrecisionValue, amount);
            var amountFr = amountStr;
            if (Convert.ToDecimal(amountStr) < 0)
            {
                amountFr = Math.Abs(Convert.ToDecimal(amountStr)).ToString();
            }

            formattedAmount = string.Format("{0}{1}{2}{3}", amountStr.Contains('-') ? "(" : "", currencySymbol?.ToString() ?? string.Empty, amountFr, amountStr.Contains('-') ? ")" : "");

            if (formattedAmount.Contains("-"))
            {
                formattedAmount.Replace('-', ' ');
            }
            return formattedAmount;
        }

        private string GetDecimalFormat(int precision, decimal amount)
        {
            string decimalFormat = $"F{precision}";
            decimal step = (decimal)Math.Pow(10, Convert.ToDouble(precision));
            amount = (Math.Truncate(step * amount)) / step;
            return amount.ToString(decimalFormat);
        }

        private Tuple<int, int> GetCurrency(string bucketViewName)
        {
            var bucketView = BucketViewCollection.SingleOrDefault(bv => bv.Name.Equals(bucketViewName, StringComparison.InvariantCultureIgnoreCase));
            // gettign primary bucket and its precision value
            var primaryBucket = bucketView?.BucketInfo?.SingleOrDefault(b => b.IsPrimaryBucket);
            var bucketCurrency = primaryBucket != null
                ? GetBucketPrecisionCurrencyId(primaryBucket.Id) : GetBucketPrecisionCurrencyId(0);

            return bucketCurrency;
        }

        /// <summary>
        /// Get bucket precision and CurrencyId
        /// </summary>
        /// <param name="bucketId">The bucket identifier.</param>
        /// <returns></returns>
        private Tuple<int, int> GetBucketPrecisionCurrencyId(int bucketId)
        {
            if (bucketId.Equals(0)) return new Tuple<int, int>(0, 0);
            var bucket = BucketInfoCollection.FirstOrDefault(b => b.ID.Equals(bucketId));
            var dataPrecision = Convert.ToInt32(bucket?.DataPrecision);

            return new Tuple<int, int>(dataPrecision, bucket.CurrencyID);
        }
        #endregion Currency Logic 

        private DateTime? GetUIDate(TextBox txtDate)
        {
            return (string.IsNullOrWhiteSpace(txtDate.Text)
                || !DateTime.TryParseExact(txtDate.Text, DateTimeFormats.MM_dd_yyyy, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime resolvedDate)) ?
                default(Nullable<DateTime>)
                : resolvedDate;
        }

        /// <summary>
        /// Resets the control.
        /// </summary>
        public void ResetControl()
        {
            ClearControlValue();
            grid_AwardList.ClearDataSource();
        }

        private void ClearControlValue()
        {
            txtAwardName.Text = txtAwardStartDate.Text = txtAwardEndDate.Text = string.Empty;
            ddlAwardIsPrivate.SelectedIndex = 0;
            lbAwardProperties.ClearSelection();
        }

        private List<int> GetPropertyIds(ListItemCollection listItemCollection)
        {
            List<int> propertyList = new List<int>();
            listItemCollection.Cast<ListItem>().ToList().ForEach((x) => { if (x.Selected) { propertyList.Add(Convert.ToInt32(x.Value)); } });
            return propertyList;
        }
    }
}

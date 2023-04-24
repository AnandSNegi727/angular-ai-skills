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
    public partial class uc_AdvanceOfferSearch : BaseUserControl
    {
        private const string PROMO_CURRENCY_SYMBOL = "PromoCurrencySymbol";
        private const string NON_PROMO_CURRENCY_SYMBOL = "NonPromoCurrencySymbol";
        private const string NON_PROMO_OFFER_CURRENCY = "NonPromoOfferCurrency";
        private const string BUCKET_VIEWS = "BucketsViews";

        enum RowIndex
        {
            No = 0,
            OfferMasterId = 1,
            OfferName = 2,
            OfferCode = 3,
            OfferTypeName = 4,
            OfferStartDate = 5,
            OfferEndDate = 6,
            PropertyNames = 7,
            CorpProps = 8,
            OfferAmount = 9,
            PrivateStatus = 10,
            Action = 11,
            Active = 12
        };

        private List<SearchOffer> Offers
        {
            get => (ViewState["Offers"] != null) ? (List<SearchOffer>)ViewState["Offers"] : new List<SearchOffer>();
            set
            {
                ViewState["Offers"] = value;
            }
        }

        public List<SearchOffer> SelectedOffers
        {
            get => (ViewState["SelectedOffers"] != null) ? (List<SearchOffer>)ViewState["SelectedOffers"] : new List<SearchOffer>();
            set
            {
                ViewState["SelectedOffers"] = value;
                //Session["SelectedOffers"] = value;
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
        public string SelectedOfferIds { get; set; }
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
            LoadOfferSearch();
            if (!this.IsPostBack)
            {
                BindBuckets();
                this.BindProperties(lbProperties);
                btnSearchResult_Click(sender, e);
            }
            else
            {
                BindCustomGrid(DBUtil.ListToDataTable<SearchOffer>(Offers));
            }
        }

        private void LoadOfferSearch()
        {
            grid_OfferList.CheckBoxVisible = CheckBoxVisible;
            grid_OfferList.PageSize = PageSize;
            if (DisableStartDate)
            {
                spnPickerStartDate.Controls.Clear();
                spnPickerStartDate.Attributes.Add("class", "input-group-addon");
                txtStartDate.Enabled = false;
            }
            if (DisableEndDate)
            {
                spnPickerEndDate.Controls.Clear();
                spnPickerEndDate.Attributes.Add("class", "input-group-addon");
                txtEndDate.Enabled = false;
            }
            if (!string.IsNullOrEmpty(StartDate))
            {
                txtStartDate.Text = StartDate;
            }
            if (!string.IsNullOrEmpty(EndDate))
            {
                txtEndDate.Text = EndDate;
            }
            grid_OfferList.PositiveActionVisible = PositiveActionVisible;
            grid_OfferList.DownloadVisible = DownloadVisible;
        }


        protected void btnSearchResult_Click(object sender, EventArgs e)
        {
            lblErrorMessage.Text = string.Empty;
            grid_OfferList.ClearDataSource();
            grid_OfferList.ResetPageIndex();
            var startDate = this.GetUIDate(txtStartDate);
            var endDate = this.GetUIDate(txtEndDate);
            if (startDate > endDate)
            {
                lblErrorMessage.Text = Localize("EndDateValidation"); ;
            }
            else
            {
                Offers = new List<SearchOffer>();
                this.BindOffers((PageVisible * grid_OfferList.PageSize) + 1);
            }
        }

        protected void grid_OfferList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                var gridView = (GridView)sender;
                var row = gridView.SelectedRow;
                var rowIndex = gridView.SelectedIndex;
                BindCustomGrid(DBUtil.ListToDataTable<SearchOffer>(Offers));
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error occurred while selecting row in Offer's grid : {ex}");
            }
        }
        protected void grid_OfferList_ViewClicking(object sender, EventArgs e)
        {
            try
            {
                LinkButton viewGroupButttom = (LinkButton)sender;
                GridViewRow group = (GridViewRow)viewGroupButttom.NamingContainer;
                var id = group.Cells[(int)RowIndex.OfferMasterId].Text;
                Response.Redirect($"ManageGroupDefinition.aspx?groupId={id}", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError($"Error occurred while viewing row in Offer's grid : {ex}");
            }
        }

        protected void grid_OfferList_OnPageIndexChanging(object sender, EventArgs e)
        {
            try
            {
                var gridView = (GridView)sender;
                gridView.SelectedIndex = -1;
                int topRecords = this.GetTopRecordCount(gridView.PageSize, gridView.PageIndex, gridView.PagerSettings.PageButtonCount);
                int skip = Offers.Count;
                if (skip >= topRecords)
                {
                    BindCustomGrid(DBUtil.ListToDataTable<SearchOffer>(Offers));
                }
                else
                {
                    this.BindOffers(topRecords, skip);
                }

            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }
        }

        private void BindOffers(int topRecords, int skip = 0)
        {
            var offers = this.GetUIOffers(top: topRecords, skip: skip);
            var availableOffers = new List<SearchOffer>();
            availableOffers.AddRange(Offers);
            availableOffers.AddRange(offers);
            Offers = availableOffers;
            BindCustomGrid(DBUtil.ListToDataTable<SearchOffer>(Offers));
        }

        private void BindCustomGrid(DataTable data)
        {
            grid_OfferList.DataSource = data;
            grid_OfferList.DataKeyNames = new string[] { "OfferMasterId" };
            grid_OfferList.DataBind();
        }

        protected void grid_OfferList_CheckBoxClick(object sender, GridViewPageEventArgs e)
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
                if (Offers?.Any() == true)
                {
                    Offers[rowIndex - 1].Active = !Offers[rowIndex - 1].Active;
                    Offers = Offers;
                }
                BindCustomGrid(DBUtil.ListToDataTable<SearchOffer>(Offers));
                SelectedOffers = Offers.Where(x => x.Active).ToList();
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex);
            }
        }

        protected void grid_OfferList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            switch (e.Row.RowType)
            {
                case DataControlRowType.Header:
                    {
                        e.Row.Cells[(int)RowIndex.No].Visible = false;
                        e.Row.Cells[(int)RowIndex.OfferMasterId].Visible = false;
                        e.Row.Cells[(int)RowIndex.OfferName].Visible = true;
                        e.Row.Cells[(int)RowIndex.OfferCode].Visible = true;
                        e.Row.Cells[(int)RowIndex.OfferTypeName].Visible = true;
                        e.Row.Cells[(int)RowIndex.OfferStartDate].Visible = true;
                        e.Row.Cells[(int)RowIndex.OfferEndDate].Visible = true;
                        e.Row.Cells[(int)RowIndex.OfferAmount].Visible = true;
                        e.Row.Cells[(int)RowIndex.CorpProps].Visible = true;
                        e.Row.Cells[(int)RowIndex.PrivateStatus].Visible = _objGroupPermission.VIEWASSIGNPLAYERPRIVATEOFFER;
                        e.Row.Cells[(int)RowIndex.PropertyNames].Visible = false;
                        e.Row.Cells[(int)RowIndex.Action].Visible = false;
                        e.Row.Cells[(int)RowIndex.Active].Visible = false;

                        e.Row.Cells[(int)RowIndex.OfferName].Width = Unit.Percentage(15);
                        e.Row.Cells[(int)RowIndex.OfferName].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.OfferName].Text = Localize("OfferName");

                        e.Row.Cells[(int)RowIndex.OfferCode].Width = Unit.Percentage(10);
                        e.Row.Cells[(int)RowIndex.OfferCode].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.OfferCode].Text = Localize("OfferCode");

                        e.Row.Cells[(int)RowIndex.OfferTypeName].Width = Unit.Percentage(10);
                        e.Row.Cells[(int)RowIndex.OfferTypeName].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.OfferTypeName].Text = Localize("OfferType");

                        e.Row.Cells[(int)RowIndex.OfferStartDate].Width = Unit.Percentage(12);
                        e.Row.Cells[(int)RowIndex.OfferStartDate].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.OfferStartDate].Text = Localize("From");

                        e.Row.Cells[(int)RowIndex.OfferEndDate].Width = Unit.Percentage(12);
                        e.Row.Cells[(int)RowIndex.OfferEndDate].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.OfferEndDate].Text = Localize("To");

                        e.Row.Cells[(int)RowIndex.OfferAmount].Width = Unit.Percentage(10);
                        e.Row.Cells[(int)RowIndex.OfferAmount].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.OfferAmount].Text = Localize("Amount");

                        e.Row.Cells[(int)RowIndex.CorpProps].Width = Unit.Percentage(15);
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
                //case DataControlRowType.Footer:
                //    {
                //        e.Row.Cells[(int)RowIndex.No].Visible = false;
                //        e.Row.Cells[(int)RowIndex.OfferMasterId].Visible = false;
                //        e.Row.Cells[(int)RowIndex.OfferName].Visible = false;
                //        e.Row.Cells[(int)RowIndex.OfferCode].Visible = false;
                //        e.Row.Cells[(int)RowIndex.OfferTypeName].Visible = false;
                //        e.Row.Cells[(int)RowIndex.OfferStartDate].Visible = false;
                //        e.Row.Cells[(int)RowIndex.OfferEndDate].Visible = false;
                //        e.Row.Cells[(int)RowIndex.OfferAmount].Visible = false;
                //        e.Row.Cells[(int)RowIndex.CorpProps].Visible = false;
                //        e.Row.Cells[(int)RowIndex.PrivateStatus].Visible = false;
                //        e.Row.Cells[(int)RowIndex.PropertyNames].Visible = false;
                //        e.Row.Cells[(int)RowIndex.Action].Visible = false;
                //        e.Row.Cells[(int)RowIndex.Active].Visible = false;
                //    }
                //    break;
                case DataControlRowType.DataRow:
                    {
                        e.Row.Cells[(int)RowIndex.No].Visible = false;
                        e.Row.Cells[(int)RowIndex.OfferMasterId].Visible = false;
                        e.Row.Cells[(int)RowIndex.OfferName].Visible = true;
                        e.Row.Cells[(int)RowIndex.OfferCode].Visible = true;
                        e.Row.Cells[(int)RowIndex.OfferTypeName].Visible = true;
                        e.Row.Cells[(int)RowIndex.OfferStartDate].Visible = true;
                        e.Row.Cells[(int)RowIndex.OfferEndDate].Visible = true;
                        e.Row.Cells[(int)RowIndex.OfferAmount].Visible = true;
                        e.Row.Cells[(int)RowIndex.CorpProps].Visible = true;
                        e.Row.Cells[(int)RowIndex.PrivateStatus].Visible = _objGroupPermission.VIEWASSIGNPLAYERPRIVATEOFFER;
                        e.Row.Cells[(int)RowIndex.PropertyNames].Visible = false;
                        e.Row.Cells[(int)RowIndex.Action].Visible = false;
                        e.Row.Cells[(int)RowIndex.Active].Visible = true;


                        e.Row.Cells[(int)RowIndex.OfferName].Width = Unit.Percentage(15);
                        e.Row.Cells[(int)RowIndex.OfferName].CssClass = "text-left";

                        e.Row.Cells[(int)RowIndex.OfferCode].Width = Unit.Percentage(10);
                        e.Row.Cells[(int)RowIndex.OfferCode].CssClass = "text-left";

                        e.Row.Cells[(int)RowIndex.OfferTypeName].Width = Unit.Percentage(10);
                        e.Row.Cells[(int)RowIndex.OfferTypeName].CssClass = "text-left";

                        e.Row.Cells[(int)RowIndex.OfferStartDate].Width = Unit.Percentage(12);
                        e.Row.Cells[(int)RowIndex.OfferStartDate].CssClass = "text-left";

                        e.Row.Cells[(int)RowIndex.OfferEndDate].Width = Unit.Percentage(12);
                        e.Row.Cells[(int)RowIndex.OfferEndDate].CssClass = "text-left";

                        e.Row.Cells[(int)RowIndex.OfferAmount].Width = Unit.Percentage(10);
                        e.Row.Cells[(int)RowIndex.OfferAmount].CssClass = "text-left";

                        e.Row.Cells[(int)RowIndex.CorpProps].Width = Unit.Percentage(15);
                        e.Row.Cells[(int)RowIndex.CorpProps].CssClass = "text-left";

                        e.Row.Cells[(int)RowIndex.PrivateStatus].Width = Unit.Percentage(8);
                        e.Row.Cells[(int)RowIndex.PrivateStatus].CssClass = "text-left";

                        //e.Row.Cells[(int)RowIndex.Action].Width = Unit.Percentage(8);
                        //e.Row.Cells[(int)RowIndex.Action].CssClass = "text-left";

                        e.Row.Cells[(int)RowIndex.OfferName].ToolTip = e.Row.Cells[(int)RowIndex.OfferName].Text;
                        e.Row.Cells[(int)RowIndex.CorpProps].ToolTip = e.Row.Cells[(int)RowIndex.PropertyNames].Text;
                        if (e.Row.Cells[(int)RowIndex.OfferName].Text.Length > 22)
                        {
                            e.Row.Cells[(int)RowIndex.OfferName].Text = $@"{e.Row.Cells[(int)RowIndex.OfferName].Text.Substring(0, 20)}..";
                        }
                        if (e.Row.Cells[(int)RowIndex.CorpProps].Text.Length > 22)
                        {
                            e.Row.Cells[(int)RowIndex.CorpProps].Text = $@"{e.Row.Cells[(int)RowIndex.CorpProps].Text.Substring(0, 20)}..";
                        }
                        
                        if (CheckBoxVisible)
                        {
                            CheckBox chkActive = (CheckBox)e.Row.FindControl("chkActive");
                            chkActive.Checked = Offers.FirstOrDefault(x => x.OfferMasterId.ToString().Equals(e.Row.Cells[(int)RowIndex.OfferMasterId].Text)).Active;
                        }
                    }
                    break;
                default:
                    break;
            }
        }



        private string GetUIOfferName()
        {
            return (txtOfferName.Text?.Trim().Equals(string.Empty) == true ? null : txtOfferName.Text?.Trim());
        }

        private string GetUICampaignCode()
        {
            return (txtCampaignCode.Text?.Trim().Equals(string.Empty) == true ? null : txtCampaignCode.Text?.Trim());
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
                        ListItem lsitem = new ListItem
                        {
                            Text = row["PropertyName"].ToString(),
                            Value = row["PropertyID"].ToString()
                        };
                        listBox.Items.Add(lsitem);
                        dv.Sort = "PropertyName";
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

        //private List<int> GetUIGroupTypes()
        //{
        //    List<int> groupTypeIds = new List<int>();
        //    var groupTypeSelectionCount = lstGroupTypeSearch.Items.Cast<ListItem>().Where(item => item.Selected).Count();
        //    if (groupTypeSelectionCount > 0)
        //    {
        //        foreach (ListItem item in lstGroupTypeSearch.Items)
        //        {
        //            if (item.Selected)
        //            {
        //                groupTypeIds.Add(Convert.ToInt32(item.Value));
        //            }
        //        }
        //    }
        //    else
        //    {
        //        foreach (ListItem item in lstGroupTypeSearch.Items)
        //        {
        //            groupTypeIds.Add(Convert.ToInt32(item.Value));
        //        }
        //    }
        //    return groupTypeIds;
        //}


        private List<SearchOffer> GetUIOffers(int top = 1000, int skip = 0)
        {
            var objOffer = new DashBoardOfferManager();
            var lstMasterOffers = new List<MasterOffer>(); 
            var lstSearchOffers = new List<SearchOffer>();
            var allListItems = lbProperties.Items.Cast<ListItem>();
            var selectedProperty = allListItems.Where(item => item.Selected).Select(y => Convert.ToInt64(y.Value)).ToList();
            string propertyIds = selectedProperty.Count > 0 ? string.Join(",", selectedProperty) : string.Join(",", allListItems.Select(y => Convert.ToInt64(y.Value)).ToList());
            long defaultPropertyID = 1;
            if (Session[GlobalConstants.DEFAULTPROP] != null)
                defaultPropertyID = Convert.ToInt64(Session[GlobalConstants.DEFAULTPROP]);
            DateTime? validFrom = null, validTo = null;
            var DATE_FORMAT = Globalize("OFFER_DATE_FORMAT_CS");
            lblErrorMessage.Text = string.Empty;

            if (!string.IsNullOrEmpty(txtStartDate.Text))
            {
                if (!DateTime.TryParseExact(txtStartDate.Text, DATE_FORMAT, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime validFromDt))
                {
                    grid_OfferList.DataSource = null;
                    grid_OfferList.DataBind();
                    lblErrorMessage.Text = string.Format(Localize("VALIDFROM_ERROR_MESSAGE"), DATE_FORMAT);
                    return null;
                }
                validFrom = validFromDt;
            }

            if (!string.IsNullOrEmpty(txtEndDate.Text))
            {
                if (!DateTime.TryParseExact(txtEndDate.Text, DATE_FORMAT, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime validToDt))
                {
                    grid_OfferList.DataSource = null;
                    grid_OfferList.DataBind();
                    lblErrorMessage.Text = string.Format(Localize("VALIDTO_ERROR_MESSAGE"), DATE_FORMAT);
                    return null;
                }
                validTo = validToDt;
            }
            if (!string.IsNullOrEmpty(txtStartDate.Text) && !string.IsNullOrEmpty(txtEndDate.Text))
            {
                DateTime.TryParseExact(txtStartDate.Text, DATE_FORMAT, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime startDate);
                DateTime.TryParseExact(txtEndDate.Text, DATE_FORMAT, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime endDate);
                if (startDate > endDate)
                {
                    grid_OfferList.DataSource = null;
                    grid_OfferList.DataBind();
                    lblErrorMessage.Text = Localize("MSG_SEARCH_INVALID_DATE");
                    return null;
                }
            }


            bool? isPrivate;
            if (_objGroupPermission.VIEWASSIGNPLAYERPRIVATEOFFER)
                if (ddlIsPrivate.SelectedIndex == 0)
                    isPrivate = null;
                else
                    isPrivate = (ddlIsPrivate.SelectedValue.Equals("1")) ? true : false;
            else
                isPrivate = false;
            lstMasterOffers = objOffer.GetNotAssignedOffer(playerID: 0, propertyIDs : string.IsNullOrEmpty(propertyIds) ? Session["ASSIGNEDPROPERTIES"].ToString() : propertyIds,
                                                           defaultPropertyID: defaultPropertyID, isPrivate : isPrivate, skip: skip, top: top, offerName: GetUIOfferName(), 
                                                           validFrom: validFrom, validTo: validTo, 
                                                           campaignCode: string.IsNullOrWhiteSpace(txtCampaignCode.Text) ? null : txtCampaignCode.Text, 
                                                           selectedOfferIds: SelectedOfferIds, 
                                                           isAdvanceSearch: false);

            if (lstMasterOffers != null && lstMasterOffers.Count > 0)
            {
                lstSearchOffers = lstMasterOffers.Select(x => new SearchOffer
                {
                    OfferMasterId = x.OfferMasterId,
                    OfferName = x.OfferName,
                    OfferCode = x.OfferCode,
                    OfferTypeName = x.OfferTypeName,
                    OfferStartDate = x.AvailableStartDate.ToString("d", CultureInfo.InvariantCulture),
                    OfferEndDate = x.AvailableEndDate.ToString("d", CultureInfo.InvariantCulture),
                    PropertyNames = x.PropertyNames,
                    CorpProps = x.CorpProps,
                    OfferAmount = GetFormattedBalance(x.OfferTypeName, x.Amount),
                    PrivateStatus = x.IsPrivate ? Localize("Y") : Localize("N")
                }).ToList();
            }
            return lstSearchOffers;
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
                            ExcludeFreePlayBuckets = true,
                            ExcludeTierPoint = true,
                            ExcludePromo = true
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
        private string GetFormattedBalance(string offerTypeName, decimal amount)
        {
            string formattedAmount = string.Empty;
            if (offerTypeName.Equals(GlobalConstants.PROMO_OFFER_TYPE, StringComparison.InvariantCultureIgnoreCase))
            {
                var bucketCurrency = GetCurrency(GlobalConstants.UNIVERSAL_PROMO);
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
                //if (ViewState[PROMO_CURRENCY_SYMBOL] == null)
                //{
                //    ViewState[PROMO_CURRENCY_SYMBOL] = currencySymbol;
                //}
            }
            else
            {
                var config = (UC_X_Config)NonPromoOfferCurrencyConfig;
                var currencySymbol = GetNonPromoSymbol(config.ConfigValue1);
                var amountStr = GetDecimalFormat(2, amount);
                formattedAmount = string.Format("{0}{1}", currencySymbol?.ToString() ?? string.Empty, amountStr);

                //if (ViewState[NON_PROMO_CURRENCY_SYMBOL] == null)
                //{
                //    ViewState[NON_PROMO_CURRENCY_SYMBOL] = currencySymbol;
                //}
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
                || !DateTime.TryParseExact(txtDate.Text, ATI.Loyalty.Models.Constants.DateTimeFormats.MM_dd_yyyy, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime resolvedDate)) ?
                default(Nullable<DateTime>)
                : resolvedDate;
        }

        /// <summary>
        /// Resets the control.
        /// </summary>
        public void ResetControl()
        {
            ClearControlValue();
            grid_OfferList.ClearDataSource();
        }

        private void ClearControlValue()
        {
            txtCampaignCode.Text = txtOfferName.Text = txtStartDate.Text = txtEndDate.Text = string.Empty;
            ddlIsPrivate.SelectedIndex = 0;
            lbProperties.ClearSelection();
        }
    }
}
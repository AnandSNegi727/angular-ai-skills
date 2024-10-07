using Ati.Buckets.Models.BO.BucketStore;
using Ati.Buckets.Models.BO.BucketView;
using Ati.Buckets.Models.BO.Dcomp;
using Ati.Buckets.Models.BO.Transactions;
using ATI.Loyalty.Common.Data.BucketsApiHelper;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.BucketApiEnums;
using ATI.Loyalty.Common.Shared.BusinessObjects;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.BUSINESS;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utils;
using Microsoft.Practices.EnterpriseLibrary.Common.Utility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using EBBucketInfo = Ati.Buckets.Models.BO.BucketStore.BucketInfo;
using EBBucketViewInfo = Ati.Buckets.Models.BO.BucketView.BucketViewInfo;

namespace ATI.Loyalty.WebApp
{
    public partial class ViewBucketBalances_Popup : BasePage
    {
        #region // Properties
        private List<EBBucketViewInfo> _bucketViewCollection
        {
            get
            {
                List<EBBucketViewInfo> extendedBVList = ViewState[BUCKET_VIEWS] as List<EBBucketViewInfo>;
                if (extendedBVList.IsNullOrEmpty())
                {
                    var bucketViewCollection = BucketApiHandler.ApiAccess.GetAllBucketViews();
                    extendedBVList = this.GetValidBucketViews(bucketViewCollection, this._bucketInfoCollection, WebAppPageHelper.GetPropertyDateTime(this.DefaultPropertyId));
                    ViewState[BUCKET_VIEWS] = extendedBVList;
                }

                return extendedBVList;
            }
            set
            {
                ViewState[BUCKET_VIEWS] = value;
            }
        }

        private List<DcompBalance> DcompBalanceByBucket
        {
            get
            {
                return ViewState[DCOMP_BALANCE_BY_BUCKET_KEY] as List<DcompBalance> ?? new List<DcompBalance>();
            }
            set
            {
                ViewState[DCOMP_BALANCE_BY_BUCKET_KEY] = value;
            }
        }

        private List<DcompBalance> DcompBalanceByProperty
        {
            get
            {
                return ViewState[DCOMP_BALANCE_BY_PROPERTY_KEY] as List<DcompBalance> ?? new List<DcompBalance>();
            }
            set
            {
                ViewState[DCOMP_BALANCE_BY_BUCKET_KEY] = value;
            }
        }

        private List<BucketViewInfo> DcompBucketViews
        {
            get
            {
                List<BucketViewInfo> dCompBucketViews = ViewState[DCOMP_BUCKET_VIEWS_KEY] as List<BucketViewInfo>;
                if (dCompBucketViews.IsNullOrEmpty())
                {
                    dCompBucketViews = this.GetValidDCompBucketViews(
                        BucketApiHandler.ApiAccess.GetAllBucketViews(), 
                        _bucketInfoCollection, 
                        WebAppPageHelper.GetPropertyDateTime(this.DefaultPropertyId));
                    ViewState[DCOMP_BUCKET_VIEWS_KEY] = dCompBucketViews;
                }

                return dCompBucketViews;
            }
            set
            {
                ViewState[DCOMP_BUCKET_VIEWS_KEY] = value;
            }
        }

        private List<EBBucketInfo> _bucketInfoCollection
        {
            get
            {
                List<EBBucketInfo> bucketInfos = ViewState[BUCKET_INFO_KEY] as List<EBBucketInfo>;
                if (bucketInfos.IsNullOrEmpty())
                {
                    bucketInfos = BucketApiHandler.ApiAccess.GetAllExtendedBuckets();
                    ViewState[BUCKET_INFO_KEY] = bucketInfos;
                }

                return bucketInfos;
            }
            set
            {
                ViewState[BUCKET_INFO_KEY] = value;
            }
        }

        private List<BucketBalanceInfo> _bucketBalanceInfo
        {
            get
            {
                return ViewState[BUCKET_BALANCE_INFO_KEY] as List<BucketBalanceInfo> ?? new List<BucketBalanceInfo>();
            }
            set
            {
                ViewState[BUCKET_BALANCE_INFO_KEY] = value;
            }
        }

        private List<BucketViewPropertyBucketBalance> _propertyBucketViewBalance
        {
            get
            {
                return ViewState[PROPERTY_BUCKET_VIEW_BALANCE_KEY] as List<BucketViewPropertyBucketBalance> ?? new List<BucketViewPropertyBucketBalance>();
            }
            set
            {
                ViewState[PROPERTY_BUCKET_VIEW_BALANCE_KEY] = value;
            }
        }

        private List<PopupProperty> _propertyCollection
        {
            get => (ViewState[PROPERTY_KEY] != null)
                    ? (List<PopupProperty>)ViewState[PROPERTY_KEY]
                    : null;
            set => ViewState[PROPERTY_KEY] = value;
        }

        private List<Currencies> _currencyCollection
        {
            get
            {
                List<Currencies> currencies = ViewState[CURRENCIES_KEY] as List<Currencies>;
                if (currencies.IsNullOrEmpty())
                {
                    var bucketLookups = BucketApiHandler.ApiAccess.GetBucketLookUps();
                    currencies = bucketLookups?.Currencies.ToList();
                    ViewState[CURRENCIES_KEY] = currencies;
                }

                return currencies;
            }
            set
            {
                ViewState[CURRENCIES_KEY] = value;
            }
        }

        private long DefaultPropertyId
        {
            get
            {
                long.TryParse(Session[GlobalConstants.DEFAULTPROP].ToString(), out long propertyId);
                return propertyId;
            }
        }

        #endregion

        #region // Private Constants

        /// <summary>
        /// The group permissions
        /// </summary>
        private const string GROUP_PERMISSIONS = "GROUPPERMISSIONS";

        /// <summary>
        /// The user session data
        /// </summary>
        private const string USER_SESSION_DATA = "UserSessionData";

        /// <summary>
        /// The player identifier
        /// </summary>
        private const string PLAYER_ID = "PlayerId";

        /// <summary>
        /// The buc identifier
        /// </summary>
        private const string BUC_ID = "bvId";
        private const string BUCKET_VIEWS = "BucketsViews";
        private const string DCOMP_BALANCE_BY_BUCKET_KEY = "DcompBalanceByBucket";
        private const string DCOMP_BALANCE_BY_PROPERTY_KEY = "DcompBalanceByProperty";
        private const string DCOMP_BUCKET_VIEWS_KEY = "DcompBucketViews";
        private const string BUCKET_INFO_KEY = "BucketInfo";
        private const string BUCKET_BALANCE_INFO_KEY = "BucketBalanceInfo";
        private const string PROPERTY_BUCKET_VIEW_BALANCE_KEY = "PropertyBucketViewBalance";
        private const string PROPERTY_KEY = "Property";
        private const string CURRENCIES_KEY = "Currencies";

        #endregion Private Constants

        #region // Member Declaration

        private DataSet dsProperty = new DataSet();

        #endregion MemberDeclaration

        #region Variables
        /// <summary>
        /// The object group permission
        /// </summary>
        private GroupPermissionInfo objGroupPermission;

        /// <summary>
        /// The object session information
        /// </summary>
        private SessionInfo objSessionInfo = null;
        #endregion Variables

        #region // Page Events

        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {
            if (this.ValidatePageOnInitialization("VIEWBUCKET", "BUCKET BALANCES POPUP", ref objSessionInfo, ref objGroupPermission, CommonPopup))
            {

                if (!IsPostBack)
                {
                    if (Request.QueryString[PLAYER_ID] != null)
                    {
                        Session[PLAYER_ID] = Request.QueryString[PLAYER_ID];
                    }

                    if (Session[PLAYER_ID] != null)
                    {
                        InitialSetup(Convert.ToInt64(Session[PLAYER_ID]));
                        BindGridByProperty(Convert.ToInt64(Session[PLAYER_ID]), 0, string.Empty, this.DefaultPropertyId);
                    }

                    if (Request.QueryString[BUC_ID] != null)
                    {
                        rboselection.SelectedIndex = 1;
                        // to get all property
                        GetAllProperty();
                    }

                    if (rboselection.SelectedIndex == 1)
                    {
                        GetAllBucketType();
                        if (ddlSortcriteria.SelectedValue != string.Empty)
                        {
                            int bucketViewId;
                            int.TryParse(ddlSortcriteria.SelectedValue, out bucketViewId);
                            BindGridByProperty(Convert.ToInt32(Session[PLAYER_ID].ToString()), bucketViewId, string.Empty, this.DefaultPropertyId);
                            ChangeGridViewControl(false);
                        }
                    }
                    else if (rboselection.SelectedIndex == 0)
                    {
                        GetAllProperty();
                        BindGridByBucketType(0, string.Empty);
                        ChangeGridViewControl(true);
                    }
                }
            }
        }

        /// <summary>
        /// rboselection_SelectedIndexChanged
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        /// /*added on Aug 13 2012*/
        protected void rboselection_SelectedIndexChanged(object sender, EventArgs e)
        {
            TxtSearch.Text = string.Empty;
            if (rboselection.SelectedIndex == 1)
            {
                int.TryParse(ddlSortcriteria.SelectedValue, out int bucketViewId);
                GetAllBucketType();
                BindGridByProperty(Convert.ToInt32(Session[PLAYER_ID].ToString()), bucketViewId, string.Empty, this.DefaultPropertyId);
                ChangeGridViewControl(false);
            }
            else if (rboselection.SelectedIndex == 0)
            {
                GetAllProperty();
                gvBucketBalances.PageIndex = 0;
                BindGridByBucketType(0, string.Empty);
                ChangeGridViewControl(true);
            }
        }

        /// <summary>
        /// ddlSortcriteria_SelectedIndexChanged
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        /// /*added on Aug 13 2012*/
        protected void ddlSortcriteria_SelectedIndexChanged(object sender, EventArgs e)
        {
            TxtSearch.Text = string.Empty;
            long.TryParse(Session[PLAYER_ID].ToString(), out long playerId);
            if (rboselection.SelectedIndex == 1)
            {
                gvPropertyBucketBalances.DataSource = null;
                gvPropertyBucketBalances.DataBind();
                gvPropertyBucketBalances.PageIndex = 0;

                int bucketViewId;
                int.TryParse(ddlSortcriteria.SelectedValue, out bucketViewId);

                BindGridByProperty(playerId, bucketViewId, string.Empty, this.DefaultPropertyId);
                ChangeGridViewControl(false);
            }
            else
            {
                gvBucketBalances.DataSource = null;
                gvBucketBalances.DataBind();
                gvBucketBalances.PageIndex = 0;

                // getting bucket balance by property
                if (_propertyBucketViewBalance == null)
                {
                    _propertyBucketViewBalance = BucketApiHandler.ApiAccess.GetAllBucketViewBalanceByProperty(playerId, this.DefaultPropertyId);
                }

                int.TryParse(ddlSortcriteria.SelectedValue, out int propertyId);

                BindGridByBucketType(propertyId, string.Empty);
                ChangeGridViewControl(true);
            }
        }

        protected void BtnSearch_Click(object sender, EventArgs e)
        {
            if (rboselection.SelectedIndex == 1)
            {
                gvPropertyBucketBalances.PageIndex = 0;
                int.TryParse(ddlSortcriteria.SelectedValue, out int bucketViewId);
                BindGridByProperty(Convert.ToInt64(Session[PLAYER_ID].ToString()), bucketViewId, TxtSearch.Text.Trim(), this.DefaultPropertyId);
            }
            else
            {
                gvBucketBalances.PageIndex = 0;
                int.TryParse(ddlSortcriteria.SelectedValue, out int propertyId);
                BindGridByBucketType(propertyId, TxtSearch.Text.Trim());
            }
        }

        protected void gvBucketBalances_RowCommand(object seder, GridViewCommandEventArgs e)
        {
            if (e.CommandName.Equals("view"))
            {
                if (rboselection.SelectedIndex == 0)
                {
                    int index = Convert.ToInt32(e.CommandArgument);
                    int bucketViewId = Convert.ToInt32(gvBucketBalances.DataKeys[index].Value);

                    // remove existing records
                    gvBucketDetailBalances.DataSource = null;
                    gvBucketDetailBalances.DataBind();

                    int propertyId;
                    int.TryParse(ddlSortcriteria.SelectedValue, out propertyId);

                    // bind bucket details gridview
                    GetBucketDetailBalances(bucketViewId, propertyId);

                    string header = "VIEW DETAIL";
                    ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowNonCompModal('" + header + "');", true);
                    upNonCompModal.Update();
                }
            }
        }

        protected void gvBucketBalances_PageIndexChanging(object seder, GridViewPageEventArgs e)
        {
            long.TryParse(ddlSortcriteria.SelectedValue, out long propertyId);
            gvBucketBalances.PageIndex = e.NewPageIndex;
            BindGridByBucketType(propertyId, TxtSearch.Text.Trim());
        }

        protected void gvPropertyBucketBalances_PageIndexChanging(object seder, GridViewPageEventArgs e)
        {
            int.TryParse(ddlSortcriteria.SelectedValue, out int bucketViewId);
            gvPropertyBucketBalances.PageIndex = e.NewPageIndex;
            BindGridByProperty(Convert.ToInt64(Session[PLAYER_ID].ToString()), bucketViewId, TxtSearch.Text.Trim(), this.DefaultPropertyId);
        }
        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }

        #endregion

        #region // Private Methods
        /// <summary>
        /// Get Property List
        /// </summary>
        /// /*added on Aug 13 2012*/
        private void GetAllProperty()
        {
            dsProperty.Clear();
            ddlSortcriteria.Items.Clear();
            ConfigurationPropertyManager objConfigurationPropertyManager = new ConfigurationPropertyManager();
            try
            {
                SessionInfo objSessionInfo = (SessionInfo)Session["UserSessionData"];
                StringBuilder SbPropertyList = (StringBuilder)Session["LoginProperties"];
                dsProperty = objConfigurationPropertyManager.getConfigurationProperty(SbPropertyList.ToString(), true);
                DataSet dsUniverseHost = objConfigurationPropertyManager.getUniverseHost();

                DataView dvppty = dsProperty.Tables[0].DefaultView;
                dvppty.Sort = "PropertyName";
                dvppty.RowFilter = "Active=1";

                DataTable uc_x_property = dsProperty.Tables[0];
                DataTable uc_x_host = dsUniverseHost.Tables[0];
                var query =
                    from host in uc_x_host.AsEnumerable()
                    select new { propertyid = host.Field<long>("propertyid") };
                foreach (var property in query)
                {
                    dvppty.RowFilter += " and propertyid <> " + property.propertyid.ToString();
                }

                if (dvppty != null)
                {
                    List<PopupProperty> properties = dvppty.ToTable().Rows.Cast<DataRow>()
                    .Select(r => new PopupProperty()
                    {
                        PropertyId = Convert.ToInt64(r["PropertyID"].ToString()),
                        PropertyName = r["PropertyName"].ToString(),
                        PBTPromoMethod = r["PBTPromoMethod"].ToString()
                    }).ToList();

                    ddlSortcriteria.DataSource = dvppty;
                    ddlSortcriteria.DataTextField = "PropertyName";
                    ddlSortcriteria.DataValueField = "PropertyID";
                    ddlSortcriteria.DataBind();
                    _propertyCollection = properties;
                }
                ddlSortcriteria.Items.Insert(0, new ListItem("--Select a Property --", "0"));
                ddlSortcriteria.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetAllProperty", "ViewBucketBalances_Popup", ex.Message);
            }
        }

        /// <summary>
        /// Get BucketType
        /// </summary>
        /// /*added on Aug 13 2012*/
        private void GetAllBucketType()
        {
            ddlSortcriteria.Items.Clear();
            try
            {
                List<LookupInfo> list = new List<LookupInfo>();
                if (_bucketViewCollection != null)
                {
                    _bucketViewCollection.ForEach(item =>
                    {
                        LookupInfo bucket = new LookupInfo
                        {
                            Active = item.IsActive,
                            DisplayName = item.DisplayName,
                            Name = item.DisplayName,
                            ID = item.Id
                        };
                        list.Add(bucket);
                    });

                    if (list != null)
                    {
                        ddlSortcriteria.DataSource = list.OrderBy(l => l.Name);
                        ddlSortcriteria.DataTextField = "Name";
                        ddlSortcriteria.DataValueField = "ID";
                        ddlSortcriteria.DataBind();


                        if (Request.QueryString[BUC_ID] != null
                            && int.TryParse(Request.QueryString[BUC_ID], out int bktViewId)
                            && (ddlSortcriteria.Items.FindByValue(bktViewId.ToString()) != null))
                        {
                            ddlSortcriteria.SelectedValue = bktViewId.ToString();
                        }
                        else
                        {
                            ddlSortcriteria.SelectedIndex = 0;
                        }
                        int.TryParse(ddlSortcriteria.SelectedValue, out int bucketViewId);
                        BindGridByProperty(Convert.ToInt32(Session[PLAYER_ID].ToString()), bucketViewId, string.Empty, this.DefaultPropertyId);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetAllBucketType", "ViewBucketBalances_Popup", ex.Message);
            }
        }

        private void BindGridByProperty(long playerId, int bucketViewId, string filterText, long propertyId)
        {
            if (bucketViewId > 0)
            {
                List<BucketViewPropertyBucketBalance> propertyBucketViewBalance = this._propertyBucketViewBalance;
                List<DcompBalance> dCompBalanceByProperty = this.DcompBalanceByProperty;

                var balancesByProperties = BucketBalanceHelper.Instance().GetBucketBalancesByProperties(
                    playerId, 
                    bucketViewId, 
                    filterText, 
                    propertyId,
                    _bucketInfoCollection,
                    _propertyCollection,
                    _bucketViewCollection,
                    _currencyCollection,
                    BucketApiHandler.ApiAccess.GetAllBucketViewBalanceByProperty,
                    BucketApiHandler.ApiAccess.GetDcompBalance,
                    ref propertyBucketViewBalance,
                    ref dCompBalanceByProperty,
                    out bool areValidProperties);

                this._propertyBucketViewBalance = propertyBucketViewBalance;
                this.DcompBalanceByProperty = dCompBalanceByProperty;

                if (areValidProperties)
                {
                    gvPropertyBucketBalances.DataSource = ConvertToDataTable(balancesByProperties);
                    gvPropertyBucketBalances.DataBind();

                    // highlight for negative balance
                    foreach (GridViewRow row in gvPropertyBucketBalances.Rows)
                    {
                        for (int index = 0; index < row.Cells.Count; index++)
                        {
                            if (index > 0
                                && row.Cells[index].Text.Contains('-'))
                            {
                                row.Cells[index].Text = $"({row.Cells[index].Text.Replace("-", string.Empty)})";
                                row.Cells[index].ForeColor = System.Drawing.Color.Red;
                            }
                        }
                    }
                } 
            }
        }

        /// <summary>
        /// BindGridByBucketType
        /// </summary>
        /// <param name="propertyId">The ln player identifier.</param>
        private void BindGridByBucketType(long propertyId, string filterText)
        {
            try
            {
                // getting all bucket view balance
                List<DcompBalance> dCompBalanceByBucket = this.DcompBalanceByBucket;
                List<BucketViewPropertyBucketBalance> propertyBucketViewBalance = this._propertyBucketViewBalance;
                var bucketBalanceInfo = BucketBalanceHelper.Instance().GetBucketBalancesByBuckets(
                    0, 
                    propertyId, 
                    false, 
                    filterText, 
                    this.DefaultPropertyId, 
                    Convert.ToInt64(Session[PLAYER_ID]), 
                    this._bucketViewCollection, 
                    this._bucketInfoCollection, 
                    this._currencyCollection, 
                    this._bucketBalanceInfo, 
                    this.DcompBucketViews, 
                    ref propertyBucketViewBalance, 
                    BucketApiHandler.ApiAccess.GetDcompBalance, 
                    ref dCompBalanceByBucket, 
                    BucketApiHandler.ApiAccess.GetAllBucketViewBalanceByProperty);
                this.DcompBalanceByBucket = dCompBalanceByBucket;
                this._propertyBucketViewBalance = propertyBucketViewBalance;
                gvBucketBalances.DataSource = bucketBalanceInfo;
                gvBucketBalances.DataBind();

                #region // BucketBalances gridview link button

                foreach (GridViewRow row in gvBucketBalances.Rows)
                {
                    int.TryParse(gvBucketBalances.DataKeys[row.RowIndex].Value.ToString(), out int bucketViewid);

                    #region Icon

                    var bucketViewInfo = _bucketViewCollection.SingleOrDefault(bv => bv.Id.Equals(bucketViewid));
                    bool isFrozen = (bucketBalanceInfo.Any(bi => bi.Id.Equals(bucketViewid) && bi.IsFrozen));

                    Image imgBucketIcon = (Image)row.FindControl("imgBucketIcon");
                    Image imgFrozenBucketIcon = (Image)row.FindControl("imgFrozenBucketIcon");

                    if (isFrozen)
                    {
                        imgFrozenBucketIcon.ImageUrl = "~/Images/bucket/frozen.png";
                        imgFrozenBucketIcon.ToolTip = "Frozen";
                    }
                    else
                    {
                        imgFrozenBucketIcon.ImageUrl = "/";
                        imgFrozenBucketIcon.Visible = false;
                    }

                    imgBucketIcon.Visible = false;
                    imgBucketIcon.ToolTip = string.Empty;
                    if (bucketViewInfo.IsDefaultBucketView)
                    {
                        //getting bucket settings
                        var bucketInfo = (from buc in _bucketInfoCollection
                                          where buc.ID.Equals(bucketViewInfo.BucketInfo.FirstOrDefault().Id)
                                          select buc).FirstOrDefault();

                        if ((bucketInfo == null) || (!bucketInfo.IsVisibleToPlayers))
                        {
                            imgBucketIcon.ImageUrl = "~/Images/bucket/NotVisibleToUser.jpg";
                            imgBucketIcon.Visible = true;
                            imgBucketIcon.ToolTip = Localize("NOT_VISIBLE_TO_USER");
                        }
                        else if (bucketInfo.IsExclusiveBucket)
                        {
                            imgBucketIcon.ImageUrl = "~/Images/bucket/ExclusiveBucket.jpg";
                            imgBucketIcon.Visible = true;
                            imgBucketIcon.ToolTip = Localize("EXCLUSIVE_BUCKET");
                        }
                        else if (bucketInfo.IsTierPoints)
                        {
                            imgBucketIcon.ImageUrl = "~/Images/bucket/TierPointBucket.jpg";
                            imgBucketIcon.Visible = true;
                            imgBucketIcon.ToolTip = Localize("TIER_POINT_BUCKET");
                        }
                        else if (bucketInfo.IsFreeplay)
                        {
                            imgBucketIcon.ImageUrl = "~/Images/bucket/FreeplayBucket.jpg";
                            imgBucketIcon.Visible = true;
                            imgBucketIcon.ToolTip = Localize("FREE_PLAY_BUCKET");
                        }
                        else
                        {
                            imgBucketIcon.ImageUrl = "/";
                            imgBucketIcon.Visible = false;
                        }
                    }
                    else
                    {
                        imgBucketIcon.ImageUrl = "/";
                        imgBucketIcon.Visible = false;
                    }

                    #endregion Icon

                    Label lblBucketName = (Label)row.FindControl("lblBucketName");
                    LinkButton lnkViewBucketDetails = (LinkButton)row.FindControl("lnkViewBucketDetails");

                    var bucketViewFullName = lblBucketName.Text;
                    var bucketViewName = (lblBucketName.Text.Length > 45)
                                        ? $"{lblBucketName.Text.Substring(0, 45)}..."
                                        : lblBucketName.Text;

                    lblBucketName.Text = bucketViewName;
                    lblBucketName.ToolTip = bucketViewFullName;

                    lnkViewBucketDetails.Text = bucketViewName;
                    lnkViewBucketDetails.ToolTip = bucketViewFullName;

                    var bucketView = bucketBalanceInfo.FirstOrDefault(b => b.Id.Equals(bucketViewid));

                    if (bucketView.DetailViewEnabled)
                    {
                        lnkViewBucketDetails.Visible = true;
                        lblBucketName.Visible = false;
                    }
                    else
                    {
                        lnkViewBucketDetails.Visible = false;
                        lblBucketName.Visible = true;
                    }

                    // highlight for negative balance
                    int cellIndex = row.Cells.Count - 1;
                    if (row.Cells[cellIndex].Text.Contains('-'))
                    {
                        row.Cells[cellIndex].Text = $"({row.Cells[cellIndex].Text.Replace("-", string.Empty)})";
                        row.Cells[cellIndex].ForeColor = System.Drawing.Color.Red;
                    }
                }

                #endregion // BucketBalances gridview link button
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindGridByBucketType", "ViewBucketBalances_Popup", ex.Message);
            }
        }

        private void GetBucketDetailBalances(int bucketViewId, int propertyId = 0)
        {
            List<DcompBalance> dCompBalanceByBucket = this.DcompBalanceByBucket;
            List<BucketViewPropertyBucketBalance> propertyBucketViewBalance = this._propertyBucketViewBalance;
            var bucketBalanceInfo = BucketBalanceHelper.Instance().GetBucketBalancesByBuckets
                (bucketViewId, 
                propertyId, 
                true, 
                string.Empty, 
                this.DefaultPropertyId, 
                Convert.ToInt64(Session[PLAYER_ID]), 
                this._bucketViewCollection, 
                this._bucketInfoCollection, 
                this._currencyCollection, 
                this._bucketBalanceInfo, 
                this.DcompBucketViews, 
                ref propertyBucketViewBalance, 
                BucketApiHandler.ApiAccess.GetDcompBalance, 
                ref dCompBalanceByBucket, 
                BucketApiHandler.ApiAccess.GetAllBucketViewBalanceByProperty);
            this.DcompBalanceByBucket = dCompBalanceByBucket;
            this._propertyBucketViewBalance = propertyBucketViewBalance;
            gvBucketDetailBalances.DataSource = bucketBalanceInfo;
            gvBucketDetailBalances.DataBind();

            #region // adding bucket icons

            foreach (GridViewRow row in gvBucketDetailBalances.Rows)
            {
                int.TryParse(gvBucketDetailBalances.DataKeys[row.RowIndex].Value.ToString(), out int bucketId);
                Label lblBucketName = (Label)row.FindControl("lblBucketName");

                var bucketViewFullName = lblBucketName.Text;
                var bucketViewName = (lblBucketName.Text.Length > 45)
                                    ? $"{lblBucketName.Text.Substring(0, 45)}..."
                                    : lblBucketName.Text;

                lblBucketName.Text = bucketViewName;
                lblBucketName.ToolTip = bucketViewFullName;

                Image imgBucketIcon = (Image)row.FindControl("imgBucketIcon");
                Literal ltrIconHolder = (Literal)row.FindControl("ltrIconHolder");
                imgBucketIcon.Visible = false;
                imgBucketIcon.ToolTip = string.Empty;

                //getting bucket settings
                var bucketInfo = (from buc in _bucketInfoCollection
                                  where buc.ID.Equals(bucketId)
                                  select buc).FirstOrDefault();

                bool isFrozen = bucketBalanceInfo.Any(bi => bi.Id.Equals(bucketId) && bi.IsFrozen);
                Image imgFrozenBucketIcon = (Image)row.FindControl("imgFrozenBucketIcon");

                if (isFrozen)
                {
                    imgFrozenBucketIcon.ImageUrl = "~/Images/bucket/frozen.png";
                    imgFrozenBucketIcon.ToolTip = "Frozen";
                }
                else
                {
                    imgFrozenBucketIcon.ImageUrl = "/";
                    imgFrozenBucketIcon.Visible = false;
                }

                if ((bucketInfo == null) || (!bucketInfo.IsVisibleToPlayers))
                {
                    imgBucketIcon.ImageUrl = "~/Images/bucket/NotVisibleToUser.jpg";
                    imgBucketIcon.Visible = true;
                    imgBucketIcon.ToolTip = Localize("NOT_VISIBLE_TO_USER");
                }
                else if (bucketInfo.IsExclusiveBucket)
                {
                    imgBucketIcon.ImageUrl = "~/Images/bucket/ExclusiveBucket.jpg";
                    imgBucketIcon.Visible = true;
                    imgBucketIcon.ToolTip = Localize("EXCLUSIVE_BUCKET");
                }
                else if (bucketInfo.IsTierPoints)
                {
                    imgBucketIcon.ImageUrl = "~/Images/bucket/TierPointBucket.jpg";
                    imgBucketIcon.Visible = true;
                    imgBucketIcon.ToolTip = Localize("TIER_POINT_BUCKET");
                }
                else if (bucketInfo.IsFreeplay)
                {
                    imgBucketIcon.ImageUrl = "~/Images/bucket/FreeplayBucket.jpg";
                    imgBucketIcon.Visible = true;
                    imgBucketIcon.ToolTip = Localize("FREE_PLAY_BUCKET");
                }
                else
                {
                    imgBucketIcon.ImageUrl = "/";
                    imgBucketIcon.Visible = false;
                }
                // highlight for negative balance
                int cellIndex = row.Cells.Count - 1;
                if (row.Cells[cellIndex].Text.Contains('-'))
                {
                    row.Cells[cellIndex].Text = $"({row.Cells[cellIndex].Text.Replace("-", string.Empty)})";
                    row.Cells[cellIndex].ForeColor = System.Drawing.Color.Red;
                }
            }

            #endregion // adding bucket icons
        }

        private void InitialSetup(long playerId)
        {
            try
            {
                if (_bucketBalanceInfo.IsNullOrEmpty())
                {
                    _bucketBalanceInfo = BucketApiHandler.ApiAccess.GetAllBucketBalanceInfo(playerId, true, this.DefaultPropertyId);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("InitialSetup", "ViewBucketBalances_Popup", ex.Message);
            }
        }

        /// <summary>
        /// Convert list to data table
        /// </summary>
        /// <param name="items"></param>
        /// <returns></returns>
        private DataTable ConvertToDataTable(List<PopupPropertyBucketViewBalance> items)
        {
            DataTable dataTable = new DataTable(typeof(PopupPropertyBucketViewBalance).Name);

            // Get all the properties by using reflection
            PropertyInfo[] Props = typeof(PopupPropertyBucketViewBalance).GetProperties(BindingFlags.Public | BindingFlags.Instance);

            dataTable.Columns.Add("Property");
            dataTable.Columns.Add("Total Balance");

            // adding bucket name as column
            if (items != null
                && items.Count > 0
                && items.FirstOrDefault().BucketBalances != null)
            {                
                items.FirstOrDefault().BucketBalances.OrderBy(x => x.BucketName).ForEach(b =>
                {
                    dataTable.Columns.Add(b.BucketName);
                });
            }

            foreach (var item in items)
            {
                item.BucketBalances = item.BucketBalances.OrderBy(buc => buc.BucketName).ToList();
                var values = new object[dataTable.Columns.Count];
                values[0] = item.Property;
                values[1] = item.TotalBalance;

                var bucketIndex = 0;
                for (int i = 0; i < dataTable.Columns.Count; i++)
                {
                    if (i > 1)
                    {
                        values[i] = item.BucketBalances[bucketIndex].BucketBalance;
                        bucketIndex++;
                    }
                }
                dataTable.Rows.Add(values);
            }

            return dataTable;
        }

        private void ChangeGridViewControl(bool isGroupbyBucket)
        {
            if (isGroupbyBucket)
            {
                gvBucketBalances.Visible = true;
                gvPropertyBucketBalances.Visible = false;
            }
            else
            {
                gvBucketBalances.Visible = false;
                gvPropertyBucketBalances.Visible = true;
            }
        }

        /// <summary>
        /// GetValidBucketViews
        /// </summary>
        /// <param name="extendedBucketViewList"></param>
        /// <param name="allbuckets"></param>
        /// <param name="propertyDateTime"></param>
        /// <returns></returns>
        public List<BucketViewInfo> GetValidBucketViews(List<BucketViewInfo> extendedBucketViewList, List<BucketInfo> allbuckets, DateTime propertyDateTime)
        {
            extendedBucketViewList = extendedBucketViewList.Where(b => b.IsActive && (!b.PrimaryBucketViewId.HasValue || b.PrimaryBucketViewId == 0)).ToList();
            ValidateBucketViewRequest request = new ValidateBucketViewRequest()
            {
                BucketViewsToValidate = extendedBucketViewList,
                Buckets = allbuckets,
                BucketViewAdGroups = null,
                BucketStatuses = new[] { BucketStatus.NotStarted, BucketStatus.Active },
                CurrentPropertyDateTime = propertyDateTime,
                ExcludeDComp = false,
                ExcludeFreePlayBuckets = false,
                ExcludePromo = false,
                ExcludeTierPoint = false
            };

            var response = BucketViewsHelper.Instance().ValidateBucketViews(request);
            extendedBucketViewList = response.ValidBucketViews;
            return extendedBucketViewList;
        }


        /// <summary>
        /// GetValidDCompBucketViews
        /// </summary>
        /// <param name="extendedBucketViewList"></param>
        /// <param name="allbuckets"></param>
        /// <param name="propertyDateTime"></param>
        /// <returns></returns>
        public List<BucketViewInfo> GetValidDCompBucketViews(List<BucketViewInfo> extendedBucketViewList, List<BucketInfo> allbuckets, DateTime propertyDateTime)
        {
            var list = new List<BucketViewInfo>();
            List<BucketInfo> dCompbuckets = allbuckets.FindAll(x => x.IsPointInTime);
            List<BucketViewInfo> bucketViews = this.GetValidBucketViews(extendedBucketViewList, allbuckets, propertyDateTime);
            bucketViews.ForEach(item =>
            {
                if (dCompbuckets.Exists(x => x.BucketViewInfos?.Any(y => y.BucketViewId.Equals(item.Id)) == true) && item.IsDefaultBucketView)
                {
                    list.Add(item);
                }
            });

            return list.OrderBy(x => x.DisplayName).ToList();
        }

        #endregion
    }
}

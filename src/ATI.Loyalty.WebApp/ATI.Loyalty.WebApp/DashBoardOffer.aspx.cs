using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Ati.Buckets.Models.BO.BucketStore;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Common.Business.Manager.Class;
using ATI.Loyalty.Common.Business.Manager.Interface;
using ATI.Loyalty.Common.Business.System.Configuration;
using ATI.Loyalty.Common.Business.Utilities;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Enum;
using BUSINESS.DAL;
using BUSINESS.Manager;
using Entity;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.Rewards.Data;
using ATI.Loyalty.WebApp.App_Constants;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.BUSINESS;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.WebApp.Entity;
using EbBucketInfo = Ati.Buckets.Models.BO.BucketStore.BucketInfo;
using EbBucketViewInfo = Ati.Buckets.Models.BO.BucketView.BucketViewInfo;
using ATI.Loyalty.Common.Business.Utilities.TimeZoneWrapper;
using ATI.Loyalty.Common.Shared.Utilities;

namespace ATI.Loyalty.WebApp
{
    public partial class DashBoardOffer : BasePage
    {
        /// <summary>
        /// The PatronLogix engine total playermod
        /// </summary>
        private const string PATRONLOGIX_ENGINE_TOTAL_PLAYERMOD = "LAWS_ENGINE_TOTAL_PLAYERMOD";
        /// <summary>
        /// The user session data
        /// </summary>
        private const string USER_SESSION_DATA = "UserSessionData";
        /// <summary>
        /// The default property
        /// </summary>
        private const string DEFAULT_PROP = "DefaultProp";
        /// <summary>
        /// The function not allowed error
        /// </summary>
        private const string FUNCTION_NOT_ALLOWED_ERROR = "Function not allowed due to account status";
        /// <summary>
        /// The offer error
        /// </summary>
        private const string OFFER_ERROR = "OfferAddError";
        /// <summary>
        /// The adgrouplist
        /// </summary>
        private const string ADGROUPLIST = "ADGroupList";
        /// <summary>
        /// The active
        /// </summary>
        private const string ACTIVE = "Active";
        /// <summary>
        /// The reserved
        /// </summary>
        private const string RESERVED = "Reserved";
        /// <summary>
        /// The popmessage begin
        /// </summary>
        private const string POPMESSAGE_BEGIN = "popMessage('";
        /// <summary>
        /// The popmessage end
        /// </summary>
        private const string POPTITLE = "Warning!";
        /// <summary>
        /// The playerofferid
        /// </summary>
        private const string PLAYEROFFERID = "PlayerOfferId";
        /// <summary>
        /// The callpopup
        /// </summary>
        private const string CALLPOPUP = "CallPopUp";
        /// <summary>
        /// The callpopup function
        /// </summary>
        private const string CALLPOPUP_FUNC = "CallPopUp();";
        /// <summary>
        /// The autoredeem
        /// </summary>
        private const string AUTOREDEEM = "AutoRedeem";
        /// <summary>
        /// The availablestartdate
        /// </summary>
        private const string AVAILABLESTARTDATE = "AvailableStartDate";
        /// <summary>
        /// The response message
        /// </summary>
        private const string RESPONSE_MESSAGE = "responseMessage";
        /// <summary>
        /// The assigned
        /// </summary>
        private const string ASSIGNED = "Assigned";
        /// <summary>
        /// The offer successfully assigned
        /// </summary>
        private const string OFFER_SUCCESSFULLY_ASSIGNED = "Offer {0} assigned successfully to Player {1} {2}";
        /// <summary>
        /// The offername
        /// </summary>
        private const string OFFERNAME = "OfferName";
        /// <summary>
        /// The playername
        /// </summary>
        private const string PLAYERNAME = "PlayerName";
        /// <summary>
        /// The universalplayerid
        /// </summary>
        private const string UNIVERSALPLAYERID = "UniversalPlayerID";
        /// <summary>
        /// The offer cannot be redeemed before
        /// </summary>
        private const string OFFER_CANNOT_BE_REDEEMED_BEFORE = "Offer cannot be redeemed before {0}";
        /// <summary>
        /// The partial redeem
        /// </summary>
        private const string PARTIAL_REDEEM = "PartialRedeem";
        /// <summary>
        /// The player offerid
        /// </summary>
        private const string PLAYER_OFFERID = "PlayerOfferID";
        /// <summary>
        /// The offervalue
        /// </summary>
        private const string OFFERVALUE = "OfferValue";
        /// <summary>
        /// The player successfully redeemed
        /// </summary>
        private const string PLAYER_SUCCESSFULLY_REDEEMED = "Player {0}  {1} has successfully redeemed {2} for {3} ";
        /// <summary>
        /// The function not allowed
        /// </summary>
        private const string FUNCTION_NOT_ALLOWED = "Function not allowed due to account status.";
        /// <summary>
        /// The process did not complete
        /// </summary>
        private const string PROCESS_DID_NOT_COMPLETE = "This process did not complete successfully, Please contact IT.";
        /// <summary>
        /// The mergeplayer
        /// </summary>
        private const string MERGEPLAYER = "MergePlayer";

        private const string CHILDPLATEROFFER = "dtChildPlayerOffer";

        public const string INSIDE_PARENTHESIS_REGEX = @"\(([^)]+)\)";

        private const string ASSIGNED_PROPERTIES = "AssignedProperties";
        private const string OFFER_HEADER = "OfferHeader";
        private const string PROMO_CURRENCY_SYMBOL = "PromoCurrencySymbol";
        private const string NON_PROMO_CURRENCY_SYMBOL = "NonPromoCurrencySymbol";        

        private const int DEFAULTTOPRECORDS = 1000;

        /// <summary>
        /// The object offer
        /// </summary>
        DashBoardOfferManager objOffer = new DashBoardOfferManager();
        /// <summary>
        /// The player identifier
        /// </summary>
        long playerId = 0;
        /// <summary>
        /// The session identifier
        /// </summary>
        long SessionId = 0;
        /// <summary>
        /// The ln property identifier
        /// </summary>
        long _lnPropId = 0;
        /// <summary>
        /// The offer status
        /// </summary>
        private StringBuilder OfferStatus = new StringBuilder();
        IExclusionManager _exclusionManager;
        /// <summary>
        /// The object group permission manager
        /// </summary>
        GroupPermissionManager objGroupPermissionManager = new GroupPermissionManager();
        /// <summary>
        /// The object group permission information
        /// </summary>
        GroupPermissionInfo objGroupPermissionInfo = new GroupPermissionInfo();
        private SessionInfo _objSessionInfoPage = null;
        PropertyGroupManager propGroupManager = null;

        //protected DataRow PlayerOffer;
        /// <summary>
        /// The offer
        /// </summary>
        protected DataRow drPlayerOffer;

        protected DataRow drMasterOffer;

        /// <summary>
        /// The dal
        /// </summary>
        OverrideDAL dal = new OverrideDAL();
        /// <summary>
        /// The one
        /// </summary>
        UC_X_OverrideType one; // = new UC_X_OverrideType();

        /// <summary>
        /// The dap
        /// </summary>
        static bool _Deceased = false, _Temp = false, _Merge = false, Archived = false;
        long PropertyId { get; set; }

        private enum OfferGridColumn : int
        {
            OfferName = 0,
            OfferCode = 1,
            OfferTypeName = 2,
            AllowPartialRedemption = 3,
            Status = 4,
            AvailableStartDate = 5,
            AvailableEndDate = 6,
            Amount = 7,
            PropertyName = 8,
            IsKiosk = 9,
            BlackOut = 10,
            WebAppRedeemable = 11,
            Reservable = 12
        };

        private long SessionUserId
        {
            get
            {
                return Convert.ToInt64(Session["LoginUserId"]);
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
        private Dictionary<long, string> OffersDetailsKeyValues
        {
            get
            {
                return (ViewState["OfferDetails"] != null)
                    ? (Dictionary<long, string>)ViewState["OfferDetails"]
                    : null;
            }
            set
            {
                ViewState["OfferDetails"] = value;
            }
        }

        private const string NON_PROMO_OFFER_CURRENCY = "NonPromoOfferCurrency";
        private const string BUCKET_VIEWS = "BucketsViews";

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

        private List<MasterOffer> MasterOfferStore
        {
            get => (ViewState["MasterOffer"] != null) ? (List<MasterOffer>)ViewState["MasterOffer"] : new List<MasterOffer>();
            set => ViewState["MasterOffer"] = value;
        }

        private DataTable dtChildPlayerOffer
        {
            get
            {
                return (ViewState[CHILDPLATEROFFER] != null) ? (DataTable)ViewState[CHILDPLATEROFFER] : null;
            }
            set
            {
                ViewState[CHILDPLATEROFFER] = value;
            }
        }

        ConfigurationBLL configurationBll = new ConfigurationBLL();

        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session[GlobalConstants.GROUP_PERMISSION] != null)
            {
                objGroupPermissionInfo = (GroupPermissionInfo)Session[GlobalConstants.GROUP_PERMISSION];
            }
            if (Session[DEFAULT_PROP] != null)
            {
                PropertyId = Convert.ToInt64(Session[DEFAULT_PROP]);
            }
            if (Session[GlobalConstants.PLAYERID] != null)
            {
                playerId = Convert.ToInt64(Session[GlobalConstants.PLAYERID].ToString());
                _Deceased = false;

                if (Session[GlobalConstants.ARCHIVED] != null)
                {
                    Archived = (bool)Session[GlobalConstants.ARCHIVED];
                }
                else
                {
                    PlayerArchivalStatusDAL objPlayerArchivalStatus = new PlayerArchivalStatusDAL(new LoggingManagerWrapper());
                    DataTable dtPlayerArchivalStatus = objPlayerArchivalStatus.FetchPlayerArchivalStatus(playerId);
                    if ((dtPlayerArchivalStatus?.Rows?.Count ?? 0) > 0)
                    {
                        Archived = String.IsNullOrEmpty(dtPlayerArchivalStatus.Rows[0][GlobalConstants.ARCHIVED].ToString()) ? false : Convert.ToBoolean(dtPlayerArchivalStatus.Rows[0][GlobalConstants.ARCHIVED].ToString());
                    }
                }

                if (Session[MERGEPLAYER] != null && (bool)Session[MERGEPLAYER])
                    _Merge = true;

                PlayerManager objPM = new PlayerManager();
                _Deceased = objPM.PlayerDeceased(playerId);
                _Temp = objPM.IsTempPlayer(playerId);

                string strUniversalPlayerId = string.Empty;
                if (Convert.ToString(Session[GlobalConstants.UniversalPlayerId_Str]) != string.Empty)
                    strUniversalPlayerId = Convert.ToString(Session[GlobalConstants.UniversalPlayerId_Str]);

                List<PlayerInfo> lstPlayerInfo = PlayerDAL.getPlayerInfo(strUniversalPlayerId.Trim());
                if (lstPlayerInfo.Count > AppConstants.min_count)
                {
                    _Merge = lstPlayerInfo[0].IsPlayerMerged;
                }
                dvPrivateFilter.Visible = dvFilterLabel.Visible = objGroupPermissionInfo.VIEWASSIGNPLAYERPRIVATEOFFER;
                if (this.ValidatePageOnInitialization("VIEWOFFERSTAB", "Offers", ref _objSessionInfoPage, ref objGroupPermissionInfo, CommonPopup))
                {
                    if (!Page.IsPostBack)
                    {
                        Session["MasterOffer"] = null;

                        string _GroupList = string.Empty;
                        if (Session[ADGROUPLIST] != null)
                        {
                            _GroupList = Convert.ToString(Session[ADGROUPLIST]);
                        }

                        objGroupPermissionInfo = objGroupPermissionManager.GetFilteredGroupPermissions(_GroupList, Convert.ToBoolean(Session[GlobalConstants.IsRestrictedPermission]));

                        btnAddActiveOffer.Visible = objGroupPermissionInfo.VIEWALLOFFERS;
                        btnReserveOffer.Visible = objGroupPermissionInfo.RESERVEPLAYEROFFER || objGroupPermissionInfo.RESERVEPLAYERPRIVATEOFFER;
                        btnRedeemOffer.Visible = objGroupPermissionInfo.REDEEMPLAYEROFFER || objGroupPermissionInfo.REDEEMPLAYERPRIVATEOFFER;
                        btnScanBarcode.Visible = objGroupPermissionInfo.OFFERPLAYERSCANBARCODE;
                        SetButtonLocalizedText(btnRemovePlayerOffer);
                        SetButtonLocalizedText(btnReserveOffer);
                        SetButtonLocalizedText(btnRedeemOffer);
                        SetButtonLocalizedText(btnScanBarcode);
                        BindProperties(lstPropertySearch);
                        BindOfferReason();
                        if (BucketInfoCollection == null)
                        {
                            BucketInfoCollection = BucketApiHandler.ApiAccess.GetAllExtendedBuckets();
                        }
                        if (BucketViewCollection == null)
                        {
                            BucketViewCollection = ValidateBucketViews();
                        }
                        btnRedeemOffer.Enabled = false;
                        btnViewPlayerOffer.Enabled = false;
                        btnRemovePlayerOffer.Enabled = false;
                        btnReserveOffer.Enabled = false;
                        pnlOffer.Visible = false;
                        pnlPlayerOffer.Visible = true;
                        btnReserveOffer.Text = Localize("RESERVE_OFFER");
                        DisplayPlayerInfo();
                        BindGrid();

                    }
                }
                    

                if (hdnAction.Value == "Remove")
                {
                    one = dal.GetUC_X_OverrideTypeList((long)OverRideType.DeleteOffer)[0];
                }
                else if (hdnAction.Value == "Add")
                {
                    one = dal.GetUC_X_OverrideTypeList((long)OverRideType.AddOffer)[0];
                }
                else if (hdnAction.Value == "Reserve" || hdnAction.Value == "Unreserve")
                {
                    one = dal.GetUC_X_OverrideTypeList((long)OverRideType.ReserveOffer)[0];
                }
            }
            else
            {
                Response.Redirect("Home.aspx", true);
            }
            FillDetail();
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "StopParent", "StopParent();ToggleGridPanel('0','0');", true);
        }
        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }
        /// <summary>
        /// Get Extended bucket views
        /// </summary>
        /// <returns></returns>
        private List<EbBucketViewInfo> ValidateBucketViews()
        {
            // Get all consolidatedbucketviews
            // Get all Defaultbucketviews who not part of any consolidated bucket view

            var bucketViewsList = BucketApiHandler.ApiAccess.GetAllBucketViews()?.Where(b => b.IsActive).ToList();

            // getting consolidate and default bucket view, bucket having active and started

            List<EbBucketInfo> buckets = BucketApiHandler.ApiAccess.GetAllExtendedBuckets();
            List<EbBucketViewInfo> extendedBucketViewList = bucketViewsList;

            Dictionary<int, List<int>> dictBucketViewBucketMapping = new Dictionary<int, List<int>>(); // bucketid, list<bucketViewid>

            var consolidatedBucketViews = extendedBucketViewList.Where(x => x.IsActive && x.IsConsolidatedBucketView).ToList();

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

            var defaultbucketviews = extendedBucketViewList.Where(x => x.IsActive && x.IsDefaultBucketView).ToList();

            defaultbucketviews = defaultbucketviews.Where(x => x.BucketInfo.Any(y => !dictBucketViewBucketMapping.ContainsKey(y.Id))).ToList();

            defaultbucketviews.AddRange(consolidatedBucketViews);
            return defaultbucketviews.OrderBy(x => x.DisplayName).ToList();
        }

        /// <summary>
        /// Displays the player information.
        /// </summary>
        private void DisplayPlayerInfo()
        {
            string strUniversalPlayerId = string.Empty;
            if (Convert.ToString(Session[GlobalConstants.UniversalPlayerId_Str]) != string.Empty)
                strUniversalPlayerId = Convert.ToString(Session[GlobalConstants.UniversalPlayerId_Str]);

            List<PlayerInfo> lstPlayerInfo = PlayerDAL.getPlayerInfo(strUniversalPlayerId.Trim());
            if (lstPlayerInfo.Count > AppConstants.min_count)
            {
                lblUniversalPlayerID.Text = strUniversalPlayerId;
                lblPlayerName.Text = Convert.ToString(lstPlayerInfo[0].MIDDLENAME);
            }
            else
            {
                lblUniversalPlayerID.Text = string.Empty;
                lblPlayerName.Text = string.Empty;
            }

            ViewState[OFFER_HEADER] = "Offer Details";/*lblPlayerName.Text + " " + lblUniversalPlayerID.Text;*/
        }

        #region BindGrid

        /// <summary>
        /// Fills the detail.
        /// </summary>
        private void FillDetail()
        {
            DataTable dt = objOffer.EmptyTable();
            drPlayerOffer = dt.Rows[0];
            drMasterOffer = dt.Rows[0];
        }



        /// <summary>
        /// Bind assigned player offers list
        /// </summary>
        /// <param name="skip"></param>
        /// <param name="skipDataCall"></param>
        private void BindGrid(int skip = 0, bool skipDataCall = false)
        {

            List<PlayerOffer> lstPlayerOffers = new List<PlayerOffer>();
            playerId = Convert.ToInt64(Session["PlayerId"].ToString());
            //Validate start and end date
            lblErrorMessage.Text = string.Empty;
            DateTime? validFrom = null, validTo = null;
            var DATE_FORMAT = Globalize("OFFER_DATE_FORMAT_CS");

            if (!string.IsNullOrEmpty(txtStartDate.Text))
            {
                if (!DateTime.TryParseExact(txtStartDate.Text, DATE_FORMAT, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime validFromDt))
                {
                    lblErrorMessage.Text = string.Format(Localize("VALIDFROM_ERROR_MESSAGE"), DATE_FORMAT);
                    InvalidSearchTask();
                    return;
                }
                validFrom = validFromDt;
            }

            if (!string.IsNullOrEmpty(txtEndDate.Text))
            {
                if (!DateTime.TryParseExact(txtEndDate.Text, DATE_FORMAT, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime validToDt))
                {

                    lblErrorMessage.Text = string.Format(Localize("VALIDTO_ERROR_MESSAGE"), DATE_FORMAT);
                    InvalidSearchTask();
                    return;
                }
                validTo = validToDt;
            }

            if (!string.IsNullOrEmpty(txtStartDate.Text) && !string.IsNullOrEmpty(txtEndDate.Text))
            {
                DateTime.TryParseExact(txtStartDate.Text, DATE_FORMAT, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime startDate);
                DateTime.TryParseExact(txtEndDate.Text, DATE_FORMAT, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime endDate);
                if (startDate > endDate)
                {
                    InvalidSearchTask();
                    lblErrorMessage.Text = Localize("MSG_SEARCH_INVALID_DATE");
                    return;
                }
            }
            if (!skipDataCall)
            {
                DataSet dsOffer = BindPlayerOffers(playerId: playerId, skip: skip, validFrom: validFrom, validTo: validTo);
                if (dsOffer != null && dsOffer.Tables.Count > 0 && dsOffer.Tables[0] != null)
                {
                    lstPlayerOffers = GetMapPlayerOffer(dsOffer.Tables[0]);
                }
            }


            if (lstPlayerOffers != null)
            {
                grdPlayerOffers.DataSource = lstPlayerOffers;
                grdPlayerOffers.DataBind();
            }
            else
            {
                btnRemovePlayerOffer.Enabled = false;
                btnReserveOffer.Enabled = false;
                btnRedeemOffer.Enabled = false;
                btnViewPlayerOffer.Enabled = false;
                btnViewPlayerOffer.Enabled = false;
            }
        }

        private void InvalidSearchTask()
        {
            grdPlayerOffers.DataSource = null;
            grdPlayerOffers.DataBind();
            btnRemovePlayerOffer.Enabled = false;
            btnReserveOffer.Enabled = false;
            btnRedeemOffer.Enabled = false;
            btnViewPlayerOffer.Enabled = false;
            btnViewPlayerOffer.Enabled = false;
            upDashboardOffer.Update();
        }

        /// <summary>
        /// Handles the text changed event of the txtStartDate control.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void txtStartDate_OnTextChanged(object sender, EventArgs e)
        {
            upDashboardOffer.Update();
        }

        /// <summary>
        /// Binds the grid.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        private DataSet BindPlayerOffers(long playerId, int skip = 0, int top = DEFAULTTOPRECORDS, DateTime? validFrom = null, DateTime? validTo = null)
        {

            DataSet dsOffer = new DataSet();
            long defaultPropertyID = 1;

            if (Session[DEFAULT_PROP] != null)
                defaultPropertyID = Convert.ToInt64(Session[DEFAULT_PROP]);

            List<long> propertyIds = new List<long>();
            var countPropertyNoneSelected = lstPropertySearch.Items.Cast<ListItem>().Where(item => item.Selected).Count();
            if (countPropertyNoneSelected > 0)
            {
                foreach (ListItem item in lstPropertySearch.Items)
                {
                    if (item.Selected)
                        propertyIds.Add(Convert.ToInt64(item.Value));
                }
            }
            else
            {
                foreach (ListItem item in lstPropertySearch.Items)
                {
                    propertyIds.Add(Convert.ToInt64(item.Value));
                }
            }


            var propIds = string.Join(",", propertyIds);
            try
            {
                dsOffer = objOffer.GetOffer(playerId, ConcatenateCheckBoxItems(), propIds, defaultPropertyID, skip, top, txtOfferNameSearch.Text.Trim(), validFrom, validTo);

                if (dsOffer != null && dsOffer.Tables.Count > 0 && dsOffer.Tables[1] != null)
                {
                    dtChildPlayerOffer = dsOffer.Tables[1];
                    dtChildPlayerOffer.Select().ToList().ForEach(r => r["RedemptionDateTime"] = ConvertToLocalDateTime(r["RedemptionDateTime"]));
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }

            return dsOffer;
        }

        protected void btnSearchResult_Click(object sender, EventArgs e)
        {
            PlayerRestriction playerRestriction = PlayerRestriction(playerId, PropertyId, Restrictions.IssueOffer, objGroupPermissionInfo.DAPOVERRIDE);
            if (playerRestriction.IsRestricted || _Deceased || _Merge || Archived)
            {
                ShowInactivePlayerModal(playerRestriction, _Merge, _Deceased, Archived);
            }
            else
            {
                BindGrid();
            }
        }
        protected string AddChildGridRow(object playerOfferId)
        {
            string formatedString = string.Empty;
            if (playerOfferId != null)
            {
                string id = string.Format("tr{0}", playerOfferId);
                formatedString = String.Format(@"</td></tr><tr id ='{0}' class='collapsed-row'><td colspan='100' style='padding:0px; margin:0px;'>", id);
            }
            return formatedString;
        }

        private void BindInnerGrid(GridView childGridPlayerOffer, long playerOfferId)
        {
            childGridPlayerOffer.DataSource = dtChildPlayerOffer.AsEnumerable()
                           .Where(x => x.Field<long>("PlayerOfferID") == playerOfferId)
                           .AsDataView();
            childGridPlayerOffer.DataBind();
        }

        private void ConvertDatetimeByZone()
        {
            foreach (DataRow dr in dtChildPlayerOffer.Rows)
            {
                if (!string.IsNullOrEmpty(dr["RedemptionDateTime"].ToString()))
                {
                    var redemption = FormatDateTime(dr["RedemptionDateTime"]);
                    dr["RedemptionDateTime"] = redemption;
                }
            }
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

        private List<PlayerOffer> GetMapPlayerOffer(DataTable dt)
        {
            List<PlayerOffer> lstPlayerOffer = new List<PlayerOffer>();

            if (dt != null)
            {
                foreach (DataRow row in dt.Rows)
                {
                    PlayerOffer playerOffer = new PlayerOffer
                    {
                        PlayerOfferId = Convert.ToInt64(row["playerofferid"]),
                        OfferMasterId = Convert.ToInt64(row["OfferMasterId"]),
                        OfferTypeId = Convert.ToInt64(row["offertypeid"]),
                        OfferName = row["offername"].ToString(),
                        OfferCode = row["OfferCode"].ToString(),
                        OfferTypeName = row["offertypename"].ToString(),
                        AvailableStartDate = Convert.ToDateTime(row["AvailableStartDate"]),
                        AvailableEndDate = Convert.ToDateTime(row["AvailableEndDate"]),
                        Blackout = Convert.ToInt32(row["blackout"]),
                        OfferStatus = row["Status"].ToString(),
                        Amount = Convert.ToDecimal(row["Amount"]),
                        AllowPartialRedemption = row["AllowPartialRedemption"].ToString(),
                        PropertyName = row["PropertyName"].ToString(),
                        IsReservable = Convert.ToBoolean(row["Reservable"].ToString()),
                        IsKiosk = Convert.ToInt32(row["IsKiosk"].ToString()),
                        WebAppRedeemable = Convert.ToBoolean(row["WebAppRedeemable"]),
                        IsPrivate = Convert.ToBoolean(row["IsPrivate"].ToString())
                    };

                    playerOffer.AmountStr = GetFormatedBalance(playerOffer.OfferTypeName, playerOffer.Amount);
                    lstPlayerOffer.Add(playerOffer);
                }
            }
            return lstPlayerOffer;
        }

        /// <summary>
        /// Binds the offer.
        /// </summary>
        private void BindOfferReason()
        {
            try
            {
                DataSet dsOffer = objOffer.GetOfferReason();

                if (dsOffer != null && dsOffer.Tables[0].Rows.Count > AppConstants.min_count)
                {
                    ddlReason.DataSource = dsOffer;
                    ddlReason.DataBind();
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindReason", "DashBoardOffer", ex.ToString());
            }
        }

        private void BindNotAssignedOffer(int skip = 0, bool skipDataCall = false, string offerName = null, DateTime? validFrom = null, DateTime? validTo = null, string propertyIds = null, bool isPageChanged = false, int top = DEFAULTTOPRECORDS)
        {

            List<MasterOffer> lstMasterOffer = new List<MasterOffer>();

            if (!skipDataCall)
            {
                lstMasterOffer = BindNotAssigned(playerId, skip, offerName: offerName, validFrom: validFrom, validTo: validTo, propertyIds: propertyIds, isPageChanged: isPageChanged, top: top);
            }
            this.grdNewOffers.Columns[7].Visible = objGroupPermissionInfo.VIEWASSIGNPLAYERPRIVATEOFFER;
            grdNewOffers.DataSource = null;
            grdNewOffers.DataSource = lstMasterOffer;
            grdNewOffers.DataBind();
        }

        /// <summary>
        /// Binds the not assigned.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        private List<MasterOffer> BindNotAssigned(long playerId, int skip = 0, int top = DEFAULTTOPRECORDS, string offerName = null, DateTime? validFrom = null, DateTime? validTo = null, string propertyIds = null, bool isPageChanged = false)
        {

            List<MasterOffer> lstMasterOffer = new List<MasterOffer>();
            try
            {
                long defaultPropertyID = 1;
                bool? isPrivate = null;
                if (Session[DEFAULT_PROP] != null)
                    defaultPropertyID = Convert.ToInt64(Session[DEFAULT_PROP]);

                if (isPageChanged && MasterOfferStore.Count > 0 && top <= MasterOfferStore.Count)
                {
                    return MasterOfferStore;
                }

                skip = isPageChanged ? MasterOfferStore.Count : skip;
                top = isPageChanged & top > MasterOfferStore.Count ? top - MasterOfferStore.Count : top;

                if (objGroupPermissionInfo.VIEWASSIGNPLAYERPRIVATEOFFER)
                    if (ddlIsPrivate.SelectedIndex == 0)
                        isPrivate = null;
                    else
                        isPrivate = (ddlIsPrivate.SelectedValue.Equals("1")) ? true : false;
                else
                    isPrivate = false;

                lstMasterOffer = objOffer.GetNotAssignedOffer(playerId, string.IsNullOrEmpty(propertyIds) ? Session[ASSIGNED_PROPERTIES].ToString() : propertyIds, defaultPropertyID, isPrivate, skip, top, offerName: offerName, validFrom: validFrom, validTo: validTo);

                if (lstMasterOffer != null && lstMasterOffer.Count > 0)
                {
                    foreach (var offer in lstMasterOffer)
                    {
                        offer.AmountStr = GetFormatedBalance(offer.OfferTypeName, offer.Amount);
                    }
                }
                if (isPageChanged && lstMasterOffer != null && lstMasterOffer.Any())
                {
                    MasterOfferStore.AddRange(lstMasterOffer.Where(x => MasterOfferStore.FirstOrDefault(y => y.OfferMasterId == x.OfferMasterId) == null).ToList());
                }
                else if (lstMasterOffer != null && lstMasterOffer.Any())
                {
                    MasterOfferStore = new List<MasterOffer>(lstMasterOffer);
                }
                else if (!isPageChanged && (lstMasterOffer == null || !lstMasterOffer.Any()))
                {
                    MasterOfferStore = new List<MasterOffer>();
                }

                lstMasterOffer = MasterOfferStore;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }

            return lstMasterOffer;
        }

        /// <summary>
        /// CHKs the status changed.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void chkStatusChanged(object sender, EventArgs e)
        {
            BindGrid();
        }

        /// <summary>
        /// Concatenates the CheckBox items.
        /// </summary>
        /// <returns></returns>
        private string ConcatenateCheckBoxItems()
        {
            if (chkActive.Checked)
                OfferStatus.Append("1");
            if (chkRedeemed.Checked)
                OfferStatus.Append(",2");
            if (chkVoided.Checked)
                OfferStatus.Append(",3");
            if (chkExpired.Checked)
                OfferStatus.Append(",5");
            if (chkReserved.Checked)
                OfferStatus.Append(",6");
            return OfferStatus.ToString();
        }
        #endregion

        /// <summary>
        /// Handles the Click event of the btnAdd control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ImageClickEventArgs"/> instance containing the event data.</param>
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            PlayerRestriction playerRestriction = PlayerRestriction(playerId, PropertyId, Restrictions.IssueOffer, objGroupPermissionInfo.DAPOVERRIDE);
            if (playerRestriction.IsRestricted || _Deceased || _Merge || Archived)
            {
                ShowInactivePlayerModal(playerRestriction, _Merge, _Deceased, Archived);
            }
            else
            {
                pnlOffer.Visible = true;
                pnlPlayerOffer.Visible = false;
                BindProperties(lstProperty);
                MasterOfferStore = new List<MasterOffer>();
                grdNewOffers.PageIndex = 0;
                BindNotAssignedOffer();
            }
        }

        /// <summary>
        /// Handles the Click event of the btnView control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ImageClickEventArgs"/> instance containing the event data.</param>
        protected void btnView_Click(object sender, ImageClickEventArgs e)
        {
            int skip = 0;
            int top = 54;
            GridViewRow viewRow = grdNewOffers.SelectedRow;
            if (viewRow != null)
            {

                HiddenField hdnOfferMasterId = viewRow.FindControl("hdnOfferMasterId") as HiddenField;
                lblDetail.Text = hdnOfferMasterId.Value.ToString();

                string header = ViewState[OFFER_HEADER].ToString();
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "OfferDetailPopup", "ShowOfferDetailsModal1('" + header + "');", true);
                upOfferDetail1.Update();

                string propertyIDs = "";
                long defaultPropertyID = 1;

                if (Session[DEFAULT_PROP] != null)
                    defaultPropertyID = Convert.ToInt64(Session[DEFAULT_PROP]);

                if (Session[ASSIGNED_PROPERTIES] != null)
                    propertyIDs = Session[ASSIGNED_PROPERTIES].ToString();

                DataSet dsOffer = objOffer.GetOffer(playerId, OfferStatus.ToString(), propertyIDs, defaultPropertyID, skip, top, "", null, null);

                drPlayerOffer = dsOffer.Tables[0].Rows[0];
            }


        }

        /// <summary>
        /// Handles the Click event of the btnViewOffer control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ImageClickEventArgs"/> instance containing the event data.</param>
        protected void btnViewOffer_Click(object sender, ImageClickEventArgs e)
        {
            GridViewRow viewRow = grdNewOffers.SelectedRow;
            if (viewRow != null)
            {
                HiddenField hdnOfferMasterId = viewRow.FindControl("hdnOfferMasterId") as HiddenField;
                lblDetail.Text = hdnOfferMasterId.Value.ToString();
                string header = ViewState[OFFER_HEADER].ToString();
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "OfferDetailPopup", "ShowOfferDetailsModal2('" + header + "');", true);
                upOfferDetail2.Update();

            }
        }

        /// <summary>
        /// Handles the Click event of the btnViewPlayerOffer control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnViewPlayerOffer_Click(object sender, EventArgs e)
        {
            string header = ViewState[OFFER_HEADER].ToString();
            GridViewRow viewRow = grdPlayerOffers.SelectedRow;

            if (viewRow != null)
            {
                DisplayPlayerInfo();
                HiddenField lblPlayerOfferId = viewRow.FindControl("hdnPlayerOfferId") as HiddenField;
                Label lblOfferType = viewRow.FindControl("lblOfferTypeName") as Label;
                long playerOfferId = Convert.ToInt64(lblPlayerOfferId.Value);

                //Is Private Offer                
                HiddenField hdnPrivate = viewRow.FindControl("hdnIsPrivate") as HiddenField;
                bool.TryParse(hdnPrivate.Value, out bool isPrivate);
                txtPlayerPrivateOffer.Text = isPrivate ? Localize("Y") : Localize("N");

                DataSet dsOfferDetail = objOffer.GetOfferDetail(playerOfferId, 0, Session[ASSIGNED_PROPERTIES].ToString());
                string ExpireOn = "";

                if (dsOfferDetail != null && dsOfferDetail.Tables[0] != null)
                {
                    foreach (DataRow rw in dsOfferDetail.Tables[0].Rows)
                    {
                        if (rw["Expiration"] != DBNull.Value)
                        {
                            ExpireOn = Convert.ToDateTime(Convert.ToString(rw["Expiration"]).Replace(" +00:00", "")).ToString();
                            if (Convert.ToBoolean(rw["IsDateTimeConversionRequired"]) == true)
                            {
                                ExpireOn = ConvertToLocalDateTime(rw["Expiration"]);
                            }
                        }

                        txtRedeemedDate.Text = ConvertToLocalDateTime(rw["RedeemedDate"]);
                        txtVoidedDate.Text = ConvertToLocalDateTime(rw["VoidedDate"]);
                    }

                    txtExpiration.Text = ExpireOn;
                    txtExpirationDate.Text = ExpireOn;
                    drPlayerOffer = dsOfferDetail.Tables[0].Rows[0];
                    txtIssuedAmout.Text = GetFormatedBalance(lblOfferType.Text.Trim(), Convert.ToDecimal(drPlayerOffer[5]));
                    txtRedeemedAmout.Text = GetFormatedBalance(lblOfferType.Text.Trim(), Convert.ToDecimal(drPlayerOffer[6]));
                    txtAvailableAmount.Text = GetFormatedBalance(lblOfferType.Text.Trim(), Convert.ToDecimal(drPlayerOffer[17]));
                    txtSegmentName.Text = drPlayerOffer[20].ToString();
                    txtCampaignName.Text = drPlayerOffer[19].ToString();
                    string properties = drPlayerOffer[18].ToString();

                    ScriptManager.RegisterStartupScript(this.Page, GetType(), "OfferDetailsPopup", "ShowOfferDetailsModal1('" + header + "');", true);
                    upOfferDetail1.Update();
                }

            }

        }

        /// <summary>
        /// Handles the Click event of the btnRemovePlayerOffer control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnRemovePlayerOffer_Click(object sender, EventArgs e)
        {
            PlayerRestriction playerRestriction = PlayerRestriction(playerId, PropertyId, Restrictions.DeleteOffer, objGroupPermissionInfo.DAPOVERRIDE);
            if (playerRestriction.IsRestricted || _Deceased || _Merge || Archived)
            {
                ShowInactivePlayerModal(playerRestriction, _Merge, _Deceased, Archived);
                return;
            }
            else
            {
                GridViewRow viewRow = grdPlayerOffers.SelectedRow;
                if (viewRow != null)
                {

                    HiddenField lblPlayerOfferId = viewRow.FindControl("hdnPlayerOfferId") as HiddenField;
                    long playerOfferId = Convert.ToInt64(lblPlayerOfferId.Value);
                    Label lblOfferName = viewRow.FindControl("lblOfferName") as Label;

                    one = dal.GetUC_X_OverrideTypeList((long)OverRideType.DeleteOffer)[0];

                    if (one.ShowPassword || one.ShowComment || one.ShowReason)
                    {
                        ValidatePasswordPanel.Visible = one.ShowPassword;
                        ValidateReasonPanel.Visible = one.ShowReason;
                        ValidateCommentPanel.Visible = one.ShowComment;
                        PasswordRequired.Visible = one.RequirePassword;
                        ReasonRequired.Visible = one.RequireReason;
                        CommentRequired.Visible = one.RequireComment;

                        TxtAuthComment.Text = "";
                        TxtAuthorisationPwd.Text = "";
                        ScriptManager.RegisterStartupScript(this.Page, GetType(), "AuthorizationPopup", "ShowOfferAction('" + Globalize(GlobalResourceKeys.AUTHORIZATION_KEY) + "');", true);
                        upOfferAction.Update();

                        hdnAction.Value = AppConstants.Remove;
                        pnlPopupMessage.Visible = false;
                        pnlPopupValidation.Visible = true;
                    }
                    else
                    {
                        DoRemoveOfferFromPlayer();
                    }
                }
                else
                {
                    // message select one row
                }
            }
        }

        /// <summary>
        /// Handles the Click event of the btnAddToOffer control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnAddToOffer_Click(object sender, EventArgs e)
        {
            PlayerRestriction playerRestriction = PlayerRestriction(playerId, PropertyId, Restrictions.IssueOffer, objGroupPermissionInfo.DAPOVERRIDE);
            if (playerRestriction.IsRestricted || _Deceased || _Merge || Archived)
            {
                ShowInactivePlayerModal(playerRestriction, _Merge, _Deceased, Archived);
                return;
            }

            GridViewRow viewRow = grdNewOffers.SelectedRow;
            if (viewRow != null)
            {
                one = dal.GetUC_X_OverrideTypeList(15)[0];
                hdnAction.Value = "Add";

                if (one.ShowPassword || one.ShowComment || one.ShowReason)
                {
                    ValidatePasswordPanel.Visible = one.ShowPassword;
                    ValidateReasonPanel.Visible = one.ShowReason;
                    ValidateCommentPanel.Visible = one.ShowComment;
                    PasswordRequired.Visible = one.RequirePassword;
                    ReasonRequired.Visible = one.RequireReason;
                    CommentRequired.Visible = one.RequireComment;

                    TxtAuthComment.Text = String.Empty;
                    TxtAuthorisationPwd.Text = String.Empty;
                    ScriptManager.RegisterStartupScript(this.Page, GetType(), "AuthorizationPopup", "ShowOfferAction('" + Globalize(GlobalResourceKeys.AUTHORIZATION_KEY) + "');", true);
                    upOfferAction.Update();
                    hdnAction.Value = AppConstants.Add;
                    pnlPopupMessage.Visible = false;
                    pnlPopupValidation.Visible = true;
                }
                else
                {
                    DoAdderOfferToPlayer();
                }
            }
        }

        /// <summary>
        /// Handles the Click event of the btnVoidOffer control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnVoidOffer_Click(object sender, EventArgs e)
        {
            GridViewRow viewRow = grdNewOffers.SelectedRow;
            if (viewRow != null)
            {
                TxtAuthComment.Text = String.Empty;
                TxtAuthorisationPwd.Text = String.Empty;
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "AuthorizationPopup", "ShowOfferAction('" + Globalize(GlobalResourceKeys.AUTHORIZATION_KEY) + "');", true);
                upOfferAction.Update();
                hdnAction.Value = AppConstants.Void;
                pnlPopupMessage.Visible = false;
                pnlPopupValidation.Visible = true;
            }

        }

        /// <summary>
        /// Handles the Click event of the btnR control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnR_Click(object sender, EventArgs e)
        {
            var offerid = e.ToString();
            //wdwOfferRestrition.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
        }

        /// <summary>
        /// Handles the Click event of the btnCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            pnlOffer.Visible = false;
            pnlPlayerOffer.Visible = true;
            Session["PlayerOffer"] = null;
            ClearOfferFiler();
            BindGrid();
            MasterOfferStore = new List<MasterOffer>();
        }

        /// <summary>
        /// Handles the Click event of the btnViewOfferDetail control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnViewOfferDetail_Click(object sender, EventArgs e)
        {
            GridViewRow viewRow = grdNewOffers.SelectedRow;
            if (viewRow != null)
            {
                HiddenField hdnOfferMasterId = viewRow.FindControl("hdnOfferMasterId") as HiddenField;
                Label lblOfferName = viewRow.FindControl("lblOfferTypeName") as Label;
                long OfferMasterId = Convert.ToInt64(hdnOfferMasterId.Value);
                DataSet dsOfferDetail = objOffer.GetOfferDetail(0, Convert.ToInt64(OfferMasterId), Session[ASSIGNED_PROPERTIES].ToString());
                drMasterOffer = dsOfferDetail.Tables[0].Rows[0];
                txtIssuedAmoutnew.Text = GetFormatedBalance(lblOfferName.Text, Convert.ToDecimal(drMasterOffer[5]));
                txtExpiration.Text = drMasterOffer[7].ToString();
                //Is Private Offer
                txtIsPrivateOffer.Visible = objGroupPermissionInfo.VIEWASSIGNPLAYERPRIVATEOFFER;
                lblIsPrivate.Visible = objGroupPermissionInfo.VIEWASSIGNPLAYERPRIVATEOFFER;
                HiddenField hdnPrivate = viewRow.FindControl("hdnIsPrivate") as HiddenField;
                bool.TryParse(hdnPrivate.Value, out bool isPrivate);
                txtIsPrivateOffer.Text = isPrivate ? Localize("Y") : Localize("N");

                string header = ViewState[OFFER_HEADER].ToString();
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "OfferDetailPopup", "ShowOfferDetailsModal2('" + header + "');", true);
                upOfferDetail2.Update();
            }

        }

        /// <summary>
        /// Handles the Click event of the btnPopupCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnPopupCancel_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "AuthorizationPopup", "HideOfferAction();", true);

        }

        #region Authorization
        /// <summary>
        /// Gets the users.
        /// </summary>
        private void GetUsers()
        {
            string lstrDeviceIP = base.Context.Request.UserHostAddress;

            lblError.Text = "";
            string AdGroupSites = string.Empty;
            string AdSessionId = string.Empty;
            string LoginName = string.Empty;

            //Getting Session values
            SessionInfo objSessionInfoNew = new SessionInfo();
            try
            {
                objSessionInfoNew = (SessionInfo)Session[USER_SESSION_DATA];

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

                if (ViewState["PasswordValidity1"] != null && ViewState["PasswordValidity1"].ToString() == AppConstants.One)
                {
                    SessionId = objUserSessionManager.LogUserSession(objUserSessionInfo);
                    Response.Redirect("Home.aspx");
                }
                else if (ViewState["PasswordValidity1"] != null && ViewState["PasswordValidity1"].ToString() == AppConstants.Two)
                {

                    ViewState["PasswordValidity1"] = AppConstants.Zero;
                }
                else if (ViewState["PasswordValidity1"] != null && ViewState["PasswordValidity1"].ToString() == AppConstants.Three)
                {

                    ViewState["PasswordValidity1"] = AppConstants.Zero;

                }
                else
                {

                    GetActiveDirectoryUsers(objUserSessionInfo);

                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }
        /// <summary>
        /// Gets the active directory users.
        /// </summary>
        /// <param name="objUserSessionInfo">The object user session information.</param>
        private void GetActiveDirectoryUsers(UserSessionInfo objUserSessionInfo)
        {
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
                #endregion

                if (lstActiveDirGrpInfo != null && lstActiveDirGrpInfo.Count > AppConstants.min_count)
                {
                    for (int i = 0; i < lstActiveDirGrpInfo.Count; i++)
                    {
                        ;
                        adsgroup += lstActiveDirGrpInfo[i].GroupName;
                        adsgroup += ",";
                    }

                    AccessControlManager objAccessControlManager = new AccessControlManager();
                    AdGroupSites = objAccessControlManager.getSitesforAdGroupAsCSV(string.Empty, adsgroup);
                    Session[ADGROUPLIST] = adsgroup;

                    ViewState["password1"] = TxtAuthorisationPwd.Text.Trim();
                    LoginName = objUserSessionInfo.Userid;

                    ConfigInfo objConfigInfo = StaticGlobalInfo.objConfigInfo;


                    #region Check Password Expiration
                    try
                    {
                        if (lstActiveDirGrpInfo[0].PWDExpInDays == 512)
                        {
                            ViewState["PasswordValidity1"] = AppConstants.Three;
                            Session["PasswordChgMsg"] = Localize("CHANGE_PASSWORD");
                            string Message = Localize("CHANGE_PASSWORD");
                            ScriptManager.RegisterStartupScript(Page, this.GetType(), "alert", string.Format("firstloginpopup('{0}');", Message), true);
                        }
                        else if ((lstActiveDirGrpInfo[0].PWDExpInDays == lstActiveDirGrpInfo[0].MaxPwdAge) || (lstActiveDirGrpInfo[0].PWDExpInDays) > objConfigInfo.PwdExpNotifyPeriod)
                        {
                            _loginSuccess = true;
                        }
                        else if (((lstActiveDirGrpInfo[0].PWDExpInDays) >= 0) && (lstActiveDirGrpInfo[0].PWDExpInDays) <= objConfigInfo.PwdExpNotifyPeriod)
                        {
                            ViewState["PasswordValidity1"] = AppConstants.One;
                            objUserSessionInfo.UserGroups = adsgroup;
                            SessionId = objUserSessionManager.LogUserSession(objUserSessionInfo);
                            LoginName = objUserSessionInfo.Userid;
                            ViewState["password1"] = TxtAuthorisationPwd.Text.Trim();
                            AdSessionId = Convert.ToString(SessionId);
                        }
                        else
                        {
                            ViewState["PasswordValidity1"] = AppConstants.Two;
                            string Message = Localize("EXPIRED_PASSWORD");
                            ScriptManager.RegisterStartupScript(Page, this.GetType(), "alert", string.Format("divpopup('{0}');", Message), true);
                        }
                    }
                    catch (Exception ex)
                    {
                        ErrorLoggerDAL.ErrorLog("GetActiveDirectoryUsers", "Login", ex.ToString());
                    }
                    #endregion

                }
                else
                {
                    lblError.Text = Localize("INVALID_PASSWORD");
                    ViewState["password1"] = string.Empty;
                    ErrorLoggerDAL.ErrorLog("btnSubmit_Click", "DashBoard", Localize("INVALID_PASSWORD"));
                }
            }
            catch (Exception ex)
            {
                lblError.Text = Localize("INVALID_PASSWORD");
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            if (_loginSuccess)
            {
                // AdjustPlayer();
                SessionInfo objSessInfoNew = new SessionInfo();
                objSessInfoNew = (SessionInfo)Session[USER_SESSION_DATA];
                string entityName = string.Empty;

                SessionInfo objSessionInfoNew = new SessionInfo();
                objSessionInfoNew = (SessionInfo)Session[USER_SESSION_DATA];

                if (hdnAction.Value == AppConstants.Add)
                {
                    DoAdderOfferToPlayer();
                }
                else if (hdnAction.Value == AppConstants.Remove)
                {
                    DoRemoveOfferFromPlayer();
                }
                else if (hdnAction.Value == AppConstants.Void)
                {
                    DoVoidOffer();
                }
                else if (hdnAction.Value == AppConstants.Reserve || hdnAction.Value == AppConstants.Unreserve)
                {
                    DoReserveOffer();
                }
                hdnAction.Value = AppConstants.Zero;
            }
            else
            {
                lblError.Text = Localize("INVALID_PASSWORD");
                ViewState["password1"] = string.Empty;
            }
        }
        #endregion

        /// <summary>
        /// Does the adder offer to player.
        /// </summary>
        private void DoAdderOfferToPlayer()
        {
            propGroupManager = new PropertyGroupManager();

            PatronOffer patronOffer = new PatronOffer();
            pnlPopupMessage.Visible = true;
            pnlPopupValidation.Visible = false;

            GridViewRow viewRow = grdNewOffers.SelectedRow;
            if (viewRow != null)
            {
                HiddenField hdnOfferMasterId = viewRow.FindControl("hdnOfferMasterId") as HiddenField;
                Label lblOfferName = viewRow.FindControl("lblOfferName") as Label;
                Label lblExpirationDate = viewRow.FindControl("lblAvailableStartDate") as Label;
                Label lblOfferType = viewRow.FindControl("lblOfferTypeName") as Label;
                Label lblAmount = viewRow.FindControl("lblAmount") as Label;
                long OfferMasterId = Convert.ToInt64(hdnOfferMasterId.Value);

                patronOffer.OfferName = lblOfferName.Text.Trim();
                string format = "MM/dd/yyyy";
                patronOffer.ExpirationDate = DateTime.ParseExact(lblExpirationDate.Text, format, System.Globalization.CultureInfo.InvariantCulture);
                patronOffer.OfferType = lblOfferType.Text;
                patronOffer.PlayerId = playerId;
                string amount = lblAmount.Text;
                RemoveCurrencySymbol(lblOfferType.Text, ref amount);

                decimal grossAmount;
                if (!decimal.TryParse(amount.Trim(), out grossAmount)) grossAmount = 0;

                patronOffer.Amount = grossAmount;
                patronOffer.OfferMasterId = OfferMasterId;
                patronOffer.OutletId = null;
                patronOffer.GamingDate = null;
                patronOffer.RedeemedDate = null;
                patronOffer.VoidedDate = null;
                patronOffer.TransactionDate = DateTime.Now;
                patronOffer.Quantity = 1;
                patronOffer.Status = 1;

                ConfigInfo objInfo = ConfigDetailsDAL.Get(PATRONLOGIX_ENGINE_TOTAL_PLAYERMOD);
                if (objInfo != null)
                {
                    patronOffer.PlayerMode = (int)playerId % objInfo.PATRONLOGIX_ENGINE_PLAYERMOD;
                }
                SessionInfo objSessionInfo = (SessionInfo)Session[USER_SESSION_DATA];
                patronOffer.UserId = objSessionInfo.LoginName;
                patronOffer.AuthorizerId = objSessionInfo.LoginName;

                long selectedValue = 0;
                if (one.ShowReason)
                {
                    selectedValue = Convert.ToInt64(ddlReason.SelectedValue);
                }

                patronOffer.SourcePropertyId = Session[DEFAULT_PROP] != null ? Convert.ToInt64(Session[DEFAULT_PROP]) : (long?)null;
                ITimeZoneWrapper _timeZoneWrapper = new TimeZoneWrapper();
                patronOffer.GamingDate = _timeZoneWrapper.GetPropertyGamingDate(patronOffer.SourcePropertyId.Value, DateTimeOffset.Now);
                long ret = objOffer.AssignOfferToPlayer(patronOffer);

                bool isServiceError = false;
                if (lblOfferType.Text.Equals(GlobalConstants.PROMO_OFFER_TYPE, StringComparison.InvariantCultureIgnoreCase) && OfferMasterId > 0)
                {
                    string response = BucketApiHandler.ApiAccess.AddPlayerOffer(ret, SessionUserId, PropertyId, objGroupPermissionInfo.DAPOVERRIDE);

                    if (!string.IsNullOrEmpty(response))
                    {
                        ret = Convert.ToInt64(AppConstants.Zero);
                        ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, response);
                        isServiceError = true;
                    }
                }


                string header = Localize("INFORMATION");
                if (ret > AppConstants.min_count)
                {
                    FormDAL.InsertOverridingLog(Request.UserHostAddress, TxtAuthComment.Text.ToString(), string.Empty, objSessionInfo.LoginName, string.Empty, string.Empty, playerId, _lnPropId, OverRideType.AddOffer, objSessionInfo.LoginName, ret, Convert.ToInt64(ddlReason.SelectedValue), 1);
                    lblPopupMessage.Text = $"{Localize("YOUVE_ADDED")} {patronOffer.OfferName} {Localize("TO_PLAYER")} {lblPlayerName.Text}";
                    ScriptManager.RegisterStartupScript(this.Page, GetType(), "AuthorizationPopup", "ShowOfferAction('" + header + "');", true);
                }
                else
                {
                    lblPopupMessage.Text = isServiceError ? Localize("SERVICE_ERROR_MESSAGE") : $"{Localize("ERROR_ADDING")} {patronOffer.OfferName} {Localize("TO_PLAYER")}";
                    ScriptManager.RegisterStartupScript(this.Page, GetType(), "AuthorizationPopup", "ShowOfferAction('" + header + "');", true);
                }
                TxtAuthComment.Text = string.Empty;
                BindNotAssignedOffer();
                upOfferAction.Update();
                upDashboardOffer.Update();
            }

        }

        private void RemoveCurrencySymbol(string typeName, ref string amount)
        {
            decimal formattedamount = 0;
            // if promoSymbol and non promo symbol is null create view state for currencies
            if (ViewState[PROMO_CURRENCY_SYMBOL] == null || ViewState[NON_PROMO_CURRENCY_SYMBOL] == null)
            {
                GetFormatedBalance(typeName, formattedamount);
            }

            string promoSymbol = ViewState[PROMO_CURRENCY_SYMBOL] != null ? ViewState[PROMO_CURRENCY_SYMBOL].ToString() : string.Empty;
            string nonPromoSymbol = ViewState[NON_PROMO_CURRENCY_SYMBOL] != null ? ViewState[NON_PROMO_CURRENCY_SYMBOL].ToString() : string.Empty;

            if (typeName.Equals(GlobalConstants.PROMO_OFFER_TYPE, StringComparison.InvariantCultureIgnoreCase))
            {
                amount = amount.Replace(promoSymbol, " ");
            }
            else
            {
                amount = amount.Replace(nonPromoSymbol, " ");
            }
        }



        /// <summary>
        /// Does the void offer.
        /// </summary>
        private void DoVoidOffer()
        {
            pnlPopupMessage.Visible = true;
            pnlPopupValidation.Visible = false;

            GridViewRow viewRow = grdNewOffers.SelectedRow;
            if (viewRow != null)
            {
                HiddenField hdnOfferMasterId = viewRow.FindControl("hdnOfferMasterId") as HiddenField;
                Label lblOfferName = viewRow.FindControl("lblOfferName") as Label;
                Label lblExpirationDate = viewRow.FindControl("lblOfferName") as Label;

                var offername = lblOfferName.Text;
                long offerid = Convert.ToInt64(hdnOfferMasterId.Value);
                int PlayerMode = 0;
                long _lnPropId = 0;
                ConfigInfo objInfo = ConfigDetailsDAL.Get(PATRONLOGIX_ENGINE_TOTAL_PLAYERMOD);
                if (objInfo != null)
                {
                    PlayerMode = (int)playerId % objInfo.PATRONLOGIX_ENGINE_PLAYERMOD;
                }
                SessionInfo objSessionInfo = (SessionInfo)Session[USER_SESSION_DATA];

                long selectedValue = 0;

                if (one.ShowReason)
                {
                    selectedValue = Convert.ToInt64(ddlReason.SelectedValue);
                }


                string header = Localize("INFORMATION");

                if (objOffer.usp_UC_PL_Offer_VoidByOfferMasterId(offerid) > AppConstants.min_count)
                {
                    _lnPropId = Convert.ToInt64(Session[AppConstants.Default_Prop]);
                    FormDAL.InsertOverridingLog(Request.UserHostAddress, TxtAuthComment.Text.ToString(), string.Empty, objSessionInfo.LoginName, string.Empty, string.Empty, playerId, _lnPropId, OverRideType.DeleteOffer, objSessionInfo.LoginName, offerid, Convert.ToInt64(ddlReason.SelectedValue), 1);
                    lblPopupMessage.Text = $"{offername} {Localize("POPUP_VOID_MSG")}";
                    ScriptManager.RegisterStartupScript(this.Page, GetType(), "AuthorizationPopup", "ShowOfferAction('" + header + "');", true);
                }
                else
                {
                    lblPopupMessage.Text = $"{Localize("POPUP_VOIDERROR_MSG")} {offername}";
                    ScriptManager.RegisterStartupScript(this.Page, GetType(), "AuthorizationPopup", "ShowOfferAction('" + header + "');", true);
                }

                BindNotAssignedOffer();
            }



        }

        /// <summary>
        /// Does the remove offer from player.
        /// </summary>
        private void DoRemoveOfferFromPlayer(string authorizerID = null)
        {

            GridViewRow viewRow = grdPlayerOffers.SelectedRow;
            if (viewRow != null)
            {

                HiddenField lblPlayerOfferId = viewRow.FindControl("hdnPlayerOfferId") as HiddenField;
                long playerOfferId = Convert.ToInt64(lblPlayerOfferId.Value);
                Label lblOfferName = viewRow.FindControl("lblOfferName") as Label;
                Label lblOfferType = viewRow.FindControl("lblOfferTypeName") as Label;
                pnlPopupMessage.Visible = true;
                pnlPopupValidation.Visible = false;
                int PlayerMode = 0;
                long _lnPropId = 0;
                string header = Localize("INFORMATION");
                ConfigInfo objInfo = ConfigDetailsDAL.Get(PATRONLOGIX_ENGINE_TOTAL_PLAYERMOD);

                if (objInfo != null)
                {
                    PlayerMode = (int)playerId % objInfo.PATRONLOGIX_ENGINE_PLAYERMOD;
                }
                SessionInfo objSessionInfo = (SessionInfo)Session[USER_SESSION_DATA];


                long selectedValue = 0;

                if (one.ShowReason)
                {
                    selectedValue = Convert.ToInt64(ddlReason.SelectedValue);
                }

                long? sourcePropertyID = Session[DEFAULT_PROP] != null ? Convert.ToInt64(Session[DEFAULT_PROP]) : (long?)null;


                if (objOffer.usp_UC_PL_Offer_RemoveOfferFromPlayer(playerOfferId, objSessionInfo.LoginName, sourcePropertyID, objSessionInfo.LoginName) > 0)
                {

                    if (lblOfferType.Text.Equals(GlobalConstants.PROMO_OFFER_TYPE, StringComparison.InvariantCultureIgnoreCase))
                    {

                        string response = BucketApiHandler.ApiAccess.DeletePlayerPromoOffer(playerOfferId, SessionUserId);

                        if (!string.IsNullOrEmpty(response))
                        {
                            ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, response);
                        }
                    }


                    _lnPropId = Convert.ToInt64(Session[DEFAULT_PROP]);
                    FormDAL.InsertOverridingLog(Request.UserHostAddress, TxtAuthComment.Text.ToString(), "", objSessionInfo.LoginName, "", "", playerId, _lnPropId, OverRideType.DeleteOffer, objSessionInfo.LoginName, playerOfferId, Convert.ToInt64(ddlReason.SelectedValue), 1);
                    lblPopupMessage.Text = string.Format("Removed {0} from player {1}", lblOfferName.ToolTip.Trim(), lblPlayerName.Text);
                    ScriptManager.RegisterStartupScript(this.Page, GetType(), "AuthorizationPopup", "ShowOfferAction('" + header + "');", true);



                }
                else
                {
                    lblPopupMessage.Text = string.Format("Error removing {0} from player {1}", lblOfferName.ToolTip.Trim(), lblPlayerName.Text);
                    ScriptManager.RegisterStartupScript(this.Page, GetType(), "AuthorizationPopup", "ShowOfferAction('" + header + "');", true);

                }
                upOfferAction.Update();
                TxtAuthComment.Text = string.Empty;
                BindGrid();
                upDashboardOffer.Update();
            }


        }

        /// <summary>
        /// Does the reserve offer.
        /// </summary>
        private void DoReserveOffer(string authorizerID = null)
        {
            GridViewRow viewRow = grdPlayerOffers.SelectedRow;
            if (viewRow != null)
            {

                HiddenField lblPlayerOfferId = viewRow.FindControl("hdnPlayerOfferId") as HiddenField;
                long playerOfferId = Convert.ToInt64(lblPlayerOfferId.Value);
                Label lblOfferName = viewRow.FindControl("lblOfferName") as Label;
                pnlPopupMessage.Visible = true;
                pnlPopupValidation.Visible = false;
                string header = Localize("INFORMATION");
                int PlayerMode = 0;
                long _lnPropId = 0;
                ConfigInfo objInfo = ConfigDetailsDAL.Get(PATRONLOGIX_ENGINE_TOTAL_PLAYERMOD);
                if (objInfo != null)
                {
                    PlayerMode = (int)playerId % objInfo.PATRONLOGIX_ENGINE_PLAYERMOD;
                }
                SessionInfo objSessionInfo = (SessionInfo)Session[USER_SESSION_DATA];
                long? sourcePropertyID = Session[DEFAULT_PROP] != null ? Convert.ToInt64(Session[DEFAULT_PROP]) : (long?)null;




                long selectedValue = 0;

                if (one.ShowReason)
                {
                    selectedValue = Convert.ToInt64(ddlReason.SelectedValue);
                }

                if (objOffer.USP_UC_PL_Offer_ReserveOffer(playerOfferId, hdnAction.Value == "Reserve", objSessionInfo.LoginName, sourcePropertyID, objSessionInfo.LoginName) > 0)
                {
                    _lnPropId = Convert.ToInt64(Session[DEFAULT_PROP]);
                    FormDAL.InsertOverridingLog(Request.UserHostAddress, TxtAuthComment.Text.ToString(), "", objSessionInfo.LoginName, hdnAction.Value == AppConstants.Reserve ? AppConstants.Reserve : ACTIVE, hdnAction.Value == AppConstants.Reserve ? ACTIVE : AppConstants.Reserve, playerId, _lnPropId, OverRideType.ReserveOffer, objSessionInfo.LoginName, playerOfferId, Convert.ToInt64(ddlReason.SelectedValue), 1);
                    lblPopupMessage.Text = string.Format("{0} {1} for {2}", hdnAction.Value, lblOfferName.Text.Trim(), lblPlayerName.Text);
                    ScriptManager.RegisterStartupScript(this.Page, GetType(), "AuthorizationPopup", "ShowOfferAction('" + header + "');", true);
                }
                else
                {
                    lblPopupMessage.Text = string.Format("Error {0} {1} from player {2}", hdnAction.Value, lblOfferName.Text.Trim(), lblPlayerName.Text);
                    ScriptManager.RegisterStartupScript(this.Page, GetType(), "AuthorizationPopup", "ShowOfferAction('" + header + "');", true);
                }
                TxtAuthComment.Text = string.Empty;
                BindGrid();
                upOfferAction.Update();
                upDashboardOffer.Update();
            }

        }


        #region Currency Logic 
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
        protected string GetFormatedBalance(string offerTypeName, decimal amount)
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
                if (ViewState[PROMO_CURRENCY_SYMBOL] == null)
                {
                    ViewState[PROMO_CURRENCY_SYMBOL] = currencySymbol;
                }
            }
            else
            {
                var config = (UC_X_Config)NonPromoOfferCurrencyConfig;
                var currencySymbol = GetNonPromoSymbol(config.ConfigValue1);
                var amountStr = GetDecimalFormat(2, amount);
                formattedAmount = string.Format("{0}{1}", currencySymbol?.ToString() ?? string.Empty, amountStr);

                if (ViewState[NON_PROMO_CURRENCY_SYMBOL] == null)
                {
                    ViewState[NON_PROMO_CURRENCY_SYMBOL] = currencySymbol;
                }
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

        #endregion


        /// <summary>
        /// Handles the Click event of the btnPopupOK control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnPopupOK_Click(object sender, EventArgs e)
        {
            try
            {
                if (one != null)
                {
                    if (one.RequirePassword && TxtAuthorisationPwd.Text == string.Empty)
                    {
                        lblError.Text = Localize("ENTER_PASSWORD");
                    }
                    else if (one.RequireReason && ddlReason.SelectedIndex == -1)
                    {
                        lblError.Text = Localize("SELECT_REASON");
                    }
                    else if (one.RequireComment && TxtAuthComment.Text == string.Empty)
                    {
                        lblError.Text = Localize("ENTER_COMMENT");
                    }

                    else //all values available..proceed with login
                    {
                        if (one.RequirePassword || (!one.RequirePassword && TxtAuthorisationPwd.Text != string.Empty))
                        {
                            GetUsers();
                        }
                        else
                        {
                            if (hdnAction.Value.Equals(AppConstants.Add, StringComparison.InvariantCultureIgnoreCase))
                            {
                                DoAdderOfferToPlayer();
                            }
                            else if (hdnAction.Value.Equals(AppConstants.Remove, StringComparison.InvariantCultureIgnoreCase))
                            {
                                DoRemoveOfferFromPlayer();
                            }
                            else if (hdnAction.Value.Equals(AppConstants.Reserve, StringComparison.InvariantCultureIgnoreCase) || hdnAction.Value.Equals(AppConstants.Unreserve, StringComparison.InvariantCultureIgnoreCase))
                            {
                                DoReserveOffer();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }



        /// <summary>
        /// Handles the Click event of the btnRedeemOffer control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnRedeemOffer_Click(object sender, EventArgs e)
        {
            PlayerRestriction playerRestriction = PlayerRestriction(playerId, PropertyId, Restrictions.RedeemOffer, objGroupPermissionInfo.DAPOVERRIDE);

            if (_Temp || playerRestriction.IsRestricted || _Deceased || _Merge || Archived)
            {
                ShowInactivePlayerModal(playerRestriction, _Merge, _Deceased || _Temp, Archived);
                return;
            }
            GridViewRow viewRow = grdPlayerOffers.SelectedRow;
            if (viewRow != null)
            {
                string _GroupList = string.Empty;
                if (Session[ADGROUPLIST] != null)
                {
                    _GroupList = Convert.ToString(Session[ADGROUPLIST]);
                }
                objGroupPermissionInfo = objGroupPermissionManager.GetFilteredGroupPermissions(_GroupList, Convert.ToBoolean(Session[GlobalConstants.IsRestrictedPermission]));
                if (objGroupPermissionInfo.REDEEMPLAYEROFFER)
                {
                    HiddenField lblPlayerOfferId = viewRow.FindControl("hdnPlayerOfferId") as HiddenField;
                    Label lblOfferStatus = viewRow.FindControl("lblStatus") as Label;
                    long playerOfferId = Convert.ToInt64(lblPlayerOfferId.Value);

                    //Getting offer detail by playerOfferId
                    DataSet dsOfferDetail = objOffer.GetOfferDetail(playerOfferId, 0, Session[ASSIGNED_PROPERTIES].ToString());
                    var dataRowOffer = dsOfferDetail.Tables[0].Rows[0];

                    var DATE_FORMAT = Globalize("OFFER_DATE_FORMAT_WITH_TIME");

                    var availableStartDate = Convert.ToDateTime(dataRowOffer[3].ToString()).ToString(DATE_FORMAT);

                    //Getting offer start date after parsing
                    DateTime offerStartDate = DateTime.ParseExact(availableStartDate, DATE_FORMAT, CultureInfo.InvariantCulture);

                    if (!string.IsNullOrEmpty(lblOfferStatus.Text) && (lblOfferStatus.Text.Equals(ACTIVE, StringComparison.InvariantCultureIgnoreCase) || lblOfferStatus.Text.Equals(RESERVED, StringComparison.InvariantCultureIgnoreCase)))
                    {
                        long defaultProperty = Convert.ToInt64(Session[DEFAULT_PROP]);
                        DateTime propertyNow = objOffer.usp_UC_X_Property_CurrentDatetime(defaultProperty);

                        // From Date time comparison to current date time
                        if (offerStartDate >= propertyNow)
                        {
                            string message = $"{Localize("REDEEM_OFFER_MSG")} {offerStartDate}";
                            string method = string.Format(GlobalConstants.INACTIVE_PLAYER_ERROR_MODAL, POPTITLE, message);
                            ScriptManager.RegisterStartupScript(Page, this.GetType(), GlobalResourceKeys.ALERT_KEY, method, true);

                        }
                        else
                        {
                            Session[PLAYEROFFERID] = playerOfferId;
                            string redeemOfferPopUp = "showModelPopup('Redeem Offer','RedeemOffer.aspx?Child=0','','','','320px')";
                            ScriptManager.RegisterStartupScript(Page, this.GetType(), CALLPOPUP, redeemOfferPopUp, true);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Handles the Click event of the btnReserveOffer control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnReserveOffer_Click(object sender, EventArgs e)
        {
            PlayerRestriction playerRestriction = PlayerRestriction(playerId, PropertyId, Restrictions.ReserveOffer, objGroupPermissionInfo.DAPOVERRIDE);
            if (playerRestriction.IsRestricted || _Temp || _Deceased || _Merge || Archived)
            {
                ShowInactivePlayerModal(playerRestriction, _Merge, _Deceased || _Temp, Archived);
                return;
            }

            GridViewRow viewRow = grdPlayerOffers.SelectedRow;
            if (viewRow != null)
            {

                one = dal.GetUC_X_OverrideTypeList((long)OverRideType.ReserveOffer)[0];
                hdnAction.Value = btnReserveOffer.Text == Localize("RESERVE_OFFER") ? Localize("RESERVE") : Localize("UNRESERVE");

                if (one.ShowPassword || one.ShowComment || one.ShowReason)
                {
                    ValidatePasswordPanel.Visible = one.ShowPassword;
                    ValidateReasonPanel.Visible = one.ShowReason;
                    ValidateCommentPanel.Visible = one.ShowComment;
                    PasswordRequired.Visible = one.RequirePassword;
                    ReasonRequired.Visible = one.RequireReason;
                    CommentRequired.Visible = one.RequireComment;

                    TxtAuthComment.Text = String.Empty;
                    TxtAuthorisationPwd.Text = String.Empty;
                    ScriptManager.RegisterStartupScript(this.Page, GetType(), "AuthorizationPopup", "ShowOfferAction('" + Globalize(GlobalResourceKeys.AUTHORIZATION_KEY) + "');", true);
                    upOfferAction.Update();
                    pnlPopupMessage.Visible = false;
                    pnlPopupValidation.Visible = true;
                }
                else
                {
                    DoReserveOffer();
                }
            }

        }

        protected void grdPlayerOffers_PageIndexChanged(object sender, EventArgs e)
        {
            grdPlayerOffers.SelectedIndex = -1;
            BindGrid();
        }

        protected void grdPlayerOffers_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            grdPlayerOffers.PageIndex = e.NewPageIndex;
        }

        protected void grdPlayerOffers_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Attributes["onclick"] = Page.ClientScript.GetPostBackClientHyperlink(grdPlayerOffers, "Select$" + e.Row.RowIndex);
                var id = (e.Row.FindControl("lblPlayerOfferId") as Label).ToolTip;
                var childGrid = (GridView)(e.Row.FindControl("grdOfferTransactions"));
                var lnkExpandControl = (LinkButton)(e.Row.FindControl("lnkExpandCllpse"));
                Int64.TryParse(id, out long playerid);
                BindInnerGrid(childGrid, playerid);
                if (childGrid.Rows.Count == 0)
                {
                    lnkExpandControl.Visible = false;
                }
            }
        }

        protected void grdNewOffers_PageIndexChanged(object sender, EventArgs e)
        {
            grdNewOffers.SelectedIndex = -1;
            int topRecords;
            topRecords = GetTopRecordCount();
            BindNotAssignedByTopRecord(top: topRecords, isPageChanged: true);
        }

        protected void grdNewOffers_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            grdNewOffers.PageIndex = e.NewPageIndex;
        }

        protected void grdNewOffers_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Attributes["onclick"] = Page.ClientScript.GetPostBackClientHyperlink(grdNewOffers, "Select$" + e.Row.RowIndex);
            }
        }


        protected void grdPlayerOffers_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                long OfferId = Convert.ToInt64(e.CommandArgument);
                if (e.CommandName == "RCommand")
                {
                    ShowRestrictedPopup(OfferId);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        protected void grdNewOffers_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                long OfferId = Convert.ToInt64(e.CommandArgument);
                if (e.CommandName == "RCommand")
                {
                    ShowRestrictedPopup(OfferId);
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private void ShowRestrictedPopup(long OfferId)
        {
            DataSet dsOfferDetail = objOffer.GetOfferExculsion(Convert.ToInt64(OfferId));
            lblDetail.Text = "";
            lblDescription.Text = string.Empty;
            if (dsOfferDetail != null && dsOfferDetail.Tables[0].Rows.Count > AppConstants.min_count)
            {
                foreach (DataRow row in dsOfferDetail.Tables[0].Rows)
                {
                    lblDetail.Text += string.Format("{0}<br />", row[0]);//string.Format("{1} {0}<br />", row[0], row[1]);
                    lblDescription.Text += string.Format("{0}<br/>", (row["description"] == null) ? string.Empty : row["description"].ToString());
                }
            }

            // Bind Offer Popup 
            string header = Localize("OFFER_RESTRICTION");
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "OfferRestrictionPopup", "ShowOfferRestrition('" + header + "');", true);
            upOfferRestrition.Update();
        }

        protected void grdPlayerOffers_SelectedIndexChanged(object sender, EventArgs e)
        {
            foreach (GridViewRow row in grdPlayerOffers.Rows)
            {
                if (row.RowIndex == grdPlayerOffers.SelectedIndex)
                {
                    row.BackColor = ColorTranslator.FromHtml("#A1DCF2");
                    row.ToolTip = string.Empty;
                }
                else
                {
                    row.BackColor = ColorTranslator.FromHtml("#ffffff");
                }
            }
            ControlVisibiltyOnSelectedIndexChange();
        }

        // Bootom Button control visibilty
        private void ControlVisibiltyOnSelectedIndexChange()
        {
            GridViewRow viewRow = grdPlayerOffers.SelectedRow;
            if (viewRow != null)
            {
                Label IsActive = viewRow.FindControl("lblStatus") as Label;
                HiddenField IsRedeemable = viewRow.FindControl("hdnWebAppRedeemable") as HiddenField;
                HiddenField IsReservable = viewRow.FindControl("hdnIsReservable") as HiddenField;
                HiddenField IsBlackOut = viewRow.FindControl("hdnIsBlackOut") as HiddenField;
                Label lblOfferType = viewRow.FindControl("lblOfferTypeName") as Label;
                bool isPrivate = false;
                Label lblPrivate = viewRow.FindControl("lblPrivate") as Label;
                isPrivate = lblPrivate.ToolTip == GlobalConstants.Yes ? true : false;

                //For Redeem button
                if (isPrivate)
                {
                    EnableDisableRedeemButtonByPermission(IsActive.Text, IsRedeemable.Value, IsBlackOut.Value, objGroupPermissionInfo.REDEEMPLAYERPRIVATEOFFER);
                }
                else
                {
                    EnableDisableRedeemButtonByPermission(IsActive.Text, IsRedeemable.Value, IsBlackOut.Value, objGroupPermissionInfo.REDEEMPLAYEROFFER);
                }

                //For Reserve button
                if (isPrivate)
                {
                    EnableDisableReserveButtonByPermission(IsActive.Text, IsReservable.Value, IsBlackOut.Value, objGroupPermissionInfo.RESERVEPLAYERPRIVATEOFFER);
                }
                else
                {
                    EnableDisableReserveButtonByPermission(IsActive.Text, IsReservable.Value, IsBlackOut.Value, objGroupPermissionInfo.RESERVEPLAYEROFFER);
                }

                if (isPrivate)
                    btnRemovePlayerOffer.Enabled = objGroupPermissionInfo.DELETEPLAYERPRIVATEOFFER;
                else
                    btnRemovePlayerOffer.Enabled = objGroupPermissionInfo.DELETEPLAYEROFFER;

                if (btnReserveOffer.Enabled)
                {
                    btnReserveOffer.Enabled = Archived ? false : true;
                }
                btnViewPlayerOffer.Enabled = true;
                if (IsActive.Text.ToUpper() == "REDEEMED")
                {
                    btnRemovePlayerOffer.Enabled = false;
                }
            }
            else
            {
                btnRemovePlayerOffer.Enabled = false;
                btnReserveOffer.Enabled = false;
                btnRedeemOffer.Enabled = false;
                btnViewPlayerOffer.Enabled = false;
                btnViewPlayerOffer.Enabled = false;
            }
        }

        private void EnableDisableReserveButtonByPermission(string IsActive, string IsReservable, string IsBlackOut, bool isPermissionExist)
        {
            if (IsBlackOut.IsIn(AppConstants.Zero, AppConstants.Two) && IsReservable.ToUpper() == AppConstants.True_Upr && IsActive.ToUpper() == AppConstants.Active_Upr && isPermissionExist)
            {
                btnReserveOffer.Enabled = true;
                btnReserveOffer.RemoveCssClass(AppConstants.Inactive_CommandButton);
                btnReserveOffer.AddCssClass(AppConstants.Active_CommandButton);
                btnReserveOffer.Text = AppConstants.Reserve_Offer;
            }
            else if (IsBlackOut.IsIn(AppConstants.Zero, AppConstants.Two) && IsReservable.ToUpper() == AppConstants.True_Upr && IsActive.ToUpper() == AppConstants.Reserve_Upr && isPermissionExist)
            {
                btnReserveOffer.Enabled = true;
                btnReserveOffer.Text = AppConstants.Unreserve_Offer;
            }
            else
            {
                btnReserveOffer.Enabled = false;
                btnReserveOffer.Text = AppConstants.Reserve_Offer;
            }
        }

        private void EnableDisableRedeemButtonByPermission(string isActive, string isRedeemable, string isBlackOut, bool isPermissionExist)
        {
            if (isBlackOut.IsIn(AppConstants.Zero, AppConstants.Two) && isRedeemable.ToUpper() == AppConstants.True_Upr && isActive.ToUpper().IsIn(AppConstants.Active_Upr, AppConstants.Reserve_Upr) && isPermissionExist && !_Temp)
            {
                btnRedeemOffer.Enabled = true;
            }
            else
            {
                btnRedeemOffer.Enabled = false;
            }
        }

        protected void chk_CheckedChanged(object sender, EventArgs e)
        {
            BindGrid();
        }

        protected void grdNewOffers_SelectedIndexChanged(object sender, EventArgs e)
        {
            foreach (GridViewRow row in grdNewOffers.Rows)
            {
                if (row.RowIndex == grdNewOffers.SelectedIndex)
                {
                    row.BackColor = ColorTranslator.FromHtml("#A1DCF2");
                    row.ToolTip = string.Empty;
                }
                else
                {
                    row.BackColor = ColorTranslator.FromHtml("#ffffff");
                }
            }
            CtrlVisibiltyForNewOffers();
        }

        private void CtrlVisibiltyForNewOffers()
        {
            GridViewRow viewRow = grdNewOffers.SelectedRow;
            if (viewRow != null)
            {
                HiddenField lblPrivate = viewRow.FindControl("hdnIsPrivate") as HiddenField;
                bool.TryParse(lblPrivate.Value, out bool isPrivate);

                if (isPrivate)
                    btnAddToOffer.Enabled = objGroupPermissionInfo.VIEWASSIGNPLAYERPRIVATEOFFER;
                else
                    btnAddToOffer.Enabled = objGroupPermissionInfo.ADDPLAYERTOOFFER;

            }
        }

        protected void lnkExpandCllpse_Click(object sender, EventArgs e)
        {
            string id = ((sender as LinkButton).CommandArgument).ToString();
            string IsCollpase = "true";

            if (OffersDetailsKeyValues == null)
            {
                OffersDetailsKeyValues = new Dictionary<long, string>();
            }
            if (OffersDetailsKeyValues.TryGetValue(Convert.ToInt64(id), out _))
            {
                IsCollpase = "false";
                OffersDetailsKeyValues.Remove(Convert.ToInt64(id));
            }
            else
            {
                OffersDetailsKeyValues.Add(Convert.ToInt64(id), "true");
            }
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "ToggleGridPanel", "ToggleGridPanel('" + id + "','" + IsCollpase + "');", true);
        }

        /// <summary>
        /// Handles the OnClick event of the btnScanBarcode control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnScanBarcode_OnClick(object sender, EventArgs e)
        {
            string header = string.Empty;
            PlayerRestriction playerRestriction = PlayerRestriction(playerId, PropertyId, Restrictions.IssueOffer, objGroupPermissionInfo.DAPOVERRIDE);
            if (_Temp || playerRestriction.IsRestricted || _Deceased || _Merge || Archived)
            {
                ShowInactivePlayerModal(playerRestriction, _Merge, _Deceased || _Temp, Archived);
                return;
            }
            txtBarcode.Focus();
            txtBarcode.Text = String.Empty;
            lblBarcodeMessage.Text = String.Empty;
            lblmsg.Text = String.Empty;
            header = Localize("SCAN_BARCODE");
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "ScanBarcodePopup", "ShowScanBarcode('" + header + "');", true);
            upScanBarCode.Update();

        }

        /// <summary>
        /// Handles the OnClick event of the btnBarcodeOk control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnBarcodeOk_OnClick(object sender, EventArgs e)
        {
            try
            {
                lblBarcodeMessage.Text = String.Empty;
                lblmsg.Text = String.Empty;
                string propertyIDs = String.Empty;
                DataSet _ds = null;
                SessionInfo objSessionInfo = new SessionInfo();
                objSessionInfo = (SessionInfo)Session[USER_SESSION_DATA];
                if (Session[DEFAULT_PROP] != null)
                    _lnPropId = Convert.ToInt64(Session[DEFAULT_PROP]);
                if (Session[ASSIGNED_PROPERTIES] != null)
                    propertyIDs = Session[ASSIGNED_PROPERTIES].ToString();
                string UpdatedBy = Convert.ToString(objSessionInfo.LoginName);
                if (txtBarcode.Text.Trim() == string.Empty)
                {
                    lblBarcodeMessage.ForeColor = Color.Red;
                    lblBarcodeMessage.Text = Localize("ENTER_BARCODE");
                    return;
                }
                else
                {
                    _ds = objOffer.AssignedOfferByBarcode(txtBarcode.Text.Trim(), Convert.ToInt64(Session["PlayerId"]), UpdatedBy, _lnPropId, propertyIDs, objGroupPermissionInfo.VIEWASSIGNPLAYERPRIVATEOFFER);
                }
                if (Convert.ToString(_ds.Tables[0].Rows[0][RESPONSE_MESSAGE]) == ASSIGNED)
                {
                    OfferRedeem(_ds);
                }
                else if (Convert.ToString(_ds.Tables[0].Rows[0][RESPONSE_MESSAGE]) == "")
                {
                    OfferRedeem(_ds);
                }
                else
                {
                    lblBarcodeMessage.ForeColor = Color.Red;
                    lblBarcodeMessage.Text = Convert.ToString(_ds.Tables[0].Rows[0][RESPONSE_MESSAGE]);
                    return;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }

        }

        /// <summary>
        /// Offers the redeem.
        /// </summary>
        /// <param name="_ds">The ds.</param>
        public void OfferRedeem(DataSet _ds)
        {
            long _lnPropId = 0;
            _lnPropId = Convert.ToInt64(Session[DEFAULT_PROP]);
            SessionInfo objSessionInfo = new SessionInfo();
            objSessionInfo = (SessionInfo)Session[USER_SESSION_DATA];
            string UpdatedBy = Convert.ToString(objSessionInfo.LoginName);

            if (Convert.ToBoolean(_ds.Tables[0].Rows[0][AUTOREDEEM]) == true)
            {
                if (Convert.ToDateTime(_ds.Tables[0].Rows[0][AVAILABLESTARTDATE]) > DateTime.Now)
                {
                    lblBarcodeMessage.ForeColor = Color.ForestGreen;
                    if (Convert.ToString(_ds.Tables[0].Rows[0][RESPONSE_MESSAGE]) == ASSIGNED)
                        lblBarcodeMessage.Text =
                        String.Format(OFFER_SUCCESSFULLY_ASSIGNED,
                            Convert.ToString(_ds.Tables[0].Rows[0][OFFERNAME]),
                            Convert.ToString(_ds.Tables[0].Rows[0][PLAYERNAME]),
                            Convert.ToString(_ds.Tables[0].Rows[0][UNIVERSALPLAYERID]));
                    lblmsg.Text = String.Format(OFFER_CANNOT_BE_REDEEMED_BEFORE,
                        Convert.ToString(_ds.Tables[0].Rows[0][AVAILABLESTARTDATE]));
                    BindGrid();
                }
                else
                {
                    if (Convert.ToBoolean(_ds.Tables[0].Rows[0][PARTIAL_REDEEM]) == true)
                    {
                        //wdwScanBarcode.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
                        Session[PLAYEROFFERID] = Convert.ToString(_ds.Tables[0].Rows[0][PLAYER_OFFERID]);
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), CALLPOPUP, CALLPOPUP_FUNC, true);
                    }
                    else
                    {
                        long? sourcePropertyID = Session[DEFAULT_PROP] != null ? Convert.ToInt64(Session[DEFAULT_PROP]) : (long?)null;
                        string userId = objSessionInfo.LoginName;
                        string authorizerID = objSessionInfo.LoginName;
                        long result = objOffer.usp_UC_PL_OfferRedeem_Redeem(Convert.ToInt64(_ds.Tables[0].Rows[0][PLAYER_OFFERID]), Convert.ToDecimal(_ds.Tables[0].Rows[0][OFFERVALUE]), null, UpdatedBy, _lnPropId, sourcePropertyID, userId, authorizerID, objGroupPermissionInfo.DAPPROPOVERRIDE);
                        if (result > 0)
                        {
                            lblBarcodeMessage.ForeColor = Color.ForestGreen;
                            lblBarcodeMessage.Text =
                                String.Format(PLAYER_SUCCESSFULLY_REDEEMED,
                                    Convert.ToString(_ds.Tables[0].Rows[0][PLAYERNAME]),
                                    Convert.ToString(_ds.Tables[0].Rows[0][UNIVERSALPLAYERID]),
                                    Convert.ToString(_ds.Tables[0].Rows[0][OFFERNAME]),
                                    Convert.ToString(_ds.Tables[0].Rows[0][OFFERVALUE]));
                            BindGrid();

                        }
                        else if (result == -1)
                        {
                            lblBarcodeMessage.ForeColor = Color.Red;
                            lblBarcodeMessage.Text = FUNCTION_NOT_ALLOWED;
                        }
                        else
                        {
                            lblBarcodeMessage.ForeColor = Color.Red;
                            lblBarcodeMessage.Text = PROCESS_DID_NOT_COMPLETE;
                        }
                        txtBarcode.Text = string.Empty;
                        txtBarcode.Focus();
                    }
                }
            }
            else
            {
                lblBarcodeMessage.ForeColor = Color.ForestGreen;
                lblBarcodeMessage.Text =
                String.Format(OFFER_SUCCESSFULLY_ASSIGNED,
                    Convert.ToString(_ds.Tables[0].Rows[0][OFFERNAME]),
                    Convert.ToString(_ds.Tables[0].Rows[0][PLAYERNAME]),
                    Convert.ToString(_ds.Tables[0].Rows[0][UNIVERSALPLAYERID]));
                BindGrid();
            }
        }

        protected void grdOfferTransactions_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow && Regex.IsMatch((e.Row.FindControl("lblRedemptionAmount") as Label).ToolTip, INSIDE_PARENTHESIS_REGEX))
            {
                e.Row.Cells[1].ForeColor = Color.Red;
                //e.Row.Cells[8].ForeColor = Color.Red;
            }

        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindNotAssignedByTopRecord(DEFAULTTOPRECORDS, false);
        }
        private void SetButtonLocalizedText(Button inputButton)
        {
            inputButton.ToolTip = inputButton.Text;
            if (inputButton.Text.Length > 20)
                inputButton.Text = inputButton.Text.Substring(0, 20) + "...";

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


        /// <summary>
        /// Method to convert server time to local time
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        private string ConvertToLocalDateTime(object obj)
        {
            var convertedDate = string.Empty;
            if (obj != DBNull.Value && Convert.ToDateTime(obj.ToString()) != DateTime.MinValue)
            {
                if (Session["TimeZone"] != null)
                {
                    var castTime = DateTimeOffset.Parse(obj.ToString());
                    TimeZoneInfo localZone = TimeZoneInfo.FindSystemTimeZoneById(Session["TimeZone"].ToString());
                    DateTime localFrozenTime = TimeZoneInfo.ConvertTimeFromUtc(castTime.UtcDateTime, localZone);
                    convertedDate = localFrozenTime.ToString();
                }
                else
                {
                    convertedDate = obj.ToString();
                }
            }
            return convertedDate;
        }
        private void BindProperties(ListBox listBox)
        {
            listBox.Items.Clear();
            try
            {
                ConfigurationPropertyManager objConfigurationPropertyManager = new ConfigurationPropertyManager();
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

        private void ClearOfferFiler()
        {
            txtOfferName.Text = validFromDate.Text = validToDate.Text = lblErrorString.Text = string.Empty;
            lstProperty.Items.Clear();
        }

        private void BindNotAssignedByTopRecord(int top, bool isPageChanged, int skip = 0)
        {
            var allListItems = lstProperty.Items.Cast<ListItem>();
            var selectedProperty = allListItems.Where(item => item.Selected).Select(y => Convert.ToInt64(y.Value)).ToList();

            string propIds = selectedProperty.Count > 0 ? string.Join(",", selectedProperty) : string.Join(",", allListItems.Select(y => Convert.ToInt64(y.Value)).ToList());

            DateTime? validFrom = null, validTo = null;
            var DATE_FORMAT = Globalize("OFFER_DATE_FORMAT_CS");
            lblErrorString.Text = string.Empty;

            if (!string.IsNullOrEmpty(validFromDate.Text))
            {
                if (!DateTime.TryParseExact(validFromDate.Text, DATE_FORMAT, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime validFromDt))
                {
                    grdNewOffers.DataSource = null;
                    grdNewOffers.DataBind();
                    lblErrorString.Text = string.Format(Localize("VALIDFROM_ERROR_MESSAGE"), DATE_FORMAT);
                    return;
                }
                validFrom = validFromDt;
            }

            if (!string.IsNullOrEmpty(validToDate.Text))
            {
                if (!DateTime.TryParseExact(validToDate.Text, DATE_FORMAT, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime validToDt))
                {
                    grdNewOffers.DataSource = null;
                    grdNewOffers.DataBind();
                    lblErrorString.Text = string.Format(Localize("VALIDTO_ERROR_MESSAGE"), DATE_FORMAT);
                    return;
                }
                validTo = validToDt;
            }
            if (!string.IsNullOrEmpty(validFromDate.Text) && !string.IsNullOrEmpty(validToDate.Text))
            {
                DateTime.TryParseExact(validFromDate.Text, DATE_FORMAT, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime startDate);
                DateTime.TryParseExact(validToDate.Text, DATE_FORMAT, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime endDate);
                if (startDate > endDate)
                {
                    grdNewOffers.DataSource = null;
                    grdNewOffers.DataBind();
                    lblErrorString.Text = Localize("MSG_SEARCH_INVALID_DATE");
                    return;
                }
            }

            pnlOffer.Visible = true;
            pnlPlayerOffer.Visible = false;
            BindNotAssignedOffer(offerName: txtOfferName.Text, validFrom: validFrom, validTo: validTo, propertyIds: propIds, isPageChanged: isPageChanged, top: top, skip: skip);
        }
        private int GetTopRecordCount()
        {
            int topRecords;
            int pageIndex = grdNewOffers.PageIndex + 1;

            int pageCount = grdNewOffers.PagerSettings.PageButtonCount;
            int pageSize = grdNewOffers.PageSize;

            if (pageIndex % pageCount == 0)
            {
                topRecords = pageIndex * pageSize + 1;
            }
            else if ((pageIndex - pageIndex % pageCount) <= 0)
            {
                topRecords = pageCount * pageSize + 1;
            }
            else
            {
                topRecords = ((pageIndex - pageIndex % pageCount) + pageCount) * pageSize + 1;
            }

            return topRecords;
        }

    }
}

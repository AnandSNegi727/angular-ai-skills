using Ati.Buckets.Models.BO;
using Ati.Buckets.Models.BO.BucketStore;
using Ati.Buckets.Models.Enums;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Common.Business.Manager.Class;
using ATI.Loyalty.Common.Business.Manager.Interface;
using ATI.Loyalty.Common.Data;
using ATI.Loyalty.Common.Data.BucketsApiHelper;
using ATI.Loyalty.Common.Data.Interface;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.BucketApiEnums;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Enum;
using ATI.Loyalty.Common.Shared.Utilities;
using BUSINESS.DAL;
using BUSINESS.Manager;
using ClosedXML.Excel;
using Entity;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.Rewards.Data;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.BUSINESS;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utils;
using Infragistics.Web.UI.GridControls;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using EbBucketInfo = Ati.Buckets.Models.BO.BucketStore.BucketInfo;
using EbBucketViewInfo = Ati.Buckets.Models.BO.BucketView.BucketViewInfo;

namespace ATI.Loyalty.WebApp
{
    public partial class DashBoardBucketAwards : BasePage
    {
        DashBoardBucketAwardManager objBucketAward = new DashBoardBucketAwardManager();
        /// <summary>
        /// The player identifier
        /// </summary>
        long playerId = 0;
        /// <summary>
        /// The session identifier
        /// </summary>
        long SessionId = 0;
        /// <summary>
        /// The bucket award status
        /// </summary>
        private StringBuilder BucketAwardStatus = new StringBuilder();

        GroupPermissionManager objGroupPermissionManager = new GroupPermissionManager();
        /// <summary>
        /// The object group permission information
        /// </summary>
        GroupPermissionInfo objGroupPermissionInfo = new GroupPermissionInfo();
        private SessionInfo _objSessionInfo = new SessionInfo();
        /// <summary>
        /// The object group permission
        /// </summary>
        GroupPermissionInfo _objGroupPermission;
        //protected DataRow PlayerBucketAward;
        /// <summary>
        /// The bucket award
        /// </summary>
        protected DataRow BucketAward;

        IExclusionManager _exclusionManager;

        /// <summary>
        /// The dal
        /// </summary>
        OverrideDAL dal = new OverrideDAL();
        /// <summary>
        /// The one
        /// </summary>
        UC_X_OverrideType one; // = new UC_X_OverrideType();

        long _propertyId = 0;
        #region Property
        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="DashBoardBucketAwards" /> is deceased.
        /// </summary>
        /// <value>
        ///   <c>true</c> if deceased; otherwise, <c>false</c>.
        /// </value>
        private bool Deceased
        {
            get
            {
                if (Session[GlobalConstants.DECEASED] != null)
                {
                    return (bool)Session[GlobalConstants.DECEASED];
                }
                else
                {
                    playerId = Convert.ToInt64(Session["PlayerId"].ToString());
                    PlayerManager objPlayerManager = new PlayerManager();
                    Deceased = objPlayerManager.PlayerDeceased(playerId);
                    return Deceased;
                }
            }
            set
            {
                Session[GlobalConstants.DECEASED] = value;
            }
        }
        /// <summary>
        /// Gets or sets a value indicating whether [temporary player].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [temporary player]; otherwise, <c>false</c>.
        /// </value>
        private bool TempPlayer
        {
            get
            {
                if (Session[IS_TEMP_PLAYER] != null)
                {
                    return (bool)Session[IS_TEMP_PLAYER];
                }
                else
                {
                    playerId = Convert.ToInt64(Session["PlayerId"].ToString());
                    PlayerManager objPlayerManager = new PlayerManager();
                    TempPlayer = objPlayerManager.IsTempPlayer(playerId);
                    return TempPlayer;
                }
            }
            set
            {
                Session[IS_TEMP_PLAYER] = value;
            }
        }
        /// <summary>
        /// Gets or sets a value indicating whether this instance is merge victim.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is merge victim; otherwise, <c>false</c>.
        /// </value>
        private bool IsMergeVictim
        {
            get
            {
                if (Session[IS_MERGE_VICTIM] != null)
                {
                    return (bool)Session[IS_MERGE_VICTIM];
                }
                else
                {
                    playerId = Convert.ToInt64(Session["PlayerId"].ToString());

                    MergeAccountInquiryManager objMergeInquiryMgr = new MergeAccountInquiryManager();
                    bool result = IsMergeVictim = objMergeInquiryMgr.IsPlayerMergeVictim(playerId);
                    return result;
                }
            }
            set
            {
                Session["IsMergeVictim"] = value;
            }
        }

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
        /// Gets the session user identifier.
        /// </summary>
        /// <value>
        /// The session user identifier.
        /// </value>
        private long SessionUserId
        {
            get
            {
                return Convert.ToInt64(Session["LoginUserId"]);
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
                return (ViewState["BucketsViews"] != null)
                    ? (List<EbBucketViewInfo>)ViewState["BucketsViews"]
                    : null;
            }
            set
            {
                ViewState["BucketsViews"] = value;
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

        private List<BucketAward> BucketAwardsStore
        {
            get => (ViewState["BucketAwardsStore"] != null) ? (List<BucketAward>)ViewState["BucketAwardsStore"] : new List<BucketAward>();
            set => ViewState["BucketAwardsStore"] = value;
        }

        private List<BucketAward> PlayerAwardsStore
        {
            get => (ViewState["PlayerAwardsStore"] != null) ? (List<BucketAward>)ViewState["PlayerAwardsStore"] : new List<BucketAward>();
            set => ViewState["PlayerAwardsStore"] = value;
        }

        private List<ATI.Loyalty.Common.Shared.Property> Properties
        {
            get => new PropertyManager().GetAllProperties(true).OrderBy(x => x.PropertyName).ToList();
        }

        private string NotAssignedStatus
        {
            get => (ViewState["Status"] != null) ? ViewState["Status"].ToString() :
                    string.Empty;
            set => ViewState["Status"] = value;
        }

        private List<int> PropertyList
        {
            get => (ViewState["PropertyListData"] != null) ? (List<int>)ViewState["PropertyListData"] :
                 new List<int>();
            set => ViewState["PropertyListData"] = value;
        }

        private List<short> BucketList
        {
            get => (ViewState["BucketListData"] != null) ? (List<short>)ViewState["BucketListData"] :
                  new List<short>();
            set => ViewState["BucketListData"] = value;
        }

        private string NotAssignedBucketAward
        {
            get => (ViewState["NotAssignedBucketAwardName"] != null) ? ViewState["NotAssignedBucketAwardName"].ToString() :
                  string.Empty;
            set => ViewState["NotAssignedBucketAwardName"] = value;
        }

        #endregion

        #region Constants
        private const string DEFAULT_PROP = "DefaultProp";
        public const string INSIDE_PARENTHESIS_REGEX = @"\(([^)]+)\)";
        private const string PROPERTYTEXTFIELD = "PropertyName";
        private const string PROPERTYVALUEFIELD = "PropertyID";
        private const string BUCKETTEXTFIELD = "DisplayName";
        private const string BUCKETVALUEFIELD = "Id";
        private const int PageCount = 10;
        private const int PageSize = 10;
        private const string ADD = "Add";
        private const string IS_MERGE_VICTIM = "IsMergeVictim";
        private const string IS_TEMP_PLAYER = "IsTempPlayer";
        private const string INFORMATION = "INFORMATION";
        #endregion

        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session[GlobalConstants.GROUP_PERMISSION] != null)
            {
                _objGroupPermission = (GroupPermissionInfo)Session[GlobalConstants.GROUP_PERMISSION];
            }
            if (Session[DEFAULT_PROP] != null)
            {
                _propertyId = Convert.ToInt64(Session[DEFAULT_PROP]);
            }
            string _groupList = string.Empty;
            if (Session["ADGroupList"] != null)
            {
                _groupList = Convert.ToString(Session["ADGroupList"]);
            }
            objGroupPermissionInfo = objGroupPermissionManager.GetFilteredGroupPermissions(_groupList, Convert.ToBoolean(Session[GlobalConstants.IsRestrictedPermission]));

            if (Session[GlobalConstants.PLAYERID] != null)
            {
                playerId = Convert.ToInt64(Session[GlobalConstants.PLAYERID].ToString());

                PlayerManager objPM = new PlayerManager();
                Deceased = objPM.PlayerDeceased(playerId);
                TempPlayer = objPM.IsTempPlayer(playerId);

                btnAddBucketAward.Attributes.Add("onclick", " this.disabled = true; " + ClientScript.GetPostBackEventReference(btnAddBucketAward, null) + ";");

                if (this.ValidatePageOnInitialization("VIEWAWARDSTAB", "BUCKET AWARDS", ref _objSessionInfo, ref objGroupPermissionInfo, CommonPopup))
                {
                    if (!Page.IsPostBack)
                    {
                        hidDateFormat.Value = HttpContext.Current.Request.UserLanguages[0];
                        PrivateBucketAwardControlPermission();
                        //BindBucketAward();

                        pnlBucketAward.Visible = false;

                        if (BucketInfoCollection == null)
                        {
                            BucketInfoCollection = BucketApiHandler.ApiAccess.GetAllExtendedBuckets();
                        }
                        if (BucketViewCollection == null)
                        {
                            BucketViewCollection = GetAllBucketViews();
                        }

                        txtFilter.Text = string.Empty;
                        BindMasterData(lstProperty, PROPERTYTEXTFIELD, PROPERTYVALUEFIELD, Properties);
                        BindMasterData(lstBuckets, BUCKETTEXTFIELD, BUCKETVALUEFIELD, BucketViewCollection);
                        if (objGroupPermissionInfo.VIEWAWARDSTAB)
                        {
                            DisplayPlayerInfo();
                            BindGrid(playerId);
                            pnlPlayerBucketAward.Visible = true;

                        }
                    }
                    else
                    {
                        if (hdnAction.Value == ADD)
                        {
                            one = dal.GetUC_X_OverrideTypeList((long)OverRideType.AddOffer)[0];
                        }
                    }

                }
                if (btnShowAwardType.Enabled)
                {
                    btnShowAwardType.Enabled = !Archived;
                }
                if (btnVoidAward.Enabled)
                {
                    btnVoidAward.Enabled = !Archived;
                }
            }
            else
            {
                Response.Redirect("Home.aspx", true);
            }
            this.btnExportPlayerBucketAward.Enabled = _objGroupPermission.BUCKETAWARDSTABDISPLAYEXPORT;
            this.btnExportBucketAward.Enabled = _objGroupPermission.BUCKETAWARDSTABDISPLAYEXPORT;

            FillDetail();
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "StopParent", "StopParent();", true);

        }
        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }
        private void PrivateBucketAwardControlPermission()
        {
            dvPrivateFilter.Visible = dvFilterLabel.Visible = objGroupPermissionInfo.VIEWASSIGNPRIVATEAWARD;
            wdgBucketAward.Columns[7].Visible = objGroupPermissionInfo.VIEWASSIGNPRIVATEAWARD;
        }
        /// <summary>
        /// Handles the Unload event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Page_Unload(object sender, EventArgs e)
        {
            Session[GlobalConstants.DAP] = null;
            Session[GlobalConstants.DECEASED] = null;
            Session[IS_MERGE_VICTIM] = null;
            Session[IS_TEMP_PLAYER] = null;
        }
        /// <summary>
        /// Displays the player information.
        /// </summary>
        private void DisplayPlayerInfo()
        {
            string str_UniversalPlayerID = Convert.ToString(Session[GlobalConstants.UniversalPlayerId_Str]);
            lblUniversalPlayerID.Text = str_UniversalPlayerID;
            List<PlayerInfo> lstPlayerInfo = PlayerDAL.getPlayerInfo(str_UniversalPlayerID.Trim());
            if (lstPlayerInfo.Count > 0)
            {
                lblPlayerName.Text = Convert.ToString(lstPlayerInfo[0].MIDDLENAME);
            }
            else
            {
                lblPlayerName.Text = "";
            }
        }

        #region BindGrid

        /// <summary>
        /// Fills the detail.
        /// </summary>
        private void FillDetail()
        {
            DataTable dt = objBucketAward.EmptyTable();
            BucketAward = dt.Rows[0];
        }

        /// <summary>
        /// Binds the grid.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        private void BindGrid(long playerId, int skip = 0, int top = 1000, bool isPageChanged = false)
        {
            try
            {
                if (BucketViewCollection == null)
                {
                    BucketViewCollection = GetAllBucketViews();
                }
                List<BucketAward> playerBucketAwards = new List<BucketAward>();

                List<short> bucketViewIds = GetBucketviewIds(lstBuckets.Items);
                List<int> propertyIds = GetPropertyIds(lstProperty.Items);

                skip = isPageChanged ? PlayerAwardsStore.Count : skip;

                var playerBucketAwardsList = objBucketAward.GetBucketAward(playerId, ConcatenateCheckBoxItems(), false, skip, top, bucketViewIds, propertyIds, txtFilter.Text);

                if (isPageChanged && playerBucketAwardsList != null && playerBucketAwardsList.Any())
                {
                    playerBucketAwardsList.ForEach(x => { x.UniversalPlayerID = lblUniversalPlayerID.Text; x.PlayerName = lblPlayerName.Text; });
                    PlayerAwardsStore.AddRange(new List<BucketAward>(playerBucketAwardsList.OrderBy(x => x.EndDate)));
                }
                else if (playerBucketAwardsList != null && playerBucketAwardsList.Any())
                {
                    playerBucketAwardsList.ForEach(x => { x.UniversalPlayerID = lblUniversalPlayerID.Text; x.PlayerName = lblPlayerName.Text; });
                    PlayerAwardsStore = new List<BucketAward>(playerBucketAwardsList.OrderBy(x => x.EndDate));
                }
                else if (!isPageChanged && (playerBucketAwardsList == null || !playerBucketAwardsList.Any()))
                {
                    PlayerAwardsStore = new List<BucketAward>();
                }

                playerBucketAwards = PlayerAwardsStore;

                if (playerBucketAwards != null && playerBucketAwards.Count > 0)
                {
                    wdgPlayerBucketAward.DataSource = GetUpdatedBalance(playerBucketAwards);
                }
                else
                {
                    wdgPlayerBucketAward.DataSource = new List<BucketAwardViewBalances>();
                }
                wdgPlayerBucketAward.DataBind();
                btnVoidAward.Enabled = false;
                wdgBucketTrans.Visible = false;

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindGrid", "DashBoardBucketAwards", ex.Message);
            }
        }

        /// <summary>
        /// Binds the bucket award.
        /// </summary>
        private void BindBucketAward()
        {
            try
            {
                DataSet dsBucketAward = objBucketAward.GetBucketAwardReason();

                if (dsBucketAward != null && dsBucketAward.Tables.Count > 0 && dsBucketAward.Tables[0].Rows.Count > 0)
                {
                    ddlReason.DataSource = dsBucketAward;
                    ddlReason.DataBind();
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindBucketAward", "DashBoardBucketAward", ex.Message);
            }
        }

        /// <summary>
        /// Binds the not assigned.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        private void BindNotAssigned(long playerId, int skip = 0, int top = 1000, bool isPageChanged = false)
        {
            try
            {
                string status = chkBucketActive.Checked ? "A" : string.Empty;
                List<BucketAward> bucketAwards = new List<BucketAward>();
                bucketAwards = BucketAwardsStore;
                bool? isPrivate;

                List<short> bucketViewIds = GetBucketviewIds(lstBucketsAwardType.Items);
                List<int> propertyIds = GetPropertyIds(lstPropertyAwardType.Items);

                if (objGroupPermissionInfo.VIEWASSIGNPRIVATEAWARD)
                    if (ddlIsPrivate.SelectedIndex == 0)
                        isPrivate = null;
                    else
                        isPrivate = (ddlIsPrivate.SelectedValue.Equals("1")) ? true : false;
                else
                    isPrivate = false;



                if ((ViewState["IsPrivate"] != null && ViewState["IsPrivate"].ToString() != ddlIsPrivate.SelectedValue) || BucketAwardsStore.Count < top || !BucketAwardsStore.Any() || NotAssignedStatus != status || !Enumerable.SequenceEqual(propertyIds, PropertyList)
                    || !Enumerable.SequenceEqual(bucketViewIds, BucketList) || NotAssignedBucketAward != txtFilterAwardType.Text)
                {
                    skip = isPageChanged ? BucketAwardsStore.Count : skip;
                    top = isPageChanged ? top - BucketAwardsStore.Count : top;
                    var bucketAwardsList = objBucketAward.GetNotAssignedBucketAward(playerId, status, skip, top, isPrivate, bucketViewIds, propertyIds, txtFilterAwardType.Text);

                    if (isPageChanged && bucketAwardsList != null && bucketAwardsList.Any())
                        BucketAwardsStore.AddRange(new List<BucketAward>(bucketAwardsList.OrderBy(x => x.EndDate)));
                    else if (bucketAwardsList != null && bucketAwardsList.Any())
                        BucketAwardsStore = new List<BucketAward>(bucketAwardsList.OrderBy(x => x.EndDate));
                    else if (!isPageChanged && (bucketAwardsList == null || !bucketAwardsList.Any()))
                        BucketAwardsStore = new List<BucketAward>();
                    bucketAwards = BucketAwardsStore;
                    NotAssignedStatus = status;
                    PropertyList = propertyIds;
                    BucketList = bucketViewIds;
                    NotAssignedBucketAward = txtFilterAwardType.Text;
                }
                ViewState["IsPrivate"] = ddlIsPrivate.SelectedValue;
                //wdgBucketAward.Columns[5].Visible = objGroupPermissionInfo.VIEWASSIGNPRIVATEAWARD;                    

                if (bucketAwards != null && bucketAwards.Count > 0)
                {
                    wdgBucketAward.DataSource = GetUpdatedBalance(bucketAwards);
                }
                else
                {
                    wdgBucketAward.DataSource = new List<BucketAwardViewBalances>();
                }
                wdgBucketAward.DataBind();
                btnAddBucketAward.Enabled = false;
            }
            catch (Exception ex)
            {
                try
                {
                    //handling for adverse testing scenario
                    wdgBucketAward.DataSource = new List<BucketAwardViewBalances>();
                    wdgBucketAward.DataBind();
                    btnAddBucketAward.Enabled = false;
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "Awards", "ShowAlertModalPopup('','INFORMATION', '" + "Error while processing the request. Check logs for more detail." + "');", true);
                }
                catch { }
                ErrorLoggerDAL.ErrorLog("BindNotAssigned", "DashBoardBucketAward", ex.Message);
            }
        }


        /// <summary>
        /// Gets the updated balance.
        /// </summary>
        /// <param name="lstBucketAwards">The LST bucket awards.</param>
        /// <returns></returns>
        public List<BucketAwardViewBalances> GetUpdatedBalance(List<BucketAward> lstBucketAwards)
        {
            List<BucketAwardViewBalances> lstBucketAwardViewBalances = new List<BucketAwardViewBalances>();
            foreach (BucketAward award in lstBucketAwards)
            {

                var bucketCurrency = GetCurrency(award.BucketView);

                var bucketVeiwPrecisionValue = bucketCurrency.Item1;
                var currencyId = bucketCurrency.Item2;
                lstBucketAwardViewBalances.Add(
                    new BucketAwardViewBalances
                    {
                        Amount = GetFormatedBalance(currencyId, award.Amount, bucketVeiwPrecisionValue),
                        BucketView = award.BucketView,
                        BucketAwardTypeId = award.BucketAwardTypeId,
                        ID = award.ID,
                        BlackOut = award.BlackOut,
                        EndDate = award.EndDate,
                        IsKiosk = award.IsKiosk,
                        Name = award.Name,
                        PlayerName = award.PlayerName,
                        PropertyName = award.PropertyName,
                        Remaining = GetFormatedBalance(currencyId, award.Remaining, bucketVeiwPrecisionValue),
                        StartDate = award.StartDate,
                        Status = award.Status,
                        UniversalPlayerID = award.UniversalPlayerID,
                        BucketViewId = award.BucketViewId,
                        IsPrivate = award.IsPrivate
                    });

            }
            return lstBucketAwardViewBalances;

        }


        /// <summary>
        /// CHKs the status changed.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void chkStatusChanged(object sender, EventArgs e)
        {
            BindGrid(playerId);
        }

        /// <summary>
        /// Concatenates the CheckBox items.
        /// </summary>
        /// <returns></returns>
        private string ConcatenateCheckBoxItems()
        {
            if (chkActive.Checked)
            {
                BucketAwardStatus.Append(",A");
                BucketAwardStatus.Append(",P");
            }
            if (chkRedeemed.Checked)
                BucketAwardStatus.Append(",R");
            if (chkVoided.Checked)
                BucketAwardStatus.Append(",V");
            if (chkExpired.Checked)
                BucketAwardStatus.Append(",E");

            string statusList = BucketAwardStatus.ToString();

            if (statusList.Length > 0)
                statusList = statusList.Substring(1, statusList.Length - 1);

            return statusList;
        }
        #endregion

        /// <summary>
        /// Handles the Click event of the btnVoidBucketAward control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnVoidBucketAward_Click(object sender, EventArgs e)
        {
            try
            {
                PlayerRestriction playerRestriction = PlayerRestriction(playerId, _propertyId, Restrictions.VoidBucketAward, _objGroupPermission.DAPOVERRIDE);
                if (playerRestriction.IsRestricted)
                {
                    ShowInactivePlayerModal(playerRestriction, false, false, false);
                }
                else if (wdgPlayerBucketAward.SelectedRow != null && wdgPlayerBucketAward.SelectedRow.Cells.Count > 0)
                {
                    DoVoidBucketAward();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnVoidBucketAward_Click", "DashBoardBucketAwards", ex.Message);
            }
        }

        /// <summary>
        /// Handles the Click event of the btnPopupCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnPopupCancel_Click(object sender, EventArgs e)
        {
            wdwBucketAwardAction.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
            wdwBucketAwardAction.Header.CaptionText = "AUTHORIZATION";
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
                    SessionId = objUserSessionManager.LogUserSession(objUserSessionInfo);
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
                    GetActiveDirectoryUsers(objUserSessionInfo);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("GetUsers", "DashBoardBucketAwards", ex.Message);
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

                    ViewState["password1"] = TxtAuthorisationPwd.Text.Trim();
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
                        else if ((lstActiveDirGrpInfo[0].PWDExpInDays == lstActiveDirGrpInfo[0].MaxPwdAge) || (lstActiveDirGrpInfo[0].PWDExpInDays) > objConfigInfo.PwdExpNotifyPeriod)
                        {
                            _loginSuccess = true;
                        }
                        else if (((lstActiveDirGrpInfo[0].PWDExpInDays) >= 0) && (lstActiveDirGrpInfo[0].PWDExpInDays) <= objConfigInfo.PwdExpNotifyPeriod)
                        {
                            ViewState["PasswordValidity1"] = "1";
                            objUserSessionInfo.UserGroups = adsgroup;
                            SessionId = objUserSessionManager.LogUserSession(objUserSessionInfo);
                            LoginName = objUserSessionInfo.Userid;
                            ViewState["password1"] = TxtAuthorisationPwd.Text.Trim();
                            AdSessionId = Convert.ToString(SessionId);
                        }
                        else
                        {
                            ViewState["PasswordValidity1"] = "2";
                            string Message = "Your password has expired. Do you wish to change?"; ScriptManager.RegisterStartupScript(Page, this.GetType(), "alert", string.Format("divpopup('{0}');", Message), true);
                        }
                    }
                    catch (Exception ex)
                    {
                        ErrorLoggerDAL.ErrorLog("GetActiveDirectoryUsers", "Login", ex.Message);
                    }
                    #endregion

                }
                else
                {
                    lblError.Text = "Invalid Password";
                    ViewState["password1"] = string.Empty;
                    ErrorLoggerDAL.ErrorLog("btnSubmit_Click", "DashBoard", "Invalid Password");
                }
            }
            catch (Exception)
            {
                lblError.Text = "Invalid Password";
                ErrorLoggerDAL.ErrorLog("btnSubmit_Click", "DashBoard", "Invalid Password");
            }
            if (_loginSuccess)
            {
                // AdjustPlayer();
                SessionInfo objSessInfoNew = new SessionInfo();
                objSessInfoNew = (SessionInfo)Session["UserSessionData"];
                string entityName = string.Empty;

                SessionInfo objSessionInfoNew = new SessionInfo();
                objSessionInfoNew = (SessionInfo)Session["UserSessionData"];

                if (hdnAction.Value == "Add")
                {
                    DoAdderBucketAwardToPlayer();
                }
                else if (hdnAction.Value == "Void")
                {
                    DoVoidBucketAward();
                }
                hdnAction.Value = "0";
            }
            else
            {
                lblError.Text = "Invalid Password";
                ViewState["password1"] = string.Empty;
            }
        }
        #endregion

        /// <summary>
        /// Add bucket award to player
        /// </summary>
        private void DoAdderBucketAwardToPlayer()
        {
            pnlPopupMessage.Visible = false;
            pnlPopupValidation.Visible = false;
            pnlDashboardBucketAward.Visible = false;
            GridViewRow gr = wdgBucketAward.SelectedRow;
            long bucketAwardTypeId = Convert.ToInt64(wdgBucketAward.DataKeys[wdgBucketAward.SelectedIndex].Values[0]);
            int bucketViewId = Convert.ToInt32(wdgBucketAward.DataKeys[wdgBucketAward.SelectedIndex].Values[1]);

            var bucketAwardName = (gr.FindControl("lblBucketAwardName") as Label).Text;
            DateTime startDate = Convert.ToDateTime((gr.FindControl("lblBucketAwardStartDate") as Label).Text);
            DateTime endDate = Convert.ToDateTime((gr.FindControl("lblBucketAwardEndDate") as Label).Text);
            string bucketViewName = (gr.FindControl("lblBucketAwardBucketView") as Label).Text;

            SessionInfo objSessionInfo = (SessionInfo)Session["UserSessionData"];
            string strUserName = Convert.ToString(objSessionInfo.LoginName);

            int loginUserId = Convert.ToInt32(Session["LoginUserId"]);

            long _lnPropId = Convert.ToInt64(Session["DefaultProp"]);
            List<EbBucketViewInfo> extendedBucketViewList = BucketApiHandler.ApiAccess.GetAllBucketViews();
            var bucketView = extendedBucketViewList.Where(w => w.Name.Equals(bucketViewName) && !w.IsActive).FirstOrDefault();
            if (bucketView != null)
            {
                lblPopupMessage.Text = $"{Localize("BUCKETINACTIVE")} {bucketViewName}";
            }
            else if (endDate.Date < DateTime.Now.Date)
            {
                lblPopupMessage.Text = Localize("AWARDENDDATEPASSED");
            }
            else
            {
                long bucketAwardId = objBucketAward.AddAwardToPlayer(
                    bucketAwardTypeId,
                    playerId,
                    loginUserId,
                    _lnPropId,
                    startDate,
                    endDate);
                wdwBucketAwardAction.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
                wdwBucketAwardAction.Header.CaptionText = INFORMATION;

                if (bucketAwardId > 0)
                {
                    ExternalTransaction externalTransaction = new ExternalTransaction();
                    externalTransaction.HasDapOverridePermission = _objGroupPermission.DAPOVERRIDE;
                    externalTransaction.PropertyId = _propertyId;
                    string response = BucketApiHandler.ApiAccess.AddPlayerAward(playerId, bucketAwardId, externalTransaction, bucketViewId);
                    if (!string.IsNullOrEmpty(response) && (response.Contains(GlobalConstants.TAMPERED) || response.Contains(GlobalConstants.FROZEN)))
                    {
                        lblPopupMessage.Text = response;
                    }
                    else if (!string.IsNullOrEmpty(response))
                    {
                        lblPopupMessage.Text = Localize("SERVICE_ERROR_MESSAGE");
                    }
                    else
                    {
                        lblPopupMessage.Text = $"{Localize("YOUHAVEADDED")} {bucketAwardName} {Localize("TOPLAYER")} {lblPlayerName.Text}";
                    }
                }
                else
                {
                    lblPopupMessage.Text = $"{Localize("ERRORADDING")} {bucketAwardName} {Localize("TOPLAYER")} {lblPlayerName.Text}";
                }
            }


            string method = string.Format(GlobalConstants.WARNING_MODAL, Localize("ADDBUCKETAWARD"), lblPopupMessage.Text);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "Awards", "ShowAlertModalPopup('','INFORMATION', '" + lblPopupMessage.Text + "');", true);

            pnlPopupValidation.Visible = false;
            pnlDashboardBucketAward.Visible = false;
            TxtAuthComment.Text = string.Empty;
            BucketAwardsStore = null;
            BindNotAssigned(playerId);
        }

        /// <summary>
        /// Does the void bucket award.
        /// </summary>
        private void DoVoidBucketAward()
        {
            try
            {
                pnlPopupMessage.Visible = false;
                pnlPopupValidation.Visible = false;
                pnlDashboardBucketAward.Visible = false;
                GridViewRow gr = wdgPlayerBucketAward.SelectedRow;

                long bucketAwardId = Convert.ToInt64(wdgPlayerBucketAward.DataKeys[wdgPlayerBucketAward.SelectedIndex].Values[0]);
                var bucketAwardName = (gr.FindControl("lblPlayerAwardName") as Label).Text;
                DateTime endDate = Convert.ToDateTime((gr.FindControl("lblPlayerAwardEndDate") as Label).Text);
                string bucketViewName = (gr.FindControl("lblPlayerAwardBucketView") as Label).Text;
                var kioskAward = (gr.FindControl("lblIsKiosk") as Label);
                long _lnPropId = 0;

                string symbol = GetCurrencySymbol(GetCurrency((wdgPlayerBucketAward.SelectedRow.FindControl("lblPlayerAwardBucketView") as Label).Text).Item2);

                var onekey = (wdgPlayerBucketAward.SelectedRow.FindControl("lblPlayerAwardStatus") as Label);

                decimal remainingAmount, awardAmount = 0;
                if (string.IsNullOrEmpty(symbol))
                {
                    decimal.TryParse((wdgPlayerBucketAward.SelectedRow.FindControl("lblPlayerAwardRemaining") as Label).Text, out remainingAmount);
                    decimal.TryParse((wdgPlayerBucketAward.SelectedRow.FindControl("lblPlayerAwardAmount") as Label).Text, out awardAmount);
                }
                else
                {
                    decimal.TryParse((wdgPlayerBucketAward.SelectedRow.FindControl("lblPlayerAwardRemaining") as Label).Text.Replace(symbol, string.Empty), out remainingAmount);
                    decimal.TryParse((wdgPlayerBucketAward.SelectedRow.FindControl("lblPlayerAwardAmount") as Label).Text.Replace(symbol, string.Empty), out awardAmount);
                }

                if (!string.IsNullOrWhiteSpace(kioskAward.Text))
                {
                    lblPopupMessage.Text = Localize("KIOSKAWARDVOIDNOTALLOWED");
                }
                else if (endDate.Date < DateTime.Now.Date)
                {
                    lblPopupMessage.Text = Localize("AWARDENDDATEPASSED");
                }
                else if ((onekey.Text.Equals(GlobalConstants.REDEEMED_EXPENSE, StringComparison.InvariantCultureIgnoreCase)
                    || (onekey.Text.Equals(GlobalConstants.ACTIVE, StringComparison.InvariantCultureIgnoreCase) && remainingAmount > 0 && remainingAmount < awardAmount)))
                {
                    lblPopupMessage.Text = Localize("INVALIDAWARDSTATUS");
                }
                else
                {
                    SessionInfo objSessionInfo = (SessionInfo)Session["UserSessionData"];

                    wdwBucketAwardAction.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
                    _lnPropId = Convert.ToInt64(Session["DefaultProp"]);

                    objBucketAward.VoidUploadedAwardBatch(null, bucketAwardId, SessionUserId, _lnPropId, _objGroupPermission.DAPOVERRIDE);
                    ExternalTransaction externalTransaction = new ExternalTransaction();
                    externalTransaction.PropertyId = _lnPropId;
                    externalTransaction.InterfaceName = InterfacesEnum.OasisLoyaltyWeb.ToString();
                    string response = BucketApiHandler.ApiAccess.VoidPlayerAward(playerId, bucketAwardId, externalTransaction);
                    wdgPlayerBucketAward.SelectedIndex = -1;
                    if (!string.IsNullOrEmpty(response))
                    {
                        lblPopupMessage.Text = response;
                    }
                    else
                    {
                        lblPopupMessage.Text = $"{Localize("BUCKETAWARD")} {bucketAwardName} {Localize("VOIDED")}.";
                    }
                }

                string method = string.Format(GlobalConstants.WARNING_MODAL, Localize("VOIDBUCKETAWARD"), lblPopupMessage.Text);
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "Awards", "ShowAlertModalPopup('','INFORMATION', '" + lblPopupMessage.Text + "');", true);

                wdwBucketAwardAction.Header.CaptionText = INFORMATION;

                pnlPopupValidation.Visible = false;
                pnlPopupMessage.Visible = false;
                pnlDashboardBucketAward.Visible = false;
                BindGrid(playerId);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("DoVoidBucketAward", "DashBoardBucketAwards", ex.Message);
            }
        }

        /// <summary>
        /// Handles the Click event of the btnPopupOK control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnPopupOK_Click(object sender, EventArgs e)
        {
            try
            {
                if (one.RequirePassword && TxtAuthorisationPwd.Text == string.Empty)
                {
                    lblError.Text = "Enter Your Password";
                }
                else if (one.RequireReason && ddlReason.SelectedIndex == -1)
                {
                    lblError.Text = "Select a Reason";
                }
                else if (one.RequireComment && TxtAuthComment.Text == string.Empty)
                {
                    lblError.Text = "Enter Your Comment";
                }

                else //all values available..proceed with login
                {
                    if (one.RequirePassword || (!one.RequirePassword && TxtAuthorisationPwd.Text != string.Empty))
                    {
                        GetUsers();
                    }
                    else
                    {
                        if (hdnAction.Value == "Add")
                        {
                            DoAdderBucketAwardToPlayer();
                        }
                        else if (hdnAction.Value == "Void")
                        {
                            DoVoidBucketAward();
                        }
                        hdnAction.Value = "0";
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnPopupOK_Click", "DashBoardBucketAwards", ex.Message);
            }
        }

        /// <summary>
        /// Handles the Command event of the btnRestricted control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="CommandEventArgs"/> instance containing the event data.</param>
        protected void btnRestricted_Command(object sender, CommandEventArgs e)
        {
            try
            {
                var BucketAwardTypeID = e.CommandArgument;
                DataSet dsBucketAward = objBucketAward.GetBucketAwardExculsion(Convert.ToInt64(BucketAwardTypeID), playerId);
                if (dsBucketAward != null && dsBucketAward.Tables[0].Rows.Count > 0)
                {
                    wdgRestriction.DataSource = dsBucketAward;
                    wdgRestriction.DataBind();

                }
                //wdwAwardRestriction.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
                pnlRestriction.Update();
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "AlertBox", "showModalPopup('restriction', 'BUCKET AWARD RESTRICTIONS','');", true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnRestricted_Command", "DashBoardBucketAwards.aspx.cs", ex.Message);
            }
        }

        /// <summary>
        /// Handles the RowSelectionChanged event of the wdgPlayerBucketAward control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="SelectedRowEventArgs"/> instance containing the event data.</param>
        protected void wdgPlayerBucketAward_RowSelectionChanged(object sender, SelectedRowEventArgs e)
        {

        }

        /// <summary>
        /// Handles the DataFiltering event of the wdgPlayerBucketAward control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="FilteringEventArgs"/> instance containing the event data.</param>
        protected void wdgPlayerBucketAward_DataFiltering(object sender, FilteringEventArgs e)
        {
            BindGrid(playerId);
        }

        /// <summary>
        /// Handles the DataFiltering event of the wdgBucketAward control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="FilteringEventArgs"/> instance containing the event data.</param>
        protected void wdgBucketAward_DataFiltering(object sender, FilteringEventArgs e)
        {
            BindNotAssigned(playerId);
        }


        /// <summary>
        /// Handles the Click event of the btnAddBucketAward control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnAddBucketAward_Click(object sender, EventArgs e)
        {
            PlayerRestriction playerRestriction = PlayerRestriction(playerId, _propertyId, Restrictions.IssueBucketAwards, _objGroupPermission.DAPOVERRIDE);
            if (playerRestriction.IsRestricted || Deceased || IsMergeVictim || TempPlayer || Archived)
            {
                ShowInactivePlayerModal(playerRestriction, IsMergeVictim, Deceased || TempPlayer, Archived);
                return;
            }
            else if (wdgBucketAward.SelectedRow != null && wdgBucketAward.SelectedRow.Cells.Count > 0)
            {
                DoAdderBucketAwardToPlayer();
            }
        }

        /// <summary>
        /// Handles the Click event of the btnShowAwardType control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnShowAwardType_Click(object sender, EventArgs e)
        {
            if (Deceased || IsMergeVictim || Archived)
            {
                ShowInactivePlayerModal(null, IsMergeVictim, Deceased, Archived);
                return;
            }

            txtFilterAwardType.Text = string.Empty;
            chkBucketActive.Checked = true;
            BindMasterData(lstPropertyAwardType, PROPERTYTEXTFIELD, PROPERTYVALUEFIELD, Properties);
            BindMasterData(lstBucketsAwardType, BUCKETTEXTFIELD, BUCKETVALUEFIELD, BucketViewCollection);
            BindNotAssigned(playerId);
            pnlBucketAward.Visible = true;
            pnlPlayerBucketAward.Visible = false;
        }

        /// <summary>
        /// Handles the Click event of the btnCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            txtFilter.Text = string.Empty;
            PlayerAwardsStore = null;
            pnlPlayerBucketAward.Visible = true;
            pnlBucketAward.Visible = false;
            chkActive.Checked = true;
            chkRedeemed.Checked = false;
            chkExpired.Checked = false;
            chkVoided.Checked = false;
            BindMasterData(lstProperty, PROPERTYTEXTFIELD, PROPERTYVALUEFIELD, Properties);
            BindMasterData(lstBuckets, BUCKETTEXTFIELD, BUCKETVALUEFIELD, BucketViewCollection);
            BindGrid(playerId);
        }

        /// <summary>
        /// Handles the CheckedChanged event of the chkBucketActive control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void chkBucketActive_CheckedChanged(object sender, EventArgs e)
        {
            wdgBucketAward.PageIndex = 0;
            BindNotAssigned(playerId);
        }

        /// <summary>
        /// Handles the DataFiltering event of the wdgBucketTrans control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="FilteringEventArgs"/> instance containing the event data.</param>
        protected void wdgBucketTrans_DataFiltering(object sender, FilteringEventArgs e)
        {
            BindBucketTrans(Convert.ToInt64(hdnBucketAward.Value));
        }

        private void BindBucketTrans(long? bucketAwardId)
        {
            if (bucketAwardId.HasValue)
            {
                DataSet ds = objBucketAward.GetBucketAwardTransaction(bucketAwardId.Value);
                string bucketview = PlayerAwardsStore.Where(x => x.ID == bucketAwardId.Value).FirstOrDefault().BucketView;
                var transactions = GetBucketAwardTransactions(ds.Tables[0], bucketview);
                wdgBucketTrans.DataSource = transactions;
            }
            else
                wdgBucketTrans.DataSource = null;
            wdgBucketTrans.DataBind();
        }

        /// <summary>
        /// Handles the Click event of the btnViewAwardDetail control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnViewAwardDetail_Click(object sender, EventArgs e)
        {
            GridViewRow gridViewRow = null;
            DataSet ds = null;
            HiddenField isPrivate = null;
            string bucketView = string.Empty;

            if (wdgPlayerBucketAward.SelectedRow != null && wdgPlayerBucketAward.SelectedRow.Cells.Count > 0)
            {
                gridViewRow = wdgPlayerBucketAward.SelectedRow;

                bucketView = (gridViewRow.FindControl("lblPlayerAwardBucketView") as Label).Text;
                long bucketAwardTypeId = Convert.ToInt64(wdgPlayerBucketAward.DataKeys[wdgPlayerBucketAward.SelectedIndex].Values[0]);
                ds = objBucketAward.GetByBucketAwardID(bucketAwardTypeId, null);
                isPrivate = (wdgPlayerBucketAward.SelectedRow.FindControl("hdnIsPrivate") as HiddenField);
            }
            if (wdgBucketTrans.SelectedRow != null && wdgBucketTrans.SelectedRow.Cells.Count > 0)
            {
                long bucketAwardTypeId = Convert.ToInt64(wdgBucketTrans.DataKeys[wdgBucketTrans.SelectedIndex].Values[0]);
                ds = objBucketAward.GetByBucketAwardID(null, bucketAwardTypeId);
            }

            if (ds != null && ds.Tables.Count > 0)
            {
                decimal amount = Convert.ToDecimal(ds.Tables[0].Rows[0]["IssuedAmount"] != DBNull.Value ? ds.Tables[0].Rows[0]["IssuedAmount"] : 0);
                decimal redeemAmount = Convert.ToDecimal(ds.Tables[0].Rows[0]["RedeemedAmount"] != DBNull.Value ? ds.Tables[0].Rows[0]["RedeemedAmount"] : 0);
                decimal availbleAmount = Convert.ToDecimal(ds.Tables[0].Rows[0]["AvailableAmount"] != DBNull.Value ? ds.Tables[0].Rows[0]["AvailableAmount"] : 0);

                if (!string.IsNullOrWhiteSpace(bucketView))
                {
                    var bucketCurrency = GetCurrency(bucketView);
                    var bucketVeiwPrecisionValue = bucketCurrency.Item1;
                    var currencyId = bucketCurrency.Item2;

                    txtIssuedAmount.Text = GetFormatedBalance(currencyId, amount, bucketVeiwPrecisionValue);
                    txtAvailAmount.Text = GetFormatedBalance(currencyId, availbleAmount, bucketVeiwPrecisionValue);
                    txtRedeemedAmount.Text = GetFormatedBalance(currencyId, redeemAmount, bucketVeiwPrecisionValue);
                }
                else
                {
                    txtIssuedAmount.Text = Convert.ToString(decimal.Round(amount, 2, MidpointRounding.AwayFromZero));
                    txtAvailAmount.Text = Convert.ToString(decimal.Round(availbleAmount, 2, MidpointRounding.AwayFromZero));
                    txtRedeemedAmount.Text = Convert.ToString(decimal.Round(redeemAmount, 2, MidpointRounding.AwayFromZero));
                }

                txtAwardName.Text = ds.Tables[0].Rows[0]["AwardName"].ToString();
                txtStatus.Text = ds.Tables[0].Rows[0]["Status"].ToString();
                txtStartDate.Text = Convert.ToString(ds.Tables[0].Rows[0]["StartDate"] != DBNull.Value ? ds.Tables[0].Rows[0]["StartDate"] : string.Empty);
                txtEndDate.Text = Convert.ToString(ds.Tables[0].Rows[0]["EndDate"] != DBNull.Value ? ds.Tables[0].Rows[0]["EndDate"] : string.Empty);

                txtUserId.Text = ds.Tables[0].Rows[0]["UserID"].ToString();

                if (ds.Tables[0].Rows[0]["RedeemedDated"] != DBNull.Value)
                {
                    txtRedeemedDate.Text = GetTransactionDateByServerTimeZone(ds.Tables[0].Rows[0]["RedeemedDated"].ToString());
                }

                txtRedeemedProperty.Text = ds.Tables[0].Rows[0]["RedeemedProperty"].ToString();
                txtRedeemedLocation.Text = ds.Tables[0].Rows[0]["RedeemedLocation"].ToString();

                if (ds.Tables[0].Rows[0]["VoidedDate"] != DBNull.Value)
                {
                    txtVoidedDate.Text = GetTransactionDateByServerTimeZone(ds.Tables[0].Rows[0]["VoidedDate"].ToString());
                }
                txtAreaProperty.Text = ds.Tables[0].Rows[0]["Properties"].ToString();
                txtAreaMemo.Text = ds.Tables[0].Rows[0]["Memo"].ToString();
                txtPrivateField.Text = isPrivate == null ? string.Empty : isPrivate.Value;
                pnlDashboardBucketAward.Visible = true;
                pnlPopupMessage.Visible = false;
                pnlPopupValidation.Visible = false;

                string header = string.Empty;
                // wdwBucketAwardAction.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
                string str_UniversalPlayerID = Convert.ToString(Session["str_UniversalPlayerID"]);
                List<PlayerInfo> lstPlayerInfo = PlayerDAL.getPlayerInfo(str_UniversalPlayerID.Trim());
                if (lstPlayerInfo.Count > 0)
                {
                    //  wdwBucketAwardAction.Header.CaptionText = lstPlayerInfo[0].FullName + " " + str_UniversalPlayerID;
                    header = $"{lstPlayerInfo[0].FullName} {str_UniversalPlayerID}";
                }
                pnlAwardDetailModalPopup.Update();
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "AlertBox", "showModalPopup('alert', '" + header + "','');", true);
            }
        }

        /// <summary>
        /// Handles the Click event of the btnExportPlayerBucketAward control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        protected void btnExportPlayerBucketAward_Click(object sender, EventArgs e)
        {
            GridView gv = this.wdgPlayerBucketAward;
            gv.Columns[0].Visible = true;
            gv.Columns[1].Visible = true;
            gv.DataSource = null;
            if (BucketViewCollection == null)
            {
                BucketViewCollection = GetAllBucketViews();
            }
            List<BucketAward> bucketAwards = objBucketAward.GetBucketAward(playerId, ConcatenateCheckBoxItems(), false, 0, 10000);
            List<BucketAwardViewBalances> balances = GetUpdatedBalance(bucketAwards);
            ExportGridToExcel(GetUpdatedBalance(bucketAwards), "PlayerAssigned.xlsx", true);
        }

        /// <summary>
        /// Handles the Click event of the btnExportBucketAward control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        protected void btnExportBucketAward_Click(object sender, EventArgs e)
        {
            GridView gv = this.wdgBucketAward;
            string status = chkBucketActive.Checked ? "A" : string.Empty;
            List<short> bucketViewIds = GetBucketviewIds(lstBucketsAwardType.Items);
            List<int> propertyIds = GetPropertyIds(lstPropertyAwardType.Items);
            List<BucketAward> bucketAwards = objBucketAward.GetNotAssignedBucketAward(playerId, status, 0, 200000, null, bucketViewIds, propertyIds, txtFilterAwardType.Text);
            ExportGridToExcel(GetUpdatedBalance(bucketAwards), "BucketAward.xlsx", false);
        }

        private Tuple<int, int> GetCurrency(string bucketViewName)
        {
            var bucketView = BucketViewCollection.SingleOrDefault(bv => bv.DisplayName.Equals(bucketViewName, StringComparison.InvariantCultureIgnoreCase));
            // gettign primary bucket and its precision value
            var primaryBucket = bucketView?.BucketInfo?.SingleOrDefault(b => b.IsPrimaryBucket);
            var bucketCurrency = primaryBucket != null
                ? GetBucketPrecisionCurrencyId(primaryBucket.Id) : GetBucketPrecisionCurrencyId(0);

            return bucketCurrency;
        }


        /// <summary>
        /// Gets the formated balance.
        /// </summary>
        /// <param name="currencyId">The currency identifier.</param>
        /// <param name="balance">The balance.</param>
        /// <param name="precisionValue">The precision value.</param>
        /// <returns></returns>
        private string GetFormatedBalance(int? currencyId, decimal amount, int precision)
        {
            var currencyCode = (currencyId.HasValue) ? GetCurrencySymbol(currencyId.Value) : null;
            string formattedAmount = string.Empty;
            decimal value = Convert.ToDecimal(amount);
            string decimalFormat = $"F{precision}";
            decimal step = (decimal)Math.Pow(10, Convert.ToDouble(precision));
            value = (Math.Truncate(step * value)) / step;
            formattedAmount = string.Format("{0}{1}", currencyCode?.ToString() ?? string.Empty, value.ToString(decimalFormat));
            return formattedAmount;
        }
        /// <summary>
        /// Gets the currency symbol.
        /// </summary>
        /// <param name="currencyId">The currency identifier.</param>
        /// <returns></returns>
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

        protected void btnVoidOk_Click(object sender, EventArgs e)
        {
            try
            {

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnVoidOK_Click", "VoidBulkUploadAwards", ex.Message);
            }
        }

        /// <summary>
        /// Handles the Click event of the btnVoidCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnVoidCancel_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "HideWarningModal();", true);
        }

        protected void wdgPlayerBucketAward_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                BindBucketTrans(null);
                foreach (GridViewRow row in wdgPlayerBucketAward.Rows)
                {
                    if (row.RowIndex == wdgPlayerBucketAward.SelectedIndex)
                    {
                        row.BackColor = ColorTranslator.FromHtml("#1da4ba");
                        row.ToolTip = string.Empty;
                        string groupList = string.Empty;
                        if (Session["ADGroupList"] != null)
                        {
                            groupList = Convert.ToString(Session["ADGroupList"]);
                        }
                        objGroupPermissionInfo = objGroupPermissionManager.GetFilteredGroupPermissions(groupList, Convert.ToBoolean(Session[GlobalConstants.IsRestrictedPermission]));
                        GridViewRow one = wdgPlayerBucketAward.SelectedRow;


                        string symbol = GetCurrencySymbol(GetCurrency((wdgPlayerBucketAward.SelectedRow.FindControl("lblPlayerAwardBucketView") as Label).Text).Item2);

                        HiddenField IsBlackout = one.Cells[10].FindControl("hdnIsBlackOut") as HiddenField;
                        var onekey = (wdgPlayerBucketAward.SelectedRow.FindControl("lblPlayerAwardStatus") as Label);

                        long id = Convert.ToInt64(wdgPlayerBucketAward.DataKeys[wdgPlayerBucketAward.SelectedIndex].Values[0]);
                        var kioskAward = (wdgPlayerBucketAward.SelectedRow.FindControl("lblIsKiosk") as Label);
                        var isPrivate = (wdgPlayerBucketAward.SelectedRow.FindControl("hdnIsPrivate") as HiddenField);


                        if (onekey.Text != "Voided" && onekey.Text != "Expired" && onekey.Text != GlobalConstants.REDEEMED_EXPENSE)
                        {
                            bool isVoidEnabled = true;
                            isVoidEnabled &= !IsMergeVictim && !Deceased && !TempPlayer && !Archived;
                            isVoidEnabled &= string.IsNullOrEmpty(kioskAward.Text);

                            if (isVoidEnabled && isPrivate.Value.Equals(GlobalConstants.Yes) && !objGroupPermissionInfo.VOIDPRIVATEAWARD)
                            {
                                isVoidEnabled = false;
                            }
                            else if (!objGroupPermissionInfo.VOIDAWARD && !isPrivate.Value.Equals(GlobalConstants.Yes))
                                isVoidEnabled = false;

                            btnVoidAward.Enabled = isVoidEnabled;
                            wdgBucketTrans.Visible = isVoidEnabled;
                        }
                        else
                            btnVoidAward.Enabled = false;
                        hdnBucketAward.Value = Convert.ToString(id);

                        if ((onekey.Text.Equals(GlobalConstants.REDEEMED_EXPENSE, StringComparison.InvariantCultureIgnoreCase)
                            || onekey.Text.Equals(GlobalConstants.ACTIVE, StringComparison.InvariantCultureIgnoreCase)
                            || onekey.Text.Equals(GlobalConstants.Expired, StringComparison.InvariantCultureIgnoreCase)))
                        {
                            BindBucketTrans(Convert.ToInt64(hdnBucketAward.Value));
                            if (wdgBucketTrans.Rows.Count > 0)
                            {
                                btnVoidAward.Enabled = false;
                                wdgBucketTrans.Visible = true;
                            }
                            else
                            {
                                btnVoidAward.ToolTip = !btnVoidAward.Enabled && !string.IsNullOrEmpty(kioskAward.Text) ? Localize("KIOSKAWARDVOIDNOTALLOWED") : string.Empty;
                                wdgBucketTrans.Visible = false;
                            }
                        }
                        else
                        {
                            btnVoidAward.Enabled = false;
                            wdgBucketTrans.Visible = false;
                        }
                        btnViewAwardDetail.Enabled = true;
                        if (btnVoidAward.Enabled == true)
                        {
                            btnVoidAward.Enabled = Archived ? false : true;
                        }
                    }
                    else if (row.RowIndex % 2 != 0)
                    {
                        row.BackColor = ColorTranslator.FromHtml("#ffffff");
                    }
                    else if (row.RowIndex % 2 == 0)
                    {
                        row.BackColor = ColorTranslator.FromHtml("#ffffff");
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnPopupOK_Click", "DashBoardBucketAwards", ex.Message);
            }
        }

        protected void wdgPlayerBucketAward_PageIndexChanged(object sender, EventArgs e)
        {
            wdgPlayerBucketAward.SelectedIndex = -1;
            int skip = 0;
            if (wdgPlayerBucketAward.PageIndex + 1 == wdgPlayerBucketAward.PageCount)
            {
                skip = wdgPlayerBucketAward.PageSize * (wdgPlayerBucketAward.PageCount - 1) * ((wdgPlayerBucketAward.PageIndex) / (wdgPlayerBucketAward.PageCount - 1));
            }
            BindGrid(playerId, skip, isPageChanged: true);
        }

        protected void wdgPlayerBucketAward_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            wdgPlayerBucketAward.PageIndex = e.NewPageIndex;
            btnVoidAward.Enabled = false;
        }

        protected void wdgPlayerBucketAward_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Attributes["onclick"] = Page.ClientScript.GetPostBackClientHyperlink(wdgPlayerBucketAward, "Select$" + e.Row.RowIndex);
            }
        }

        protected string FormatDate(object date)
        {
            var newdate = Convert.ToDateTime(date).ToString("G", new CultureInfo(hidDateFormat.Value));
            return newdate;
        }
        protected string FormatGamingDate(object date)
        {
            var newdate = Convert.ToDateTime(date).ToString("d", new CultureInfo(hidDateFormat.Value));
            return newdate;
        }
        protected void wdgBucketTrans_PageIndexChanged(object sender, EventArgs e)
        {
            wdgBucketTrans.SelectedIndex = -1;
            BindBucketTrans(Convert.ToInt64(hdnBucketAward.Value));
        }

        protected void wdgBucketTrans_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            wdgBucketTrans.PageIndex = e.NewPageIndex;
            btnVoidAward.Enabled = false;
        }

        protected void wdgBucketTrans_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow && Regex.IsMatch((e.Row.FindControl("lblAmount") as Label).ToolTip, INSIDE_PARENTHESIS_REGEX))
            {
                e.Row.Cells[2].ForeColor = Color.Red;
            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Attributes["onclick"] = Page.ClientScript.GetPostBackClientHyperlink(wdgBucketTrans, "Select$" + e.Row.RowIndex);
            }
        }

        /// <summary>
        /// Handles the RowSelectionChanged event of the wdgBucketAward control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="SelectedRowEventArgs"/> instance containing the event data.</param>
        protected void wdgBucketAward_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                foreach (GridViewRow row in wdgBucketAward.Rows)
                {
                    if (row.RowIndex == wdgBucketAward.SelectedIndex)
                    {
                        row.BackColor = ColorTranslator.FromHtml("#1da4ba");
                        row.ToolTip = string.Empty;
                        string _GroupList = string.Empty;
                        if (Session["ADGroupList"] != null)
                        {
                            _GroupList = Convert.ToString(Session["ADGroupList"]);
                        }
                        objGroupPermissionInfo = objGroupPermissionManager.GetFilteredGroupPermissions(_GroupList, Convert.ToBoolean(Session[GlobalConstants.IsRestrictedPermission]));
                        GridViewRow one = wdgBucketAward.SelectedRow;
                        Label lblBucketAwardEndDate = (wdgBucketAward.SelectedRow.FindControl("lblBucketAwardEndDate") as Label);
                        Label lblBucketIsKiosk = (wdgBucketAward.SelectedRow.FindControl("lblBucketIsKiosk") as Label);
                        HiddenField hdnIsPrivate = (wdgBucketAward.SelectedRow.FindControl("hdnIsPrivate") as HiddenField);
                        bool isPermissionGranted = false;
                        if (!hdnIsPrivate.Value.Equals(GlobalConstants.Yes))
                            isPermissionGranted = objGroupPermissionInfo.ASSIGNAWARD;
                        else
                            isPermissionGranted = objGroupPermissionInfo.VIEWASSIGNPRIVATEAWARD;

                        if (Convert.ToDateTime(lblBucketAwardEndDate.Text) >= DateTime.Now && string.IsNullOrEmpty(lblBucketIsKiosk.Text))
                        {
                            if (isPermissionGranted && !IsMergeVictim && !Deceased && !TempPlayer && !Archived)
                            {
                                btnAddBucketAward.Enabled = true;
                                btnAddBucketAward.Style.Add("disabled", "false");
                            }
                            else
                            {
                                btnAddBucketAward.Enabled = false;
                                btnAddBucketAward.Style.Add("disabled", "true");
                            }
                        }
                        else
                        {
                            btnAddBucketAward.Enabled = false;
                        }
                    }
                    else if (row.RowIndex % 2 != 0)
                    {
                        row.BackColor = ColorTranslator.FromHtml("#ffffff");
                    }
                    else if (row.RowIndex % 2 == 0)
                    {
                        row.BackColor = ColorTranslator.FromHtml("#ffffff");
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnPopupOK_Click", "DashBoardBucketAwards", ex.Message);
            }
        }

        protected void wdgBucketAward_PageIndexChanged(object sender, EventArgs e)
        {
            int topRecords;
            wdgBucketAward.SelectedIndex = -1;
            int pageIndex = wdgBucketAward.PageIndex + 1;

            if (pageIndex % PageCount == 0)
            {
                topRecords = pageIndex * PageSize + 1;
            }
            else if ((pageIndex - pageIndex % PageCount) <= 0)
            {
                topRecords = PageCount * PageSize + 1;
            }
            else
            {
                topRecords = ((pageIndex - pageIndex % PageCount) + PageCount) * PageSize + 1;
            }

            BindNotAssigned(playerId, 0, topRecords, true);
        }

        protected void wdgBucketAward_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            wdgBucketAward.PageIndex = e.NewPageIndex;
            btnAddBucketAward.Enabled = false;
        }

        protected void wdgBucketAward_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Attributes["onclick"] = Page.ClientScript.GetPostBackClientHyperlink(wdgBucketAward, "Select$" + e.Row.RowIndex);
            }
        }

        public override void VerifyRenderingInServerForm(Control control)
        {
            //required to avoid the run time error "  
            //Control 'GridView1' of type 'Grid View' must be placed inside a form tag with runat=server."  
        }
        private void ExportGridToExcel(List<BucketAwardViewBalances> balances, string fileName, bool isPlayerAward = false)
        {
            try
            {
                DataTable dt = GetDataTable(balances, isPlayerAward);
                using (XLWorkbook wb = new XLWorkbook())
                {
                    wb.Worksheets.Add(dt, (isPlayerAward) ? "PlayerAssigned" : "BucketAward");
                    Response.Clear();
                    Response.Buffer = true;
                    Response.ClearContent();
                    Response.ClearHeaders();
                    Response.Charset = "";
                    Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    Response.AddHeader("content-disposition", "attachment;filename=" + fileName);
                    using (var ms = new System.IO.MemoryStream())
                    {
                        wb.SaveAs(ms);
                        ms.WriteTo(Response.OutputStream);
                        ms.Close();
                    }
                    Response.End();
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex.ToString());
            }
        }

        private DataTable GetDataTable(List<BucketAwardViewBalances> balances, bool isPlayerAward = false)
        {
            DataTable dt = new DataTable();
            if (isPlayerAward)
            {
                dt.Columns.Add("Universe ID", typeof(string));
                dt.Columns.Add("Player Name", typeof(string));
            }
            dt.Columns.Add("Bucket Award Name", typeof(string));
            dt.Columns.Add("Start Date", typeof(DateTime));
            dt.Columns.Add("End Date", typeof(DateTime));
            dt.Columns.Add("Amount", typeof(string));
            dt.Columns.Add("Remaining", typeof(string));
            dt.Columns.Add("Bucket", typeof(string));
            dt.Columns.Add("Status", typeof(string));
            dt.Columns.Add("Property", typeof(string));
            if (isPlayerAward)
            {
                dt.Columns.Add("Restricted", typeof(string));
            }
            dt.Columns.Add("Is Kiosk", typeof(string));
            dt.BeginLoadData();
            foreach (var award in balances)
            {
                if (isPlayerAward)
                {
                    dt.Rows.Add
                    (
                        lblUniversalPlayerID.Text,
                        lblPlayerName.Text,
                        award.Name,
                        award.StartDate,
                        award.EndDate,
                        award.Amount,
                        award.Remaining,
                        award.BucketView,
                        award.Status,
                        award.PropertyName,
                        (award.BlackOut > 0) ? "Y" : string.Empty,
                        award.IsKiosk
                    );
                }
                else
                {
                    dt.Rows.Add
                   (
                       award.Name,
                       award.StartDate,
                       award.EndDate,
                       award.Amount,
                       award.Remaining,
                       award.BucketView,
                       award.Status,
                       award.PropertyName,
                       award.IsKiosk
                   );
                }
            };
            dt.EndLoadData();
            dt.AcceptChanges();
            return dt;
        }

        private List<BucketAwardTransaction> GetBucketAwardTransactions(DataTable dataTable, string bucketViewName)
        {
            List<BucketAwardTransaction> transactions = new List<BucketAwardTransaction>();
            var currency = GetCurrency(bucketViewName);
            string currencySymbol = GetCurrencySymbol(currency.Item2);
            TimeZoneInfo localZone = null;
            if (base.Session["TimeZone"] != null)
            {
                localZone = TimeZoneInfo.FindSystemTimeZoneById(base.Session["TimeZone"].ToString());
            }

            foreach (DataRow row in dataTable.Rows)
            {
                BucketAwardTransaction bucketAwardTransaction = new BucketAwardTransaction();
                bucketAwardTransaction.ID = Convert.ToInt64(row["ID"].ToString());
                bucketAwardTransaction.Amount = GetFormatedBalance(null, Convert.ToDecimal(row["Amount"].ToString()), currency.Item1);
                bucketAwardTransaction.EGM = Convert.ToBoolean(row["EGM"]);
                bucketAwardTransaction.GamingDate = Convert.ToDateTime(row["GamingDate"]);
                bucketAwardTransaction.Location = row["Location"].ToString();
                bucketAwardTransaction.PropertyName = row["PropertyName"].ToString();
                DateTimeOffset trasactionDTO = Convert.ToDateTime(row["TransactionDateTime"].ToString());
                bucketAwardTransaction.TransactionDateTime = localZone != null ? TimeZoneInfo.ConvertTimeFromUtc(Convert.ToDateTime(trasactionDTO.UtcDateTime), localZone) : trasactionDTO.DateTime;
                bucketAwardTransaction.CurrencySymbol = currencySymbol;
                transactions.Add(bucketAwardTransaction);
            }
            return transactions;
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

        protected void wdgBucketTrans_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                foreach (GridViewRow row in wdgBucketTrans.Rows)
                {
                    if (row.RowIndex == wdgBucketTrans.SelectedIndex)
                    {
                        row.BackColor = ColorTranslator.FromHtml("#1da4ba");
                        row.ToolTip = string.Empty;
                    }
                    else if (row.RowIndex % 2 != 0)
                    {
                        row.BackColor = ColorTranslator.FromHtml("#ffffff");
                    }
                    else if (row.RowIndex % 2 == 0)
                    {
                        row.BackColor = ColorTranslator.FromHtml("#ffffff");
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("wdgBucketTrans_SelectedIndexChanged", "DashBoardBucketAwards", ex.Message);
            }
        }

        protected void btnGetResult_Click(object sender, EventArgs e)
        {
            BindGrid(playerId);
        }

        protected void btnGetResultAwardType_Click(object sender, EventArgs e)
        {
            wdgBucketAward.PageIndex = 0;
            BindNotAssigned(playerId);
        }

        private List<int> GetPropertyIds(ListItemCollection listItemCollection)
        {
            List<int> propertyList = new List<int>();

            listItemCollection.Cast<ListItem>().ToList().ForEach((x) => { if (x.Selected) { propertyList.Add(Convert.ToInt32(x.Value)); } });

            return propertyList;
        }

        private List<short> GetBucketviewIds(ListItemCollection listItemCollection)
        {
            List<short> bucketViewIds = new List<short>();

            listItemCollection.Cast<ListItem>().ToList().ForEach((x) => { if (x.Selected) { bucketViewIds.Add(Convert.ToInt16(x.Value)); } });

            return bucketViewIds;
        }

        private void BindMasterData(ListBox listBox, string dataTextField, string dataValueField, object listItemCollection)
        {
            listBox.DataSource = listItemCollection;
            listBox.DataTextField = dataTextField;
            listBox.DataValueField = dataValueField;
            listBox.DataBind();
            listBox.Items.Cast<ListItem>().ToList().ForEach(i => i.Selected = true);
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

        private List<EbBucketViewInfo> GetAllBucketViews()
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
                    List<long> adGroupIds = this.GetAdGroupList();
                    IBucketPermissionDal _bucketPermissionDal = new BucketPermissionDal(LoggingManagerSerilog.Log, GlobalConstants.PennDB);
                    var bucketViewAdGroups = _bucketPermissionDal.GetAllBucketViewAdGroup(adGroupIds);
                    ValidateBucketViewRequest request = new ValidateBucketViewRequest()
                    {
                        BucketViewsToValidate = extendedBucketViewList,
                        Buckets = this.BucketInfoCollection,
                        BucketViewAdGroups = bucketViewAdGroups,
                        BucketStatuses = new[] { BucketStatus.Active },
                        CurrentPropertyDateTime = WebAppPageHelper.GetPropertyDateTime(Convert.ToInt64(Session["DefaultProp"])),
                        ExcludeDComp = true,
                        ExcludeFreePlayBuckets = false,
                        ExcludePromo = false,
                        ExcludeTierPoint = true
                    };
                    var response = BucketViewsHelper.Instance().ValidateBucketViews(request);
                    this.BucketViewCollection = response.ValidBucketViews;
                }
            }
            return BucketViewCollection?.OrderBy(x => x.DisplayName).ToList();

        }

        private string GetTransactionDateByServerTimeZone(string transactionDateTimeWithOffset)
        {
            TimeZoneInfo localZone = null;
            if (base.Session["TimeZone"] != null)
            {
                localZone = TimeZoneInfo.FindSystemTimeZoneById(base.Session["TimeZone"].ToString());
            }
            DateTimeOffset trasactionDTO = Convert.ToDateTime(transactionDateTimeWithOffset);
            return (localZone != null ? TimeZoneInfo.ConvertTimeFromUtc(trasactionDTO.UtcDateTime, localZone) : trasactionDTO.DateTime).ToString();
        }
    }
}
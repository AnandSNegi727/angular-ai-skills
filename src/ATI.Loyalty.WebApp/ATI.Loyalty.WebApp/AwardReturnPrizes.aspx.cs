using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Common.Business.Manager.Class;
using ATI.Loyalty.Common.Business.Manager.Interface;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Enum;
using ATI.Loyalty.WebApp.App_Constants;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utils;
using BUSINESS.DAL;
using BUSINESS.Enums;
using BUSINESS.Utility;
using BUSINESS.Utitlity;
using Entity;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.Rewards.Data;
using ATI.Loyalty.Doorman.DAL;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using static System.String;
using EbBucketInfo = Ati.Buckets.Models.BO.BucketStore.BucketInfo;
using EbBucketViewInfo = Ati.Buckets.Models.BO.BucketView.BucketViewInfo;
using TypeInfo = ATI.Loyalty.WebApp.Entity.TypeInfo;
using ATI.Loyalty.Common.Sql;

namespace ATI.Loyalty.WebApp
{
    public partial class AwardReturnPrizes : BasePage
    {
        #region Constants
        private const string FUNCTION_NOT_ALLOWED = "Function not allowed due to account status.";
        private const string PRIZE_LIST = "Prizelst";
        private const string EVENT_NAME = "EventName";
        private const string DEFAULT_PROP = "DefaultProp";
        private const string RETURN = "Return";
        private const string CARD_SWIPE_SERVICE_URL = "TokenworksCardReaderServiceUrl";
        private const string CONFIGVAL1 = "ConfigValue1";
        private const string CARD_SWIPE_SERVICE_URL_EXTENSION = "/CardService";
        private const char BACKSLASH = '/';
        private const string USER_SESSION_DATA = "UserSessionData";
        private const string GROUPPERMISSIONS = "GROUPPERMISSIONS";
        #endregion


        #region Variables, Properties & Objects
        SessionInfo _objGetSessionInfo;
        GroupPermissionInfo _objGroupPermission;
        readonly AwardPrizeReturnDAL _dal = new AwardPrizeReturnDAL();
        readonly PrizeRedemptionDAL _dalPrizeRedemption = new PrizeRedemptionDAL();
        readonly DoormanDAL _doormanDal = new DoormanDAL(new SqlDbConnectFactory(ConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ToString()));
        string prizelst = string.Empty;
        UC_X_OverrideType overrideType = new UC_X_OverrideType();
        PlayerManager objPlayerManager = new PlayerManager();


        public const string EventDefinitionID = "EventDefinitionID";
        public const string PlayerID = "PlayerId";
        public const string UniversalPlayerID = "UniversalPlayerId";
        public const string _RedeemedPrizes = "RedeemedPrizes";
        public const string UserSessionData = "UserSessionData";
        public const string NAME = "Name";
        public const string PickUp = "PickUp";
        public const string DropShip = "DropShip";
        public const string FulFilled = "FulFilled";
        public const string NotFulFilled = "NotFulFilled";
        public const string ReturnItems = "ReturnItems";
        private const string PlayerName = "PlayerName";
        private const string PlayerTier = "PlayerTier";
        private const string ExternalPlayerID = "ExternalPlayerID";
        private const string Drop_Ship = "Drop Ship";
        private const string Pick_Up = "Pick Up";
        private const string Not_fulfilled = "Not Fulfilled";
        private const string Fulfilled = "Fulfilled";
        private const string Identity = "ID";
        private const string BUCKET_VIEWS = "BucketsViews";
        long _propertyId = 0;
        IExclusionManager _exclusionManager;
        /// <summary>
        /// The badplayer
        /// </summary>
        private const string BADPLAYER = "BAD Player";

        private UC_X_OverrideType OverrideType
        {
            get { return (ViewState["OverrideType"] != null) ? (UC_X_OverrideType)ViewState["OverrideType"] : null; }
            set { ViewState["OverrideType"] = value; }
        }
        public long EventDefinitionId
        {
            get
            {
                return (ViewState[EventDefinitionID] != null) ? Convert.ToInt64(ViewState[EventDefinitionID]) : 0;
            }
            set
            {
                ViewState[EventDefinitionID] = value;
            }
        }

        protected long PlayerId = 0;

        public string UniversalPlayerId
        {
            get { return (ViewState[UniversalPlayerID] != null) ? Convert.ToString(ViewState[UniversalPlayerID]) : string.Empty; }
            set { ViewState[UniversalPlayerID] = value; }
        }

        private Dictionary<long, DateTime> RedeemedPrizes
        {
            get
            {
                return (ViewState[_RedeemedPrizes] != null)
                    ? (Dictionary<long, DateTime>)ViewState[_RedeemedPrizes]
                    : null;
            }
            set { ViewState[_RedeemedPrizes] = value; }
        }

        private List<EbBucketViewInfo> _bucketViewCollection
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
        #endregion

        #region Page ReturnPrizes
        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                #region Validate Permission against logged in USER

                if (Session[DEFAULT_PROP] != null)
                {
                    _propertyId = Convert.ToInt64(Session[DEFAULT_PROP]);
                }

                if (ViewState[PlayerID] != null)
                {
                    PlayerId = Convert.ToInt64(ViewState[PlayerID]);
                }

                if (this.ValidatePageOnInitialization("AWA_RETURNPRIZE", "RETURN PRIZE", ref _objGetSessionInfo, ref _objGroupPermission, CommonPopup))
                {


                    #endregion
                    if (!IsPostBack)
                    {
                        GetRedeemedPrizeReason();
                        DataSet dsConfig = ConfigDetailsDAL.GetConfigInfoByCode(CARD_SWIPE_SERVICE_URL);
                        if (dsConfig != null && dsConfig.Tables != null && dsConfig.Tables.Count > 0 && dsConfig.Tables[0].Rows != null && dsConfig.Tables[0].Rows.Count > 0 && dsConfig.Tables[0].Rows[0][CONFIGVAL1] != null)
                            ServiceURL.Value = dsConfig.Tables[0].Rows[0][CONFIGVAL1].ToString().TrimEnd(BACKSLASH) + CARD_SWIPE_SERVICE_URL_EXTENSION;


                        #region Reset Message Labels
                        lblReturnDetailMessage.Text = string.Empty;
                        #endregion
                        #region Bind Default Values
                        hidID.Value = "-1";
                        #endregion
                        #region Is PlayerId Request String
                        if (Convert.ToString(Request.QueryString["PlayerID"]) != string.Empty &&
                            Request.QueryString["PlayerID"] != null)
                        {
                            PlayerId = Convert.ToInt64(Request.QueryString["PlayerID"]);
                            MergeAccountEntryManager mae = new MergeAccountEntryManager();
                            txtPlayerId.Text = mae.GetPlayeUniversID_MergeInfo(PlayerId);
                            imgSearchPlayerEvents_OnClick(null, null);
                        }

                        #endregion
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "AwardReturnPrizes", ex.Message);
            }
        }
        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }
        /// <summary>
        /// Handles the OnClick event of the imgSearchPlayerEvents control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void imgSearchPlayerEvents_OnClick(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtPlayerId.Text))
                {
                    bool isParsed = false, _Archived = false;
                    bool isPlayerExist = false;
                    bool isCardSwipe = false;
                    string uvPlayerId = string.Empty, externalPlayerID = string.Empty;
                    uvPlayerId = Utitlity.StringModifier.AdjustUniversalPlayerIdLength(txtPlayerId.Text.Trim(), out externalPlayerID);
                    ViewState[ExternalPlayerID] = externalPlayerID;

                    uvPlayerId = txtPlayerId.Text = CardReader.GetUniversalPlayerID(Utitlity.StringModifier.DisplayPlayerID(uvPlayerId, externalPlayerID), CardTrack.Track2, out isParsed, out isCardSwipe);
                    ViewState[UniversalPlayerID] = uvPlayerId;

                    ResetControls(0);
                    long PlayerExists = _dalPrizeRedemption.GetPlayerByID(uvPlayerId);
                    if (isParsed && !string.IsNullOrEmpty(uvPlayerId) && PlayerExists > 0)
                    {
                        PlayerManager objPM = new PlayerManager();
                        _Archived = objPM.PlayerArchived(PlayerExists);
                        UniversalPlayerId = uvPlayerId;
                        if (_Archived)
                        {
                            ShowAlertMessage(FUNCTION_NOT_ALLOWED, false);
                            lstEvents.Items.Clear();
                            lstEvents.DataSource = null;
                            lstEvents.DataBind();
                        }
                        else
                        {
                            BindPlayerBasicDetails(uvPlayerId);
                            SearchReturnableEvent();
                            lblReturnDetailMessage.Text = string.Empty;
                            pnlPlayerDetailHeader.Visible = !isPlayerExist;
                        }
                    }
                    else
                    {
                        ResetControls(1);
                        string errorMsg = GlobalConstants.PlayerNotFound + '.';
                        if (isCardSwipe)
                            errorMsg = GlobalConstants.Invalid_CardSwipe_Error_Msg;


                        ShowAlertMessage(errorMsg, false);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());

            }
        }
        #endregion

        #region Custom Methods

        /// <summary>
        /// Resets the controls.
        /// </summary>
        /// <param name="resetLevel">The reset level.</param>
        private void ResetControls(int resetLevel)
        {
            //0=Partial, 1-Full
            EventDefinitionId = 0;
            RedeemedPrizes = null;
            txtFilter.Text = string.Empty;
            pnlReturnDetail.Visible = false;
            pnlButtons.Visible = false;
            grdReturnDetail.DataSource = null;
            grdReturnDetail.DataBind();
            if (resetLevel == 1)
            {
                lblPlayerName.Text = lblPlayerTier.Text = string.Empty;
                pnlPlayerDetailHeader.Visible = false;
                UniversalPlayerId = string.Empty;
                PlayerId = 0;
                txtPlayerId.Text = string.Empty;
                txtPlayerId.Focus();
                lstEvents.Items.Clear();
                lstEvents.DataSource = null;
                lstEvents.DataBind();
            }
        }

        /// <summary>
        /// Displays the return prizes.
        /// </summary>
        /// <param name="eventId">The event identifier.</param>
        private void DisplayReturnPrizes(long eventId, bool isShowPrizeExist = true)
        {
            try
            {

                var ds = _dal.GetRedeemedPrizesByPlayer(eventId, PlayerId);
                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    pnlButtons.Visible = true;
                    grdReturnDetail.DataSource = ds.Tables[0];
                    grdReturnDetail.DataBind();
                    grdReturnDetailPrint.DataSource = ds.Tables[0];
                    grdReturnDetailPrint.DataBind();
                    pnlReturnDetail.Visible = true;
                    btnPrintEvent.Enabled = true;
                }
                else
                {
                    pnlButtons.Visible = false;
                    grdReturnDetail.DataSource = null;
                    grdReturnDetail.DataBind();
                    grdReturnDetailPrint.DataSource = null;
                    grdReturnDetailPrint.DataBind();
                    btnPrintEvent.Enabled = true;
                    if (isShowPrizeExist)
                    {
                        ShowAlertMessage(Localize("PRIZES_NOT_EXISTS") + " " + lstEvents.SelectedItem.Text, true);
                    }
                }

                ManageButton();
                EnableButtonControls();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        /// <summary>
        /// Binds the player basic details.
        /// </summary>
        /// <param name="universalPlayerId">The universal player identifier.</param>
        private void BindPlayerBasicDetails(string universalPlayerId)
        {
            bool isVisible = false;
            var ds = _dalPrizeRedemption.GetPlayerInfo(universalPlayerId);
            if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                isVisible = true;
                lblPlayerName.Text = ds.Tables[0].Rows[0][PlayerName].ToString();
                lblPrintPlayerName.Text = ds.Tables[0].Rows[0][PlayerName].ToString();
                lblUniversalPlayerID.Text = universalPlayerId;
                lblPlayerTier.Text = ds.Tables[0].Rows[0][PlayerTier].ToString();
                PlayerId = Convert.ToInt64(ds.Tables[0].Rows[0]["PlayerID"].ToString());
                ViewState[PlayerID] = PlayerId;
            }

            pnlReturnDetail.Visible = isVisible;
            aShowBucketBalance.Visible = isVisible;
        }

        /// <summary>
        /// Gets the prize redemption details.
        /// </summary>
        /// <returns></returns>
        private List<PrizeRedemptionDetail> GetPrizeRedemptionDetails()
        {
            List<PrizeRedemptionDetail> prizeRedemptionDetails = new List<PrizeRedemptionDetail>();
            foreach (GridViewRow row in grdReturnDetail.Rows)
            {
                if (((CheckBox)row.FindControl("chkPrize")).Checked)
                {
                    PrizeRedemptionDetail prizeRedemptionDetail = new PrizeRedemptionDetail();
                    HiddenField hdnPrizeRedemptionId = row.FindControl("hdnPrizeRedemptionID") as HiddenField;
                    HiddenField prizeId = row.FindControl("hdnPrizeId") as HiddenField;
                    prizeRedemptionDetail.PrizeID = Convert.ToInt64(prizeId.Value);
                    prizeRedemptionDetail.PrizeRedemptionID = Convert.ToInt64(hdnPrizeRedemptionId.Value);
                    prizeRedemptionDetails.Add(prizeRedemptionDetail);
                }
            }
            return prizeRedemptionDetails;
        }

        /// <summary>
        /// Show alert message for error and success message
        /// </summary>
        /// <param name="msg"></param>
        /// <param name="isSuccess"></param>
        private void ShowAlertMessage(string msg, bool isSuccess)
        {
            string header = string.Empty;
            if (isSuccess)
            {
                header = Localize("ALERT");
            }
            else
            {
                header = Localize("ERROR");
            }
            lblAlertMessage.Text = msg;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "ShowAlertPopup", "ShowAlertPopup('" + header + "')", true);
            updAlertMessage.Update();
        }

        private void ShowAuthorizationPopup()
        {
            GetRedeemType();
            if (OverrideType.RequirePassword || OverrideType.RequirePlayerPIN)
            {
                DisplayAuthorization();
                ScriptManager.RegisterStartupScript(this, this.GetType(), "ShowAlertPopup", "ShowAuthorizationPopup()", true);
            }
            else
            {
                UpdateStatus_ReturnPrize();
            }

        }

        private void CloseAuthorizationPopup()
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "ShowAlertPopup", "CloseAuthorizationPopup()", true);
        }

        private void ShowReturnPrizeListPopup()
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "ShowAlertPopup", "ShowReturnPrizeListPopup()", true);

        }

        private void CloseReturnPrizeListPopup()
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "ShowAlertPopup", "CloseReturnPrizeListPopup()", true);
        }

        #endregion

        #region Custom Validation

        /// <summary>
        /// Determines whether the specified text box is required.
        /// </summary>
        /// <param name="textBox">The text box.</param>
        /// <param name="msg">The MSG.</param>
        /// <returns>
        ///   <c>true</c> if the specified text box is required; otherwise, <c>false</c>.
        /// </returns>
        private bool IsRequired(TextBox textBox, string msg)
        {
            if (string.IsNullOrEmpty(textBox.Text))
            {
                lblReturnDetailMessage.Text = msg + " Is Required";
                return true;
            }
            return false;
        }

        /// <summary>
        /// Determines whether [is valid date time] [the specified text box].
        /// </summary>
        /// <param name="textBox">The text box.</param>
        /// <param name="msg">The MSG.</param>
        /// <returns>
        ///   <c>true</c> if [is valid date time] [the specified text box]; otherwise, <c>false</c>.
        /// </returns>
        private bool IsValidDateTime(TextBox textBox, string msg)
        {
            DateTime value;
            if (!DateTime.TryParse(textBox.Text, out value))
            {
                lblReturnDetailMessage.Text = "Value in " + msg + " is Invalid";
                return true;
            }
            return false;
        }

        /// <summary>
        /// Determines whether [is valid long] [the specified text box].
        /// </summary>
        /// <param name="textBox">The text box.</param>
        /// <param name="msg">The MSG.</param>
        /// <returns>
        ///   <c>true</c> if [is valid long] [the specified text box]; otherwise, <c>false</c>.
        /// </returns>
        private bool IsValidLong(string textBox, string msg)
        {
            long value;
            if (!Int64.TryParse(textBox, out value))
            {
                lblReturnDetailMessage.Text = "Value in " + msg + " is Invalid";
                return true;
            }
            return false;
        }
        #endregion

        #region Search ReturnPrizes

        /// <summary>
        /// Handles the Click event of the btnApplyFilter control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnApplyFilter_Click(object sender, EventArgs e)
        {
            SearchReturnableEvent();
        }

        /// <summary>
        /// Searches the returnable event.
        /// </summary>
        private void SearchReturnableEvent()
        {
            try
            {
                var ds = _dal.GetPlayerRedeemedEvents(PlayerId);
                if (ds != null && ds.Tables.Count > 0)
                {
                    pnlPlayerDetailHeader.Visible = true;
                    lstEvents.DataSource =
                        ds.Tables[0].AsEnumerable()
                            .Where(x => x.Field<string>(NAME).ToLower().Contains(txtFilter.Text.Trim().ToLower()))
                            .AsDataView();

                    lstEvents.DataTextField = NAME;
                    lstEvents.DataValueField = Identity;
                    lstEvents.DataBind();
                }
                else
                {

                    pnlPlayerDetailHeader.Visible = false;
                    lstEvents.Items.Clear();
                    lstEvents.DataSource = null;
                    lstEvents.DataBind();
                }
                pnlButtons.Visible = false;
                pnlReturnDetail.Visible = false;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        /// <summary>
        /// BIND BUCKET VIEWS
        /// </summary>
        /// <param name="ddlBucketViews"></param>
        private string BindBucketViewName(int bucketViewId)
        {
            string bucketViewName = string.Empty;
            List<EbBucketViewInfo> extendedBucketViewList = BucketApiHandler.ApiAccess.GetAllBucketViews()
                                       ?.Where(x => (!x.PrimaryBucketViewId.HasValue || x.PrimaryBucketViewId == 0) &&
                                       !x.Name.Equals(AppConstants.SeededBucket_TierPoints, StringComparison.InvariantCulture) &&
                                       !x.Name.Equals(AppConstants.SeededBucket_UniversalPoints, StringComparison.InvariantCulture)
                                       )?.ToList();
            _bucketViewCollection = extendedBucketViewList;

            if (extendedBucketViewList != null && extendedBucketViewList.Any())
            {
                List<EbBucketViewInfo> lstValidBucketViews = ValidateBucketViews(extendedBucketViewList);
                bucketViewName = lstValidBucketViews.Where(x => x.Id.Equals(bucketViewId)).Select(x => x.Name).FirstOrDefault();
            }
            return bucketViewName;
        }

        private List<EbBucketViewInfo> ValidateBucketViews(List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> bucketViewsList)
        {
            // Get all active consolidatedbucketviews whoses ny one of the bucket is active/notstarted
            // Get active Defaultbucketviews who not part of consolidated bucket view and their bucket is on active/notstarted state

            List<EbBucketViewInfo> extendedBucketViewList = bucketViewsList;
            List<EbBucketInfo> bucketInfos = BucketApiHandler.ApiAccess.GetAllExtendedBuckets();
            Dictionary<int, List<int>> dictBucketViewBucketMapping = new Dictionary<int, List<int>>(); // bucketid, list<bucketViewid>
            Dictionary<int, bool> dictBucketStatus = new Dictionary<int, bool>(); // bucket and bucektstatus
            extendedBucketViewList = BucketViewHelper.FilterOutPointInTimeBucketViews(extendedBucketViewList);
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

        private List<long> GetAdGroupList()
        {
            List<long> groupList = new List<long>();
            SessionInfo objSessionInfo = new SessionInfo();
            List<ActiveDirectoryGroupInfo> adGroupList = new List<ActiveDirectoryGroupInfo>();
            objSessionInfo = (SessionInfo)Session[USER_SESSION_DATA];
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

        #endregion

        #region Cancel Return Prizes
        /// <summary>
        /// Handles the Click event of the btnCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            SearchReturnableEvent();
            lblReturnDetailMessage.Text = string.Empty;
        }
        #endregion

        #region Grid View Related ReturnPrizes and Custom Methods

        /// <summary>
        /// Handles the OnRowDataBound event of the grdReturnDetail control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="GridViewRowEventArgs" /> instance containing the event data.</param>
        protected void grdReturnDetail_OnRowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                string hdnBucketViewId = (e.Row.FindControl("hdnBucketViewId") as HiddenField).Value;
                Label lblBucketViewName = (e.Row.FindControl("lblBucketViewName") as Label);
                int bucketViewId = Convert.ToInt32(hdnBucketViewId);

                string bucketViewName = BindBucketViewName(bucketViewId);
                lblBucketViewName.Text = bucketViewName;
            }
        }


        /// <summary>
        /// Handles the OnLoad event of the imgBtn control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void imgBtn_OnLoad(object sender, EventArgs e)
        {
            var imgBtn = sender as Button;
            if (imgBtn != null)
            {
                switch (imgBtn.ID)
                {
                    case "imgBtnShippingCost":
                        imgBtn.Visible = _objGroupPermission.AWA_ADDSHIPPINGADDRESS;
                        if (_objGroupPermission.AWA_ADDSHIPPINGADDRESS) imgBtn.AddCssClass("bg-color");
                        break;
                    case "imgBtnSplitBox":
                        imgBtn.Visible = _objGroupPermission.AWA_SPLITAWARD;
                        if (_objGroupPermission.AWA_SPLITAWARD) imgBtn.AddCssClass("bg-color");
                        break;
                    case "imgBtnView":
                        break;
                }
            }
        }

        #endregion


        #region Button Events

        /// <summary>
        /// Handles the Click event of the btnUpdateDropShip control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnUpdateDropShip_Click(object sender, EventArgs e)
        {
            if (!IsPlayerInactive())
            {
                ViewState[EVENT_NAME] = DropShip;
                ShowAuthorizationPopup();
            }
        }

        /// <summary>
        /// Handles the Click event of the btnUpdatePickUp control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnUpdatePickUp_Click(object sender, EventArgs e)
        {
            if (!IsPlayerInactive())
            {
                ViewState[EVENT_NAME] = PickUp;
                ShowAuthorizationPopup();
            }
        }

        /// <summary>
        /// Handles the Click event of the btnUpdateFulFilled control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnUpdateFulFilled_Click(object sender, EventArgs e)
        {

            if (!IsPlayerInactive())
            {
                ViewState[EVENT_NAME] = FulFilled;
                ShowAuthorizationPopup();
            }

        }

        /// <summary>
        /// Handles the Click event of the btnUpdateNotFulFilled control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnUpdateNotFulFilled_Click(object sender, EventArgs e)
        {

            if (!IsPlayerInactive())
            {
                ViewState[EVENT_NAME] = NotFulFilled;
                ShowAuthorizationPopup();
            }
        }

        /// <summary>
        /// Handles the Click event of the btnReturn control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnReturn_Click(object sender, EventArgs e)
        {

            if (!IsPlayerInactive())
            {
                ViewState[EVENT_NAME] = ReturnItems;
                ShowAuthorizationPopup();
            }
        }

        /// <summary>
        /// Handles the Click event of the btnPrintEvent control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnPrintEvent_Click(object sender, EventArgs e)
        {

            ShowReturnPrizeListPopup();
        }

        /// <summary>
        /// Handles the Click event of the btnClosePopUp control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnClosePopUp_Click(object sender, EventArgs e)
        {
            CloseReturnPrizeListPopup();
        }

        #endregion

        #region Checked value from grid

        /// <summary>
        /// Handles the OnCheckedChanged event of the chkPrize control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void chkPrize_OnCheckedChanged(object sender, EventArgs e)
        {
            if (ViewState[PRIZE_LIST] != null)
            {
                prizelst = ViewState[PRIZE_LIST].ToString();
            }

            CheckBox checkbox = (CheckBox)sender;
            GridViewRow row = (GridViewRow)checkbox.NamingContainer;
            var value = grdReturnDetail.DataKeys[row.RowIndex].Value.ToString();

            if (checkbox.Checked == true)
            {
                prizelst += value + ",";
            }
            else
            {
                GetCheckedValues(value);
            }

            ViewState[PRIZE_LIST] = prizelst;
            ManageButton();
            getColumnValuesofGrid(sender);
        }

        /// <summary>
        /// Gets the checked values.
        /// </summary>
        /// <param name="value">The value.</param>
        private void GetCheckedValues(string value)
        {
            string[] prizeIDlst = prizelst.Split(',');
            string[] valuelst = value.Split(',');
            prizelst = string.Empty;
            foreach (var prizeID in prizeIDlst)
            {
                foreach (var values in valuelst)
                {
                    if (prizeID == (values))
                    {
                        if (!string.IsNullOrEmpty(prizeID))
                            prizeIDlst = prizeIDlst.Where(s => s != values).ToArray();
                    }
                }

            }
            foreach (var prizeID in prizeIDlst)
            {
                if (!string.IsNullOrEmpty(prizeID))
                    prizelst += prizeID + ",";
            }
        }

        /// <summary>
        /// Manages the button.
        /// </summary>
        protected void ManageButton()
        {
            try
            {
                bool anyChecked = false;
                bool hasNonReturnable = false;

                foreach (GridViewRow row in grdReturnDetail.Rows)
                {
                    CheckBox chk = (CheckBox)row.FindControl("chkPrize");

                    if (chk != null && chk.Checked)
                    {
                        anyChecked = true;

                        bool canReturn = Convert.ToBoolean(
                            grdReturnDetail.DataKeys[row.RowIndex].Values["CanReturn"]);

                        if (!canReturn)
                        {
                            hasNonReturnable = true;
                            break;
                        }
                    }
                }

                if (!anyChecked)
                {
                    btnReturn.Enabled = false;
                    btnReturn.ToolTip = "";
                }
                else if (hasNonReturnable)
                {
                    btnReturn.Enabled = false;
                    btnReturn.ToolTip = "One or more selected prizes are non-returnable.";
                }
                else
                {
                    btnReturn.Enabled = true;
                    btnReturn.ToolTip = "";
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        /// <summary>
        /// Gets the column valuesof grid.
        /// </summary>
        /// <param name="sender">The sender.</param>
        public void getColumnValuesofGrid(object sender)
        {
            string TypeText = string.Empty;
            string StatusText = string.Empty;
            EnableButtonControls();
            CheckBox checkbox = (CheckBox)sender;
            GridViewRow row = (GridViewRow)checkbox.NamingContainer;
            foreach (GridViewRow rw in grdReturnDetail.Rows)
            {
                CheckBox chkBx = (CheckBox)rw.FindControl("chkPrize");
                if (chkBx != null && chkBx.Checked)
                {
                    Label lblType = (Label)grdReturnDetail.Rows[rw.RowIndex].Cells[4].FindControl("lblFullfillmentType");
                    TypeText = lblType.Text;
                    Label lblStatus = (Label)grdReturnDetail.Rows[rw.RowIndex].Cells[5].FindControl("lblFulfillmentStatus");
                    StatusText = lblStatus.Text;
                    toggleButtonControls(TypeText, StatusText);
                }
            }

        }

        /// <summary>
        /// Toggles the button controls.
        /// </summary>
        /// <param name="TypeText">The type text.</param>
        /// <param name="StatusText">The status text.</param>
        public void toggleButtonControls(string TypeText, string StatusText)
        {
            // check the type of prize
            if (TypeText.Equals(Drop_Ship, StringComparison.InvariantCultureIgnoreCase))
            {
                btnUpdatePickUp.Enabled = true;
            }
            else if (TypeText.Equals(Pick_Up, StringComparison.InvariantCultureIgnoreCase))
            {
                btnUpdateDropShip.Enabled = true;
            }
            // check the status of prize
            if (StatusText.Equals(Not_fulfilled, StringComparison.InvariantCultureIgnoreCase))
            {
                btnUpdateFulFilled.Enabled = true;
            }
            else if (StatusText.Equals(Fulfilled, StringComparison.InvariantCultureIgnoreCase))
            {
                btnUpdateNotFulFilled.Enabled = true;
            }
        }


        /// <summary>
        /// Enables the button controls.
        /// </summary>
        public void EnableButtonControls()
        {
            bool isVisible = false;
            btnUpdateDropShip.Enabled = isVisible;
            btnUpdateFulFilled.Enabled = isVisible;
            btnUpdateNotFulFilled.Enabled = isVisible;
            btnUpdatePickUp.Enabled = isVisible;
        }
        #endregion

        #region Override Pop up

        /// <summary>
        /// Handles the OnOK event of the ucOverride1 control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ATI.Loyalty.WebApp.OverrideEventArgs" /> instance containing the event data.</param>
        protected void UpdateStatus_ReturnPrize()
        {
            try
            {
                if (ViewState[PRIZE_LIST] != null)
                    prizelst = ViewState[PRIZE_LIST].ToString().TrimEnd(',');

                string eventName = ViewState[EVENT_NAME].ToString();
                long propertyID = 0;
                string propertyName = "";
                int userid = (int)BucketApiHandler.SessionUserId;
                if (Session[DEFAULT_PROP] != null)
                {
                    PropertyDetailManager propertyDetailManager = new PropertyDetailManager();
                    propertyID = Convert.ToInt64(Session[DEFAULT_PROP]);

                    DataSet ds = propertyDetailManager.GetPropertyByPropID(propertyID);
                    propertyName = ds.Tables[0].Rows[0][1].ToString();
                }
                SessionInfo objSessionInfo;
                objSessionInfo = (SessionInfo)Session[UserSessionData];
                string strUserName = Convert.ToString(objSessionInfo.LoginName);

                if (eventName.Equals(DropShip, StringComparison.InvariantCultureIgnoreCase))
                {
                    _dal.UpdateDropShipType(prizelst, true);
                    ShowAlertMessage(Localize("FILFILLMENT_TYPE") + " " + Localize("UPDATE_SUCCESS"), true);

                }
                else if (eventName.Equals(PickUp, StringComparison.InvariantCultureIgnoreCase))
                {
                    _dal.UpdateDropShipType(prizelst, false);
                    ShowAlertMessage(Localize("FILFILLMENT_TYPE") + " " + Localize("UPDATE_SUCCESS"), true);
                }
                else if (eventName.Equals(FulFilled, StringComparison.InvariantCultureIgnoreCase))
                {
                    _dal.UpdateFulFilledStatus(prizelst, true);
                    ShowAlertMessage(Localize("FULFILLMENT_STATUS") + " " + Localize("UPDATE_SUCCESS"), true);
                }
                else if (eventName.Equals(NotFulFilled, StringComparison.InvariantCultureIgnoreCase))
                {
                    _dal.UpdateFulFilledStatus(prizelst, false);
                    ShowAlertMessage(Localize("FULFILLMENT_STATUS") + " " + Localize("UPDATE_SUCCESS"), true);
                }
                else if (eventName.Equals(ReturnItems, StringComparison.InvariantCultureIgnoreCase))
                {
                    string _errormessage = string.Empty;
                    _dal.InsertReturnPrize(prizelst, strUserName, propertyName, PlayerId, ref _errormessage);
                    if (string.IsNullOrEmpty(_errormessage))
                    {
                        // Call API for return prize                        
                        var result = BucketApiHandler.ApiAccess.ReturnPrize(prizelst, PlayerId, propertyID, userid, DateTime.Now);
                        if (!string.IsNullOrEmpty(result))
                        {
                            _errormessage = result;
                        }
                    }

                    var prizeRedemptionDetails = GetPrizeRedemptionDetails();
                    if (prizeRedemptionDetails != null)
                    {
                        foreach (var prizeRedeemDetail in prizeRedemptionDetails)
                        {
                            var prizeRedeemptionDetail = _dal.GetPrizeRedemptionDetailByPrizeRedeemID(prizeRedeemDetail.PrizeRedemptionID, prizeRedeemDetail.PrizeID);
                            var transactionIds = prizeRedeemptionDetail.Select(x => x.ReturnedTransactionID).Distinct();
                            foreach (var transactionId in transactionIds)
                            {
                                long? reasonId = string.IsNullOrWhiteSpace(ddlReason.SelectedValue) ? null : Convert.ToInt64(ddlReason.SelectedValue.ToString()) as Nullable<long>;
                                FormDAL.InsertOverridingLog(Request.UserHostAddress, TxtAuthComment.Text, _objGetSessionInfo.LoginName, _objGetSessionInfo.LoginName, string.Empty, string.Empty, PlayerId, propertyID, OverRideType.RedeemPrize, _objGetSessionInfo.LoginName, transactionId, reasonId, null);
                            }
                        }
                    }

                    if (string.IsNullOrEmpty(_errormessage))
                    {
                        ShowAlertMessage(Localize("PRIZE_RETURNED_SUCCESS"), true);
                    }
                    else
                    {
                        ShowAlertMessage(_errormessage, false);
                    }
                }

                ViewState[PRIZE_LIST] = string.Empty;
                if (!IsNullOrWhiteSpace(txtPlayerId.Text))
                {
                    DisplayReturnPrizes(EventDefinitionId, false);
                }

            }
            catch (Exception ex)
            {
                ShowAlertMessage(Localize("ERROR_LOG_DETAILS"), false);
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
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
            #region Validate Against Merge,DAP or Deceased
            bool isMerge = false;
            bool isDeceased = false;
            PlayerManager objPM = new PlayerManager();
            MergeAccountInquiryManager objMergeInquiryMgr = new MergeAccountInquiryManager();
            PlayerRestriction playerRestriction = PlayerRestriction(PlayerId, _propertyId, Restrictions.ReturnPrize, _objGroupPermission.DAPOVERRIDE);
            isDeceased = objPM.PlayerDeceased(PlayerId);
            isMerge = objMergeInquiryMgr.IsPlayerMergeVictim(PlayerId);

            if (isDeceased || isMerge || playerRestriction.IsRestricted)
            {
                ShowInactivePlayerModal(playerRestriction, isMerge, isDeceased, Globalize("Alert"));
            }

            return isDeceased || isMerge || playerRestriction.IsRestricted;
            #endregion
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
        private void ShowInactivePlayerModal(PlayerRestriction playerRestriction, bool merged, bool deceased, string header)
        {
            string message = string.Empty;
            if (merged || deceased)
            {
                message = GlobalConstants.FUNCTIONNOTALLOWED;
            }
            else if (playerRestriction.IsRestricted)
            {
                message = string.Format(GlobalConstants.CONFIGURABLE_EXCLUSION_MESSAGE, playerRestriction.ExclusionPlan != null ? playerRestriction.ExclusionPlan.ExclusionPlanName : string.Empty);
            }
            message = message.Replace(GlobalConstants.SINGLE_QUOTE, GlobalConstants.REPLACE_SINGLE_QUOTE);
            string method = string.Format(GlobalConstants.INACTIVE_PLAYER_ERROR_MODAL, header, message);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), header, method, true);
        }
        #endregion

        protected void lstEvents_SelectedIndexChanged1(object sender, EventArgs e)
        {
            long eventId;
            var selectedID = lstEvents.SelectedValue;
            lblPrintEventName.Text = lstEvents.SelectedItem.Text;
            Int64.TryParse(selectedID, out eventId);
            EventDefinitionId = eventId;
            DisplayReturnPrizes(eventId);
        }

        protected void btnValidateCancel_Click(object sender, EventArgs e)
        {
            CloseAuthorizationPopup();
        }

        protected void btnValidateOK_Click(object sender, EventArgs e)
        {
            try
            {
                lblError.Text = string.Empty;
                if (OverrideType.RequirePassword && TxtAuthorisationPwd.Text == string.Empty)
                {
                    lblError.Text = Localize("ENTER_PASSWORD");
                }
                else if (OverrideType.RequireReason && (ddlReason.SelectedIndex == -1 || ddlReason.SelectedIndex == 0))
                {
                    lblError.Text = Localize("SELECT_REASON");
                }
                else if (OverrideType.RequireComment && TxtAuthComment.Text.Trim() == string.Empty)
                {
                    lblError.Text = Localize("ENTER_COMMENT");
                }
                else if (OverrideType.RequirePlayerPIN && txtPin.Text.Trim() == string.Empty)
                {
                    lblError.Text = Localize("ENTER_PIN");
                }
                else //all values available..proceed with login
                {
                    if (OverrideType.RequirePlayerPIN)
                    {
                        ValidatePlayerPin();
                    }
                    if (string.IsNullOrEmpty(lblError.Text) && OverrideType.RequirePassword && (OverrideType.RequirePassword && TxtAuthorisationPwd.Text != string.Empty))
                    {
                        GetUsers();
                    }

                }

                if (!string.IsNullOrEmpty(lblError.Text))
                {
                    ShowAuthorizationPopup();
                }
                else
                {
                    UpdateStatus_ReturnPrize(); // When we don't need to validate password.
                    lblError.Text = string.Empty;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private void ValidatePlayerPin()
        {
            try
            {
                ATI.Loyalty.PlayerPin.PlayerPin objPin = new ATI.Loyalty.PlayerPin.PlayerPin()
                {
                    ConnectionString = ConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ToString(),
                    PlayerID = PlayerId,
                    EncryptionKey = StaticGlobalInfo.objConfigInfo.EncryptionKey
                };
                objPin.GetPin();

                SessionInfo objSessionInfo = (SessionInfo)Session[GlobalConstants.USERSESSIONDATA];
                long propertyID = 1;
                if (Session[GlobalConstants.DEFAULTPROP] != null)
                    propertyID = Convert.ToInt64(Session[GlobalConstants.DEFAULTPROP]);
                if (objPin.LastLockedDateTime != null)
                {
                    lblError.Text = GlobalConstants.LOCKED_PIN;
                }
                else if (txtPin.Text.Trim() == objPin.Pin)
                {
                    lblError.Text = string.Empty;
                    if (objPin.BadPinCount > 0)
                    {
                        PlayerPinDAL.UpdateBadPinCount(objPin.PinID, UniversalPlayerId, objSessionInfo.LoginName, 0, propertyID, GlobalConstants.OasisLoyaltyApp, objSessionInfo.LoginName);
                    }
                }
                else if (txtPin.Text.Trim() != objPin.Pin)
                {
                    lblError.Text = GlobalConstants.INVALID_PIN;

                    #region Bad Pin Update
                    ConfigInfo badPin = ConfigDetailsDAL.Get(GlobalConstants.BADPINVALIDATELIMIT);
                    objPin.BadPinCount++;
                    PlayerPinDAL.UpdateBadPinCount(objPin.PinID, UniversalPlayerId, objSessionInfo.LoginName, objPin.BadPinCount, propertyID, GlobalConstants.OasisLoyaltyApp, objSessionInfo.LoginName);
                    if (objPin.BadPinCount >= badPin.BadPinLimitValidate)
                    {
                        List<TypeInfo> lstTransType = PlayerPinDAL.GetType(GlobalConstants.UNIVERSEPINUPDATE);
                        List<TypeInfo> lstUniverseProp = PlayerPinDAL.GetUniversePropCode(true);
                        DataSet dsTransaction = null;
                        ConfigInfo objInfo = null;
                        int PlayerMode = 0;
                        objInfo = ConfigDetailsDAL.Get(GlobalConstants.LAWS_ENGINE_TOTAL_PLAYERMOD);
                        if (objInfo != null)
                        {
                            PlayerMode = (int)objPin.PlayerID % objInfo.PATRONLOGIX_ENGINE_PLAYERMOD;
                        }

                        if (lstTransType.Count > 0 && lstUniverseProp.Count > 0)
                        {
                            PropertyDetailManager _propertyDetailManager = new PropertyDetailManager();
                            DataSet ds = _propertyDetailManager.GetPropertyByPropID(lstUniverseProp[0].ln_Value);
                            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                            {
                                dsTransaction = PlayerPinDAL.TransactionInsert(DateTime.Now.Ticks, lstUniverseProp[0].ln_Value, objPin.PlayerID, PlayerMode, GlobalConstants.MESSAGEVERSION, GlobalConstants.UNIVERSEPINUPDATE, GlobalConstants.UNIVERSE, UniversalPlayerId, Convert.ToString(ds.Tables[0].Rows[0][GlobalConstants.CORPPROP]), lstTransType[0].Value);
                            }
                        }
                    }

                    #endregion
                }

            }
            catch (Exception ex)
            {

                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                // Close Pin Validate                  
            }

        }

        /// <summary>
        /// BIND REDEEMED PRIZE REASONS
        /// </summary>
        private void GetRedeemedPrizeReason()
        {
            try
            {
                DataSet dsOffer = new DataSet();
                dsOffer = objPlayerManager.GetOverrideReasons((long)OverRideType.ManageRedeemedPrizes);

                if (dsOffer != null && dsOffer.Tables[0].Rows.Count > 0)
                {
                    ddlReason.DataTextField = "OverrideReason";
                    ddlReason.DataValueField = "ID";
                    ddlReason.DataSource = dsOffer;
                    ddlReason.DataBind();
                    ddlReason.Items.Insert(0, new ListItem(Localize("SELECT_DDL"), "0"));
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());

            }
        }

        private void DisplayAuthorization()
        {
            if (OverrideType != null)
            {
                UC_X_OverrideType ObjOverrideType = OverrideType;
                dvPassword.Visible = ObjOverrideType.ShowPassword;
                dvReason.Visible = ObjOverrideType.ShowReason;
                dvComment.Visible = ObjOverrideType.ShowComment;
                PasswordRequired.Visible = ObjOverrideType.RequirePassword;
                ReasonRequired.Visible = ObjOverrideType.RequireReason;
                CommentRequired.Visible = ObjOverrideType.RequireComment;
                dvPlayerPin.Visible = ObjOverrideType.ShowPlayerPIN;
            }

            txtPin.Text = string.Empty;
            TxtAuthComment.Text = string.Empty;
            TxtAuthorisationPwd.Text = string.Empty;
        }

        /// <summary>
        /// Gets the type of the redeem.
        /// </summary>
        public void GetRedeemType()
        {
            long type = 0;
            OverrideDAL dal = new OverrideDAL();
            type = (long)OverRideType.ManageRedeemedPrizes;


            List<UC_X_OverrideType> overrideTypeList = dal.GetUC_X_OverrideTypeList(type);
            overrideType = overrideTypeList != null && overrideTypeList.Count > 0 ?
                                overrideTypeList[0] :
                                new UC_X_OverrideType()
                                {
                                    ShowComment = true,
                                    ShowPassword = true,
                                    ShowReason = true,
                                    RequireComment = true,
                                    RequirePassword = true,
                                    RequireReason = true,
                                    RequirePlayerPIN = false
                                };
            OverrideType = overrideType;
            foreach (GridViewRow row in grdReturnDetail.Rows)
            {
                var chkPrize = row.FindControl("chkPrize") as CheckBox;
                var hdnPinRequired = row.FindControl("hdnPinRequired") as HiddenField;
                bool isPinValidate = hdnPinRequired.Value.Equals("TRUE", StringComparison.InvariantCultureIgnoreCase);
                if (chkPrize.Checked && isPinValidate)
                {
                    OverrideType.RequirePlayerPIN = isPinValidate;
                    OverrideType.ShowPlayerPIN = isPinValidate;
                    break;
                }
                else
                {
                    OverrideType.RequirePlayerPIN = false;
                    OverrideType.ShowPlayerPIN = false;
                }
            }



        }
        private void GetUsers()
        {
            string lstrDeviceIP = base.Context.Request.UserHostAddress;

            lblError.Text = string.Empty;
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
                GetActiveDirectoryUsers(objUserSessionInfo);
            }
            catch (Exception ex)
            {
                lblError.Text = Localize("INVALID_PASSWORD");
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }
        private void GetActiveDirectoryUsers(UserSessionInfo objUserSessionInfo)
        {

            string domainName = string.Empty;
            string error = string.Empty;
            try
            {
                LoginManager objLoginManager = new LoginManager();

                #region GET ActiveDirectoryGroups
                domainName = objUserSessionInfo.ADGroupName;
                ADConfigSettingsInfo objConfigDetails = objLoginManager.getADSettingsDetails(domainName);
                List<ActiveDirectoryGroupInfo> lstActiveDirGrpInfo = new List<ActiveDirectoryGroupInfo>();
                lstActiveDirGrpInfo = objLoginManager.getADUserGroup(objConfigDetails, objUserSessionInfo.Userid, TxtAuthorisationPwd.Text.Trim()); //GETTING ACTIVE DIRECTORY GROUP INFO
                #endregion

                if (!(lstActiveDirGrpInfo != null && lstActiveDirGrpInfo.Count > 0))
                {
                    lblError.Text = Localize("INVALID_PASSWORD");
                }

            }
            catch (Exception ex)
            {
                lblError.Text = Localize("INVALID_PASSWORD");
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }

        }
        protected void grdReturnDetailPrint_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                string hdnBucketViewId = (e.Row.FindControl("hdnBucketViewId") as HiddenField).Value;
                Label lblBucketViewName = (e.Row.FindControl("lblBucketViewName") as Label);
                int bucketViewId = Convert.ToInt32(hdnBucketViewId);

                string bucketViewName = BindBucketViewName(bucketViewId);
                lblBucketViewName.Text = bucketViewName;
            }
        }
    }
}

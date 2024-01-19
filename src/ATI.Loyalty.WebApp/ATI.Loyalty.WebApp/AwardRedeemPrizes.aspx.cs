using Ati.Buckets.Models.BO.Transactions;
using Ati.Buckets.Models.Enums;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Common.Business.Manager.Class;
using ATI.Loyalty.Common.Business.Manager.Interface;
using ATI.Loyalty.Common.Business.System.Configuration;
using ATI.Loyalty.Common.Business.Utilities.TimeZoneWrapper;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Enum;
using ATI.Loyalty.Common.Shared.Helpers;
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
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.WebControls;
using EbBucketInfo = Ati.Buckets.Models.BO.BucketStore.BucketInfo;
using EbBucketViewInfo = Ati.Buckets.Models.BO.BucketView.BucketViewInfo;
using TypeInfo = ATI.Loyalty.WebApp.Entity.TypeInfo;
using ATI.Loyalty.Common.Sql;

namespace ATI.Loyalty.WebApp
{
    public partial class AwardRedeemPrizes : BasePage
    {
        #region Variable Declaration

        SessionInfo _objGetSessionInfo;
        GroupPermissionInfo _objGroupPermission;
        readonly PrizeRedemptionDAL _dal = new PrizeRedemptionDAL();
        readonly AwardPrizeReturnDAL _awardPrizeDal = new AwardPrizeReturnDAL();
        readonly DoormanDAL _doormanDal = new DoormanDAL(new SqlDbConnectFactory(ConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ToString()));
        protected DataRow dsRedeem;
        UC_X_OverrideType overrideType = new UC_X_OverrideType();
        IExclusionManager _exclusionManager;
        ITimeZoneWrapper _timeZoneWrapper = null;
        long _propertyId = 0;
        protected long PlayerId = 0;

        #endregion

        #region Constants
        private const string DEFAULT_PROP = "DefaultProp";
        private const string REDEMPTION = "Redemption";
        private const string FUNCTION_NOT_ALLOWED = "Function not allowed due to account status.";
        private const string EMPTY_STRING = "";
        private const string AWARD_REDEEM_PRIZES = "AwardRedeemPrizes";
        private const string SEARCH_PLAYER_CLICK = "imgSearchPlayerEvents_OnClick";
        private const string CARD_SWIPE_SERVICE_URL = "TokenworksCardReaderServiceUrl";
        private const string CONFIGVAL1 = "ConfigValue1";
        private const string CARD_SWIPE_SERVICE_URL_EXTENSION = "/CardService";
        private const char BACKSLASH = '/';
        private const string EventDefinitionID = "EventDefinitionID";
        private const string PlayerID = "PlayerId";
        private const string UNIVERAL_PLAYER_ID = "UniversalPlayerId";
        private const string PRIZE_REDEMPTION_DETAILS = "PrizeRedemptionDetails";
        private const string PRIZE_REDEMPTION_SPLITS = "PrizeRedemptionSplits";
        private const string EXCEPTION_PAIRS = "ExceptionPairs";
        private const string INDEX = "Index";
        private const string IS_PIN_VALID = "IsPinValid";
        private const string PRIZE_REDEMPTION = "PrizeRedemption";
        private const string BUCKET_VIEWS = "BucketsViews";
        private const string EVENT_NAME = "EventName";
        private const string EVENT_ID = "EventID";
        private const string USER_SESSION_DATA = "UserSessionData";
        private const string GROUPPERMISSIONS = "GROUPPERMISSIONS";
        private const string DEFAULT_PROPERTY = "DefaultProp";
        private const string XML = "XML";
        private const string PROP_BUCKETVIEW_BALANCE = "propertyBucketViewBalance";
        private const string MAX_TRANS_REDEMPTION_LIMIT_REACHED = "Max Single Transaction Redemption Limit Reached";
        private const string MIN_TRANS_REDEMPTION_LIMIT_NOT_MET = "Min Single Transaction Redemption Limit Not Met";
        private const string MAX_DAILY_REDEMPTION_LIMIT_REACHED = "Max Daily Redemption Limit Reached";
        #endregion

        #region Properties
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

        public string UniversalPlayerId
        {
            get { return (ViewState[UNIVERAL_PLAYER_ID] != null) ? Convert.ToString(ViewState[UNIVERAL_PLAYER_ID]) : string.Empty; }
            set { ViewState[UNIVERAL_PLAYER_ID] = value; }
        }

        public Dictionary<long, PrizeRedemptionDetail> PrizeRedemptionDetails
        {
            get
            {
                return (ViewState[PRIZE_REDEMPTION_DETAILS] != null)
                    ? (Dictionary<long, PrizeRedemptionDetail>)ViewState[PRIZE_REDEMPTION_DETAILS]
                    : null;
            }
            set
            {
                ViewState[PRIZE_REDEMPTION_DETAILS] = value;
            }
        }

        public Dictionary<long, List<PrizeRedemptionDetailSplit>> PrizeRedemptionSplits
        {
            get
            {
                return (ViewState[PRIZE_REDEMPTION_SPLITS] != null)
                    ? (Dictionary<long, List<PrizeRedemptionDetailSplit>>)ViewState[PRIZE_REDEMPTION_SPLITS]
                    : null;
            }
            set
            {
                ViewState[PRIZE_REDEMPTION_SPLITS] = value;
            }
        }

        private List<KeyValuePair<string, string>> ExceptionPairs
        {
            get
            {
                return (ViewState[EXCEPTION_PAIRS] != null)
                    ? (List<KeyValuePair<string, string>>)ViewState[EXCEPTION_PAIRS]
                    : null;
            }
            set { ViewState[EXCEPTION_PAIRS] = value; }
        }

        public int Index
        {
            get { return (ViewState[INDEX] != null) ? (int)ViewState[INDEX] : 0; }
            set { ViewState[INDEX] = value; }
        }

        public bool IsPinValid
        {
            get { return (ViewState[IS_PIN_VALID] != null) ? (bool)ViewState[IS_PIN_VALID] : false; }
            set { ViewState[IS_PIN_VALID] = value; }
        }

        public PrizeRedemption PrizeRedemption
        {
            get { return (ViewState[PRIZE_REDEMPTION] != null) ? (PrizeRedemption)ViewState[PRIZE_REDEMPTION] : new PrizeRedemption(); }
            set { ViewState[PRIZE_REDEMPTION] = value; }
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

        private List<BucketViewPropertyBucketBalance> _propertyBucketViewBalance
        {
            get => (ViewState[PROP_BUCKETVIEW_BALANCE] != null)
                    ? (List<BucketViewPropertyBucketBalance>)ViewState[PROP_BUCKETVIEW_BALANCE]
                    : null;
            set => ViewState[PROP_BUCKETVIEW_BALANCE] = value;
        }

        #endregion

        #region Page Events

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                #region Validate Permission against logged in USER				
                _objGetSessionInfo = new SessionInfo();
                if (Session[USER_SESSION_DATA] != null)
                {
                    _objGetSessionInfo = (SessionInfo)Session[USER_SESSION_DATA];
                }
                if (Session[USER_SESSION_DATA] != null)
                {
                    _objGroupPermission = (GroupPermissionInfo)Session[GROUPPERMISSIONS];
                }
                if (Session[DEFAULT_PROP] != null)
                {
                    _propertyId = Convert.ToInt64(Session[DEFAULT_PROP]);
                }
                if (_objGroupPermission.AWA_REDEEMPRIZES == false)
                {
                    txtPlayerId.Enabled = false;
                    imgSearchPlayerEvents.Enabled = false;
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), Localize("AWARD_REDEEM_PRIZES"), "PumaMessage('" + Localize("USER_NOT_AUTHORIZED") + "', 'Award Redeem Prizes');", true);
                    return;
                }

                if (ViewState[PlayerID] != null)
                {
                    PlayerId = Convert.ToInt64(ViewState[PlayerID]);
                }

                #endregion
                BindBucketBalanceByProperty();
                if (!IsPostBack)
                {
                    DataSet dsConfig = ConfigDetailsDAL.GetConfigInfoByCode(CARD_SWIPE_SERVICE_URL);
                    if (dsConfig != null && dsConfig.Tables != null && dsConfig.Tables.Count > 0 && dsConfig.Tables[0].Rows != null && dsConfig.Tables[0].Rows.Count > 0 && dsConfig.Tables[0].Rows[0][CONFIGVAL1] != null)
                        ServiceURL.Value = dsConfig.Tables[0].Rows[0][CONFIGVAL1].ToString().TrimEnd(BACKSLASH) + CARD_SWIPE_SERVICE_URL_EXTENSION;

                    GetRedeemedPrizeReason();

                    #region Bind Default Values                    
                    pnlRedeemDetail.Visible = false;
                    hidID.Value = "-1";
                    #endregion

                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }


        #endregion

        #region Custom Methods

        private void ResetControls(int resetLevel)
        {
            //0=Partial, 1-Full
            EventDefinitionId = 0;
            txtFilter.Text = string.Empty;
            pnlRedeemDetail.Visible = pnlRedeemBtn.Visible = false;
            grdRedeemDetail.DataSource = null;
            grdRedeemDetail.DataBind();

            if (resetLevel == 1)
            {
                UniversalPlayerId = string.Empty;
                PlayerId = 0;
                lstEvents.Items.Clear();
                lstEvents.DataSource = null;
                lstEvents.DataBind();
                txtPlayerId.Text = string.Empty;
                txtPlayerId.Focus();
                pnlPlayerDetailHeader.Visible = false;
                lblPlayerName.Text = string.Empty;
                lblPlayerTier.Text = string.Empty;
            }
        }

        /// <summary>
        /// Display redeemed prizes list
        /// </summary>
        /// <param name="eventId"></param>
        /// <param name="universalPlayerId"></param>
        private void DisplayRedeemPrizes(long eventId, string universalPlayerId)
        {
            try
            {
                bool isPrizesExist = false;
                Session[universalPlayerId] = universalPlayerId;
                var ds = _dal.GetEventPrizesByPlayer(eventId, universalPlayerId, _propertyId, _objGroupPermission.DAPOVERRIDE);
                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    pnlRedeemDetail.Visible = !isPrizesExist;
                    pnlRedeemBtn.Visible = !isPrizesExist;
                    hidTotalPointsToRedeem.Value = txtTotalPointsRedeemed.Text = "0";
                    dsRedeem = ds.Tables[0].Rows[0];
                    grdRedeemDetail.DataSource = ds.Tables[0];
                    grdRedeemDetail.DataBind();
                    hidEventName.Value = Convert.ToString(dsRedeem[11]);
                }
                else
                {
                    pnlRedeemDetail.Visible = isPrizesExist;
                    pnlRedeemBtn.Visible = isPrizesExist;
                    ShowAlertMessage(Localize("PLAYER_IS_NOT_PARTICIPANT"), isPrizesExist);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        /// <summary>
        /// Display player details
        /// </summary>
        /// <param name="universalPlayerId"></param>
        private void BindPlayerBasicDetails(string universalPlayerId)
        {
            bool isVisible = false;
            var ds = _dal.GetPlayerInfo(universalPlayerId);
            if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                isVisible = true;
                decimal compValue;
                PlayerId = Convert.ToInt64(ds.Tables[0].Rows[0]["PlayerID"]);
                lblPlayerName.Text = ds.Tables[0].Rows[0]["PlayerName"].ToString();
                lblPlayerTier.Text = ds.Tables[0].Rows[0]["PlayerTier"].ToString();
                compValue = 0;
                Decimal.TryParse(ds.Tables[0].Rows[0]["HALoGiftPointsValue"].ToString(), out compValue);
                ViewState[PlayerID] = PlayerId;
            }

            pnlPlayerDetailHeader.Visible = isVisible;
            aShowBucketBalance.Visible = isVisible;
        }

        /// <summary>
        /// Bind Players Event list
        /// </summary>
        /// <param name="universalPlayerId"></param>
        private void BindPlayerEvents(string universalPlayerId)
        {
            BindBucketBalanceByProperty(isForceLoad : true);
            var ds = _dal.GetPlayerEvents(universalPlayerId);
            if (ds != null && ds.Tables.Count > 0)
            {
                if (ds != null && ds.Tables.Count > 0)
                {
                    lstEvents.DataSource =
                        ds.Tables[0].AsEnumerable()
                            .Where(x => x.Field<string>(EVENT_NAME).ToLower().Contains(txtFilter.Text.Trim().ToLower()))
                            .AsDataView();
                    lstEvents.DataTextField = EVENT_NAME;
                    lstEvents.DataValueField = EVENT_ID;
                    lstEvents.DataBind();
                }
            }
            else
            {
                lstEvents.Items.Clear();
                lstEvents.DataSource = null;
                lstEvents.DataBind();
            }
        }

        private List<PrizeRedemptionDetail> GetRedemptionDetails()
        {
            var redemptionDetails = (from GridViewRow row in grdRedeemDetail.Rows
                                     where
                                         row.RowType == DataControlRowType.DataRow
                                     let hidNoCharge = row.FindControl("hidNoCharge") as HiddenField
                                     let txtQuantity = row.FindControl("txtQuantity") as TextBox
                                     let txtPrizeName = row.FindControl("txtPrizeName") as Label
                                     let txtFulfillmentCode = row.FindControl("txtFulfillmentCode") as Label
                                     let hdnPinValidate = row.FindControl("hdnPinValidate") as HiddenField
                                     let hidCost = row.FindControl("hidCost") as HiddenField
                                     let txtCost = row.FindControl("txtCost") as TextBox
                                     let ddlBucketType = row.FindControl("ddlBucketView") as DropDownList
                                     where
                                         hidNoCharge != null && hidCost != null && hidTotalPointsToRedeem != null && txtQuantity != null &&
                                         !string.IsNullOrEmpty(txtQuantity.Text) && Convert.ToInt64(txtQuantity.Text) > 0
                                     let grdRedeemValue = grdRedeemDetail.DataKeys[row.RowIndex]
                                     where grdRedeemValue != null
                                     let orderedDictionary = grdRedeemValue.Values
                                     where orderedDictionary != null
                                     select new PrizeRedemptionDetail
                                     {
                                         IsPinValidationRequired = Convert.ToBoolean(hdnPinValidate.Value),
                                         Address1 = string.Empty,
                                         Address2 = string.Empty,
                                         Address3 = string.Empty,
                                         BucketViewID = Convert.ToInt16(ddlBucketType.SelectedValue),
                                         City = string.Empty,
                                         Country = string.Empty,
                                         CreatedBy = _objGetSessionInfo.LoginName,
                                         IsChargable = !Convert.ToBoolean(Convert.ToInt32(hidNoCharge.Value)),
                                         IsDropshipable = (Convert.ToString(orderedDictionary[6]) != "N"),
                                         Quantity = Convert.ToInt32(txtQuantity.Text),
                                         CreatedDate = DateTime.Now,
                                         Email = string.Empty,
                                         PhoneNumber = string.Empty,
                                         PostalCode = string.Empty,
                                         PrizeName = txtPrizeName.Text,
                                         PrizeID = Convert.ToInt64(orderedDictionary[1]),
                                         PrizeSplit =
                                             PrizeRedemptionSplits != null &&
                                             PrizeRedemptionSplits.ContainsKey(
                                                 Convert.ToInt64(orderedDictionary[1])),
                                         RedemptionAmount = (txtFulfillmentCode.Text == "O" ? Convert.ToDecimal(txtCost.Text) : Convert.ToDecimal(hidCost.Value)),
                                         FulFillmentCode = txtFulfillmentCode.Text,
                                         State = string.Empty,
                                         EventDefinitionPrizeID = Convert.ToInt64(orderedDictionary[0]),
                                         SplitValues = string.Join(",", ((PrizeRedemptionSplits != null && PrizeRedemptionSplits.ContainsKey(Convert.ToInt64(orderedDictionary[1])))
                                                 ? GetRedemptionSplits(Convert.ToInt64(orderedDictionary[1]))
                                                 : new List<PrizeRedemptionDetailSplit>()).Select(x => x.SplitAmount.ToString()))

                                     }).ToList();
            var tempList = new List<PrizeRedemptionDetail>();
            redemptionDetails.ForEach(x =>
            {
                if (PrizeRedemptionDetails != null && PrizeRedemptionDetails.ContainsKey(x.PrizeID))
                {
                    PrizeRedemptionDetail _objPrizeRedemptionDetail = new PrizeRedemptionDetail();
                    _objPrizeRedemptionDetail.ID = PrizeRedemptionDetails[x.PrizeID].ID;
                    _objPrizeRedemptionDetail.EventDefinitionPrizeID = x.EventDefinitionPrizeID;
                    _objPrizeRedemptionDetail.PrizeRedemptionID = PrizeRedemptionDetails[x.PrizeID].PrizeRedemptionID;
                    _objPrizeRedemptionDetail.PrizeID = PrizeRedemptionDetails[x.PrizeID].PrizeID;
                    _objPrizeRedemptionDetail.PrizeName = PrizeRedemptionDetails[x.PrizeID].PrizeName;
                    _objPrizeRedemptionDetail.PrizeSplit = PrizeRedemptionDetails[x.PrizeID].PrizeSplit;
                    _objPrizeRedemptionDetail.RedemptionAmount = x.RedemptionAmount;
                    _objPrizeRedemptionDetail.BucketViewID = x.BucketViewID;
                    _objPrizeRedemptionDetail.Quantity = x.Quantity;
                    _objPrizeRedemptionDetail.Address1 = PrizeRedemptionDetails[x.PrizeID].Address1;
                    _objPrizeRedemptionDetail.Address2 = PrizeRedemptionDetails[x.PrizeID].Address2;
                    _objPrizeRedemptionDetail.Address3 = PrizeRedemptionDetails[x.PrizeID].Address3;
                    _objPrizeRedemptionDetail.City = PrizeRedemptionDetails[x.PrizeID].City;
                    _objPrizeRedemptionDetail.State = PrizeRedemptionDetails[x.PrizeID].State;
                    _objPrizeRedemptionDetail.PostalCode = PrizeRedemptionDetails[x.PrizeID].PostalCode;
                    _objPrizeRedemptionDetail.Country = PrizeRedemptionDetails[x.PrizeID].Country;
                    _objPrizeRedemptionDetail.PhoneNumber = PrizeRedemptionDetails[x.PrizeID].PhoneNumber;
                    _objPrizeRedemptionDetail.Email = PrizeRedemptionDetails[x.PrizeID].Email;
                    _objPrizeRedemptionDetail.CreatedBy = PrizeRedemptionDetails[x.PrizeID].CreatedBy;
                    _objPrizeRedemptionDetail.CreatedDate = PrizeRedemptionDetails[x.PrizeID].CreatedDate;
                    _objPrizeRedemptionDetail.Updatedby = PrizeRedemptionDetails[x.PrizeID].Updatedby;
                    _objPrizeRedemptionDetail.UpdatedDate = PrizeRedemptionDetails[x.PrizeID].UpdatedDate;
                    _objPrizeRedemptionDetail.Returned = PrizeRedemptionDetails[x.PrizeID].Returned;
                    _objPrizeRedemptionDetail.ReturnedDate = PrizeRedemptionDetails[x.PrizeID].ReturnedDate;
                    _objPrizeRedemptionDetail.ReturnedBy = PrizeRedemptionDetails[x.PrizeID].ReturnedBy;
                    _objPrizeRedemptionDetail.ReturnedLocation = PrizeRedemptionDetails[x.PrizeID].ReturnedLocation;
                    _objPrizeRedemptionDetail.IsChargable = x.IsChargable;
                    _objPrizeRedemptionDetail.IsDropshipable = x.IsDropshipable;
                    _objPrizeRedemptionDetail.SplitValues = x.SplitValues;
                    tempList.Add(_objPrizeRedemptionDetail);

                }
                else
                {
                    tempList.Add(x);
                }
            });

            return tempList;
        }

        private void CalculateTotalRedeemPoint()
        {
            decimal totalRedeemAmount = 0;

            foreach (GridViewRow row in grdRedeemDetail.Rows)
            {
                var hidNoCharge = row.FindControl("hidNoCharge") as HiddenField;
                var txtQuantity = row.FindControl("txtQuantity") as TextBox;
                var hidCost = row.FindControl("hidCost") as HiddenField;
                var txtFulfillmentCode = row.FindControl("txtFulfillmentCode") as Label;
                var txtCost = row.FindControl("txtCost") as TextBox;

                bool isChargable = hidNoCharge.Value == "1" ? false : true;
                int quantity;
                decimal hdnCost;
                decimal txtCostValue;
                decimal redeemableAmount = 0;

                Int32.TryParse(txtQuantity.Text, out quantity);
                decimal.TryParse(txtCost.Text, out txtCostValue);
                decimal.TryParse(hidCost.Value, out hdnCost);

                if (isChargable && quantity > 0)
                {
                    redeemableAmount = quantity * hdnCost;
                    totalRedeemAmount += redeemableAmount;
                    txtCost.Text = string.Format("{0:F2}", redeemableAmount);
                }
                else
                {
                    txtCost.Text = string.Format("{0:F2}", hdnCost);
                }
            }

            txtTotalPointsRedeemed.Text = String.Format("{0:F2}", totalRedeemAmount);

        }

        /// <summary>
        /// GET REDEMPTION SPLIT VALUES
        /// </summary>
        /// <param name="prizeId"></param>
        /// <returns></returns>
        private List<PrizeRedemptionDetailSplit> GetRedemptionSplits(long prizeId)
        {
            return (PrizeRedemptionSplits != null)
                ? PrizeRedemptionSplits[prizeId]
                : new List<PrizeRedemptionDetailSplit>();
        }

        /// <summary>
        /// SHOW PRIZES EXCEPTION MESSAGES
        /// </summary>
        /// <param name="index"></param>
        private void ShowExceptionMessageInPopup(int index)
        {
            if (index < ExceptionPairs.Count)
            {
                txtPrizeName.Visible = lblPrizeName.Visible = !string.IsNullOrEmpty(ExceptionPairs[index].Key);
                txtPrizeName.Text = ExceptionPairs[index].Key;
                txtPrizeMsg.Text = ExceptionPairs[index].Value;
                ShowExceptionPopup();
            }
        }

        /// <summary>
        /// BIND BUCKET VIEWS
        /// </summary>
        /// <param name="ddlBucketViews"></param>
        private void BindBucketView(DropDownList ddlBucketViews)
        {
            List<EbBucketViewInfo> extendedBucketViewList = BucketApiHandler.ApiAccess.GetAllBucketViews()
                                       ?.Where(x => (!x.PrimaryBucketViewId.HasValue || x.PrimaryBucketViewId == 0) &&
                                       !x.Name.Equals(AppConstants.SeededBucket_TierPoints, StringComparison.InvariantCulture) &&
                                       !x.Name.Equals(AppConstants.SeededBucket_UniversalPoints, StringComparison.InvariantCulture)
                                       )?.ToList();
            _bucketViewCollection = extendedBucketViewList;

            if (extendedBucketViewList != null && extendedBucketViewList.Any())
            {
                List<EbBucketViewInfo> lstValidBucketViews = ValidateBucketViews(extendedBucketViewList);

                ddlBucketViews.DataSource = lstValidBucketViews?.OrderBy(l => l.DisplayName);
                ddlBucketViews.DataTextField = "DisplayName";
                ddlBucketViews.DataValueField = "Id";
                ddlBucketViews.SelectedIndex = -1;
                ddlBucketViews.DataBind();
                ddlBucketViews.Items.Insert(0, new ListItem(Localize("SELECT_DDL"), "0"));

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

        #region Custom Validation

        private bool ValidateSplits()
        {
            if (string.IsNullOrEmpty(txtPrizeValue.Text))
            {
                lblSplitMessage.Text = Localize("REQ_PRIZE_VALUE");
                return false;
            }
            if (string.IsNullOrEmpty(txtPrizeSplitValue.Text))
            {
                lblSplitMessage.Text = Localize("REQ_SPLIT");
                return false;
            }
            decimal value;
            if (!txtPrizeSplitValue.Text.Split(',').All(x => Decimal.TryParse(x.Trim(), out value)))
            {
                lblSplitMessage.Text = Localize("INVALID_SPLIT_VALUES");
                return false;
            }
            if (txtPrizeSplitValue.Text.Split(',').Sum(x => Decimal.TryParse(x.Trim(), out value) ? value : Decimal.Zero) != Convert.ToDecimal(txtPrizeValue.Text))
            {
                lblSplitMessage.Text = Localize("SUM_SPLIT_VALUE_MSG");
                return false;
            }
            return true;
        }

        private bool ValidateAddressDetails()
        {
            const string regexEmail = @"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$";
            if (!string.IsNullOrEmpty(txtEmail.Text.Trim()) && !Regex.IsMatch(txtEmail.Text.Trim(), regexEmail))
            {
                lblAddShippingMessage.Text = Localize("INVALID_EMAIL");
                return false;
            }
            else if (txtDropShipAddress.Text.Trim() == string.Empty || txtCity.Text.Trim() == string.Empty || txtState.Text.Trim() == string.Empty || txtZipCode.Text.Trim() == string.Empty)
            {
                lblAddShippingMessage.Text = Localize("PLEASE_ENTER_VALUES_MSG");
                return false;
            }
            return true;
        }

        private bool IsPlayerAbleToRedeem()
        {

            var objSessionInfo = (SessionInfo)Session[USER_SESSION_DATA];
            #region Validate Against Merge,DAP or Deceased			
            bool isMerge = false;
            bool isDeceased = false;
            bool isTempPlayer = false;
            PlayerManager objPM = new PlayerManager();
            MergeAccountInquiryManager objMergeInquiryMgr = new MergeAccountInquiryManager();
            string message = string.Empty;

            PlayerRestriction playerRestriction = PlayerRestriction(UniversalPlayerId, _propertyId, Restrictions.RedeemPrize, _objGroupPermission.DAPOVERRIDE);
            isDeceased = objPM.PlayerDeceased(PlayerId);
            isTempPlayer = objPM.IsTempPlayer(PlayerId);
            isMerge = objMergeInquiryMgr.IsPlayerMergeVictim(PlayerId);
            if (isMerge || isTempPlayer || isDeceased)
            {
                message = GlobalConstants.FUNCTIONNOTALLOWED;
            }
            else if (playerRestriction.IsRestricted)
            {
                message = string.Format(GlobalConstants.CONFIGURABLE_EXCLUSION_MESSAGE, playerRestriction.ExclusionPlan != null ? playerRestriction.ExclusionPlan.ExclusionPlanName : string.Empty);
            }

            if (isTempPlayer || playerRestriction.IsRestricted || isDeceased || isMerge)
            {
                lblPrizeName.Text = Localize("PLAYER_ID");
                ExceptionPairs = new List<KeyValuePair<string, string>>();
                Index = 0;
                var exceptionPair = (from GridViewRow row in grdRedeemDetail.Rows
                                     select
                                         new KeyValuePair<string, string>(txtPlayerId.Text,
                                             message)).ToList();

                if (exceptionPair.Any())
                {
                    ExceptionPairs = exceptionPair;
                    return false;
                }
            }
            else
            {
                lblPrizeName.Text = Localize("PRIZE_NAME");
            }


            #endregion

            #region Check Prize redemption
            var redemptionDetails = GetRedemptionDetails();
            if (!redemptionDetails.Any())
            {
                ExceptionPairs = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("", Localize("NO_PRIZE_SELECTED"))
                };
                return false;
            }
            #endregion

            DataTable dt = new DataTable();
            dt.Columns.Add("PrizeName", typeof(string));
            dt.Columns.Add("BucketViewId", typeof(Int16));
            dt.Columns.Add("RedeemableAmount", typeof(decimal));
            dt.Columns.Add("BucketViewName", typeof(string));

            foreach (GridViewRow row in grdRedeemDetail.Rows)
            {
                // Qty / cost/ prize name
                Label txtPrizeName = (Label)row.FindControl("txtPrizeName");
                TextBox txtQty = (TextBox)row.FindControl("txtQuantity");
                TextBox txtCost = (TextBox)row.FindControl("txtCost");
                DropDownList ddlBucketView = (DropDownList)row.FindControl("ddlBucketView");
                var hidCost = row.FindControl("hidCost") as HiddenField;
                var isNoCharge = row.FindControl("hidNoCharge") as HiddenField;

                int quantity;
                short bucketViewId;
                decimal hdnCost;
                decimal txtCostValue;
                decimal redeemAmt = 0;
                bool isChargable = isNoCharge.Value == "1" ? false : true;

                Int32.TryParse(txtQty.Text, out quantity);
                decimal.TryParse(txtCost.Text, out txtCostValue);
                decimal.TryParse(hidCost.Value, out hdnCost);
                Int16.TryParse(ddlBucketView.SelectedValue, out bucketViewId);
                redeemAmt = quantity * hdnCost;

                if (quantity > 0 && isChargable && redeemAmt > 0)
                {
                    DataRow dr = dt.NewRow();
                    dr["PrizeName"] = txtPrizeName.Text;
                    dr["BucketViewId"] = bucketViewId;
                    dr["RedeemableAmount"] = redeemAmt;
                    dr["BucketViewName"] = ddlBucketView.SelectedItem.Text;
                    dt.Rows.Add(dr);
                }
            }

            if (dt != null && dt.Rows.Count > 0)
            {
                var newDt = dt.AsEnumerable()
               .GroupBy(r => r.Field<short>("BucketViewId"))
               .Select(g =>
               {
                   var row = dt.NewRow();
                   row["BucketViewId"] = g.Key;
                   row["RedeemableAmount"] = g.Sum(r => r.Field<decimal>("RedeemableAmount"));
                   return row;
               }).CopyToDataTable();

                #region Validate Max adjustment                      

                foreach (DataRow dr in newDt.Rows)
                {
                    ExceptionPairs = new List<KeyValuePair<string, string>>();
                    short bucketViewId = Convert.ToInt16(dr["BucketViewId"]);
                    decimal redeemableAmount = Convert.ToDecimal(dr["RedeemableAmount"]);
                    string bucketViewName = dt.AsEnumerable().Where(s => s.Field<short>("BucketViewId") == bucketViewId).Select(x => x.Field<string>("BucketViewName")).FirstOrDefault();

                    // Validate the bucket balance for redemption

                    var bucketBalance = _propertyBucketViewBalance.Where(x => x.BucketViewId == bucketViewId).FirstOrDefault();
                    var prizes = dt.AsEnumerable().Where(x => x.Field<short>("BucketViewId") == bucketViewId).Select(y => y.Field<string>("PrizeName")).First();
                    if (bucketBalance != null)
                    {
                        var maxBucketBalance = bucketBalance.PropertiesBucketBalanceInfoList.Select(x => x.TotalBalance).FirstOrDefault();
                        if (redeemableAmount > maxBucketBalance)
                        {
                            var list = new List<KeyValuePair<string, string>>();
                            list.Add(
                                new KeyValuePair<string, string>(prizes, $" {Localize("YOU_NEED")} {(redeemableAmount - maxBucketBalance).ToString("F2")} {Localize("MORE")} {bucketViewName} {Localize("TO_REDEEM")}"));
                            ExceptionPairs = list;
                            return false;
                        }
                    }
                    else
                    {
                        var list = new List<KeyValuePair<string, string>>();
                        list.Add(
                            new KeyValuePair<string, string>(prizes, $"{Localize("YOU_NEED")} {redeemableAmount.ToString("F2")} {Localize("MORE")} {bucketViewName} {Localize("TO_REDEEM")}"));
                        ExceptionPairs = list;
                        return false;
                    }

                }

                #endregion
            }

            var prizeIds =
                grdRedeemDetail.DataKeys.OfType<DataKey>()
                    .Where(x => x.Values != null && x.Values[6].Equals("M"))
                    .Select(x => x.Values != null ? x.Values[1] : 0)
                    .Cast<long>()
                    .ToList();
            if (redemptionDetails.Join(prizeIds, x => x.PrizeID, y => y, (x, y) => x).Any(x => x.Address1 == string.Empty || x.City == string.Empty || x.State == string.Empty || x.PostalCode == string.Empty))
            {
                ExceptionPairs = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("", Localize("ADDRESS_MANDATORY_FOR_M"))
                };
                return false;
            }

            {
                ExceptionPairs = new List<KeyValuePair<string, string>>();
                Index = 0;
                var exceptionPair = (from PrizeRedemptionDetail one in redemptionDetails
                                     let ds =
                                         _dal.ValidatePrizeRedemptions(PlayerId, one.PrizeID, one.Quantity, one.IsDropshipable,
                                             one.EventDefinitionPrizeID, one.BucketTypeID, _propertyId, _objGroupPermission.DAPOVERRIDE)
                                     where ds.Tables[0].Rows.Count > 0
                                     select
                                         new KeyValuePair<string, string>(one.PrizeName, ds.Tables[0].Rows[0]["Reason"].ToString()))
                    .ToList();

                if (exceptionPair.Any())
                {
                    ExceptionPairs = exceptionPair;
                    return false;
                }
            }
            return true;
        }

        private void BindBucketBalanceByProperty(bool isForceLoad = false)
        {
            long PropertyID = Session[DEFAULT_PROPERTY] != null ? Convert.ToInt64(Session[DEFAULT_PROPERTY]) : 1;
            // getting bucket balance by property
            if ((_propertyBucketViewBalance == null || isForceLoad) && PlayerId > 0)
            {
                _propertyBucketViewBalance = BucketApiHandler.ApiAccess.GetAllBucketViewBalanceByProperty(PlayerId, PropertyID);
            }
        }

        #endregion

        #region Search Player events

        protected void btnApplyFilter_Click(object sender, EventArgs e)
        {
            BindPlayerEvents(txtPlayerId.Text.Trim());
        }

        #endregion

        #region Save/Update/Delete/Cancel Prize Redemption

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (PlayerId == 0)
                {
                    ShowAlertMessage(Localize("SELECT_PLAYER_FIRST"), false);
                    return;
                }

                if (EventDefinitionId == 0)
                {
                    ShowAlertMessage(Localize("SELECT_EVENT_FIRST"), false);
                    return;
                }

                #region Insert Logic

                if (IsPlayerAbleToRedeem())
                {
                    var locationList = _doormanDal.GetLocationList(_objGetSessionInfo.ADGroupName).Where(x => x.DefaultFlag).ToList();
                    var prizeRedemption = new PrizeRedemption
                    {
                        EventDefinitionID = EventDefinitionId,
                        PlayerID = PlayerId,
                        RedeemedBy = _objGetSessionInfo.LoginName,
                        RedemptionDate = GetRedemptionDate(),
                        RedemptionDetails = GetRedemptionDetails(),
                        PropertyID = Session[DEFAULT_PROPERTY] != null ? Convert.ToInt64(Session[DEFAULT_PROPERTY]) : 1,
                        RedeemedLocation = locationList.Any() ? locationList[0].PropertyName : string.Empty
                    };
                    PrizeRedemption = prizeRedemption;
                    if (prizeRedemption.RedemptionDetails.Any())
                    {
                        if (prizeRedemption.RedemptionDetails.Any(x => x.IsPinValidationRequired))
                        {
                            txtPin.Text = String.Empty;
                            lblPinValidation.Text = String.Empty;
                            // Show pip validate popup
                            ShowPinValidatePopup(true);
                        }
                        else
                        {
                            RaiseAuthorizationPopup();
                            // When Pin validation not required.
                        }
                    }
                    else
                    {
                        ShowAlertMessage(Localize("NO_PRIZE_SELECTED"), false);
                    }

                }
                else
                {
                    if (ExceptionPairs != null)
                    {
                        Index = 0;
                        if (ExceptionPairs.Count == 0)
                        {
                            txtPrizeName.Visible = lblPrizeName.Visible = false;
                            txtPrizeMsg.Text = Localize("NOT_SUFFICIENT_BALANCE");
                            ShowExceptionPopup();
                        }
                        else
                        {
                            txtPrizeName.Visible = lblPrizeName.Visible = true;
                            ShowExceptionMessageInPopup(Index);
                        }
                    }

                }
                #endregion
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                ShowAlertMessage(Localize("PRIZE_NOT_REDEEMED"), false);
                txtPrizeName.Visible = lblPrizeName.Visible = false;
                txtPrizeMsg.Text = ex.Message;
            }
        }

        /// <summary>
        /// Get redemption date based upon property time on basis of is gaming date variable.
        /// </summary>
        /// <returns></returns>
        private DateTime GetRedemptionDate()
        {
            DateTime redemptionDate = DateTime.Now;
            _timeZoneWrapper = new TimeZoneWrapper();
            try
            {
                bool isGamingDate = StaticGlobalInfo.objConfigInfo.UseGamingDateForTrips;
                if (!isGamingDate)
                {
                    if (Session[DEFAULT_PROPERTY] != null)
                    {
                        long propertyID = Convert.ToInt64(Session[DEFAULT_PROPERTY]);
                        if (propertyID > 0)
                        {
                            redemptionDate = _timeZoneWrapper.ConvertedPropertyDateTimeByPropertyId(DateTime.Now, propertyID);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex.ToString());
            }
            return redemptionDate;
        }

        private void RedeemPrize()
        {
            if (PrizeRedemption.RedemptionDetails.Any())
            {
                string _errormessage = string.Empty;
                Int64 _errorcode = 0;
                long redemptionId = 0;
                int? groupMasterId = null;
                string GroupMasterColumnName = "GroupMasterID";
                int userid = (int)BucketApiHandler.SessionUserId;
                // Call API to send the redemption ID 
                long propertyID = 1;
                if (Session[DEFAULT_PROPERTY] != null)
                {
                    propertyID = Convert.ToInt64(Session[DEFAULT_PROPERTY]);
                }
                _timeZoneWrapper = new TimeZoneWrapper();
                DateTimeOffset propDateTime = ATI.Loyalty.Common.Business.Utilities.TimeZoneHelper.Instance.GetPropertyTimeZoneDate(base.Session["TimeZone"].ToString(), DateTime.Now);
                DateTime gamingDate = _timeZoneWrapper.GetPropertyGamingDate(propertyID, propDateTime);

                //Getting GroupMaster ID
                long eventId;
                var selectedID = lstEvents.SelectedValue;
                var playerEventByUnivId = _dal.GetPlayerEvents(txtPlayerId.Text);
                Int64.TryParse(selectedID, out eventId);
                if (playerEventByUnivId != null && playerEventByUnivId.Tables.Count > 0)
                {
                    var dataRows = playerEventByUnivId.Tables[0].Rows.Cast<DataRow>().FirstOrDefault(x => x.Field<long>(EVENT_ID) == eventId);
                    if (dataRows[GroupMasterColumnName] != DBNull.Value)
                        groupMasterId = dataRows.Field<int>(GroupMasterColumnName);
                }
                redemptionId = _dal.InsertPrizeRedemptions(PrizeRedemption, ref _errorcode, ref _errormessage, gamingDate, propDateTime, groupMasterId);
                if (redemptionId > 0 && string.IsNullOrEmpty(_errormessage))
                {
                    try
                    {
                        string response = BucketApiHandler.ApiAccess.PrizeRedemptionAdjustment(PrizeRedemption.PlayerID, propertyID, redemptionId, userid, DateTime.Now,
                                                                                               EnumHelper.GetEnumDescription(InterfacesEnum.OasisLoyaltyWeb), _objGroupPermission.DAPOVERRIDE, groupMasterId);
                        if (!string.IsNullOrEmpty(response))
                        {
                            _errorcode = -1;
                            _errormessage = response;
                            ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, response);
                        }
                        else
                        {
                            SessionInfo objSessionInfo = new SessionInfo();
                            objSessionInfo = (SessionInfo)Session[USER_SESSION_DATA];
                            string strUserName = Convert.ToString(objSessionInfo.LoginName);
                            var prizeRedeemptionDetail = _awardPrizeDal.GetPrizeRedemptionDetailByPrizeRedeemID(redemptionId);
                            var transactionIds = prizeRedeemptionDetail.Select(x => x.RedeemedTransactionID).Distinct();

                            foreach (var transactionId in transactionIds)
                            {
                                long? reasonId = string.IsNullOrWhiteSpace(ddlReason.SelectedValue) ? null : Convert.ToInt64(ddlReason.SelectedValue.ToString()) as Nullable<long>;
                                FormDAL.InsertOverridingLog(Request.UserHostAddress, TxtAuthComment.Text, _objGetSessionInfo.LoginName, _objGetSessionInfo.LoginName, string.Empty, string.Empty, PrizeRedemption.PlayerID, propertyID, OverRideType.RedeemPrize, _objGetSessionInfo.LoginName, transactionId, reasonId, null);
                            }
                            ResetControls(0);
                            if (_errorcode >= 0)
                            {
                                var ds = _dal.GetRedeemedPrizes(redemptionId);
                                foreach (DataRow row in ds.Tables[0].Rows)
                                {
                                    row["PrintTemplateID"] = string.IsNullOrEmpty(row["PrintTemplateID"].ToString()) ? 0 : row["PrintTemplateID"];
                                }

                                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                                {
                                    var SVoucher = ds.Tables[0].AsEnumerable().Where(x => x.Field<bool>("SingleVoucher") == true).GroupBy(r => r.Field<String>("PrizeName"))
                                        .Select(g => new
                                        {
                                            PrizeName = g.First().Field<String>("PrizeName"),
                                            PrizeRedemptionDetailId = g.First().Field<long>("PrizeRedemptionDetailId"),
                                            PrizeSplit = g.First().Field<bool>("PrizeSplit"),
                                            PrintTemplateID = g.First().Field<long>("PrintTemplateID"),
                                            Printable = g.First().Field<String>("Printable"),
                                            SingleVoucher = g.First().Field<bool>("SingleVoucher"),
                                            TemplateType = g.First().Field<String>("TemplateType"),
                                        });

                                    var NSVoucher = ds.Tables[0].AsEnumerable().Where(x => x.Field<bool>("SingleVoucher") == false)
                                        .Select(g => new
                                        {
                                            PrizeName = g.Field<String>("PrizeName"),
                                            PrizeRedemptionDetailId = g.Field<long>("PrizeRedemptionDetailId"),
                                            PrizeSplit = g.Field<bool>("PrizeSplit"),
                                            PrintTemplateID = g.Field<long>("PrintTemplateID"),
                                            Printable = g.Field<String>("Printable"),
                                            SingleVoucher = g.Field<bool>("SingleVoucher"),
                                            TemplateType = g.Field<String>("TemplateType"),
                                        });

                                    var ResultSum = SVoucher.Concat(NSVoucher);
                                    grdRedeemedPrizes.DataSource = ResultSum.OrderBy(x => x.PrizeName);
                                    grdRedeemedPrizes.DataBind();

                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {

                        ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
                    }

                }

                if (string.IsNullOrEmpty(_errormessage))
                {
                    lblSuccessMsg.Text = Localize("PRIZE_REDEEMED_SUCCESS");
                    ShowRedeemedPrizesPopup();
                }
                else
                {
                    if (_errormessage.ToLower().Contains(MAX_DAILY_REDEMPTION_LIMIT_REACHED.ToLower()))
                    {
                        _errormessage = Localize("MAX_DAILY_REDEMPTION_LIMIT_REACHED");
                    }
                    else if (_errormessage.ToLower().Contains(MAX_TRANS_REDEMPTION_LIMIT_REACHED.ToLower()))
                    {
                        _errormessage = Localize("MAX_TRANS_REDEMPTION_LIMIT_REACHED");
                    }
                    else if (_errormessage.ToLower().Contains(MIN_TRANS_REDEMPTION_LIMIT_NOT_MET.ToLower()))
                    {
                        _errormessage = Localize("MIN_TRANS_REDEMPTION_LIMIT_NOT_MET");
                    }
                    else
                    {
                        if (_errormessage.Contains("tempered"))
                        {
                            _errormessage = Localize("PLAYER_ACC_TEMPERED");
                        }
                        else
                        {
                            _errormessage = Localize("PRIZE_NOT_REDEEMED");
                        }
                    }
                    ShowAlertMessage(_errormessage, false);
                }

                lblPlayerName.Text = lblPlayerTier.Text = txtPlayerId.Text = string.Empty;
                lstEvents.Items.Clear();
                lstEvents.DataSource = null;
                lstEvents.DataBind();

                if (!string.IsNullOrEmpty(hidSearchPlayerId.Value))
                {
                    txtPlayerId.Text = hidSearchPlayerId.Value;
                    BindPlayerBasicDetails(hidSearchPlayerId.Value.Trim());
                    BindPlayerEvents(txtPlayerId.Text.Trim());
                    PrizeRedemptionDetails = null;
                    PrizeRedemptionSplits = null;
                    EventDefinitionId = 0;
                }
            }
            else
            {
                ShowAlertMessage(Localize("PRIZE_NOT_REDEEMED"), false);
            }
        }

        #region Open/Close popups

        private void ShowAlertMessage(string msg, bool isSuccess)
        {
            string header = string.Empty;
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "AuthorizationPopup", "CloseAuthorizationPopup() ;", true);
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

        private void ShowExceptionPopup()
        {

            ScriptManager.RegisterStartupScript(Page, this.GetType(), "AuthorizationPopup", "ShowExceptionPopup() ;", true);
            UpdatePanel3.Update();
        }

        private void CloseExceptionPopup()
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "AuthorizationPopup", "CloseExceptionPopup() ;", true);
            UpdatePanel3.Update();
        }

        private void ShowPinValidatePopup(bool isOpen = false)
        {
            string header = Localize("VALIDATE_PIN");
            if (isOpen)
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "PinValidatePopup", "ShowPinPopup('" + header + "') ;", true);
                updPinValidate.Update();
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "PinValidatePopup", "ClosePinPopup() ;", true);
            }

        }

        private void ShowShippingAddressPopup()
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "AuthorizationPopup", "ShowShippingAddressPopup() ;", true);
            UpdatePanel2.Update();
        }

        private void CloseShippingAddressPopup()
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "AuthorizationPopup", "CloseShippingAddressPopup() ;", true);
            UpdatePanel2.Update();
        }

        private void ShowSplitValuePopup()
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "AuthorizationPopup", "ShowSplitValuePopup() ;", true);
            UpdatePanel4.Update();
        }

        private void CloseSplitValuePopup()
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "AuthorizationPopup", "SplitValuePopup() ;", true);
            UpdatePanel4.Update();
        }


        private void ShowRedeemedPrizesPopup()
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "AuthorizationPopup", "ShowRedeemedPrizesListPopup() ;", true);
            updRedeemPrizesList.Update();
        }

        private void CloseRedeemedPrizesPopup()
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "AuthorizationPopup", "SplitRedeemedPrizesListPopup() ;", true);
            updRedeemPrizesList.Update();
        }
        private void ShowAuthorizationPopup()
        {
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "AuthorizationPopup", "ShowAuthorizationPopup() ;", true);
            updAuthorizationPopup.Update();
        }
        #endregion

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ResetControls(1);
        }

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            GridViewRow grdrow = (GridViewRow)((LinkButton)sender).NamingContainer;
            long PrintTemplateID = Convert.ToInt64(grdrow.Cells[1].Text);
            long PrizeRedemptionDetailID = Convert.ToInt64(grdrow.Cells[2].Text);
            string TemplateTypeformat = grdrow.Cells[3].Text;
            if (TemplateTypeformat != XML)
            {
                string method = string.Format("PopDialog('#dialogPrintVoucher',{0},{1},0)", PrintTemplateID, PrizeRedemptionDetailID);
                ScriptManager.RegisterStartupScript(this, GetType(), "", method, true);
            }
            else
            {
                PrintRedeemPrize(PrintTemplateID, PrizeRedemptionDetailID);
            }

        }

        public void PrintRedeemPrize(long voucherId, long prizeRedemptionDetailId)
        {
            string universalPlayerID = Session[UNIVERAL_PLAYER_ID].ToString();
            hidkey.Value = Cryptography.EncryptString(ConfigurationManager.ConnectionStrings["LoyaltyConnString"].ConnectionString);
            string prntTemplate = universalPlayerID + "$" + voucherId.ToString() + "$" + prizeRedemptionDetailId.ToString();
            string script = "printAwardRedeemPrize('" + prntTemplate + "', '" + hidkey.Value + "'); ";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "PrintRedeemPrize", script, true);
        }

        #endregion

        #region Grid View Related RedeemPrizes and Custom Methods   


        private void SetButtonImage(int rowIndex, string imageUrl, string buttonId, bool selected)
        {
            if (grdRedeemDetail.Rows.Count > rowIndex)
            {
                var imgBtn = grdRedeemDetail.Rows[rowIndex].FindControl(buttonId) as Button;
                if (imgBtn != null)
                {
                    imgBtn.Text = imageUrl;
                    if (selected)
                        imgBtn.AddCssClass("bg-color");
                    else
                        imgBtn.RemoveCssClass("bg-color");
                    imgBtn_OnLoad(imgBtn, null);
                }
            }
        }

        protected void imgBtn_OnLoad(object sender, EventArgs e)
        {
            var imgBtn = sender as Button;
            int index = ((GridViewRow)((Button)sender).Parent.Parent).RowIndex;
            if (imgBtn != null)
            {
                switch (imgBtn.ID)
                {
                    case "imgBtnShippingCost":
                        if (!imgBtn.CssClass.Contains("bg-color"))
                        {
                            imgBtn.Visible = _objGroupPermission.AWA_ADDSHIPPINGADDRESS &&
                                             (grdRedeemDetail.DataKeys[index].Values[6].ToString().Equals("M") ||
                                              grdRedeemDetail.DataKeys[index].Values[6].ToString().Equals("D"));
                        }
                        else
                        {
                            imgBtn.Visible = _objGroupPermission.AWA_UPDATESHIPPINGADDRESS &&
                                             (grdRedeemDetail.DataKeys[index].Values[6].ToString().Equals("M") ||
                                              grdRedeemDetail.DataKeys[index].Values[6].ToString().Equals("D"));
                        }
                        break;
                    case "imgBtnSplitBox":
                        bool value;
                        imgBtn.Visible = _objGroupPermission.AWA_SPLITAWARD &&
                                         Boolean.TryParse(grdRedeemDetail.DataKeys[index].Values[5].ToString(),
                                             out value) && value;
                        break;
                    case "imgBtnNoCharge":
                        imgBtn.Visible = _objGroupPermission.AWA_REDEEMNOCHARGE;
                        break;
                    case "imgBtnView":
                        break;
                }
            }
        }

        #endregion

        #region All About Popups

        protected void imgBtn_OnClick(object sender, EventArgs e)
        {
            var imgBtn = sender as Button;
            var index = ((GridViewRow)((Button)sender).Parent.Parent).RowIndex;
            if (imgBtn != null && index != -1)
            {
                switch (imgBtn.ID)
                {
                    case "imgBtnShippingCost":
                        PrizeRedemptionDetail redemptionDetail;
                        btnShippingAddress.CommandArgument = string.Format("{0},{1},{2},{3}",
                            grdRedeemDetail.DataKeys[index].Values[1], grdRedeemDetail.DataKeys[index].Values[2],
                            grdRedeemDetail.DataKeys[index].Values[0], index);
                        if (PrizeRedemptionDetails != null && PrizeRedemptionDetails.TryGetValue(Convert.ToInt64(grdRedeemDetail.DataKeys[index].Values[1]), out redemptionDetail))
                        {
                            chkDropShipThisPrize.Checked = true;
                            txtCity.Text = redemptionDetail.City;
                            txtCountry.Text = redemptionDetail.Country;
                            txtDropShipAddress.Text = redemptionDetail.Address1;
                            txtEmail.Text = redemptionDetail.Email;
                            txtPhoneNumber.Text = redemptionDetail.PhoneNumber;
                            txtState.Text = redemptionDetail.State;
                            txtZipCode.Text = redemptionDetail.PostalCode;
                        }
                        ShowShippingAddressPopup();
                        break;
                    case "imgBtnSplitBox":
                        List<PrizeRedemptionDetailSplit> splits;
                        txtPrizeValue.Text = Convert.ToDecimal(grdRedeemDetail.DataKeys[index].Values[3])
                            .ToString("F");
                        lblSplitCount.Text = grdRedeemDetail.DataKeys[index].Values[4].ToString();
                        btnSplitValueSave.CommandArgument = string.Format("{0},{1},{2}",
                            grdRedeemDetail.DataKeys[index].Values[1], grdRedeemDetail.DataKeys[index].Values[4], index);
                        if (PrizeRedemptionSplits != null && PrizeRedemptionSplits.TryGetValue(Convert.ToInt64(grdRedeemDetail.DataKeys[index].Values[1]), out splits))
                        {
                            txtPrizeSplitValue.Text = String.Join(", ", splits.Select(x => x.SplitAmount.ToString("F2")));
                        }
                        ShowSplitValuePopup();
                        break;
                    case "imgBtnNoCharge":
                        var hidNoCharge = grdRedeemDetail.Rows[index].FindControl("hidNoCharge") as HiddenField;
                        if (hidNoCharge != null)
                        {
                            if (hidNoCharge.Value.Equals("0"))
                            {
                                imgBtn.Text = Localize("NO_CHARGE");
                                hidNoCharge.Value = "1";
                            }
                            else
                            {
                                imgBtn.Text = Localize("CHARGE");
                                hidNoCharge.Value = "0";
                            }
                        }
                        CalculateTotalRedeemPoint();
                        break;
                }
                updPnlPopups.Update();
            }
        }

        protected void btnSplitValueSave_OnCommand(object sender, CommandEventArgs e)
        {
            if (ValidateSplits())
            {
                var splits = PrizeRedemptionSplits ?? new Dictionary<long, List<PrizeRedemptionDetailSplit>>();
                var lst = new List<PrizeRedemptionDetailSplit>();
                if (!string.IsNullOrEmpty(e.CommandArgument.ToString()) && e.CommandArgument.ToString().Split(',').Count() == 3)
                {
                    if (txtPrizeSplitValue.Text.Split(',').Count() <= Convert.ToInt32(e.CommandArgument.ToString().Split(',')[1]))
                    {
                        lst.AddRange(txtPrizeSplitValue.Text.Split(',').Select(prizeId => new PrizeRedemptionDetailSplit
                        {
                            PrizeID = Convert.ToInt64(e.CommandArgument.ToString().Split(',')[0]),
                            SplitAmount = Convert.ToDecimal(prizeId.Trim())
                        }));
                        if (!splits.ContainsKey(lst.First().PrizeID))
                        {
                            splits.Add(lst.First().PrizeID, lst);
                            ShowAlertMessage(Localize("SPLIT_SAVE_SUCCESS"), true);
                            lblSplitMessage.Text = string.Empty;
                            SetButtonImage(Convert.ToInt32(e.CommandArgument.ToString().Split(',')[2]),
                                "Split", "imgBtnSplitBox", true);
                        }
                        else
                        {
                            splits[lst.First().PrizeID] = lst;
                            ShowAlertMessage(Localize("SPLIT_UPDATE_SUCCESS"), true);
                            lblSplitMessage.Text = string.Empty;
                            SetButtonImage(Convert.ToInt32(e.CommandArgument.ToString().Split(',')[2]),
                                Localize("SPLIT"), "imgBtnSplitBox", true);
                        }
                    }
                    else
                    {
                        lblSplitMessage.Text = Localize("MAX_SPLIT_EXCEEDS") +
                                               Convert.ToInt32(e.CommandArgument.ToString().Split(',')[1]);
                        ShowSplitValuePopup();
                    }
                }
                else
                {
                    ShowAlertMessage(Localize("SPLIT_NOT_SAVED"), false);
                }
                if (splits.Any())
                {
                    PrizeRedemptionSplits = splits;
                }
            }
            else
            {
                ShowSplitValuePopup();
            }
        }

        protected void btnShippingAddress_OnCommand(object sender, CommandEventArgs e)
        {
            if (ValidateAddressDetails())
            {
                CloseShippingAddressPopup();
                if (e.CommandArgument.ToString().Split(',').Count() == 4)
                {
                    var objDictionary = PrizeRedemptionDetails;
                    var entity = new PrizeRedemptionDetail
                    {
                        Address1 = txtDropShipAddress.Text,
                        City = txtCity.Text.Trim(),
                        Country = txtCountry.Text.Trim(),
                        IsDropshipable = chkDropShipThisPrize.Checked,
                        State = txtState.Text.Trim(),
                        PostalCode = txtZipCode.Text.Trim(),
                        PhoneNumber = txtPhoneNumber.Text.Trim(),
                        Email = txtEmail.Text.Trim(),
                        CreatedBy = _objGetSessionInfo.LoginName,
                        BucketTypeID = Convert.ToInt64(e.CommandArgument.ToString().Split(',')[1]),
                        PrizeID = Convert.ToInt64(e.CommandArgument.ToString().Split(',')[0]),
                        EventDefinitionPrizeID = Convert.ToInt64(e.CommandArgument.ToString().Split(',')[2])
                    };
                    if (objDictionary == null)
                    {
                        objDictionary = new Dictionary<long, PrizeRedemptionDetail>();
                    }
                    if (!objDictionary.ContainsKey(entity.PrizeID))
                    {
                        objDictionary.Add(entity.PrizeID, entity);
                        ShowAlertMessage(Localize("SHIPPING_ADD_SAVE_SUCCESS"), true);

                        SetButtonImage(Convert.ToInt32(e.CommandArgument.ToString().Split(',')[3]),
                                Localize("ENTER_SHIP_ADDRESS"), "imgBtnShippingCost", true);
                    }
                    else
                    {
                        objDictionary[entity.PrizeID] = entity;
                        ShowAlertMessage(Localize("SHIP_ADD_UPDATE"), true);
                        SetButtonImage(Convert.ToInt32(e.CommandArgument.ToString().Split(',')[3]),
                                Localize("ENTER_SHIP_ADDRESS"), "imgBtnShippingCost", true);
                    }
                    if (objDictionary.Any())
                    {
                        PrizeRedemptionDetails = objDictionary;
                    }
                }
                else
                {
                    lblAddShippingMessage.Text = Localize("SHIPPING_NOT_SAVE");
                    ShowShippingAddressPopup();
                }
            }
            else
            {
                ShowShippingAddressPopup();
            }
        }

        #endregion

        protected void btnPinValidate_OnClick(object sender, EventArgs e)
        {
            try
            {
                lblPinValidation.Text = string.Empty;
                ATI.Loyalty.PlayerPin.PlayerPin objPin = new ATI.Loyalty.PlayerPin.PlayerPin()
                {
                    ConnectionString = ConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ToString(),
                    PlayerID = PlayerId,
                    EncryptionKey = StaticGlobalInfo.objConfigInfo.EncryptionKey
                };
                objPin.GetPin();

                SessionInfo objSessionInfo = (SessionInfo)Session[GlobalConstants.USERSESSIONDATA];
                long propertyID = 21;
                if (Session[GlobalConstants.DEFAULTPROP] != null)
                    propertyID = Convert.ToInt64(Session[GlobalConstants.DEFAULTPROP]);
                if (objPin.LastLockedDateTime != null)
                {
                    lblPinValidation.Text = GlobalConstants.LOCKED_PIN;
                }
                else if (txtPin.Text.Trim() == objPin.Pin)
                {
                    if (objPin.BadPinCount > 0)
                    {
                        PlayerPinDAL.UpdateBadPinCount(objPin.PinID, UniversalPlayerId, objSessionInfo.LoginName, 0, propertyID, GlobalConstants.OasisLoyaltyApp, objSessionInfo.LoginName);
                    }
                }
                else if (txtPin.Text.Trim() != objPin.Pin)
                {
                    lblPinValidation.Text = GlobalConstants.INVALID_PIN;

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

                if (txtPin.Text.Trim() == objPin.Pin && lblPinValidation.Text == string.Empty)
                {
                    // Close Pin Validate
                    ShowPinValidatePopup(false);
                    RaiseAuthorizationPopup();
                }
                else
                {
                    lblPinValidation.Text = string.IsNullOrEmpty(lblPinValidation.Text) ? Localize("INVALID_PIN") : lblPinValidation.Text;
                    ShowPinValidatePopup(true);
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
                // Close Pin Validate
                ShowPinValidatePopup();
                ShowAlertMessage(Localize("PRIZE_NOT_REDEEMED"), false);
                txtPrizeName.Visible = lblPrizeName.Visible = false;
                txtPrizeMsg.Text = ex.Message;
            }
        }

        private void RaiseAuthorizationPopup()
        {
            GetRedeemType();
            if (overrideType.ShowPassword || overrideType.ShowReason || overrideType.ShowComment)
            {
                lblError.Text = string.Empty;
                DisplayAuthorization();
                ShowAuthorizationPopup();
            }
            else
            {
                RedeemPrize();
            }
        }

        protected void grdRedeemDetail_OnRowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                DropDownList ddlBucketView = (DropDownList)e.Row.FindControl("ddlBucketView");
                TextBox txtCost = (TextBox)e.Row.FindControl("txtCost");
                Label txtFulfillmentCode = (Label)e.Row.FindControl("txtFulfillmentCode");
                TextBox txtQuantity = (TextBox)e.Row.FindControl("txtQuantity");
                HiddenField hdnBukctViewID = (HiddenField)e.Row.FindControl("hdnBukctViewID");
                if (ddlBucketView != null)
                {

                    BindBucketView(ddlBucketView);
                    ddlBucketView.SelectedValue = hdnBukctViewID.Value;
                }

                if (txtFulfillmentCode != null && txtFulfillmentCode.Text == "O")
                {
                    txtCost.ReadOnly = false;
                    txtCost.Style.Add("background", "#fff !important");
                    txtQuantity.Attributes.Add("ReadOnly", "true");
                    txtQuantity.Style.Add("background", "#F0F0F0 !important");
                    txtQuantity.Attributes.Remove("onchange");
                    txtQuantity.Text = "0";
                }
                else
                {
                    txtCost.Attributes.Add("ReadOnly", "true");
                    txtCost.Attributes.Remove("onchange");
                }

            }
        }

        protected void btnPrintShopping_OnClick(object sender, EventArgs e)
        {
            long propertyID = 0;

            if (Session[DEFAULT_PROPERTY] != null)
            {
                propertyID = Convert.ToInt64(Session[DEFAULT_PROPERTY]);
            }

            BlankShoppingDetails BlankShoppingDetails = new BlankShoppingDetails()
            {

                EventName = hidEventName.Value,
                UniversalPlayerId = txtPlayerId.Text.Trim(),
                GuestFullName = lblPlayerName.Text,
                PropertyId = Convert.ToString(propertyID),
                barCode = hidBarCode.Value
            };
            Session["BlankShoppingDetails"] = BlankShoppingDetails;

            ScriptManager.RegisterStartupScript(Page, this.GetType(), "ruit34678", "window.open('ShoppingList_popup.aspx', '_blank') ;", true);
        }
        protected void btnValidateCancel_OnClick(object sender, EventArgs e)
        {
            CalculateTotalRedeemPoint();
        }

        protected void btnValidateOK_OnClick(object sender, EventArgs e)
        {
            lblError.Text = string.Empty;
            try
            {
                GetRedeemType();
                if (overrideType.RequirePassword && TxtAuthorisationPwd.Text == string.Empty)
                {
                    lblError.Text = Localize("ENTER_PASSWORD");
                }
                else if (overrideType.RequireReason && (ddlReason.SelectedIndex == -1 || ddlReason.SelectedIndex == 0))
                {
                    lblError.Text = Localize("SELECT_REASON");
                }
                else if (overrideType.RequireComment && TxtAuthComment.Text.Trim() == string.Empty)
                {
                    lblError.Text = Localize("ENTER_COMMENT");
                }

                else //all values available..proceed with login
                {
                    if (overrideType.RequirePassword || (!overrideType.RequirePassword && TxtAuthorisationPwd.Text != string.Empty))
                    {
                        GetUsers();
                    }
                    else
                    {
                        RedeemPrize(); // When we don't need to validate password. 

                    }
                }

                if (!string.IsNullOrEmpty(lblError.Text))
                {
                    ShowAuthorizationPopup();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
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
                dsOffer = _dal.GetRedeemedPrizesReason((long)OverRideType.RedeemPrize);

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
            dvPassword.Visible = overrideType.ShowPassword;
            dvReason.Visible = overrideType.ShowReason;
            dvComment.Visible = overrideType.ShowComment;
            PasswordRequired.Visible = overrideType.RequirePassword;
            ReasonRequired.Visible = overrideType.RequireReason;
            CommentRequired.Visible = overrideType.RequireComment;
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
            type = (long)OverRideType.RedeemPrize;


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
                                    RequireReason = true
                                };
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
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }
        private void GetActiveDirectoryUsers(UserSessionInfo objUserSessionInfo)
        {

            string domainName = string.Empty;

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
                    RedeemPrize();   // When Password has been entered in Authorization Popup.
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "AuthorizationPopup", "CloseAuthorizationPopup() ;", true);
                }
                else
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


        /// <summary>
        /// Players the restriction.
        /// </summary>
        /// <param name="playerId">The player identifier.</param>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="restriction">The restriction.</param>
        /// <param name="overrideRestriction">if set to <c>true</c> [override restriction].</param>
        /// <returns></returns>
        private PlayerRestriction PlayerRestriction(string universalPlayerId, long propertyId, Restrictions restriction, bool overrideRestriction)
        {
            _exclusionManager = new ExclusionManager(GlobalConstants.LOYALTYCONNSTRING);
            PlayerRestriction playerRestricted = _exclusionManager.GetPlayerRestriction(propertyId, universalPlayerId, restriction, DateTime.Now, overrideRestriction);
            return playerRestricted;
        }

        protected void lstEvents_SelectedIndexChanged(object sender, EventArgs e)
        {
            long eventId;
            var selectedID = lstEvents.SelectedValue;
            Int64.TryParse(selectedID, out eventId);
            PrizeRedemptionDetails = null;
            PrizeRedemptionSplits = null;
            DisplayRedeemPrizes(eventId, Convert.ToString(UniversalPlayerId));
            EventDefinitionId = eventId;
            btnPrintShopping.Visible = true;
        }

        protected void imgSearchPlayerEvents_Click(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtPlayerId.Text))
                {
                    bool isParsed = false, _Archived = false;
                    btnPrintShopping.Visible = false;
                    bool isCardSwipe = false;
                    string uvPlayerId = string.Empty, externalPlayerID = string.Empty;
                    uvPlayerId = Utitlity.StringModifier.AdjustUniversalPlayerIdLength(txtPlayerId.Text.Trim(), out externalPlayerID);

                    ViewState["AdjustedPlayerID"] = Utitlity.StringModifier.DisplayPlayerID(uvPlayerId, externalPlayerID);

                    if (txtPlayerId.Text.Length != 11 && txtPlayerId.Text.Length != 9)
                    {
                        uvPlayerId = CardReader.GetUniversalPlayerID(ViewState["AdjustedPlayerID"].ToString(),
                                                                        CardTrack.Track2, out isParsed, out isCardSwipe);
                    }
                    else
                    {
                        isParsed = true;
                    }

                    ResetControls(0);
                    long PlayerExists = _dal.GetPlayerByID(uvPlayerId);
                    if (isParsed && !string.IsNullOrEmpty(uvPlayerId) && PlayerExists > 0)
                    {
                        UniversalPlayerId = uvPlayerId;
                        hidSearchPlayerId.Value = UniversalPlayerId;

                        BindPlayerBasicDetails(uvPlayerId);
                        PlayerManager objPM = new PlayerManager();
                        _Archived = objPM.PlayerArchived(PlayerId);
                        ConfigurationBLL obj = new ConfigurationBLL();
                        if ((!_objGroupPermission.DAPOVERRIDE && obj.usp_UC_IsPlayerDAP(uvPlayerId) == 1) || _Archived)
                        {
                            ShowAlertMessage(FUNCTION_NOT_ALLOWED, false);
                            lstEvents.Items.Clear();

                            lstEvents.DataSource = null;
                            lstEvents.DataBind();
                        }
                        else
                        {
                            BindPlayerEvents(uvPlayerId);
                        }

                        PrizeRedemptionDetails = null;
                        PrizeRedemptionSplits = null;
                        EventDefinitionId = 0;
                    }
                    else
                    {

                        string errorMsg = GlobalConstants.PlayerNotFound + '.';
                        if (isCardSwipe)
                            errorMsg = GlobalConstants.Invalid_CardSwipe_Error_Msg;

                        pnlPlayerDetailHeader.Visible = false;
                        aShowBucketBalance.Visible = false;
                        lblPlayerName.Text = EMPTY_STRING;
                        lblPlayerTier.Text = EMPTY_STRING;
                        lstEvents.Items.Clear();
                        lstEvents.DataSource = null;
                        lstEvents.DataBind();
                        ShowAlertMessage(errorMsg, false);
                        hidSearchPlayerId.Value = EMPTY_STRING;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        protected void txtQuantity_TextChanged(object sender, EventArgs e)
        {
            CalculateTotalRedeemPoint();
        }
    }
}

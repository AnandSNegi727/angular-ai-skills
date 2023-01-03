using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Ati.Buckets.Models.BO.BucketStore;
using Ati.Buckets.Models.BO.BucketView;
using BUSINESS.Enums;
using BUSINESS.Manager;
using BUSINESS.Utility;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Helpers;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.BUSINESS;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utils;
using static ATI.Loyalty.Common.Shared.CoreCommonEnums;
using EbBucketInfo = Ati.Buckets.Models.BO.BucketStore.BucketInfo;
using EbBucketViewInfo = Ati.Buckets.Models.BO.BucketView.BucketViewInfo;
using ATI.Loyalty.WebApp.Common;

namespace ATI.Loyalty.WebApp
{
    public partial class ConfigurationTiersSlice : BasePage
    {
        #region " Private Variables"

        SessionInfo objSessionInfo;
        private static string sb, adsgroup;
        private static bool _GlobalPrivillage;
        GroupPermissionInfo objGroupPermission;
        TierConfigManager objTierConfigManager = new TierConfigManager();
        private static Dictionary<int, bool> dictBucketViewIsCompMapping = new Dictionary<int, bool>();
        private const string EXPIRATION_RULE_DETAIL = "ExpirationRuleDetail";
        private const string DELETE = "D";
        private const string INSERT = "I";
        private const string UPDATE = "U";
        private const string TIER_BONUS = "TierBouns";
        private const string EXIST_SORT_ORDER = "ExistSortOrder";
        private const string TIER_ID = "TierId";
        private const string TIER_BONUS_ID = "TierBonusId";
        private const string CURRENCIES = "currencies";
        private const string BUCKET_VIEWS = "BucketsViews";
        private const string BUCKET_INFO = "BucketInfo";
        private const string DISPLAY_NAME = "DisplayName";
        private const string BUCKETVIEW_ID = "Id";
        private const string DEFAULT_BKT_VIEWS = "DefaultBucketView";
        private const string USER_SESSION_DATA = "UserSessionData";
        private const string LOGIN_PROPERTIES = "LoginProperties";
        private const string GROUPPERMISSIONS = "GROUPPERMISSIONS";
        private const string PLAYER_ID = "PlayerId";
        private const string AD_GROUP_LIST = "ADGroupList";
        private const string REDIRECTED_MSG = "RedirectedMessage";
        private const string VIEW_TIER_CONFIG_PERMISSION = "VIEWTIERCONFIG";
        private const string CONFIGURE_TIER_DETAIL_KEY = "ConfigureTierDetail";
        private const string ClubsInfo = "ClubsInfo";
        private const string PropertyInfo = "PropertyInfo";

        public List<int> ExistingSortOrder
        {
            get => (List<int>)ViewState[EXIST_SORT_ORDER];
            set => ViewState[EXIST_SORT_ORDER] = value;
        }
        private List<EbBucketInfo> _bucketInfoCollection => BucketApiHandler.ApiAccess.GetAllExtendedBuckets();
        private List<EbBucketViewInfo> _bucketViewCollection => BucketApiHandler.ApiAccess.GetAllBucketViews();

        enum RowIndex { No = 0, TierBonusId = 1, TierId = 2, BucketViewID = 3, BucketViewDisplayName = 4, Bonus = 5, ExpirationDays = 6, Delete = 7 }


        private DataTable dtTierBounses
        {
            get => (DataTable)ViewState[TIER_BONUS];
            set => ViewState[TIER_BONUS] = value;
        }

        private long TierId
        {
            get => ViewState[TIER_ID] != null ? (long)ViewState[TIER_ID] : 0;
            set => ViewState[TIER_ID] = value;
        }

        private int TierBonusId
        {
            get => Session[TIER_BONUS_ID] != null ? (int)Session[TIER_BONUS_ID] : 0;
            set => Session[TIER_BONUS_ID] = value;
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
                return (ViewState[CURRENCIES] != null)
                    ? (List<Currencies>)ViewState[CURRENCIES]
                    : null;
            }
            set
            {
                ViewState[CURRENCIES] = value;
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
                return (ViewState[BUCKET_INFO] != null)
                    ? (List<EbBucketInfo>)ViewState[BUCKET_INFO]
                    : null;
            }
            set
            {
                ViewState[BUCKET_INFO] = value;
            }
        }
        #endregion                

        #region " Page Load"
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (this.ValidatePageOnInitialization(VIEW_TIER_CONFIG_PERMISSION, string.Format(Localize(CONFIGURE_TIER_DETAIL_KEY), Global.TierDisplayName), ref objSessionInfo, ref objGroupPermission, CommonPopup))
                {
                    if (Session[GROUPPERMISSIONS] != null)
                    {
                        objSessionInfo = (SessionInfo)Session[USER_SESSION_DATA];
                        objGroupPermission = (GroupPermissionInfo)Session[GROUPPERMISSIONS];
                    }

                    if (!IsPostBack)
                    {
                        if (Session[PLAYER_ID] != null)
                            Session[PLAYER_ID] = null;

                        adsgroup = Convert.ToString(Session[AD_GROUP_LIST]);
                        sb = Convert.ToString(Session[LOGIN_PROPERTIES]);
                        UserSessionManager objUserSessionManager = new UserSessionManager();
                        _GlobalPrivillage = objUserSessionManager.ADGroupValidateGlobal(adsgroup);
                        TierBonusId = 0;
                        TierId = 0;
                        dtTierBounses = null;
                        BindTier();
                        SearchTier();
                        BindBucketView();
                        if (BucketInfoCollection == null)
                        {
                            BucketInfoCollection = BucketApiHandler.ApiAccess.GetAllExtendedBuckets();
                        }

                        PanelVisibility(true);

                        if (Session[REDIRECTED_MSG] != null)
                        {

                            if (Session[REDIRECTED_MSG].ToString().Equals(Localize("LblTierAddedMsg"), StringComparison.CurrentCultureIgnoreCase) || Session[REDIRECTED_MSG].ToString().Equals(Localize("LblTierUpdatedMsg"), StringComparison.CurrentCultureIgnoreCase))
                                SetMessage(false, true, Session[REDIRECTED_MSG].ToString());

                            Session[REDIRECTED_MSG] = null;
                        }
                    }
                    BindCustomGrid(dtTierBounses);
                }
                else
                {
                    this.OnErrorWhileLoadingPage();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        #endregion

        #region "Bind Tier"

        private void BindTier()
        {
            try
            {
                DataSet dsTier = new DataSet();
                dsTier = objTierConfigManager.GetTierConfigSliceDetals();
                if (dsTier.Tables.Count > 0)
                {
                    if (dsTier.Tables[0].Rows.Count > 0)
                    {
                        ViewState["TierDataset"] = dsTier;

                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindTier", Localize("PageName"), ex.ToString());
            }
        }

        #endregion


        #region Currency Logic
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
        protected string GetFormatedBalance(string bucketViewName, decimal amount)
        {
            string formattedAmount = string.Empty;
            var bucketCurrency = GetCurrency(bucketViewName);
            var bucketVeiwPrecisionValue = bucketCurrency.Item1;
            var currencyId = bucketCurrency.Item2;
            var currencySymbol = GetCurrencySymbol(currencyId);
            var amountStr = GetDecimalFormat(bucketVeiwPrecisionValue, amount);
            formattedAmount = string.Format("{0}{1}", currencySymbol?.ToString() ?? string.Empty, amountStr);
            return formattedAmount;
        }

        private string GetDecimalBal(string bucketViewName, decimal amount)
        {
            string formattedAmount = string.Empty;
            var bucketCurrency = GetCurrency(bucketViewName);
            var bucketVeiwPrecisionValue = bucketCurrency.Item1;
            var amountStr = GetDecimalFormat(bucketVeiwPrecisionValue, amount);
            formattedAmount = string.Format("{0}", amountStr);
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
            var bucketView = BucketViewCollection.SingleOrDefault(bv => bv.DisplayName.Equals(bucketViewName, StringComparison.InvariantCultureIgnoreCase));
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
            var bucket = BucketInfoCollection?.FirstOrDefault(b => b.ID.Equals(bucketId));
            var dataPrecision = Convert.ToInt32(bucket?.DataPrecision);

            return new Tuple<int, int>(dataPrecision, Convert.ToInt32(bucket?.CurrencyID));
        }

        #endregion

        #region Bind EB Buckets
        private void BindBucketView()
        {
            // Primary bucket view id

            List<BucketViewInfo> extendedBucketViewList = _bucketViewCollection
                                                   ?.Where(x => (!x.PrimaryBucketViewId.HasValue || x.PrimaryBucketViewId == 0)
                                                   )?.ToList();

            if (extendedBucketViewList != null && extendedBucketViewList.Any())
            {
                List<EbBucketViewInfo> lstValidBucketViews = ValidateBucketViews(extendedBucketViewList);
                if (BucketViewCollection == null)
                {
                    BucketViewCollection = lstValidBucketViews;
                }
                if (objGroupPermission.EDITTIERCONFIG)
                {
                    ddlDefaultBuckets.DataSource = lstValidBucketViews;
                    ddlDefaultBuckets.DataTextField = DISPLAY_NAME;
                    ddlDefaultBuckets.DataValueField = BUCKETVIEW_ID;
                    ddlDefaultBuckets.DataBind();
                }
                else
                {
                    ddlDefaultBuckets.Items.Clear();
                }
            }
        }

        private List<EbBucketViewInfo> ValidateBucketViews(List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> bucketViewsList)
        {
            // Get all active consolidatedbucketviews whoses ny one of the bucket is active/notstarted
            // Get active Defaultbucketviews who not part of consolidated bucket view and their bucket is on active/notstarted state

            List<EbBucketViewInfo> extendedBucketViewList = bucketViewsList;
            List<BucketInfo> bucketInfos = BucketApiHandler.ApiAccess.GetAllExtendedBuckets();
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

            Session[DEFAULT_BKT_VIEWS] = defaultbucketviews;
            return defaultbucketviews.OrderBy(x => x.DisplayName).ToList();
        }

        private bool IsBucketValid(Ati.Buckets.Models.BO.BucketStore.BucketInfo bucketInfo, DateTime currentPropertyDateTime)
        {
            if (bucketInfo == null)
            {
                return false;
            }
            var bucketStatuses = new[] {BucketStatus.Active };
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
                    StringBuilder sb = (StringBuilder)Session[LOGIN_PROPERTIES];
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

        #region " Private methods"

        private bool IsRequired(TextBox one, string msg)
        {
            if (one.Text == "")
            {
                SetMessage(true, false, msg + Localize("IsReqMsg"));
                return true;
            }
            else
            {
                return false;
            }
        }
        private bool IsValidInt(TextBox one, string msg)
        {
            int tmp;
            if (!int.TryParse(one.Text, out tmp))
            {
                SetMessage(true, false, msg + Localize("IsReqMsg"));
                return true;
            }
            else
            {
                if (tmp < 0)
                {
                    SetMessage(true, false, msg + Localize("IsReqMsg"));
                    return true;
                }
                return false;
            }
        }
        private bool IsValidDecimal(TextBox one, string msg)
        {
            Decimal tmp;
            if (one.Text.Split('.')[0].Length > 10)
            {
                SetMessage(true, false, msg + Localize("IsInvalidMsg"));
                return true;
            }
            if (!Decimal.TryParse(one.Text, out tmp))
            {
                SetMessage(true, false, msg + Localize("IsInvalidMsg"));
                return true;
            }
            else
            {
                if (tmp < 0)
                {
                    SetMessage(true, false, msg + Localize("IsInvalidMsg"));
                    return true;
                }
                return false;
            }
        }
        private bool IsValidDateTime(TextBox one, string msg)
        {
            DateTime tmp;
            if (!DateTime.TryParse(one.Text, out tmp))
            {
                SetMessage(true, false, msg + Localize("IsInvalidMsg"));
                return true;
            }
            else
            {
                return false;
            }
        }
        private bool ValidTier()
        {
            SetMessage(false, false, string.Empty);
            if (IsRequired(txtTierName, Localize("ValidTierName"))) return false;
            if (IsValidInt(txtThreshold, Localize("ValidTierThreshold"))) return false;
            if (IsValidInt(txtSortOrder, Localize("SortOrderTxt"))) return false;

            return true;
        }
        
        private void DisplayTier(long tierID)
        {
            ResetTier();
            SetMessage(false, false, string.Empty);
            DataSet dsTier = objTierConfigManager.GetAllUC_X_Tiers();

            //Search for the given tier ID.
            DataRow row = null;
            for (int i = 0; i < dsTier.Tables[0].Rows.Count; i++)
            {
                if (Convert.ToInt64(dsTier.Tables[0].Rows[i][TIER_ID]) == tierID)
                {
                    row = dsTier.Tables[0].Rows[i];
                    break;
                }
            }

            if (row != null)
            {
                txtTierName.Text = row["TierName"].ToString();
                txtThreshold.Text = Convert.ToInt64(row["TierThreshold"]).ToString();
                txtSortOrder.Text = Convert.ToInt64(row["SortOrder"]).ToString();
                txtAtiTierID.Text = row["ATITierID"].ToString();
                txtBallyCardLevel.Text = row["BallyTierID2"].ToString();
                txtBallyTierLevel.Text = row["BallyTierID"].ToString();
                chkActive.Checked = Convert.ToBoolean(row["Active"]);
                chkAutoPromote.Checked = Convert.ToBoolean(row["AutoPromote"]);
                chkAutoDemote.Checked = Convert.ToBoolean(row["AutoDemote"]);
                chkInvitationOnly.Checked = Convert.ToBoolean(row["InvitationOnly"]);
                chkDiaplayExpiration.Checked = row.IsNull("DiaplayExpiration") ? false : Convert.ToBoolean(row["DiaplayExpiration"]);
                chkPrintExpirationDate.Checked = row.IsNull("PrintExpirationDate") ? false : Convert.ToBoolean(row["PrintExpirationDate"]);
                chkVisible.Checked = Convert.ToBoolean(row["Visible"]);                
            }

        }

        private void ResetTier()
        {
            hidTierID.Value = "";
            txtTierName.Text = "";
            txtThreshold.Text = "";
            txtSortOrder.Text = "";
            txtAtiTierID.Text = "";
            txtBallyCardLevel.Text = "";
            txtBallyTierLevel.Text = "";
            chkActive.Checked = false;
            chkAutoPromote.Checked = false;
            chkAutoDemote.Checked = false;
            chkInvitationOnly.Checked = false;
            chkDiaplayExpiration.Checked = false;
            chkPrintExpirationDate.Checked = false;
            chkVisible.Checked = false;
        }

        private void SearchTier()
        {
            SetMessage(false, false, string.Empty);
            DataSet dsTier = new DataSet();

            try
            {
                dsTier = objTierConfigManager.GetAllUC_X_Tiers();

                if (dsTier.Tables.Count > 0 && dsTier.Tables[0].Rows.Count > 0)
                {
                    DataSet dsFilteredTier = new DataSet();
                    DataTable dtFilteredTable = new DataTable();

                    DataColumn dc1 = new DataColumn("TierID", typeof(long));
                    dtFilteredTable.Columns.Add(dc1);

                    DataColumn dc2 = new DataColumn("TierName", typeof(string));
                    dtFilteredTable.Columns.Add(dc2);

                    string search = txtFilter.Text.Trim().ToLower();

                    ExistingSortOrder = new List<int>();
                    //Copy the dataset but omit entries that don't have the filter criteria.
                    foreach (DataRow row in dsTier.Tables[0].Rows)
                    {
                        ExistingSortOrder.Add((int)row["SortOrder"]);
                        if (row["TierName"].ToString().ToLower().Contains(search))
                        {
                            DataRow newRow = dtFilteredTable.NewRow();
                            newRow["TierID"] = row["TierID"];
                            newRow["TierName"] = row["TierName"];
                            dtFilteredTable.Rows.Add(newRow);
                        }
                    }

                    dsFilteredTier.Tables.Add(dtFilteredTable);

                    if (dsFilteredTier.Tables[0].Rows.Count > 0)
                    {
                        lstTier.DataSource = dsFilteredTier;
                        lstTier.DataTextField = "TierName";
                        lstTier.DataValueField = "TierID";
                        lstTier.DataBind();
                    }
                    else
                    {
                        SetMessage(true, false, Localize("NoTierMatchMsg"));
                    }
                }
                else
                {
                    //No tiers returned.
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }

            ResetTier();
            btnSave.Visible = false;
        }
        /// <summary>
        /// Bind Tier Bonus for Tier
        /// </summary>
        private void BindTierBonus(long tierID, string action = "")
        {
            ClearTierBonusField();
            if (string.IsNullOrEmpty(action))
            {
                SetMessage(false, false, string.Empty);
            }

            var tierBonus = objTierConfigManager.GetTierBonuses(tierID);
            if(tierBonus != null)
			{
                dtTierBounses = tierBonus.Tables[0];
                BindCustomGrid(tierBonus.Tables[0]);
            }           
            ddlDefaultBuckets_SelectedIndexChanged(null, null);
        }

        /// <summary>
        /// Shows and hides promo expiration.
        /// </summary>
        /// <param name="isExisting">if set to <c>true</c> [is existing].</param>
        private void ShowHidePromoExpiration(bool isPromoSelected)
        {
            dvExpiration.Visible = isPromoSelected;
            txtExpirationDays.Visible = lblGamingDay.Visible = chkNoExpiration.Visible = lblNoExpiration.Visible = lblExpiryDaysStar.Visible = rfv_txtExpirationDays.Enabled = isPromoSelected;
            if (!txtExpirationDays.Visible)
            {
                txtExpirationDays.Text = null;
            }

            if (isPromoSelected)
            {
                Tuple<string, bool> expirationDetail;

                var _expirationRuleManager = new ExpirationRulesBucketManager();
                var transactionalDal = new BucketTransactionManager();
                UC_X_TransactionType adjustmentTransactionType = transactionalDal.GetTransactionTypes(transactionTypeName: EnumHelper.GetEnumDescription(CoreCommonEnums.TransactionTypeEnum.Adjustment))?.FirstOrDefault<UC_X_TransactionType>();
                List<ExpirationRuleInfo> _promoDollarRules = _expirationRuleManager.GetPromoDollarExpirationRules();
                ExpirationRuleInfo expirationRule = _promoDollarRules.FirstOrDefault(x => x.ExpirationRuleTransactionTypeInfo.FirstOrDefault().TransactionTypeName.Equals(adjustmentTransactionType.TransactionTypeName));
                if (expirationRule != null)
                {
                    expirationDetail = new Tuple<string, bool>(expirationRule.RangeTimePeriodValue.ToString(), expirationRule.Active);

                }
                else
                {
                    expirationDetail = new Tuple<string, bool>(string.Empty, false);
                }
                ViewState[EXPIRATION_RULE_DETAIL] = expirationDetail;
                this.DisplaySavedExpirationData(expirationDetail.Item1);
            }
        }

        /// <summary>
        /// Displays the saved expiration data.
        /// </summary>
        /// <param name="isExpiration">if set to <c>true</c> [is expiration].</param>
        /// <param name="expirationDays">The expiration days.</param>
        /// <param name="manualUnchecked">if set to <c>true</c> [manual unchecked].</param>
        private void DisplaySavedExpirationData(string expirationDays)
        {
            bool isExpiration = !expirationDays.Equals(GlobalConstants.ZERO, StringComparison.InvariantCultureIgnoreCase);
            lblExpiryDaysStar.Visible = isExpiration;
            chkNoExpiration.Checked = !isExpiration;
            txtExpirationDays.Text = isExpiration ? expirationDays : string.Empty;
            txtExpirationDays.Enabled = rfv_txtExpirationDays.Enabled = isExpiration && objGroupPermission.EDITTIERCONFIG;
            chkNoExpiration.Enabled = objGroupPermission.EDITTIERCONFIG;
        }

        private void BindCustomGrid(DataTable data)
        {
            uc_CustomGridview1.DataSource = data;
            uc_CustomGridview1.DataKeyNames = new string[] { TIER_BONUS_ID };
            uc_CustomGridview1.DataBind();
        }

        private DateTime CombineDateAndTime(string cmbdate, string cmbtime)
        {
            DateTime date = Convert.ToDateTime(cmbdate);
            DateTime time = Convert.ToDateTime(cmbtime);
            return new DateTime(date.Year, date.Month, date.Day, time.Hour, time.Minute, 0);
        }

        #endregion

        #region " Control Events"

        protected void btnApplyFilter_Click(object sender, ImageClickEventArgs e)
        {
            SearchTier();
        }

        protected void TxtFilter_OnTextChanged(object sender, EventArgs e)
        {
            SearchTier();
        }

        protected void lstTier_SelectedIndexChanged(object sender, EventArgs e)
        {
            TierId = Convert.ToInt64(lstTier.SelectedValue);
            PanelVisibility(true);
            DisplayTier(TierId);
            BindTierBonus(TierId);
            btnSave.Visible = objGroupPermission.EDITTIERCONFIG;
            pnlInnerProperty.Enabled = btnSave.Visible;
            lnkAddTier.Visible = objGroupPermission.ADDTIERCONFIG && objGroupPermission.EDITTIERCONFIG;
            btnDelTierBonus.Visible = false;
        }

        protected void btnAddTier_Click(object sender, EventArgs e)
        {
            SetMessage(false, false, string.Empty);
            lstTier.SelectedIndex = -1;
            TierId = 0;
            TierBonusId = 0;
            ResetTier();
            btnSave.Visible = objGroupPermission.EDITTIERCONFIG;
            pnlInnerProperty.Enabled = btnSave.Visible;
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            SetMessage(false, false, string.Empty);
            lstTier.SelectedIndex = -1;
            TierId = 0;            
            ResetTier();
            btnSave.Visible = false;
            pnlInnerProperty.Enabled = btnSave.Visible;
        }

        protected void btnDeleteTier_Click(object sender, EventArgs e)
        {
            try
            {
                if (lstTier.SelectedIndex != -1)
                {
                    long tierId = Convert.ToInt64(lstTier.SelectedValue);
                    objTierConfigManager.DeleteTierSliceDetails(tierId);
                    Session[REDIRECTED_MSG] = Localize("TierDeletedTxt");
                    Response.Redirect("ConfigurationTiersSlice.aspx");
                }
            }
            catch (Exception ex)
            {
                SetMessage(true, false, Localize("TierDeleteErrMsg"));
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        protected void txtSortOrder_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtSortOrder.Text.Trim()))
            {
                int sortOrderNo = Convert.ToInt32(txtSortOrder.Text.Trim());
                bool isExist = ExistingSortOrder.IndexOf(sortOrderNo) != -1;
                if (isExist)
                {
                    SetMessage(false, true, Localize("SORT_ORDER_EXITS"));
                    txtSortOrder.Text = string.Empty;
                    txtSortOrder.Focus();
                }
                else
                {
                    SetMessage(false, false, string.Empty);
                }
            }
        }

        protected void lnkTierDefinition_Click(object sender, EventArgs e)
        {
            PanelVisibility(true);
        }

        protected void lnkTierBonus_Click(object sender, EventArgs e)
        {
            if (TierId > 0)
            {
                PanelVisibility(false);
            }
            else
            {
                SetMessage(true, false, Localize("SELECT_TIER_FIRST"));
            }

        }
        private void PanelVisibility(bool isTierDefinition)
        {
            SetMessage(false, false, string.Empty);
            lnkAddTier.Visible = objGroupPermission.ADDTIERCONFIG && objGroupPermission.EDITTIERCONFIG;
            lnkAddTier.ToolTip = $"{Globalize(GlobalResourceKeys.ADD_KEY)} {Global.TierDisplayName}";
            btnSave.Visible = isTierDefinition && objGroupPermission.EDITTIERCONFIG && (TierId > 0 || objGroupPermission.ADDTIERCONFIG);            
            pnlInnerProperty.Visible = btnCancel.Visible = isTierDefinition;
            btnCancelTierBonus.Visible = btnSaveTierBonus.Visible = pnlTierBouns.Visible = !isTierDefinition;             
            ViewState[EXPIRATION_RULE_DETAIL] = null;

            if (ddlDefaultBuckets.Items.Count > 0)
            {
                ddlDefaultBuckets.SelectedIndex = 0;
            }
            if (isTierDefinition)
            {
                TierBonusId = 0;
                lnkTierDefinition.AddCssClass("active");
                lnkTierBonus.RemoveCssClass("active");
            }
            else
            {
                btnSaveTierBonus.Visible = !isTierDefinition && objGroupPermission.EDITTIERCONFIG;
                ddlDefaultBuckets.Enabled = !isTierDefinition && objGroupPermission.EDITTIERCONFIG;
                txtBonus.Enabled = !isTierDefinition && objGroupPermission.EDITTIERCONFIG;
                pnlTierBouns.Enabled = !isTierDefinition && objGroupPermission.EDITTIERCONFIG;
                ddlDefaultBuckets_SelectedIndexChanged(null, null);
                lnkTierBonus.AddCssClass("active");
                lnkTierDefinition.RemoveCssClass("active");
            }
            btnDelTierBonus.Visible = TierBonusId > 0 && objGroupPermission.EDITTIERCONFIG ? true : false;
        }

        #region Grid Events

        protected void uc_CustomGridview1_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                //Hiding the ADTLevelId column & Active Column
                e.Row.Cells[(int)RowIndex.TierBonusId].Visible = false;
                e.Row.Cells[(int)RowIndex.TierId].Visible = false;
                e.Row.Cells[(int)RowIndex.BucketViewID].Visible = false;
                e.Row.Cells[(int)RowIndex.ExpirationDays].Visible = false;
                e.Row.Cells[(int)RowIndex.Delete].Visible = false;

                e.Row.Cells[(int)RowIndex.BucketViewDisplayName].Width = Unit.Percentage(50);
                e.Row.Cells[(int)RowIndex.Bonus].Width = Unit.Percentage(50);
                e.Row.Cells[(int)RowIndex.BucketViewDisplayName].Text = Localize("BUCKET_NAME");
                e.Row.Cells[(int)RowIndex.Bonus].Text = Localize("Bonus");


            }
            else if (e.Row.RowType == DataControlRowType.DataRow)
            {
                decimal bonus = 0;
                e.Row.Cells[(int)RowIndex.TierBonusId].Visible = false;
                e.Row.Cells[(int)RowIndex.TierId].Visible = false;
                e.Row.Cells[(int)RowIndex.BucketViewID].Visible = false;
                e.Row.Cells[(int)RowIndex.ExpirationDays].Visible = false;
                e.Row.Cells[(int)RowIndex.Delete].Visible = false;

                e.Row.Cells[(int)RowIndex.BucketViewDisplayName].Width = Unit.Percentage(40);
                e.Row.Cells[(int)RowIndex.Bonus].Width = Unit.Percentage(40);

                Decimal.TryParse(e.Row.Cells[(int)RowIndex.Bonus].Text, out bonus);
                e.Row.Cells[(int)RowIndex.BucketViewDisplayName].ToolTip = e.Row.Cells[(int)RowIndex.BucketViewDisplayName].Text;
                string bonusValue = GetFormatedBalance(e.Row.Cells[(int)RowIndex.BucketViewDisplayName].Text, bonus);

                e.Row.Cells[(int)RowIndex.Bonus].ToolTip = e.Row.Cells[(int)RowIndex.Bonus].Text = bonusValue;
                if (e.Row.Cells[(int)RowIndex.BucketViewDisplayName].Text.Length > 15)
                {
                    e.Row.Cells[(int)RowIndex.BucketViewDisplayName].Text = $@"{e.Row.Cells[(int)RowIndex.BucketViewDisplayName].Text.Substring(0, 13)}..";
                }

            }
        }

        protected void uc_CustomGridview1_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                var gridView = (GridView)sender;
                var row = gridView.SelectedRow;
                var rowIndex = gridView.SelectedIndex;

                row.Cells[(int)RowIndex.BucketViewID].Visible = false;
                row.Cells[(int)RowIndex.ExpirationDays].Visible = false;
                row.Cells[(int)RowIndex.TierBonusId].Visible = false;

                gridView.HeaderRow.Cells[(int)RowIndex.BucketViewDisplayName].Text = Localize("BUCKET_NAME");
                gridView.HeaderRow.Cells[(int)RowIndex.Bonus].Text = Localize("Bonus");

                hdnRowIndex.Value = rowIndex.ToString();

                ddlDefaultBuckets.SelectedValue = row.Cells[(int)RowIndex.BucketViewID].Text;
                PopulateTierBonusValue();
                TierBonusId = Convert.ToInt32(row.Cells[(int)RowIndex.TierBonusId].Text);
                SetMessage(false, false, string.Empty);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }



        #endregion
        protected void uc_CustomGridview1_PageIndexChanged(object sender, EventArgs e)
        {
            try
            {
                var gridView = (GridView)sender;
                var row = gridView.SelectedRow;
                var rowIndex = gridView.SelectedIndex;

                hdnRowIndex.Value = rowIndex.ToString();
                gridView.HeaderRow.Cells[(int)RowIndex.BucketViewDisplayName].Text = Localize("BUCKET_NAME"); ;
                gridView.HeaderRow.Cells[(int)RowIndex.Bonus].Text = Localize("Bonus");

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        protected void uc_CustomGridview1_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            BindTierBonus(Convert.ToInt64(lstTier.SelectedValue));
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (objGroupPermission.EDITTIERCONFIG && ValidTier())
            {
                string tierName = txtTierName.Text.Trim();
                decimal threshold = Convert.ToDecimal(txtThreshold.Text.Trim());
                int sortOrder = Convert.ToInt32(txtSortOrder.Text.Trim());
                string atiTierId = txtAtiTierID.Text.Trim();
                string ballyTierId = txtBallyTierLevel.Text.Trim();
                string ballyTierId2 = txtBallyCardLevel.Text.Trim();

                bool activeFlag = chkActive.Checked;
                bool autoPromote = chkAutoPromote.Checked;
                bool autoDemote = chkAutoDemote.Checked;
                bool invitationOnly = chkInvitationOnly.Checked;
                bool diaplayExpiration = chkDiaplayExpiration.Checked;
                bool printExpirationDate = chkPrintExpirationDate.Checked;
                bool visible = chkVisible.Checked;

                if (lstTier.SelectedIndex == -1)
                {
                    objTierConfigManager.InsertTierSliceDetails(0, tierName, threshold, autoPromote, autoDemote, invitationOnly, visible, sortOrder, true, objSessionInfo.LoginName, atiTierId, ballyTierId, ballyTierId2, diaplayExpiration, printExpirationDate);
                    Session[REDIRECTED_MSG] = Localize("LblTierAddedMsg");
                }
                else
                {
                    long tierID = Convert.ToInt64(lstTier.SelectedValue);
                    objTierConfigManager.UpdateSliceStatus(tierID, tierName, threshold, autoPromote, autoDemote, invitationOnly, visible, sortOrder, activeFlag, objSessionInfo.LoginName, atiTierId, ballyTierId, ballyTierId2, diaplayExpiration, printExpirationDate);
                    Session[REDIRECTED_MSG] = Localize("LblTierUpdatedMsg");
                }

                #region Invalidate cache
                List<string> cacheKeys = new List<string>();
                cacheKeys.Add(ClubsInfo);
                try
                {
                    ApiHelper.RestApiAccess.InvalidateCache(cacheKeys, PropertyInfo);
                }
                catch (Exception ex)
                {
                    LoggingManager.WriteError(ex);
                }               
                #endregion

                //Reload Data after Save
                Response.Redirect("ConfigurationTiersSlice.aspx");
            }
        }

        /// <summary>
        /// Cancel the Tier Configuration Action.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void CancelTierConfigurationAction(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }

        /// <summary>
        /// Called when [error while loading page].
        /// </summary>
        private void OnErrorWhileLoadingPage()
        {
            pnlTier.Visible = false;
            pnlTier.Enabled = false;
        }
        #endregion

        #region Save and Update Tier Bonus

        protected void btnSaveTierBonus_Click(object sender, EventArgs e)
        {
            // Check permission
            if (objGroupPermission.EDITTIERCONFIG)
            {
                decimal bonus = 0;
                int? expirationDays = 0;
                bool isValiData = true;
                string msg = string.Empty;
                bool isAnyLocalControlledProperty = false;
                string action = TierBonusId == 0 ? INSERT : UPDATE; ;
                isValiData = ValidateTierBonus(DBAction.INSERT, out bonus, out expirationDays);

                if (isValiData)
                {
                    txtBonus.Text = bonus.ToString();
                    txtExpirationDays.Text = Convert.ToString(expirationDays);
                    if (IsUniversalPromo(ddlDefaultBuckets.SelectedItem.Text))
                    {
                        ConfigurationPropertyManager objPropertyManager = new ConfigurationPropertyManager();
                        var dsProperties = objPropertyManager.GetProperty(null, true);
                        isAnyLocalControlledProperty = dsProperties != null && dsProperties.Tables.Count > 0 && dsProperties.Tables[0].AsEnumerable().Any(r => App_Constants.AppConstants.Active.Equals(r.Field<string>(App_Constants.AppConstants.Active)) && GlobalConstants.LOCAL_PROPERTY_METHOD.Equals(r.Field<string>(GlobalConstants.PBT_PROMO_METHOD)));
                    }

                    if (isAnyLocalControlledProperty)
                    {
                        ShowConfirmationPopup(Localize("LocalControlledUniversalPromoWarning"), action);
                    }
                    else if (TierBonusId != 0)
                    {
                        msg = Localize("CONFIRM_TIER_UPDATE_MSG");
                        ShowConfirmationPopup(msg, action);
                    }
                    else
                    {
                        msg = Localize("CONFIRM_TIER_INSERT_MSG");
                        ShowConfirmationPopup(msg, action);
                    }

                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void ddlDefaultBuckets_SelectedIndexChanged(object sender, EventArgs e)
        {
            ClearTierBonusField();
            if (sender != null)
            {
                SetMessage(false, false, string.Empty);
            }   
            PopulateTierBonusValue();  
        }

        private void ClearTierBonusField()
        {
            txtBonus.Text = string.Empty;
            dvExpiration.Visible = false;
            txtExpirationDays.Text = string.Empty;
            TierBonusId = 0;
            btnSaveTierBonus.Text = Globalize("Add");
            btnDelTierBonus.Visible = false;
        }

        private void PopulateTierBonusValue()
        {
            short bucketViewId = 0;
            ClearTierBonusField();
            if (ddlDefaultBuckets.Items.Count > 0)
            {
                bucketViewId = Convert.ToInt16(ddlDefaultBuckets.SelectedValue);
                bool isUniversalPromo = IsUniversalPromo(ddlDefaultBuckets.SelectedItem.Text);
                if (dtTierBounses != null)
                {
                    var tierBonus = dtTierBounses.AsEnumerable().Where(dr => dr.Field<short>("BucketViewID") == bucketViewId).FirstOrDefault();
                    if (tierBonus != null)
                    {
                        decimal bonusAmt = Convert.ToDecimal(tierBonus["Bonus"]);
                        string bucketViewName = tierBonus["BucketViewDisplayName"].ToString();
                        ShowHidePromoExpiration(isUniversalPromo);
                        dvExpiration.Visible = isUniversalPromo;
                        if(!string.IsNullOrEmpty(tierBonus["ExpirationDays"].ToString()))
                        {
                            txtExpirationDays.Text = tierBonus["ExpirationDays"].ToString();
                        }                                               
                        chkNoExpiration.Checked = string.IsNullOrEmpty(txtExpirationDays.Text) || txtExpirationDays.Text.Equals(GlobalConstants.ZERO, StringComparison.InvariantCultureIgnoreCase);
                        txtExpirationDays.Enabled = !chkNoExpiration.Checked;
                        TierBonusId = Convert.ToInt32(tierBonus["TierBonusId"]);
                        txtBonus.Text = GetDecimalBal(bucketViewName, bonusAmt);
                        btnDelTierBonus.Visible = true;
                        btnSaveTierBonus.Text = Globalize("Update");
                    }
                    else
                    {
                        ShowHidePromoExpiration(isUniversalPromo);
                    }

                }
                else
                {
                    ShowHidePromoExpiration(isUniversalPromo);
                }
            }
        }

        /// <summary>
        /// Check If selected bucket is Universal Promo
        /// </summary>
        /// <param name="bucketViewName"></param>
        /// <returns></returns>
        private bool IsUniversalPromo(string bucketViewName)
        {
            bool isUniversalPromo = false;
            if (BucketViewCollection != null)
            {
                string xmlName = BucketViewCollection.Where(x => x.DisplayName.Equals(bucketViewName)).Select(y => y.Name).FirstOrDefault();
                isUniversalPromo = xmlName.Equals(GlobalConstants.UNIVERSAL_PROMO, StringComparison.InvariantCultureIgnoreCase);
            }
            return isUniversalPromo;
        }

        private void SaveTierBonus()
        {
            try
            {
                int bucketViewId = Convert.ToInt32(ddlDefaultBuckets.SelectedValue);
                decimal bonus = 0;
                int expirationDays = 0;

                Int32.TryParse(txtExpirationDays.Text, out expirationDays);
                Decimal.TryParse(txtBonus.Text, out bonus);

                if (TierId != 0 && TierBonusId == 0)
                {
                    objTierConfigManager.AddTierBonus(bucketViewId, TierId, bonus, objSessionInfo.LoginName, expirationDays);
                    SetMessage(false, true, Localize("TIER_BONUS_SAVE_MSG"));

                }
                else if (TierId != 0 && TierBonusId != 0)
                {
                    objTierConfigManager.UpdateTierBonusData(TierBonusId, bonus, objSessionInfo.LoginName, expirationDays);
                    SetMessage(false, true, Localize("TIER_BONUS_UPDATE_MSG"));
                }

                ClearTierBonusField();
                BindTierBonus(TierId, "SAVE");
                HideConfirmPopup();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }

        }

        /// <summary>
        /// Delete Tier Bonus
        /// </summary>
        /// <param name="tierBonusId"></param>
        private void DeleteTierBonus(int tierBonusId)
        {
            bool isSuccess = objTierConfigManager.DeleteTierBonus(tierBonusId, objSessionInfo.LoginName);
            if (isSuccess)
            {
                SetMessage(false, true, Localize("TIER_BONUS_DEL_MSG"));
                BindTierBonus(TierId, "DELETE");
                HideConfirmPopup();
            }
        }

        private void HideConfirmPopup()
        {
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "Alert Popup", "HideConfirmPopup();", true);
            UpdateAlertModelPopup.Update();
        }

        /// <summary>
        /// Show confirmation popup
        /// </summary>
        private void ShowConfirmationPopup(string msg, string action)
        {
            ViewState["Action"] = action;            
            lblConfirmMsg.Text = msg;
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "Alert Popup", "ShowConfirmPopup();", true);
            updConfirmation.Update();
        }
        private void SetMessage(bool error, bool success, string message)
        {
            errormessage.Visible = error;
            successmessage.Visible = success;
            lblSuccessMessage.Text = success ? message : string.Empty;
            lblErrorMessage.Text = error ? message : string.Empty;
        }

        protected void btnConfirmOk_Click(object sender, EventArgs e)
        {
            if (ViewState["Action"].ToString().Equals(DELETE, StringComparison.InvariantCultureIgnoreCase))
            {
                DeleteTierBonus(TierBonusId);
            }
            else
            {
                SaveTierBonus();
            }
        }


        /// <summary>
        /// Validates the tier bonus.
        /// </summary>
        /// <param name="dbAction">The database action.</param>
        /// <param name="bonusAmount">The bonus amount.</param>
        /// <param name="expirationDays">The expiration days.</param>
        /// <returns></returns>
        private bool ValidateTierBonus(DBAction dbAction, out decimal bonusAmount, out int? expirationDays)
        {
            bool isValidData = true;
            expirationDays = null;
            bonusAmount = 0;
            int errorCounts = 0;
            StringBuilder errorMessageBuilder = new StringBuilder();
            switch (dbAction)
            {
                case DBAction.INSERT:
                case DBAction.UPDATE:
                    {
                        if (string.IsNullOrEmpty(txtBonus.Text))
                        {
                            errorCounts++;
                            isValidData = false;
                            errorMessageBuilder.AppendLine($"{Localize("BONUS_MANDATORY")}");
                        }
                        else if (!decimal.TryParse(txtBonus.Text, out bonusAmount) || bonusAmount <= 0 || !this.IsSqlDecimal(bonusAmount))
                        {
                            errorCounts++;
                            isValidData = false;
                            errorMessageBuilder.AppendLine($"{Localize("InvalidNumberMessage")}");
                        }

                        int expDays;
                        if (!string.IsNullOrEmpty(txtExpirationDays.Text) && dvExpiration.Visible && !chkNoExpiration.Checked)
                        {
                            if (!int.TryParse(txtExpirationDays.Text, out expDays) || expDays <= 0)
                            {
                                errorCounts++;
                                isValidData = false;
                                errorMessageBuilder.AppendLine($"{GlobalConstants.BULLET_HTML_CODE} {Localize("InvalidExpirationDays")}");
                            }
                            else
                            {
                                expirationDays = expDays;
                            }
                        }
                    }
                    break;
                case DBAction.DELETE:
                    break;
            }

            if (!isValidData)
            {
                string error = errorCounts > 1 ? errorMessageBuilder.ToString().Replace(Environment.NewLine, "<br/>").Trim() : errorMessageBuilder.ToString().Replace(GlobalConstants.BULLET_HTML_CODE, string.Empty).Trim();
                SetMessage(true, false, error);
            }

            return isValidData;
        }

        protected void chkNoExpiration_CheckedChanged(object sender, EventArgs e)
        {
            string expirationDays = null;
            if (!chkNoExpiration.Checked)
            {
                Tuple<string, bool> expirationDetail = ViewState[EXPIRATION_RULE_DETAIL] as Tuple<string, bool>;
                if (expirationDetail != null)
                {
                    expirationDays = expirationDetail.Item1;
                }
            }

            lblExpiryDaysStar.Visible = !chkNoExpiration.Checked;
            txtExpirationDays.Enabled = rfv_txtExpirationDays.Enabled = !chkNoExpiration.Checked;
            txtExpirationDays.Text = expirationDays;
        }

        protected void btnDelTierBonus_Click(object sender, EventArgs e)
        {
            if (objGroupPermission.EDITTIERCONFIG)
            {
                ShowConfirmationPopup(Localize("CNF_DELETE_MSG"), DELETE);
            }
            else
            {
                SetMessage(true, false, Localize("NO_PERMISSION"));
            }
        }

        protected void btnCancelTierBonus_Click1(object sender, EventArgs e)
        {
            PanelVisibility(true);
        }


        /// <summary>
        /// Determines whether [is SQL decimal] [the specified bonus amount].
        /// </summary>
        /// <param name="bonusAmount">The bonus amount.</param>
        /// <returns>
        ///   <c>true</c> if [is SQL decimal] [the specified bonus amount]; otherwise, <c>false</c>.
        ///   It will expect that number should be of 18,8 size, where 18 is precision and 8 is scale.
        ///   https://stackoverflow.com/questions/3987319/converting-column-decimal18-8-to-another-column-decimal18-18
        /// </returns>
        private bool IsSqlDecimal(decimal bonusAmount)
        {
            bool correctAmount;
            string[] parts = bonusAmount.ToString().Split('.');
            correctAmount = parts[0].Length < 11;
            correctAmount &= parts.Length == 2 ? parts[1].TrimEnd('0').Length < 9 : true;
            return correctAmount;
        }
        #endregion


    }
}
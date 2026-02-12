using Ati.Buckets.Models.BO;
using Ati.Buckets.Models.BO.BucketStore;
using Ati.Buckets.Models.BO.Comp;
using Ati.Buckets.Models.BO.Earnings;
using Ati.Buckets.Models.Enums;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Common.Business.Manager.Class;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Enum;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Models.BO.Group;
using ATI.Loyalty.Models.Enums.GroupsAndRewards;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.BUSINESS;
using ATI.Loyalty.WebApp.Common;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utils;
using BUSINESS.DAL;
using BUSINESS.Enums;
using BUSINESS.Utility;
using Entity;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Group = ATI.Loyalty.Models.BO.Group.Group;

namespace ATI.Loyalty.WebApp
{
    public partial class GroupBalanceRundown : BasePage
    {
        enum RowIndex
        {
            No = 0,
            TransactionDateTime = 1,
            UniversalPlayerID = 2,
            PropertyName = 3,
            TransactionType = 4,
            TransactionAmount = 5,
            AvailableBalance = 6,
            Status = 7,
            TransactionAmountToolTip = 8,
            AvailableBalanceToolTip = 9,
            TransactionID = 10,
            PropertyId = 11,
            IsVoid = 12,
            Action = 13,

        };

        #region CommonConstants
        private const string IS_OVERRIDE = "IsOverride";
        private const string ISNUMERICBUCKET = "IsNumericBucket";
        private const string PLAYER_FUNCTION = "PlayerFunction";
        private const string TRANSACTIONTYPEDESCRIPTION = "Description";
        private const string TRANSACTIONTYPEVALUE = "Value";
        private const string DATAPRECISION = "DataPrecision";
        private const string CURRENCYSYMBOL = "CurrencySymbol";
        private const string REWARDBUCKETVIEWID = "RewardBucketViewId";
        private const string BUCKETINFOKEY = "BUCKETINFOKEY";
        private const string GROUPBALANCE = "GroupBalance";
        private const string NUMERIC_BUCKET_CONVERION_RATE = "NumericBucketCoversionRate";
        private const string NUMERIC_BUCKET_CURRENCY_SYMBOL = "NumericBucketCurrencySymbol";
        #endregion

        #region ResxKeys
        private const string REWARDNOTCONFIGURED = "REWARDNOTCONFIGURED";
        private const string EXPIREDBUCKET = "EXPIREDBUCKET";
        private const string BUCKETNOTSTARTED = "BUCKETNOTSTARTED";
        private const string INACTIVEBUCKET = "INACTIVEBUCKET";
        private const string INACTIVEGRUOUP = "INACTIVEGRUOUP";
        private const string GROUPENDED = "GROUPENDED";
        private const string ADJUSTMENTFAILED = "ADJUSTMENTFAILED";
        private const string ADJUSTMENTSUCCESS = "ADJUSTMENTSUCCESS";
        private const string EMPTYAMOUNT = "EMPTYAMOUNT";
        private const string NEGATIVEAMOUNT = "NEGATIVEAMOUNT";
        private const string ZEROAMOUNT = "ZEROAMOUNT";
        private const string INVALIDAMOUNT = "INVALIDAMOUNT";
        private const string CONTACTADMINONERROR = "ContactAdminOnError";
        private const string ADJUSTMENTTRANINITIATORSTATUS = "Group Adjustment";
        #endregion

        #region Private Members
        private BucketInfo BucketInfo
        {
            get => (ViewState[BUCKETINFOKEY] != null) ? (BucketInfo)ViewState[BUCKETINFOKEY] : null;
            set => ViewState[BUCKETINFOKEY] = value;
        }

        private long? RewardBucketViewId
        {
            get => (ViewState[REWARDBUCKETVIEWID] != null) ? (long?)ViewState[REWARDBUCKETVIEWID] : (long)0;
            set => ViewState[REWARDBUCKETVIEWID] = value;
        }
        private bool IsNumericBucket
        {
            get => (ViewState[ISNUMERICBUCKET] != null) ? (bool)ViewState[ISNUMERICBUCKET] : false;
            set => ViewState[ISNUMERICBUCKET] = value;
        }
        private short DataPrecision
        {
            get => (ViewState[DATAPRECISION] != null) ? (short)ViewState[DATAPRECISION] : (short)0;
            set => ViewState[DATAPRECISION] = value;
        }
        private string CurrencySymbol
        {
            get => (ViewState[CURRENCYSYMBOL] != null) ? (string)ViewState[CURRENCYSYMBOL] : string.Empty;
            set => ViewState[CURRENCYSYMBOL] = value;
        }

        private List<GroupBalance> GroupBalances
        {
            get => (ViewState[GROUPBALANCE] != null) ? (List<GroupBalance>)ViewState[GROUPBALANCE] : new List<GroupBalance>();
            set => ViewState[GROUPBALANCE] = value;
        }

        private decimal NumericBucketCoversionRate
        {
            get => (ViewState[NUMERIC_BUCKET_CONVERION_RATE] != null) ? (decimal)ViewState[NUMERIC_BUCKET_CONVERION_RATE] : 1;
            set => ViewState[NUMERIC_BUCKET_CONVERION_RATE] = value;
        }
        private string NumericBucketCurrencySymbol
        {
            get => (ViewState[NUMERIC_BUCKET_CURRENCY_SYMBOL] != null) ? (string)ViewState[NUMERIC_BUCKET_CURRENCY_SYMBOL] : string.Empty;
            set => ViewState[NUMERIC_BUCKET_CURRENCY_SYMBOL] = value;
        }

        #endregion

        private GroupPermissionInfo groupPermission = null;
        PlayerManager objPlayerManager = new PlayerManager();
        private ConfigADGroupManager _adGroupManager = new ConfigADGroupManager();

        private int SessionUserId
        {
            get
            {
                return Convert.ToInt32(Session["LoginUserId"]);
            }
        }
        private Group GroupInfo
        {
            get
            {
                return (Group)Session["GroupInfo"];
            }
        }

        private Rewards.Data.UC_X_OverrideType _overrideType
        {
            get
            {
                return (ViewState["overrideType"] != null) ? (Rewards.Data.UC_X_OverrideType)ViewState["overrideType"] : null;
            }
            set
            {
                ViewState["overrideType"] = value;
            }
        }
        private const string MERGEPLAYER = "MergePlayer";
        private const string DECEASED = "Deceased";
        private long PlayerId
        {
            get
            {
                return Convert.ToInt64(Session["SelectedPlayerId"]);
            }
        }

        private bool _Deceased
        {
            get
            {
                if (Session[DECEASED] != null)
                {
                    return (bool)Session[DECEASED];
                }
                else
                {
                    PlayerManager objPlayerManager = new PlayerManager();
                    _Deceased = objPlayerManager.PlayerDeceased(PlayerId);
                    return _Deceased;
                }
            }
            set
            {
                Session[DECEASED] = value;
            }
        }

        /// <summary>
        /// Gets a value indicating whether this <see cref="DashBoardComps"/> is merge.
        /// </summary>
        /// <value>
        ///   <c>true</c> if merge; otherwise, <c>false</c>.
        /// </value>
        public bool Merge
        {
            get
            {
                if (Session[MERGEPLAYER] == null) return false;
                return (bool)Session[MERGEPLAYER];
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
                    PlayerArchivalStatusDAL objPlayerArchivalStatus = new PlayerArchivalStatusDAL(new LoggingManagerWrapper());
                    DataTable dtPlayerArchivalStatus = objPlayerArchivalStatus.FetchPlayerArchivalStatus(PlayerId);
                    if (dtPlayerArchivalStatus != null && (dtPlayerArchivalStatus?.Rows?.Count ?? 0) > 0)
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


        private long _transactionID
        {
            get
            {
                return Convert.ToInt64(ViewState["TransactionID"]) > 0 ? Convert.ToInt64(ViewState["TransactionID"]) : 0;
            }
            set
            {
                ViewState["TransactionID"] = value;
            }
        }

        private decimal _transactionAmount
        {
            get
            {
                return (ViewState["TransactionAmount"] != null) ? (decimal)ViewState["TransactionAmount"] : 1;
            }
            set
            {
                ViewState["TransactionAmount"] = value;
            }
        }
        private const string COMP_REDEEM_MSG = "Comp  has been redeemed for {0} for Player Id {1}";
        private const string playerAmount = " This amount also includes the comp balance issued from player balance.";

        private readonly GroupManager _objManager = new GroupManager();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["GROUPPERMISSIONS"] != null)
            {
                groupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
            }

            if (groupPermission != null && (groupPermission.GROUPMANAGEMENT || groupPermission.VIEWGROUPMANAGEMENT))
            {
                if (!groupPermission.GROUPMANAGEMENT || (Session["GroupInfo"] != null && (((Group)Session["GroupInfo"]).GroupExpired == true)))
                {
                    btnAdjustGroupBalance.Enabled = false;
                }
                lblMessageGroup.Text = String.Empty;
                if (!IsPostBack)
                {
                    BindTransactionTypes();
                    long? groupRewardBenefitId = 0;
                    IEnumerable<GroupBenefit> selectedBenfits = ApiHelper.RestApiAccess.GetGroupOptionBenefits(GroupInfo.GroupMasterID);
                    IEnumerable<GroupMasterBenefits> benefits = ApiHelper.RestApiAccess.GetMasterBenefits()?.FindAll(x => x.Active);

                    var rewardBenefit = benefits?.FirstOrDefault(b => b.BenefitName.Equals(FixedBenefits.Rewards.GetDisplayName(), StringComparison.InvariantCultureIgnoreCase));
                    if (rewardBenefit != null)
                    {
                        groupRewardBenefitId = RewardBucketViewId = selectedBenfits.Where(b => b.BenefitID == rewardBenefit.BenefitID)?.FirstOrDefault()?.OtherBenefitTypeID;
                        var bucketViews = BucketApiHandler.ApiAccess.GetAllBucketViews(true);
                        var bucketViewInfo = bucketViews.Where(x => x.Id == (int)groupRewardBenefitId).FirstOrDefault();

                        txtGroupBucketView.Text = bucketViewInfo?.DisplayName;
                        bucketViews.CheckBucketViewPermission(bucketViews, GetAdGroupList());

                        var bucket = bucketViewInfo?.BucketInfo.Where(y => y.IsPrimaryBucket).FirstOrDefault();

                        IsNumericBucket = bucketViewInfo?.BucketTypeId == (int)BucketTypeEnum.Numeric;

                        var buckets = BucketApiHandler.ApiAccess.GetAllExtendedBuckets(true);
                        var bucketInfo = BucketInfo = buckets?.FirstOrDefault(y => y.ID == bucket.Id);

                        DataPrecision = bucketInfo != null ? bucketInfo.DataPrecision : (short)0;
                        CurrencySymbol = bucketInfo != null ? bucketInfo.CurrencySymbol : String.Empty;

                    }

                    HandleRedirectFromFunctionAuthorization();
                }
                BindGroupBalanceTransactions();
                hdnScalingLength.Value = Convert.ToString(StaticGlobalInfo.objConfigInfo.DecimalScalingValue);


            }
            else
            {
                Response.Redirect("Login.aspx");
            }
        }

        private void BindGroupBalanceTransactions()
        {
            try
            {
                List<GroupBalance> groupTransactions = GetBalanceFromAPI();
                GroupBalances = groupTransactions;
                List<GroupBalanceUIModel> updatedGroupTransactions = TransformGroupTransactions(groupTransactions);
                BindCustomGrid(DBUtil.ListToDataTable<GroupBalanceUIModel>(updatedGroupTransactions));
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex.ToString());
                lblMessageGroup.Text = Globalize(CONTACTADMINONERROR);
            }
        }

        private List<GroupBalanceUIModel> TransformGroupTransactions(List<GroupBalance> groupTransactions)
        {
            List<GroupBalanceUIModel> updatedGroupTransactions = new List<GroupBalanceUIModel>();
            GroupBalanceUIModel groupBalanceUIModel = null;
            TimeZoneInfo localZone = null;
            if (Session["TimeZone"] != null)
            {
                localZone = TimeZoneInfo.FindSystemTimeZoneById(Session["TimeZone"].ToString());
            }
            foreach (GroupBalance groupBalance in groupTransactions)
            {
                groupBalanceUIModel = new GroupBalanceUIModel();
                GetFormatedBalance(groupBalance.RunningBalance, out string balanceTooltip, out string formatedBalance);

                groupBalanceUIModel.AvailableBalance = formatedBalance;
                groupBalanceUIModel.AvailableBalanceToolTip = balanceTooltip;

                GetFormatedBalance(groupBalance.BucketAmount, out string transactionTooltip, out string formatedTransactionAmount);
                groupBalanceUIModel.TransactionAmount = formatedTransactionAmount;
                groupBalanceUIModel.TransactionAmountToolTip = transactionTooltip;

                groupBalanceUIModel.PropertyName = groupBalance.PropertyName;
                if (localZone != null)
                {
                    groupBalanceUIModel.TransactionDateTime = TimeZoneInfo.ConvertTimeFromUtc(Convert.ToDateTime(groupBalance.TransactionDTO.UtcDateTime), localZone);
                }
                else
                {
                    groupBalanceUIModel.TransactionDateTime = groupBalance.TransactionDTO.UtcDateTime.ToLocalTime();
                }
                groupBalanceUIModel.UniversalPlayerID = groupBalance.UniversalPlayerID;
                groupBalanceUIModel.TransactionType = groupBalance.TransactionType;
                groupBalanceUIModel.Status = groupBalance.TransactionType == TransactionTypesEnum.Adjustment.ToString() ?
                                             ADJUSTMENTTRANINITIATORSTATUS : string.IsNullOrEmpty(groupBalance.InitiatorStatus) ? "NA" : groupBalance.InitiatorStatus;
                groupBalanceUIModel.TransactionID = groupBalance.TransactionID;
                groupBalanceUIModel.PropertyID = groupBalance.PropertyId;
                groupBalanceUIModel.IsVoid = groupBalance.IsVoid;

                updatedGroupTransactions.Add(groupBalanceUIModel);

            }
            updatedGroupTransactions = updatedGroupTransactions.OrderByDescending(x => x.TransactionDateTime).ThenByDescending(x => x.TransactionID).ToList();
            return updatedGroupTransactions;
        }

        private void GetFormatedBalance(decimal balance, out string tooltip, out string formatedBalance)
        {
            string formattedValue = FormatUtility.GetFormattedAmount(balance, DataPrecision, CurrencySymbol, IstrimExpected: false);
            tooltip = formattedValue;
            formatedBalance = formattedValue.Length > 10 ? formattedValue.Substring(0, 10) + "..." : formattedValue;
        }

        public bool IsGroupSaved()
        {
            return (Session["GroupMasterId"] != null && Convert.ToInt32(Session["GroupMasterId"]) > 0);
        }
        private void BindTransactionTypes()
        {
            List<TransactionTypeEntity> listTransactionTypes = new List<TransactionTypeEntity>();
            listTransactionTypes.Add(new TransactionTypeEntity { Description = TransactionTypesEnum.Adjustment.ToString(), Value = "1" });
            listTransactionTypes.Add(new TransactionTypeEntity { Description = TransactionTypesEnum.Earning.ToString(), Value = "2" });
            listTransactionTypes.Add(new TransactionTypeEntity { Description = TransactionTypesEnum.Expired.ToString(), Value = "3" });
            listTransactionTypes.Add(new TransactionTypeEntity { Description = TransactionTypesEnum.Redeem.ToString(), Value = "4" });

            UIUtility.BindDropDown(ddlTransactionType, listTransactionTypes, TRANSACTIONTYPEDESCRIPTION, TRANSACTIONTYPEVALUE, Globalize("All"));

        }
        private void HandleRedirectFromFunctionAuthorization()
        {

            string transactionMessage = string.Empty;
            Guid transactionId = Guid.Empty;
            int bucketId = 0;
            int bucketViewId = 0;
            decimal adjustmentAmount = 0;
            PlayerFunction playerFunction = Session[PLAYER_FUNCTION] as PlayerFunction;
            if (playerFunction != null
                && playerFunction.Authorized
                && int.TryParse(playerFunction.FunctionValue1, out bucketViewId)
                && int.TryParse(playerFunction.FunctionValue2, out bucketId)
                && decimal.TryParse(playerFunction.FunctionValue3, out adjustmentAmount)
                )
            {
                InitiateAdjustment(adjustmentAmount, Convert.ToInt64(Session["DefaultProp"]), bucketViewId, bucketId);
                ClearSession();
            }
        }
        private void ClearSession()
        {
            Session[IS_OVERRIDE] = false;
            Session[GlobalConstants.AUTH_COMMENT] = null;
            Session[GlobalConstants.AUTH_REASON] = null;
            Session[GlobalConstants.AUTH_PASSWORD] = null;
            Session[PLAYER_FUNCTION] = null;
        }

        private List<GroupBalance> GetBalanceFromAPI()
        {
            IEnumerable<GroupBalance> groupBalances = BucketApiHandler.ApiAccess.GetGroupBalance(new Models.BO.Group.GroupBalanceRequest()
            {
                TransactionTypeName = ddlTransactionType.SelectedItem.Text,
                GroupMasterID = GroupInfo.GroupMasterID,
                UniversalPlayerID = txtUniversalPlayerId.Text
            });

            return groupBalances?.OrderByDescending(t => t.TransactionDTO).ToList();
        }

        private void BindCustomGrid(DataTable data)
        {
            grid_GroupBalance.DownloadVisible = true;
            grid_GroupBalance.DownloadEnabled = data != null && data.Rows.Count > 0;
            grid_GroupBalance.DataSource = data;
            grid_GroupBalance.DataKeyNames = new string[] { "UniversalPlayerID" };
            grid_GroupBalance.DataBind();
        }
        protected void grid_GroupBalance_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            switch (e.Row.RowType)
            {
                case DataControlRowType.Header:
                    {
                        e.Row.Cells[(int)RowIndex.No].Visible = false;
                        e.Row.Cells[(int)RowIndex.UniversalPlayerID].Visible = true;
                        e.Row.Cells[(int)RowIndex.PropertyName].Visible = true;
                        e.Row.Cells[(int)RowIndex.TransactionDateTime].Visible = true;
                        e.Row.Cells[(int)RowIndex.TransactionType].Visible = true;
                        e.Row.Cells[(int)RowIndex.TransactionAmount].Visible = true;
                        e.Row.Cells[(int)RowIndex.AvailableBalance].Visible = true;
                        e.Row.Cells[(int)RowIndex.Status].Visible = true;
                        e.Row.Cells[(int)RowIndex.AvailableBalanceToolTip].Visible = false;
                        e.Row.Cells[(int)RowIndex.TransactionAmountToolTip].Visible = false;
                        e.Row.Cells[(int)RowIndex.Action].Visible = true;
                        e.Row.Cells[(int)RowIndex.TransactionID].Visible = false;
                        e.Row.Cells[(int)RowIndex.PropertyId].Visible = false;
                        e.Row.Cells[(int)RowIndex.IsVoid].Visible = false;


                        e.Row.Cells[(int)RowIndex.UniversalPlayerID].Width = Unit.Percentage(13);
                        e.Row.Cells[(int)RowIndex.UniversalPlayerID].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.UniversalPlayerID].Text = Localize("UNIVERSALID");

                        e.Row.Cells[(int)RowIndex.PropertyName].Width = Unit.Percentage(11);
                        e.Row.Cells[(int)RowIndex.PropertyName].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.PropertyName].Text = Localize("PROPERTY");

                        e.Row.Cells[(int)RowIndex.TransactionDateTime].Width = Unit.Percentage(16);
                        e.Row.Cells[(int)RowIndex.TransactionDateTime].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.TransactionDateTime].Text = Localize("TRANSACTIONDATETIME");

                        e.Row.Cells[(int)RowIndex.TransactionType].Width = Unit.Percentage(14);
                        e.Row.Cells[(int)RowIndex.TransactionType].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.TransactionType].Text = Localize("TRANSACTIONTYPE");

                        e.Row.Cells[(int)RowIndex.TransactionAmount].Width = Unit.Percentage(13);
                        e.Row.Cells[(int)RowIndex.TransactionAmount].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.TransactionAmount].Text = Localize("TRANSACTIONAMOUNT");

                        e.Row.Cells[(int)RowIndex.AvailableBalance].Width = Unit.Percentage(13);
                        e.Row.Cells[(int)RowIndex.AvailableBalance].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.AvailableBalance].Text = Localize("AVAILABLEBALANCE");

                        e.Row.Cells[(int)RowIndex.Status].Width = Unit.Percentage(10);
                        e.Row.Cells[(int)RowIndex.Status].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.Status].Text = Localize("STATUS");

                    }
                    break;
                case DataControlRowType.DataRow:
                    {
                        e.Row.Cells[(int)RowIndex.No].Visible = false;
                        e.Row.Cells[(int)RowIndex.UniversalPlayerID].Visible = true;
                        e.Row.Cells[(int)RowIndex.PropertyName].Visible = true;
                        e.Row.Cells[(int)RowIndex.TransactionDateTime].Visible = true;
                        e.Row.Cells[(int)RowIndex.TransactionType].Visible = true;
                        e.Row.Cells[(int)RowIndex.TransactionAmount].Visible = true;
                        e.Row.Cells[(int)RowIndex.AvailableBalance].Visible = true;
                        e.Row.Cells[(int)RowIndex.Status].Visible = true;
                        e.Row.Cells[(int)RowIndex.AvailableBalanceToolTip].Visible = false;
                        e.Row.Cells[(int)RowIndex.TransactionAmountToolTip].Visible = false;
                        e.Row.Cells[(int)RowIndex.Action].Visible = true;
                        e.Row.Cells[(int)RowIndex.TransactionID].Visible = false;
                        e.Row.Cells[(int)RowIndex.PropertyId].Visible = false;
                        e.Row.Cells[(int)RowIndex.IsVoid].Visible = false;

                        e.Row.Cells[(int)RowIndex.UniversalPlayerID].Width = Unit.Percentage(13);
                        e.Row.Cells[(int)RowIndex.PropertyName].Width = Unit.Percentage(11);
                        e.Row.Cells[(int)RowIndex.TransactionDateTime].Width = Unit.Percentage(16);
                        e.Row.Cells[(int)RowIndex.TransactionType].Width = Unit.Percentage(14);
                        e.Row.Cells[(int)RowIndex.TransactionAmount].Width = Unit.Percentage(13);
                        e.Row.Cells[(int)RowIndex.AvailableBalance].Width = Unit.Percentage(13);
                        e.Row.Cells[(int)RowIndex.Status].Width = Unit.Percentage(10);
                        e.Row.Cells[(int)RowIndex.Action].Width = Unit.Percentage(10);


                        e.Row.Cells[(int)RowIndex.UniversalPlayerID].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.PropertyName].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.TransactionDateTime].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.TransactionType].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.TransactionAmount].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.AvailableBalance].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.Status].CssClass = "text-left";



                        e.Row.Cells[(int)RowIndex.UniversalPlayerID].ToolTip = e.Row.Cells[(int)RowIndex.UniversalPlayerID].Text;
                        e.Row.Cells[(int)RowIndex.PropertyName].ToolTip = e.Row.Cells[(int)RowIndex.PropertyName].Text;
                        e.Row.Cells[(int)RowIndex.TransactionDateTime].ToolTip = e.Row.Cells[(int)RowIndex.TransactionDateTime].Text;
                        e.Row.Cells[(int)RowIndex.TransactionType].ToolTip = e.Row.Cells[(int)RowIndex.TransactionType].Text;
                        e.Row.Cells[(int)RowIndex.TransactionAmount].ToolTip = e.Row.Cells[(int)RowIndex.TransactionAmountToolTip].Text;
                        e.Row.Cells[(int)RowIndex.AvailableBalance].ToolTip = e.Row.Cells[(int)RowIndex.AvailableBalanceToolTip].Text;
                        e.Row.Cells[(int)RowIndex.Status].ToolTip = e.Row.Cells[(int)RowIndex.Status].Text;
                        e.Row.Cells[(int)RowIndex.TransactionAmount].ForeColor = e.Row.Cells[(int)RowIndex.TransactionAmountToolTip].Text.StartsWith("(") ? Color.Red : Color.Black;
                        e.Row.Cells[(int)RowIndex.AvailableBalance].ForeColor = e.Row.Cells[(int)RowIndex.AvailableBalanceToolTip].Text.StartsWith("(") ? Color.Red : Color.Black;

                        LinkButton linkButton = new LinkButton();
                        linkButton.Visible = true;
                        linkButton.Text = e.Row.Cells[(int)RowIndex.TransactionDateTime].Text;
                        linkButton.Click += LinkButton_Click;
                        e.Row.Cells[(int)RowIndex.TransactionDateTime].Controls.Add(linkButton);
                        LinkButton lblPositiveAction = (LinkButton)e.Row.FindControl("btnPositive");

                        LinkButton linkVoid = (e.Row.FindControl("btnNegetive") as LinkButton);

                        if (groupPermission.VOIDCOMP && !(GroupBalances.FirstOrDefault(t => t.TransactionID == Convert.ToInt64(e.Row.Cells[(int)RowIndex.TransactionID].Text)).IsVoid) && (e.Row.Cells[(int)RowIndex.Status].Text.Equals(TransactionInitiatorStatusEnum.Redeem.ToString(),
                            StringComparison.InvariantCultureIgnoreCase)
                       || e.Row.Cells[(int)RowIndex.Status].Text.Equals(TransactionInitiatorStatusEnum.Issue.ToString(),
                       StringComparison.InvariantCultureIgnoreCase)))
                        {

                            linkVoid.Visible = true;
                        }
                        else
                        {
                            linkVoid.Visible = false;

                        }
                        if (groupPermission.REDEEMCOMP && (e.Row.Cells[(int)RowIndex.Status].Text.Equals(TransactionInitiatorStatusEnum.Issue.ToString(),
                      StringComparison.InvariantCultureIgnoreCase)) && !(GroupBalances.FirstOrDefault(t => t.TransactionID == Convert.ToInt64(e.Row.Cells[(int)RowIndex.TransactionID].Text)).IsVoid))

                        {
                            lblPositiveAction.Visible = true;

                        }
                        else
                        {
                            lblPositiveAction.Visible = false;
                        }
                    }
                    break;
                default:
                    break;
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindGroupBalanceTransactions();
            lblMessageGroup.Text = String.Empty;
            txtAdjustmentAmount.Text = String.Empty;

        }
        protected void btnAdjustGroupBalance_Click(object sender, EventArgs e)
        {
            lblMessageGroup.Text = String.Empty;
            lblMessageGroup.ForeColor = Color.Red;

            string groupDateValidation = ValidateGroupState();
            if (!string.IsNullOrEmpty(groupDateValidation))
            {
                lblMessageGroup.Text = groupDateValidation;
                return;
            }

            if (string.IsNullOrWhiteSpace(txtAdjustmentAmount.Text))
            {
                lblMessageGroup.Text = Localize(EMPTYAMOUNT);
                return;
            }

            bool isValidAdjustmentAmount = Decimal.TryParse(txtAdjustmentAmount.Text, out decimal adjustmentAmount);

            if (!isValidAdjustmentAmount)
            {
                lblMessageGroup.Text = Localize(INVALIDAMOUNT);
                return;
            }
            if (adjustmentAmount < 0)
            {
                lblMessageGroup.Text = Localize(NEGATIVEAMOUNT);
                return;
            }

            if (adjustmentAmount == Decimal.Zero)
            {
                lblMessageGroup.Text = Localize(ZEROAMOUNT);
                return;
            }

            (bool isValidBucket, BucketStatus bucketStatus) = BucketInfoHelper.GetBucketStatus(BucketInfo, WebAppPageHelper.GetPropertyDateTime(Convert.ToInt64(Session["DefaultProp"])));

            if (!isValidBucket)
            {
                if (bucketStatus == BucketStatus.Expired)
                    lblMessageGroup.Text = Localize(EXPIREDBUCKET);
                else if (bucketStatus == BucketStatus.NotStarted)
                    lblMessageGroup.Text = Localize(BUCKETNOTSTARTED);
                else if (bucketStatus == BucketStatus.Inactive)
                    lblMessageGroup.Text = Localize(INACTIVEBUCKET);
                return;
            }


            //Introduce the Function Authorization
            OverrideDAL overridedal = new OverrideDAL();
            OverRideType overRideType = OverRideType.AdjustCorporateRewardBalance;
            var adjstCrprtRwrdBlncFnctnAuthorization = overridedal.GetUC_X_OverrideTypeList(Convert.ToInt64(overRideType))[0];

            if (adjstCrprtRwrdBlncFnctnAuthorization != null && (adjstCrprtRwrdBlncFnctnAuthorization.ShowComment
                || adjstCrprtRwrdBlncFnctnAuthorization.ShowPassword
                || adjstCrprtRwrdBlncFnctnAuthorization.ShowReason) && BucketInfo.IsFunctionalAuthorization)
            {

                var playerFunction = new PlayerFunction()
                {
                    Authorized = false,
                    FunctionValue1 = RewardBucketViewId?.ToString(),
                    FunctionValue2 = BucketInfo.ID.ToString(),
                    FunctionValue3 = txtAdjustmentAmount.Text,
                    PlayerFunctionType = OverRideType.AdjustCorporateRewardBalance
                };
                string js = FormDAL.OverrideJS(OverRideType.AdjustCorporateRewardBalance);
                if (js != string.Empty)
                {
                    Session[IS_OVERRIDE] = true;
                    Session[PLAYER_FUNCTION] = playerFunction;
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "Timer", js.Replace("NewAuthentication", "showSecAuthorizeModalPopup"), true);
                }
                else
                {
                    InitiateAdjustment(adjustmentAmount, Convert.ToInt64(Session["DefaultProp"]), (int)RewardBucketViewId, BucketInfo.ID);
                    BindGroupBalanceTransactions();
                }
            }
            else
            {
                InitiateAdjustment(adjustmentAmount, Convert.ToInt64(Session["DefaultProp"]), (int)RewardBucketViewId, BucketInfo.ID);
                BindGroupBalanceTransactions();
            }
        }

        private string ValidateGroupState()
        {
            DateTime currentPropertyDatetime = WebAppPageHelper.GetPropertyDateTime(Convert.ToInt64(Session["DefaultProp"]));
            if (!GroupInfo.Active.Value)
            {
                return Localize(INACTIVEGRUOUP);
            }
            if (GroupInfo.EndDate.Value.Date < currentPropertyDatetime.Date)
            {
                return Localize(GROUPENDED);
            }

            return String.Empty;
        }

        private void InitiateAdjustment(decimal adjustmentAmount, long propertyId, int bucketViewId, int bucketId)
        {
            bool isSuccess = false;
            string errorCode = string.Empty;
            string errorMessage = string.Empty;

            long adGroupIdHavingMaxLimit = WebAppPageHelper.GetAdGroupIdTobeUsedForAdjustment(bucketViewId, bucketId, _adGroupManager);
            
            GroupBalanceAdjustmentRequest requestMessage = new GroupBalanceAdjustmentRequest()
            {
                BucketId = bucketId,
                BucketViewId = bucketViewId,
                Amount = adjustmentAmount,
                UserId = SessionUserId,
                TransactionTypeId = TransactionTypesEnum.Adjustment,
                AdGroupId = adGroupIdHavingMaxLimit,
                PropertyId = propertyId,
                TransactionInitiatorId = TransactionInitiatorsEnum.Adjustment,
                InterfaceId = InterfacesEnum.OasisLoyaltyWeb,
                ExpirationDTO = DateTimeOffset.MaxValue,
                Comments = Session["AuthComments"] as string,
                PasswordUsed = Convert.ToBoolean(FormDAL.longornull(Session["AuthPassword"])),
                ReasonID = FormDAL.longornull(Session["AuthReason"]),
                UserIp = Request.UserHostAddress,
                OverrideTypeId = Convert.ToInt64(OverRideType.AdjustCorporateRewardBalance),
                PropertyGroupList = propertyId.ToString(),
                GroupMasterID = GroupInfo.GroupMasterID
            };

            try
            {
                (isSuccess, errorCode, errorMessage) = BucketApiHandler.ApiAccess.PostGroupAdjustment(requestMessage);
                if (isSuccess)
                {
                    lblMessageGroup.ForeColor = System.Drawing.Color.Green;
                    lblMessageGroup.Text = Localize(ADJUSTMENTSUCCESS);
                    txtAdjustmentAmount.Text = string.Empty;
                }
                else if (!string.IsNullOrEmpty(errorCode))
                {
                    string errorMessageFromResourceFile = Globalize(errorCode);
                    lblMessageGroup.Text = string.IsNullOrWhiteSpace(errorMessageFromResourceFile) || errorCode == "EB000100" ? errorMessage : Globalize(errorCode);
                }
                else
                {
                    lblMessageGroup.Text = Globalize(CONTACTADMINONERROR);
                }
            }
            catch (Exception ex)
            {
                LoggingManager.WriteError(ex.ToString());
                lblMessageGroup.Text = Globalize(CONTACTADMINONERROR);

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
                List<string> lstADGroups = objSessionInfo?.ADGroups.ToString().Split(',').ToList();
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

        protected void grid_GroupBalance_OnPageIndexChanging(object sender, EventArgs e)
        {
            BindGroupBalanceTransactions();
        }

        protected void grid_GroupBalance_lnkDownloadClick(object sender, EventArgs e)
        {
            List<GroupBalance> groupTransactions = GetBalanceFromAPI();
            List<GroupBalanceUIModel> updatedGroupTransactions = TransformGroupTransactions(groupTransactions);

            if (updatedGroupTransactions != null && updatedGroupTransactions.Any())
            {
                grid_GroupBalance.DownloadGridData = DBUtil.ListToDataTable<GroupBalanceUIModel>(updatedGroupTransactions);

                //Removing unnecessary column
                grid_GroupBalance.DownloadGridData.Columns.Remove(RowIndex.TransactionAmountToolTip.GetDisplayName());
                grid_GroupBalance.DownloadGridData.Columns.Remove(RowIndex.AvailableBalanceToolTip.GetDisplayName());
                grid_GroupBalance.DownloadGridData.Columns.Remove(RowIndex.TransactionID.GetDisplayName());

                //Renaming column
                grid_GroupBalance.DownloadGridData.Columns[RowIndex.UniversalPlayerID.GetDisplayName()].ColumnName = Localize("UNIVERSALID");
                grid_GroupBalance.DownloadGridData.Columns[RowIndex.PropertyName.GetDisplayName()].ColumnName = Localize("PROPERTY");
                grid_GroupBalance.DownloadGridData.Columns[RowIndex.TransactionDateTime.GetDisplayName()].ColumnName = Localize("TRANSACTIONDATETIME");
                grid_GroupBalance.DownloadGridData.Columns[RowIndex.TransactionType.GetDisplayName()].ColumnName = Localize("TRANSACTIONTYPE");
                grid_GroupBalance.DownloadGridData.Columns[RowIndex.TransactionAmount.GetDisplayName()].ColumnName = Localize("TRANSACTIONAMOUNT");
                grid_GroupBalance.DownloadGridData.Columns[RowIndex.AvailableBalance.GetDisplayName()].ColumnName = Localize("AVAILABLEBALANCE");
                grid_GroupBalance.DownloadGridData.Columns[RowIndex.Status.GetDisplayName()].ColumnName = Localize("STATUS");
            }
        }
        #region Adjustment and Earning popup 

        private void LinkButton_Click(object sender, EventArgs e)
        {
            LinkButton linkButton = (LinkButton)sender;
            GridViewRow selectedRow = (GridViewRow)linkButton.NamingContainer;
            if (selectedRow != null)
            {
                var transId = Convert.ToInt64(selectedRow.Cells[10].Text);
                var row = GroupBalances?.Find(x => x.TransactionID == transId);
                if (string.Equals(TransactionTypesEnum.Earning.ToString(), row.TransactionType, StringComparison.InvariantCultureIgnoreCase))
                {
                    var playerEarningTransactions = new List<PlayerEarningTransactions>()
                    {
                        new PlayerEarningTransactions()
                        {
                          TransactionDTO = row.TransactionDTO,
                          Property = row.PropertyName,
                          Bucket = row.Bucket,
                          TransactionType = row.TransactionType,
                          GamingDate = row.GamingDate,
                          RatingID = row.RatingID,
                          TransactionInitiator = row.TransactionInitiatorName,
                          Amount = row.BucketAmount
                        }
                    };
                    uc_EarningTransactionPopup.BindEarningsAndShowPopup(playerEarningTransactions, DataPrecision, CurrencySymbol);
                }
                else if (string.Equals(TransactionTypesEnum.Adjustment.ToString(), row.TransactionType, StringComparison.CurrentCultureIgnoreCase))
                {
                    object playerTransactionDetail = BucketApiHandler.ApiAccess.GetPlayerTransactionDetail(row.TransactionID, false, true, (long)OverRideType.AdjustCorporateRewardBalance);
                    List<PlayerNonCompTransactionDetail> detail = JsonConvert.DeserializeObject<List<PlayerNonCompTransactionDetail>>(playerTransactionDetail.ToString());
                    GetFormatedBalance(row.BucketAmount, out string transactionTooltip, out string formatedTransactionAmount);
                    AdjustmentTransactionUIModel adjustmentTransactionUIModel = new AdjustmentTransactionUIModel
                    {
                        TransactionDateTime = GetTransactionDateTime(row.TransactionDTO),
                        TransactionType = row.TransactionType,
                        GamingDate = row.GamingDate,
                        PropertyName = row.PropertyName,
                        Bucket = row.Bucket,
                        Amount = formatedTransactionAmount,
                        Reason = detail.IsNullOrEmpty() ? string.Empty : detail[0].Reason,
                        Comment = detail.IsNullOrEmpty() ? string.Empty : detail[0].Comment
                    };
                    uc_AdjustmentTransactionPopup.BindNonCompModalAndShowPopup(adjustmentTransactionUIModel);
                }
                else if (string.Equals(TransactionTypesEnum.Redeem.ToString(), row.TransactionType, StringComparison.InvariantCultureIgnoreCase))
                {
                    if (BucketInfo != null && !BucketInfo.IsCompBucket)
                    {
                        object playerTransactionDetail = BucketApiHandler.ApiAccess.GetPlayerTransactionDetail(row.TransactionID, false, true, (long)OverRideType.AdjustCorporateRewardBalance);
                        List<PlayerNonCompTransactionDetail> detail = JsonConvert.DeserializeObject<List<PlayerNonCompTransactionDetail>>(playerTransactionDetail.ToString());
                        GetFormatedBalance(row.BucketAmount, out string transactionTooltip, out string formatedTransactionAmount);
                        AdjustmentTransactionUIModel adjustmentTransactionUIModel = new AdjustmentTransactionUIModel
                        {
                            TransactionDateTime = GetTransactionDateTime(row.TransactionDTO),
                            TransactionType = row.TransactionType,
                            GamingDate = row.GamingDate,
                            PropertyName = row.PropertyName,
                            Bucket = row.Bucket,
                            Amount = formatedTransactionAmount,
                            Outlet = detail.IsNullOrEmpty() ? string.Empty : detail[0].Outlet,
                            ExternalUser = detail.IsNullOrEmpty() ? string.Empty : detail[0].ApprovedBy,
                            Reason = detail.IsNullOrEmpty() ? string.Empty : detail[0].Reason,
                            Comment = detail.IsNullOrEmpty() ? string.Empty : detail[0].Comment
                        };
                        uc_AdjustmentTransactionPopup.BindNonCompModalAndShowPopup(adjustmentTransactionUIModel, true);
                    }
                    else
                    {
                        string InterfaceName = String.Empty;
                        List<Ati.Buckets.Models.BO.LoyaltyInterface> lstLoyaltyInterface = objPlayerManager.GetLoyaltyInterfaces();
                        if (lstLoyaltyInterface != null && lstLoyaltyInterface.Any())
                        {
                            InterfaceName = lstLoyaltyInterface.Where(x => x.InterfaceId == row.InterfaceId).FirstOrDefault().InterfaceName;
                        }
                        bool IsVoidTansaction = false;
                        if (string.Equals(ATI.Loyalty.Common.Shared.Enum.TransactionType.Void.ToString(), row.InitiatorStatus, StringComparison.InvariantCultureIgnoreCase))
                        {
                            IsVoidTansaction = true;
                        }
                        object playerTransactionDetail = BucketApiHandler.ApiAccess.GetPlayerTransactionDetail(row.TransactionID, true, true, (long)OverRideType.AdjustCorporateRewardBalance, IsVoidTansaction);
                        List<PlayerCompTransactionDetail> detail = JsonConvert.DeserializeObject<List<PlayerCompTransactionDetail>>(playerTransactionDetail.ToString());
                        uc_RedemptionTransactionPopup.BindCompModal(detail[0], DataPrecision, CurrencySymbol, InterfaceName, row.InitiatorStatus, IsNumericBucket, NumericBucketCoversionRate, NumericBucketCurrencySymbol, selectedRow);
                    }
                }
                else if (row.TransactionType.IsIn(nameof(TransactionTypesEnum.Expired)))
                {
                    GetFormatedBalance(row.BucketAmount, out string transactionTooltip, out string formatedTransactionAmount);
                    AdjustmentTransactionUIModel adjustmentTransactionUIModel = new AdjustmentTransactionUIModel
                    {
                        TransactionDateTime = GetTransactionDateTime(row.TransactionDTO),
                        TransactionType = row.TransactionType,
                        GamingDate = row.GamingDate,
                        PropertyName = row.PropertyName,
                        Bucket = row.Bucket,
                        Amount = formatedTransactionAmount
                    };
                    uc_AdjustmentTransactionPopup.BindNonCompModalAndShowPopup(adjustmentTransactionUIModel);
                }
            }
        }

        private DateTime GetTransactionDateTime(DateTimeOffset TransactionDTO)
        {
            DateTime TransactionDateTime = DateTime.Now;
            TimeZoneInfo localZone = null;
            if (base.Session["TimeZone"] != null)
            {
                localZone = TimeZoneInfo.FindSystemTimeZoneById(base.Session["TimeZone"].ToString());
            }
            if (localZone != null)
            {
                TransactionDateTime = TimeZoneInfo.ConvertTimeFromUtc(Convert.ToDateTime(TransactionDTO.UtcDateTime), localZone);
            }
            else
            {
                TransactionDateTime = TransactionDTO.UtcDateTime.ToLocalTime();
            }
            return TransactionDateTime;
        }

        #endregion

        protected void grid_GroupBalance_NegetiveClicking(object sender, EventArgs e)
        {

            lblVoidError.Text = string.Empty;
            LinkButton linkButton = (LinkButton)sender;
            GridViewRow selectedRow = (GridViewRow)linkButton.NamingContainer;
            hdnVoidTransactionId.Value = selectedRow.Cells[10].Text;
            hdnUniversalPlayerId.Value = selectedRow.Cells[2].Text;
            hdnNonComp.Value = BucketInfo.IsCompBucket.ToString();
            Session["SelectedPlayerId"] = _objManager.GetPlayerId(selectedRow.Cells[2].Text);
            hdnVoidCompValue.Value = selectedRow.Cells[(int)RowIndex.TransactionAmount].Text;
            hdnPropertyId.Value = selectedRow.Cells[(int)RowIndex.PropertyId].Text;
            PlayerRestriction playerRestriction = PlayerRestriction(PlayerId, Convert.ToInt64(selectedRow.Cells[(int)RowIndex.PropertyId].Text), Restrictions.VoidBucketTransaction, groupPermission.DAPOVERRIDE);
            if (playerRestriction.IsRestricted || _Deceased || Merge || Archived)
            {
                ShowInactivePlayerModal(playerRestriction, Merge, _Deceased, Archived);
                return;
            }
            EnableFunctionAuthControls(OverRideType.VoidBucketBalance);
            string voidDescription = string.Format(Localize("MSG_VOID_DESCRIPTION"), !BucketInfo.IsCompBucket ? Localize("NON_COMP") : string.Empty, selectedRow.Cells[(int)RowIndex.TransactionAmount].Text.Replace("(", "").Replace(")", ""), string.Empty, selectedRow.Cells[3].Text);
            string bucketvoidMsg = Localize("MSG_BUCKET_VOID");
            TransactionDAL transactionDAL = new TransactionDAL();
            long.TryParse(hdnVoidTransactionId.Value, out long GroupTransactionId);

            (_transactionID, _transactionAmount) = transactionDAL.GetTransactionToVoid(GroupTransactionId, null);
            if (_transactionID > 0)
                voidDescription = voidDescription + " " + bucketvoidMsg;

            lblCompDesc.Text = voidDescription;

            ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowCompModalPopup('void', '" + (!BucketInfo.IsCompBucket ? Localize("VOID_NON_COMP_HEADER") : Localize("VOID_COMP_HEADER")) + "');", true);
            pnlVoidCompModalPopup.Update();
        }

        private void EnableFunctionAuthControls(OverRideType overRideType)
        {
            try
            {
                bool isFunctionEnabled = false;
                if (overRideType == OverRideType.VoidBucketBalance)
                {
                    if (_overrideType == null)
                    {
                        _overrideType = CheckFunctionAuthorization(overRideType);
                    }

                    isFunctionEnabled = (_overrideType.ShowPassword || _overrideType.ShowReason || _overrideType.ShowComment) ? true : false;

                    if (isFunctionEnabled)
                    {
                        pnlPopupValidation.Visible = true;
                        trPassword.Visible = _overrideType.ShowPassword;
                        PasswordRequired.Visible = _overrideType.RequirePassword;

                        trReason.Visible = _overrideType.ShowReason;
                        ReasonRequired.Visible = _overrideType.RequireReason;

                        ddlReason.Items.Clear();
                        if (_overrideType.ShowReason)
                        {
                            PlayerManager objPlayerManager = new PlayerManager();
                            ddlReason.DataSource = objPlayerManager.GetOverrideReasons((long)OverRideType.VoidBucketBalance);
                            ddlReason.DataTextField = "OverrideReason";
                            ddlReason.DataValueField = "ID";
                            ddlReason.DataBind();
                            ddlReason.Items.Insert(0, new ListItem() { Value = "0", Text = "--Select Reason--" });
                        }

                        trComment.Visible = _overrideType.ShowComment;
                        CommentRequired.Visible = _overrideType.RequireComment;
                    }
                    else
                    {
                        pnlPopupValidation.Visible = false;
                        _overrideType = new Rewards.Data.UC_X_OverrideType();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("EnableFunctionAuthControls", this.GetType().Name, ex.Message);
            }
        }

        private Rewards.Data.UC_X_OverrideType CheckFunctionAuthorization(OverRideType overRideType)
        {
            var overrideType = new Rewards.Data.UC_X_OverrideType();
            try
            {
                var overrideTypeList = (new OverrideDAL()).GetUC_X_OverrideTypeList((long)overRideType);
                overrideType = overrideTypeList != null && overrideTypeList.Count > 0
                    ? overrideTypeList[0]
                    : new Rewards.Data.UC_X_OverrideType()
                    {
                        ShowComment = true,
                        ShowPassword = true,
                        ShowReason = true,
                        RequireComment = true,
                        RequirePassword = true,
                        RequireReason = true
                    };
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("IsFunctionAuthorizationEnabled", this.GetType().Name, ex.Message);
            }
            return overrideType;
        }

        protected void BtnVoidOK_Click(object sender, EventArgs e)
        {
            try
            {
                btnVoidOK.Enabled = false;
                lblVoidError.Text = string.Empty;
                long playerId = _objManager.GetPlayerId(hdnUniversalPlayerId.Value);
                decimal compValue = 0;

                long.TryParse(hdnVoidTransactionId.Value, out long GroupTransactionId);
                decimal.TryParse(hdnVoidCompValue.Value, out compValue);
                bool.TryParse(hdnNonComp.Value, out bool isNonComp);
                long.TryParse(ddlReason.SelectedValue, out long reasonId);
                List<CompIssueReversal> voidRequest = new List<CompIssueReversal>();

                var groupvoidComp = new CompIssueReversal()
                {
                    Amount = null,
                    BucketViewId = (int)RewardBucketViewId.Value,
                    DefaultPropertyId = Convert.ToInt64(hdnPropertyId.Value),
                    InterfaceId = Ati.Buckets.Models.Enums.InterfacesEnum.OasisLoyaltyWeb,
                    OverrideTypeId = (long)OverRideType.VoidBucketBalance,
                    ParentTransactionId = GroupTransactionId,
                    PlayerId = playerId,
                    UserId = SessionUserId,
                    ReasonId = reasonId == 0 ? (long?)null : reasonId,
                    Comments = TxtAuthComment.Text.Trim(),
                    TransactionInitiator = Ati.Buckets.Models.Enums.TransactionInitiatorsEnum.CompItem,
                    GroupTranReversal = true
                };


                voidRequest.Add(groupvoidComp);


                if (_transactionID > 0)
                {
                    var voidcomp = new CompIssueReversal()
                    {
                        Amount = null,
                        BucketViewId = (int)RewardBucketViewId.Value,
                        DefaultPropertyId = Convert.ToInt64(hdnPropertyId.Value),
                        InterfaceId = Ati.Buckets.Models.Enums.InterfacesEnum.OasisLoyaltyWeb,
                        OverrideTypeId = (long)OverRideType.VoidBucketBalance,
                        ParentTransactionId = _transactionID,
                        PlayerId = playerId,
                        UserId = SessionUserId,
                        ReasonId = reasonId == 0 ? (long?)null : reasonId,
                        Comments = TxtAuthComment.Text.Trim(),
                        TransactionInitiator = Ati.Buckets.Models.Enums.TransactionInitiatorsEnum.CompItem,
                    };
                    voidRequest.Add(voidcomp);

                }

                (bool isSuccess, string message, _) = BucketApiHandler.ApiAccess.VoidComp(playerId, voidRequest);

                if (isSuccess )
                {
                    ShowAlert(isNonComp ? string.Format(Localize("MSG_NON_COMP_VOID_SUCCESS"), hdnUniversalPlayerId.Value) : string.Format(Localize("MSG_COMP_VOID_SUCCESS"), hdnUniversalPlayerId.Value), isSuccess, true, isNonComp);
                }
                else
                {
                    lblVoidError.Text = message;
                    btnVoidOK.Enabled = true;
                }

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BtnVoidOK_Click", this.GetType().Name, ex.Message);
                lblVoidError.Text = Localize("MSG_VOID_ERROR");
                btnVoidOK.Enabled = true;
            }



        }


        protected void ucAlertProceed_Click(object sender, EventArgs e)
        {
            try
            {
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "AlertBox", "reloadGrpupTransactions();", true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private void ShowAlert(string message, bool isSuccess, bool isVoid = false, bool isNonComp = false)
        {
            string header = isVoid ? (false ? Localize("VOID_NON_COMP_HEADER") : Localize("VOID_COMP_HEADER")) : Localize("REDEEM_COMP_HEADER");
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "AlertBox", "ShowCompModalPopup('alert', '" + header + "');", true);

            //New Message Box
            ucAlert.ProceedButtonText = ucAlert.CloseButtonText = Globalize("Ok");
            ucAlert.ShowProceedButton = isSuccess;
            ucAlert.ShowCloseButton = !isSuccess;
            ucAlert.HeaderText = header;
            ucAlert.ModalType = isSuccess ? Enums.ModalType.Success : Enums.ModalType.Error;
            ucAlert.BodyText = message;
            ucAlert.ShowMessageBox_AsyncPostback();
            //End Message Box
        }

        protected void grid_GroupBalance_RedeemClicking(object sender, EventArgs e)
        {
            long transactionID = -1;
            decimal amount = 0;
            Session["RedeemedAmount"] = null;
            lblRedeemError.Text = string.Empty;
            LinkButton linkButton = (LinkButton)sender;
            GridViewRow selectedRow = (GridViewRow)linkButton.NamingContainer;
            hdnSelectedUniversalPlayerId.Value = selectedRow.Cells[2].Text;
            Session["SelectedPlayerId"] = _objManager.GetPlayerId(selectedRow.Cells[2].Text);
            var groupTransactionId = selectedRow.Cells[10].Text;
            long.TryParse(groupTransactionId, out long GroupTransactionId);

            TransactionDAL transactionDAL = new TransactionDAL();
            (transactionID, amount) = transactionDAL.GetTransactionToVoid(GroupTransactionId, null);
            var selectedrecord = GroupBalances.FirstOrDefault(t => t.TransactionID == Convert.ToInt64(selectedRow.Cells[(int)RowIndex.TransactionID].Text));
            decimal totalCompAmount = Math.Abs(amount) + Math.Abs(selectedrecord.BucketAmount);
            hdnGroupCompValue.Value = Math.Abs(selectedrecord.BucketAmount).ToString();
            txtrCompValue.Text = totalCompAmount.ToString();
            txtAmounttoRedeem.Text = totalCompAmount.ToString();
            hdnRedeemCompValue.Value = totalCompAmount.ToString();
            hdnTransactionID.Value = selectedRow.Cells[10].Text;
            hdnTranPropertyId.Value = selectedRow.Cells[(int)RowIndex.PropertyId].Text;
            PlayerRestriction playerRestriction = PlayerRestriction(PlayerId, Convert.ToInt64(selectedRow.Cells[(int)RowIndex.PropertyId].Text), Restrictions.RedeemComp, groupPermission.DAPOVERRIDE);
            if (playerRestriction.IsRestricted || _Deceased || Merge || Archived)
            {
                ShowInactivePlayerModal(playerRestriction, Merge, _Deceased, Archived);
                return;
            }
            else
            {

                lblRedeemCompItem.Text = string.Format(Localize("MSG_REDEEM_DESCRIPTION"), selectedRow.Cells[(int)RowIndex.UniversalPlayerID].Text);
                if (transactionID > 0)
                {
                    lblRedeemCompItem.Text += playerAmount;
                }
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowCompModalPopup('redeem', '" + Localize("REDEEM_COMP_HEADER") + "');", true);
                pnlRedeemCompModalPopup.Update();

            }
        }
        protected void btnRedeemOK_Click(object sender, EventArgs e)
        {
            string errorMessage = string.Empty;

            if ((new PlayerManager()).IsTempPlayer(PlayerId))
            {
                ShowAlert(Localize("MSG_TEMP_PLAYER_NOT_REDEEM"), false);
                return;
            }
            if (!IsValidRedeemAmount(ref errorMessage))
            {
                lblRedeemError.Text = errorMessage;
                return;
            }
            else
            {
                btnRedeemOK.Enabled = false;
                decimal.TryParse(hdnRedeemCompValue.Value, out decimal totalCompValue);
                decimal.TryParse(hdnGroupCompValue.Value, out decimal groupCompValue);
                decimal amountToRedeem = 0;
                decimal.TryParse(txtAmounttoRedeem.Text, out amountToRedeem);
                decimal remainingValue = (totalCompValue - amountToRedeem);

                decimal groupReversalAmount = groupCompValue - amountToRedeem > 0 ? groupCompValue - amountToRedeem : 0;
                decimal bucketReversalAmount = 0;
                if (groupReversalAmount > 0)
                {
                    bucketReversalAmount = totalCompValue - groupCompValue;

                }
                else
                {
                    bucketReversalAmount = totalCompValue - amountToRedeem;
                }

                long grouptansId = Convert.ToInt64(hdnTransactionID.Value);
                var redeemGroup = new CompIssueReversal()
                {
                    Amount = groupReversalAmount,
                    BucketViewId = (int)RewardBucketViewId.Value,
                    DefaultPropertyId = Convert.ToInt64(hdnTranPropertyId.Value),
                    InterfaceId = Ati.Buckets.Models.Enums.InterfacesEnum.OasisLoyaltyWeb,
                    OverrideTypeId = null,
                    ParentTransactionId = grouptansId,
                    PlayerId = PlayerId,
                    UserId = SessionUserId,
                    TransactionInitiator = Ati.Buckets.Models.Enums.TransactionInitiatorsEnum.CompItem,
                    GroupTranReversal = true
                };


                var groupResult = BucketApiHandler.ApiAccess.RedeemComp(redeemGroup);
                TransactionDAL transactionDAL = new TransactionDAL();
                bool bucketsuccess = true;
                string bucketMessage = string.Empty;

                (long transactionID, decimal amount) = transactionDAL.GetTransactionToVoid(grouptansId, null);
                if (transactionID > 0)
                {
                    var redeem = new CompIssueReversal()
                    {
                        Amount = bucketReversalAmount,
                        BucketViewId = (int)RewardBucketViewId.Value,
                        DefaultPropertyId = Convert.ToInt64(hdnTranPropertyId.Value),
                        InterfaceId = Ati.Buckets.Models.Enums.InterfacesEnum.OasisLoyaltyWeb,
                        OverrideTypeId = null,
                        ParentTransactionId = transactionID,
                        PlayerId = PlayerId,
                        UserId = SessionUserId,
                        TransactionInitiator = Ati.Buckets.Models.Enums.TransactionInitiatorsEnum.CompItem,

                    };
                    (bucketsuccess, bucketMessage) = BucketApiHandler.ApiAccess.RedeemComp(redeem);
                }

                if (groupResult.Item1 && bucketsuccess)
                {
                    string message = string.Format(COMP_REDEEM_MSG, amountToRedeem, hdnSelectedUniversalPlayerId.Value);

                    ShowAlert(message, true);
                }
                else
                {
                    lblRedeemError.Text = string.IsNullOrEmpty(groupResult.Item2) ? bucketMessage : groupResult.Item2;
                    btnRedeemOK.Enabled = true;

                }

            }

        }



        private bool IsValidRedeemAmount(ref string errorMessage)
        {
            bool isError = false;
            bool isValidDecimalValue = true;

            try
            {
                var curSymbol = hdnRedeemCurSymbol.Value;
                int.TryParse(hdnRedeemDataPrecision.Value, out int dataPrecision);
                var setPrecision = new NumberFormatInfo() { NumberDecimalDigits = dataPrecision };
                // string lblcompvalueMin = $"{curSymbol}{Convert.ToDecimal(0.ToString("N", setPrecision))}";
                // string lblMax = $"{curSymbol}{Convert.ToDecimal(hdnRedeemCompValue.Value).ToString("N", setPrecision)}";
                string errorMsg1 = "Must be a value between  0 and " + hdnRedeemCompValue.Value;// + //lblcompvalueMin + " and " + lblMax;
                string errorMsg2 = string.Empty;

                var amtToRedeem = txtAmounttoRedeem.Text;
                var decimalValues = string.Empty;
                if (!string.IsNullOrEmpty(curSymbol)
                    && txtAmounttoRedeem.Text.Contains(curSymbol))
                {
                    amtToRedeem = txtAmounttoRedeem.Text.Replace(curSymbol, string.Empty);
                }

                if (amtToRedeem.Contains('.'))
                {
                    var startIndex = (amtToRedeem.IndexOf('.') + 1);
                    var length = amtToRedeem.Length - startIndex;
                    decimalValues = amtToRedeem.Substring(startIndex, length);
                }

                if (string.IsNullOrEmpty(amtToRedeem))
                {
                    isError = true;
                }
                else if (!decimal.TryParse(amtToRedeem, out decimal amtToRedeemValue))
                {
                    isError = true;
                }
                else if (amtToRedeemValue < 0)
                {
                    isError = true;
                }
                else if (Convert.ToDecimal(hdnRedeemCompValue.Value) < amtToRedeemValue)
                {
                    isError = true;
                }
                else if (Convert.ToDecimal(hdnRedeemCompValue.Value) == 0 && amtToRedeemValue != 0)
                {
                    isError = true;
                }
                else if (Convert.ToDecimal(hdnRedeemCompValue.Value) > 0 && amtToRedeemValue <= 0)
                {
                    isError = true;
                }

                if (!isError && decimal.TryParse(decimalValues, out decimal values) && values > 0)
                {
                    isValidDecimalValue = (decimalValues.Length > dataPrecision) ? false : true;
                    isError = (!isValidDecimalValue) ? true : false;
                    errorMsg2 = (dataPrecision.Equals(0))
                        ? "Decimal is not allowed."
                        : $"{dataPrecision} digits allowed after decimal.";
                }
                if (isError && !isValidDecimalValue)
                {
                    errorMessage = errorMsg2;
                    return false;
                }
                else if (isError)
                {
                    errorMessage = errorMsg1;
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("IsValidRedeemAmount", this.GetType().Name, ex.Message);
                return false;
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
        private PlayerRestriction PlayerRestriction(long playerId, long propertyId, Restrictions restriction, bool overrideRestriction)
        {
            ExclusionManager _exclusionManager = new ExclusionManager(GlobalConstants.LOYALTYCONNSTRING);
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
    }
}
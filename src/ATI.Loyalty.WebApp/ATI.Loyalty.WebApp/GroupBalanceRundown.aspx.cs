using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using Group = ATI.Loyalty.Models.BO.Group.Group;
using Ati.Buckets.Models.Enums;
using ATI.Loyalty.WebApp.Utils;
using ATI.Loyalty.Common.Shared.Utilities;
using Ati.Buckets.Models.Messages.Request.Transactions;
using BUSINESS.Utility;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.Common.Authentication;
using System.Text;
using ATI.Loyalty.Rewards.DAL;
using BUSINESS.Enums;
using ATI.Loyalty.Common.Shared;
using Entity.Enums;
using Entity;
using ATI.Loyalty.Models.BO.Group;
using System.Runtime.InteropServices.WindowsRuntime;
using ATI.Loyalty.WebApp.Common;
using ATI.Loyalty.Models.Enums.GroupsAndRewards;
using Ati.Buckets.Models.BO.Comp;

namespace ATI.Loyalty.WebApp
{
    public partial class GroupBalanceRundown : BasePage
    {
        enum RowIndex
        {
            No = 0,
            PlayerId = 1,
            Property = 2,
            TransactionDateTime = 3,
            TransactionType = 4,
            TransactionAmount = 5,
            AvailableBalance = 6,            
            Status=7,
            TransactionAmountToolTip = 8,
            AvailableBalanceToolTip=9,
            Action =10,
        };

        #region CommonConstants
        private const string IS_OVERRIDE = "IsOverride";
        private const string ISNUMERICBUCKET = "IsNumericBucket";
        private const string PLAYER_FUNCTION = "PlayerFunction";
        private const string ADJUSTMENTAMOUNT = "PlayerFunction";
        private const string PLAYERID = "PlayerFunction";
        private const string ADJUSTMENTBUCKETVIEWID = "PlayerFunction";
        private const string TRANSACTIONTYPEDESCRIPTION = "Description";
        private const string TRANSACTIONTYPEVALUE = "Value";
        private const string DATAPRECISION = "DataPrecision";
        private const string CURRENCYSYMBOL = "CurrencySymbol";
        private const string FUNCTIONAUTHOURIZATIONSTATUS = "FunctionAuthourizationStatus";


        #endregion

        #region ResxKeys

        #endregion

        #region Private Members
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
        #endregion

        private GroupPermissionInfo groupPermission = null;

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

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["GROUPPERMISSIONS"] != null)
            {
                groupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
            }

            if (groupPermission != null && (groupPermission.GROUPMANAGEMENT || groupPermission.VIEWGROUPMANAGEMENT))
            {
                
                if(!IsPostBack)
                {
                    long? groupRewardBenefitId = 0;
                    IEnumerable<GroupBenefit> selectedBenfits = ApiHelper.RestApiAccess.GetGroupOptionBenefits(GroupInfo.GroupMasterID);
                    IEnumerable<GroupMasterBenefits> benefits = ApiHelper.RestApiAccess.GetMasterBenefits()?.FindAll(x => x.Active);

                    var rewardBenefit = benefits?.FirstOrDefault(b => b.BenefitName.Equals(FixedBenefits.Rewards.GetDisplayName(), StringComparison.InvariantCultureIgnoreCase));
                    if (rewardBenefit != null)
                    {
                        groupRewardBenefitId = selectedBenfits.Where(b => b.BenefitID == rewardBenefit.BenefitID)?.FirstOrDefault()?.OtherBenefitTypeID;
                        var bucketViews = BucketApiHandler.ApiAccess.GetAllBucketViews(true);
                        txtGroupBucketView.Text= bucketViews.Where(x=>x.Id == groupRewardBenefitId)?.FirstOrDefault().DisplayName;
                    }

                    BindTransactionTypes();
                    List<GroupBalance> groupTransactions = GetBalanceFromAPI();
                    List<GroupBalanceUIModel> updatedGroupTransactions = TransformGroupTransactions(groupTransactions);
                    BindCustomGrid(DBUtil.ListToDataTable<GroupBalanceUIModel>(updatedGroupTransactions));
                    HandleRedirectFromFunctionAuthorization();
                }
                
            }
            else
            {
                Response.Redirect("Login.aspx");
            }
        }

        private List<GroupBalanceUIModel> TransformGroupTransactions(List<GroupBalance> groupTransactions)
        {
            List<GroupBalanceUIModel> updatedGroupTransactions = new List<GroupBalanceUIModel>();
            GroupBalanceUIModel groupBalanceUIModel=null;
            foreach (GroupBalance groupBalance in groupTransactions)
            {
                groupBalanceUIModel = new GroupBalanceUIModel();
                GetFormatedBalance(groupBalance.AvailableBalance, out string balanceTooltip, out string formatedBalance);

                groupBalanceUIModel.AvailableBalance = formatedBalance;
                groupBalanceUIModel.AvailableBalanceToolTip= balanceTooltip;

                GetFormatedBalance(groupBalance.AvailableBalance, out string transactionTooltip, out string formatedTransactionAmount);
                groupBalanceUIModel.TransctionAmount = formatedTransactionAmount;
                groupBalanceUIModel.TransactionAmountToolTip = transactionTooltip;

                groupBalanceUIModel.PropertyName = groupBalance.PropertyName;
                groupBalanceUIModel.Status = groupBalance.Status;
                groupBalanceUIModel.TransactionDateTime = groupBalance.TransactionDateTime;
                groupBalanceUIModel.UniversalPlayerID = groupBalance.UniversalPlayerID;
                groupBalanceUIModel.TransactionType= groupBalance.TransactionType;

                updatedGroupTransactions.Add(groupBalanceUIModel);

            }

            return updatedGroupTransactions;
        }

        private void GetFormatedBalance(decimal balance, out string tooltip, out string formatedBalance)
        {
            bool isNegativeBalance = balance < 0;
            balance = Convert.ToDecimal(isNegativeBalance ? balance * -1 : balance);
            string formattedValue = FormatUtility.GetFormattedAmount(balance, DataPrecision, CurrencySymbol, IstrimExpected: true);

            tooltip = isNegativeBalance ? "(" + formattedValue + ")" : formattedValue;
            formatedBalance = formattedValue.Length > 10 ? formattedValue.Substring(0, 10) + "..." : formattedValue;
        }

        public bool IsGroupSaved()
        {
            return (Session["GroupMasterId"] != null && Convert.ToInt32(Session["GroupMasterId"]) > 0);
        }
        private void BindTransactionTypes()
        {
            //todo: Add earning
            List<TransactionTypeEntity> listTransactionTypes = new List<TransactionTypeEntity>();
            listTransactionTypes.Add(new TransactionTypeEntity { Description = TransactionType.Adjustment.ToString(), Value = "1" });
            listTransactionTypes.Add(new TransactionTypeEntity { Description = TransactionType.Redeem.ToString(), Value = "2" });                                    
            listTransactionTypes.Add(new TransactionTypeEntity { Description = TransactionType.Expired.ToString(), Value = "3" });
            UIUtility.BindDropDown(ddlTransactionType, listTransactionTypes, TRANSACTIONTYPEDESCRIPTION, TRANSACTIONTYPEVALUE);
            
        }
        private void HandleRedirectFromFunctionAuthorization()
        {

            string transactionMessage = string.Empty;
            long? transactionId = null;
            int bucketId = 0;
            int bucketViewId = 0;
            long playerId=0;
            decimal adjustmentAmount = 0;
            PlayerFunction playerFunction = Session[PLAYER_FUNCTION] as PlayerFunction;
            if (playerFunction != null
                && playerFunction.Authorized
                && long.TryParse(playerFunction.FunctionValue1, out playerId)
                && int.TryParse(playerFunction.FunctionValue2, out bucketViewId)
                && int.TryParse(playerFunction.FunctionValue3, out bucketId)
                && decimal.TryParse(playerFunction.FunctionValue4, out adjustmentAmount)
                )
            {
                InitiateAdjustment(out transactionMessage, out transactionId, playerId, adjustmentAmount, Convert.ToInt64(Session["DefaultProp"]), bucketViewId, bucketId);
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
            List<GroupBalance> groupBalances = new List<GroupBalance>();
            for (int i = 0; i < 2; i++)
            {
                groupBalances.Add(new GroupBalance()
                {
                    AvailableBalance = i,
                    PropertyName = "Sterling",
                    UniversalPlayerID = "CX00000100"+i,
                    TransactionDateTime = DateTime.Now,
                    TransactionType = TransactionTypesEnum.Earning.GetDisplayName(),
                    TransctionAmount = i,
                    Status = "Group Reward",
                    
                });
            }
            groupBalances.Add(new GroupBalance()
            {
                AvailableBalance = -2,
                PropertyName = "Sterling",
                UniversalPlayerID = "CX000001001",
                TransactionDateTime = DateTime.Now,
                TransactionType = TransactionTypesEnum.Adjustment.GetDisplayName(),
                TransctionAmount = - 11,
                Status = "Void",
               
            });            

            return groupBalances;
        }

        private void BindCustomGrid(DataTable data)
        {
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
                        e.Row.Cells[(int)RowIndex.PlayerId].Visible = true;
                        e.Row.Cells[(int)RowIndex.Property].Visible = true;
                        e.Row.Cells[(int)RowIndex.TransactionDateTime].Visible = true;
                        e.Row.Cells[(int)RowIndex.TransactionType].Visible = true;
                        e.Row.Cells[(int)RowIndex.TransactionAmount].Visible = true;
                        e.Row.Cells[(int)RowIndex.AvailableBalance].Visible = true;
                        e.Row.Cells[(int)RowIndex.Status].Visible = true;
                        e.Row.Cells[(int)RowIndex.AvailableBalanceToolTip].Visible = false;
                        e.Row.Cells[(int)RowIndex.TransactionAmountToolTip].Visible = false;
                        e.Row.Cells[(int)RowIndex.Action].Visible = false;


                        e.Row.Cells[(int)RowIndex.PlayerId].Width = Unit.Percentage(15);
                        e.Row.Cells[(int)RowIndex.PlayerId].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.PlayerId].Text = Localize("UNIVERSALID");

                        e.Row.Cells[(int)RowIndex.Property].Width = Unit.Percentage(15);
                        e.Row.Cells[(int)RowIndex.Property].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.Property].Text = Localize("PROPERTY");

                        e.Row.Cells[(int)RowIndex.TransactionDateTime].Width = Unit.Percentage(15);
                        e.Row.Cells[(int)RowIndex.TransactionDateTime].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.TransactionDateTime].Text = Localize("TRANSACTIONDATETIME");

                        e.Row.Cells[(int)RowIndex.TransactionType].Width = Unit.Percentage(10);
                        e.Row.Cells[(int)RowIndex.TransactionType].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.TransactionType].Text = Localize("TRANSACTIONTYPE");

                        e.Row.Cells[(int)RowIndex.TransactionAmount].Width = Unit.Percentage(15);
                        e.Row.Cells[(int)RowIndex.TransactionAmount].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.TransactionAmount].Text = Localize("TRANSACTIONAMOUNT");

                        e.Row.Cells[(int)RowIndex.AvailableBalance].Width = Unit.Percentage(15);
                        e.Row.Cells[(int)RowIndex.AvailableBalance].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.AvailableBalance].Text = Localize("AVAILABLEBALANCE");

                        e.Row.Cells[(int)RowIndex.Status].Width = Unit.Percentage(10);
                        e.Row.Cells[(int)RowIndex.Status].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.Status].Text = Localize("STATUS");

                    }
                    break;
                case DataControlRowType.Footer:
                    {
                        e.Row.Cells[(int)RowIndex.No].Visible = false;
                        e.Row.Cells[(int)RowIndex.PlayerId].Visible = false;
                        e.Row.Cells[(int)RowIndex.Property].Visible = false;
                        e.Row.Cells[(int)RowIndex.TransactionDateTime].Visible = false;
                        e.Row.Cells[(int)RowIndex.TransactionType].Visible = false;
                        e.Row.Cells[(int)RowIndex.TransactionAmount].Visible = false;
                        e.Row.Cells[(int)RowIndex.AvailableBalance].Visible = false;
                        e.Row.Cells[(int)RowIndex.Status].Visible = false;
                        e.Row.Cells[(int)RowIndex.AvailableBalanceToolTip].Visible = false;
                        e.Row.Cells[(int)RowIndex.TransactionAmountToolTip].Visible = false;
                        e.Row.Cells[(int)RowIndex.Action].Visible = false;
                    }
                    break;
                case DataControlRowType.DataRow:
                    {
                        e.Row.Cells[(int)RowIndex.No].Visible = false;
                        e.Row.Cells[(int)RowIndex.PlayerId].Visible = true;
                        e.Row.Cells[(int)RowIndex.Property].Visible = true;
                        e.Row.Cells[(int)RowIndex.TransactionDateTime].Visible = true;
                        e.Row.Cells[(int)RowIndex.TransactionType].Visible = true;
                        e.Row.Cells[(int)RowIndex.TransactionAmount].Visible = true;
                        e.Row.Cells[(int)RowIndex.AvailableBalance].Visible = true;
                        e.Row.Cells[(int)RowIndex.Status].Visible = true;
                        e.Row.Cells[(int)RowIndex.AvailableBalanceToolTip].Visible = false;
                        e.Row.Cells[(int)RowIndex.TransactionAmountToolTip].Visible = false;
                        e.Row.Cells[(int)RowIndex.Action].Visible = false;


                        e.Row.Cells[(int)RowIndex.PlayerId].Width = Unit.Percentage(15);
                        e.Row.Cells[(int)RowIndex.Property].Width = Unit.Percentage(15);
                        e.Row.Cells[(int)RowIndex.TransactionDateTime].Width = Unit.Percentage(15);
                        e.Row.Cells[(int)RowIndex.TransactionType].Width = Unit.Percentage(10);
                        e.Row.Cells[(int)RowIndex.TransactionAmount].Width = Unit.Percentage(15);
                        e.Row.Cells[(int)RowIndex.AvailableBalance].Width = Unit.Percentage(15);
                        e.Row.Cells[(int)RowIndex.Status].Width = Unit.Percentage(10);
                        

                        e.Row.Cells[(int)RowIndex.PlayerId].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.Property].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.TransactionDateTime].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.TransactionType].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.TransactionAmount].CssClass = "text-left";
                        e.Row.Cells[(int)RowIndex.AvailableBalance].CssClass = "text-left";                        
                        e.Row.Cells[(int)RowIndex.Status].CssClass = "text-left";

                        

                        e.Row.Cells[(int)RowIndex.PlayerId].ToolTip = e.Row.Cells[(int)RowIndex.PlayerId].Text;
                        e.Row.Cells[(int)RowIndex.Property].ToolTip = e.Row.Cells[(int)RowIndex.Property].Text;
                        e.Row.Cells[(int)RowIndex.TransactionDateTime].ToolTip = e.Row.Cells[(int)RowIndex.TransactionDateTime].Text;
                        e.Row.Cells[(int)RowIndex.TransactionType].ToolTip = e.Row.Cells[(int)RowIndex.TransactionType].Text;
                        e.Row.Cells[(int)RowIndex.TransactionAmount].ToolTip = e.Row.Cells[(int)RowIndex.TransactionAmountToolTip].Text;
                        e.Row.Cells[(int)RowIndex.AvailableBalance].ToolTip = e.Row.Cells[(int)RowIndex.AvailableBalanceToolTip].Text;                        
                        e.Row.Cells[(int)RowIndex.Status].ToolTip = e.Row.Cells[(int)RowIndex.Status].Text;                        
                        
                    }
                    break;
                default:
                    break;
            }
        }
        protected void btnSearch_Click(object sender, EventArgs e)
        {
        }
        protected void btnAdjustGroupBalance_Click(object sender, EventArgs e)
        {
            string transactionMessage = string.Empty;
            long? transactionId = null;

            //long playerId=GetGroupAdjustmentPlayerId();
            long playerId = 209;
            decimal adjustmentAmount = Convert.ToDecimal(txtAdjustmentAmount.Text);
            long propertyId = Convert.ToInt64(Session["DefaultProp"]);
            
            int bucketViewId = 110;
            int bucketId = 0;

            var bucketViews=BucketApiHandler.ApiAccess.GetAllBucketViews(true);
            bucketViews.CheckBucketViewPermission(bucketViews, GetAdGroupList());

            var bucketViewInfo = bucketViews.Where(x => x.Id == bucketViewId).FirstOrDefault();
            var bucket = bucketViewInfo.BucketInfo.Where(y => y.IsPrimaryBucket).FirstOrDefault();
            bucketId = bucket.Id;

            IsNumericBucket = bucketViewInfo.BucketTypeId==(int)BucketTypeEnum.Numeric;
            

            var buckets = BucketApiHandler.ApiAccess.GetAllExtendedBuckets(true);
            var bucketInfo = buckets?.FirstOrDefault(y => y.ID == bucketId);

            DataPrecision = bucketInfo.DataPrecision;
            CurrencySymbol = bucketInfo.CurrencySymbol;

            (bool isValidBucket, BucketStatus bucketStatus) = BucketInfoHelper.GetBucketStatus(bucketInfo, WebAppPageHelper.GetPropertyDateTime(Convert.ToInt64(Session["DefaultProp"])));

            if (!isValidBucket)
            {
                if(bucketStatus==BucketStatus.Expired)
                    lblMessageGroup.Text = "Bucket is expired";
                else if(bucketStatus == BucketStatus.NotStarted)
                    lblMessageGroup.Text = "Bucket is not started yet";
                else if (bucketStatus == BucketStatus.Inactive)
                    lblMessageGroup.Text = "Bucket is inactive";
                return;
            }
            string groupDateValidation=ValidateGroupState();
            if(!string.IsNullOrEmpty(groupDateValidation))
            {
                lblMessageGroup.Text = groupDateValidation;
                return;
            }
            

            //Introduce the Function Authorization
            OverrideDAL overridedal = new OverrideDAL();
            OverRideType overRideType = OverRideType.AdjustCorporateRewardBalance;
            var adjstCrprtRwrdBlncFnctnAuthorization = overridedal.GetUC_X_OverrideTypeList(Convert.ToInt64(overRideType))[0];

            if (adjstCrprtRwrdBlncFnctnAuthorization != null && (adjstCrprtRwrdBlncFnctnAuthorization.ShowComment
                || adjstCrprtRwrdBlncFnctnAuthorization.ShowPassword
                || adjstCrprtRwrdBlncFnctnAuthorization.ShowReason) && bucketInfo.IsFunctionalAuthorization)
            {

                var playerFunction = new PlayerFunction()
                {
                    Authorized = false,
                    FunctionValue1 = playerId.ToString(),
                    FunctionValue2 = bucketViewId.ToString(),
                    FunctionValue3 = bucketId.ToString(),
                    FunctionValue4 = txtAdjustmentAmount.Text,
                    PlayerID = playerId.ToString(),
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
                    InitiateAdjustment(out transactionMessage, out transactionId, playerId, adjustmentAmount, propertyId, bucketViewId, bucketId);
                }
            }
            else
            {
                InitiateAdjustment(out transactionMessage, out transactionId, playerId, adjustmentAmount, propertyId, bucketViewId, bucketId);
            }
        }

        private string ValidateGroupState()
        {
            Group group = new Group();
            DateTime currentPropertyDatetime = WebAppPageHelper.GetPropertyDateTime(Convert.ToInt64(Session["DefaultProp"]));
            if(!group.Active.Value)
            {
                return "Group is not active";
            }
            if(group.EndDate.Value.Date<currentPropertyDatetime.Date)
            {
                return "Group is already ended";
            }

            return String.Empty;
        }

        private void InitiateAdjustment(out string transactionMessage, out long? transactionId, long playerId, decimal adjustmentAmount, long propertyId, int bucketViewId, int bucketId)
        {
            AdjustmentRequestMessage requestMessage = new AdjustmentRequestMessage()
            {
                PlayerId = playerId,
                BucketId = bucketId,
                BucketViewId = bucketViewId,
                Amount = adjustmentAmount,
                UserId = SessionUserId,
                TransactionTypeId = TransactionTypesEnum.Adjustment,
                AdGroupId = BucketViewHelper.AdGroupBucketViewMapper.Where(x => x.Key.Id == bucketViewId) != null ? BucketViewHelper.AdGroupBucketViewMapper.Where(x => x.Key.Id == bucketViewId).FirstOrDefault().Value : -1,
                PropertyId = propertyId,
                TransactionInitiatorId = TransactionInitiatorsEnum.Adjustment,
                InterfaceId = InterfacesEnum.OasisLoyaltyWeb,
                ExpirationDTO = DateTimeOffset.MaxValue,
                IsVoid = false,
                Comments = Session["AuthComments"] as string,
                PasswordUsed = Convert.ToBoolean(FormDAL.longornull(Session["AuthPassword"])),
                ReasonID = FormDAL.longornull(Session["AuthReason"]),
                UserIp = Request.UserHostAddress,
                OverrideTypeId = Convert.ToInt64(OverRideType.AdjustCorporateRewardBalance),
                PropertyGroupList = propertyId.ToString(),
                DefaultPropertyId = propertyId,
                PlayerGroupID = 389000

            };
            (transactionMessage, transactionId) = BucketApiHandler.ApiAccess.PostAdjustment(playerId, requestMessage);
            if(transactionMessage != null && transactionId>0)
            {
                lblMessageGroup.ForeColor = System.Drawing.Color.Green;
                lblMessageGroup.Text = "Success";
            }
            else
            {
                lblMessageGroup.Text = "Failed";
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

        private long GetGroupAdjustmentPlayerId()
        {
            throw new  NotImplementedException();
        }

        protected void ddlTransactionType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        protected void grid_GroupList_SelectedIndexChanged(object sender, EventArgs e)
        {
        }        


    }

    //TODO: Move to model
    public class GroupBalanceUIModel
    {        
        public string UniversalPlayerID { get; set; }              
        public string PropertyName { get; set; }
        public DateTime TransactionDateTime { get; set; }
        public string TransactionType { get; set; }
        public string TransctionAmount { get; set; }
        public string AvailableBalance { get; set; }
        public string Status { get; set; }
        public string TransactionAmountToolTip { get; set; }
        public string AvailableBalanceToolTip { get; set; }
    }
    public class GroupBalance
    {
        public string UniversalPlayerID { get; set; }
        public string PropertyName { get; set; }
        public DateTime TransactionDateTime { get; set; }
        public string TransactionType { get; set; }
        public decimal TransctionAmount { get; set; }
        public decimal AvailableBalance { get; set; }
        public string Status { get; set; }       
    }
}
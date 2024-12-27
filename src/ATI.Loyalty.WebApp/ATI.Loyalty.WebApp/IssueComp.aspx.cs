using Ati.Buckets.Models.BO.BucketStore;
using Ati.Buckets.Models.BO.BucketView;
using Ati.Buckets.Models.BO.Cache.Limits;
using Ati.Buckets.Models.BO.Comp;
using Ati.Buckets.Models.BO.Outlet;
using Ati.Buckets.Models.BO.Transactions;
using Ati.Buckets.Models.Enums;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Common.Business.Manager.Class;
using ATI.Loyalty.Common.Business.Manager.Interface;
using ATI.Loyalty.Common.Business.System.Common;
using ATI.Loyalty.Common.Business.Utilities.TimeZoneWrapper;
using ATI.Loyalty.Common.Data;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Enum;
using ATI.Loyalty.Common.Shared.Utilities;
using BUSINESS.Enums;
using BUSINESS.Utility;
using ATI.Loyalty.Rewards.Data;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.BUSINESS;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utils;
using Microsoft.Practices.EnterpriseLibrary.Common.Utility;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using static ATI.Loyalty.WebApp.Resources.Resource;
using static ATI.Loyalty.WebApp.App_Constants.AppConstants;
using static System.Reflection.MethodBase;
using OutletStatusEnum = ATI.Loyalty.Common.Shared.BucketApiEnums.OutletStatus;
using TypeInfo = ATI.Loyalty.WebApp.Entity.TypeInfo;
using ATI.Loyalty.WebApp.Common;

namespace ATI.Loyalty.WebApp
{
    public partial class IssueComp : BasePage
    {
        #region Private Variables
        ITimeZoneWrapper _timeZoneWrapper = null;
        IExclusionManager _exclusionManager;
        private long _lnPropId;
        private long _lnPlayerId;
        private GroupPermissionInfo groupPermission = null;
        private SessionInfo objSessionInfo;
        private String connString = ConfigurationManager.ConnectionStrings[GlobalConstants.PennDB].ConnectionString;
        private IPlayerBll _playerBll;
        private const string USER_SESSION_DATA = "UserSessionData";

        private const string SELECT_REASON = "--Select Reason--";
        private const string OVERRIDE_REASON = "OverrideReason";
        private const string REASON_ID = "ID";
        private const string DISCCOMP = "DiscComp";

        #endregion Private Variables

        #region Properties

        public IPlayerBll PlayerBll
        {
            get
            {
                if (_playerBll == null)
                {
                    _playerBll = new PlayerBLL();
                }

                return _playerBll;
            }
        }

        /// <summary>
        /// The property name
        /// </summary>
        private const string PROPERTY_NAME = "PropertyName";

        /// <summary>
        /// The property identifier
        /// </summary>
        private const string PROPERTY_ID = "PropertyID";

        private long SessionUserId
        {
            get
            {
                return Convert.ToInt64(Session["LoginUserId"]);
            }
        }

        private long PlayerId
        {
            get
            {
                return Convert.ToInt64(Session[Player_Id]);
            }
        }

        private long PropertyId
        {
            get
            {
                return Convert.ToInt64(Session[Default_Prop]);
            }
        }

        private int ADUserGroupId
        {
            get
            {
                return GetADGroupsId();
            }
        }

        private List<Outlet> _outlets
        {
            get
            {
                return (ViewState["outlets"] != null) ? (List<Outlet>)ViewState["outlets"] : null;
            }
            set
            {
                ViewState["outlets"] = value;
            }
        }

        private List<CompItem> _compItems
        {
            get
            {
                return (ViewState["compItems"] != null) ? (List<CompItem>)ViewState["compItems"] : null;
            }
            set
            {
                ViewState["compItems"] = value;
            }
        }

        private List<CompLimits> _compLimits
        {
            get
            {
                return (ViewState["CompLimits"] != null) ? (List<CompLimits>)ViewState["CompLimits"] : null;
            }
            set
            {
                ViewState["CompLimits"] = value;
            }
        }

        private List<BucketViewInfo> _bucketViewCollection
        {
            get
            {
                return (ViewState["BucketsViews"] != null)
                    ? (List<BucketViewInfo>)ViewState["BucketsViews"]
                    : null;
            }
            set
            {
                ViewState["BucketsViews"] = value;
            }
        }

        private List<BucketInfo> _bucketInfoCollection
        {
            get
            {
                return (ViewState["BucketInfo"] != null)
                    ? (List<BucketInfo>)ViewState["BucketInfo"]
                    : null;
            }
            set
            {
                ViewState["BucketInfo"] = value;
            }
        }

        private List<BucketBalanceInfo> _bucketBalanceInfos
        {
            get
            {
                return (ViewState["bucketBalanceInfo"] != null)
                    ? (List<BucketBalanceInfo>)ViewState["bucketBalanceInfo"]
                    : null;
            }
            set
            {
                ViewState["bucketBalanceInfo"] = value;
            }
        }

        private List<Currencies> _currencyCollection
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

        private bool _isEnabledFunctionAuthorization
        {
            get
            {
                return (ViewState["functionAuth"] != null)
                       ? (bool)ViewState["functionAuth"]
                       : false;
            }
            set
            {
                ViewState["functionAuth"] = value;
            }
        }

        private UC_X_OverrideType _OverrideType
        {
            get
            {
                return (ViewState["OverrideType"] != null)
                    ? (UC_X_OverrideType)ViewState["OverrideType"]
                    : new UC_X_OverrideType();
            }
            set
            {
                ViewState["OverrideType"] = value;
            }
        }

        private List<AllBucketLimits> _allBucketLimits
        {
            get
            {
                return (ViewState["allBucketLimits"] != null)
                    ? (List<AllBucketLimits>)ViewState["allBucketLimits"]
                    : null;
            }
            set
            {
                ViewState["allBucketLimits"] = value;
            }
        }

        private string _currencySymbol
        {
            get
            {
                return ViewState["currencySymbol"] != null ? ViewState["currencySymbol"].ToString() : string.Empty;
            }
            set
            {
                ViewState["currencySymbol"] = value;
            }
        }

        private int _precision
        {
            get
            {
                return ViewState["precision"] != null ? Convert.ToInt32(ViewState["precision"]) : 0;
            }
            set
            {
                ViewState["precision"] = value;
            }
        }

        private readonly BucketPermissionDal _bucketPermissionDal = new BucketPermissionDal(LoggingManagerSerilog.Log, GlobalConstants.PennDB);


        #endregion  Properties

        #region Page Events

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session[GROUP_PERMISSION] != null)
            {
                groupPermission = (GroupPermissionInfo)Session[GROUP_PERMISSION];
                objSessionInfo = (SessionInfo)Session[User_SessionData];
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "reloadParent", "reloadParent()", true);
            }

            if (!IsPostBack)
            {
                try
                {
                    ClearValues();

                    PlayerFunction playerFunction = Session[PLAYER_FUNCTION] as PlayerFunction;
                    if (playerFunction != null && playerFunction.PlayerFunctionType == Entity.OverRideType.IssueComp
                        && playerFunction.Authorized && playerFunction.PlayerID == Session["PlayerId"] as string)
                    {
                        rdoCompEarning.Checked = playerFunction.FunctionValue1 == COMP_SECONDARY_AUTH;
                        rdoDiscretionaryComp.Checked = playerFunction.FunctionValue1 == DCOMP_SECONDARY_AUTH;
                        IssueCompToPlayer(playerFunction.CompIssueInfo);
                        Session[PLAYER_FUNCTION] = null;
                        Session[AUTH_COMMENTS] = null;
                        Session[SECONDARY_AUTH_CONFIG_CODE] = null;
                    }
                    else
                    {
                        InitialSetup();
                    }
                }
                catch (Exception ex)
                {
                    ErrorLoggerDAL.ErrorLog(GetCurrentMethod().Name, this.GetType().Name, ex.Message);
                }
            }
            //rdoCompEarning.Text = $"{Global.DisplayName.DisplayNameComps} Earnings";
            ScriptManager.RegisterStartupScript(Page, this.GetType(), HIDE_CALENDAR_HEADER, HIDE_CALENDAR_METHOD, true);
        }

        protected void rdoComps_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), HIDE_CALENDAR_HEADER, HIDE_CALENDAR_METHOD, true);
                RadioButton rdo = (RadioButton)sender;
                lblStatus.Text = String.Empty;

                if (rdo.ID == "rdoCompEarning")
                {
                    TxtCompCount.Text = Zero;
                    // SetCompValueControls(ddlCompItem.SelectedValue, TxtCompCount.Text);
                    //txtTotalCompValue.ReadOnly = true;
                    //txtTotalCompValue.Enabled = false;
                }
                else
                {
                    //txtTotalCompValue.ReadOnly = false;
                    //txtTotalCompValue.Enabled = true;
                    // compType_fillVales(false);
                }
                ResetControls();
                EnableFunctionAuthorizationControls();
                InitialSetup(true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        protected void DDLCompType_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), HIDE_CALENDAR_HEADER, HIDE_CALENDAR_METHOD, true);
                lblStatus.Text = String.Empty;
                ResetControls();
                BindOutlet();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        protected void ddlProperty_SelectedIndexChanged(object sender, EventArgs e)
        {
            ResetControls();
            BindOutlet();
        }

        protected void ddlOutlet_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindCompItem(sender == null);
            BindBucket();
        }

        protected void ddlCompItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), HIDE_CALENDAR_HEADER, HIDE_CALENDAR_METHOD, true);
                ResetControls(true);
                txtTotalCompValue.Enabled = true;

                if (ddlCompItem.SelectedValue != "0")
                {
                    if (sender == null)
                    {
                        BindBucket();
                    }
                    else
                    {
                        int.TryParse(ddlBucket.SelectedValue, out int bucketViewId);
                        long.TryParse(ddlCompItem.SelectedValue, out long compItemId);
                        var copItem = _compItems?.FirstOrDefault(c => c.ID.Equals(compItemId));

                        if (copItem != null && copItem.CustomerValue.Equals(0))
                        {
                            txtTotalCompValue.Enabled = false;
                            hdnCompInternalValue.Value = copItem.InternalValue.ToString();
                        }
                        BindBucket();
                    }
                }

                if (ddlBucket.SelectedValue == "0" || string.IsNullOrEmpty(ddlBucket.SelectedValue))
                {
                    BindBucket();
                }
                else if (ddlCompItem.SelectedValue == "0")
                {
                    BindBucket();
                    BindCompItem();
                }
                else
                {
                    CalculateBalance();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        protected void ddlBucket_SelectedIndexChanged(object sender, EventArgs e)
        {
            // reset pricing control
            ResetControls(true);

            int.TryParse(ddlBucket.SelectedValue, out int bucketViewId);
            long.TryParse(ddlCompItem.SelectedValue, out long compItemId);
            if (compItemId > 0 && bucketViewId > 0)
            {
                CompItem compItem = _compItems.FirstOrDefault(com => com.ID.Equals(compItemId));
                if (!compItem.BucketViews.Any(bkt => bkt.BucketViewID.Equals(bucketViewId)))
                {
                    BindCompItem();
                }
            }
            else if (ddlBucket.SelectedValue == "0")
            {
                BindCompItem();
                BindBucket();
            }
            else
            {
                BindCompItem();
            }

            // Calculate available bucket balance
            CalculateBalance();

            // Enable function authorization controls
            EnableFunctionAuthorizationControls();
        }

        protected void TxtCompCount_TextChanged(object sender, EventArgs e)
        {
            try
            {
                lblStatus.Text = String.Empty;
                hdnTotalCompValue.Value = Zero;

                if (ddlCompItem.SelectedValue.Equals("0"))
                {
                    lblStatus.Text = Localize("MSG_SELECT_COMPITEM");
                    lblStatus.ForeColor = Color.Red;
                    return;
                }
                else if (ddlBucket.SelectedValue.Equals("0"))
                {
                    lblStatus.Text = Localize("MSG_SELECT_BUCKET");
                    lblStatus.ForeColor = Color.Red;
                    return;
                }
                else
                {
                    CalculateBalance(isApplyCoversion: true);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        protected void btnIssueComp_Click(object sender, EventArgs e)
        {
            try
            {
                _lnPropId = Convert.ToInt64(Session[Default_Prop]);
                _lnPlayerId = Convert.ToInt64(Session[Player_Id]);
                _exclusionManager = new ExclusionManager(GlobalConstants.PennDB);

                PlayerRestriction issueCompRestricted = _exclusionManager.GetPlayerRestriction(_lnPropId, _lnPlayerId, Restrictions.IssueComp, DateTime.Now, groupPermission.DAPOVERRIDE);
                PlayerRestriction issueDcompRestricted = _exclusionManager.GetPlayerRestriction(_lnPropId, _lnPlayerId, Restrictions.IssueDiscretionaryComp, DateTime.Now, groupPermission.DAPOVERRIDE);
                if (rdoCompEarning.Checked && issueCompRestricted != null && issueCompRestricted.IsRestricted)
                {
                    lblStatus.Text = string.Format(GlobalConstants.CONFIGURABLE_EXCLUSION_MESSAGE, issueCompRestricted.ExclusionPlan != null ? issueCompRestricted.ExclusionPlan.ExclusionPlanName : string.Empty);
                    lblStatus.ForeColor = Color.Red;
                }
                else if (rdoDiscretionaryComp.Checked && issueDcompRestricted != null && issueDcompRestricted.IsRestricted)
                {
                    lblStatus.Text = string.Format(GlobalConstants.CONFIGURABLE_EXCLUSION_MESSAGE, issueDcompRestricted.ExclusionPlan != null ? issueDcompRestricted.ExclusionPlan.ExclusionPlanName : string.Empty);
                    lblStatus.ForeColor = Color.Red;
                }
                else
                {
                    lblCompMsg.Text = String.Empty;
                    lblStatus.Text = string.Empty;
                    CalculateBalance();
                    if (btnIssueComp.Enabled && IsValidCompItem())
                    {
                        IssueCompToPlayer(GetCompIssueInfoEntity());
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
            finally
            {
                // hide progress bar
                ScriptManager.RegisterStartupScript(base.Page, this.GetType(), "DisableTimer", "DisableTimer();DisplayUserLogin(1);", true);
            }
        }

        /// <summary>
        /// This event is used in js to re-calculate the pricing
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void txtTotalCompValue_Click(object sender, EventArgs e)
        {
            try
            {
                TxtCompCount.Enabled = true;
                int bucketViewId = 0;

                if (ddlCompItem.SelectedIndex.Equals(0))
                {
                    lblStatus.Text = Localize("MSG_SELECT_COMPITEM");
                    lblStatus.ForeColor = Color.Red;
                    return;
                }
                else if (ddlBucket.SelectedIndex.Equals(0))
                {
                    lblStatus.Text = Localize("MSG_SELECT_BUCKET");
                    lblStatus.ForeColor = Color.Red;
                    return;
                }

                if (hdnCompVal.Value != String.Empty)
                {
                    ResetControls(true);
                    string compValue = string.Empty;
                    int.TryParse(ddlBucket.SelectedValue, out bucketViewId);

                    // removing currency symbol from comp value
                    compValue = (!string.IsNullOrEmpty(_currencySymbol)
                                && (hdnCompVal.Value.IndexOf(_currencySymbol) >= 0))
                        ? hdnCompVal.Value.Replace(_currencySymbol, string.Empty)
                        : hdnCompVal.Value;

                    if (Convert.ToDecimal(compValue) > 0)
                    {
                        TxtCompCount.Text = "1";
                        TxtCompCount.Enabled = false;
                        hdnTotalCompValue.Value = compValue;
                        hdnCompVal.Value = String.Empty;
                    }
                }
                CalculateBalance();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(GetCurrentMethod().Name, GetType().Name, ex.Message);
            }
        }

        #endregion // Page Events

        #region// Public Methods

        //Get Visitor IP address method
        public string GetVisitorIpAddress()
        {
            string stringIpAddress = String.Empty;
            try
            {
                stringIpAddress = Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
                if (stringIpAddress == null) //may be the HTTP_X_FORWARDED_FOR is null
                {
                    stringIpAddress = Request.ServerVariables["REMOTE_ADDR"];//we can use REMOTE_ADDR
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
            return stringIpAddress;
        }

        #endregion

        #region// Private Methods

        private void ClearValues()
        {
            _lnPropId = 0;
            _lnPlayerId = 0;
        }

        /// <summary>
        /// Initial Setup for the Page.
        /// </summary>
        private void InitialSetup(bool isDropDownChanged = false)
        {
            try
            {
                // Getting all active bucket view
                if (_bucketViewCollection == null)
                {
                    _bucketViewCollection = BucketApiHandler.ApiAccess.GetAllBucketViews()?.Where(bv =>
                        bv.IsActive && (!bv.PrimaryBucketViewId.HasValue || bv.PrimaryBucketViewId == 0)).ToList();
                }

                // get all buckets
                if (_bucketInfoCollection == null)
                {
                    _bucketInfoCollection = BucketApiHandler.ApiAccess.GetAllExtendedBuckets();
                }

                // get all currencies
                if (_currencyCollection == null)
                {
                    BucketLookup bucketLookups = BucketApiHandler.ApiAccess.GetBucketLookUps();
                    _currencyCollection = bucketLookups?.Currencies.ToList();
                }

                if (Session[Default_Prop] != null)
                {
                    #region // Bind comp type dropdown

                    List<TypeInfo> _lstOutletType = CompDAL.GetOutletType();
                    DDLCompType.DataSource = _lstOutletType.Where(x => x.Active == true);
                    DDLCompType.DataTextField = TYPE_NAME;
                    DDLCompType.DataValueField = TYPE_ID;
                    DDLCompType.DataBind();

                    #endregion

                    BindProperty();
                    // BindOutlet();
                }

                #region // groupPermission.ISSUECOMP
                if (!isDropDownChanged)
                {
                    if (groupPermission.ISSUECOMP)
                    {
                        rdoCompEarning.Enabled = true;
                        rdoCompEarning.Checked = true;
                    }
                    else
                    {
                        rdoCompEarning.Enabled = false;
                        rdoCompEarning.Checked = false;
                    }
                }
                #endregion

                #region // (groupPermission.FNISSUEDISCRETIONARYCOMP)
                //UserSessionManager objUserSessionManager = new UserSessionManager();
                //DataSet dsProperty = objUserSessionManager.ADGroupUserPropertyAccess(Convert.ToString(Session["ADGroupList"]));
                //DataView dv = dsProperty.Tables[0].DefaultView;
                //dv.RowFilter = DEFAULT_FLAG;
                //int DescComp = 0;
                //if (dv != null && dv.Table != null && dv.Table.Rows.Count > 0 && dv.Table.Rows[0][3] != DBNull.Value)
                //{
                //    DescComp = Convert.ToInt32(dv.Table.Rows[0][3]);
                //}

                if (!isDropDownChanged)
                {
                    if (groupPermission.FNISSUEDISCRETIONARYCOMP)
                    {
                        rdoDiscretionaryComp.Enabled = true;
                        rdoDiscretionaryComp.Checked = rdoCompEarning.Checked ? false : true;
                    }
                    else
                    {
                        rdoDiscretionaryComp.Enabled = false;
                        rdoDiscretionaryComp.Checked = false;
                    }
                }
                #endregion

                // CalculatCompRemaining();
                txtIssuedDate.Text = DateTime.Now.ToString(MM_DD_YYYY_FORMAT);

                // todo: setting date format for calender
                // calIssuedDate.Format = MM_DD_YYYY_FORMAT;

                // ResetControls();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private void IssueCompToPlayer(CompIssueInfo compIssueInfo)
        {
            bool isSuccess = false;
            var compMessage = string.Empty;
            try
            {
                compIssueInfo.HasDapOverridePermission = groupPermission.DAPOVERRIDE;
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "ProgressBar", "ShowProgress();", true);
                string compNumber = string.Empty;
                long transactionId = 0;
                var result = BucketApiHandler.ApiAccess.IssueCompToPlayer(compIssueInfo, ref compNumber, ref transactionId);
                isSuccess = result.Item1;
                compMessage = result.Item2;

                if (isSuccess)
                {
                    BucketInfo bucketInfo = PrimaryBucketDetail(compIssueInfo.BucketViewId);
                    string formattedValue = string.Empty;
                    if (bucketInfo != null && !string.IsNullOrWhiteSpace(bucketInfo.ConversionCurrencySymbol))
                    {
                        compIssueInfo.CompValue = compIssueInfo.CompValue * (bucketInfo.ConversionRate ?? 1);
                        formattedValue = GetFormatedBalance(bucketInfo.ConversionCurrencySymbol, compIssueInfo.CompValue, bucketInfo.DataPrecision);
                    }
                    else
                    {
                        formattedValue = GetFormatedBalance(bucketInfo?.CurrencySymbol ?? _currencySymbol, compIssueInfo.CompValue, _precision);
                    }
                    if (rdoDiscretionaryComp.Checked)
                        compMessage = string.Format(Localize($"IssueDcompSuccess"), compNumber, formattedValue);
                    else
                        compMessage = string.Format(Localize($"IssueCompSuccess"), compNumber, formattedValue);

                    long outletId = 0;
                    if (ddlOutlet.SelectedValue != "")
                    {
                        long.TryParse(ddlOutlet.SelectedValue, out outletId);
                    }
                    else if (compIssueInfo.OutletId != null)
                    {
                        outletId = Convert.ToInt64(compIssueInfo.OutletId);
                    }
                    long formId = 0;
                    if (compIssueInfo.FormId != null)
                    {
                        formId = Convert.ToInt64(compIssueInfo.FormId);
                    }
                    else if (_outlets != null)
                    {
                        var outletObj = _outlets.FirstOrDefault(o => o.ID == outletId);
                        formId = (outletObj != null) ? outletObj.FormId : 0;
                    }

                    int supervisorUserId = (int)compIssueInfo.SupervisorUserId;
                    IList<UserLoginDataStore> users = new LoginManager().GetUserLogin();
                    string strAutheriser = supervisorUserId != 0 ? users.FirstOrDefault(i => i.UserId == supervisorUserId).UserName : string.Empty;

                    if (formId != 0)
                    {
                        List<BucketInfo> buckets = BucketApiHandler.ApiAccess.GetAllExtendedBuckets();
                        bool isDcomp = buckets?.FirstOrDefault(x => x.BucketViewInfos.Any(y => y.BucketViewId == compIssueInfo.BucketViewId))?.IsPointInTime == true;
                        Int64.TryParse(ddlCompItem.SelectedValue, out long compItemId);
                        var selectedCompItem = _compItems?.FirstOrDefault(com => com.ID.Equals(compItemId));
                        string currencySymbol = GetCurrencySymbol(bucketInfo);
                        if (selectedCompItem.CustomerValue.Equals(default(decimal)))
                        {
                            formattedValue = formattedValue = GetFormatedBalance(bucketInfo?.CurrencySymbol ?? bucketInfo?.ConversionCurrencySymbol ?? String.Empty, selectedCompItem.InternalValue * compIssueInfo.CompCount, bucketInfo.DataPrecision);
                        }
                        string amt = formattedValue.Replace(currencySymbol, string.Empty);
                        PrintComp(transactionId, objSessionInfo.LoginName, strAutheriser, compMessage, formId, isDcomp, compIssueInfo.CompCount, outletId, currencySymbol, amt);
                        Session[GlobalConstants.ISSUE_COMP_DCOMP] = true;
                    }
                    ResetControls();
                }
                else
                {
                    if (compIssueInfo.SupervisorUserId > 0)
                    {
                        compMessage = compMessage.Replace("'", string.Empty);
                        ShowPopupMessage(compMessage);
                    }
                    else
                    {
                        lblStatus.Text = compMessage;
                        lblStatus.ForeColor = Color.Red;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(GetCurrentMethod().Name, this.GetType().Name, ex.Message);
                lblStatus.Text = Localize("MSG_ERROR");
                lblStatus.ForeColor = Color.Red;
            }
            finally
            {
                if (isSuccess)
                {
                    ShowPopupMessage(compMessage);
                }
            }
        }

        private string GetCurrencySymbol(BucketInfo bucketInfo)
        {
            return bucketInfo?.CurrencySymbol ?? bucketInfo?.ConversionCurrencySymbol;
        }

        private bool IsValidCompItem()
        {
            bool isValidComp = true;
            bool isChargeLessComp = false;
            try
            {
                if (!IsValidBucketAndCompItem())
                {
                    lblStatus.Text = Localize("MSG_BUCKET_COMPITEM");
                    lblStatus.ForeColor = Color.Red;
                    return false;
                }

                if (!DateTime.TryParse(txtIssuedDate.Text, out DateTime issuedDateTime))
                {
                    lblStatus.Text = INVALID_ISSUE_DATE;
                    lblStatus.ForeColor = Color.Red;
                    isValidComp = false;
                }

                var propPlayManager = new PropertyPlayManager();
                StringBuilder loginProperties = (StringBuilder)Session[LOGIN_PROPERTIES];
                String currentDate = DateTime.Now.ToString(MM_DD_YYYY_FORMAT);

                DateTime compIssueDate = new DateTime(issuedDateTime.Year, issuedDateTime.Month, issuedDateTime.Day);

                DateTime MinDate, MaxDate;
                MinDate = Convert.ToDateTime(SQL_MIN_DATE);
                MaxDate = Convert.ToDateTime(SQL_MAX_DATE);

                decimal availableBucketBalance = 0, remainingBalance = 0;
                decimal.TryParse(hdnTotalCompValue.Value, out decimal totalCompValue);
                int.TryParse(ddlBucket.SelectedValue, out int bucketViewId);

                // for the chargeless comp item
                if (!txtTotalCompValue.Enabled)
                {
                    decimal.TryParse(hdnCompInternalValue.Value, out decimal internalValue);
                    int.TryParse(TxtCompCount.Text, out int compCount);
                    totalCompValue += (internalValue * compCount);
                    BucketInfo bucketInfo = PrimaryBucketDetail(bucketViewId);

                    // update totalCompValue with conversion rate
                    if (bucketInfo != null && !string.IsNullOrWhiteSpace(bucketInfo.ConversionCurrencySymbol))
                    {
                        totalCompValue = totalCompValue / (bucketInfo.ConversionRate ?? 1);
                    }
                    isChargeLessComp = true;
                }

                if (rdoCompEarning.Checked)
                {
                    availableBucketBalance = GetBucketViewBalance(bucketViewId);
                }
                else if (rdoDiscretionaryComp.Checked)
                {
                    var dcompBalance = BucketApiHandler.ApiAccess.GetDcompBalance(PlayerId, ddlProperty.SelectedValue, bucketViewId.ToString());
                    availableBucketBalance = dcompBalance == null || !dcompBalance.Any() ? 0 : (decimal)dcompBalance?.FirstOrDefault()?.Balance;
                }

                // getting  remaining bucket balance
                remainingBalance = (availableBucketBalance - totalCompValue);
                List<long> adGroupIds = this.GetADGroupsIds();
                // getting ADGroup Comp Limit Details
                _timeZoneWrapper = new TimeZoneWrapper();
                long.TryParse(ddlProperty.SelectedValue, out long propertyId);

                var currDefaultPropertyTime = ATI.Loyalty.Common.Business.Utilities.TimeZoneHelper.Instance.ConvertedPropertyDateTimeByPropertyId(DateTime.Now, propertyId);
                var gamingDate = _timeZoneWrapper.GetPropertyGamingDate(propertyId, DateTimeOffset.Now);
                var adgroupCompLimitDetails = (new OutletDAL()).GetPlayerCompLimits(PlayerId, adGroupIds, bucketViewId, gamingDate, SessionUserId);

                // LimitsPerUser
                decimal userRemainingLimit = adgroupCompLimitDetails != null && adgroupCompLimitDetails.Count > 0 ? adgroupCompLimitDetails.OrderByDescending(item => item.CompDollarUserLimit).First().CompDollarUserLimit : 0;

                // LimitsPerGuest
                decimal guestRemainingimit = adgroupCompLimitDetails != null && adgroupCompLimitDetails.Count > 0 ? adgroupCompLimitDetails.OrderByDescending(item => item.CompDollarGuestLimit).First().CompDollarGuestLimit : 0;

                // LimitsPerTransaction
                decimal transactionLimit = adgroupCompLimitDetails != null && adgroupCompLimitDetails.Count > 0 ? adgroupCompLimitDetails.OrderByDescending(item => item.CompDollarLimit).First().CompDollarLimit : 0;

                // MaxNegativeLimits
                decimal compNegativeLimit = adgroupCompLimitDetails != null && adgroupCompLimitDetails.Count > 0 ? adgroupCompLimitDetails.OrderByDescending(item => item.CompDollarNegativeLimit).First().CompDollarNegativeLimit : 0;

                // Getting bucket negative balance limit
                decimal bucketNegativeAmount = 0;
                var isNegativeBucketBalanceAllowed = IsNegativeBalanceAllowed(bucketViewId, ref bucketNegativeAmount);

                // getting minimum negative limit for issue comp
                decimal negativeLimit = Math.Min(compNegativeLimit, bucketNegativeAmount);

                #region // Checking Function Authorization

                if (_isEnabledFunctionAuthorization)
                {
                    if (_OverrideType.RequirePassword && string.IsNullOrEmpty(txtAuthPassword.Text.Trim()))
                    {
                        lblStatus.Text = Localize("MSG_ENTER_PASSWORD");
                        lblStatus.ForeColor = Color.Red;
                        isValidComp = false;
                    }
                    else if (_OverrideType.RequireReason && ddlAuthReason.SelectedValue.Equals(Zero))
                    {
                        lblStatus.Text = Localize("MSG_SELECT_REASON");
                        lblStatus.ForeColor = Color.Red;
                        isValidComp = false;
                    }
                    else if (_OverrideType.RequireComment && string.IsNullOrEmpty(txtAuthComment.Text.Trim()))
                    {
                        lblStatus.Text = Localize("MSG_COMMENT");
                        lblStatus.ForeColor = Color.Red;
                        isValidComp = false;
                    }
                    else
                    {
                        // if function authorization getting failed
                        if (!string.IsNullOrEmpty(txtAuthPassword.Text.Trim())
                            && !DoAuthorization())
                        {
                            isValidComp = false;
                        }
                    }

                    if (!isValidComp) return isValidComp;
                }

                #endregion
                int.TryParse(TxtCompCount.Text, out int count);
                if (issuedDateTime < MinDate || issuedDateTime > MaxDate)
                {
                    lblStatus.Text = INVALID_DATE_RANGE;
                    lblStatus.ForeColor = Color.Red;
                    isValidComp = false;
                }
                else if (!IsValidCompIssueDate(bucketViewId, compIssueDate))
                {
                    lblStatus.Text = INVALID_DATE_RANGE;
                    lblStatus.ForeColor = Color.Red;
                    isValidComp = false;
                }
                else if (rdoCompEarning.Checked && !groupPermission.COMPDATEMODIFYPRE && issuedDateTime.Date < currDefaultPropertyTime.Date)
                {
                    lblStatus.Text = ISSUE_COMP_PAST_DATE_ERROR;
                    lblStatus.ForeColor = Color.Red;
                    isValidComp = false;
                }
                else if (rdoCompEarning.Checked && !groupPermission.COMPDATEMODIFYPOST && issuedDateTime.Date > currDefaultPropertyTime.Date)
                {
                    lblStatus.Text = ISSUE_COMP_FUTURE_DATE_ERROR;
                    lblStatus.ForeColor = Color.Red;
                    isValidComp = false;
                }
                else if (rdoDiscretionaryComp.Checked && !groupPermission.DISCCOMPDATEMODIFYPRE && issuedDateTime.Date < currDefaultPropertyTime.Date)
                {
                    lblStatus.Text = ISSUE_DCOMP_PAST_DATE_ERROR;
                    lblStatus.ForeColor = Color.Red;
                    isValidComp = false;
                }
                else if (rdoDiscretionaryComp.Checked && !groupPermission.DISCCOMPDATEMODIFYPOST && issuedDateTime > currDefaultPropertyTime.Date)
                {
                    lblStatus.Text = ISSUE_DCOMP_FUTURE_DATE_ERROR;
                    lblStatus.ForeColor = Color.Red;
                    isValidComp = false;
                }
                else if (rdoCompEarning.Checked && !groupPermission.ISSUECOMP)
                {
                    lblStatus.Text = ISSUE_COMP_PERMISSION_DISABLED;
                    lblStatus.ForeColor = Color.Red;
                    isValidComp = false;
                }
                else if (isNegativeBucketBalanceAllowed && remainingBalance < (bucketNegativeAmount * -1) && !isChargeLessComp)
                {
                    lblStatus.Text = Localize("MSG_BUCKET_LIMIT_NEGATIVE");
                    lblStatus.ForeColor = Color.Red;
                    isValidComp = false;
                }
                else if (rdoCompEarning.Checked
                    && (!isNegativeBucketBalanceAllowed || !groupPermission.FNISSUEEARNEDCOMPNEG)
                    && (remainingBalance < 0) && !isChargeLessComp)
                {
                    lblStatus.Text = !groupPermission.FNISSUEEARNEDCOMPNEG ? ISSUE_COMP_NEGATIVE_MESSAGE : ALLOW_NEGATIVE_NOT_CHECKED;
                    lblStatus.ForeColor = Color.Red;
                    isValidComp = false;
                }
                else if (rdoDiscretionaryComp.Checked && !groupPermission.FNISSUEDISCRETIONARYCOMP)
                {
                    lblStatus.Text = ISSUE_DCOMP_PERMISSION_DISABLED;
                    lblStatus.ForeColor = Color.Red;
                    isValidComp = false;
                }
                else if (rdoDiscretionaryComp.Checked && !groupPermission.FNISSUEDISCOMPNEG
                    && (remainingBalance < 0) && !isChargeLessComp)
                {
                    lblStatus.Text = Localize("IssueDcompNegativeMessage"); ;
                    lblStatus.ForeColor = Color.Red;
                    isValidComp = false;
                }
                else if (rdoDiscretionaryComp.Checked && !isNegativeBucketBalanceAllowed && remainingBalance < 0 && !isChargeLessComp)
                {
                    lblStatus.Text = Localize("MSG_BUCKET_LIMIT_NEGATIVE");
                    lblStatus.ForeColor = Color.Red;
                    isValidComp = false;
                }
                else if ((rdoCompEarning.Checked && !propPlayManager.ValidatePropertyConfig(loginProperties.ToString(), PlayerId, groupPermission.ISSUECOMP.ToString())) ||
                        rdoDiscretionaryComp.Checked && !propPlayManager.ValidatePropertyConfig(loginProperties.ToString(), PlayerId, groupPermission.FNISSUEDISCOMPNEG.ToString()))
                {
                    lblStatus.Text = PLAYER_PROPERTY_RELATION_ERROR;
                    lblStatus.ForeColor = Color.Red;
                    isValidComp = false;
                }
                //Permission for chargeless comp
                else if (isChargeLessComp && !groupPermission.ISSUECASHLESSCOMP)
                {
                    lblStatus.Text = CHARGELESSCOMP_PERMISSION;
                    lblStatus.ForeColor = Color.Red;
                    isValidComp = false;
                }
                else if ((totalCompValue > userRemainingLimit)
                    || (totalCompValue > guestRemainingimit)
                    || (totalCompValue > transactionLimit)
                    || (txtTotalCompValue.Enabled && remainingBalance < (negativeLimit * -1)))
                {
                    // Secondary Authrization will be required.
                    // Call the generic Pop Up and pass some basic details.
                    OpenAuthenticationWindow(availableBucketBalance, totalCompValue, transactionLimit, userRemainingLimit, guestRemainingimit, negativeLimit, (!txtTotalCompValue.Enabled ? true : false));
                    isValidComp = false;
                }
                else
                {
                    isValidComp = true;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(GetCurrentMethod().Name, this.GetType().Name, ex.Message);
                lblStatus.Text = "Error while processing the request. Click logs for more details.";
                lblStatus.ForeColor = Color.Red;
                isValidComp = false;
            }
            return isValidComp;
        }

        /// <summary>
        /// //Secondary Authrization will be required. Call the generic Pop Up and pass some basic details.
        /// </summary>
        /// <param name="availableBucketBalance"></param>
        /// <param name="totalCompValue"></param>
        private void OpenAuthenticationWindow(decimal availableBucketBalance, decimal totalCompValue, decimal transactionLimit, decimal userRemainingLimit, decimal guestRemainingimit, decimal negativeLimit, bool isChargeless)
        {
            //Secondary Authrization will be required. Call the generic Pop Up and pass some basic details.
            string message = SECONDARY_AUTHORIZATION_MESSAGE;
            if (totalCompValue > 0 && (!isChargeless && (availableBucketBalance - totalCompValue) < 0))
            {
                string actualRemainingBalance = !string.IsNullOrWhiteSpace(lblActualBalanceRemaining.Text) ? lblActualBalanceRemaining.Text : txtBalanceRemaining.Text;
                message += string.Format(Localize($"MSG_NEGATIVEACCOUNT"), actualRemainingBalance);
            }
            PlayerFunction playerFunction = new PlayerFunction()
            {
                Authorized = false,
                FunctionValue1 = rdoCompEarning.Checked ? COMP_SECONDARY_AUTH : DCOMP_SECONDARY_AUTH,
                FunctionValue2 = DDLCompType.SelectedValue,
                FunctionValue3 = ddlCompItem.SelectedValue,
                FunctionValue4 = TxtCompCount.Text,
                FunctionValue5 = txtIssuedDate.Text,
                FunctionValue6 = totalCompValue.ToString(),
                FunctionValue7 = availableBucketBalance.ToString(),
                PlayerFunctionType = Entity.OverRideType.IssueComp,
                PlayerID = PlayerId.ToString(),
                IsChargelessComp = isChargeless
            };

            if (totalCompValue > transactionLimit)
            {
                playerFunction.PerTransactionLimitExhausted = true;
            }
            if (totalCompValue > userRemainingLimit)
            {
                playerFunction.PerUserLimitExhausted = true;
            }
            if (totalCompValue > guestRemainingimit)
            {
                playerFunction.PerGuestLimitExhausted = true;
            }
            if (!isChargeless && (availableBucketBalance - totalCompValue) < (negativeLimit * -1))
            {
                playerFunction.NegativeLimitExhausted = true;
            }

            playerFunction.CompIssueInfo = GetCompIssueInfoEntity();

            var js = $"parent.ShowSecondaryAuthorization({(int)Entity.OverRideType.IssueComp},true,true,true,true,true,true,true);";
            string loadMessage = $"parent.SecondaryAuthMessage('{message}');";
            Session[PLAYER_FUNCTION] = playerFunction;
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "Timer", js, true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "LoadMessage", loadMessage, true);
        }

        private CompIssueInfo GetCompIssueInfoEntity()
        {
            var compIssueInfo = new CompIssueInfo();
            try
            {
                // getting selected outlet
                Int64.TryParse(ddlOutlet.SelectedValue, out long outletId);
                bool isAutoSet = false;
                long? formId = 0;
                // checking auto settle enabled for selected outlet
                if (_outlets != null)
                {
                    var outlet = _outlets.FirstOrDefault(o => o.ID == outletId);
                    isAutoSet = (outlet != null) ? outlet.AutoSettle : false;
                    formId = outlet?.FormId ?? 0;
                }

                Int64.TryParse(ddlCompItem.SelectedValue, out long compItemId);
                int.TryParse(ddlBucket.SelectedValue, out int bucketViewId);
                int.TryParse(TxtCompCount.Text, out int compCount);
                DateTime.TryParse(txtIssuedDate.Text, out DateTime compIssueDto);
                DateTime compIssueDate;
                DateTimeOffset compIssuedOffset;
                TimeZoneWrapper timeZoneWrapper = new TimeZoneWrapper();
                string timeZone = string.Empty;
                if (new DateTime(compIssueDto.Year, compIssueDto.Month, compIssueDto.Day) == new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day))
                {
                    compIssueDate = new DateTime(compIssueDto.Year, compIssueDto.Month, compIssueDto.Day, DateTime.Now.Hour, DateTime.Now.Minute, DateTime.Now.Second);

                    //Get property timezone                 
                    timeZone = TimeZone.CurrentTimeZone.StandardName;
                    compIssuedOffset = timeZoneWrapper.GetPropertyTimeZoneDate(timeZone, compIssueDate);
                    compIssuedOffset = TimeZoneInfo.ConvertTime(compIssuedOffset, TimeZoneInfo.FindSystemTimeZoneById(timeZoneWrapper.GetTimeZoneInfo(Convert.ToInt64(ddlProperty.SelectedValue))));
                }
                else
                {
                    compIssueDate = new DateTime(compIssueDto.Year, compIssueDto.Month, compIssueDto.Day);

                    //Get property timezone
                    timeZone = timeZoneWrapper.GetTimeZoneInfo(Convert.ToInt64(ddlProperty.SelectedValue));
                    compIssuedOffset = timeZoneWrapper.GetPropertyTimeZoneDate(timeZone, compIssueDate);
                }
                decimal.TryParse(hdnTotalCompValue.Value, out decimal totalCompValue);
                compIssueInfo.CompItemId = compItemId;
                compIssueInfo.CompCount = compCount;
                compIssueInfo.CompIssueDTO = compIssuedOffset;
                compIssueInfo.CompValue = totalCompValue;
                compIssueInfo.BucketViewId = bucketViewId;
                compIssueInfo.UserId = SessionUserId;
                compIssueInfo.PlayerId = PlayerId;
                compIssueInfo.UserPropertyId = PropertyId;
                compIssueInfo.PropertyId = ddlProperty.SelectedValue;
                compIssueInfo.InterfaceId = InterfacesEnum.OasisLoyaltyWeb;
                compIssueInfo.ADGroupIDs = this.GetADGroupsIds();
                compIssueInfo.AutoSet = isAutoSet;
                compIssueInfo.UserIp = GetUserIP();
                compIssueInfo.OverrideTypeId = (Int64)Entity.OverRideType.IssueComp;
                compIssueInfo.OutletId = outletId;
                compIssueInfo.FormId = formId;

                if (_isEnabledFunctionAuthorization)
                {
                    compIssueInfo.ReasonId = Convert.ToInt64(ddlAuthReason.SelectedValue);
                    compIssueInfo.Comments = txtAuthComment.Text.Trim();
                    compIssueInfo.PasswordUsed = !string.IsNullOrEmpty(txtAuthPassword.Text.Trim()) ? true : false;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }

            return compIssueInfo;
        }

        private Tuple<bool, UC_X_OverrideType> IsFunctionalAuthorizationEnabled(int bucketViewId)
        {
            var isFunctionAuthEnabled = false;
            var overrideTypes = new UC_X_OverrideType();
            try
            {
                var issueCompValue = (Int64)Entity.OverRideType.IssueComp;
                var overridedal = new Rewards.DAL.OverrideDAL();
                overrideTypes = overridedal.GetUC_X_OverrideTypeList(issueCompValue).FirstOrDefault();

                if (overrideTypes != null && overrideTypes.ShowPassword
                     || overrideTypes.ShowReason
                     || overrideTypes.ShowComment)
                {
                    isFunctionAuthEnabled = true;
                }

                if (isFunctionAuthEnabled)
                {
                    isFunctionAuthEnabled = false;

                    Dictionary<int, bool> dictFunctionAuthEnabledBuckets = new Dictionary<int, bool>();
                    var bucketViewBuckets = _bucketViewCollection?.FirstOrDefault(b => b.Id.Equals(bucketViewId))?.BucketInfo;

                    if (bucketViewBuckets != null && _bucketInfoCollection != null)
                    {
                        bucketViewBuckets.ForEach(bb =>
                        {
                            var bucketSettings = _bucketInfoCollection?.FirstOrDefault(b => b.ID == bb.Id);
                            var isFuncEnabled = bucketSettings != null && bucketSettings.IsFunctionalAuthorization;
                            dictFunctionAuthEnabledBuckets.Add(bb.Id, isFuncEnabled);
                        });

                        if (dictFunctionAuthEnabledBuckets.ContainsValue(true))
                        {
                            isFunctionAuthEnabled = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }

            return new Tuple<bool, UC_X_OverrideType>(isFunctionAuthEnabled, overrideTypes);
        }

        private bool DoAuthorization()
        {
            if (string.IsNullOrEmpty(txtAuthPassword.Text.Trim())) return false;
            bool result = true;
            string lstrDeviceIP = base.Context.Request.UserHostAddress;

            //lblMessage.Text = "";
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
                    //SessionId = objUserSessionManager.LogUserSession(objUserSessionInfo);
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
                    result = GetActiveDirectoryUsers(objUserSessionInfo);
                }
            }
            catch (Exception ex)
            {
                result = false;
                ErrorLoggerDAL.ErrorLog(System.Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
            return result;
        }

        private bool GetActiveDirectoryUsers(UserSessionInfo objUserSessionInfo)
        {
            bool result = true;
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
                lstActiveDirGrpInfo = objLoginManager.getADUserGroup(objConfigDetails, objUserSessionInfo.Userid, txtAuthPassword.Text.Trim()); //GETTING ACTIVE DIRECTORY GROUP INFO
                #endregion

                if (lstActiveDirGrpInfo != null && lstActiveDirGrpInfo.Count > 0)
                {
                    for (int i = 0; i < lstActiveDirGrpInfo.Count; i++)
                    {
                        adsgroup += lstActiveDirGrpInfo[i].GroupName;
                        adsgroup += ",";
                    }

                    AccessControlManager objAccessControlManager = new AccessControlManager();
                    AdGroupSites = objAccessControlManager.getSitesforAdGroupAsCSV(string.Empty, adsgroup);
                    Session["ADGroupList"] = adsgroup;

                    //ViewState["password1"] = TxtAuthorisationPwd.Text.Trim();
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
                        else if ((lstActiveDirGrpInfo[0].PWDExpInDays == lstActiveDirGrpInfo[0].MaxPwdAge)
                            || (lstActiveDirGrpInfo[0].PWDExpInDays) > objConfigInfo.PwdExpNotifyPeriod)
                        {
                            _loginSuccess = true;
                        }
                        else if (((lstActiveDirGrpInfo[0].PWDExpInDays) >= 0)
                            && (lstActiveDirGrpInfo[0].PWDExpInDays) <= objConfigInfo.PwdExpNotifyPeriod)
                        {
                            ViewState["PasswordValidity1"] = "1";

                            objUserSessionInfo.UserGroups = adsgroup;
                            // _overridesessionid = objUserSessionManager.LogUserSession(objUserSessionInfo);
                            objUserSessionManager.LogUserSession(objUserSessionInfo);
                            LoginName = objUserSessionInfo.Userid;
                            //ViewState["password1"] = TxtAuthorisationPwd.Text.Trim();
                            //AdSessionId = Convert.ToString(_overridesessionid);
                        }
                        else
                        {
                            ViewState["PasswordValidity1"] = "2";

                            string Message = "Your password has expired. Do you wish to change?"; ScriptManager.RegisterStartupScript(Page, this.GetType(), "alert", string.Format("divpopup('{0}');", Message), true);
                        }
                    }
                    catch (Exception ex)
                    {
                        result = false;
                        ErrorLoggerDAL.ErrorLog("GetActiveDirectoryUsers", "IssueComp", ex.Message);
                    }
                    #endregion
                }
                else
                {
                    result = false;
                    lblStatus.Text = "Invalid Password";
                    lblStatus.ForeColor = Color.Red;
                    ViewState["password1"] = string.Empty;
                    ErrorLoggerDAL.ErrorLog("GetActiveDirectoryUsers", "IssueComp", "Invalid Password");
                }
            }
            catch (Exception ex)
            {
                result = false;
                lblStatus.Text = "Invalid Password";
                lblStatus.ForeColor = Color.Red;
                ErrorLoggerDAL.ErrorLog("btnSubmit_Click", "Override Invalid Password", ex.Message);
            }
            if (_loginSuccess)
            {
                SessionInfo objSessInfoNew = new SessionInfo();
                objSessInfoNew = (SessionInfo)Session["UserSessionData"];
                string entityName = string.Empty;

                SessionInfo objSessionInfoNew = new SessionInfo();
                objSessionInfoNew = (SessionInfo)Session["UserSessionData"];
                long _lnPropId = Convert.ToInt64(Session["DefaultProp"]);
            }
            else
            {
                result = false;
                lblStatus.Text = "Invalid Password";
                lblStatus.ForeColor = Color.Red;
                ViewState["password1"] = string.Empty;
            }

            return result;
        }

        // checking negative allowed for bucketview
        private bool IsNegativeBalanceAllowed(int bucketViewId, ref decimal maxNegativeAmount)
        {
            bool isNegativeAllowed = false;
            decimal bucketMaxNegativeBalance = 0;

            // getting all bucket limits
            if (_allBucketLimits == null)
            {
                _allBucketLimits = BucketApiHandler.ApiAccess.GetAllBucketLimits();
            }
            // <bucketviewId, consumptionorder>
            Dictionary<int, int> negativeAllowedBuckets = new Dictionary<int, int>();

            // <negativebalance, consumptionorder>
            Dictionary<int, decimal> bucketNegativeLimits = new Dictionary<int, decimal>();
            try
            {
                if (_bucketViewCollection != null && _bucketInfoCollection != null)
                {
                    var bucketViewInfos = _bucketViewCollection.FirstOrDefault(bv => bv.Id.Equals(bucketViewId))?.BucketInfo;
                    if (bucketViewInfos != null)
                    {
                        bucketViewInfos.ForEach(bi =>
                        {
                            var bucket = _bucketInfoCollection?.FirstOrDefault(b => b.ID.Equals(bi.Id));
                            isNegativeAllowed = bucket != null && bucket.IsNegativeBalanceAllowed;
                            if (isNegativeAllowed)
                            {
                                negativeAllowedBuckets.Add(bi.Id, bi.ConsumptionOrder);
                            }
                        });

                        if (negativeAllowedBuckets.Count > 0)
                        {
                            isNegativeAllowed = true;
                            negativeAllowedBuckets.ForEach(bucketId =>
                            {
                                var bucketLimit = _allBucketLimits?.SelectMany(w => w.BucketLimit?.Where(k => k.BucketId.Equals(bucketId.Key))?.Select(s => s))?.FirstOrDefault();
                                bucketMaxNegativeBalance = (bucketLimit != null) ? bucketLimit.MaxNegativeBalance : 0;
                                bucketNegativeLimits.Add(bucketId.Value, bucketMaxNegativeBalance);
                            });
                        }
                        maxNegativeAmount = bucketNegativeLimits.OrderByDescending(x => x.Key).FirstOrDefault().Value;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
            return isNegativeAllowed;
        }

        private bool IsValidCompIssueDate(int bucketViewId, DateTime compIssuedDate)
        {
            bool isValidIssueCompDate = false;
            try
            {
                var bucketStartDates = new List<DateTime>();
                var bucketEndDates = new List<DateTime>();

                long.TryParse(ddlProperty.SelectedValue, out long propertyId);
                var currDefaultPropertyTime = ATI.Loyalty.Common.Business.Utilities.TimeZoneHelper.Instance.ConvertedPropertyDateTimeByPropertyId(DateTime.Now, propertyId);
                compIssuedDate = Convert.ToDateTime($"{txtIssuedDate.Text} {currDefaultPropertyTime.ToString("hh:mm:ss tt")}");

                if (_bucketViewCollection != null && _bucketInfoCollection != null)
                {
                    var bucketViewInfos = _bucketViewCollection.FirstOrDefault(bv => bv.Id.Equals(bucketViewId))?.BucketInfo;
                    if (bucketViewInfos != null)
                    {
                        bucketViewInfos.ToList().ForEach(bi =>
                        {
                            var bucket = _bucketInfoCollection.FirstOrDefault(b => b.ID.Equals(bi.Id));

                            DateTime bucketStartDate = bucket.EarningBeginDateTime;
                            if (!bucketStartDates.Any(a => a.Equals(bucketStartDate)))
                            {
                                bucketStartDates.Add(bucketStartDate);
                            }

                            DateTime bucketEndDate = bucket.RedeemEndDateTime != null ? bucket.RedeemEndDateTime.Value : new DateTime();
                            if (!bucketEndDates.Any(a => a.Equals(bucketEndDate)))
                            {
                                bucketEndDates.Add(bucketEndDate);
                            }
                        });
                    }
                }
                var maxRedeemDate = bucketEndDates.Max(x => x);
                bool isValidStartDate = (bucketStartDates != null && bucketStartDates.Any(sd => compIssuedDate >= sd)) ? true : false;
                bool isValidEndDate = (bucketEndDates.Any(brd => brd.Equals(DateTime.MinValue)) || (compIssuedDate <= maxRedeemDate)) ? true : false;

                isValidIssueCompDate = (isValidStartDate && isValidEndDate) ? true : false;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("IsValidCompIssueDate", this.GetType().Name, ex.Message);
            }
            return isValidIssueCompDate;
        }

        private long GetCompItemOutletProperty(long compItemId)
        {
            List<CompItemInfo> compItems = GetCompItemList();
            List<CompItemInfo> compItem = null;
            long propertyId = Convert.ToInt64(Session[Default_Prop]);
            long outletId = 0;

            if (compItems != null && compItems.Count > 0)
            {
                compItem = compItems.Where(p => p.CompItemID == compItemId).ToList<CompItemInfo>();
                if (compItem != null && compItem.Count > 0)
                {
                    outletId = compItem[0].OutletID;
                    List<Entity.UC_X_Outlet> outlet = CompDAL.GetOutlet(outletId);
                    propertyId = outlet != null && outlet.Count > 0 ? outlet[0].PropertyID : propertyId;
                }
            }

            return propertyId;
        }

        private void CalculateBalance(bool isApplyCoversion = false)
        {
            try
            {
                Int64.TryParse(ddlCompItem.SelectedValue, out long compItemId);
                var selectedCompItem = _compItems?.FirstOrDefault(comp => comp.ID.Equals(compItemId));

                int.TryParse(ddlBucket.SelectedValue, out int bucketViewId);

                decimal bucketViewBalance = 0;
                decimal compAmount = 0;
                decimal compRemainingAmount = 0;
                bool isCompCountValid = false;

                int.TryParse(TxtCompCount.Text, out int compCount);
                isCompCountValid = (compCount > 0) ? true : false;

                if (txtTotalCompValue.Enabled
                    && hdnTotalCompValue.Value.Equals("0"))
                {
                    // selected comp item amount
                    if (selectedCompItem?.CustomerValue > 0)
                    {
                        compAmount = (compCount > 0) ? (compCount * selectedCompItem.CustomerValue) : 0;
                    }
                }
                else
                {
                    compAmount = Convert.ToDecimal(hdnTotalCompValue.Value);
                }

                if (rdoCompEarning.Checked)
                {
                    bucketViewBalance = GetBucketViewBalance(bucketViewId);
                }
                else if (rdoDiscretionaryComp.Checked)
                {
                    var dcompBalance = BucketApiHandler.ApiAccess.GetDcompBalance(PlayerId, ddlProperty.SelectedValue, bucketViewId.ToString());
                    bucketViewBalance = dcompBalance == null || !dcompBalance.Any() ? 0 : (decimal)dcompBalance?.FirstOrDefault()?.Balance;
                }
                BucketInfo bucketInfo = PrimaryBucketDetail(bucketViewId);
                // update compAmount with conversion rate
                if (!btnIssueComp.Enabled || isApplyCoversion)
                {
                    if (bucketInfo != null && !string.IsNullOrWhiteSpace(bucketInfo.ConversionCurrencySymbol))
                    {
                        lblActualTotalCompValue.Text = GetFormatedBalance(bucketInfo.ConversionCurrencySymbol, compAmount, bucketInfo.DataPrecision);
                        compAmount = compAmount / (bucketInfo.ConversionRate ?? 1);
                        lblActualTotalCompValue.Visible = true;
                    }
                    else
                    {
                        lblActualTotalCompValue.Text = string.Empty;
                        lblActualTotalCompValue.Visible = false;
                    }
                }

                // calculating comp remaining balance amount
                compRemainingAmount = bucketViewBalance - compAmount;

                // setting total comp value
                txtTotalCompValue.Text = GetFormattedCurrency(compAmount, bucketViewId);
                hdnTotalCompValue.Value = compAmount.ToString();

                decimal compRemainAmount = (!isCompCountValid && (compRemainingAmount <= 0)) ? 0 : compRemainingAmount;

                txtBalanceRemaining.Text = GetFormattedCurrency(compRemainAmount, bucketViewId);
                txtBalanceRemaining.ForeColor = lblActualBalanceRemaining.ForeColor = (compRemainAmount < 0) ? Color.Red : Color.Black;

                txtBalanceAvailability.Text = GetFormattedCurrency(bucketViewBalance, bucketViewId);
                txtBalanceAvailability.ForeColor = lblActualBalanceAvailability.ForeColor = (bucketViewBalance < 0) ? Color.Red : Color.Black;
                if (bucketInfo != null && !string.IsNullOrWhiteSpace(bucketInfo.ConversionCurrencySymbol))
                {
                    lblActualBalanceRemaining.Text = GetFormatedBalance(bucketInfo.ConversionCurrencySymbol, compRemainAmount * (bucketInfo.ConversionRate ?? 1), bucketInfo.DataPrecision);
                    lblActualBalanceAvailability.Text = GetFormatedBalance(bucketInfo.ConversionCurrencySymbol, bucketViewBalance * (bucketInfo.ConversionRate ?? 1), bucketInfo.DataPrecision);
                    lblActualBalanceRemaining.Visible = lblActualBalanceAvailability.Visible = true;
                }
                else
                {
                    lblActualBalanceRemaining.Text = lblActualBalanceAvailability.Text = string.Empty;
                    lblActualBalanceRemaining.Visible = lblActualBalanceAvailability.Visible = false;
                }

                hdnCompAvailability.Value = bucketViewBalance.ToString();

                btnIssueComp.Enabled = (ddlCompItem.SelectedValue != "0" && isCompCountValid) ? true : false;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private BucketInfo PrimaryBucketDetail(int bucketViewId)
        {
            // Getting all active bucket view if collection is null
            if (_bucketViewCollection == null)
            {
                _bucketViewCollection = BucketApiHandler.ApiAccess.GetAllBucketViews()?.Where(bv =>
                    bv.IsActive && (!bv.PrimaryBucketViewId.HasValue || bv.PrimaryBucketViewId == 0)).ToList();
            }
            // get all buckets if collection is null
            if (_bucketInfoCollection == null)
            {
                _bucketInfoCollection = BucketApiHandler.ApiAccess.GetAllExtendedBuckets();
            }
            var primaryBucketId = (from bucketView in _bucketViewCollection
                                   where bucketView.Id.Equals(bucketViewId)
                                   from bucket in bucketView.BucketInfo
                                   where bucket.IsPrimaryBucket
                                   select bucket.Id)?.FirstOrDefault();

            var bucketInfo = _bucketInfoCollection.FirstOrDefault(bucket => bucket.ID.Equals(primaryBucketId));
            return bucketInfo;
        }

        private List<CompItemInfo> GetCompItemList()
        {
            return CompDAL.GetCompItemsByOutletType(Convert.ToInt64(DDLCompType.SelectedValue), objSessionInfo.ADGroups);
        }

        private string GetAsFormattedCurrency(decimal Value)
        {
            return Math.Round(Value, 2).ToString("C2");
        }

        private string GetFormattedCurrency(decimal amount, int bucketViewId)
        {
            var precisionValue = 0;
            var currencySymbol = string.Empty;
            try
            {
                // getting primary bucket of bucketview
                var primaryBucketInfo = _bucketViewCollection.FirstOrDefault(b => b.Id == bucketViewId)
                   ?.BucketInfo?.FirstOrDefault(buck => buck.IsPrimaryBucket);
                var pbucketId = (primaryBucketInfo != null) ? primaryBucketInfo.Id : 0;

                // setting currency and precision baseed on selected bucket
                var bucket = _bucketInfoCollection?.FirstOrDefault(b => b.ID == pbucketId);

                // getting DataPrecision of bucket
                precisionValue = bucket != null ? bucket.DataPrecision : 0;
                _precision = precisionValue;

                if (bucket != null && _currencyCollection != null && _currencyCollection.Any(c => c.CurrencyID == bucket.CurrencyID))
                {
                    // getting currency symbol
                    currencySymbol = _currencyCollection.FirstOrDefault(c => c.CurrencyID.Equals(bucket.CurrencyID))?.Symbol;
                    _currencySymbol = currencySymbol;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }

            return GetFormatedBalance(currencySymbol, amount, precisionValue);
        }


        private string GetFormatedBalance(string symbol, decimal balance, int precision)
        {
            decimal value = Convert.ToDecimal(balance);
            string decimalFormat = $"F{precision}";
            decimal step = (decimal)Math.Pow(10, Convert.ToDouble(precision));
            value = (Math.Truncate(step * value)) / step;
            var formattedAmount = string.Format("{0}{1}", symbol?.ToString() ?? string.Empty, value.ToString(decimalFormat));
            return formattedAmount;
        }

        /// <summary>
        /// Prints the comp.
        /// </summary>
        /// <param name="compDetailID">The comp detail identifier.</param>
        /// <param name="strUserName">Name of the string user.</param>
        /// <param name="strAutheriser">The string autheriser.</param>
        /// <param name="StrMsg">The string MSG.</param>
        public void PrintComp(long transactionId, string strUserName, string strAutheriser, string StrMsg, long formId, bool isDcomp, int compCount, long outletId, string currSymbol, string compValue)
        {
            Encoding enc = Encoding.GetEncoding("UTF-8");
            byte[] utf8Byte = enc.GetBytes(currSymbol);
            currSymbol = enc.GetString(utf8Byte);

            string universalPlayerID = Session[Str_UniversalPlayerID].ToString();
            string prntTemplate = universalPlayerID + "$" + transactionId + "$" + strUserName + "$" + strAutheriser + "$" + formId + "$" + isDcomp + "$" + compCount + "$" + outletId + "$" + currSymbol + "$" + compValue;
            string script = $"parent.printCompSlip(' {prntTemplate} ');";
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "PrintComp", script, true);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "PRINT", "printPartOfPage('divPrint','" + StrMsg + "');", true);
        }

        /// <summary>
        /// Gets the user ip.
        /// </summary>
        /// <returns></returns>
        private string GetUserIP()
        {
            string ipList = Request.ServerVariables[SERVER_VARIABLE];

            if (!string.IsNullOrEmpty(ipList))
            {
                return ipList.Split(',')[0];
            }
            return Request.ServerVariables[REMOTE_ADDRESS];
        }

        /// <summary>
        /// Binds the property.
        /// </summary>
        private void BindProperty()
        {
            try
            {
                var adgroupProperties = Session[Assigned_Properties];
                var objPropertyManager = new ConfigurationPropertyManager();
                var dsProperties = objPropertyManager.getConfigurationProperty(Convert.ToString(adgroupProperties), false);

                if (dsProperties != null && dsProperties.Tables.Count > 0)
                {
                    var propertyList = dsProperties.Tables[0].AsEnumerable().ToList();
                    if (rdoDiscretionaryComp.Checked)
                    {
                        propertyList = propertyList.Where(r => r.Field<bool>(DISCCOMP) == true).ToList();
                    }

                    ddlProperty.Items.Clear();
                    if (propertyList != null && propertyList.Count > 0)
                    {
                        long propertyID = 0;
                        if (Session[Default_Prop] != null)
                        {
                            propertyID = Convert.ToInt64(Session[Default_Prop]);
                        }
                        ddlProperty.DataSource = propertyList.CopyToDataTable();
                        ddlProperty.DataTextField = PROPERTY_NAME;
                        ddlProperty.DataValueField = PROPERTY_ID;

                        if (propertyID != 0)
                        {
                            var property = propertyList.Where(r => r.Field<long>(PROPERTY_ID) == propertyID).ToList();
                            if (property != null && property.Count > 0)
                            {
                                ddlProperty.SelectedValue = Convert.ToString(propertyID);
                            }
                            ddlProperty.Enabled = propertyList.Count > 1;
                        }
                        ddlProperty.DataBind();
                        ddlProperty_SelectedIndexChanged(null, null);
                    }
                    else
                    {
                        ddlProperty.Items.Insert(0, new ListItem() { Text = "--Select--", Value = "0" });
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        /// <summary>
        /// Bind the outlet
        /// </summary>
        private void BindOutlet()
        {
            try
            {
                var outletTypeId = Convert.ToInt64(DDLCompType.SelectedValue);
                var propertyId = Convert.ToInt64(ddlProperty.SelectedValue);
                var lstOutlets = new List<Outlet>();

                // getting all outlet based on outlet type and property             
                _outlets = GetOutletsByFilter(outletTypeId, new List<long?>() { Convert.ToInt64(ddlProperty.SelectedValue) }, (char?)OutletStatusEnum.Active);

                // getting comp limits
                if (_compLimits == null)
                {
                    // getting complimit by adgroupId
                    _compLimits = ApiHelper.RestApiAccess.GetCompLimits(ADUserGroupId)?.CompLimitsList;
                }

                // getting authorized outlets
                var authorizedOutlets = new Dictionary<long, string>();
                if (_compLimits != null)
                {
                    var authOutlets = (from comp in _compLimits
                                       where comp.AuthorizedOutlets != null && comp.AuthorizedOutlets.Count > 0
                                       from aOutlet in comp.AuthorizedOutlets
                                       select aOutlet).ToList();

                    authOutlets?.ForEach(o =>
                    {
                        if (!authorizedOutlets.ContainsKey(o.OutletID))
                        {
                            authorizedOutlets.Add(o.OutletID, o.OutletName);
                        }
                    });
                }

                if (_outlets != null)
                {
                    // Getting outlet based on outlet type and property
                    var outlets = _outlets.Where(o => o.OutletTypeId.Equals(outletTypeId) && o.PropertyID.Equals(propertyId)).ToList();
                    lstOutlets = outlets?.Where(o => authorizedOutlets.ContainsKey(o.ID))?.OrderBy(o => o.Name).ToList();
                }

                ddlOutlet.DataSource = lstOutlets;
                ddlOutlet.DataTextField = "Name";
                ddlOutlet.DataValueField = "ID";
                ddlOutlet.DataBind();
                if (lstOutlets != null && lstOutlets.Any())
                {
                    ddlOutlet.SelectedValue = lstOutlets.FirstOrDefault().ID.ToString();
                    ddlOutlet_SelectedIndexChanged(null, null);
                }
                else
                {
                    ddlOutlet.Items.Insert(0, new ListItem() { Text = "--Select--", Value = "0" });
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        /// <summary>
        /// Bind the comp items
        /// </summary>
        private void BindCompItem(bool isAutoComplete = false)
        {
            try
            {
                var outletId = Convert.ToInt64(ddlOutlet.SelectedValue);
                var bucketViewId = 0;
                if (!isAutoComplete)
                {
                    bucketViewId = Convert.ToInt32(ddlBucket.SelectedValue);
                }
                var lstCompItems = new List<CompItem>();

                if (_compItems == null)
                {
                    _compItems = ApiHelper.RestApiAccess.GetCompItems()?.Where(c => c.Active).ToList();
                }

                if (_compItems != null)
                {
                    // Getting comp items based on outlet
                    if (outletId != 0)
                    {
                        lstCompItems = _compItems.Where(c => c.OutletID.Equals(outletId)).ToList();
                    }

                    // filtering comp items based on selected bucket
                    if (bucketViewId > 0)
                    {
                        lstCompItems = lstCompItems.Where(comp => comp.BucketViews != null && comp.BucketViews.Any(b => b.BucketViewID.Equals(bucketViewId))).ToList();
                    }
                }

                if (lstCompItems != null)
                {
                    lstCompItems = lstCompItems.OrderBy(comp => comp.Name).ToList();
                }

                ddlCompItem.Items.Clear();
                ddlCompItem.DataSource = lstCompItems;
                ddlCompItem.DataTextField = "Name";
                ddlCompItem.DataValueField = "ID";
                ddlCompItem.DataBind();
                if (lstCompItems != null && lstCompItems.Any())
                {
                    ddlCompItem.SelectedValue = lstCompItems.FirstOrDefault().ID.ToString();
                    ddlCompItem_SelectedIndexChanged(null, null);
                }
                else
                {
                    ddlCompItem.Items.Insert(0, new ListItem() { Value = "0", Text = "--Select--" });
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        /// <summary>
        /// Bind the buckets
        /// </summary>
        private void BindBucket()
        {
            try
            {
                var lstBucketViews = new List<BucketView>();
                bool isAutoSettle = false;

                Int64.TryParse(ddlOutlet.SelectedValue, out long selectedOutletId);

                if (_outlets != null)
                {
                    isAutoSettle = _outlets.FirstOrDefault(o => o.ID.Equals(selectedOutletId)).AutoSettle;
                }

                Int64.TryParse(ddlCompItem.SelectedValue, out long compItemId);

                // getting all comp limits based on selected outlet
                Dictionary<int, long> dictAuthorizedOutletsAndBuckets = new Dictionary<int, long>();
                var compLimits = _compLimits?.Where(comp => comp.AuthorizedOutlets.Any(aOut => aOut.OutletID.Equals(selectedOutletId))).ToList();

                if (compLimits != null)
                {
                    compLimits.ForEach(comp =>
                    {
                        dictAuthorizedOutletsAndBuckets.Add(comp.BucketViewID, selectedOutletId);
                    });
                }

                if (compItemId > 0)
                {
                    #region // Getting buckets based on selected compitem

                    var selectedCompItem = _compItems?.FirstOrDefault(com => com.ID.Equals(compItemId));

                    if (selectedCompItem != null && selectedCompItem.CustomerValue.Equals(0))
                    {
                        txtTotalCompValue.Enabled = false;
                        hdnCompInternalValue.Value = selectedCompItem.InternalValue.ToString();
                    }

                    if (selectedCompItem != null
                        && selectedCompItem.BucketViews != null)
                    {
                        selectedCompItem.BucketViews.ToList().ForEach(buc =>
                        {
                            if (dictAuthorizedOutletsAndBuckets.ContainsKey(buc.BucketViewID))
                            {
                                lstBucketViews.Add(new BucketView()
                                {
                                    ID = buc.BucketViewID,
                                    Name = _bucketViewCollection.FirstOrDefault(bv => bv.Id.Equals(buc.BucketViewID))?.DisplayName
                                });
                            }
                        });
                    }

                    #endregion
                }
                else if (compItemId == 0 && selectedOutletId > 0)
                {
                    #region // getting all comp limits based on selected outlet

                    // getting all authorized bucketViews
                    if (dictAuthorizedOutletsAndBuckets != null)
                    {
                        foreach (var bucket in dictAuthorizedOutletsAndBuckets)
                        {
                            if (_bucketViewCollection != null
                            && _bucketViewCollection.Any(b => b.Id.Equals(bucket.Key)))
                            {
                                lstBucketViews.Add(new BucketView()
                                {
                                    ID = bucket.Key,
                                    Name = _bucketViewCollection.FirstOrDefault(bv => bv.Id.Equals(bucket.Key)).DisplayName
                                });
                            }
                        }
                    }

                    #endregion
                }

                // checking bucket status
                if (lstBucketViews.Any())
                {
                    var bucketViews = new List<BucketViewInfo>();
                    lstBucketViews.ForEach(bkt =>
                    {
                        var bucketv = _bucketViewCollection.FirstOrDefault(b => bkt.ID == b.Id && b.IsActive);
                        if (bucketv != null)
                        {
                            bucketViews.Add(bucketv);
                        }
                    });

                    var validBucketViews = ValidateBucketViews(bucketViews, isAutoSettle);

                    lstBucketViews = new List<BucketView>();
                    if (validBucketViews != null)
                    {
                        validBucketViews.ForEach(vb =>
                        {
                            lstBucketViews.Add(new BucketView()
                            {
                                ID = vb.Id,
                                Name = vb.DisplayName
                            });
                        });
                    }
                }

                // checking bucketview permission here
                lstBucketViews = CheckBucketViewPermission(lstBucketViews, ADUserGroupId);

                lstBucketViews = lstBucketViews?.OrderBy(b => b.Name).ToList();
                ddlBucket.Items.Clear();
                ddlBucket.DataSource = lstBucketViews;
                ddlBucket.DataTextField = "Name";
                ddlBucket.DataValueField = "Id";
                ddlBucket.DataBind();
                if (lstBucketViews != null && lstBucketViews.Any())
                {
                    ddlBucket.SelectedValue = lstBucketViews.FirstOrDefault().ID.ToString();
                    ddlBucket_SelectedIndexChanged(null, null);
                }
                else
                {
                    ddlBucket.Items.Insert(0, new ListItem() { Value = "0", Text = "--Select--" });
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private List<BucketView> CheckBucketViewPermission(List<BucketView> bucketViews, long AdGroupValue)
        {
            var permissionEnabledBucketVeiws = new List<BucketView>();
            try
            {
                var defaultBucketVies = BucketApiHandler.ApiAccess.GetAllBucketViews()
                    ?.Where(b => b.IsDefaultBucketView).ToList();

                // <defaultbucketviewId, bucketId>
                Dictionary<int, int> dictDefaultBucketViewBuckets = new Dictionary<int, int>();

                // <bucketId, permissionEnabled>
                Dictionary<int, bool> dictpermissionEnabledBuckets = new Dictionary<int, bool>();

                if (defaultBucketVies != null)
                {
                    dictDefaultBucketViewBuckets = defaultBucketVies.Where(bv => bv.IsDefaultBucketView)
                        .ToDictionary(x => x.Id, x => x.BucketInfo.First().Id);
                }

                var bucketViewAdGroups = _bucketPermissionDal.GetAllBucketViewAdGroup(new List<long> { AdGroupValue });
                if (bucketViewAdGroups != null && dictDefaultBucketViewBuckets != null)
                {
                    bucketViewAdGroups.ForEach(p =>
                    {
                        if (p.IsActive && dictDefaultBucketViewBuckets.Any(x => x.Key.Equals(p.BucketViewId)))
                        {
                            var bucketId = dictDefaultBucketViewBuckets.FirstOrDefault(x => x.Key.Equals(p.BucketViewId)).Value;

                            if (!dictpermissionEnabledBuckets.ContainsKey(bucketId))
                            {
                                dictpermissionEnabledBuckets.Add(bucketId, true);
                            }
                        }
                    });
                }

                if (dictpermissionEnabledBuckets != null && _bucketViewCollection != null)
                {
                    bucketViews.ForEach(b =>
                    {
                        var bucketView = _bucketViewCollection.FirstOrDefault(bv => bv.Id == b.ID);
                        if (bucketView != null && bucketView.BucketInfo != null
                            && bucketView.BucketInfo.All(bi => dictpermissionEnabledBuckets.ContainsKey(bi.Id)))
                        {
                            permissionEnabledBucketVeiws.Add(b);
                        }
                    });
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("CheckBucketViewPermission", this.GetType().Name, ex.Message);
            }
            return permissionEnabledBucketVeiws;
        }

        /// <summary>
        /// Get bucketview balance
        /// </summary>
        /// <returns></returns>
        private decimal GetBucketViewBalance(int bucketViewId)
        {
            decimal totalBalance = 0;
            try
            {
                long propertyId = 0;
                long.TryParse(Session["DefaultProp"].ToString(), out propertyId);
                // getting bucket balances
                if (_bucketBalanceInfos == null)
                {
                    _bucketBalanceInfos = BucketApiHandler.ApiAccess.GetAllBucketBalanceInfo(PlayerId, false, propertyId);
                }

                if (_bucketViewCollection != null
                    && _bucketBalanceInfos != null)
                {
                    // getting all bucket of bucketview
                    var buckets = _bucketViewCollection.FirstOrDefault(b => b.Id.Equals(bucketViewId))?.BucketInfo;

                    if (buckets != null)
                    {
                        buckets.ToList().ForEach(buc =>
                        {
                            var bucketBalance = _bucketBalanceInfos.FirstOrDefault(bu => bu.BucketId.Equals(buc.Id));
                            if (bucketBalance != null)
                            {
                                totalBalance += bucketBalance.Balance;
                            }
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }

            return totalBalance;
        }

        private void ResetControls(bool isResetPricing = false)
        {
            lblStatus.Text = String.Empty;

            if (!isResetPricing)
            {
                ddlOutlet.Items.Clear();
                ddlOutlet.Items.Insert(0, new ListItem() { Value = "0", Text = "--Select--" });

                ddlBucket.Items.Clear();
                ddlBucket.Items.Insert(0, new ListItem() { Value = "0", Text = "--Select--" });

                ddlCompItem.Items.Clear();
                ddlCompItem.Items.Insert(0, new ListItem() { Value = "0", Text = "--Select--" });

                TxtCompCount.Text = Zero;
                txtTotalCompValue.Text = Zero;
                hdnCompInternalValue.Value = Zero;
                txtBalanceAvailability.Text = Zero;
                txtBalanceRemaining.Text = Zero;
                txtBalanceRemaining.ForeColor = Color.Black;
                hdnTotalCompValue.Value = Zero;
                btnIssueComp.Enabled = false;
            }
            else
            {
                TxtCompCount.Text = Zero;
                txtTotalCompValue.Text = Zero;
                hdnTotalCompValue.Value = Zero;
                txtBalanceAvailability.Text = Zero;
                txtBalanceRemaining.Text = Zero;
                txtBalanceAvailability.ForeColor = Color.Black;
                txtBalanceRemaining.ForeColor = Color.Black;
                btnIssueComp.Enabled = false;
            }
            lblActualBalanceRemaining.Visible = lblActualBalanceAvailability.Visible = lblActualTotalCompValue.Visible = false;
            lblActualBalanceRemaining.Text = lblActualBalanceAvailability.Text = lblActualTotalCompValue.Text = string.Empty;
            lblActualBalanceRemaining.ForeColor = lblActualBalanceAvailability.ForeColor = lblActualTotalCompValue.ForeColor = Color.Black;
        }

        /// <summary>
        /// Used to enable and disabled function auth control
        /// </summary>
        private void EnableFunctionAuthorizationControls()
        {
            try
            {
                if (int.TryParse(ddlBucket.SelectedValue, out int bucketViewId) && bucketViewId > 0)
                {
                    var results = IsFunctionalAuthorizationEnabled(bucketViewId);
                    _isEnabledFunctionAuthorization = results.Item1;

                    _OverrideType = results.Item2;

                    if (results.Item1)
                    {
                        dvAuthPassword.Visible = (_OverrideType.ShowPassword);
                        dvAuthReason.Visible = (_OverrideType.ShowReason);
                        dvAuthComment.Visible = (_OverrideType.ShowComment);

                        lblAuthReqPass.Visible = (_OverrideType.RequirePassword);
                        lblAuthReqReason.Visible = (_OverrideType.RequireReason);
                        lblAuthReqComment.Visible = (_OverrideType.RequireComment);

                        if (results.Item2.ShowReason)
                        {
                            ddlAuthReason.Items.Clear();
                            ddlAuthReason.DataSource = (new PlayerManager()).GetOverrideReasons((Int64)Entity.OverRideType.IssueComp);
                            ddlAuthReason.DataTextField = OVERRIDE_REASON;
                            ddlAuthReason.DataValueField = REASON_ID;
                            ddlAuthReason.SelectedValue = null;
                            ddlAuthReason.DataBind();
                            ddlAuthReason.Items.Insert(0, new ListItem(SELECT_REASON, Zero));
                            ddlAuthReason.SelectedValue = Zero;
                        }
                    }
                    else
                    {
                        dvAuthPassword.Visible = false; ;
                        dvAuthReason.Visible = false;
                        dvAuthComment.Visible = false;

                        lblAuthReqPass.Visible = false;
                        lblAuthReqReason.Visible = false;
                        lblAuthReqComment.Visible = false;
                        ddlAuthReason.Items.Clear();
                    }

                    UpdERTest.Update();
                }
                else
                {
                    dvAuthPassword.Visible = false; ;
                    dvAuthReason.Visible = false;
                    dvAuthComment.Visible = false;

                    lblAuthReqPass.Visible = false;
                    lblAuthReqReason.Visible = false;
                    lblAuthReqComment.Visible = false;
                    ddlAuthReason.Items.Clear();
                    UpdERTest.Update();
                }
            }

            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private bool IsValidBucketAndCompItem()
        {
            bool isValid = false;

            long.TryParse(ddlCompItem.SelectedValue, out long compItemId);
            int.TryParse(ddlBucket.SelectedValue, out int bucketViewId);
            var compItem = _compItems?.FirstOrDefault(c => c.ID.Equals(compItemId));

            if (compItem != null)
            {
                if (compItem.BucketViews.Any(cb => cb.BucketViewID.Equals(bucketViewId)))
                {
                    isValid = true;
                }
            }
            return isValid;
        }

        private int GetADGroupsId()
        {
            int adGroupId = 0;
            List<ActiveDirectoryGroupInfo> adGroupList = GetActiveDirectoryGroupInfos();
            if (adGroupList != null && adGroupList.Any())
            {
                string [] groupsName = objSessionInfo.ADGroups.TrimEnd(',').Split(',');
                foreach (string AdGroup in groupsName)
                {
                    var adGroup = adGroupList.Where(x => x.GroupName == AdGroup).FirstOrDefault();
                    if (adGroup != null)
                    {
                        adGroupId = Convert.ToInt32(adGroup.GroupId);
                        break;
                    }
                }

            }
            return adGroupId;
        }

        private List<long> GetADGroupsIds()
        {
            List<long> adGroupIds = new List<long>();
            List<ActiveDirectoryGroupInfo> adGroupList = GetActiveDirectoryGroupInfos();
            if (adGroupList != null && adGroupList.Any())
            {
                var groupsNames = objSessionInfo.ADGroups.TrimEnd(',').Split(',');
                adGroupIds.AddRange(adGroupList.Where(x => groupsNames.Any(y => y.ToLowerInvariant().Equals(x.GroupName.ToLowerInvariant()))).Select(z => z.GroupId).ToList<long>());
            }
            return adGroupIds;
        }

        private List<ActiveDirectoryGroupInfo> GetActiveDirectoryGroupInfos()
        {
            List<ActiveDirectoryGroupInfo> adGroupList = new List<ActiveDirectoryGroupInfo>();
            objSessionInfo = (SessionInfo)Session[USER_SESSION_DATA];
            AccessControlManager objaccesscontrolmanager = new AccessControlManager();
            if (objSessionInfo != null && !objSessionInfo.GlobalPrivilege && objSessionInfo.lstActiveDirGrpInfo != null)
            {
                adGroupList = objSessionInfo.lstActiveDirGrpInfo;
            }
            else
            {
                adGroupList.AddRange(objaccesscontrolmanager.GetActiveDirectoryGroupInfos());
            }

            return adGroupList;
        }

        private void ShowPopupMessage(string compMessage)
        {
            ScriptManager.RegisterStartupScript(base.Page, this.GetType(), "IssueComp", "DisplayStatus('" + Convert.ToString(StaticGlobalInfo.objConfigInfo.MSGEXPPERIOD) + "','" + compMessage + "');", true);
        }

        private List<BucketViewInfo> ValidateBucketViews(List<BucketViewInfo> bucketViewsList, bool isAutoSettle)
        {
            // Get all consolidatedbucketviews
            // Get all Defaultbucketviews who not part of any consolidated bucket view

            List<Ati.Buckets.Models.BO.BucketStore.BucketInfo> buckets = BucketApiHandler.ApiAccess.GetAllExtendedBuckets();

            List<BucketViewInfo> extendedBucketViewList = bucketViewsList;
            if (rdoDiscretionaryComp.Checked)
                extendedBucketViewList = BucketViewHelper.PointInTimeBucketViews(extendedBucketViewList);
            else
                extendedBucketViewList = BucketViewHelper.FilterOutPointInTimeBucketViews(extendedBucketViewList);
            Dictionary<int, List<int>> dictBucketViewBucketMapping = new Dictionary<int, List<int>>(); // bucketid, list<bucketViewid>
            Dictionary<int, bool> dictBucketStatus = new Dictionary<int, bool>(); // bucket and bucektstatus
            var currentPropertyDateTime = WebAppPageHelper.GetPropertyDateTime(Convert.ToInt64(Session["DefaultProp"]));

            buckets.ForEach(bkt =>
            {
                if (!dictBucketStatus.ContainsKey(bkt.ID))
                {
                    dictBucketStatus.Add(bkt.ID, IsBucketValid(bkt, currentPropertyDateTime, isAutoSettle));
                }
            });

            var bucketViewsWithActiveBuckets = extendedBucketViewList.Where(x => x.BucketInfo.Any(bkt => dictBucketStatus[bkt.Id])).ToList();
            var consolidatedBucketViews = bucketViewsWithActiveBuckets.Where(x => x.IsActive && x.IsConsolidatedBucketView).ToList();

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

            var defaultbucketviews = bucketViewsWithActiveBuckets.Where(x => x.IsActive && x.IsDefaultBucketView).ToList();

            defaultbucketviews = defaultbucketviews.Where(x => x.BucketInfo.Any(y => !dictBucketViewBucketMapping.ContainsKey(y.Id))).ToList();

            defaultbucketviews.AddRange(consolidatedBucketViews);
            return defaultbucketviews.OrderBy(x => x.DisplayName).ToList();
        }

        private bool IsBucketValid(BucketInfo bucketInfo, DateTime currentPropertyDateTime, bool isAutoSettle)
        {
            if (bucketInfo == null)
            {
                return false;
            }

            var bucketStatuses = isAutoSettle
                ? new[] { BucketStatus.Started }
                : new[] { BucketStatus.Active };
            (bool status, _) = GetMatchedBucketStatus(bucketInfo, bucketStatuses, currentPropertyDateTime, true);
            return status;
        }

        private int MaxAllowedComps()
        {
            int maxCompQty = 0;
            try
            {
                DataSet ds = ConfigDetailsDAL.GetConfigInfoByCode(MAX_COMP_QTY);
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    maxCompQty = Convert.ToInt16(ds.Tables[0].Rows[0]["ConfigValue1"].ToString());
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            return maxCompQty;
        }
        #endregion

        protected void btnSearchByCompItem_Click(object sender, EventArgs e)
        {
            gvCompSearchDetails.PageIndex = 0;
            if (string.IsNullOrEmpty(txtFilter.Text))
            {
                txtFilter.BorderColor = Color.Red;
                lblStatus.Text = Localize("INPUT_COMP_ITEM");
                lblStatus.ForeColor = Color.Red;
                return;
            }
            else
            {
                lblStatus.Text = string.Empty;
                txtFilter.BorderColor = Color.Gray;
            }
            if (BindGrid())
            {
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowEarningDetailsModal();", true);
                upEarningModal.Update();
            }
        }

        private bool BindGrid()
        {
            bool showGrid = true;
            List<CompItemSearch> validCompItems = new List<CompItemSearch>();
            CompManager compManager = new CompManager();
            List<CompItemSearch> lstCompItemSearch = compManager.GetCompItemDetails(txtFilter.Text.Trim(), Session[Assigned_Properties].ToString());

            if (lstCompItemSearch != null && lstCompItemSearch.Any())
            {
                string[] lstProperties = Session[Assigned_Properties].ToString().Split(',');
                List<long?> prop = new List<long?>();
                lstProperties.ForEach(x =>
                {
                    prop.Add(Convert.ToInt64(x));
                });

                _outlets = GetOutletsByFilter(null, prop, (char?)OutletStatusEnum.Active);

                var lstBucketViews = new List<BucketView>();
                foreach (var compItemSearch in lstCompItemSearch)
                {
                    Dictionary<int, long> dictAuthorizedOutletsAndBuckets = new Dictionary<int, long>();
                    if (_compLimits == null)
                    {
                        _compLimits = ApiHelper.RestApiAccess.GetCompLimits(ADUserGroupId)?.CompLimitsList;
                    }
                    var compLimits = _compLimits?.Where(comp => comp.AuthorizedOutlets.Any(aOut => aOut.OutletID.Equals(compItemSearch.OutletId))).ToList();

                    if (compLimits != null)
                    {
                        compLimits.ForEach(comp =>
                        {
                            dictAuthorizedOutletsAndBuckets.Add(comp.BucketViewID, compItemSearch.OutletId);
                        });
                    }

                    bool isAutoSettle = false;

                    if (!_outlets.Any(x => x.ID == compItemSearch.OutletId))
                    {
                        _outlets.Add(BucketApiHandler.ApiAccess.GetOutletByID(compItemSearch.OutletId));
                    }

                    isAutoSettle = _outlets.FirstOrDefault(o => o.ID.Equals(compItemSearch.OutletId)).AutoSettle;
                    int bucketViewId = compItemSearch.BucketViewId;
                    var bucketView = _bucketViewCollection.FirstOrDefault(b => b.Id == bucketViewId && b.IsActive);
                    if (bucketView != null && dictAuthorizedOutletsAndBuckets.ContainsKey(bucketViewId))
                    {
                        var validBucketViews = ValidateBucketViews(new List<BucketViewInfo> { bucketView }, isAutoSettle);

                        if (validBucketViews != null && validBucketViews.Any())
                        {
                            validBucketViews.ForEach(vb =>
                            {
                                lstBucketViews.Add(new BucketView()
                                {
                                    ID = vb.Id,
                                    Name = vb.DisplayName
                                });
                            });

                            lstBucketViews = CheckBucketViewPermission(lstBucketViews, ADUserGroupId);
                            if (lstBucketViews != null && lstBucketViews.Any())
                            {
                                validCompItems.Add(compItemSearch);
                            }
                        }
                    }
                }
                if (validCompItems != null && validCompItems.Count == 1)
                {
                    showGrid = false;
                    CompItemSearch compItemSearch = new CompItemSearch();
                    compItemSearch.OutletId = lstCompItemSearch[0].OutletId;
                    compItemSearch.PropertyId = lstCompItemSearch[0].PropertyId;
                    compItemSearch.BucketViewId = lstCompItemSearch[0].BucketViewId;
                    compItemSearch.CompItemId = lstCompItemSearch[0].CompItemId;
                    compItemSearch.CompTypeId = lstCompItemSearch[0].CompTypeId;
                    AutocompleteDropdowns(compItemSearch);
                }
                else
                {
                    gvCompSearchDetails.DataSource = validCompItems;
                    gvCompSearchDetails.DataBind();
                }
            }
            else
            {
                gvCompSearchDetails.DataSource = validCompItems;
                gvCompSearchDetails.DataBind();
            }
            return showGrid;
        }
        protected string CheckLength(object val)
        {
            if (val != null && !string.IsNullOrEmpty(val.ToString()))
            {
                if (val.ToString().Length > 8)
                {
                    return string.Format("{0}...", val.ToString().Substring(0, 8));
                }
                return val.ToString();
            }
            return "NA";
        }
        protected void gvCompSearchDetails_PageIndexChanged(object sender, EventArgs e)
        {
            BindGrid();
            upEarningModal.Update();
        }

        protected void gvCompSearchDetails_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvCompSearchDetails.PageIndex = e.NewPageIndex;
        }
        private void AutocompleteDropdowns(CompItemSearch compItemSearch)
        {
            try
            {
                DDLCompType.SelectedValue = compItemSearch.CompTypeId.ToString();
                DDLCompType_SelectedIndexChanged(null, null);
                ddlProperty.SelectedValue = compItemSearch.PropertyId.ToString();
                ddlProperty_SelectedIndexChanged(null, null);
                ddlOutlet.SelectedValue = compItemSearch.OutletId.ToString();
                ddlOutlet_SelectedIndexChanged(null, null);
                ddlCompItem.SelectedValue = compItemSearch.CompItemId.ToString();
                ddlCompItem_SelectedIndexChanged(null, null);
                ddlBucket.SelectedValue = compItemSearch.BucketViewId.ToString();
                ddlBucket_SelectedIndexChanged(null, null);
                txtFilter.Text = string.Empty;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        protected void lblCompName_Click(object sender, EventArgs e)
        {
            try
            {
                LinkButton linkButton = (LinkButton)sender;
                GridViewRow viewRow = (GridViewRow)linkButton.NamingContainer;
                CompItemSearch compItemSearch = new CompItemSearch();
                compItemSearch.OutletId = Convert.ToInt64((viewRow.FindControl("lblOutletID") as Label).ToolTip);
                compItemSearch.PropertyId = Convert.ToInt64((viewRow.FindControl("lblPropertyID") as Label).ToolTip);
                compItemSearch.BucketViewId = Convert.ToInt32((viewRow.FindControl("lblBucketID") as Label).ToolTip);
                compItemSearch.CompItemId = Convert.ToInt64((viewRow.FindControl("lblCompItemID") as Label).ToolTip);
                compItemSearch.CompTypeId = Convert.ToInt64((viewRow.FindControl("lblCompTypeID") as Label).ToolTip);
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "HideEarningDetailsModal();", true);
                AutocompleteDropdowns(compItemSearch);
                updIssueComp.Update();
                UpdERTest.Update();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private (bool, BucketStatus) GetMatchedBucketStatus(
            Ati.Buckets.Models.BO.BucketStore.BucketInfo bucketInfo, BucketStatus[] bucketStatusesEnumArray, DateTime currentDefaultPropertyDateTime, bool? isIssue = false, bool? isManageEarnedExchange = false)
        {
            BucketStatus bucketStatus;
            if (!bucketInfo.IsActive)
            {
                bucketStatus = BucketStatus.Inactive;
            }
            else if ((bucketInfo.EarningEndDateTime != null || bucketInfo.EarningEndDateTime != DateTime.MinValue)
                && (bucketInfo.RedeemEndDateTime != null || bucketInfo.RedeemEndDateTime != DateTime.MinValue)
                && bucketInfo.EarningEndDateTime < currentDefaultPropertyDateTime
                && bucketInfo.RedeemEndDateTime < currentDefaultPropertyDateTime)
            {
                bucketStatus = BucketStatus.Expired;
            }
            else if (bucketInfo.RedeemBeginDateTime > currentDefaultPropertyDateTime)
            {
                bucketStatus = BucketStatus.NotStarted;
            }
            else if (bucketInfo.EarningBeginDateTime <= currentDefaultPropertyDateTime)
            {
                bucketStatus = BucketStatus.Active;
            }
            else
            {
                bucketStatus = BucketStatus.NotStarted;
            }

            if (isManageEarnedExchange.Value)
            {
                if (bucketInfo.EarningEndDateTime < currentDefaultPropertyDateTime)
                {
                    bucketStatus = BucketStatus.Expired;
                }
            }

            if (bucketStatusesEnumArray == null || !bucketStatusesEnumArray.Any())
            {
                return (true, bucketStatus);
            }
            var bucketStatuses = bucketStatusesEnumArray.AsEnumerable<BucketStatus>();
            if (bucketStatuses.Contains(BucketStatus.Started))
            {
                if (bucketStatus == BucketStatus.Active
                         && bucketInfo.EarningBeginDateTime <= currentDefaultPropertyDateTime)
                {
                    if (isIssue == false || currentDefaultPropertyDateTime >= bucketInfo.RedeemBeginDateTime)
                    {
                        return (true, BucketStatus.Started);
                    }
                }
            }

            var isArrayContainBucketStatus = bucketStatuses.Contains(bucketStatus);
            return (isArrayContainBucketStatus, bucketStatus);
        }

        private List<Outlet> GetOutletsByFilter(long? outletTypeId, List<long?> propertyIds, char? status)
        {
            if (_outlets == null)
                _outlets = new List<Outlet>();

            var lstOutlets = BucketApiHandler.ApiAccess.GetOutletsByFilter(new Ati.Buckets.Models.Messages.Request.GetOutletByFiltersRequestMessage()
            {
                OutletTypeID = outletTypeId,
                PropertyIds = propertyIds,
                Status = status
            });

            lstOutlets.ForEach(x =>
            {
                if (!_outlets.Any(y => y.ID == x.ID))
                {
                    _outlets.Add(x);
                }
            });

            return _outlets;
        }
    }
}

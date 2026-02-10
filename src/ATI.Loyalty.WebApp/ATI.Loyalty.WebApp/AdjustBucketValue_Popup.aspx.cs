using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Ati.Buckets.Models.BO.BucketStore;
using Ati.Buckets.Models.BO.BucketView;
using Ati.Buckets.Models.Messages.Request.Transactions;
using BUSINESS.Enums;
using BUSINESS.Utility;
using ATI.Loyalty.Common.Authentication;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.Rewards.Data;
using ATI.Loyalty.Common.Business.Utilities.TimeZoneWrapper;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.BUSINESS;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.Utils;
using Infragistics.Web.UI.EditorControls;
using ATI.Loyalty.WebApp.Resources;

namespace ATI.Loyalty.WebApp
{
    /// <summary>
    /// Bucket Adjustment PopUp
    /// </summary>
    /// <seealso cref="System.Web.UI.Page" />
    public partial class AdjustBucketValue_Popup : BasePage
    {
        #region Private Constants

        private long _overridesessionid;

        /// <summary>
        /// The manager
        /// </summary>
        private ExpirationRulesBucketManager _manager;

        /// <summary>
        /// The user session data
        /// </summary>
        private const string USER_SESSION_DATA = "UserSessionData";

        /// <summary>
        /// The default property
        /// </summary>
        private const string DEFAULT_PROP = "DefaultProp";

        /// <summary>
        /// The player identifier
        /// </summary>
        private const string PLAYER_ID = "PlayerId";

        /// <summary>
        /// The pl flag
        /// </summary>
        private const string PL_FLAG = "PlFunFlag";

        /// <summary>
        /// The adjust bucket value
        /// </summary>
        private const string ADJUST_BUCKET_VALUE = "AdjustBucketValue";

        /// <summary>
        /// The player function
        /// </summary>
        private const string PLAYER_FUNCTION = "PlayerFunction";

        /// <summary>
        /// The ad group list
        /// </summary>
        private const string AD_GROUP_LIST = "ADGroupList";

        /// <summary>
        /// The authority
        /// </summary>
        private const string AUTHORITY = "Authority";

        /// <summary>
        /// The authorize player
        /// </summary>
        private const string AUTHORIZE_PLAYER = "AuthorizePlayer";

        /// <summary>
        /// The player dash
        /// </summary>
        private const string PLAYER_DASH = "PlayerDash";

        /// <summary>
        /// The earning flag
        /// </summary>
        private const string EARNING_FLAG = "EarningFlag";

        /// <summary>
        /// The default expiration
        /// </summary>
        private const string DEFAULT_EXPIRATION = "DefaultExpiration";

        /// <summary>
        /// The no expiration
        /// </summary>
        private const string NO_EXPIRATION = "NoExpiration";

        /// <summary>
        /// The is universal
        /// </summary>
        private const string IS_UNIVERSAL = "IsUniversal";

        /// <summary>
        /// The is default expiration
        /// </summary>
        private const string IS_DEFAULT_EXPIRATION = "IsDefaultExpiration";

        /// <summary>
        /// The is no expiration
        /// </summary>
        private const string IS_NO_EXPIRATION = "IsNoExpiration";

        /// <summary>
        /// The gaming end time
        /// </summary>
        private const string GAMING_END_TIME = "GamingEndTime";

        /// <summary>
        /// The date format
        /// </summary>
        private const string DATE_FORMAT = "MM/dd/yyyy";

        /// <summary>
        /// The display block
        /// </summary>
        private const string DISPLAY_BLOCK = "display:block";

        /// <summary>
        /// The display style
        /// </summary>
        private const string DISPLAY_STYLE = "display";

        /// <summary>
        /// The display block style
        /// </summary>
        private const string DISPLAY_BLOCK_STYLE = "block";

        /// <summary>
        /// The display none style
        /// </summary>
        private const string DISPLAY_NONE_STYLE = "none";

        /// <summary>
        /// The display status
        /// </summary>
        private const string DISPLAY_STATUS = "DisplayStatus(";

        /// <summary>
        /// The close bracket
        /// </summary>
        private const string CLOSE_BRACKET = ");";

        /// <summary>
        /// The class name
        /// </summary>
        private const string CLASS_NAME = "AdjustBucketValue_Popup";

        /// <summary>
        /// The assigned properties
        /// </summary>
        private const string ASSIGNED_PROPERTIES = "AssignedProperties";

        /// <summary>
        /// The property name
        /// </summary>
        private const string PROPERTY_NAME = "PropertyName";

        /// <summary>
        /// The property identifier
        /// </summary>
        private const string PROPERTY_ID = "PropertyID";

        /// <summary>
        /// The timer method
        /// </summary>
        private const string TIMER_METHOD = "doTimerDashTierPoint();";

        /// <summary>
        /// The page load method
        /// </summary>
        private const string PAGE_LOAD_METHOD = "doTimerDashTierPoint();";

        /// <summary>
        /// The logout method
        /// </summary>
        private const string LOGOUT_METHOD = "LogoutToMain();";

        /// <summary>
        /// The login properties
        /// </summary>
        private const string LOGIN_PROPERTIES = "LoginProperties";

        /// <summary>
        /// The comp point adjust
        /// </summary>
        private const string COMP_POINT_ADJUST = "CompPointAdjust";

        /// <summary>
        /// The un authorized player message
        /// </summary>
        private const string UN_AUTHORIZED_PLAYER_MESSAGE = "User Not Authorized Due to Player Property Relationship.";
        /// <summary>
        /// The access denied message
        /// </summary>
        private const string ACCESS_DENIED_MESSAGE = "User does not have permissions to use this function";
        /// <summary>
        /// The adjust bucket method
        /// </summary>
        private const string ADJUST_BUCKET_METHOD = "btnAdjust_Click";
        /// <summary>
        /// The hide progress method
        /// </summary>
        private const string HIDE_PROGRESS_METHOD = "dvProgressHide();";

        /// <summary>
        /// The adjustment value script
        /// </summary>
        private const string ADJUSTMENT_VALUE_SCRIPT = "CheckAdjustmentValue();";

        /// <summary>
        /// The isoverride
        /// </summary>
        private const string ISOVERRIDE = "IsOverride";
        /// <summary>
        /// The promo local controlled
        /// </summary>
        private const string PROMO_LOCAL_CONTROLLED = "Universal Promo cannot be adjusted for Promo Local Controlled property";
        /// The PBT promo method
        /// </summary>
        private const string PBT_PROMO_METHOD = "PBTPromoMethod";

        /// <summary>
        /// The local property
        /// </summary>
        private const string LOCAL_PROPERTY = "N";
        private const string UniverseLocalControlled = "L";

        private static List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> bucketViewInfo;

        #endregion Private Constants

        #region Variables

        /// <summary>
        /// The object group permission
        /// </summary>

        private GroupPermissionInfo objGroupPermission;

        /// <summary>
        /// The object session information
        /// </summary>
        private SessionInfo objSessionInfo = null;

        long playerID = 0;
        private AccessControlManager _accessControlManager = new AccessControlManager();
        private bool DAP = false;
        private ConfigADGroupManager _adGroupManager = new ConfigADGroupManager();


        #endregion Variables

        #region Properties

        private int SessionUserId
        {
            get
            {
                return Convert.ToInt32(Session["LoginUserId"]);
            }
        }

        private List<BucketInfo> BucketInfoCollection
        {
            get => (List<BucketInfo>)ViewState["BucketInfo"];
            set => ViewState["BucketInfo"] = value;
        }

        #endregion Properties

        #region Methods

        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {
            if (this.ValidatePageOnInitialization("ADJUSTBUCKETBALANCE", "ADJUST BUCKET VALUE", ref objSessionInfo, ref objGroupPermission, CommonPopup))
            {
                if (Session["GROUPPERMISSIONS"] != null)
                    objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                if (Session["UserSessionData"] != null)
                    objSessionInfo = (SessionInfo)Session["UserSessionData"];
                if (Session["PlayerId"] != null)
                {
                    playerID = Convert.ToInt64(Session["PlayerId"]);
                }
                if (Session[DEFAULT_PROP] != null)
                {
                }
                if (!IsPostBack)
                {
                    if (Session[USER_SESSION_DATA] == null)
                    {
                        ScriptManager.RegisterStartupScript(Page, this.GetType(), PLAYER_DASH, LOGOUT_METHOD, true);
                    }
                    else
                    {
                        GetAllBucketViews();
                        BindProperty();
                        BindReasonDropDown();
                        OverrideDAL overridedal = new OverrideDAL();
                        OverRideType overRideType = OverRideType.AdjustBucketBalance;
                        var one = overridedal.GetUC_X_OverrideTypeList(Convert.ToInt64(overRideType))[0];
                        ShowHideAuthorisePanel(one);
                        PlayerFunction func = Session[PLAYER_FUNCTION] as PlayerFunction;
                        if (func != null && func.Authorized && func.PlayerID == Session[PLAYER_ID] as string)
                        {
                            try
                            {
                                ddlBucketType.SelectedValue = func.FunctionValue2;
                                ddlBucketType_SelectionChanged(null, null);

                                txtBucketValue.Text = func.FunctionValue1;

                                ddlBucketSubType.SelectedValue = func.FunctionValue5;
                                ddlProperty.SelectedValue = func.FunctionValue3;
                                ddlProperty_SelectionChanged(null, null);

                                imgStopTier.Visible = true;
                                btnAdjust.Visible = false;
                                txtBucketValue.Enabled = false;

                                Dictionary<long, bool> dictMapping = new Dictionary<long, bool>();

                                if (Session["FreePlayDict"] != null)
                                {
                                    dictMapping = Session["FreePlayDict"] as Dictionary<long, bool>;
                                }
                                if (dictMapping.Any())
                                {
                                    var dict = dictMapping.Where(x => x.Key == Convert.ToInt64(ddlBucketType.SelectedValue)).FirstOrDefault();
                                    if (dict.Value)
                                    {
                                        isUniversalPromo.Value = "true";
                                        txtExpirationDate.Text = Session[DEFAULT_EXPIRATION].ToString();
                                        chkUniversal.Checked = hidLocalControlledProperty.Value.Equals(bool.TrueString, StringComparison.InvariantCultureIgnoreCase) ? false : Convert.ToBoolean(Session[IS_UNIVERSAL]);
                                        chkDefaultExpiration.Checked = Convert.ToBoolean(Session[IS_DEFAULT_EXPIRATION]);
                                        chkNoExpiration.Checked = Convert.ToBoolean(Session[IS_NO_EXPIRATION]);
                                        calExpirationDate.MinDate = DateTime.Now.Date;
                                    }
                                }

                                ScriptManager.RegisterStartupScript(Page, this.GetType(), PLAYER_DASH,
                                    TIMER_METHOD, true);
                            }
                            catch (Exception ex)
                            {
                                btnAdjust.Visible = true;
                                Session[PLAYER_FUNCTION] = null;
                                Session[DEFAULT_EXPIRATION] = null;
                                Session[IS_UNIVERSAL] = null;
                                Session[IS_DEFAULT_EXPIRATION] = null;
                                Session[GAMING_END_TIME] = null;
                                ErrorLoggerDAL.ErrorLog(PAGE_LOAD_METHOD, CLASS_NAME, ex.Message);
                            }
                        }
                        else
                        {
                            btnAdjust.Visible = true;
                            //// Validate whether the user is global or not
                            //// according to the global status, autherizing user to change Tier point
                            try
                            {
                                StringBuilder sbPropPlay = (StringBuilder)Session["LoginProperties"];
                                playerID = Convert.ToInt64(Session[PLAYER_ID]);
                                PropertyPlayManager ObjMgr = new PropertyPlayManager();
                                if (!objSessionInfo.GlobalPrivilege)
                                {
                                    if (!ObjMgr.ValidatePropertyConfig(sbPropPlay.ToString(), playerID, COMP_POINT_ADJUST))
                                    {
                                        lblStatus.Text = Localize("UN_AUTHORIZED_PLAYER_MESSAGE");
                                        Session[PLAYER_FUNCTION] = null;
                                        Session[DEFAULT_EXPIRATION] = null;
                                        Session[IS_UNIVERSAL] = null;
                                        Session[IS_DEFAULT_EXPIRATION] = null;
                                        Session[GAMING_END_TIME] = null;

                                        ScriptManager.RegisterStartupScript(Page, this.GetType(), PLAYER_DASH,
                                            DISPLAY_STATUS + Convert.ToString(StaticGlobalInfo.objConfigInfo.MSGEXPPERIOD) +
                                            CLOSE_BRACKET, true);
                                        return;
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                ErrorLoggerDAL.ErrorLog(PAGE_LOAD_METHOD, CLASS_NAME, ex.Message);
                            }
                        }
                    }
                    int bucketViewId = 0;
                    Int32.TryParse(ddlBucketType.SelectedValue, out bucketViewId);
                    if (bucketViewInfo != null && bucketViewId > 0)
                    {
                        var bucketViewInfoSelected = bucketViewInfo.Where(x => x.Id == bucketViewId).FirstOrDefault();
                        if (bucketViewInfoSelected != null)
                        {
                            bool isBucketSubTypeVisible = bucketViewInfoSelected.IsConsolidatedBucketView && bucketViewInfoSelected.IsActive;
                            dvBucket.Visible = isBucketSubTypeVisible;
                            ddlBucketSubType.Enabled = true;
                            if (isBucketSubTypeVisible)
                            {
                                if (bucketViewInfoSelected.BucketInfo != null)
                                {
                                    List<BucketViewBucketInfo> bucketViewBucketInfo = new List<BucketViewBucketInfo>();
                                    bucketViewBucketInfo.Insert(0, new BucketViewBucketInfo { Name = "--Select--", Id = 0 });
                                    bucketViewInfoSelected.BucketInfo.ToList().ForEach(b =>
                                    {
                                        var bucketInfo = BucketInfoCollection.FirstOrDefault(f => f.ID.Equals(b.Id));
                                        if (bucketInfo != null && IsBucketValid(bucketInfo, WebAppPageHelper.GetPropertyDateTime(Convert.ToInt64(Session["DefaultProp"])), true))
                                        {
                                            #region Get Default BucketView Display Name
                                            List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> extendedBucketViewList = BucketApiHandler.ApiAccess.GetAllBucketViews();
                                            extendedBucketViewList = extendedBucketViewList.Where(y => y.IsDefaultBucketView).ToList();
                                            var defaultbucketView = extendedBucketViewList.Where(z => z.BucketInfo.Where(a => a.Id == b.Id).FirstOrDefault() != null).FirstOrDefault();
                                            if (defaultbucketView != null)
                                            {
                                                b.Name = defaultbucketView.DisplayName;
                                            }
                                            #endregion
                                            bucketViewBucketInfo.Add(b);
                                        }
                                    });

                                    ddlBucketSubType.DataSource = bucketViewBucketInfo?.OrderBy(b => b.Name);
                                    ddlBucketSubType.DataValueField = "Id";
                                    ddlBucketSubType.DataTextField = "Name";
                                    ddlBucketSubType.DataBind();
                                    ddlBucketSubType.Items.Insert(0, new ListItem() { Value = "0", Text = "--Select Bucket--" });
                                }
                            }
                        }
                    }
                }
                hidLocalEnabled.Value = objGroupPermission.PROMOADJLOCAL.ToString();
                hdnScalingLength.Value = Convert.ToString(StaticGlobalInfo.objConfigInfo.DecimalScalingValue);
                ScriptManager.RegisterStartupScript(Page, this.GetType(), string.Empty, ADJUSTMENT_VALUE_SCRIPT, true);
            }
        }

        private void ShowHideAuthorisePanel(UC_X_OverrideType overridetype)
        {
            var isAuthorise = true;
            Dictionary<long, bool> dictAuthorisation = new Dictionary<long, bool>();
            if (Session["AuthorisationDict"] != null)
            {
                dictAuthorisation = Session["AuthorisationDict"] as Dictionary<long, bool>;
            }
            if (dictAuthorisation != null && dictAuthorisation.Any())
            {
                isAuthorise = dictAuthorisation.Where(x => x.Key.ToString() == ddlBucketType.SelectedValue).FirstOrDefault().Value;
                Session["IsAuthorisation"] = isAuthorise;
            }
            dvAuthorise.Visible = isAuthorise;
            dvReason.Visible = overridetype.ShowReason && isAuthorise;
            dvPass.Visible = overridetype.ShowPassword && isAuthorise;
            dvComment.Visible = overridetype.ShowComment && isAuthorise;

            reqReason.Visible = overridetype.RequireReason && isAuthorise;
            reqPass.Visible = overridetype.RequirePassword && isAuthorise;
            reqComment.Visible = overridetype.RequireComment && isAuthorise;
            TxtAuthComment.Text = string.Empty;
            TxtAuthorisationPwd.Text = string.Empty;
        }

        /// <summary>
        /// Binds the property.
        /// </summary>
        private void BindProperty()
        {
            var adgroupProperties = Session[ASSIGNED_PROPERTIES];
            ConfigurationPropertyManager objPropertyManager = new ConfigurationPropertyManager();
            var dsProperties = objPropertyManager.getConfigurationProperty(Convert.ToString(adgroupProperties), false);
            Dictionary<long, bool> dictMapping = new Dictionary<long, bool>();
            long propertyID = 0;
            if (Session[DEFAULT_PROP] != null)
            {
                propertyID = Convert.ToInt64(Session[DEFAULT_PROP]);
            }

            if (Session["FreePlayDict"] != null)
            {
                dictMapping = Session["FreePlayDict"] as Dictionary<long, bool>;
            }
            var dict = dictMapping.Where(x => x.Key == Convert.ToInt64(ddlBucketType.SelectedValue)).FirstOrDefault();
            if (dsProperties != null && dsProperties.Tables.Count > 0 && dict.Value)
            {
                var localProperties = dsProperties.Tables[0].AsEnumerable().Where(r => r.Field<string>(PBT_PROMO_METHOD) == LOCAL_PROPERTY);

                foreach (var property in localProperties.ToList())
                    property.Delete();
                dsProperties.AcceptChanges();

                var universeLocalControlled = dsProperties.Tables[0].AsEnumerable().Where(r => r.Field<string>(PBT_PROMO_METHOD) == UniverseLocalControlled && r.Field<long>(PROPERTY_ID) == propertyID);
                if (universeLocalControlled?.Any() == true)
                    hidLocalControlledProperty.Value = "true";
                else
                    hidLocalControlledProperty.Value = string.Empty;
            }

            if (dsProperties != null && dsProperties.Tables.Count > 0)
            {
                ddlProperty.Items.Clear();
                ddlProperty.DataSource = dsProperties;
                ddlProperty.DataTextField = PROPERTY_NAME;
                ddlProperty.DataValueField = PROPERTY_ID;

                if (dsProperties.Tables.Count > 0 && propertyID != 0)
                {
                    var property = dsProperties.Tables[0].AsEnumerable().Where(r => r.Field<long>(PROPERTY_ID) == propertyID).ToList();
                    if (property.Count > 0)
                    {
                        ddlProperty.SelectedValue = Convert.ToString(propertyID);
                    }
                }
                ddlProperty.DataBind();
                ddlProperty.Items.Insert(0, new ListItem() { Text = "--Select Property--", Value = "0" });
                ddlProperty_SelectionChanged(null, null);
            }
        }

        /// <summary>
        /// Gets the type of all bucket.
        /// </summary>
        private void GetAllBucketViews()
        {
            if (BucketInfoCollection == null)
            {
                BucketInfoCollection = BucketApiHandler.ApiAccess.GetAllExtendedBuckets();
            }

            List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> extendedBucketViewList = BucketApiHandler.ApiAccess.GetAllBucketViews();
            if (extendedBucketViewList != null)
            {
                extendedBucketViewList = extendedBucketViewList.Where(x =>
                    x.IsActive && (!x.PrimaryBucketViewId.HasValue || x.PrimaryBucketViewId == 0)).ToList();
                List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> lstValidBucketViews = ValidateBucketViews(extendedBucketViewList);
                bucketViewInfo = lstValidBucketViews;
                lstValidBucketViews.Insert(0, new Ati.Buckets.Models.BO.BucketView.BucketViewInfo { DisplayName = "--Select Bucket/Consolidated Bucket--", Id = 0 });
                ddlBucketType.DataSource = lstValidBucketViews;
                ddlBucketType.DataTextField = "DisplayName";
                ddlBucketType.DataValueField = "Id";
                ddlBucketType.DataBind();
                ddlBucketType_SelectionChanged(null, null);
            }
        }

        /// <summary>
        /// Handles the Click event of the btnAdjust control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        protected void btnAdjust_Click(object sender, EventArgs e)
        {
            lblMessage.Text = string.Empty;
            dvMessage.Visible = false;
            int flag2 = 0;
            try
            {
                long selectedBucketView = Convert.ToInt64(ddlBucketType.SelectedValue);
                if (selectedBucketView <= 0)
                {
                    lblMessage.Text = Localize("INVALID_BUCKET_VIEW_MESSAGE");
                    dvMessage.Visible = true;
                    txtBucketValue.Text = string.Empty;
                    return;
                }
                if (Convert.ToInt64(ddlProperty.SelectedValue) <= 0)
                {
                    lblMessage.Text = Localize("INVALID_PROPERTY");
                    dvMessage.Visible = true;
                    txtBucketValue.Text = string.Empty;
                    return;
                }
                if (dvBucket.Visible)
                {
                    long selectedBucket = Convert.ToInt64(ddlBucketSubType.SelectedValue);
                    if (selectedBucket <= 0)
                    {
                        lblMessage.Text = Localize("INVALID_BUCKET_MESSAGE");
                        dvMessage.Visible = true;
                        txtBucketValue.Text = string.Empty;
                        return;
                    }
                }
                if (!string.IsNullOrEmpty(txtExpirationDate.Text))
                {
                    var isValidDate = DateTime.TryParse(txtExpirationDate.Text, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dateTime);

                    if (!isValidDate || dateTime < DateTime.Now.Date)
                    {
                        lblMessage.Text = Resource.ERROR_INVALID_EXPIRATION_DATE;
                        dvMessage.Visible = true;
                        return;
                    }
                }

                decimal tmp;
                if (!decimal.TryParse(txtBucketValue.Text, out tmp))
                {
                    lblMessage.Text = Localize("INVALID_NUMBER_MESSAGE");
                    dvMessage.Visible = true;
                    txtBucketValue.Text = string.Empty;
                    return;
                }
                Dictionary<long, bool> dictMapping = new Dictionary<long, bool>();
                if (Session["FreePlayDict"] != null)
                {
                    dictMapping = Session["FreePlayDict"] as Dictionary<long, bool>;
                }
                var dict = dictMapping.Where(x => x.Key == Convert.ToInt64(ddlBucketType.SelectedValue)).FirstOrDefault();
                if (dict.Value)
                {
                    if (Convert.ToInt64(ddlProperty.SelectedValue) != Convert.ToInt64(Session[DEFAULT_PROP]) && chkUniversal.Checked)
                    {
                        lblMessage.Text = Localize("PROMO_LOCAL_CONTROLLED");
                        dvMessage.Visible = true;
                        return;
                    }

                    if (!chkNoExpiration.Checked && tmp > 0 && string.IsNullOrWhiteSpace(txtExpirationDate.Text))
                    {
                        lblMessage.Text = Resource.ERROR_INVALID_EXPIRATION_DATE;
                        dvMessage.Visible = true;
                        return;
                    }
                }
                flag2 = AuthorizePlayer();
                if (!string.IsNullOrEmpty(lblMessage.Text.Trim()))
                {
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), PLAYER_DASH, HIDE_PROGRESS_METHOD, true);
                    return;
                }
                if (flag2 == 0)
                {
                    if (DAP)
                        _accessControlManager.insertPlayerAccessLog(DateTime.Now, Session["str_UniversalPlayerID"].ToString(), objSessionInfo.LoginName, Convert.ToInt64(Session["DefaultProp"]), "Inactive", true, "LoyaltyWebApp_AdjustBucketValue");
                    string Msg = Localize("ACCESS_DENIED_MESSAGE");
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "Adjust Bucket Value", "PumaMessage('" + Msg + "', 'Adjust Bucket Value');", true);
                    txtBucketValue.Text = "";
                    return;
                }
                ScriptManager.RegisterStartupScript(Page, this.GetType(), PLAYER_DASH, HIDE_PROGRESS_METHOD, true);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnAdjust_Click", "DashBoardPlayerInfo", ex.Message);
            }
        }

        /// <summary>
        /// Handles the Click event of the imgStopTier control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        protected void imgStopTier_Click(object sender, EventArgs e)
        {
            txtBucketValue.Text = string.Empty;
            imgStopTier.Visible = false;
            btnAdjust.Visible = true;
            Session[PLAYER_FUNCTION] = null;
            Session[DEFAULT_EXPIRATION] = null;
            Session[IS_UNIVERSAL] = null;
            Session[IS_DEFAULT_EXPIRATION] = null;
            Session[GAMING_END_TIME] = null;
            ScriptManager.RegisterStartupScript(Page, this.GetType(), PLAYER_DASH, HIDE_PROGRESS_METHOD, true);
        }

        /// <summary>
        /// Authorizes the player.
        /// </summary>
        /// <returns></returns>
        private int AuthorizePlayer()
        {
            DataSet dsfun = new DataSet();
            int ret = 0;
            try
            {
                dsfun.Clear();
                string _GroupList = string.Empty;
                if (Session[AD_GROUP_LIST] != null)
                {
                    _GroupList = Convert.ToString(Session[AD_GROUP_LIST]);
                }
                GroupPermissionManager objGroupPermissionManager = new GroupPermissionManager();
                GroupPermissionInfo objGroupPermissionInfo = new GroupPermissionInfo();
                objGroupPermissionInfo = objGroupPermissionManager.GetFilteredGroupPermissions(_GroupList, Convert.ToBoolean(Session[GlobalConstants.IsRestrictedPermission]));
                DataSet dtPermission = objGroupPermissionManager.GetFunctionPermissionswithPwdComments(_GroupList);

                if (dtPermission.Tables.Count > 0)
                    if (dtPermission.Tables[0].Rows.Count > 0)
                        Session[AUTHORITY] = dtPermission.Tables[0];
                OverRideType overRideType = OverRideType.AdjustBucketBalance;

                ret = 1;

                Session[DEFAULT_EXPIRATION] = txtExpirationDate.Text;
                Session[IS_UNIVERSAL] = chkUniversal.Checked;
                Session[IS_DEFAULT_EXPIRATION] = chkDefaultExpiration.Checked;
                Session[IS_NO_EXPIRATION] = chkNoExpiration.Checked;

                var func = new PlayerFunction() { Authorized = false, FunctionValue1 = txtBucketValue.Text, FunctionValue2 = ddlBucketType.SelectedValue, FunctionValue3 = ddlProperty.SelectedValue, FunctionValue5 = ddlBucketSubType.SelectedValue, PlayerID = Session[PLAYER_ID] as string, PlayerFunctionType = overRideType };
                OverrideDAL overridedal = new OverrideDAL();
                var one = overridedal.GetUC_X_OverrideTypeList(Convert.ToInt64(overRideType))[0];
                if ((one.ShowReason || one.ShowComment || one.ShowPassword) && Convert.ToBoolean(Session["IsAuthorisation"]))
                {
                    if (one.ShowPassword && one.RequirePassword && TxtAuthorisationPwd.Text == string.Empty)
                    {
                        lblMessage.Text = Localize("ENTER_PASSWORD");
                        dvMessage.Visible = true;
                        ret = -1;
                    }
                    else if (one.ShowComment && one.RequireComment && TxtAuthComment.Text == string.Empty)
                    {
                        lblMessage.Text = Localize("ENTER_COMMENT");
                        dvMessage.Visible = true;
                        ret = -1;
                    }
                    else if (one.ShowReason && one.RequireReason && ddlReason.SelectedValue == "0")
                    {
                        lblMessage.Text = Localize("SELECT_REASON");
                        dvMessage.Visible = true;
                        ret = -1;
                    }
                    else
                    {
                        bool isPasswordRequired = false;
                        if ((one.ShowPassword && one.RequirePassword && !string.IsNullOrEmpty(TxtAuthorisationPwd.Text)) || (one.ShowPassword && TxtAuthorisationPwd.Text != string.Empty))
                        {
                            isPasswordRequired = true;
                        }
                        if (DoAuthorisation(isPasswordRequired))
                        {
                            Session["AuthComments"] = TxtAuthComment.Text;
                            if (TxtAuthorisationPwd.Text != string.Empty)
                            {
                                Session["AuthPassword"] = 1;
                            }
                            else
                            {
                                Session["AuthPassword"] = 0;
                            }
                            Session["AuthReason"] = ddlReason.SelectedValue;
                            AdjustBucketValue();
                        }
                        else

                        {
                            ret = -1;
                        }
                    }
                }
                else
                {
                    Session[ISOVERRIDE] = false;
                    Session["AuthComments"] = null;
                    Session["AuthReason"] = null;
                    Session["AuthPassword"] = null;
                    AdjustBucketValue();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(ADJUST_BUCKET_VALUE, AUTHORIZE_PLAYER, ex.Message);
            }
            return ret;
        }

        private void BindReasonDropDown()
        {
            PlayerManager objPlayerManager = new PlayerManager();
            ddlReason.DataSource = objPlayerManager.GetOverrideReasons((long)OverRideType.AdjustBucketBalance);
            ddlReason.DataTextField = "OverrideReason";
            ddlReason.DataValueField = "ID";
            ddlReason.DataBind();
            ddlReason.Items.Insert(0, new ListItem("Select Reason", "0"));
            ddlReason.SelectedValue = "0";
        }

        private bool DoAuthorisation(bool IsPasswordRequired)
        {
            if (IsPasswordRequired)
            {
                return GetUsers();
            }
            return true;
        }

        /// <summary>
        /// Handles the Click event of the hdnLnkTier control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        protected void hdnLnkTier_Click(object sender, EventArgs e)
        {
            AdjustBucketValue();
        }

        /// <summary>
        /// Adjusts the bucket value.
        /// </summary>
        private void AdjustBucketValue()
        {
            int bucketViewId = Convert.ToInt16(ddlBucketType.SelectedValue);
            int bucketId = 0;
            if (dvBucket.Visible)
            {
                if (!string.IsNullOrEmpty(ddlBucketSubType.SelectedValue))
                {
                    bucketId = Convert.ToInt16(ddlBucketSubType.SelectedValue);
                }
            }
            else
            {
                if (bucketViewInfo != null)
                {
                    var bucketViewInfoSelected = bucketViewInfo.Where(x => x.Id == bucketViewId).FirstOrDefault();
                    if (bucketViewInfoSelected != null)
                    {
                        if (bucketViewInfoSelected.BucketInfo != null)
                        {
                            bucketId = Convert.ToInt16(bucketViewInfoSelected.BucketInfo.FirstOrDefault().Id);
                        }
                    }
                }
            }

            long playerID = Convert.ToInt64(Session["PlayerId"]);
            long AdGroupId = GetAdGroupId();
            decimal adjustmentValue = 0;
            long propertyID = 1;
            if (txtBucketValue.Text != string.Empty)
            {
                adjustmentValue = Convert.ToDecimal(txtBucketValue.Text);
            }
            else
            {
                adjustmentValue = 0;
            }
            try
            {
                var objPlayerManager = new PlayerManager();
                var sessionInfo = new SessionInfo();
                PropertyDetailManager _propertyDetailManager = new PropertyDetailManager();
                objSessionInfo = (SessionInfo)Session["UserSessionData"];
                string strUserName = Convert.ToString(objSessionInfo.LoginName);
                string propcode = "";
                bool isOverride = (Session[ISOVERRIDE] != null) ? (bool)Session[ISOVERRIDE] : false;
                if (objGroupPermission.ADJUSTPROPERTYSELECT)
                {
                    propertyID = Convert.ToInt64(ddlProperty.SelectedValue);
                    DataSet ds = _propertyDetailManager.GetPropertyByPropID(propertyID);
                    propcode = ds.Tables[0].Rows[0][5].ToString();
                }
                else if (Session[DEFAULT_PROP] != null)
                {
                    propertyID = Convert.ToInt64(Session[DEFAULT_PROP]);
                    DataSet ds = _propertyDetailManager.GetPropertyByPropID(propertyID);
                    propcode = ds.Tables[0].Rows[0][5].ToString();
                }
                if (bucketId == 0)
                {
                    lblMessage.Text = Localize("INVALID_BUCKET_MESSAGE");
                    dvMessage.Visible = true;
                    return;
                }
                if (adjustmentValue == 0)
                {
                    lblMessage.Text = Localize("ENTER_VALUE_MESSAGE");
                    dvMessage.Visible = true;
                    return;
                }
                else
                {
                    long adGroupIdHavingMaxLimit = WebAppPageHelper.GetAdGroupIdTobeUsedForAdjustment(bucketViewId, bucketId, _adGroupManager);

                    string transactionMessage = string.Empty;
                    long? transactionId = null;
                    if (isUniversalPromo.Value == "true")
                    {
                        PromoAdjustmentRequestMessage requestMessage = new PromoAdjustmentRequestMessage
                        {
                            PlayerID = playerID,
                            BucketID = bucketId,
                            BucketViewID = bucketViewId,
                            AdjustmentAmount = adjustmentValue,
                            UserId = SessionUserId,
                            TransactionTypeId = Ati.Buckets.Models.Enums.TransactionTypesEnum.Adjustment,
                            AdGroupId = adGroupIdHavingMaxLimit,
                            PropertyID = propertyID,
                            InterfaceId = Ati.Buckets.Models.Enums.InterfacesEnum.OasisLoyaltyWeb,
                            IsDefaultExpiration = chkDefaultExpiration.Checked,
                            Comments = Session["AuthComments"] as string,
                            PropertyGroupList = chkUniversal.Checked ? null : propertyID.ToString(),
                            OverrideTypeId = Convert.ToInt64(OverRideType.AdjustBucketBalance),
                            PasswordUsed = Convert.ToBoolean(FormDAL.longornull(Session["AuthPassword"])),
                            ReasonID = FormDAL.longornull(Session["AuthReason"]),
                            UserIp = Request.UserHostAddress,
                            IsVoid = false,
                            TransactionInitiatorId = Ati.Buckets.Models.Enums.TransactionInitiatorsEnum.Adjustment,
                            ExpirationDTO = GetExpirationDate(adjustmentValue),
                            DefaultPropertyId = Convert.ToInt64(Session["DefaultProp"])
                        };
                        transactionMessage = BucketApiHandler.ApiAccess.PostPromoAdjustment(playerID, requestMessage);
                    }
                    else
                    {
                        AdjustmentRequestMessage requestMessage = new AdjustmentRequestMessage()
                        {
                            PlayerId = playerID,
                            BucketId = bucketId,
                            BucketViewId = bucketViewId,
                            Amount = adjustmentValue,
                            UserId = SessionUserId,
                            TransactionTypeId = Ati.Buckets.Models.Enums.TransactionTypesEnum.Adjustment,
                            AdGroupId = adGroupIdHavingMaxLimit,
                            PropertyId = propertyID,
                            TransactionInitiatorId = Ati.Buckets.Models.Enums.TransactionInitiatorsEnum.Adjustment,
                            InterfaceId = Ati.Buckets.Models.Enums.InterfacesEnum.OasisLoyaltyWeb,
                            ExpirationDTO = DateTimeOffset.MaxValue,
                            IsVoid = false,
                            Comments = Session["AuthComments"] as string,
                            PasswordUsed = Convert.ToBoolean(FormDAL.longornull(Session["AuthPassword"])),
                            ReasonID = FormDAL.longornull(Session["AuthReason"]),
                            UserIp = Request.UserHostAddress,
                            OverrideTypeId = Convert.ToInt64(OverRideType.AdjustBucketBalance),
                            PropertyGroupList = propertyID.ToString(),
                            DefaultPropertyId = Convert.ToInt64(Session["DefaultProp"])
                        };
                        (transactionMessage, transactionId) = BucketApiHandler.ApiAccess.PostAdjustment(playerID, requestMessage);
                    }

                    if (!string.IsNullOrEmpty(transactionMessage))
                    {
                        lblMessage.Text = transactionMessage;
                        dvMessage.Visible = true;
                        return;
                    }
                    else
                    {
                        if (DAP && !isOverride)
                            _accessControlManager.insertPlayerAccessLog(DateTime.Now, Session["str_UniversalPlayerID"].ToString(), objSessionInfo.LoginName, Convert.ToInt64(Session["DefaultProp"]), (DAP) ? "Inactive" : "Active", false, "LoyaltyWebApp_AdjustBucketValue");
                        txtBucketValue.Text = String.Empty;
                        lblStatus.Text = Localize("PROCESSED_SUCCESSFULLY");
                        CompleteProcess();
                    }
                }
            }
            catch (Exception ex)
            {
                if (DAP)
                    _accessControlManager.insertPlayerAccessLog(DateTime.Now, Session["str_UniversalPlayerID"].ToString(), objSessionInfo.LoginName, Convert.ToInt64(Session["DefaultProp"]), "Inactive", true, "LoyaltyWebApp_AdjustBucketValue");
                ErrorLoggerDAL.ErrorLog(ADJUST_BUCKET_VALUE, ADJUST_BUCKET_VALUE, ex.Message);
                lblStatus.Text = Localize("PROCESS_DID_NOT_COMPLETE");
                CompleteProcess();
            }
        }       

        private DateTimeOffset? GetExpirationDate(decimal adjustmentValue)
        {
            DateTimeOffset? dtOffset = null;
            DateTime? expirationDate = null;
            if (txtExpirationDate.Visible && adjustmentValue > 0)
            {
                if (chkDefaultExpiration.Checked)
                {
                    ExpirationRuleInfo expirationRule;
                    _manager = new ExpirationRulesBucketManager();
                    expirationRule = _manager.GetPromoExpirationDate(DateTime.Now, Convert.ToInt64(ddlProperty.SelectedValue), "TransactionPromoInitiatorExpire");
                    expirationDate = expirationRule.ExpirationDate;
                }
                else if (chkNoExpiration.Checked)
                {
                    expirationDate = null;
                }
                else
                {
                    DateTime gamingEndTime;
                    DateTime.TryParse(Session[GAMING_END_TIME].ToString(), out gamingEndTime);
                    expirationDate = Convert.ToDateTime(txtExpirationDate.Text).Add(gamingEndTime.TimeOfDay);
                }
            }

            if (expirationDate.HasValue)
            {
                TimeZoneWrapper timeZoneWrapper = new TimeZoneWrapper();
                string timeZone = timeZoneWrapper.GetTimeZoneInfo(Convert.ToInt64(ddlProperty.SelectedValue));
                dtOffset = ATI.Loyalty.Common.Business.Utilities.TimeZoneHelper.Instance.GetPropertyTimeZoneDate(timeZone, expirationDate.Value);
            }

            return dtOffset;
        }

        private void CompleteProcess()
        {
            txtBucketValue.Text = String.Empty;
            Session[PLAYER_FUNCTION] = null;
            Session[DEFAULT_EXPIRATION] = null;
            Session[IS_UNIVERSAL] = null;
            Session[IS_DEFAULT_EXPIRATION] = null;
            Session[GAMING_END_TIME] = null;
            ScriptManager.RegisterStartupScript(Page, this.GetType(), PLAYER_DASH, DISPLAY_STATUS + Convert.ToString(StaticGlobalInfo.objConfigInfo.MSGEXPPERIOD) + CLOSE_BRACKET, true);
        }

        /// <summary>
        /// Handles the Click event of the btnStatusOk control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        protected void btnStatusOk_Click(object sender, EventArgs e)
        {
            if (Session[PL_FLAG] != null && Convert.ToBoolean(Session[PL_FLAG]))
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), PLAYER_DASH, "Success();", true);
                Session[EARNING_FLAG] = true;
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, this.GetType(), PLAYER_DASH, "Cancel();", true);
                Session[PL_FLAG] = null;
            }
        }

        /// <summary>
        /// Handles the SelectionChanged event of the ddlBucketType control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        protected void ddlBucketType_SelectionChanged(object sender, EventArgs e)
        {
            int bucketViewId = 0;
            var bucketViewInfoSelected = new Ati.Buckets.Models.BO.BucketView.BucketViewInfo();
            btnAdjust.Visible = true;
            if (Convert.ToInt32(ddlBucketType.SelectedValue) > 0)
            {
                bucketViewId = Convert.ToInt32(ddlBucketType.SelectedValue);
                if (bucketViewInfo != null)
                {
                    bucketViewInfoSelected = bucketViewInfo.Where(x => x.Id == bucketViewId).FirstOrDefault();
                    if (bucketViewInfoSelected != null)
                    {
                        if (bucketViewInfoSelected.IsActive && bucketViewInfoSelected.IsConsolidatedBucketView)
                        {
                            dvBucket.Visible = true;
                            //Bind Selected List box of buckets
                            if (bucketViewInfoSelected.BucketInfo != null)
                            {
                                List<BucketViewBucketInfo> bucketViewBucketInfo = new List<BucketViewBucketInfo>();
                                bucketViewInfoSelected.BucketInfo.ToList().ForEach(b =>
                                {
                                    var bucketInfo = BucketInfoCollection.FirstOrDefault(f => f.ID.Equals(b.Id));
                                    if (bucketInfo != null && IsBucketValid(bucketInfo, WebAppPageHelper.GetPropertyDateTime(Convert.ToInt64(Session["DefaultProp"])), true))
                                    {
                                        #region Get Default BucketView Display Name
                                        List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> extendedBucketViewList = BucketApiHandler.ApiAccess.GetAllBucketViews();
                                        extendedBucketViewList = extendedBucketViewList.Where(y => y.IsDefaultBucketView).ToList();
                                        var defaultbucketView = extendedBucketViewList.Where(z => z.BucketInfo.Where(a => a.Id == b.Id).FirstOrDefault() != null).FirstOrDefault();
                                        if (defaultbucketView != null)
                                        {
                                            b.Name = defaultbucketView.DisplayName;
                                        }
                                        #endregion
                                        bucketViewBucketInfo.Add(b);
                                    }
                                });

                                ddlBucketSubType.DataSource = bucketViewBucketInfo?.OrderBy(b => b.Name);
                                ddlBucketSubType.DataValueField = "Id";
                                ddlBucketSubType.DataTextField = "Name";
                                ddlBucketSubType.DataBind();
                                ddlBucketSubType.Items.Insert(0, new ListItem() { Value = "0", Text = "--Select Bucket--" });
                            }
                        }
                    }
                    else
                    {
                        dvBucket.Visible = false;
                    }
                }
            }
            lblMessage.Text = string.Empty;
            dvMessage.Visible = false;
            txtBucketValue.Text = string.Empty;
            BindProperty();
            Dictionary<long, bool> dictMapping = new Dictionary<long, bool>();
            if (Session["FreePlayDict"] != null)
            {
                dictMapping = Session["FreePlayDict"] as Dictionary<long, bool>;
            }
            var dict = dictMapping.Where(x => x.Key == Convert.ToInt64(ddlBucketType.SelectedValue)).FirstOrDefault();
            if (dict.Value)
            {
                isUniversalPromo.Value = "true";
                chkDefaultExpiration.Checked = true;
                txtExpirationDate.Visible = true;
                txtExpirationDate.Enabled = false;
                expirationDate.Visible = true;

                calExpirationDate.Visible = false;
                chkUniversal.Visible = true;
                chkUniversal.Checked = hidLocalControlledProperty.Value.Equals(bool.TrueString, StringComparison.InvariantCultureIgnoreCase) ? false : true;
                calExpirationDate.Visible = true;
                lblExpiration.Visible = true;
                ExpirationDateImage.Enabled = false;
                calExpirationDate.MinDate = DateTime.Now.Date;

                if (objGroupPermission.PROMOADJLOCAL && !hidLocalControlledProperty.Value.Equals(bool.TrueString, StringComparison.InvariantCultureIgnoreCase))
                {
                    chkUniversal.Enabled = true;
                }
                else
                {
                    chkUniversal.Enabled = false;
                }

                if (!objGroupPermission.PROMOADJLOCAL && hidLocalControlledProperty.Value.Equals(bool.TrueString, StringComparison.InvariantCultureIgnoreCase))
                {
                    btnAdjust.Visible = false;
                    lblMessage.Text = Localize("UnAuthorizedPromoLocalAdjustment");
                    dvMessage.Visible = true;
                }

                ddlProperty_SelectionChanged(null, null);
            }
            else
            {
                isUniversalPromo.Value = "";
                lblExpiration.Visible = false;
                txtExpirationDate.Visible = false;
                expirationDate.Visible = false;
                ExpirationDateImage.Visible = false;
                calExpirationDate.Visible = false;
                chkDefaultExpiration.Visible = false;
                chkDefaultExpiration.Checked = false;
                chkUniversal.Visible = false;
                chkUniversal.Checked = true;
                chkNoExpiration.Visible = false;
            }

            if (!objGroupPermission.ADJUSTPROPERTYSELECT)
            {
                ddlProperty.Enabled = false;
            }
            else
            {
                if (chkUniversal.Visible && chkUniversal.Checked)
                {
                    ddlProperty.Enabled = false;
                }
                else
                {
                    ddlProperty.Enabled = true;
                }
            }
            OverrideDAL overridedal = new OverrideDAL();
            OverRideType overRideType = OverRideType.AdjustBucketBalance;
            var one = overridedal.GetUC_X_OverrideTypeList(Convert.ToInt64(overRideType))[0];
            ShowHideAuthorisePanel(one);

            bool isBucketSubTypeVisible = bucketViewInfoSelected != null && bucketViewInfoSelected.IsConsolidatedBucketView && bucketViewInfoSelected.IsActive;
            dvBucket.Visible = isBucketSubTypeVisible;
            ddlBucketSubType.Enabled = true;
        }

        /// <summary>
        /// Handles the Click event of the ExpirationDateImage control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        protected void ExpirationDateImage_Click(object sender, EventArgs e)
        {
            if (calExpirationDate.Style.Value.Contains(DISPLAY_BLOCK))
            {
                calExpirationDate.Style.Add(DISPLAY_STYLE, DISPLAY_NONE_STYLE);
            }
            else
            {
                calExpirationDate.Style.Add(DISPLAY_STYLE, DISPLAY_BLOCK_STYLE);
            }
        }

        /// <summary>
        /// Handles the CheckChanged event of the chkDefaultExpiration control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        protected void chkDefaultExpiration_CheckChanged(object sender, EventArgs e)
        {
            if (chkDefaultExpiration.Checked)
            {
                ddlProperty_SelectionChanged(null, null);
                txtExpirationDate.Enabled = false;
                ExpirationDateImage.Enabled = false;
                chkDefaultExpiration.Checked = true;
            }
            else
            {
                txtExpirationDate.Enabled = true;
                ExpirationDateImage.Enabled = true;
                chkDefaultExpiration.Checked = false;
            }
        }

        /// <summary>
        /// Handles the CheckChanged event of the chkNoExpiration control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void chkNoExpiration_CheckChanged(object sender, EventArgs e)
        {
            lblMessage.Text = string.Empty;
            dvMessage.Visible = false;

            if (chkNoExpiration.Checked)
            {
                ddlProperty_SelectionChanged(null, null);
                txtExpirationDate.Enabled = false;
                ExpirationDateImage.Enabled = false;
                txtExpirationDate.Text = string.Empty;
                chkNoExpiration.Checked = true;
            }
            else
            {
                txtExpirationDate.Enabled = true;
                ExpirationDateImage.Enabled = true;
                txtExpirationDate.Text = Session[NO_EXPIRATION].ToString();
                chkNoExpiration.Checked = false;
            }
        }

        /// <summary>
        /// Handles the SelectedDateChanged event of the calExpirationDate control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="CalendarSelectedDateChangedEventArgs" /> instance containing the event data.</param>
        protected void calExpirationDate_SelectedDateChanged(object sender, CalendarSelectedDateChangedEventArgs e)
        {
            lblMessage.Text = string.Empty;
            dvMessage.Visible = false;

            if (calExpirationDate.Style.Value.Contains(DISPLAY_BLOCK))
            {
                calExpirationDate.Style.Add(DISPLAY_STYLE, DISPLAY_NONE_STYLE);
            }
            else
            {
                calExpirationDate.Style.Add(DISPLAY_STYLE, DISPLAY_BLOCK_STYLE);
            }
            txtExpirationDate.Text = calExpirationDate.SelectedDate.ToString(DATE_FORMAT);
        }

        /// <summary>
        /// Handles the SelectionChanged event of the ddlProperty control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        protected void ddlProperty_SelectionChanged(object sender, EventArgs e)
        {
            //Sender will be null when the Function is called from Other events except when the
            //Property is changed from UI.
            Dictionary<long, bool> dictMapping = new Dictionary<long, bool>();
            if (Session["FreePlayDict"] != null)
            {
                dictMapping = Session["FreePlayDict"] as Dictionary<long, bool>;
            }
            var dict = dictMapping.Where(x => x.Key == Convert.ToInt64(ddlBucketType.SelectedValue)).FirstOrDefault();

            if (dict.Value && !string.IsNullOrEmpty(ddlProperty.SelectedValue))
            {
                _manager = new ExpirationRulesBucketManager();
                ExpirationRuleInfo expirationRule = _manager.GetPromoExpirationDate(DateTime.Now, Convert.ToInt64(ddlProperty.SelectedValue), "TransactionPromoInitiatorExpire");
                if (expirationRule.Active)
                {
                    txtExpirationDate.Text = expirationRule.ExpirationDate.Date.ToString(DATE_FORMAT);
                    if (sender == null)
                    {
                        chkDefaultExpiration.Checked = true;
                        chkDefaultExpiration.Visible = true;
                        chkNoExpiration.Visible = false;
                        chkNoExpiration.Checked = false;
                    }
                }
                else
                {
                    Session[NO_EXPIRATION] = expirationRule.ExpirationDate.Date.ToString(DATE_FORMAT);
                    if (sender == null)
                    {
                        txtExpirationDate.Text = string.Empty;
                        chkNoExpiration.Checked = true;
                        chkNoExpiration.Visible = true;
                        chkDefaultExpiration.Visible = false;
                        chkDefaultExpiration.Checked = false;
                    }
                    else if (!chkNoExpiration.Checked)
                    {
                        txtExpirationDate.Text = expirationRule.ExpirationDate.Date.ToString(DATE_FORMAT);
                    }
                }

                if (sender == null)
                {
                    txtExpirationDate.Enabled = false;
                    ExpirationDateImage.Visible = true;
                }

                Session[GAMING_END_TIME] = expirationRule.ExpirationDate.TimeOfDay;
                calExpirationDate.SelectedDate = expirationRule.ExpirationDate;

                if (!objGroupPermission.EDITADJEXPIRATION)
                {
                    chkDefaultExpiration.Visible = false;
                    chkNoExpiration.Visible = false;
                    ExpirationDateImage.Visible = false;
                }
            }
        }

        /// <summary>
        /// Handles the CheckedChanged event of the chkUniversal
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void chkUniversal_CheckedChanged(object sender, EventArgs e)
        {
            if (chkUniversal.Checked)
            {
                ddlProperty.Enabled = false;
                BindProperty();
            }
            else
            {
                ddlProperty.Enabled = true;
                lblMessage.Text = String.Empty;
                dvMessage.Visible = false;
            }
        }

        private long GetAdGroupId()
        {
            long adGroupId = 0;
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
                string[] ADsGroupList = objSessionInfo.ADGroups.TrimEnd(',').Split(',');
                foreach (string AdGroup in ADsGroupList)
                {
                    var adGroup = adGroupList.Where(x => x.GroupName == AdGroup).FirstOrDefault();
                    if (adGroup != null)
                    {
                        adGroupId = adGroup.GroupId;
                        break;
                    }
                }

            }
            return adGroupId;
        }

        private List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> ValidateBucketViews(List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> bucketViewsList)
        {
            // Get all active consolidatedbucketviews whoses ny one of the bucket is active/notstarted
            // Get active Defaultbucketviews who not part of consolidated bucket view and their bucket is on active/notstarted state

            List<Ati.Buckets.Models.BO.BucketView.BucketViewInfo> extendedBucketViewList = bucketViewsList;

            Dictionary<int, List<int>> dictBucketViewBucketMapping = new Dictionary<int, List<int>>(); // bucketid, list<bucketViewid>
            Dictionary<int, bool> dictBucketStatus = new Dictionary<int, bool>(); // bucket and bucektstatus
            Dictionary<long, bool> dictFreePlay = new Dictionary<long, bool>();
            Dictionary<long, bool> dictAuthorisation = new Dictionary<long, bool>();
            var currentPropertyDateTime = WebAppPageHelper.GetPropertyDateTime(Convert.ToInt64(Session["DefaultProp"]));
            BucketInfoCollection.ForEach(bkt =>
            {
                if (!dictBucketStatus.ContainsKey(bkt.ID))
                {
                    dictBucketStatus.Add(bkt.ID, IsBucketValid(bkt, currentPropertyDateTime));
                }
            });
            var bucketViewsWithActiveBuckets = extendedBucketViewList.Where(x => x.BucketInfo.Any(bkt => dictBucketStatus[bkt.Id])).ToList();
            var consolidatedBucketViews = bucketViewsWithActiveBuckets.Where(x => x.IsActive && x.IsConsolidatedBucketView).ToList();

            consolidatedBucketViews.ForEach(x =>
            {
                var validBucketInfo = new List<BucketViewBucketInfo>();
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

                    if (dictBucketStatus[y.Id])
                    {
                        validBucketInfo.Add(y);
                    }
                });
                if (validBucketInfo.Any())
                {
                    x.BucketInfo = validBucketInfo;
                }
            });

            var defaultbucketviews = bucketViewsWithActiveBuckets.Where(x => x.IsActive && x.IsDefaultBucketView).ToList();

            defaultbucketviews = defaultbucketviews.Where(x => x.BucketInfo.Any(y => !dictBucketViewBucketMapping.ContainsKey(y.Id))).ToList();

            defaultbucketviews.AddRange(consolidatedBucketViews);

            List<long> adGroupList = GetAdGroupList();

            defaultbucketviews = bucketViewsList.CheckBucketViewPermission(defaultbucketviews, adGroupList);

            defaultbucketviews.ForEach(x =>
            {
                int id = x.BucketInfo.FirstOrDefault().Id;
                var info = BucketInfoCollection?.FirstOrDefault(y => y.ID == id);
                if (!dictFreePlay.ContainsKey(x.Id))
                {
                    bool isFreeplay = info != null && info.IsFreeplay;
                    dictFreePlay.Add(x.Id, isFreeplay);
                }
                if (!dictAuthorisation.ContainsKey(x.Id))
                {
                    bool isFunctionAuth = info != null && info.IsFunctionalAuthorization;
                    dictAuthorisation.Add(x.Id, isFunctionAuth);
                }
            });

            defaultbucketviews = defaultbucketviews != null ? BucketViewHelper.FilterOutPointInTimeBucketViews(defaultbucketviews) : defaultbucketviews;
            Session["FreePlayDict"] = dictFreePlay;
            Session["AuthorisationDict"] = dictAuthorisation;
            return defaultbucketviews.OrderBy(x => x.DisplayName).ToList();
        }

        private bool IsBucketValid(Ati.Buckets.Models.BO.BucketStore.BucketInfo bucketInfo, DateTime currentPropertyDateTime, bool IsStarted = false)
        {
            var bucketStatuses = !IsStarted ? new[] { BucketStatus.Active } : new[] { BucketStatus.Started };
            (bool status, _) = BucketInfoHelper.GetMatchedBucketStatus(bucketInfo, bucketStatuses, currentPropertyDateTime);
            return status;
        }

        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }
        #endregion Methods

        private bool GetUsers()
        {
            bool result = true;
            string lstrDeviceIP = base.Context.Request.UserHostAddress;

            lblMessage.Text = "";
            dvMessage.Visible = false;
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
                lstActiveDirGrpInfo = objLoginManager.getADUserGroup(objConfigDetails, objUserSessionInfo.Userid, TxtAuthorisationPwd.Text.Trim()); //GETTING ACTIVE DIRECTORY GROUP INFO

                #endregion GET ActiveDirectoryGroups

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
                            _overridesessionid = objUserSessionManager.LogUserSession(objUserSessionInfo);
                            LoginName = objUserSessionInfo.Userid;
                            ViewState["password1"] = TxtAuthorisationPwd.Text.Trim();
                            AdSessionId = Convert.ToString(_overridesessionid);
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
                        ErrorLoggerDAL.ErrorLog("GetActiveDirectoryUsers", "Login", ex.Message);
                    }

                    #endregion Check Password Expiration
                }
                else
                {
                    result = false;
                    lblMessage.Text = "Invalid Password";
                    dvMessage.Visible = true;
                    ViewState["password1"] = string.Empty;
                    ErrorLoggerDAL.ErrorLog("btnSubmit_Click", "Override", "Invalid Password");
                }
            }
            catch (Exception ex)
            {
                result = false;
                lblMessage.Text = "Invalid Password";
                dvMessage.Visible = true;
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
                lblMessage.Text = "Invalid Password";
                dvMessage.Visible = true;
                ViewState["password1"] = string.Empty;
            }

            return result;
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
    }
}
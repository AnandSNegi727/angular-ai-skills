using BUSINESS;
using Entity;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Helpers;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.WebApp.UserControls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.WebApp.CommonBase;

namespace ATI.Loyalty.WebApp
{
    /// <summary>
    /// Expiration Rule for Promo
    /// </summary>
    /// <seealso cref="System.Web.UI.Page" />
    public partial class ConfigurePromoExpiration :BasePage
    {
        #region Variable Declaration
        /// <summary>
        /// The manager
        /// </summary>
        ExpirationRulesBucketManager _manager;
        /// <summary>
        /// The promo dollar rules
        /// </summary>
        List<ExpirationRuleInfo> _promoDollarRules;
        /// <summary>
        /// The transaction types
        /// </summary>
        List<TransactionType> _transactionTypes;
        /// <summary>
        /// The object session information
        /// </summary>
        SessionInfo objSessionInfo;
        /// <summary>
        /// The group permission
        /// </summary>
        GroupPermissionInfo groupPermission = null;
        #endregion
        
        #region Property
        /// <summary>
        /// The persisted controls
        /// </summary>
        private IList<Control> _persistedControls;
        /// <summary>
        /// The persisted controls session key
        /// </summary>
        private const string PersistedControlsSessionKey = "thispage_persistedcontrols";

        /// <summary>
        /// Gets or sets the persisted controls.
        /// </summary>
        /// <value>
        /// The persisted controls.
        /// </value>
        public IList<Control> PersistedControls
        {
            get
            {
                if (_persistedControls == null)
                {
                    if (Session[PersistedControlsSessionKey] == null)
                        Session[PersistedControlsSessionKey] = new List<Control>();
                    _persistedControls = Session[PersistedControlsSessionKey] as IList<Control>;
                }
                return _persistedControls;
            }
            set
            {
                Session[PersistedControlsSessionKey] = value;
                _persistedControls = value;
            }
        }
        #endregion
        
        #region Constants
        /// <summary>
        /// The user session data
        /// </summary>
        private const string USER_SESSION_DATA = "UserSessionData";
        /// <summary>
        /// The login page
        /// </summary>
        private const string LOGIN_PAGE = "Login.aspx";
        /// <summary>
        /// The transaction type name
        /// </summary>
        private const string TRANSACTION_TYPE_NAME = "TransactionTypeName";
        /// <summary>
        /// The transaction type identifier
        /// </summary>
        private const string TRANSACTION_TYPE_ID = "TransactionTypeID";
        /// <summary>
        /// The page load method
        /// </summary>
        private const string PAGE_LOAD_METHOD = "Page_Load";
        /// <summary>
        /// The configure PBT expiration
        /// </summary>
        private const string CONFIGURE_PBT_EXPIRATION = "ConfigurePromoExpiration.aspx.cs";
        /// <summary>
        /// The save successfull message
        /// </summary>
        private const string SAVE_SUCCESSFULL_MESSAGE = "Expiration Rule saved successfully.";
        /// <summary>
        /// The error loading expiration rules
        /// </summary>
        private const string ERROR_LOADING_EXPIRATION_RULES = "Error while loading Expiration Rules";
        /// <summary>
        /// The save method
        /// </summary>
        private const string SAVE_METHOD = "btnSave_Click";
        /// <summary>
        /// The load expiration rules
        /// </summary>
        private const string LOAD_EXPIRATION_RULES = "LoadExpirationRules";
        /// <summary>
        /// The group permission
        /// </summary>
        private const string GROUP_PERMISSION = "GROUPPERMISSIONS";
        /// <summary>
        /// The expiration user control
        /// </summary>
        private const string EXPIRATION_USER_CONTROL = "~/UserControls/uc_PromoTransaction.ascx";
        private const string Adjustment = "Adjustment";
        private const string NCEPOut = "NCEP Out";
        private const string SpeedMediaAward = "Speed Media Awards";
        private const string KioskAward = "Kiosk Award";
        private const string Other = "Other";
        #endregion

        #region Protected Methods
        /// <summary>
        /// Handles the PreInit event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Page_PreInit(object sender, EventArgs e)
        {

        }

        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session[USER_SESSION_DATA] == null)
                {
                    Response.Redirect(LOGIN_PAGE, false);
                }
                else
                {
                    objSessionInfo = (SessionInfo)Session[USER_SESSION_DATA];
                }
                if (this.ValidatePageOnInitialization("CONFIGUREPROMOEXPIRATION", "CONFIGURE PROMO EXPIRATION", ref objSessionInfo, ref groupPermission, CommonPopup))
                {
                    //If user is not permitted, redirect to Login Page.
                    if (Session[GROUP_PERMISSION] != null)
                    {
                        groupPermission = (GroupPermissionInfo)Session[GROUP_PERMISSION];
                        if (!groupPermission.EDITCONFIGUREPROMOEXPIRATION)
                        {
                            btnSave.Visible = false;
                            btnCancel.Visible = false;
                            pnlPromoExpiration.Enabled = false;
                        }
                    }

                    if (IsPostBack)
                    {
                        foreach (var control in PersistedControls)
                        {
                            pnlPromoExpiration.Controls.Add(control);
                        }
                    }
                    else
                    {
                        Session[PersistedControlsSessionKey] = null;
                        LoadExpirationRules();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(PAGE_LOAD_METHOD, CONFIGURE_PBT_EXPIRATION, ex.Message);
            }
        }
        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }

        /// <summary>
        /// Handles the Click event of the btnSave control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        protected void btnSave_Click(object sender, EventArgs e)
        {
            //Save the Expiration Rule
            try
            {
                string error = string.Empty;
                var rules = pnlPromoExpiration.Controls.OfType<uc_PromoTransaction>().ToList();
                List<ExpirationRuleInfo> lstRuleInfo = new List<ExpirationRuleInfo>();
                foreach (uc_PromoTransaction rule in rules.Where(x => x.Visible == true))
                {
                    ExpirationRuleInfo ruleInfo = rule.SaveExpirationRule();
                    if(ruleInfo != null)
                    {
                        lstRuleInfo.Add(ruleInfo);
                    }                  
                }
                _manager = new ExpirationRulesBucketManager();
                long output = _manager.SaveExpirationTVP(lstRuleInfo, Convert.ToInt64(Session["LoginUserId"]));

                if (output <= 0)
                {
                    lblMessage.Text = "Error in saving Expiration Rule.";
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                }
                else
                {
                    lblMessage.Text = SAVE_SUCCESSFULL_MESSAGE;
                    lblMessage.ForeColor = System.Drawing.Color.Green;
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(SAVE_METHOD, CONFIGURE_PBT_EXPIRATION, ex.Message);
            }
        }

        /// <summary>
        /// Handles the Click event of the btnCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect(Request.RawUrl);
        }

        /// <summary>
        /// Loads the expiration rules.
        /// </summary>
        private void LoadExpirationRules()
        {
            try
            {
                PersistedControls = null;                
                IList<Control> controls = new List<Control>();
                _manager = new ExpirationRulesBucketManager();
                _transactionTypes = _manager.GetPromoDollarTransactionType();
                _promoDollarRules = _manager.GetPromoDollarExpirationRules();

                foreach (TransactionType transaction in _transactionTypes)
                {
                    uc_PromoTransaction ucPromoTransaction;
                    ucPromoTransaction = (uc_PromoTransaction)LoadControl(EXPIRATION_USER_CONTROL);
                    ucPromoTransaction.ID = transaction.TransactionTypeID.ToString();
                    ucPromoTransaction.TransactionTypeId = transaction.TransactionTypeID;
                    ucPromoTransaction.Active = false;
                    ucPromoTransaction.Enabled = true;
                    if (transaction.TransactionTypeName == EnumHelper.GetEnumDescription(CoreCommonEnums.TransactionTypeEnum.Adjustment))
                    {
                        ucPromoTransaction.TransactionType = Adjustment;
                    }
                    else if (transaction.TransactionTypeName == EnumHelper.GetEnumDescription(CoreCommonEnums.TransactionTypeEnum.NCEPOut))
                    {
                        ucPromoTransaction.TransactionType = NCEPOut;
                    }
                    else if (transaction.TransactionTypeName == EnumHelper.GetEnumDescription(CoreCommonEnums.TransactionTypeEnum.SpeedMediaAwards))
                    {
                        ucPromoTransaction.TransactionType = SpeedMediaAward;
                    }
                    else if (transaction.TransactionTypeName == EnumHelper.GetEnumDescription(CoreCommonEnums.TransactionTypeEnum.KioskAwards))
                    {
                        ucPromoTransaction.TransactionType = KioskAward;
                    }
                    else if (transaction.TransactionTypeName == EnumHelper.GetEnumDescription(CoreCommonEnums.TransactionTypeEnum.Other))
                    {
                        ucPromoTransaction.TransactionType = Other;
                        if (!groupPermission.EDITOTHERPROMOEXPIRATION)
                            ucPromoTransaction.Enabled = false;
                    }
                    else
                    {
                        ucPromoTransaction.TransactionType = transaction.TransactionTypeName;
                    }

                    if (_promoDollarRules != null && _promoDollarRules.Count > 0)
                    {
                        ExpirationRuleInfo expirationRule = _promoDollarRules.Where(x => x.ExpirationRuleTransactionTypeInfo.FirstOrDefault().TransactionTypeName.ToString() == transaction.TransactionTypeName.ToString()).FirstOrDefault();
                        if (expirationRule != null)
                        {
                            ucPromoTransaction.ExpirationRuleId = expirationRule.ExpirationRuleID.ToString();
                            if (expirationRule.RangeTimePeriodValue > 0)
                            {
                                ucPromoTransaction.GamingDays = expirationRule.RangeTimePeriodValue.ToString();                                
                                ucPromoTransaction.Active = true;
                            }                           
                        }
                        else
                        {
                            ucPromoTransaction.Visible = false;
                        }
                    }
                    pnlPromoExpiration.Controls.AddAt(pnlPromoExpiration.Controls.Count, ucPromoTransaction);
                    controls.Add(ucPromoTransaction);
                }
                PersistedControls = controls;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(LOAD_EXPIRATION_RULES, CONFIGURE_PBT_EXPIRATION, ex.Message);                
                lblMessage.Text = ERROR_LOADING_EXPIRATION_RULES;
                lblMessage.ForeColor = System.Drawing.Color.Red;
            }
        }

        #endregion
    }
}
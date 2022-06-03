using BUSINESS;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ATI.Loyalty.WebApp.UserControls
{
    /// <summary>
    /// User Control for Expiration Rule
    /// </summary>
    /// <seealso cref="System.Web.UI.UserControl" />
    public partial class uc_PromoTransaction : System.Web.UI.UserControl
    {
        #region Variable Declaration
        /// <summary>
        /// The manager
        /// </summary>
        ExpirationRulesBucketManager _manager;
        /// <summary>
        /// The error message
        /// </summary>
        private const string ERROR_MESSAGE = "Error while saving Expiration Rules";
        /// <summary>
        /// The error message
        /// </summary>
        private const string ERROR_MESSAGE_ZERO = "Gaming Days must be greater than 0";
        /// <summary>
        /// The save method
        /// </summary>
        private const string SAVE_METHOD = "SaveExpirationRule";
        /// <summary>
        /// The configure PBT expiration
        /// </summary>
        private const string CONFIGURE_PBT_EXPIRATION = "uc_PromoTransaction.ascx.cs";
        #endregion

        #region Variable Declaration
        /// <summary>
        /// The transaction type
        /// </summary>
        private string _transactionType;
        /// <summary>
        /// Gets or sets the type of the transaction.
        /// </summary>
        /// <value>
        /// The type of the transaction.
        /// </value>
        public string TransactionType
        {
            get { return _transactionType; }
            set { _transactionType = value; }
        }

        /// <summary>
        /// The transaction type identifier
        /// </summary>
        private long _transactionTypeId;
        /// <summary>
        /// Gets or sets the transaction type identifier.
        /// </summary>
        /// <value>
        /// The transaction type identifier.
        /// </value>
        public long TransactionTypeId
        {
            get { return _transactionTypeId; }
            set { _transactionTypeId = value; }
        }

        /// <summary>
        /// The gaming days
        /// </summary>
        private string _gamingDays;
        /// <summary>
        /// Gets or sets the gaming days.
        /// </summary>
        /// <value>
        /// The gaming days.
        /// </value>
        public string GamingDays
        {
            get { return _gamingDays; }
            set { _gamingDays = value; }
        }

        /// <summary>
        /// The active
        /// </summary>
        private bool _active;
        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="uc_PromoTransaction" /> is active.
        /// </summary>
        /// <value>
        ///   <c>true</c> if active; otherwise, <c>false</c>.
        /// </value>
        public bool Active
        {
            get { return _active; }
            set { _active = value; }
        }

        /// <summary>
        /// The expiration rule identifier
        /// </summary>
        private string _expirationRuleId;
        /// <summary>
        /// Gets or sets the expiration rule identifier.
        /// </summary>
        /// <value>
        /// The expiration rule identifier.
        /// </value>
        public string ExpirationRuleId
        {
            get { return _expirationRuleId; }
            set { _expirationRuleId = value; }
        }

        /// <summary>
        /// The disabled
        /// </summary>
        private bool _enabled;

        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="uc_PromoTransaction"/> is disabled.
        /// </summary>
        /// <value>
        ///   <c>true</c> if disabled; otherwise, <c>false</c>.
        /// </value>
        public bool Enabled
        {
            get { return _enabled; }
            set { _enabled = value; }
        }

        #endregion

        #region Method Declaration
        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {

            lblExpires.Text = TransactionType;
            txtGamingDay.Text = GamingDays;
            chkNoExpiration.Checked = !Active;
            chkNoExpiration.Enabled = Enabled;
            hdnTransactionTypeId.Value = TransactionTypeId.ToString();
            hdnExpirationRuleID.Value = ExpirationRuleId;
            EnableOrDisableGamingDay();
        }
        
        /// <summary>
        /// Enables the or disable gaming day.
        /// </summary>
        /// <param name="enable">if set to <c>true</c> [enable].</param>
        public void EnableOrDisableGamingDay()
        {
            if (chkNoExpiration.Checked)
            {
                hdnExpirationDay.Value = string.Empty;
                txtGamingDay.Text = string.Empty;
                txtGamingDay.Enabled = false;
            }
            else
            {
                hdnExpirationDay.Value = txtGamingDay.Text;
                txtGamingDay.Enabled = true;
            }
        }

        /// <summary>
        /// Saves the expiration rule.
        /// </summary>
        /// <param name="loginName">Name of the login.</param>
        /// <returns></returns>
        public ExpirationRuleInfo SaveExpirationRule()
        {
            try
            {
                long val = 0;

                Int64.TryParse(txtGamingDay.Text, out val);

                if (chkNoExpiration.Checked)
                {                   
                    txtGamingDay.Text = string.Empty;
                }
                EnableOrDisableGamingDay();

                ExpirationRuleInfo rule = new ExpirationRuleInfo();
                rule.ExpirationRuleID = ExpirationRuleId == string.Empty ? 0 : Convert.ToInt64(ExpirationRuleId);
                rule.ExpirationRuleName = string.Empty;
                rule.Active = !chkNoExpiration.Checked;
                rule.RangeTimePeriodValue = txtGamingDay.Text == string.Empty ? 0 : Convert.ToInt32(txtGamingDay.Text);
                
                List<ExpirationRuleTransactionTypeInfo> oneTransactionTypeInfo = new List<ExpirationRuleTransactionTypeInfo>();
                oneTransactionTypeInfo.Add(new ExpirationRuleTransactionTypeInfo() { TransactionTypeName = TransactionType});
                rule.ExpirationRuleTransactionTypeInfo = oneTransactionTypeInfo;
                return rule;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(SAVE_METHOD, CONFIGURE_PBT_EXPIRATION, ex.Message);
                return null;
            }

        }
        #endregion

    }
}
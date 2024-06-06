using BUSINESS.Manager;
using Entity;
using ATI.Loyalty.Common.Business.System.Configuration;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using Infragistics.Web.UI.GridControls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.WebApp.CommonBase;

namespace ATI.Loyalty.WebApp
{
    public partial class UserTransactionLog :BasePage
    {
        #region Variables
        SessionInfo objSessionInfo;
        GroupPermissionInfo groupPermission = null;

        private List<UserTransactionLogs> UserTransactionDataSetViewState
        {
            get => (List<UserTransactionLogs>)Session["UserTransactionDataSet"];
            set => Session["UserTransactionDataSet"] = value;
        }
        private enum DateFilter
        {
            /// <summary>
            /// All
            /// </summary>
            All = 0,
            /// <summary>
            /// The today
            /// </summary>
            Today = 1,
            /// <summary>
            /// The past week
            /// </summary>
            PastWeek = 2,
            /// <summary>
            /// The past month
            /// </summary>
            PastMonth = 3,
            /// <summary>
            /// The past two months
            /// </summary>
            PastTwoMonths = 4,
            /// <summary>
            /// The past six months
            /// </summary>
            PastSixMonths = 5,
            /// <summary>
            /// The past year
            /// </summary>
            PastYear = 6,
            /// <summary>
            /// The custom
            /// </summary>
            Custom = 7
        }

        /// <summary>
        /// The user transaction log manager
        /// </summary>
        UserTransactionLogManager _userTransactionLogManager = new UserTransactionLogManager();

        /// <summary>
        /// The suggestion list
        /// </summary>
        protected StringBuilder SuggestionList = new StringBuilder();

        #endregion

        #region Page Events
        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {

            if (this.ValidatePageOnInitialization("VIEWUSERTRANSACTIONLOG", "User Transaction Log", ref objSessionInfo, ref groupPermission, CommonPopup))
            {
                if (!IsPostBack)
                {
                    dvStartDate.Visible = false;
                    dvEndDate.Visible = false;
                    BindDateRange();
                    BindProperty();
                    // Session["UserTransactionDataSet"] = null;
                    // this.whdgUserTransaction.DataSource = Session["UserTransactionDataSet"];
                    UserTransactionDataSetViewState = null;
                    this.whdgUserTransaction.DataSource = UserTransactionDataSetViewState;
                }
                BindUserID();
            }
        }
        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }



        /// <summary>
        /// Binds the user identifier.
        /// </summary>
        private void BindUserID()
        {
            var lstTransactionLog = _userTransactionLogManager.GetUsersId();
            foreach (var item in lstTransactionLog)
            {
                SuggestionList.Append("\"" + item + "\"");
                SuggestionList.Append(",");
            }
        }

        /// <summary>
        /// Handles the Click event of the btnClear control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnClear_Click(object sender, EventArgs e)
        {
            txtUserID.Text = string.Empty;
            ddlDateRange.SelectedIndex = 0;
            ddlPropCode.SelectedIndex = -1;
            txtEndDateFilter.Text = string.Empty;
            txtStartDateFilter.Text = string.Empty;
            lblErrorMsg.Text = string.Empty;

            dvStartDate.Visible = false;
            dvEndDate.Visible = false;

            whdgUserTransaction.RefreshBehaviors();
            whdgUserTransaction.Rows.Clear();
            //Session["UserTransactionDataSet"] = null;
            UserTransactionDataSetViewState = null;
            whdgUserTransaction.GridView.Behaviors.Filtering.ClearBehaviorColumnInfo();
            whdgUserTransaction.DataSource = new List<UserTransactionLogs>(); // Bind to an empty list
            whdgUserTransaction.DataBind();
            whdgUserTransaction.EmptyRowsTemplate = new CustomNoRowsTemplate();
        }

        private void BindProperty()
        {
            //BindProperty
            PropertyManager propertyManager = new PropertyManager();
            List<ATI.Loyalty.Common.Shared.Property> lstProperty = new List<ATI.Loyalty.Common.Shared.Property>();
            lstProperty = propertyManager.GetAllProperties(true);
            lstProperty.OrderBy(x => x.PropertyName).ToList();
            lstProperty.Insert(0, new ATI.Loyalty.Common.Shared.Property { PropertyID = -1, PropertyName = "--Select Property--" });
            ddlPropCode.DataSource = lstProperty;
            ddlPropCode.DataTextField = "PropertyName";
            ddlPropCode.DataValueField = "PropertyID";
            ddlPropCode.DataBind();
        }
        /// <summary>
        /// Handles the Click event of the btnSearch control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            lblErrorMsg.Text = string.Empty;
            if (!string.IsNullOrEmpty(txtUserID.Text))
            {
                whdgUserTransaction.RefreshBehaviors();
                whdgUserTransaction.Rows.Clear();
                //Session["UserTransactionDataSet"] = null;
                UserTransactionDataSetViewState = null;
                whdgUserTransaction.GridView.Behaviors.Filtering.ClearBehaviorColumnInfo();
                whdgUserTransaction.DataSource = new List<UserTransactionLogs>();
                whdgUserTransaction.DataBind();
                whdgUserTransaction.EmptyRowsTemplate = new CustomNoRowsTemplate();

                BindTransactionDataGrid();
            }
            else
            {
                lblErrorMsg.Text = "Please Enter User ID";
            }
        }

        /// <summary>
        /// Handles the SelectedIndexChanged event of the ddlDateRange control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void ddlDateRange_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlDateRange.SelectedValue.ToString() == ((int)DateFilter.Custom).ToString())
            {
                dvStartDate.Visible = dvEndDate.Visible = true;
            }
            else
            {
                dvStartDate.Visible = dvEndDate.Visible = false;
            }
        }

        /// <summary>
        /// Handles the PageIndexChanged event of the whdgUserTransaction control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="PagingEventArgs"/> instance containing the event data.</param>
        protected void whdgUserTransaction_PageIndexChanged(object sender, PagingEventArgs e)
        {
            whdgUserTransaction.DataSource = UserTransactionDataSetViewState; // Session["UserTransactionDataSet"];
        }

        /// <summary>
        /// Handles the DataFiltering event of the whdgUserTransaction control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="FilteringEventArgs"/> instance containing the event data.</param>
        protected void whdgUserTransaction_DataFiltering(object sender, FilteringEventArgs e)
        {
            whdgUserTransaction.DataSource = UserTransactionDataSetViewState; //Session["UserTransactionDataSet"];
        }

        /// <summary>
        /// Handles the ColumnSorted event of the whdgUserTransaction control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="SortingEventArgs"/> instance containing the event data.</param>
        protected void whdgUserTransaction_ColumnSorted(object sender, SortingEventArgs e)
        {
            whdgUserTransaction.DataSource = UserTransactionDataSetViewState; //Session["UserTransactionDataSet"];
        }

        /// <summary>
        /// Handles the RowIslandsPopulating event of the whdgUserTransaction control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="ContainerRowCancelEventArgs"/> instance containing the event data.</param>
        void whdgUserTransaction_RowIslandsPopulating(object sender, ContainerRowCancelEventArgs e)
        {
            e.Cancel = true;

            UserTransactionLogs sp = (((Infragistics.Web.UI.Framework.Data.ListNode)e.Row.DataItem)).Item as UserTransactionLogs;
            string TransactionType = sp.Transaction;
            sp.Transactions = _userTransactionLogManager.GetTransactionLog(null, null, null, null, sp.UserTransactionLogId)[0].Transactions;
            if (TransactionType == GlobalConstants.PLAYER_IDENTIFICATION_ADD || TransactionType == GlobalConstants.PLAYER_IDENTIFICATION_UPDATE || TransactionType == GlobalConstants.PLAYER_IDENTIFICATION_DELETE)
            {
                string decryptionKey = StaticGlobalInfo.objConfigInfo.EncryptionKey;
                if (sp.Transactions[0].From != GlobalConstants.NONE)
                {
                    sp.Transactions[0].From = ATI.Loyalty.Common.Shared.Utilities.EncryptionUtil.DecryptIdentificationNumber(sp.Transactions[0].From, decryptionKey);
                }
                if (sp.Transactions[0].To != GlobalConstants.NONE)
                {
                    sp.Transactions[0].To = ATI.Loyalty.Common.Shared.Utilities.EncryptionUtil.DecryptIdentificationNumber(sp.Transactions[0].To, decryptionKey);
                }
            }

            decimal fromValue;
            decimal toValue;

            if (Decimal.TryParse(sp.Transactions[0].From, out fromValue))
            {
                sp.Transactions[0].From = Math.Round(fromValue, 2).ToString();
            }

            if (Decimal.TryParse(sp.Transactions[0].To, out toValue))
            {
                sp.Transactions[0].To = Math.Round(toValue, 2).ToString();
            }

            ContainerGrid child = new ContainerGrid();
            child.InitializeRow += new InitializeRowEventHandler(child_InitializeRow);
            e.Row.RowIslands.Add(child);
            child.DataSource = sp.Transactions;

            child.DataBind();
        }

        /// <summary>
        /// Raises the <see cref="E:System.Web.UI.Control.Init" /> event to initialize the page.
        /// </summary>
        /// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data.</param>
        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);

            this.whdgUserTransaction.RowIslandsPopulating += new ContainerRowCancelEventHandler(whdgUserTransaction_RowIslandsPopulating);

            this.whdgUserTransaction.DataSource = UserTransactionDataSetViewState; // Session["UserTransactionDataSet"];
        }
        #endregion

        #region Methods

        /// <summary>
        /// Binds the date range.
        /// </summary>
        private void BindDateRange()
        {
            // Bind DateFilter to the date range combo box by converting it into a Dictionay<int,string>
            // To get the value, it takes the string representation of the enum and splits it at every capital letter
            ddlDateRange.DataSource = Enum.GetValues(typeof(DateFilter))
                                                    .Cast<DateFilter>()
                                                    .ToDictionary(i => (int)i, i => string.Concat(i.ToString().Select(x => Char.IsUpper(x) ? " " + x : x.ToString())));
            ddlDateRange.DataTextField = "Value";
            ddlDateRange.DataValueField = "Key";
            ddlDateRange.DataBind();
            var li = new ListItem { Text = "Select", Value = "-1" };
            ddlDateRange.Items.Insert(0, li);
            ddlDateRange.SelectedIndex = -1;
        }

        /// <summary>
        /// Binds the transaction data grid.
        /// </summary>
        private void BindTransactionDataGrid()
        {
            lblErrorMsg.Text = string.Empty;
            whdgUserTransaction.EmptyRowsTemplate = new CustomEmptyRowsTemplate();

            if (!IsValidForm())
            {
                return;
            }
            string CorpPropCode = null;
            if (ddlPropCode.SelectedIndex > 0)
                CorpPropCode = ddlPropCode.SelectedValue;

            DateTime? fromDate = null, toDate = DateTime.Now;

            switch (Convert.ToInt32(ddlDateRange.SelectedValue))
            {
                case (int)DateFilter.Today:
                    fromDate = DateTime.Now;
                    break;
                case (int)DateFilter.PastWeek:
                    fromDate = DateTime.Now.AddDays(-7);
                    break;
                case (int)DateFilter.PastMonth:
                    fromDate = DateTime.Now.AddMonths(-1);
                    break;
                case (int)DateFilter.PastTwoMonths:
                    fromDate = DateTime.Now.AddMonths(-2);
                    break;
                case (int)DateFilter.PastSixMonths:
                    fromDate = DateTime.Now.AddMonths(-6);
                    break;
                case (int)DateFilter.PastYear:
                    fromDate = DateTime.Now.AddYears(-1);
                    break;
                case (int)DateFilter.Custom:
                    fromDate = Convert.ToDateTime(txtStartDateFilter.Text);
                    toDate = Convert.ToDateTime(txtEndDateFilter.Text);
                    break;
                default:
                    fromDate = null;
                    toDate = null;
                    break;
            }

            try
            {
                this.whdgUserTransaction.RowIslandsPopulating += new ContainerRowCancelEventHandler(whdgUserTransaction_RowIslandsPopulating);

                //Session["UserTransactionDataSet"]=
                UserTransactionDataSetViewState = _userTransactionLogManager.GetTransactionLog(txtUserID.Text, CorpPropCode, fromDate, toDate, null);

                whdgUserTransaction.Rows.Clear();
                whdgUserTransaction.GridView.Behaviors.Filtering.ClearBehaviorColumnInfo();
                whdgUserTransaction.DataSource = new List<UserTransactionLogs>(); // Bind to an empty list
                whdgUserTransaction.DataBind();
                whdgUserTransaction.EmptyRowsTemplate = new CustomNoRowsTemplate();

                whdgUserTransaction.DataSource = UserTransactionDataSetViewState; //Session["UserTransactionDataSet"];
                whdgUserTransaction.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindTransactionDataGrid", "UserTransactionLog_Popup", ex.Message);
            }
        }

        /// <summary>
        /// Handles the InitializeRow event of the child control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RowEventArgs"/> instance containing the event data.</param>
        void child_InitializeRow(object sender, RowEventArgs e)
        {
            e.Row.Items[0].Column.Header.Text = "Value Before";
            e.Row.Items[1].Column.Header.Text = "Value After";
            e.Row.Items[2].Column.Header.Text = "Approved By";

        }

        #endregion

        #region Validations

        /// <summary>
        /// Determines whether [is valid form].
        /// </summary>
        /// <returns>
        ///   <c>true</c> if [is valid form]; otherwise, <c>false</c>.
        /// </returns>
        private bool IsValidForm()
        {
            if (ddlDateRange.SelectedValue.ToString() == ((int)DateFilter.Custom).ToString())
            {
                if (IsValidDateTime(txtStartDateFilter, "Start Date"))
                {
                    return false;
                }
                if (IsValidDateTime(txtEndDateFilter, "End Date"))
                {
                    return false;
                }
            }

            return true;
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
                lblErrorMsg.Text = "Value in " + msg + " is invalid";
                return true;
            }
            return false;
        }

        #endregion

        #region Custom Empty Row Templates
        /// <summary>
        /// 
        /// </summary>
        /// <seealso cref="System.Web.UI.ITemplate" />
        private class CustomEmptyRowsTemplate : ITemplate
        {
            /// <summary>
            /// When implemented by a class, defines the <see cref="T:System.Web.UI.Control" /> object that child controls and templates belong to. These child controls are in turn defined within an inline template.
            /// </summary>
            /// <param name="container">The <see cref="T:System.Web.UI.Control" /> object to contain the instances of controls from the inline template.</param>
            public void InstantiateIn(Control container)
            {
                Label label1 = new Label();
                label1.Text = "No records found";
                label1.ID = "EmptyRowLabel1";
                container.Controls.Add(label1);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <seealso cref="System.Web.UI.ITemplate" />
        private class CustomNoRowsTemplate : ITemplate
        {
            /// <summary>
            /// When implemented by a class, defines the <see cref="T:System.Web.UI.Control" /> object that child controls and templates belong to. These child controls are in turn defined within an inline template.
            /// </summary>
            /// <param name="container">The <see cref="T:System.Web.UI.Control" /> object to contain the instances of controls from the inline template.</param>
            public void InstantiateIn(Control container)
            {
                Label label1 = new Label();
                label1.Text = "";
                label1.ID = "CustomNoRowsTemplateLabel";
                container.Controls.Add(label1);
            }
        }
        #endregion        

    }
}
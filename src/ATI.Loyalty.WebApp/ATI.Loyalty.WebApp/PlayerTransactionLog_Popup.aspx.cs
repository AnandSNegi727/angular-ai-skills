using System;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.Entity;
using Entity;
using Infragistics.Web.UI.GridControls;

namespace ATI.Loyalty.WebApp
{
    public partial class PlayerTransactionLog_Popup : BasePage
    {
        #region Variables

        PlayerTransactionLogManager _objPlayerTransactionLogManager = new PlayerTransactionLogManager();
        SessionInfo _objSessionInfo = new SessionInfo();
        long _playerId;
        private GroupPermissionInfo objGroupPermission;
        #endregion

        #region Events

        protected void Page_Load(object sender, EventArgs e)
        {
            if (this.ValidatePageOnInitialization("VIEWPLAYERTRANSACTIONLOG", "PLAYER TRANSACTION LOG", ref _objSessionInfo, ref objGroupPermission, CommonPopup))
            {
                if (!IsPostBack)
                {
                    Session["PlayerTransactionDataSet"] = null;
                    this.grdPlayerTransactionLogs.DataSource = Session["PlayerTransactionDataSet"];
                    BindGridTransactionLog();
                }
            }
        }

        protected void grdPlayerTransactionLogs_PageIndexChanged(object sender, PagingEventArgs e)
        {
            this.grdPlayerTransactionLogs.DataSource = Session["PlayerTransactionDataSet"];
        }

        protected void grdPlayerTransactionLogs_DataFiltering(object sender, FilteringEventArgs e)
        {
            this.grdPlayerTransactionLogs.DataSource = Session["PlayerTransactionDataSet"];
        }

        protected void grdPlayerTransactionLogs_ColumnSorted(object sender, SortingEventArgs e)
        {
            this.grdPlayerTransactionLogs.DataSource = Session["PlayerTransactionDataSet"];
        }

        void child_InitializeRow(object sender, RowEventArgs e)
        {
            e.Row.Items[0].Column.Header.Text = "Value Before";
            e.Row.Items[1].Column.Header.Text = "Value After";
            e.Row.Items[2].Column.Header.Text = "Approved By";
            e.Row.Items[0].Tooltip = e.Row.Items[0].Text;
            e.Row.Items[1].Tooltip = e.Row.Items[1].Text;
            e.Row.Items[2].Tooltip = e.Row.Items[2].Text;
        }

        void grdPlayerTransactionLogs_RowIslandsPopulating(object sender, ContainerRowCancelEventArgs e)
        {
            e.Cancel = true;
            _playerId = Convert.ToInt64(Session[GlobalConstants.PLAYERID].ToString());
            PlayerTransactionLogs sp = (((Infragistics.Web.UI.Framework.Data.ListNode)e.Row.DataItem)).Item as PlayerTransactionLogs;
            string TransactionType = sp.Transaction;
            sp.Transactions = _objPlayerTransactionLogManager.GetTransactionLog(_playerId, sp.UserTransactionLogId)[0].Transactions;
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
            ContainerGrid child = new ContainerGrid();
            child.InitializeRow += new InitializeRowEventHandler(child_InitializeRow);
            e.Row.RowIslands.Add(child);
            child.DataSource = sp.Transactions;
            child.DataBind();
        }

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            this.grdPlayerTransactionLogs.RowIslandsPopulating += new ContainerRowCancelEventHandler(grdPlayerTransactionLogs_RowIslandsPopulating);
            this.grdPlayerTransactionLogs.DataSource = Session["PlayerTransactionDataSet"];
        }
        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }

        #endregion

        #region Methods
        private void BindGridTransactionLog()
        {
            if (Session["PlayerId"] != null)
            {
                _playerId = Convert.ToInt64(Session["PlayerId"].ToString());
                BindGridTransactionLog(_playerId);
            }
        }

        private void BindGridTransactionLog(long playerId)
        {
            try
            {
                var lstTransactionLog = _objPlayerTransactionLogManager.GetTransactionLog(playerId, null);
                Session["PlayerTransactionDataSet"] = lstTransactionLog;

                grdPlayerTransactionLogs.DataSource = Session["PlayerTransactionDataSet"];
                grdPlayerTransactionLogs.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindGridTransactionLog", "PlayerTransactionLog_Popup", ex.Message);
            }
        }
        
        #endregion
    }
}
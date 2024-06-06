using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using BUSINESS.DAL;
using Entity;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.Common.Shared;

namespace ATI.Loyalty.WebApp
{
    public partial class ManageOutboundTransactionDetail : BasePage
    {

        #region Constants

        private const string USER_SEESION_DATA = "UserSessionData";
        private const string GROUPPERMISSIONS = "GROUPPERMISSIONS";
        private const string OUTBOUND = "Outbound";
        #endregion
        SessionInfo objGetSessionInfo;
        GroupPermissionInfo objGroupPermission;
        TransactionDAL dal = new TransactionDAL();

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                objGetSessionInfo = new SessionInfo();

                if (Session[USER_SEESION_DATA] != null)
                {
                    objGetSessionInfo = (SessionInfo)Session[USER_SEESION_DATA];
                }

                if (Session[GROUPPERMISSIONS] != null)
                {
                    objGroupPermission = (GroupPermissionInfo)Session[GROUPPERMISSIONS];
                }

                if (this.ValidatePageOnInitialization("MANAGETRANSACTIONDETAIL", "MANAGE TRANSACTION DETAIL", ref objGetSessionInfo, ref objGroupPermission, CommonPopup))
                {

                    if (!IsPostBack)
                    {
                        hidActiveFilter.Value = ActiveFilter.Active.ToString();
                        SearchOutboundTransactions();
                        hidTabName.Value = OUTBOUND;
                        DisplayTab();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("Page_Load", "ManageOutboundTransactionDetail", ex.Message);
            }

            lblMessage.Text = "";
        }
        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }

        #region display
        private void SearchOutboundTransactions()
        {
            try
            {
                List<OutboundTransaction> list = dal.GetOutboundTransactionList(null);
                if (txtFilter.Text != "") list = list.FindAll(x => x.Name.ToLower().Contains(txtFilter.Text.ToLower()));
                
                switch ((ActiveFilter)Enum.Parse(typeof(ActiveFilter), hidActiveFilter.Value.ToString()))
                {
                    case ActiveFilter.Active:
                        list = list.FindAll(x => x.Active);
                        ddlStatus.SelectedValue = ActiveFilter.Active.ToString();
                        break;
                    case ActiveFilter.Inactive:
                        list = list.FindAll(x => !x.Active);
                        ddlStatus.SelectedValue = ActiveFilter.Inactive.ToString();
                        break;
                    case ActiveFilter.All:
                        ddlStatus.SelectedValue = ActiveFilter.All.ToString();
                        break;
                }
                lstOutboundTransactions.DataSource = list;
                lstOutboundTransactions.DataTextField = "Name";
                lstOutboundTransactions.DataValueField = "ID";
                lstOutboundTransactions.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("SearchOutboundTransactions", "ManageTransactionDetail", ex.Message);
            }

            ResetOutboundTransaction();
            btnSave.Visible = false;
        }

        private void ResetOutboundTransaction()
        {
            hidID.Value = "-1";
            txtOutboundTransaction.Text = string.Empty;
            txtTimeToLive.Text = string.Empty;
        }

        protected void lstOutboundTransactions_SelectedIndexChanged(object sender, EventArgs e)
        {
            DisplayOutboundTransaction(Convert.ToInt64(lstOutboundTransactions.SelectedValue));
            btnSave.Visible = true;
        }

        private void DisplayOutboundTransaction(long outboundTransactionId)
        {
            ResetOutboundTransaction();
            OutboundTransaction one = dal.GetOutboundTransactionList(outboundTransactionId)[0];
            hidID.Value = outboundTransactionId.ToString();

            txtOutboundTransaction.Text = one.Name;
            txtTimeToLive.Text = one.TimeToLive.ToString();
        }
        #endregion display

        #region validation
        private bool IsRequired(TextBox one, string Msg)
        {
            if (one.Text == "")
            {
                lblMessage.Text = $"{Msg} {Localize("IS_REQ")}";
                return true;
            }
            else
            {
                return false;
            }
        }
        private bool IsInvalidInt(TextBox one, string Msg)
        {
            int tmp;
            if (!int.TryParse(one.Text, out tmp))
            {
                lblMessage.Text = $"{Msg} {Localize("IS_INVALID")}";
                return true;
            }
            else
            {
                if (tmp < 0)
                {
                    lblMessage.Text = $"{Msg} {Localize("IS_INVALID")}";
                    return true;
                }
                return false;
            }
        }

        private bool ValidOutboundTransaction()
        {
            if (IsRequired(txtOutboundTransaction, Localize("OUTBOUND_TRANS"))) return false;
            if (IsInvalidInt(txtTimeToLive, Localize("TIME_TO_LIVE_IN_MS"))) return false;

            return true;
        }
        #endregion validation

        #region tabs       

       

        private void DisplayTab()
        {
            pnlInbound.Visible = false;
            pnlOutbound.Visible = false;          
           

            switch (hidTabName.Value)
            {                
                case OUTBOUND:
                    pnlOutbound.Visible = true;                   
                    break;
            }
        }
        #endregion tabs

        #region filter
        enum ActiveFilter { Active, Inactive, All }
        protected void btnApplyFilter_Click(object sender, ImageClickEventArgs e)
        {
            ApplyListBoxFilter();
        }

        private void ApplyListBoxFilter()
        {
            SearchOutboundTransactions();
        }

        protected void DdlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            hidActiveFilter.Value = string.Empty;
            if (ddlStatus.SelectedValue.Equals(ActiveFilter.Active.ToString()))
            {
                hidActiveFilter.Value = ActiveFilter.Active.ToString();
            }
            else if (ddlStatus.SelectedValue.Equals(ActiveFilter.Inactive.ToString()))
            {
                hidActiveFilter.Value = ActiveFilter.Inactive.ToString();
            }
            else
            {
                hidActiveFilter.Value = ActiveFilter.All.ToString();
            }
            ApplyListBoxFilter();
        }
        
        #endregion filter

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (ValidOutboundTransaction())
            {
                long ID = Convert.ToInt64(hidID.Value);
                long numSaved = dal.UpdateOutboundTransaction(ID, txtOutboundTransaction.Text, Convert.ToInt32(txtTimeToLive.Text));

                SearchOutboundTransactions();

                if (numSaved > 0)
                {
                    lstOutboundTransactions.SelectedValue = ID.ToString();
                    lstOutboundTransactions_SelectedIndexChanged(null, null);
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                    lblMessage.Text = Localize("OUTBOUND_UPDATED");
                }
                else
                {
                    lstOutboundTransactions.SelectedIndex = -1;
                    ResetOutboundTransaction();
                    lblMessage.ForeColor = System.Drawing.Color.Green;
                    lblMessage.Text = Localize("ERROR_OUTBOUND_UPDATED");
                }
            }
			else
			{
                lblMessage.ForeColor = System.Drawing.Color.Red;
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            lstOutboundTransactions.SelectedIndex = -1;
            ResetOutboundTransaction();
            hidID.Value = "-1";
            btnSave.Visible = false;
        }
    }
}
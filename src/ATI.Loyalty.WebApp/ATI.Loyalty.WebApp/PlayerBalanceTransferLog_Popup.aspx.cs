using BUSINESS.Manager;
using Entity;
using ATI.Loyalty.CMSBalance;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using Infragistics.Web.UI.GridControls;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ATI.Loyalty.WebApp
{
    public partial class PlayerBalanceTransferLog_Popup : System.Web.UI.Page
    {

        #region Variables
        BalanceTransferLogManager objBalanceTransferLogManager = new BalanceTransferLogManager();
        string connString1 = ConfigurationManager.ConnectionStrings["LoyaltyConnString"].ConnectionString;
        #endregion

        #region Events

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                GroupPermissionInfo ObjGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                if (ObjGroupPermission != null)
                {
                    btnReconsile.Enabled = ObjGroupPermission.RECONCILEPLAYERBALANCE;
                }
                BindGridTransferLog();
                lblReconcileMsg.Text = string.Empty;
            }

        }

        protected void grdPlayerBalanceTrasferLogs_DataFiltering(object sender, FilteringEventArgs e)
        {
            this.grdPlayerBalanceTrasferLogs.DataSource = Session["PlayerBalanceTransferDataSet"];
        }

        protected void grdPlayerBalanceTrasferLogs_ColumnSorted(object sender, SortingEventArgs e)
        {
            this.grdPlayerBalanceTrasferLogs.DataSource = Session["PlayerBalanceTransferDataSet"];
        }

        protected void grdPlayerBalanceTrasferLogs_PageIndexChanged(object sender, PagingEventArgs e)
        {
            this.grdPlayerBalanceTrasferLogs.DataSource = Session["PlayerBalanceTransferDataSet"];
        }

        //protected void whdgBandPlayerBalanceTransferLog_ColumnSorted(object sender, SortingEventArgs e)
        //{
        //    this.grdPlayerBalanceTrasferLogs.DataSource = Session["PlayerBalanceTransferDataSet"];
        //}

        //protected void whdgBandPlayerBalanceTransferLog_DataFiltering(object sender, FilteringEventArgs e)
        //{
        //    this.grdPlayerBalanceTrasferLogs.DataSource = Session["PlayerBalanceTransferDataSet"];
        //}

        protected void whdgBandPlayerBalanceTransferLog_PageIndexChanged(object sender, PagingEventArgs e)
        {
            this.grdPlayerBalanceTrasferLogs.DataSource = Session["PlayerBalanceTransferDataSet"];
        }


        #endregion

        #region Methods

        private void BindGridTransferLog()
        {
            if (Session["str_UniversalPlayerID"] != null)
            {
                BalanceTransferLogDetails objBalanceTransferLogDetails = new BalanceTransferLogDetails();
                objBalanceTransferLogDetails.UniversalPlayerId = Session["str_UniversalPlayerID"].ToString();
                BindGridPlayerTransferLog(objBalanceTransferLogDetails);
            }
        }

        private void BindGridPlayerTransferLog(BalanceTransferLogDetails obj)
        {
            try
            {
                var lstTransactionLog = objBalanceTransferLogManager.GetBalanceTransferLog(obj);
                Session["PlayerBalanceTransferDataSet"] = lstTransactionLog;
                grdPlayerBalanceTrasferLogs.DataSource = Session["PlayerBalanceTransferDataSet"];
                grdPlayerBalanceTrasferLogs.DataBind();
                GetAllProperty();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindGridBalanceTransfer", "PlayerBalanceTransferLog_Popup", ex.Message);
            }
        }
        private void GetAllProperty()
        {

            Dictionary<long, string> objDictionary = new Dictionary<long, string>();

            try
            {
                long playerId = Convert.ToInt32(Session["PlayerId"]);
                List<LocalizedProperty> lstProperty = objBalanceTransferLogManager.GetPlayerLocalizedProperties(playerId);

                foreach (var item in lstProperty.OrderBy(x => x.PropertyName))
                {
                    objDictionary.Add(item.PropertyId, item.PropertyName);
                }

                ddlProperty.DataTextField = "Value";
                ddlProperty.DataValueField = "Key";
                ddlProperty.DataSource = objDictionary;
                ddlProperty.DataBind();
                var li = new ListItem { Text = "Select One", Value = "-1" };
                ddlProperty.Items.Insert(0, li);
                ddlProperty.SelectedIndex = 0;

            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindProperty", "PlayerBalanceTransferLog", ex.Message);
            }
        }
        protected void btnReconsile_Click(object sender, EventArgs e)
        {
            try
            {
                lblReconcileMsg.Text = string.Empty;
                if (ddlProperty.SelectedValue != "-1")
                {
                    SessionInfo objGetSessionInfo = new SessionInfo();

                    if (Session["UserSessionData"] != null)
                    {
                        objGetSessionInfo = (SessionInfo)Session["UserSessionData"];

                        PlayerCMSBalance cmsBalance = new PlayerCMSBalance(connString1, "Loyalty WebApp", objGetSessionInfo.LoginName);
                        if (Session["str_UniversalPlayerID"] != null)
                        {
                            var response = cmsBalance.ConsolidatePlayerBalances(Session["str_UniversalPlayerID"].ToString(), Convert.ToInt64(ddlProperty.SelectedValue));
                            lblReconcileMsg.Text = response.Message;
                            BindGridTransferLog();
                        }
                        ddlProperty.SelectedIndex = 0;
                    }
                }
                else
                {
                    lblReconcileMsg.Text = "Please select property.";
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnReconsile_Click", "PlayerBalanceTransferLog", ex.Message);
                lblReconcileMsg.Text = "Something went wrong. Please try again.";
            }
        }

        public void BindGrid()
        {
            try
            {
                SessionInfo objGetSessionInfo = new SessionInfo();

                if (Session["UserSessionData"] != null)
                {
                    objGetSessionInfo = (SessionInfo)Session["UserSessionData"];

                    PlayerCMSBalance cmsBalance = new PlayerCMSBalance(connString1, "Loyalty WebApp", objGetSessionInfo.LoginName);
                    if (Session["str_UniversalPlayerID"] != null)
                    {
                        var response = cmsBalance.GetCustomerBalancesList(Session["str_UniversalPlayerID"].ToString());
                        if (response != null)
                        {
                            grdPlayerBalanceProperty.DataSource = response;
                            grdPlayerBalanceProperty.DataBind();

                            if (response.Count > 0)
                            {
                                totalSlotBalance.Text = response.Sum(X => X.SlotBalance).ToString("N0");
                                totalTableBalance.Text = response.Sum(X => X.TableBalance).ToString("N0");
                                totalBalance.Text = response.Sum(X => X.TotalBalance).ToString("N0");
                            }
                        }
                    }
                }
            }

            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindGrid()", "PlayerBalanceTransferLog", ex.Message);
                lblReconcileMsg.Text = "Something went wrong. Please try again.";

            }
        }
        protected void ddlProperty_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblReconcileMsg.Text = string.Empty;
        }

        #endregion

        protected void btnBalanceByProperty_Click(object sender, EventArgs e)
        {
            divReconsile.Visible = false;
            divBalanceProperty.Visible = true;
            BindGrid();
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            divBalanceProperty.Visible = false;
            divReconsile.Visible = true;
        }

        protected void grdPlayerBalanceProperty_DataFiltering(object sender, FilteringEventArgs e)
        {
            BindGrid();

        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.WebApp.BUSINESS;
using ATI.Loyalty.WebApp.Business;
using System.Data;
using System.Configuration;
using ATI.Loyalty.Common.Utility.Utilities;
using ATI.Loyalty.WebApp.Entity;
using Infragistics.Web.UI.GridControls;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Resources;

namespace ATI.Loyalty.WebApp
{
    public partial class DashBoardCashbackEarnings : System.Web.UI.Page
    {
        private const int PAGE_SIZE = 20;
        private const string TRANSACTION_DATE = "TransactionDate";
        private const string EARNED = "Earned";
        private const string STOP_PARENT = "StopParent";
        private const string STOP_PARENT_METHOD = "StopParent();";

        GroupPermissionInfo _objGroupPermission;
        #region Event
        protected void whdgCashBackEarnings_InitializeBand(object sender, BandEventArgs e)
        {
            BoundDataField headercolumn;
            if (Session["GROUPPERMISSIONS"] != null)
            {
                _objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
            }

            if (_objGroupPermission.VIEWEARNINGDETAIL)
            {
                if (e.Band.Key == "TransDate")
                {
                    headercolumn = (BoundDataField)e.Band.Columns.FromKey("FlexRuleName");
                    headercolumn.Hidden = false;
                }
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                try
                {
                    if (Session["PlayerId"] != null)
                    {
                        long PlayerId = Convert.ToInt64(Session["PlayerId"]);
                        int top = PAGE_SIZE * GlobalConstants.PAGE_COUNT;
                        int skip = GlobalConstants.MAGIC_NUMBER_ZERO;
                        BindDataGrid(PlayerId, top, skip, false);
                    }
                }
                catch (Exception ex)
                {
                    ErrorLoggerDAL.ErrorLog("Page_Load", "DashBoardCashbackEarnings", ex.Message);
                }
            }
        }

        protected void btnViewDetails_Click(object sender, EventArgs e)
        {
            CashbackEarningsManager objCashbackEarningsManager = new CashbackEarningsManager();

            long pointRedeemDetailID = 0;
            long.TryParse(hdnPointRedeemDatailID.Value.ToString(), out pointRedeemDetailID);

            DataSet ds = objCashbackEarningsManager.GetDashBoardCashBackRedeemDetailPlayerWise(pointRedeemDetailID);

            if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                DataRow redemptionDetail = ds.Tables[0].Rows[0];
                txtTransactionDate.Text = redemptionDetail["TransactionDate"].ToString();
                txtGamingDate.Text = redemptionDetail["GamingDate"].ToString();
                txtRedeemedAmount.Text = redemptionDetail["RedeemAmount"].ToString();
                txtPropertyName.Text = redemptionDetail["PropertyName"].ToString();
                txtOutlet.Text = redemptionDetail["OutletName"].ToString();
                txtBucketView.Text = redemptionDetail["BucketView"].ToString();
                txtCompName.Text = redemptionDetail["CompName"].ToString();
                txtCompMemo.Text = redemptionDetail["CompMemo"].ToString();
                txtCompDescription.Text = redemptionDetail["CompDesc"].ToString();
            }
            wdCompDetails.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
        }
        #endregion

        #region GRID EVENTS

        protected void whdgCashBackEarnings_PageIndexChanged(object sender, PagingEventArgs e)
        {
            try
            {
                int top = GlobalConstants.MAGIC_NUMBER_ZERO;
                int skip = GlobalConstants.MAGIC_NUMBER_ZERO;
                int pageIndex = ((WebDataGrid)sender).Behaviors.Paging.PageIndex;
                int pageCount = ((WebDataGrid)sender).Behaviors.Paging.PageCount;
                bool skipDataCall = false;

                if ((pageIndex + GlobalConstants.MAGIC_NUMBER_ONE) < pageCount || FilterExists(whdgCashBackEarnings))
                {
                    top = pageCount * PAGE_SIZE;
                    skip = GlobalConstants.MAGIC_NUMBER_ZERO;
                    skipDataCall = true;
                }
                else if ((pageIndex + GlobalConstants.MAGIC_NUMBER_ONE) == pageCount)
                {
                    top = PAGE_SIZE * GlobalConstants.PAGE_COUNT;
                    skip = PAGE_SIZE * GlobalConstants.PAGE_COUNT * ((pageIndex + GlobalConstants.MAGIC_NUMBER_ONE) / GlobalConstants.PAGE_COUNT);
                    skipDataCall = false;
                }
                if (Session["PlayerId"] != null)
                {
                    long PlayerId = Convert.ToInt64(Session["PlayerId"]);
                    BindDataGrid(PlayerId, top, skip, skipDataCall);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("whdgCashBackEarnings_PageIndexChanged", "DashBoardCashbackEarnings", ex.ToString());
            }
        }

        /// <summary>
        /// Handles the DataFiltering event of the whdgCashBackEarnings control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="FilteringEventArgs"/> instance containing the event data.</param>
        protected void whdgCashBackEarnings_DataFiltering(object sender, FilteringEventArgs e)
        {
            if (ViewState["dsTierDetails"] != null)
            {
                var dsTierDetails = (DataSet)ViewState["dsTierDetails"];
                if (dsTierDetails != null && dsTierDetails.Tables[0] != null)
                {
                    BindDataGrid(0, dsTierDetails.Tables[0].Rows.Count, 0, true);
                }
            }
        }

        #endregion

        #region User Define Function
        private void BindDataGrid(long iPlayerId, int top, int skip, bool skipDataCall = false)
        {
            try
            {
                var dsTierDetails = new DataSet();
                var dsNewTierDetails = new DataSet();
                CashbackEarningsManager objCashbackEarningsManager = new CashbackEarningsManager();

                if (skip > 0 && ViewState["dsTierDetails"] != null)
                {
                    dsTierDetails = (DataSet)ViewState["dsTierDetails"];
                }

                if (!skipDataCall)
                {
                    dsNewTierDetails = objCashbackEarningsManager.GetDashBoardCashBackEarningsPlayerWise(iPlayerId, top, skip);
                    if (dsTierDetails != null)
                    {
                        dsTierDetails.Merge(dsNewTierDetails);
                    }
                    else
                    {
                        dsTierDetails = dsNewTierDetails;
                    }
                }
                else
                {
                    dsTierDetails = (DataSet)ViewState["dsTierDetails"];
                }

                if (dsTierDetails != null && dsTierDetails.Tables.Count != 0)
                {
                    ViewState["dsTierDetails"] = dsTierDetails;
                    if (dsTierDetails.Relations.Count == 0)
                    {
                        DataRelation dRelation = new DataRelation("TransactionDate", dsTierDetails.Tables[0].Columns["TransactionDate"], dsTierDetails.Tables[1].Columns["TransactionDate"]);
                        dsTierDetails.Relations.Add(dRelation);
                    }
                    dsTierDetails.Tables[0].PrimaryKey = new DataColumn[] { dsTierDetails.Tables[0].Columns["Rowid"] };

                    dsTierDetails = FormatCashBackEarnings(dsTierDetails);

                    if (dsTierDetails != null && dsTierDetails.Tables[0].Rows.Count > 0)
                    {
                        whdgCashBackEarnings.Visible = true;
                        whdgCashBackEarnings.DataSource = dsTierDetails;
                        whdgCashBackEarnings.DataBind();
                        MessageLabel.Visible = false;
                        MessageLabel.Text = string.Empty;
                    }
                    else
                    {
                        whdgCashBackEarnings.Visible = false;
                        MessageLabel.Visible = true;
                        MessageLabel.Text = Resource.BindDataGrid_No_Data_Found;
                    }
                }
                else
                {
                    MessageLabel.Visible = true;
                    MessageLabel.Text = Resource.BindDataGrid_No_Data_Found;
                }
            }
            catch (Exception ex)
            {
                MessageLabel.Visible = true;
                MessageLabel.Text = Resource.BindDataGrid_No_Data_Found;
                ErrorLoggerDAL.ErrorLog("BindDataGrid", "DashBoardCompEarnings", ex.ToString());
            }
            ScriptManager.RegisterStartupScript(Page, this.GetType(), STOP_PARENT, STOP_PARENT_METHOD, true);
        }

        private DataSet FormatCashBackEarnings(DataSet ds)
        {
            String connString = ConfigurationManager.ConnectionStrings[GlobalConstants.LOYALTYCONNSTRING].ConnectionString;
            for (int i = 0; i < ds.Tables.Count; i++)
            {
                DataTable table = ds.Tables[i];

                for (int j = 0; j < table.Rows.Count; j++)
                {
                    DataRow row = table.Rows[j];
                    Decimal amount = Convert.ToDecimal(row["Earned"]);
                    long bucketTypeId = Convert.ToInt64(row["BucketTypeId"]);
                    row["Earned"] = NumberFormatterUtil.Format(amount, bucketTypeId, connString);
                }
            }

            return ds;
        }

        public void fillPlayerInfo()
        {
            string str_UniversalPlayerID = Convert.ToString(Session["str_UniversalPlayerID"]);
            string playerName = "";
            List<PlayerInfo> lstPlayerInfo = PlayerDAL.getPlayerInfo(str_UniversalPlayerID.Trim());
            if (lstPlayerInfo.Count > 0)
            {
                playerName = Convert.ToString(lstPlayerInfo[0].MIDDLENAME);
            }

            wdCompDetails.Header.CaptionText = string.Format("{0} - {1}", playerName, str_UniversalPlayerID);
        }

        /// <summary>
        /// Filters the exists.
        /// </summary>
        /// <param name="grid">The grid.</param>
        /// <returns></returns>
        private bool FilterExists(WebHierarchicalDataGrid grid)
        {
            bool filterExists = false;
            if (grid.Behaviors.Filtering.ColumnFilters.Count > 0)
            {
                if (grid.Behaviors.Filtering.ColumnFilters.GetFilter(TRANSACTION_DATE) != null && !string.IsNullOrEmpty(grid.Behaviors.Filtering.ColumnFilters.GetFilter(TRANSACTION_DATE).Condition.GetFilterRuleString(TRANSACTION_DATE)))
                {
                    filterExists = true;
                }
                else if (grid.Behaviors.Filtering.ColumnFilters.GetFilter(EARNED) != null && !string.IsNullOrEmpty(grid.Behaviors.Filtering.ColumnFilters.GetFilter(EARNED).Condition.GetFilterRuleString(EARNED)))
                {
                    filterExists = true;
                }
            }
            return filterExists;
        }
        #endregion



    }
}

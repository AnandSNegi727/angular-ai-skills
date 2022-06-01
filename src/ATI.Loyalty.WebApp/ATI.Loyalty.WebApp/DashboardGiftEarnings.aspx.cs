using System;
using System.Configuration;
using System.Data;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Utility.Utilities;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.BUSINESS;
using ATI.Loyalty.WebApp.Entity;
using Infragistics.Web.UI.GridControls;

namespace ATI.Loyalty.WebApp
{
    public partial class DashboardGiftEarnings : System.Web.UI.Page
    {
        const string ClassRed = "(CLASSRED)";
        DataSet dsProperty = new DataSet();
        int PlayerId = 0;
        GroupPermissionInfo _objGroupPermission;

        #region Events

        protected void whdgDashGiftEarnings_InitializeBand(object sender, BandEventArgs e)
        {
            BoundDataField headercolumn;
            if (Session["GROUPPERMISSIONS"] != null)
            {
                _objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
            }

            if (_objGroupPermission.VIEWEARNINGDETAIL)
            {
                if (e.Band.Key == "TransDate1")
                {
                    headercolumn = (BoundDataField)e.Band.Columns.FromKey("FlexRuleName");
                    headercolumn.Hidden = false;
                }
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["PlayerId"] != null)
            {
                PlayerId = Convert.ToInt32(Session["PlayerId"]);
                if (!IsPostBack)
                {
                    BindConfigID();
                }
                ddlPropertyName_SelectedIndexChanged(null, null);
                Session["BucketAdjustmentID"] = "0";
            }
        }
        protected void ddlPropertyName_SelectedIndexChanged(object sender, EventArgs e)
        {
            int PlayerId = Convert.ToInt32(Session["PlayerId"]);
            int PropertyIdSelected = Convert.ToInt32(ddlPropertyName.SelectedValue);
            if (PropertyIdSelected > 0)
                BindDataGridByProperty(PlayerId, PropertyIdSelected);
            else
                BindDataGrid(PlayerId);
        }

        /// <summary>
        /// Handles the Click event of the btnViewDetails control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnViewDetails_Click(object sender, EventArgs e)
        {
            long inventoryCashAdjustmentID = 0;
            if (long.TryParse(hdnPrizeAdjustmentID.Value.ToString(), out inventoryCashAdjustmentID))
            {
                try
                {
                    DataSet dsRatings = new DataSet();
                    DashBoardTPEarningsManager objDashBoardTPEarningsManager = new DashBoardTPEarningsManager();
                    dsRatings = objDashBoardTPEarningsManager.GetDashBoardInventoryPrizeDetailById(inventoryCashAdjustmentID);

                    if (dsRatings.Tables[0].Rows.Count > 0)
                    {
                        txtTransactionType.Text = dsRatings.Tables[0].Rows[0]["TransactionType"].ToString();
                        txtInvntryPrizeTrnstDate.Text = dsRatings.Tables[0].Rows[0]["TransactionDate"].ToString();
                        txtInventoryCash.Text = dsRatings.Tables[0].Rows[0]["InventoryCash"].ToString();
                        txtIssuedBy.Text = dsRatings.Tables[0].Rows[0]["Issuer"].ToString();
                        txtReason.Text = dsRatings.Tables[0].Rows[0]["Reason"].ToString();
                        txtComment.Text = dsRatings.Tables[0].Rows[0]["Comments"].ToString();
                        txtPrizeName.Text = dsRatings.Tables[0].Rows[0]["PrizeName"].ToString();
                        txtPrizeValue.Text = dsRatings.Tables[0].Rows[0]["PrizeValue"].ToString();
                        txtActualCost.Text = dsRatings.Tables[0].Rows[0]["PrizeActualCost"].ToString();
                        wdInventoryDetails.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
                    }
                }
                catch (Exception ex)
                {
                    ErrorLoggerDAL.ErrorLog("DashboardGiftEarnings", "btnViewDetails_Click", ex.ToString());
                } 
            }
        }

        #endregion

        #region User Define Function

        private DataSet FormatGiftPoints(DataSet ds)
        {
            String connString = ConfigurationManager.ConnectionStrings[GlobalConstants.HALOCoreCnnString].ConnectionString;
            for (int i = 0; i < ds.Tables.Count; i++)
            {
                DataTable table = ds.Tables[i];

                for (int j = 0; j < table.Rows.Count; j++)
                {
                    DataRow row = table.Rows[j];
                    Decimal amount = Convert.ToDecimal(row["GiftPoint"]);
                    long bucketTypeId = Convert.ToInt64(Convert.IsDBNull(row["BucketTypeId"]) ? 0 : row["BucketTypeId"]);
                    row["GiftPoint"] = NumberFormatterUtil.Format(amount, bucketTypeId, connString);
                }
            }

            return ds;
        }

        private void BindDataGrid(int iPlayerId)
        {
            try
            {
                DataSet dsGiftDetails = new DataSet();
                DashboardGiftEarningsManager objDashboardGiftEarningsManager = new DashboardGiftEarningsManager();
                dsGiftDetails = objDashboardGiftEarningsManager.GetDashBoardGiftEarningsPlayerWise(iPlayerId);
                DataRelation dRelation = new DataRelation("TransactionDate", dsGiftDetails.Tables[0].Columns["TransactionDate"], dsGiftDetails.Tables[1].Columns["TransactionDate"]);
                dsGiftDetails.Relations.Add(dRelation);
                dsGiftDetails.Tables[0].PrimaryKey = new DataColumn[] { dsGiftDetails.Tables[0].Columns["Rowid"] };

                FormatGiftPoints(dsGiftDetails);

                if (dsGiftDetails.Tables[0].Rows.Count > 0)
                {
                    whdgDashTierEarnings.DataSource = dsGiftDetails;
                    whdgDashTierEarnings.DataBind();
                    MessageLabel.Visible = false;
                    MessageLabel.Text = string.Empty;
                }
                else
                {
                    whdgDashTierEarnings.Rows.Clear();
                    MessageLabel.Visible = true;
                    MessageLabel.Text = "No Data Found";
                }
            }
            catch (Exception ex)
            {
                MessageLabel.Visible = true;
                MessageLabel.Text = "No Data Found";
                ErrorLoggerDAL.ErrorLog("BindDataGrid", "DashboardGiftEarnings", ex.Message);

            }
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "StopParent", "StopParent();", true);
        }

        private void BindDataGridByProperty(int iPlayerId, int iPropertyId)
        {
            try
            {
                DataSet dsTierDetails = new DataSet();
                DashboardGiftEarningsManager objDashboardGiftEarningsManager = new DashboardGiftEarningsManager();
                dsTierDetails = objDashboardGiftEarningsManager.GetDashBoardGiftEarningsPlayerPropertyWise(iPlayerId, iPropertyId);

                DataRelation dRelatn1 = new DataRelation("TransactionDate", dsTierDetails.Tables[0].Columns["TransactionDate"], dsTierDetails.Tables[1].Columns["TransactionDate"]);
                dsTierDetails.Relations.Add(dRelatn1);
                dsTierDetails.Tables[0].PrimaryKey = new DataColumn[] { dsTierDetails.Tables[0].Columns["Rowid"] };

                FormatGiftPoints(dsTierDetails);

                if (dsTierDetails.Tables[0].Rows.Count > 0)
                {
                    whdgDashTierEarnings.Rows.Clear();
                    whdgDashTierEarnings.DataSource = dsTierDetails;
                    whdgDashTierEarnings.DataBind();
                    MessageLabel.Visible = false;
                    MessageLabel.Text = string.Empty;
                }
                else
                {
                    whdgDashTierEarnings.Rows.Clear();
                    whdgDashTierEarnings.Rows.Clear();
                    MessageLabel.Visible = true;
                    MessageLabel.Text = "No Data Found";
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindDataGrid", "DashboardGiftEarnings", ex.Message);
            }
        }

        private void BindConfigID()
        {
            dsProperty.Clear();
            ddlPropertyName.Items.Clear();
            ListItem lsitem;
            lsitem = new ListItem();
            lsitem.Text = "All Properties";
            lsitem.Value = "0";
            ddlPropertyName.Items.Add(lsitem);

            try
            {
                ConfigurationPropertyManager objConfigurationPropertyManager = new ConfigurationPropertyManager();
                SessionInfo objSessionInfo = (SessionInfo)Session["UserSessionData"];
                StringBuilder SbPropertyList = (StringBuilder)Session["LoginProperties"];
                dsProperty = objConfigurationPropertyManager.getConfigurationProperty(SbPropertyList.ToString(), false);
                if (dsProperty.Tables[0].Rows.Count > 0)
                {
                    ddlPropertyName.DataSource = null;
                    ddlPropertyName.DataBind();
                    DataView dv = dsProperty.Tables[0].DefaultView;
                    dv.Sort = "PropertyDesc";
                    foreach (DataRowView row in dv)
                    {
                        lsitem = new ListItem();
                        lsitem.Text = row["PropertyName"].ToString();
                        lsitem.Value = row["PropertyID"].ToString();
                        ddlPropertyName.Items.Add(lsitem);
                        dv.Sort = "PropertyName";
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindConfigID", "DashboardGiftEarnings", ex.Message);
            }
        }

        #endregion

        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            Session["BucketAdjustmentID"] = hdntierid.Value;
            Session["TransDate"] = hdnTransDate.Value;
         //   ScriptManager.RegisterStartupScript(Page, this.GetType(), "PlayerDash", "CallPopUp();", true);
        }

        protected void whdgDashTierEarnings_Selection_CellSelectionChanged(object sender, SelectedRowEventArgs e)
        {
            //Response.Redirect(hdnurl.Value);
        }

        [System.Web.Services.WebMethod]
        public static string SetDownloadPath(string strAdjustmentId, DateTime strDateTime)
        {
            Page objp = new Page();
            objp.Session["BucketAdjustmentID"] = strAdjustmentId;
            objp.Session["TransDate"] = strDateTime.ToShortDateString();
            return strAdjustmentId;
        }
    }
}

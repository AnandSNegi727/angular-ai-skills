using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using ATI.Loyalty.WebApp.Business;
using System.Text;
using ATI.Loyalty.WebApp.Entity;
using BUSINESS.Manager;
using ATI.Loyalty.WebApp.BUSINESS;
using Infragistics.Web.UI.GridControls;
using System.Configuration;
using ATI.Loyalty.Common.Utility.Utilities;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Resources;

namespace ATI.Loyalty.WebApp
{
    public partial class DashBoardTierPointEarnings : System.Web.UI.Page
    {
        private const int PAGE_SIZE = 5;
        private const string TRANSACTION_DATE = "TransactionDate";
        private const string TIER_POINT = "TierPoint";

        DataSet dsProperty = new DataSet();
        long playerId = 0;
        GroupPermissionInfo _objGroupPermission;

        #region Events

        protected void whdgDashTierEarnings_InitializeBand(object sender, BandEventArgs e)
        {
            BoundDataField headercolumn;
            if (Session["GROUPPERMISSIONS"] != null)
            {
                _objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
            }

            if (_objGroupPermission.VIEWEARNINGDETAIL)
            {
                if (e.Band.Key == "TierPointDetailId")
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
                playerId = Convert.ToInt64(Session["PlayerId"]);
                //Commented on Aug 13th 2012
                if (!IsPostBack)
                {
                    BindConfigID();
                    ddlPropertyName_SelectedIndexChanged(null, null);
                }                
                Session["TierDetailId"] = "0";
            }
        }
        protected void ddlPropertyName_SelectedIndexChanged(object sender, EventArgs e)
        {
            playerId = Convert.ToInt64(Session["PlayerId"]);
            long propertyIdSelected = Convert.ToInt64(ddlPropertyName.SelectedValue);
            int top = PAGE_SIZE * GlobalConstants.PAGE_COUNT;
            whdgDashTierEarnings.Rows.Clear();
            BindDataGrid(playerId, propertyIdSelected, top, GlobalConstants.MAGIC_NUMBER_ZERO, false);
        }


        #endregion

        #region User Define Function

        private DataSet FormatTierPoints(DataSet ds)
        {
            String connString = ConfigurationManager.ConnectionStrings[GlobalConstants.HALOCoreCnnString].ConnectionString;
            for (int i = 0; i < ds.Tables.Count; i++)
            {
                DataTable table = ds.Tables[i];

                for (int j = 0; j < table.Rows.Count; j++)
                {
                    DataRow row = table.Rows[j];
                    Decimal amount = Convert.ToDecimal(row["TierPoint"]);
                    long bucketTypeId = Convert.ToInt64(Convert.IsDBNull(row["BucketTypeId"]) ? 0 : row["BucketTypeId"]);
                    row["TierPoint"] = NumberFormatterUtil.Format(amount, bucketTypeId, connString);
                }
            }

            return ds;
        }

        private void BindDataGrid(long iPlayerId, long iPropertyId, int top, int skip, bool skipDataCall = false)
        {
            try
            {
                var dsTierDetails = new DataSet();
                var dsNewTierDetails = new DataSet();
                DashBoardTPEarningsManager objDashBoardTPEarningsManager = new DashBoardTPEarningsManager();

                if (skip > 0 && ViewState["dsTierDetails"] != null)
                {
                    dsTierDetails = (DataSet)ViewState["dsTierDetails"];
                }

                if (!skipDataCall)
                {
                    dsNewTierDetails = objDashBoardTPEarningsManager.GetDashBoardTierPointEarningsPlayerWise(iPlayerId, iPropertyId, top, skip);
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

                    FormatTierPoints(dsTierDetails);

                    if (dsTierDetails != null && dsTierDetails.Tables[0].Rows.Count > 0)
                    {
                        whdgDashTierEarnings.Visible = true;
                        whdgDashTierEarnings.DataSource = dsTierDetails;
                        whdgDashTierEarnings.DataBind();
                        MessageLabel.Visible = false;
                        MessageLabel.Text = string.Empty;
                    }
                    else
                    {
                        whdgDashTierEarnings.Visible = false;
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
                ErrorLoggerDAL.ErrorLog("BindDataGrid", "DashBoardTierPointEarnings", ex.ToString());
            }
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "StopParent", "StopParent();", true);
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
                //DataSet dsProperty = new DataSet();
                //ConfigBucketDetailManager objConfigBucketDetailManager = new ConfigBucketDetailManager();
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
                ErrorLoggerDAL.ErrorLog("BindConfigID", "DashBoardTierPointEarnings", ex.Message);
            }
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
                else if (grid.Behaviors.Filtering.ColumnFilters.GetFilter(TIER_POINT) != null && !string.IsNullOrEmpty(grid.Behaviors.Filtering.ColumnFilters.GetFilter(TIER_POINT).Condition.GetFilterRuleString(TIER_POINT)))
                {
                    filterExists = true;
                }
            }
            return filterExists;
        }
        #endregion
        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            //Response.Redirect(hdnurl.Value);
            Session["TierDetailId"] = hdntierid.Value;
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "PlayerDash", "CallPopUp();", true);

        }

        protected void whdgDashTierEarnings_Selection_CellSelectionChanged(object sender, SelectedRowEventArgs e)
        {
            //Response.Redirect(hdnurl.Value);

        }

        protected void lnkTab2_Click(object sender, EventArgs e)
        {
            //Session["TierDetailId"] = hdntierid.Value;
            //ScriptManager.RegisterStartupScript(Page, this.GetType(), "PlayerDash", "CallPopUp();", true);

        }

        [System.Web.Services.WebMethod]
        public static string SetDownloadPath(string strpath)
        {
            Page objp = new Page();
            objp.Session["TierDetailId"] = strpath;
            return strpath;
        }

        protected void whdgDashTierEarnings_PageIndexChanged(object sender, PagingEventArgs e)
        {
            try
            {
                int top = GlobalConstants.MAGIC_NUMBER_ZERO;
                int skip = GlobalConstants.MAGIC_NUMBER_ZERO;
                int pageIndex = ((WebDataGrid)sender).Behaviors.Paging.PageIndex;
                int pageCount = ((WebDataGrid)sender).Behaviors.Paging.PageCount;
                long propertyIdSelected = Convert.ToInt64(ddlPropertyName.SelectedValue);
                bool skipDataCall = false;

                if ((pageIndex + GlobalConstants.MAGIC_NUMBER_ONE) < pageCount || FilterExists(whdgDashTierEarnings))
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
                    playerId = Convert.ToInt64(Session["PlayerId"]);
                    BindDataGrid(playerId, propertyIdSelected, top, skip, skipDataCall);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("whdgDashTierEarnings_PageIndexChanged", "DashBoardTierPointEarnings", ex.ToString());
            }
        }
        

        protected void whdgDashTierEarnings_DataFiltering(object sender, FilteringEventArgs e)
        {
            if (ViewState["dsTierDetails"] != null)
            {
                var dsTierDetails = (DataSet)ViewState["dsTierDetails"];
                if (dsTierDetails != null && dsTierDetails.Tables[0] != null)
                {
                    BindDataGrid(0, 0, dsTierDetails.Tables[0].Rows.Count, 0, true);
                }
            }
        }

    }
}

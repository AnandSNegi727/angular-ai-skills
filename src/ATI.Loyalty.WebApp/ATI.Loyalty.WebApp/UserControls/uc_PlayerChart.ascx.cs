using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Models.BO.Graph;
using ATI.Loyalty.WebApp.App_Constants;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Common;
using ATI.Loyalty.WebApp.CommonHelper;
using Infragistics.WebUI.UltraWebChart;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.UI;
using EBBucketInfo = Ati.Buckets.Models.BO.BucketStore.BucketInfo;
using Reflection = System.Reflection;

namespace ATI.Loyalty.WebApp.UserControls
{
    public partial class uc_PlayerChart : BaseUserControl
    {
        long playerID = 0;
        long propertyId = 0;
        private const string PROPERTY_NAME = "PropertyName";
        private const string REASON_DESC = "ReasonDesc";

        private List<EBBucketInfo> _bucketInfoCollection
        {
            get => (ViewState["BucketInfo"] != null)
                    ? (List<EBBucketInfo>)ViewState["BucketInfo"]
                    : null;
            set => ViewState["BucketInfo"] = value;

        }

        private DashboardPlayerChart _dashboardPlayerChart
        {
            get => (Session["dashboardPlayerChart"] != null)
                    ? (DashboardPlayerChart)Session["dashboardPlayerChart"]
                    : null;
            set => Session["dashboardPlayerChart"] = value;

        }

        public int TierPointBucketViewId { get; set; }

        public int TierPointDataPrecision { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            playerID = Convert.ToInt64(Session["PlayerId"]);
            propertyId = Convert.ToInt64(Session["DefaultProp"]);
            if (!Page.IsPostBack)
            {
                _dashboardPlayerChart = null;
                LoadData();
            }
        }

        public void LoadCharts()
        {
            BindTheoWinPieChart();
            BindTierPointsChart();
            BindDominantProperty();
        }

        private void LoadData()
        {
            try
            {
                if (_bucketInfoCollection == null)
                {
                    _bucketInfoCollection = BucketApiHandler.ApiAccess.GetAllExtendedBuckets();
                }
                if (!_bucketInfoCollection.IsNullOrEmpty())
                {
                    TierPointBucketViewId = _bucketInfoCollection.SingleOrDefault(b => b.Name.Equals(AppConstants.SeededBucket_TierPoints, StringComparison.InvariantCulture))?.BucketViewInfos.FirstOrDefault()?.BucketViewId ?? 0;
                    TierPointDataPrecision = _bucketInfoCollection.SingleOrDefault(b => b.Name.Equals(AppConstants.SeededBucket_TierPoints, StringComparison.InvariantCulture))?.DataPrecision ?? 0;
                    hdnTierPointViewId.Value = TierPointBucketViewId.ToString();
                    hdnTierPointPrecision.Value = TierPointDataPrecision.ToString();
                }

                if (_dashboardPlayerChart == null)
                {
                    _dashboardPlayerChart = ApiHelper.RestApiAccess.GetPlayerChart(playerID, TierPointBucketViewId);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private void BindTheoWinPieChart()
        {
            var chartDataTable = new DataTable();
            try
            {
                if (playerID != 0)
                {
                    chartDataTable = DashboardTheoWinChart.GetTheoWinChartData(_dashboardPlayerChart, false, TierPointDataPrecision);
                }

                pnlTheoWinGraph.Visible = chartDataTable != null && chartDataTable.Rows.Count > 0;
                BuildChart(TheoWinUltraPieChart, chartDataTable);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private void BindTierPointsChart()
        {
            var chartDataTable = new DataTable();
            try
            {
                if (playerID != 0) { chartDataTable = DashboardTheoWinChart.GetTheoWinChartData(_dashboardPlayerChart, true, TierPointDataPrecision); }
                pnlTierPointGraph.Visible = (chartDataTable != null && chartDataTable.Rows.Count > 0);
                BuildChart(TierPointsUltraChart, chartDataTable);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        private void BuildChart(UltraChart control, DataTable chartDataTable)
        {
            if (chartDataTable.Rows.Count > 0)
            {
                control.PieChart.ColumnIndex = 2;
                control.DataSource = chartDataTable;
                control.DataBind();
                System.Drawing.Font sf = new System.Drawing.Font("Microsoft Sans Serif", 10);
                control.Legend.Font = sf;
                control.Legend.BackgroundColor = System.Drawing.Color.Transparent;
                control.Border.Color = System.Drawing.Color.Transparent;
            }
            else
            {
                HideTheowinChart(control);
            }
        }

        private void HideTheowinChart(UltraChart chartControl)
        {
            List<TypeInfo> lst = new List<TypeInfo>();

            TypeInfo obj = new TypeInfo { TypeID = 0, TypeName = "" };
            lst.Add(obj);

            chartControl.PieChart.ColumnIndex = -1;
            chartControl.DataSource = lst;
            chartControl.DataBind();
            chartControl.Legend.Visible = false;
            chartControl.Visible = false;

            if (chartControl.ID == "TheoWinUltraPieChart")
            {
                msgTheoWinGraph.Visible = true;
            }
            else if (chartControl.ID == "TierPointsUltraChart")
            {
                msgTierPointsGraph.Visible = true;
            }
        }

        private void BindDominantProperty()
        {
            #region Dominant Property

            DataSet dsDominantProperty = PlayerDAL.GetDominantProperty(playerID);
            if (dsDominantProperty.Tables.Count > 0
                && dsDominantProperty.Tables[0].Rows.Count > 0)
            {
                if (Convert.ToString(dsDominantProperty.Tables[0].Rows[0][PROPERTY_NAME]).Length > 40)
                    lblTheoWinDomProperty.Text = lblTierPointDomPorperty.Text = Convert.ToString(dsDominantProperty.Tables[0].Rows[0][PROPERTY_NAME]).Substring(0, 40);
                else
                    lblTheoWinDomProperty.Text = lblTierPointDomPorperty.Text = Convert.ToString(dsDominantProperty.Tables[0].Rows[0][PROPERTY_NAME]);

                lblTheoWinDomReasonDesc.Text = lblTierPointDomReasonDesc.Text = Convert.ToString(dsDominantProperty.Tables[0].Rows[0][REASON_DESC]);
            }

            #endregion
        }

        private void Page_Error(object sender, EventArgs e)
        {
            Exception exc = Server.GetLastError();
            Response.Clear();
            ErrorLoggerDAL.ErrorLog(Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, exc.Message + " player:" + playerID.ToString());
        }

    }
}
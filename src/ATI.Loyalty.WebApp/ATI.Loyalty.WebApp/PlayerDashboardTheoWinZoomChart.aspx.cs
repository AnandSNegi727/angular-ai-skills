using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using Infragistics.UltraChart.Resources.Appearance;
using System;
using System.Collections.Generic;
using System.Data;
using Reflection = System.Reflection;
using System.Web.UI;
using ATI.Loyalty.Models.BO.Graph;
using ATI.Loyalty.WebApp.Common;
using Infragistics.WebUI.UltraWebChart;

namespace ATI.Loyalty.WebApp
{
    public partial class PlayerDashboardTheoWinZoomChart : System.Web.UI.Page
    {
        const string CHART_TYPE = "tier";
        long playerID = 0;
        int TierPointDataPrecision;
        string ChartType;

        private DashboardPlayerChart _dashboardPlayerChart
        {
            get => (Session["dashboardPlayerChart"] != null)
                    ? (DashboardPlayerChart)Session["dashboardPlayerChart"]
                    : null;
            set => Session["dashboardPlayerChart"] = value;

        }

        private void Page_Error(object sender, EventArgs e)
        {
            Exception exc = Server.GetLastError();
            Response.Clear();
            ErrorLoggerDAL.ErrorLog(Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, exc.Message + " player:" + playerID.ToString());
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            playerID = Convert.ToInt64(Session["PlayerId"]);
            if (!Page.IsPostBack)
            {
                LoadData();
                BindPieChart(ChartType.Equals(CHART_TYPE));
            }
        }

        private void LoadData()
        {
            if (Request.QueryString["tpbvid"] != null
                && int.TryParse(Request.QueryString["tpbvid"].ToString(), out int tierPointBucketViewId)

                && Request.QueryString["tpdatap"] != null
                && int.TryParse(Request.QueryString["tpdatap"].ToString(), out int tierPointPrecisionValue))
            {
                TierPointDataPrecision = tierPointPrecisionValue;
                ChartType = Request.QueryString["cType"];

                if (_dashboardPlayerChart == null)
                {
                    _dashboardPlayerChart = ApiHelper.RestApiAccess.GetPlayerChart(playerID, tierPointBucketViewId);
                }
            }
        }

        private void BindPieChart(bool isTierPoint)
        {
            var chartDataTable = new DataTable();
            try
            {
                if (playerID != 0)
                {
                    chartDataTable = DashboardTheoWinChart.GetTheoWinChartData(_dashboardPlayerChart, isTierPoint, TierPointDataPrecision);
                }
                dvTheoWinGraph.Visible = chartDataTable != null && chartDataTable.Rows.Count > 0;
                BuildChart(TheoWinZoomChart, chartDataTable);
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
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
            divChartMsg.Visible = true;
        }
    }
}
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Entity;
using Infragistics.UltraChart.Resources.Appearance;
using System;
using System.Collections.Generic;
using System.Data;
using Reflection = System.Reflection;
using System.Web.UI;

namespace ATI.Loyalty.WebApp
{
    public partial class PlayerDashboardTheoWinZoomChart : System.Web.UI.Page
    {
        long playerID = 0;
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
                BindPieChart();
            }
        }

        void BindPieChart()
        {
            var chartDataTable = new DataTable();
            try
            {
                var isTierPointGraph = Session["SelectedTheoWinGraphType"] != null && Session["SelectedTheoWinGraphType"].Equals("TPT");
                var tierPointBucketViewId = Session["TierPointBucketViewId"] != null ? Convert.ToInt32(Session["TierPointBucketViewId"]) : 0;
                var tierPointDataPrecision = Session["TierPointDataPrecision"] != null ? Convert.ToInt32(Session["TierPointDataPrecision"]) : 0;
                if (playerID != 0)
                {
                    chartDataTable = DashboardTheoWinChart.GetTheoWinChartData(playerID, isTierPointGraph, tierPointBucketViewId, tierPointDataPrecision);
                }
                if (chartDataTable.Rows.Count > 0)
                {
                    TheoWinZoomChart.PieChart.ColumnIndex = 2;
                    TheoWinZoomChart.DataSource = chartDataTable;
                    TheoWinZoomChart.DataBind();
                    System.Drawing.Font sf = new System.Drawing.Font("Microsoft Sans Serif", 10);
                    TheoWinZoomChart.Legend.Font = sf;
                    TheoWinZoomChart.Legend.BackgroundColor = System.Drawing.Color.Transparent;
                    TheoWinZoomChart.Border.Color = System.Drawing.Color.Transparent;
                }
                else
                {
                    HideTheowinChart();
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.Message);
            }
        }

        private static string GetFormattedAmount(int tierPointDataPrecision, decimal amount)
        {
            string formattedAmount = string.Empty;
            decimal value = Convert.ToDecimal(amount);
            string decimalFormat = $"F{tierPointDataPrecision}";
            decimal step = (decimal)Math.Pow(10, Convert.ToDouble(tierPointDataPrecision));
            value = (Math.Truncate(step * value)) / step;
            formattedAmount = string.Format("{0}", value.ToString(decimalFormat));
            return formattedAmount;
        }

        private void HideTheowinChart()
        {
            List<TypeInfo> lst = new List<TypeInfo>();
            TypeInfo obj = new TypeInfo
            {
                TypeID = 0,
                TypeName = ""
            };
            lst.Add(obj);

            TheoWinZoomChart.PieChart.ColumnIndex = -1;
            TheoWinZoomChart.DataSource = lst;
            TheoWinZoomChart.DataBind();
            TheoWinZoomChart.Legend.Visible = false;
            TheoWinZoomChart.Visible = false;
            divChartMsg.Visible = true;
        }

    }
}
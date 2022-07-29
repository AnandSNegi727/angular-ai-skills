using ATI.Loyalty.WebApp.Business;
using System;
using System.Data;
using Reflection = System.Reflection;

namespace ATI.Loyalty.WebApp
{
    public static class DashboardTheoWinChart
    {
        // TODO : below code need to move in api 
        public static DataTable GetTheoWinChartData(long playerId, bool isTierPointGraph, int tierPointBucketViewId, int tierPointDataPrecision)
        {
            DataTable dtCharts = new DataTable();
            var chartDataTable = new DataTable();
            chartDataTable.Columns.Add("PropertyID", typeof(long));
            chartDataTable.Columns.Add("DisplayName", typeof(string));
            chartDataTable.Columns.Add("DisplayValue", typeof(decimal));

            try
            {
                var dsTheoWinData = PlayerDAL.GetProPlayTheoWin(playerId, tierPointBucketViewId, isTierPointGraph);
                if (dsTheoWinData != null
                    && dsTheoWinData.Tables.Count > 0)
                {
                    dtCharts = (!isTierPointGraph) ? dsTheoWinData.Tables[0] : dsTheoWinData.Tables[1];

                    dtCharts.DefaultView.RowFilter = "DisplayValue<>0";
                    dtCharts.DefaultView.Sort = "DisplayValue desc";
                    DataView dataViews = dtCharts.DefaultView;

                    decimal restAmount = 0;
                    for (int index = 0; index < dataViews.Count; index++)
                    {
                        DataRow row = chartDataTable.NewRow();
                        row[0] = dataViews[index][0];
                        row[1] = " " + dataViews[index][1];
                        var amount = Convert.ToDecimal(dataViews[index][2]);
                        if (tierPointBucketViewId != 0)
                        {
                            if (index < 9)
                            {
                                string formattedAmount = GetFormattedAmount(tierPointDataPrecision, amount);
                                row[2] = formattedAmount;
                                chartDataTable.Rows.Add(row);
                            }
                            else
                            {
                                restAmount += amount;
                            }
                        }
                        else
                        {
                            row[2] = amount;
                            chartDataTable.Rows.Add(row);
                        }
                    }

                    if (tierPointBucketViewId != 0 && restAmount > 0)
                    {
                        DataRow row = chartDataTable.NewRow();
                        row[0] = 0;
                        row[1] = "Others";
                        row[2] = GetFormattedAmount(tierPointDataPrecision, restAmount);
                        chartDataTable.Rows.Add(row);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(Reflection.MethodBase.GetCurrentMethod().Name, nameof(DashboardTheoWinChart), ex.Message);
            }

            return chartDataTable;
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
    }
}
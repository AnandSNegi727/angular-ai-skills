using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.Models.BO.Graph;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.Common;
using System;
using System.Data;
using Reflection = System.Reflection;
using System.Linq;
using System.Collections.Generic;

namespace ATI.Loyalty.WebApp
{
    public static class DashboardTheoWinChart
    {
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
                                string formattedAmount = FormatUtility.GetFormattedAmount(String.Empty, amount, tierPointDataPrecision);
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
                        row[2] = FormatUtility.GetFormattedAmount(String.Empty, restAmount, tierPointDataPrecision);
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

        public static DataTable GetTheoWinChartData(DashboardPlayerChart dashboardPlayerChart, bool isTierPointGraph, int tierPointDataPrecision)
        {
            DataTable dtCharts = new DataTable();
            var chartDataTable = new DataTable();
            chartDataTable.Columns.Add("PropertyID", typeof(long));
            chartDataTable.Columns.Add("DisplayName", typeof(string));
            chartDataTable.Columns.Add("DisplayValue", typeof(decimal));

            try
            {
                if (!isTierPointGraph
                    && !dashboardPlayerChart.PlayerTheoWins.IsNullOrEmpty())
                {
                    List<PlayerChart> dataViews = dashboardPlayerChart.PlayerTheoWins.Where(d => d.DisplayValue != 0)?.ToList().OrderByDescending(o => o.DisplayValue).ToList();
                    for (int index = 0; index < dataViews.Count; index++)
                    {
                        DataRow row = chartDataTable.NewRow();
                        row[0] = dataViews[index].PropertyID;
                        row[1] = " " + dataViews[index].DisplayName;
                        row[2] = Convert.ToDecimal(dataViews[index].DisplayValue);
                        chartDataTable.Rows.Add(row);
                    }
                }
                else if (!dashboardPlayerChart.PlayerTierPoints.IsNullOrEmpty())
                {
                    List<PlayerChart> dataViews = dashboardPlayerChart.PlayerTierPoints.Where(d => d.DisplayValue != 0)?.ToList().OrderByDescending(o => o.DisplayValue).ToList();
                    decimal restAmount = 0;

                    for (int index = 0; index < dataViews.Count; index++)
                    {
                        DataRow row = chartDataTable.NewRow();
                        row[0] = dataViews[index].PropertyID;
                        row[1] = " " + dataViews[index].DisplayName;
                        var amount = Convert.ToDecimal(dataViews[index].DisplayValue);

                        if (index < 9)
                        {
                            string formattedAmount = FormatUtility.GetFormattedAmount(String.Empty, amount, tierPointDataPrecision);
                            row[2] = formattedAmount;
                            chartDataTable.Rows.Add(row);
                        }
                        else
                        {
                            restAmount += amount;
                        }

                        if (restAmount > 0)
                        {
                            DataRow dataRow = chartDataTable.NewRow();
                            dataRow[0] = 0;
                            dataRow[1] = "Others";
                            dataRow[2] = FormatUtility.GetFormattedAmount(String.Empty, restAmount, tierPointDataPrecision);
                            chartDataTable.Rows.Add(row);
                        }


                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(Reflection.MethodBase.GetCurrentMethod().Name, nameof(DashboardTheoWinChart), ex.Message);
            }

            return chartDataTable;
        }

    }
}
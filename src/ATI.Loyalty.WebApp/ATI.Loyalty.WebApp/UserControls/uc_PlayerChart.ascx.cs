using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.WebApp.Business;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Reflection = System.Reflection;
using EBBucketInfo = Ati.Buckets.Models.BO.BucketStore.BucketInfo;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.WebApp.App_Constants;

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

        protected void Page_Load(object sender, EventArgs e)
        {
            playerID = Convert.ToInt64(Session["PlayerId"]);
            propertyId = Convert.ToInt64(Session["DefaultProp"]);
            if (!Page.IsPostBack)
            {
                if (_bucketInfoCollection == null)
                {
                    _bucketInfoCollection = BucketApiHandler.ApiAccess.GetAllExtendedBuckets();
                }
            }
        }

        public void LoadCharts()
        {
            BindTheoWinPieChart();
            BindTierPointsChart();
        }

        private void BindTheoWinPieChart()
        {
            var chartDataTable = new DataTable();
            try
            {
                #region Dominant Property
                DataSet dsDominantProperty = PlayerDAL.GetDominantProperty(playerID);
                if (dsDominantProperty.Tables.Count > 0
                    && dsDominantProperty.Tables[0].Rows.Count > 0)
                {
                    if (Convert.ToString(dsDominantProperty.Tables[0].Rows[0][PROPERTY_NAME]).Length > 40)
                        lblTheoWinDomProperty.Text = Convert.ToString(dsDominantProperty.Tables[0].Rows[0][PROPERTY_NAME]).Substring(0, 40);
                    else
                        lblTheoWinDomProperty.Text = Convert.ToString(dsDominantProperty.Tables[0].Rows[0][PROPERTY_NAME]);
                    lblTheoWinDomReasonDesc.Text = Convert.ToString(dsDominantProperty.Tables[0].Rows[0][REASON_DESC]);
                }

                #endregion

                var tierPointBucketViewId = _bucketInfoCollection.SingleOrDefault(b => b.Name.Equals(AppConstants.SeededBucket_TierPoints, StringComparison.InvariantCulture))?.BucketViewInfos.FirstOrDefault()?.BucketViewId ?? 0;
                var tierPointDataPrecision = _bucketInfoCollection.SingleOrDefault(b => b.Name.Equals(AppConstants.SeededBucket_TierPoints, StringComparison.InvariantCulture))?.DataPrecision ?? 0;
                if (playerID != 0)
                {
                    chartDataTable = DashboardTheoWinChart.GetTheoWinChartData(playerID, false, tierPointBucketViewId, tierPointDataPrecision);
                }

                if (chartDataTable.Rows.Count > 0)
                {
                    theoWinUltraPieChart.PieChart.ColumnIndex = 2;
                    theoWinUltraPieChart.DataSource = chartDataTable;
                    theoWinUltraPieChart.DataBind();
                    System.Drawing.Font sf = new System.Drawing.Font("Microsoft Sans Serif", 10);
                    theoWinUltraPieChart.Legend.Font = sf;
                    theoWinUltraPieChart.Legend.BackgroundColor = System.Drawing.Color.Transparent;
                    theoWinUltraPieChart.Border.Color = System.Drawing.Color.Transparent;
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

        private void BindTierPointsChart()
        {
            msgTierPointsGraph.Visible = true;
        }

        private void HideTheowinChart()
        {
            List<TypeInfo> lst = new List<TypeInfo>();

            TypeInfo obj = new TypeInfo { TypeID = 0, TypeName = "" };
            lst.Add(obj);

            TheoWinUltraPieChart.PieChart.ColumnIndex = -1;
            TheoWinUltraPieChart.DataSource = lst;
            TheoWinUltraPieChart.DataBind();
            TheoWinUltraPieChart.Legend.Visible = false;
            TheoWinUltraPieChart.Visible = false;
            //divChartMsg.Visible = true;
        }

        private void Page_Error(object sender, EventArgs e)
        {
            Exception exc = Server.GetLastError();
            Response.Clear();
            ErrorLoggerDAL.ErrorLog(Reflection.MethodBase.GetCurrentMethod().Name, this.GetType().Name, exc.Message + " player:" + playerID.ToString());
        }

    }
}
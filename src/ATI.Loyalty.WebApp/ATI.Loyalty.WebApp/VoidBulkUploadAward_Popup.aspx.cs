using Ati.Buckets.Models.BO.Transactions;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonBase;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace ATI.Loyalty.WebApp
{
    /// <summary>
    /// Void bulk upload award popup
    /// </summary>
    public partial class VoidBulkUploadAward_Popup : BasePage
    {
        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {
            gdvAwardDetails.Columns[0].Visible = false;
            BindDataGrid(Convert.ToInt64(Request["BatchID"]));
        }

        private List<VoidBulkUploadAwardsDetails> VoidBulkUploadAwardsDetailsStore
        {
            get => (ViewState["VoidBulkUploadAwardsDetailsStore"] != null) ? (List<VoidBulkUploadAwardsDetails>)ViewState["VoidBulkUploadAwardsDetailsStore"] : new List<VoidBulkUploadAwardsDetails>();
            set => ViewState["VoidBulkUploadAwardsDetailsStore"] = value;
        }

        /// <summary>
        /// Binds the data grid.
        /// </summary>
        /// <param name="BatchId">The batch identifier.</param>
        private void BindDataGrid(long BatchId, int skip = 0)
        {
            try
            {
                DataSet dsVoidAward = new DataSet();
                DashBoardBucketAwardManager objDashBoardBucketAwardManager = new DashBoardBucketAwardManager();
                dsVoidAward = objDashBoardBucketAwardManager.GetVoidUploadedAwardBatch(BatchId);

                List<VoidBulkUploadAwardsDetails> lstVoidBulkUploadAwardsDetails = new List<VoidBulkUploadAwardsDetails>();

                lstVoidBulkUploadAwardsDetails = VoidBulkUploadAwardsDetailsStore;

                if (skip != 0 || !VoidBulkUploadAwardsDetailsStore.Any())
                {
                    dsVoidAward = objDashBoardBucketAwardManager.GetVoidUploadedAwardBatch(BatchId, skip);
                    if (dsVoidAward.Tables != null && dsVoidAward.Tables[1].Rows.Count > 0)
                    {
                        var newBatches = dsVoidAward.Tables[1].AsEnumerable().Select(dataRow => new VoidBulkUploadAwardsDetails
                        {
                            BatchId = dataRow.Field<long>("BatchID"),
                            Amount = dataRow.Field<decimal>("Amount"),
                            AwardName = dataRow.Field<string>("Name"),
                            BucketAwardId = dataRow.Field<long>("BucketAwardID"),
                            CurrencySymbol = dataRow.Field<string>("CurrencySymbol"),
                            DataPrecision = dataRow.Field<byte>("DataPrecision"),
                            EndDate = dataRow.Field<DateTime>("EndDate"),
                            StartDate = dataRow.Field<DateTime>("StartDate"),
                            Status = dataRow.Field<string>("Status"),
                            UniversalPlayerId = dataRow.Field<string>("UniversalPlayerId")

                        });
                        if (newBatches != null && newBatches.Any())
                        {
                            lstVoidBulkUploadAwardsDetails.AddRange(new List<VoidBulkUploadAwardsDetails>(newBatches));
                            VoidBulkUploadAwardsDetailsStore = lstVoidBulkUploadAwardsDetails;
                        }
                    }
                }
                gdvAwardDetails.DataSource = lstVoidBulkUploadAwardsDetails;
                gdvAwardDetails.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("BindDataGrid", "VoidBulkUploadAward_Popup", ex.Message);
            }
        }

        protected void gdvAwardDetails_PageIndexChanged(object sender, EventArgs e)
        {
            int skip = 0;
            gdvAwardDetails.SelectedIndex = -1;
            if (gdvAwardDetails.PageIndex + 1 == gdvAwardDetails.PageCount)
            {
                skip = gdvAwardDetails.PageSize * gdvAwardDetails.PageCount * ((gdvAwardDetails.PageIndex + 1) / gdvAwardDetails.PageCount);
            }
            
            BindDataGrid(Convert.ToInt64(Request["BatchID"]), skip);
        }

        protected void gdvAwardDetails_PageIndexChanging(object sender, System.Web.UI.WebControls.GridViewPageEventArgs e)
        {
            gdvAwardDetails.PageIndex = e.NewPageIndex;
        }
    }
}
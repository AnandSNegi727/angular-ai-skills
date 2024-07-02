using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonBase;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Web.UI;
using System.Web.UI.WebControls;
using Ati.Buckets.Models.BO.Transactions;
using System.Linq;
using System.Web;
using System.Globalization;
using System.Text;
using ATI.Loyalty.WebApp.Entity;
using System.Reflection;

namespace ATI.Loyalty.WebApp
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="System.Web.UI.Page" />
    public partial class VoidBulkUploadAwards : BasePage
    {
        public string warningMessage = string.Empty;
        private const string VOIDBULKUPLOADAWARDSSTORE = "VoidBulkUploadAwardsStore";
        private const string LOGINUSERID = "LoginUserId";
        private const string ISBTNVOIDBATCHUPLOADENABLED = "IsBtnVoidBatchuploadEnabled";

        private List<VoidBulkUploadAwardsTransactions> VoidBulkUploadAwardsStore
        {
            get => (ViewState[VOIDBULKUPLOADAWARDSSTORE] != null) ? (List<VoidBulkUploadAwardsTransactions>)ViewState["VoidBulkUploadAwardsStore"] : new List<VoidBulkUploadAwardsTransactions>();
            set => ViewState[VOIDBULKUPLOADAWARDSSTORE] = value;
        }

        /// <summary>
        /// The object group permission
        /// </summary>
        GroupPermissionInfo objGroupPermission;
        /// <summary>
        /// The object session information
        /// </summary>
        SessionInfo objSessionInfo;
        /// <summary>
        /// The user name
        /// </summary>
        string UserName = string.Empty;

        private int SessionUserId => Convert.ToInt32(Session[LOGINUSERID]);
        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {

            if (this.ValidatePageOnInitialization("VOIDPRIVATEAWARDBATCHUPLOAD", "Void Bulk Upload Awards", ref objSessionInfo, ref objGroupPermission, CommonPopup) || this.ValidatePageOnInitialization("VOIDAWARDBATCH", "Void Bulk Upload Awards", ref objSessionInfo, ref objGroupPermission, CommonPopup))
            {
                if (!IsPostBack)
                {
                    Session["BulkUploadVoidBatches"] = null;
                    BindDataGrid(null);
                    hidDateFormat.Value = HttpContext.Current.Request.UserLanguages[0];
                    btnVoidBatchupload.Enabled = false;
                }
                else
                {
                    bool result = false;
                    if (ViewState[ISBTNVOIDBATCHUPLOADENABLED] != null
                        && bool.TryParse(ViewState[ISBTNVOIDBATCHUPLOADENABLED].ToString(), out result)
                        && result)
                    {
                        btnVoidBatchupload.Enabled = true;
                    }
                    else
                    {
                        btnVoidBatchupload.Enabled = false;
                    }
                }

                if (Session[GlobalConstants.GROUP_PERMISSION] != null)
                {

                    UserName = objSessionInfo.LoginName;
                }
            }
        }
        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }

        /// <summary>
        /// Binds the data grid.
        /// </summary>
        /// <param name="BatchId">The batch identifier.</param>
        private void BindDataGrid(long? BatchId, int skip = 0, bool forceBindGrid = false)
        {
            try
            {
                DataSet dsVoidAward = new DataSet();
                DashBoardBucketAwardManager objDashBoardBucketAwardManager = new DashBoardBucketAwardManager();
                List<VoidBulkUploadAwardsTransactions> lstVoidBulkUploadAwardsTransactions = new List<VoidBulkUploadAwardsTransactions>();

                lstVoidBulkUploadAwardsTransactions = VoidBulkUploadAwardsStore;
                //dsVoidAward.Tables[0].PrimaryKey = new DataColumn[] { dsVoidAward.Tables[0].Columns["BatchID"] };

                if ((skip != 0 || !VoidBulkUploadAwardsStore.Any()) || forceBindGrid)
                {
                    dsVoidAward = objDashBoardBucketAwardManager.GetVoidUploadedAwardBatch(BatchId, skip);
                    if (dsVoidAward.Tables != null && dsVoidAward.Tables[0].Rows.Count > 0)
                    {
                        var newBatches = dsVoidAward.Tables[0].AsEnumerable().Select(dataRow => new VoidBulkUploadAwardsTransactions
                        {
                            BatchId = dataRow.Field<long>("BatchID"),
                            CreatedBy = dataRow.Field<string>("CreatedBy"),
                            InProgressRecordCount = dataRow.Field<int>("InProgressRecordCount"),
                            RecordCount = dataRow.Field<int>("RecordCount"),
                            UploadedDate = dataRow.Field<DateTime>("UploadedDate"),
                            IsPrivate = dataRow.Field<bool>("IsPrivate")
                        });
                        if (newBatches != null && newBatches.Any())
                        {
                            if (forceBindGrid)
                                lstVoidBulkUploadAwardsTransactions = new List<VoidBulkUploadAwardsTransactions>(newBatches);
                            else
                                lstVoidBulkUploadAwardsTransactions.AddRange(new List<VoidBulkUploadAwardsTransactions>(newBatches));
                            VoidBulkUploadAwardsStore = lstVoidBulkUploadAwardsTransactions;
                        }
                    }
                }
                grdVoidBulkUpload.Visible = true;
                grdVoidBulkUpload.DataSource = null;
                grdVoidBulkUpload.DataSource = lstVoidBulkUploadAwardsTransactions;
                grdVoidBulkUpload.DataBind();
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        /// <summary>
        /// Handles the Click event of the btnVoidBatchupload control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnVoidBatchupload_Click(object sender, EventArgs e)
        {
            try
            {
                if (grdVoidBulkUpload.SelectedRow != null && grdVoidBulkUpload.SelectedRow.Cells.Count > 0)
                {
                    GridViewRow one = grdVoidBulkUpload.SelectedRow;
                    GroupPermissionInfo _objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                    if (one.Cells.Count > 0)
                    {
                        var onekey = one.Cells[0];
                        long batchid = 0;
                        long.TryParse((onekey.FindControl("lnkBtnBatchId") as LinkButton).ToolTip, out batchid);

                        DashBoardBucketAwardManager objDashBoardBucketAwardManager = new DashBoardBucketAwardManager();
                        var dsVoidAward = objDashBoardBucketAwardManager.GetVoidUploadedAwardBatch(batchid);
                        ViewState["AvailableRecords"] = null;
                        if (dsVoidAward.Tables.Count > 1)
                        {
                            int totalRecords = 0
                                , recordsInProgress = 0;
                            int.TryParse(dsVoidAward.Tables[0].Rows[0][2].ToString(), out totalRecords);
                            int.TryParse(dsVoidAward.Tables[0].Rows[0][3].ToString(), out recordsInProgress);
                            long availableRecords = totalRecords - recordsInProgress;
                            ViewState["AvailableRecords"] = availableRecords;
                            warningMessage = $"{Localize("WARNINGMESSAGE1")} {availableRecords}" +
                                          $" {Localize("WARNINGMESSAGE2")} " + batchid + ".";

                            this.InvokeMessagePopup(ucMessage1, true, true, Globalize(GlobalResourceKeys.CANCEL_KEY), Globalize(GlobalResourceKeys.OK_KEY),
                                warningMessage.Replace(GlobalConstants.SINGLE_QUOTE, GlobalConstants.REPLACE_SINGLE_QUOTE),
                                Localize("VOIDBATCHUPLOAD").Replace(GlobalConstants.SINGLE_QUOTE, GlobalConstants.REPLACE_SINGLE_QUOTE), Enums.ModalType.Warning, isOnMasterPage: false);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
        }

        protected void btnVoidOk_Click(object sender, EventArgs e)
        {
            try
            {
                if (grdVoidBulkUpload.SelectedRow.Cells.Count > 0)
                {
                    GridViewRow one = grdVoidBulkUpload.SelectedRow;
                    if (one.Cells.Count > 0)
                    {
                        var onekey = one.Cells[0];
                        long batchid = 0;
                        long.TryParse((onekey.FindControl("lnkBtnBatchId") as LinkButton).ToolTip, out batchid);
                        long defaultPropId = Convert.ToInt64(Session["DefaultProp"]);
                        long availableRecords = string.IsNullOrWhiteSpace(Convert.ToString(ViewState["AvailableRecords"])) ? 0 : Convert.ToInt64(ViewState["AvailableRecords"]);
                        DashBoardBucketAwardManager objDashBoardBucketAwardManager = new DashBoardBucketAwardManager();

                        GroupPermissionInfo _objGroupPermission;
                        if (Session["GROUPPERMISSIONS"] != null)
                        {
                            _objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                            long processedCount = objDashBoardBucketAwardManager.VoidUploadedAwardBatch(batchid, null, SessionUserId, defaultPropId, _objGroupPermission.DAPOVERRIDE);
                            BindDataGrid(null, forceBindGrid: true);
                            if (processedCount < availableRecords)
                            {
                                var message = new StringBuilder();
                                if (processedCount > 0)
                                {
                                    message.Append($"<p style=\"color:green\">{string.Format(Localize("N_RECORDS_VOIDED"), processedCount)} </p><br/>");
                                }
                                message.Append($"<p style=\"color:red\">{string.Format(Localize("VOIDAWARD_RESTRICTED_MESSAGE"), availableRecords - processedCount)}</p>");
                                string method = string.Format(GlobalConstants.INACTIVE_PLAYER_ERROR_MODAL, Globalize(GlobalResourceKeys.ALERT_KEY), message);
                                ScriptManager.RegisterStartupScript(Page, this.GetType(), GlobalResourceKeys.ALERT_KEY, method, true);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("btnVoidOK_Click", "VoidBulkUploadAwards", ex.Message);
            }
        }
        /// <summary>
        /// Handles the Click event of the btnVoidCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnVoidCancel_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "HideWarningModal();", true);
        }


        protected void grdVoidBulkUpload_SelectedIndexChanged(object sender, EventArgs e)
        {
            foreach (GridViewRow row in grdVoidBulkUpload.Rows)
            {
                if (row.RowIndex == grdVoidBulkUpload.SelectedIndex)
                {
                    row.BackColor = ColorTranslator.FromHtml("#A1DCF2");
                    row.ToolTip = string.Empty;
                }
                else if (row.RowIndex % 2 != 0)
                {
                    row.BackColor = ColorTranslator.FromHtml("#D3D3D3");
                }
                else if (row.RowIndex % 2 == 0)
                {
                    row.BackColor = ColorTranslator.FromHtml("#ffffff");
                }
            }
            EnableButtons(grdVoidBulkUpload.SelectedRow);
        }

        private void EnableButtons(GridViewRow selectedRow)
        {
            int records, inProgressRecords = 0;
            bool IsPrivate = false;
            GroupPermissionInfo _objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
            btnVoidBatchupload.ToolTip = string.Empty;
            int.TryParse((selectedRow.Cells[1].FindControl("lblRecordCount") as Label).ToolTip, out records);
            int.TryParse((selectedRow.Cells[2].FindControl("lblInProgressRecordCount") as Label).ToolTip, out inProgressRecords);
            bool.TryParse(((selectedRow.Cells[3].FindControl("hdnIsPrivate") as HiddenField).Value).ToString(), out IsPrivate);
            if (records > inProgressRecords)
            {
                btnVoidBatchupload.Enabled = true;
            }
            else
            {
                btnVoidBatchupload.Enabled = false;
            }

            if (IsPrivate &&
                !_objGroupPermission.VOIDPRIVATEAWARDBATCHUPLOAD)
            {
                btnVoidBatchupload.Enabled = false;
                btnVoidBatchupload.ToolTip = Localize("UNAUTHORIZED_PRIVATE");
            }
            else if (!IsPrivate && !_objGroupPermission.VOIDAWARDBATCH)
            {
                btnVoidBatchupload.Enabled = false;
                btnVoidBatchupload.ToolTip = Localize("UNAUTHORIZED_NONPRIVATE");
            }
        }

        protected void grdVoidBulkUpload_PageIndexChanged(object sender, EventArgs e)
        {
            int skip = 0;
            grdVoidBulkUpload.SelectedIndex = -1;
            if (grdVoidBulkUpload.PageIndex + 1 == grdVoidBulkUpload.PageCount)
            {
                skip = grdVoidBulkUpload.PageSize * grdVoidBulkUpload.PageCount * ((grdVoidBulkUpload.PageIndex + 1) / grdVoidBulkUpload.PageCount);
            }
            BindDataGrid(null, skip);
        }

        protected void grdVoidBulkUpload_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            grdVoidBulkUpload.PageIndex = e.NewPageIndex;
            btnVoidBatchupload.Enabled = false;
        }

        protected void grdVoidBulkUpload_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Attributes["onclick"] = Page.ClientScript.GetPostBackClientHyperlink(grdVoidBulkUpload, "Select$" + e.Row.RowIndex);
            }
        }

        protected void lnkBtnBatchId_OnClick(object sender, EventArgs e)
        {
            HiddenField batchId = (HiddenField)sender;
            if (!string.IsNullOrEmpty(batchId.Value))
            {
                string pageName = "VoidBulkUploadAward_Popup";

                string popupHeaderTitle = Localize("POPUP_TITLE").Replace(GlobalConstants.SINGLE_QUOTE, GlobalConstants.REPLACE_SINGLE_QUOTE) + batchId.Value;

                StringBuilder jsScriptBuilder = new StringBuilder();
                jsScriptBuilder.Append($"showModelPopup('{popupHeaderTitle}', '{pageName}.aspx?BatchID={batchId.Value}','','','','500px')");
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "CallPopUp", jsScriptBuilder.ToString(), true);
            }
        }

        protected string FormatDateTime(object dto)
        {
            TimeZoneInfo localZone = null;
            if (base.Session["TimeZone"] != null)
            {
                localZone = TimeZoneInfo.FindSystemTimeZoneById(base.Session["TimeZone"].ToString());
            }
            if (localZone != null)
            {
                var newdateTime = TimeZoneInfo.ConvertTimeFromUtc((DateTimeOffset.Parse(dto.ToString())).UtcDateTime, localZone);
                return newdateTime.ToString(new CultureInfo(hidDateFormat.Value));
            }
            else
            {
                return Convert.ToDateTime(dto).ToString(new CultureInfo(hidDateFormat.Value));
            }
        }

        protected string FormatGamingDate(object date)
        {
            var newdate = Convert.ToDateTime(date).ToString("d", new CultureInfo(hidDateFormat.Value));
            return newdate;
        }
    }

}
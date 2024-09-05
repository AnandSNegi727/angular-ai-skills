using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Web.UI;
using System.Web.UI.WebControls;
using Ati.Buckets.Models.Enums;
using Ati.Buckets.Models.Messages.Request;
using BUSINESS.Manager;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.Utilities;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonHelper;
using ATI.Loyalty.WebApp.Entity;
using Infragistics.Web.UI.LayoutControls;
using ATI.Loyalty.WebApp.CommonBase;

namespace ATI.Loyalty.WebApp
{
    public partial class UpdateOfferStatus : BasePage
    {
        #region Constants
        /// <summary>
        /// The default property
        /// </summary>
        private const string DEFAULT_PROP = "DefaultProp";
        /// <summary>
        /// The user session data
        /// </summary>
        private const string USER_SESSION_DATA = "UserSessionData";

        /// <summary>
        /// The response message
        /// </summary>
        private const string RESPONSE_MESSAGE = "responseMessage";

        /// <summary>
        /// The redeemed
        /// </summary>
        private const string REDEEMED = "Redeemed";

        /// <summary>
        /// The voided
        /// </summary>
        private const string VOIDED = "Voided";

        /// <summary>
        /// The break tag
        /// </summary>
        private const string BREAK_TAG = "<br/>";

        /// <summary>
        /// The background color
        /// </summary>
        private const string BACKGROUND_COLOR = "#FFA393";

        /// <summary>
        /// The offer old date
        /// </summary>
        private const string OFFER_OLD_DATE = "PlayerOfferOldData";
        /// <summary>
        /// The batch count
        /// </summary>
        private const string BATCH_COUNT = "BatchCount";
        /// <summary>
        /// The offer name
        /// </summary>
        private const string OFFER_NAME = "OfferName";
        /// <summary>
        /// The offer value
        /// </summary>
        private const string OFFER_VALUE = "OfferValue";
        /// <summary>
        /// The player name
        /// </summary>
        private const string PLAYER_NAME = "PlayerName";
        /// <summary>
        /// The universal player identifier
        /// </summary>
        private const string UNIVERSAL_PLAYER_ID = "UniversalPlayerID";
        /// <summary>
        /// The color
        /// </summary>
        private const string COLOR = "#ccffd3";
        #endregion

        #region Private Variable Declaration
        SessionInfo objSessionInfo = new SessionInfo();
        ManageCampaignManager bal = new ManageCampaignManager();
        GroupPermissionInfo _groupPermissionInfo;
        SessionInfo _objSessionInfo;

        #endregion

        /// <summary>
        /// Page_Load
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["GROUPPERMISSIONS"] != null)
            {
                _groupPermissionInfo = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
            }
            if (this.ValidatePageOnInitialization("UPDATEOFFERSTATUS", "UPDATE OFFERSTATUS ", ref _objSessionInfo, ref _groupPermissionInfo, CommonPopup))
            {


                if (!IsPostBack)
                {
                    pnlUpdateBarcodeScan.Visible = true;
                    pnlUpdateFileUpload.Visible = false;
                    wdwMessagePopUp.WindowState = DialogWindowState.Hidden;
                    ViewState["BatchCount"] = 0;
                    ViewState["PlayerOfferOldData"] = null;
                    btnUndo.Enabled = false;
                    txtEndDate.Text = DateTime.Now.AddDays(-1).ToString("MM/dd/yyyy");
                }
            }
            else
            {
                pnlUpdateBarcodeScan.Visible = true;
                pnlUpdateFileUpload.Visible = false;
                wdwMessagePopUp.WindowState = DialogWindowState.Hidden;
            }
        }
        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }
        /// <summary>
        /// btnstop_Click - Barcode scan process start and stop
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnstop_Click(object sender, EventArgs e)
        {
            ClearControls();
            txtOfferBarcode.Text = string.Empty;
            if (btnstop.Text == "Start")
            {
                btnstop.Text = "Stop";
                txtOfferBarcode.Enabled = true;
                txtOfferBarcode.Focus();
            }
            else
            {
                txtOfferBarcode.Enabled = false;
                btnstop.Text = "Start";
            }
        }

        /// <summary>
        /// btnUpdateBarcodeScan_Click
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnTab_Click(object sender, EventArgs e)
        {
            ClearControls();
            var btnCtrl = (Button)sender;
            if (btnCtrl.ID == "btnTabUpdateBarcodeScan")
            {
                pnlUpdateBarcodeScan.Visible = true;
                pnlUpdateFileUpload.Visible = false;
                btnTabUpdateBarcodeScan.AddCssClass("btn-info");
                btnTabUpdateBarcodeScan.RemoveCssClass("btn-outline-info");

                btnTabUpdateFileUpload.RemoveCssClass("btn-info");
                btnTabUpdateFileUpload.AddCssClass("btn-outline-info");
            }
            else
            {
                pnlUpdateBarcodeScan.Visible = false;
                pnlUpdateFileUpload.Visible = true;
                btnTabUpdateBarcodeScan.RemoveCssClass("btn-info");
                btnTabUpdateBarcodeScan.AddCssClass("btn-outline-info");

                btnTabUpdateFileUpload.AddCssClass("btn-info");
                btnTabUpdateFileUpload.RemoveCssClass("btn-outline-info");
            }
        }


        /// <summary>
        /// btnManuallyUpdateStatus_Click
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnManuallyUpdateStatus_Click(object sender, EventArgs e)
        {
            DateTime userProvidedDate;
            long? sourcePropertyID = Session[DEFAULT_PROP] != null ? Convert.ToInt64(Session[DEFAULT_PROP]) : (long?)null;
            objSessionInfo = (SessionInfo)Session[USER_SESSION_DATA];
            string UpdatedBy = Convert.ToString(objSessionInfo.LoginName);
            DateTime dtEndDate = ATI.Loyalty.Common.Business.Utilities.TimeZoneHelper.Instance.ConvertedPropertyDateTimeByPropertyId(DateTime.Now, sourcePropertyID.GetValueOrDefault());
            if (!string.IsNullOrEmpty(txtEndDate.Text) && DateTime.TryParse(txtEndDate.Text, out userProvidedDate))
            {
                dtEndDate = new DateTime(userProvidedDate.Year, userProvidedDate.Month, userProvidedDate.Day, dtEndDate.Hour, dtEndDate.Minute, dtEndDate.Second);
            }

            DataSet result = bal.UpdatePlayerOfferStatus(txtOfferBarcode.Text.Trim(), dtEndDate, Convert.ToInt32(ddlStatus.SelectedValue), UpdatedBy, sourcePropertyID, _groupPermissionInfo.DAPOVERRIDE);
            if (result != null && result.Tables.Count > 0)
            {

                lblUpdateStatus.Text = Convert.ToString(result.Tables[0].Rows[0][RESPONSE_MESSAGE]);
                dvUpdateStatus.Style.Add(HtmlTextWriterStyle.BackgroundColor, BACKGROUND_COLOR);
                if (Convert.ToString(result.Tables[0].Rows[0][RESPONSE_MESSAGE]) != REDEEMED && Convert.ToString(result.Tables[0].Rows[0][RESPONSE_MESSAGE]) != VOIDED)
                {
                    btnUndo.Enabled = false;
                    ViewState[OFFER_OLD_DATE] = null;
                    lblBatchCount.Text = string.Empty;
                    dvBatchCount.Style.Add(HtmlTextWriterStyle.BackgroundColor, BACKGROUND_COLOR);
                    dvUpdateStatus.Style.Add(HtmlTextWriterStyle.BackgroundColor, BACKGROUND_COLOR);
                }
                else
                {
                    ProcessPromoVoidAndUndo(result, PromoOfferStatusEnum.Void);

                    string resp = Convert.ToString(result.Tables[0].Rows[0][RESPONSE_MESSAGE]);
                    string msg = "<br/><br/>{0}<strong>Offer Name :</strong> {1}<br/><strong>Offer Value :</strong> ${2}<br/><strong>Player :</strong> {3}<br/><strong>Player Universal ID :</strong> {4}<br/><strong>Location :</strong> {5}<br/><strong>" + resp.Substring(0, resp.Length - 2) + " Date/Time :</strong> {6}";
                    ltrMessage.Text = string.Format(msg, string.Empty, Convert.ToString(result.Tables[0].Rows[0][OFFER_NAME]), Convert.ToString(result.Tables[0].Rows[0][OFFER_VALUE]), Convert.ToString(result.Tables[0].Rows[0][PLAYER_NAME]), Convert.ToString(result.Tables[0].Rows[0][UNIVERSAL_PLAYER_ID]), Environment.MachineName, Convert.ToString(DateTime.Now));
                    btnUndo.Enabled = true;
                    ViewState[OFFER_OLD_DATE] = result;
                    lblBatchCount.Text = (Convert.ToInt32(ViewState[BATCH_COUNT]) + 1).ToString();
                    ViewState[BATCH_COUNT] = lblBatchCount.Text.Trim();
                    dvUpdateStatus.Style.Add(HtmlTextWriterStyle.BackgroundColor, COLOR);
                    dvBatchCount.Style.Add(HtmlTextWriterStyle.BackgroundColor, COLOR);
                }
            }
            txtOfferBarcode.Text = string.Empty;
            txtOfferBarcode.Focus();
        }

        protected void btnUndo_Click(object sender, EventArgs e)
        {
            if (ViewState["PlayerOfferOldData"] != null)
            {
                var dsPlayerOfferOldData = (DataSet)ViewState["PlayerOfferOldData"];
                long result = bal.UndoPlayerOfferStatus(Convert.ToDecimal(dsPlayerOfferOldData.Tables[0].Rows[0]["OfferValue"]), dsPlayerOfferOldData.Tables[0].Rows[0]["OldRedeemedDate"].ToString(),
                    dsPlayerOfferOldData.Tables[0].Rows[0]["OldUserId"].ToString(), dsPlayerOfferOldData.Tables[0].Rows[0]["OldUpdatedBy"].ToString(),
                    dsPlayerOfferOldData.Tables[0].Rows[0]["OldUpdatedDate"].ToString(), Convert.ToInt64(dsPlayerOfferOldData.Tables[0].Rows[0]["OldStatus"]),
                    dsPlayerOfferOldData.Tables[0].Rows[0]["RedeemOfferID"].ToString(), dsPlayerOfferOldData.Tables[0].Rows[0]["OldVoidedDate"].ToString(),
                    Convert.ToInt64(dsPlayerOfferOldData.Tables[0].Rows[0]["PlayerOfferID"]), Convert.ToInt64(dsPlayerOfferOldData.Tables[0].Rows[0]["Status"]));

                if (result > 0)
                {
                    ProcessPromoVoidAndUndo(dsPlayerOfferOldData, PromoOfferStatusEnum.Undo);
                    ViewState["PlayerOfferOldData"] = null;
                    lblBatchCount.Text = Convert.ToString(Convert.ToInt32(ViewState["BatchCount"]) - 1);
                    ViewState["BatchCount"] = lblBatchCount.Text.Trim();
                    btnUndo.Enabled = false;
                    if (Convert.ToInt64(dsPlayerOfferOldData.Tables[0].Rows[0]["OldStatus"]) == 1)
                        lblUpdateStatus.Text = "Rolled back to Active";
                    else if (Convert.ToInt64(dsPlayerOfferOldData.Tables[0].Rows[0]["OldStatus"]) == 2)
                        lblUpdateStatus.Text = "Rolled to Redeemed";
                    else if (Convert.ToInt64(dsPlayerOfferOldData.Tables[0].Rows[0]["OldStatus"]) == 3)
                        lblUpdateStatus.Text = "Rolled to Voided";
                    else
                        lblUpdateStatus.Text = "Undo";
                    dvBatchCount.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#ccffd3");
                    dvUpdateStatus.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#ccffd3");
                }
            }
        }

        protected void btnProcessUpdates_Click(object sender, EventArgs e)
        {
            if (FileUpload1.HasFile)
            {
                string FileName = System.IO.Path.GetFileName(FileUpload1.PostedFile.FileName);
                string Extension = System.IO.Path.GetExtension(FileUpload1.PostedFile.FileName);
                if (Extension != ".csv")
                {
                    lblMessage.Text = "File Format Error.";
                    return;
                }
                lbloffermsg.Text = string.Empty;
                const string folderPath = "~/Uploads/";
                string randomName = Guid.NewGuid().ToString();
                FileName = randomName + Extension;
                string FilePath = Server.MapPath(folderPath + FileName);
                string[] filenames = Directory.GetFiles(Server.MapPath("~/Uploads"));
                if (filenames.Length > 0)
                {
                    FileUpload1.SaveAs(FilePath);
                    try
                    {
                        ReadCsvFile(FilePath);
                        dvUploadProcessing.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#ccffd3");
                        lblUploadProcessingStatus.Text = "Processed Records";
                        if (lbloffermsg.Text != string.Empty)
                            wdwMessagePopUp.WindowState = DialogWindowState.Normal;
                    }
                    catch (Exception)
                    {
                        lblMessage.Text = "Error while processing.";
                        dvUploadProcessing.Style.Add(HtmlTextWriterStyle.BackgroundColor, "#FFA393");
                        lblUploadProcessingStatus.Text = "Error in Processing";
                    }
                }
            }
        }

        protected void btnOk_Click(object sender, EventArgs e)
        {
            wdwMessagePopUp.WindowState = DialogWindowState.Hidden;
        }

        /// <summary>
        /// Read CSV File
        /// </summary>
        /// <param name="filePath"></param>      
        private void ReadCsvFile(string filePath)
        {
            try
            {
                DateTime userProvidedDate;
                long? sourcePropertyID = Session[DEFAULT_PROP] != null ? Convert.ToInt64(Session[DEFAULT_PROP]) : (long?)null;
                objSessionInfo = (SessionInfo)Session[USER_SESSION_DATA];
                string updatedBy = Convert.ToString(objSessionInfo.LoginName);
                DateTime dtEndDate = ATI.Loyalty.Common.Business.Utilities.TimeZoneHelper.Instance.ConvertedPropertyDateTimeByPropertyId(DateTime.Now, sourcePropertyID.GetValueOrDefault());
                if (!string.IsNullOrEmpty(txtEndDate.Text) && DateTime.TryParse(txtEndDate.Text, out userProvidedDate))
                {
                    dtEndDate = new DateTime(userProvidedDate.Year, userProvidedDate.Month, userProvidedDate.Day, dtEndDate.Hour, dtEndDate.Minute, dtEndDate.Second);
                }

                if (File.Exists(filePath) && new FileInfo(filePath).Length > 0)
                {
                    List<string> lines = File.ReadAllLines(filePath).ToList();
                    File.WriteAllLines(filePath, lines);
                    string strmsg = string.Empty;
                    if ((lines.Count > 0))
                    {
                        foreach (string t in lines)
                        {
                            string val = t.ToString();
                            if (!string.IsNullOrEmpty(val))
                            {
                                DataSet result = bal.UpdatePlayerOfferStatus(val, dtEndDate, Convert.ToInt32(ddlStatus.SelectedValue), updatedBy, sourcePropertyID, _groupPermissionInfo.DAPOVERRIDE);
                                lblBatchCount.Text = lines.Count.ToString();
                                strmsg += val + "   " + Convert.ToString(result.Tables[0].Rows[0][RESPONSE_MESSAGE]) + BREAK_TAG;
                                ProcessPromoVoidAndUndo(result, PromoOfferStatusEnum.Void);
                            }
                        }
                        lbloffermsg.Text = strmsg;
                    }
                    File.Delete(filePath);
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name + System.IO.Path.GetFileName(filePath), ex.Message);

            }
        }

        private void ProcessPromoVoidAndUndo(DataSet result, PromoOfferStatusEnum status)
        {
            if (Convert.ToString(result.Tables[0].Rows[0]["OfferTypeName"]).Equals(GlobalConstants.PROMO_OFFER_TYPE, StringComparison.InvariantCultureIgnoreCase)
                                    && (Convert.ToString(result.Tables[0].Rows[0][RESPONSE_MESSAGE]) == VOIDED || status == PromoOfferStatusEnum.Undo)
                                    && result.Tables[0].Rows[0]["ExpirationDTO"] != DBNull.Value)
            {
                DateTimeOffset? expirationDate = DateTimeOffset.Parse(Convert.ToString(result.Tables[0].Rows[0]["ExpirationDTO"]));

                var request = new VoidPlayerPromoOfferRequestMessage()
                {
                    PlayerId = Convert.ToInt64(result.Tables[0].Rows[0]["PlayerId"]),
                    OfferId = Convert.ToInt64(result.Tables[0].Rows[0]["PlayerOfferID"]),
                    UserId = Convert.ToInt32(Session["LoginUserId"]),
                    PropertyId = Convert.ToInt64(Session[DEFAULT_PROP]),
                    InterfaceId = InterfacesEnum.OasisLoyaltyWeb,
                    Status = status,
                    ExpirationDTO = ((status == PromoOfferStatusEnum.Undo) ? expirationDate : null)
                };
                string response = BucketApiHandler.ApiAccess.VoidPlayerPromoOffer(request);
                if (!string.IsNullOrEmpty(response))
                {
                    ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, response);
                }
            }
        }

        private void ClearControls()
        {
            lblMessage.Text = lblUpdateStatus.Text = lblUploadProcessingStatus.Text = ltrMessage.Text = lblBatchCount.Text = lbloffermsg.Text = string.Empty;
            dvUpdateStatus.Style.Remove("background-color");
            dvBatchCount.Style.Remove("background-color");
        }
    }
}
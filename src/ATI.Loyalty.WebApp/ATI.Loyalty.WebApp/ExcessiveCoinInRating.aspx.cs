using ATI.Loyalty.Common.Business.Manager.Class;
using ATI.Loyalty.Common.Business.Manager.Interface;
using BUSINESS;
using BUSINESS.Manager;
using Entity;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.BusinessObjects;
using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.Entity;
using ATI.Loyalty.Common.Shared.Entity;
using ATI.Loyalty.Common.Shared.Enum;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlTypes;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ATI.Loyalty.WebApp
{
    public partial class ExcessiveCoinInRating : BasePage
    {
        #region Variable Declaration
        SessionInfo objSessionInfo;
        GroupPermissionInfo objGroupPermission;
        ExcessiveCoinRatingManager objExcessiveManager = new ExcessiveCoinRatingManager();
        protected DataRow excessiveCoin;
        IExclusionManager _exclusionManager;

        enum panelTypes
        {
            Rating,
            Ignored,
            Processed
        }
        #endregion

        #region Constants
        private const string EXCESSIVE_COININ_RATING = "ExcessiveCoinInRating";
        private const string HIDE_PROGRESS_METHOD = "dvProgressHide();";

        private const string IGNORE_RATING_STATUS = "IgnoreRating";
        private const string PROCESS_RATING_STATUS = "ProcessRating";
        private const string STATUS_SESSION = "btnStatus";
        private const string RATING_TO_PROCESS_SESSION = "ratingIds";
        private const string IGNORE_RATING_MESSAGE = "Rating Ignored by {0} on {1}";
        private const string PROCESS_RATING_MESSAGE = "New Rating Id is {0} Rating Processed by {1} on {2}.";
        private const string NEW_RATING_SESSION = "NewRatingIds";
        private const string KEY = "ExcessiveCoinInRating";
        private const string SCRIPT = "dvProgressHide();";
        private const string INACTIVE_PLAYER_MESSAGE = "Ratings of Inactive Player will not be Processed.";
        private const char COMMA_SEPERATOR = ',';
        private const string BREAK = "<br />";
        private const string VIEW_RATING_PERMISSION_ERROR = "User does not have permissions to use this function.";
        private const string COLOR_CLASS = "bg-color";
        private const int MAGIC_NUMBER_ONE = 1;
        private const int MAGIC_NUMBER_ZERO = 0;
        private const int PAGE_COUNT = 10;
        private const string RATING_EXCEPTIONS = "RatingExceptions";
        private const string ERROR_RATING_PROCESSING = "Error while processing the Rating.";
        private const string GROUP_PERMISSIONS = "GROUPPERMISSIONS";
        private const string USER_SESSION_DATA = "UserSessionData";
        private const string LOGIN_PAGE = "Login.aspx";
        private const string RATING_ID = "RatingID";
        private const string MACHINE_ID = "MachineID";
        private const string TIME_PLAYED = "TimePlayed";
        private const string START_DATE_TIME = "StartDateTime";
        private const string END_DATE_TIME = "EndDateTime";
        private const string DENOM_ID = "DenomID";
        private const string CREDITS_WAGERED = "CreditsWagered";
        private const string CREDITS_WON = "CreditsWon";
        private const string Universal_Player_ID = "UniversalPlayerID";
        private const string ExcessiveCoinInRating_Page = "ExcessiveCoinInRating.aspx";
        private const string Default_Prop = "DefaultProp";
        private const string INACTIVE_PATRON_MESSAGE = "Action restricted for Patron(s). ({0})";
        private const string StartDateNotValid = "Start Date is not a valid date. ";
        private const string EndDateNotValid = "End Date is not a valid date. ";
        private const string StartEndNotValid = "Start Date can not be greater than End Date.";
        private const string TransactionXML = "<?xml version=\"1.0\" encoding=\"utf-16\"?><Rating xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\"><RatingID>{0}</RatingID><RatingType>{1}</RatingType></Rating>";
        private const string VALIDATIONFAILED_DATE = "DateValidationFailed";
        #endregion

        #region Page Load Event
        /// <summary>
        /// Page Load Event
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void Page_Load(object sender, EventArgs e)
        {


            if (this.ValidatePageOnInitialization("VIEWRATINGEXCEPTIONS", "Excessive Coin In Rating", ref objSessionInfo, ref objGroupPermission, CommonPopup))
            {
                if (Session[USER_SESSION_DATA] == null)
                {
                    Response.Redirect(LOGIN_PAGE);
                }
                if (!Page.IsPostBack)
                {
                    hidDateFormat.Value = HttpContext.Current.Request.UserLanguages[0];
                    BindProperty();
                    int skip = MAGIC_NUMBER_ZERO;
                    hdnSelectedControl.Value = panelTypes.Rating.ToString();
                    GetPlayerExcessiveCoinIn(skip, false);
                }
                FillDetail();
            }
        }
        protected void CommonPopup_Cancel(object sender, EventArgs e)
        {
            Response.Redirect(GlobalConstants.HOME_PAGE_NAME);
            CommonPopup.Visible = false;
        }

        #endregion

        #region Bind Details
        /// <summary>
        /// Get Details of UnProcess Ratings.
        /// </summary>
        /// <param name="top">The top.</param>
        /// <param name="skip">The skip.</param> 

        private List<UC_PL_RatingSlotGameException> BindExcessiveCoin(int skip = 0, int top = 50)
        {
            List<UC_PL_RatingSlotGameException> lstNewData = new List<UC_PL_RatingSlotGameException>();
            string TabStatus = string.Empty;
            if (hdnSelectedControl.Value != panelTypes.Rating.ToString())
            {
                TabStatus = hdnSelectedControl.Value;
            }

            if (!DateTime.TryParse($"{txtStartDate.Text}", out var StartDate))
            {

                StartDate = SqlDateTime.MinValue.Value;
            }
            if (!DateTime.TryParse($"{txtEndDate.Text}", out var EndDate))
            {
                EndDate = new DateTime(2079, 6, 6);
            }

            if (StartDate > EndDate)
            {
                ViewState[VALIDATIONFAILED_DATE] = true;
                ScriptManager.RegisterStartupScript(Page, this.GetType(), "FilterError", string.Format("FilterError('{0}','{1}');", StartEndNotValid, "Filter Error"), true);
                return lstNewData;
            }

            string machineId = txtMachineId.Text.Trim();
            int propertyId = 0;
            string externalPlayerID = string.Empty;

            if (ddlProperty.SelectedIndex > 0)
            {
                propertyId = Convert.ToInt32(ddlProperty.SelectedValue);
            }

            try
            {
                lstNewData = objExcessiveManager.GetAllExcessiveCoin(top, skip, Utitlity.StringModifier.AdjustUniversalPlayerIdLength(txtUnivPlayerId.Text.Trim(), out externalPlayerID), StartDate, EndDate, propertyId, machineId, TabStatus);
                TimeZoneInfo localZone = null;
                if (base.Session["TimeZone"] != null)
                {
                    localZone = TimeZoneInfo.FindSystemTimeZoneById(base.Session["TimeZone"].ToString());
                }

                foreach (var rating in lstNewData)
                {
                    if (localZone != null)
                    {
                        rating.StartDateTime = TimeZoneInfo.ConvertTimeFromUtc(Convert.ToDateTime(rating.StartDateTime.ToString("d", new CultureInfo(hidDateFormat.Value))), localZone);
                        rating.EndDateTime = TimeZoneInfo.ConvertTimeFromUtc(Convert.ToDateTime(rating.EndDateTime.ToString("d", new CultureInfo(hidDateFormat.Value))), localZone);
                    }
                    else
                    {
                        rating.StartDateTime = rating.StartDateTime.UtcDateTime.ToLocalTime();
                        rating.EndDateTime = rating.EndDateTime.UtcDateTime.ToLocalTime();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog(MethodBase.GetCurrentMethod().Name, this.GetType().Name, ex.ToString());
            }
            return lstNewData;
        }

        private void GetPlayerExcessiveCoinIn(int skip = 0, bool skipDataCall = false)
        {
            List<UC_PL_RatingSlotGameException> lstratingSlotException = new List<UC_PL_RatingSlotGameException>();
            List<UC_PL_RatingSlotGameException> lstLoadedData = null;
            List<UC_PL_RatingSlotGameException> lstNewData = null;
            ViewState[VALIDATIONFAILED_DATE] = false;

            if (!objGroupPermission.VIEWRATINGEXCEPTIONS)
            {
                lblconfirmText.Text = VIEW_RATING_PERMISSION_ERROR;
                ScriptManager.RegisterStartupScript(this.Page, GetType(), EXCESSIVE_COININ_RATING, "ShowAlertPopup('" + Localize("RATING_EXCEPTION") + "');", true);

            }
            else
            {
                ButtonVisiblity();

                if (skip > 0)
                {
                    lstLoadedData = (List<UC_PL_RatingSlotGameException>)ViewState[RATING_EXCEPTIONS];
                    if (lstLoadedData != null)
                    {
                        lstratingSlotException.AddRange(lstLoadedData);
                    }
                }
                if (!skipDataCall)
                {
                    lstNewData = BindExcessiveCoin(skip);

                    if ((bool)ViewState[VALIDATIONFAILED_DATE] == true)
                    {
                        lstNewData = (List<UC_PL_RatingSlotGameException>)ViewState[RATING_EXCEPTIONS];
                    }

                    lstratingSlotException.AddRange(lstNewData);
                }
                else if (ViewState[RATING_EXCEPTIONS] != null)
                {
                    lstratingSlotException.AddRange((List<UC_PL_RatingSlotGameException>)ViewState[RATING_EXCEPTIONS]);
                }

                grdRatingException.DataSource = lstratingSlotException;
                grdRatingException.SelectedIndex = -1;
                grdRatingException.DataBind();
                ViewState[RATING_EXCEPTIONS] = lstratingSlotException;
            }
        }

        /// <summary>
        /// Get All Property
        /// </summary>
        private void BindProperty()
        {
            //BindProperty     
            PropertyManager propertyManager = new PropertyManager();
            List<ATI.Loyalty.Common.Shared.Property> lstPropertyCollection = new List<ATI.Loyalty.Common.Shared.Property>();
            lstPropertyCollection = propertyManager.GetAllProperties(true);
            lstPropertyCollection.OrderBy(x => x.PropertyName).ToList();
            lstPropertyCollection.Insert(0, new ATI.Loyalty.Common.Shared.Property { PropertyID = -1, PropertyName = "All" });
            ddlProperty.DataSource = lstPropertyCollection;
            ddlProperty.DataTextField = "PropertyName";
            ddlProperty.DataValueField = "PropertyID";
            ddlProperty.DataBind();
        }

        /// <summary>
        /// Handle button visiblity 
        /// </summary>
        /// <param name="ratingType"></param>
        private void ButtonVisiblity()
        {
            lblErrorMessage.Text = string.Empty;
            btnViewDetail.Visible = true;
            btnIgnoreRating.Visible = false;
            btnProcessRating.Visible = false;
            PnlRatingException.Visible = true;
            btnIgnoredRating.RemoveCssClass(COLOR_CLASS);
            btnRatingExceptions.RemoveCssClass(COLOR_CLASS);
            btnExceptionHist.RemoveCssClass(COLOR_CLASS);

            if (string.IsNullOrEmpty(hdnSelectedControl.Value))
            {
                hdnSelectedControl.Value = panelTypes.Rating.ToString();
            }
            if (objGroupPermission.IGNORERATINGEXCEPTIONS && (hdnSelectedControl.Value == panelTypes.Rating.ToString()))
            {
                btnIgnoreRating.Visible = true;
            }
            if (objGroupPermission.PROCESSRATINGEXCEPTIONS && (hdnSelectedControl.Value == panelTypes.Rating.ToString() || hdnSelectedControl.Value == panelTypes.Ignored.ToString()))
            {
                btnProcessRating.Visible = true;
            }

            if (string.IsNullOrEmpty(hdnSelectedControl.Value) || hdnSelectedControl.Value == panelTypes.Rating.ToString())
            {
                btnRatingExceptions.AddCssClass(COLOR_CLASS);
            }
            else if (hdnSelectedControl.Value == panelTypes.Ignored.ToString())
            {
                if (objGroupPermission.PROCESSRATINGEXCEPTIONS)
                {
                    btnProcessRating.Visible = true;
                }
                btnIgnoredRating.AddCssClass("bg-color");
            }
            else if (hdnSelectedControl.Value == panelTypes.Processed.ToString())
            {
                btnExceptionHist.AddCssClass("bg-color");
            }
        }


        #endregion

        #region Grid Events
        #region Rating Exception Grid Actions     
        protected void grdRatingException_PageIndexChanged(object sender, EventArgs e)
        {
            int skip = 0;
            grdRatingException.SelectedIndex = -1;
            if (grdRatingException.PageIndex + 1 == grdRatingException.PageCount)
            {
                skip = grdRatingException.PageSize * grdRatingException.PageCount * ((grdRatingException.PageIndex + 1) / grdRatingException.PageCount);
            }
            bool isSkip = skip == 0;
            GetPlayerExcessiveCoinIn(skip, isSkip);
        }

        protected void grdRatingException_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            grdRatingException.PageIndex = e.NewPageIndex;
        }

        protected void grdRatingException_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (hdnSelectedControl.Value == panelTypes.Processed.ToString())
            {
                grdRatingException.Columns[0].Visible = false;
            }
            else
            {
                grdRatingException.Columns[0].Visible = true;
            }

            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Attributes["onclick"] = Page.ClientScript.GetPostBackClientHyperlink(grdRatingException, "Select$" + e.Row.RowIndex);
            }
        }

        protected void OnSelectedIndexChanged(object sender, EventArgs e)
        {
            foreach (GridViewRow row in grdRatingException.Rows)
            {
                if (row.RowIndex == grdRatingException.SelectedIndex)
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
        }

        #endregion

        #region Rating Exception Grid Actions

        #endregion

        #region Rating Exception History Grid Actions

        #endregion

        #region Data Filter

        /// <summary>
        /// Tries the parse.
        /// </summary>
        /// <param name="text">The text.</param>
        /// <returns></returns>
        public DateTime? TryParse(string text)
        {
            DateTime date;
            return DateTime.TryParse(text, out date) ? date : (DateTime?)null;
        }


        #endregion

        #endregion

        #region Button Events

        /// <summary>
        /// On Click of View Details button.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnViewDetail_Click(object sender, EventArgs e)
        {
            string header = Localize("RATING_DETAILS");
            long ratingId = 0;

            GridViewRow viewRow = grdRatingException.SelectedRow;
            if (viewRow != null)
            {
                HiddenField lbl = viewRow.FindControl("hdnExceptionRatingId") as HiddenField;
                ratingId = Convert.ToInt64(lbl.Value);

                DataSet dsOfferDetail = objExcessiveManager.BindRatingExceptionCoinByKey(ratingId);
                if (dsOfferDetail.Tables[0].Rows.Count > 0)
                {

                    excessiveCoin = dsOfferDetail.Tables[0].Rows[0];
                    if (hdnSelectedControl.Value == panelTypes.Rating.ToString())
                    {
                        txtRatingId.Text = Convert.ToString(excessiveCoin[0]);
                        lblratingId.Text = Localize("RATING_ID_COLON");
                        lblcreatedBy.Text = Localize("CREATED_BY_COLON");
                        lblcreatedDate.Text = Localize("CREATED_DATE_COLON");
                    }
                    else if (hdnSelectedControl.Value == panelTypes.Ignored.ToString())
                    {
                        txtRatingId.Text = Convert.ToString(excessiveCoin[0]);
                        lblratingId.Text = Localize("RATING_ID_COLON");
                        lblcreatedBy.Text = Localize("IGNORED_BY_COLON");
                        lblcreatedDate.Text = Localize("IGNORED_DATE_COLON");
                    }
                    else if (hdnSelectedControl.Value == panelTypes.Processed.ToString())
                    {
                        txtRatingId.Text = excessiveCoin[16] + "/" + excessiveCoin[0];
                        lblratingId.Text = Localize("OLD_NEW_RATING_ID_COLON");
                        lblcreatedBy.Text = Localize("PROCESS_BY");
                        lblcreatedDate.Text = Localize("PROCESS_DATE_COLON");
                    }

                    ScriptManager.RegisterStartupScript(this.Page, GetType(), "RatingPopup", "ShowViewRatingModal('" + header + "-" + excessiveCoin[17] + "');", true);
                    upRatingExceptionDetail.Update();
                }
                else
                {
                    FillDetail();
                }
            }
            else
            {
                lblErrorMessage.Text = Localize("SELECT_ROW");
            }


        }



        /// <summary>
        /// Confirmation button.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnConfirm_OnClick(object sender, EventArgs e)
        {
            var imgBtn = sender as Button;
            List<string> ratingIds = new List<string>();
            List<string> restrictedPatrons = new List<string>();
            long propertyId = Convert.ToInt64(Session[Default_Prop]);
            if (imgBtn != null)
            {
                int isMultiCount = 0;
                foreach (GridViewRow row in grdRatingException.Rows)
                {
                    HiddenField hdnRatingId = row.FindControl("hdnExceptionRatingId") as HiddenField;
                    CheckBox chk = row.FindControl("ChkRow") as CheckBox;

                    if (chk.Checked)
                    {
                        Label lblUniversalPlayerID = row.FindControl("lblUniversalPlayerID") as Label;
                        if (lblUniversalPlayerID != null && lblUniversalPlayerID.ToolTip != null && IsRestricted(lblUniversalPlayerID.ToolTip, propertyId, Restrictions.EarningSlotActivity))
                        {
                            restrictedPatrons.Add(lblUniversalPlayerID.ToolTip.ToString());
                        }
                        isMultiCount++;
                        ratingIds.Add(hdnRatingId.Value.ToString());
                    }

                }


                switch (imgBtn.ID)
                {
                    case "btnIgnoreRating":
                        ViewState["btnStatus"] = IGNORE_RATING_STATUS;
                        break;

                    case "btnProcessRating":
                        ViewState["btnStatus"] = PROCESS_RATING_STATUS;
                        break;

                }
                ViewState[RATING_TO_PROCESS_SESSION] = string.Join(",", ratingIds);
                if (restrictedPatrons != null && restrictedPatrons.Count > 0 && imgBtn.ID == "btnProcessRating")
                {
                    string message = string.Format(INACTIVE_PATRON_MESSAGE, string.Join(", ", restrictedPatrons.Distinct()));
                    string method = string.Format(GlobalConstants.INACTIVE_PLAYER_ERROR_MODAL, Globalize(GlobalResourceKeys.ALERT_KEY), message);
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), GlobalResourceKeys.ALERT_KEY, method, true);
                }
                else if (isMultiCount == 0)
                {
                    if (ViewState["btnStatus"].ToString() == IGNORE_RATING_STATUS)
                    {
                        lblErrorMessage.Text = Localize("SELECT_CHECK_IGNORE");
                    }
                    else if (ViewState["btnStatus"].ToString() == PROCESS_RATING_STATUS)
                    {
                        lblErrorMessage.Text = Localize("SELECT_CHECK_PROECESS");
                    }

                    ViewState[RATING_TO_PROCESS_SESSION] = string.Empty;
                    ViewState["btnStatus"] = string.Empty;
                    ScriptManager.RegisterStartupScript(Page, this.GetType(), "ExcessiveCoinInRating", "dvProgressHide();", true);
                }
                else
                {
                    if (ViewState["btnStatus"].ToString() == IGNORE_RATING_STATUS)
                    {
                        lblconfirm.Text = Localize("CONFIRM_IGNORE_RATING");
                    }
                    else if (ViewState["btnStatus"].ToString() == PROCESS_RATING_STATUS)
                    {
                        lblconfirm.Text = Localize("CONFIRM_PROCESS_RATING");
                    }
                    ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowConfirmationPopup('" + Localize("CONFIRMATION") + "');", true);


                }

            }
        }
        /// <summary>
        /// User accept to proceed with confirmation.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnAgree_OnClick(object sender, EventArgs e)
        {
            lblErrorMessage.Text = string.Empty;
            lblconfirmText.Text = string.Empty;
            string createdby = objSessionInfo.LoginName;
            string[] ratingIds = ViewState[RATING_TO_PROCESS_SESSION].ToString().Split(',');

            DataTable dtRating = new DataTable();
            dtRating.Columns.Add("RatingID", typeof(System.Int64));
            foreach (var ratings in ratingIds)
            {
                dtRating.Rows.Add(Convert.ToInt64(ratings));
            }

            if (ViewState[STATUS_SESSION].ToString() == IGNORE_RATING_STATUS)
            {
                objExcessiveManager.IgnoreExceptionStatus(dtRating, (ExceptionStatusEnum.Ignored.ToString()), createdby);
                lblconfirmText.Text = string.Format(IGNORE_RATING_MESSAGE, createdby, DateTime.Now.ToString("d", new CultureInfo(hidDateFormat.Value)));

            }
            else if (ViewState[STATUS_SESSION].ToString() == PROCESS_RATING_STATUS)
            {
                DataSet dsOfferDetail = objExcessiveManager.UpdateExceptionStatus(dtRating, (ExceptionStatusEnum.Processed.ToString()), createdby);
                if (dsOfferDetail != null && dsOfferDetail.Tables.Count > 0)
                {
                    string ratingID = string.Empty;
                    SaveTransactionData(dsOfferDetail);
                    foreach (DataRow dr in dsOfferDetail.Tables[0].Rows)
                    {
                        ratingID += dr[RATING_ID].ToString() + ",";
                    }
                    ratingID = ratingID.Trim(',');
                    if (!string.IsNullOrEmpty(ratingID))
                    {
                        lblconfirmText.Text = string.Format(PROCESS_RATING_MESSAGE, ratingID, createdby, DateTime.Now.ToString("d", new CultureInfo(hidDateFormat.Value))) + BREAK;
                    }

                    if (string.IsNullOrEmpty(ratingID) || ratingIds.Length > ratingID.Split(COMMA_SEPERATOR).Length)
                    {
                        lblconfirmText.Text = lblconfirmText.Text + INACTIVE_PLAYER_MESSAGE;
                    }

                }
                else
                {
                    lblconfirmText.Text = ERROR_RATING_PROCESSING;

                }
            }

            GetPlayerExcessiveCoinIn(0);
            ScriptManager.RegisterStartupScript(this.Page, GetType(), EXCESSIVE_COININ_RATING, "ShowAlertPopup('" + Localize("RATING_EXCEPTION") + "');", true);

        }

        //Save Transaction Data To FLX Transaction tables 
        private void SaveTransactionData(DataSet dsTransaction)
        {
            if (dsTransaction != null)
            {
                DataTable dt = dsTransaction.Tables[0];
                dt.Columns.Add("TransactionXML", typeof(System.String));
                foreach (DataRow dr in dsTransaction.Tables[0].Rows)
                {
                    dr["TransactionXML"] = string.Format(TransactionXML, dr["RatingID"].ToString(), dr["RatingType"].ToString());
                }
                long loginUserId;
                var loginId = Convert.ToString(HttpContext.Current.Session["LoginUserId"]);
                long.TryParse(loginId, out loginUserId);
                PublishHelper publishHelper = new PublishHelper();
                publishHelper.FLX_PublishMessage(dsTransaction, loginUserId);
            }

        }


        /// <summary>
        /// On Cancel button click.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>   
        protected void btnNo_OnClick(object sender, EventArgs e)
        {
            lblconfirm.Text = string.Empty;
            if (PnlRatingException.Visible)
            {
                List<UC_PL_RatingSlotGameException> lstLoadedData = (List<UC_PL_RatingSlotGameException>)ViewState[RATING_EXCEPTIONS];
                if (lstLoadedData != null)
                {
                    GetPlayerExcessiveCoinIn(0, false);
                }
            }
            ScriptManager.RegisterStartupScript(Page, this.GetType(), EXCESSIVE_COININ_RATING, "HideConfirmationPopup();", true);
            // ScriptManager.RegisterStartupScript(Page, this.GetType(), EXCESSIVE_COININ_RATING, HIDE_PROGRESS_METHOD, true);
        }

        /// <summary>
        /// On OK button click.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnOk_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(this.Page, GetType(), EXCESSIVE_COININ_RATING, "HideAlertPopup();", true);

            if (PnlRatingException.Visible)
            {
                List<UC_PL_RatingSlotGameException> lstLoadedData = (List<UC_PL_RatingSlotGameException>)Session[RATING_EXCEPTIONS];
                if (lstLoadedData != null)
                {
                    GetPlayerExcessiveCoinIn(0, false);
                }
            }

        }
        /// <summary>
        /// Display all exception list.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnRatingExceptions_Click(object sender, EventArgs e)
        {
            CleanFilters();
            btnRatingExceptions.AddCssClass("active");
            int skip = MAGIC_NUMBER_ZERO;
            hdnSelectedControl.Value = panelTypes.Rating.ToString();
            GetPlayerExcessiveCoinIn(skip, false);

        }

        /// <summary>
        /// Display all exception having Ignored status.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnIgnoredRating_Click(object sender, EventArgs e)
        {
            CleanFilters();
            btnIgnoredRating.AddCssClass("active");
            int skip = MAGIC_NUMBER_ZERO;
            hdnSelectedControl.Value = panelTypes.Ignored.ToString();
            GetPlayerExcessiveCoinIn(skip, false);
        }


        /// <summary>
        /// Filter data as per provided content
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            int skip = 0;
            GetPlayerExcessiveCoinIn(skip, false);
        }

        /// <summary>
        /// Display all exception having Exception History status having Processed.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnExceptionHist_Click(object sender, EventArgs e)
        {
            CleanFilters();
            btnExceptionHist.AddCssClass("active");
            int skip = MAGIC_NUMBER_ZERO;
            hdnSelectedControl.Value = panelTypes.Processed.ToString();
            GetPlayerExcessiveCoinIn(skip, false);
            ScriptManager.RegisterStartupScript(Page, this.GetType(), "ExcessiveCoinInRating", "dvProgressHide();", true);
        }

        #endregion

        #region Miscellaneous Methods     

        /// <summary>
        /// for clearing filters
        /// </summary>
        private void CleanFilters()
        {
            btnRatingExceptions.RemoveCssClass("active");
            btnIgnoredRating.RemoveCssClass("active");
            btnExceptionHist.RemoveCssClass("active");
            txtUnivPlayerId.Text = string.Empty;
            txtStartDate.Text = string.Empty;
            txtEndDate.Text = string.Empty;
            txtMachineId.Text = string.Empty;
            ddlProperty.SelectedIndex = 0;

        }
        #endregion

        #region Create empty table structure
        /// <summary>
        /// Fill detail of table.
        /// </summary>
        private void FillDetail()
        {
            ///Fill details of Table.
            DataTable dt = objExcessiveManager.EmptyTable();
            excessiveCoin = dt.Rows[0];
        }


        private bool IsRestricted(string universalPlayerId, long propertyId, Restrictions restriction)
        {
            _exclusionManager = new ExclusionManager(GlobalConstants.LOYALTYCONNSTRING);
            PlayerRestriction playerRestricted = _exclusionManager.GetPlayerRestriction(propertyId, universalPlayerId, restriction, DateTime.Now, objGroupPermission.DAPOVERRIDE);
            return playerRestricted.IsRestricted;
        }
        #endregion
    }
}